// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace SimpLoaderVI.Services;

/// <summary>Verified, bounded folder snapshots. Originals are read only; replacement is staged and swapped.</summary>
public static class FolderSnapshots
{
    public sealed record Entry(string Path, long Bytes, string Sha256);
    public sealed record Manifest(int Schema, string Source, string Description, DateTime CreatedUtc, List<Entry> Files, List<string> Directories, string? EntryPoint = null);
    public sealed record Snapshot(string Path, Manifest Metadata);
    private const string MetadataName = "snapshot.json";
    public const int MaxFiles = 20000;
    public const long MaxBytes = 4L << 30;

    public static string Create(string source, string root, string description, CancellationToken ct = default,
        Func<string, bool>? exclude = null, string? entryPoint = null)
    {
        source = SafeStorage.Normalize(source); root = SafeStorage.Normalize(root);
        if (!Directory.Exists(source) || SafeStorage.HasReparsePoint(source) || SafeStorage.HasReparsePoint(root))
            throw new InvalidOperationException("The snapshot source or destination is missing or linked.");
        if (SafeStorage.IsSameOrInside(root, source) || SafeStorage.IsSameOrInside(source, root))
            throw new InvalidOperationException("A snapshot must be stored outside its source tree.");
        Directory.CreateDirectory(root);
        var staging = Path.Combine(root, ".new-" + Guid.NewGuid().ToString("N"));
        var destination = Path.Combine(root, DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N")[..8]);
        try
        {
            var payload = Path.Combine(staging, "payload");
            var directories = new List<string>();
            var files = CopyBounded(source, payload, ct, exclude, directories);
            var manifest = new Manifest(1, source, description, DateTime.UtcNow, files, directories, entryPoint);
            File.WriteAllText(Path.Combine(staging, MetadataName), JsonSerializer.Serialize(manifest));
            Verify(staging, ct);
            Directory.Move(staging, destination);
            return destination;
        }
        finally { if (Directory.Exists(staging)) SafeStorage.DeleteOwnedDirectory(staging, root); }
    }

    public static Manifest Verify(string snapshot, CancellationToken ct = default)
    {
        if (SafeStorage.HasReparsePoint(snapshot)) throw new InvalidOperationException("A linked snapshot cannot be used.");
        var file = Path.Combine(snapshot, MetadataName);
        if (new FileInfo(file).Length > 8L << 20) throw new InvalidDataException("Snapshot metadata is too large.");
        var manifest = JsonSerializer.Deserialize<Manifest>(File.ReadAllText(file), new JsonSerializerOptions { MaxDepth = 8 });
        if (manifest is not { Schema: 1 } || manifest.Files == null || manifest.Directories == null || manifest.Files.Count + manifest.Directories.Count > MaxFiles ||
            !Path.IsPathFullyQualified(manifest.Source ?? "")) throw new InvalidDataException("Invalid snapshot metadata.");
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var directories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var relative in manifest.Directories)
            if (!directories.Add(relative) || !Directory.Exists(Resolve(Path.Combine(snapshot, "payload"), relative)))
                throw new InvalidDataException("Invalid snapshot directory entry.");
        long total = 0;
        foreach (var entry in manifest.Files)
        {
            ct.ThrowIfCancellationRequested();
            if (entry == null || entry.Bytes < 0 || !DownloadService.IsSha256(entry.Sha256) || !seen.Add(entry.Path))
                throw new InvalidDataException("Invalid snapshot file entry.");
            var path = Resolve(Path.Combine(snapshot, "payload"), entry.Path);
            if (entry.Bytes > MaxBytes - total) throw new InvalidDataException("Snapshot exceeds its size limit.");
            total += entry.Bytes;
            if (total > MaxBytes || new FileInfo(path).Length != entry.Bytes || !Hash(path, ct).Equals(entry.Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Snapshot verification failed: " + entry.Path);
        }
        // Reject extra payload files rather than restoring unverified additions.
        var actualDirectories = new List<string>();
        var actual = EnumerateFiles(Path.Combine(snapshot, "payload"), ct, onDirectory: actualDirectories.Add).ToList();
        if (actualDirectories.Count != directories.Count || actualDirectories.Any(x => !directories.Contains(x))) throw new InvalidDataException("Snapshot directories do not match their manifest.");
        if (actual.Count != seen.Count || actual.Any(x => !seen.Contains(Path.GetRelativePath(Path.Combine(snapshot, "payload"), x))))
            throw new InvalidDataException("Snapshot payload does not match its manifest.");
        return manifest;
    }

    public static List<Snapshot> List(string root)
    {
        if (!Directory.Exists(root) || SafeStorage.HasReparsePoint(root)) return [];
        var result = new List<Snapshot>();
        List<string> dirs;
        // An unreadable container (access denied, removed meanwhile) lists as empty instead of reaching the crash handler.
        try { dirs = Directory.EnumerateDirectories(root).OrderDescending(StringComparer.OrdinalIgnoreCase).Take(500).ToList(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return []; }
        foreach (var dir in dirs)
        {
            try
            {
                var info = new FileInfo(Path.Combine(dir, MetadataName));
                if (!info.Exists || info.Length > 8L << 20 || SafeStorage.HasReparsePoint(dir)) continue;
                var data = JsonSerializer.Deserialize<Manifest>(File.ReadAllText(info.FullName));
                if (data is { Schema: 1, Files: not null } && data.Files.Count <= MaxFiles) result.Add(new(dir, data));
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
        }
        return result.OrderByDescending(x => x.Metadata.CreatedUtc).ToList();
    }

    /// <summary>Prunes only recognized snapshots in an owned backup container; always retains the newest and protected choice.</summary>
    public static List<string> Prune(string root, int keepCount = 5, long budgetBytes = 0, string? protectedSnapshot = null)
    {
        var errors = new List<string>();
        var snapshots = List(root).Where(x => System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(x.Path), @"^\d{8}-\d{6}-[a-f0-9]{8}$") && Path.IsPathFullyQualified(x.Metadata.Source ?? "")).ToList();
        var bytes = snapshots.ToDictionary(x => x.Path, x => Math.Min(MaxBytes, x.Metadata.Files.Sum(f => Math.Clamp(f.Bytes, 0, MaxBytes))));
        var total = bytes.Values.Sum(); var count = snapshots.Count;
        foreach (var snapshot in snapshots.AsEnumerable().Reverse())
        {
            if (snapshot == snapshots.FirstOrDefault() || snapshot.Path == protectedSnapshot) continue;
            if ((keepCount <= 0 || count <= keepCount) && (budgetBytes <= 0 || total <= budgetBytes)) break;
            try { SafeStorage.DeleteOwnedDirectory(snapshot.Path, root); total -= bytes[snapshot.Path]; count--; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException) { errors.Add(ex.Message); }
        }
        return errors;
    }

    public static void Restore(string snapshot, string target, CancellationToken ct = default)
    {
        var metadata = Verify(snapshot, ct);
        target = SafeStorage.Normalize(target);
        if (!string.Equals(target, SafeStorage.Normalize(metadata.Source), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("This backup belongs to another data folder.");
        if (SafeStorage.ProblemWithRegisteredDataFolder(target) is { } problem) throw new InvalidOperationException(problem);
        if (Directory.Exists(target)) Create(target, Path.GetDirectoryName(snapshot)!, "Before restore", ct);
        var staging = target + ".restore-" + Guid.NewGuid().ToString("N");
        try
        {
            var stagedDirectories = new List<string>();
            var copied = CopyBounded(Path.Combine(snapshot, "payload"), staging, ct, directories: stagedDirectories);
            if (!new HashSet<string>(stagedDirectories, StringComparer.OrdinalIgnoreCase).SetEquals(metadata.Directories)) throw new InvalidDataException("Backup directories changed while staging.");
            var expected = metadata.Files.ToDictionary(x => x.Path, StringComparer.OrdinalIgnoreCase);
            if (copied.Count != expected.Count || copied.Any(x => !expected.TryGetValue(x.Path, out var wanted) || x.Bytes != wanted.Bytes || !x.Sha256.Equals(wanted.Sha256, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidDataException("Backup changed while it was being staged.");
            ct.ThrowIfCancellationRequested();
            SafeStorage.SwapDirectory(staging, target);
        }
        finally { if (Directory.Exists(staging)) SafeStorage.DeleteOwnedDirectory(staging, Path.GetDirectoryName(target)!); }
    }

    public static string Resolve(string root, string relative)
    {
        if (string.IsNullOrWhiteSpace(relative) || Path.IsPathRooted(relative) || relative.Contains(':') ||
            relative.Replace('\\', '/').Split('/').Any(x => x is "" or "." or "..")) throw new InvalidDataException("Invalid snapshot path.");
        var result = Path.GetFullPath(Path.Combine(root, relative));
        if (!SafeStorage.IsStrictlyInside(result, root) || SafeStorage.HasReparsePoint(result)) throw new InvalidDataException("Linked or escaping snapshot path.");
        return result;
    }

    public static List<Entry> CopyBounded(string source, string destination, CancellationToken ct, Func<string, bool>? exclude = null, List<string>? directories = null)
    {
        if (Directory.Exists(destination) || SafeStorage.HasReparsePoint(source) || SafeStorage.HasReparsePoint(destination))
            throw new InvalidOperationException("A snapshot destination must be new and unlinked.");
        Directory.CreateDirectory(destination);
        var entries = new List<Entry>(); long total = 0;
        foreach (var file in EnumerateFiles(source, ct, exclude, relative => { Directory.CreateDirectory(Resolve(destination, relative)); directories?.Add(relative); }))
        {
            var relative = Path.GetRelativePath(source, file);
            var target = Resolve(destination, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            using var input = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (input.Length > MaxBytes - total) throw new InvalidDataException("Snapshot exceeds its size limit.");
            using var output = new FileStream(target, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            var buffer = new byte[81920]; int read; long length = 0;
            while ((read = input.Read(buffer)) > 0)
            {
                ct.ThrowIfCancellationRequested(); total += read; length += read;
                if (total > MaxBytes) throw new InvalidDataException("Snapshot exceeds its size limit.");
                output.Write(buffer, 0, read); hash.AppendData(buffer, 0, read);
            }
            output.Flush(flushToDisk: true);
            entries.Add(new(relative, length, Convert.ToHexString(hash.GetHashAndReset())));
        }
        return entries;
    }

    internal static IEnumerable<string> EnumerateFiles(string root, CancellationToken ct, Func<string, bool>? exclude = null, Action<string>? onDirectory = null)
    {
        var pending = new Stack<string>(); pending.Push(root); var count = 0;
        while (pending.TryPop(out var folder))
        {
            foreach (var path in Directory.EnumerateFileSystemEntries(folder))
            {
                ct.ThrowIfCancellationRequested();
                var relative = Path.GetRelativePath(root, path);
                if (exclude?.Invoke(relative) == true) continue;
                if (++count > MaxFiles) throw new InvalidDataException("Snapshot has too many entries.");
                if (File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint)) throw new InvalidOperationException("Linked files or folders cannot be snapshotted.");
                if (Directory.Exists(path)) { onDirectory?.Invoke(relative); pending.Push(path); } else yield return path;
            }
        }
    }
    internal static string Hash(string path, CancellationToken ct)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer = new byte[81920]; int read;
        while ((read = stream.Read(buffer)) > 0) { ct.ThrowIfCancellationRequested(); hash.AppendData(buffer, 0, read); }
        return Convert.ToHexString(hash.GetHashAndReset());
    }
}
