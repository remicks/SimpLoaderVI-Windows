// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

/// <summary>Owned runtime payloads, separate from source checkouts and mutable runner data.</summary>
public static class RuntimePackages
{
    private const string ManifestName = ".simploader-runtime.json";
    public sealed record Manifest(int Schema, string Exe, string Version, List<string> Files)
    {
        public List<FolderSnapshots.Entry>? Integrity { get; init; }
    }
    public static string Root => Path.Combine(RunnerService.EffectiveRunnersRoot, "runtimes");
    public static string DirectoryFor(RunnerProfile p) => RunnerRegistry.ValidId(p.Id) ? Path.Combine(Root, p.Id) : throw new InvalidDataException("Invalid runner ID.");
    public static string History(RunnerProfile p) => Path.Combine(RunnerService.PreviousDir(p), "packages");
    private static string Pointer(RunnerProfile p) => Path.Combine(RunnerService.PreviousDir(p), "runtime.txt");
    private static readonly HashSet<string> MutableNames = new(StringComparer.OrdinalIgnoreCase) { "data", "saves", "save-profiles", "mods", "mods.disabled", "cache", "logs", "settings", "screenshots", "captures" };
    private static readonly HashSet<string> BuildNames = new(StringComparer.OrdinalIgnoreCase) { ".git", "deps", "build", "incremental", ".fingerprint", "target", "node_modules" };
    public static bool IsMutable(string relative) => relative.Replace('\\', '/').Split('/').Any(MutableNames.Contains) ||
        new[] { ".ini", ".cfg", ".log", ".toml" }.Contains(Path.GetExtension(relative), StringComparer.OrdinalIgnoreCase) ||
        (Path.GetFileName(relative).Equals("config.json", StringComparison.OrdinalIgnoreCase) || Path.GetFileName(relative).EndsWith(".settings.json", StringComparison.OrdinalIgnoreCase)) ||
        Path.GetFileName(relative).Equals("launcher.txt", StringComparison.OrdinalIgnoreCase) || Path.GetFileName(relative).EndsWith("-settings.txt", StringComparison.OrdinalIgnoreCase);
    private static bool Excluded(string relative) => relative.Replace('\\', '/').Split('/').Any(BuildNames.Contains) ||
        Path.GetFileName(relative).Equals(ManifestName, StringComparison.OrdinalIgnoreCase) || new[] { ".pdb", ".rlib", ".rmeta", ".d", ".lib", ".exp" }.Contains(Path.GetExtension(relative), StringComparer.OrdinalIgnoreCase);

    public static Manifest? Read(string directory)
    {
        var path = Path.Combine(directory, ManifestName);
        if (!File.Exists(path)) return null;
        if (SafeStorage.HasReparsePoint(path) || new FileInfo(path).Length > 8L << 20) throw new InvalidDataException("Invalid runtime manifest.");
        var value = JsonSerializer.Deserialize<Manifest>(File.ReadAllText(path));
        if (value is not { Schema: 1 } || value.Files == null || value.Files.Count > FolderSnapshots.MaxFiles || string.IsNullOrWhiteSpace(value.Exe) || !value.Exe.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Invalid runtime manifest.");
        FolderSnapshots.Resolve(directory, value.Exe);
        foreach (var file in value.Files) FolderSnapshots.Resolve(directory, file);
        return value;
    }
    // Read() checks every listed file; the UI asks "is it installed?" many times, so the answer is kept until the
    // manifest file itself changes (size or write time). Install, restore and publish still use the full Read().
    private static readonly Dictionary<string, (long Length, DateTime Written, Manifest Value)> ReadCache = new(StringComparer.OrdinalIgnoreCase);

    private static Manifest? ReadCached(string directory)
    {
        var path = Path.Combine(directory, ManifestName);
        var info = new FileInfo(path);
        if (!info.Exists) { lock (ReadCache) ReadCache.Remove(directory); return null; }
        lock (ReadCache)
            if (ReadCache.TryGetValue(directory, out var hit) && hit.Length == info.Length && hit.Written == info.LastWriteTimeUtc) return hit.Value;
        var value = Read(directory)!;
        lock (ReadCache) ReadCache[directory] = (info.Length, info.LastWriteTimeUtc, value);
        return value;
    }

    /// <summary>Why the installed runtime cannot be used (damaged manifest, missing exe), or null when it is fine or absent.</summary>
    public static string? Problem(RunnerProfile p)
    {
        try
        {
            var dir = DirectoryFor(p); var manifest = ReadCached(dir);
            if (manifest == null) return null;
            return File.Exists(FolderSnapshots.Resolve(dir, manifest.Exe)) ? null : "its " + manifest.Exe + " is missing (antivirus may have removed it)";
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or JsonException or ArgumentException or UnauthorizedAccessException or NotSupportedException) { return ex.Message; }
    }

    /// <summary>
    /// The installed runtime's exe, or null when there is none or it cannot be used (a damaged manifest, or an exe that
    /// antivirus removed). Never throws: callers treat an unusable runtime as not installed, and a build repairs it.
    /// </summary>
    public static string? ActiveExe(RunnerProfile p)
    {
        try
        {
            var dir = DirectoryFor(p); var manifest = ReadCached(dir);
            if (manifest == null) return null;
            var exe = FolderSnapshots.Resolve(dir, manifest.Exe);
            return File.Exists(exe) ? exe : null;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or JsonException or ArgumentException or UnauthorizedAccessException or NotSupportedException) { return null; }
    }
    public static string? PreviousSnapshot(RunnerProfile p)
    {
        if (!File.Exists(Pointer(p))) return null;
        if (SafeStorage.HasReparsePoint(Pointer(p)) || new FileInfo(Pointer(p)).Length > 256) throw new InvalidDataException("Invalid runtime backup pointer.");
        var name = File.ReadAllText(Pointer(p)).Trim();
        if (name.Length == 0 || name.Any(c => !(char.IsAsciiLetterOrDigit(c) || c == '-'))) throw new InvalidDataException("Invalid runtime backup identity.");
        var path = Path.Combine(History(p), name);
        return Directory.Exists(path) ? path : null;
    }
    public static string Capture(RunnerProfile p, string exe, string version, CancellationToken ct = default)
    {
        var directory = Path.GetDirectoryName(exe)!;
        var snapshot = FolderSnapshots.Create(directory, History(p), version, ct, Excluded, Path.GetFileName(exe));
        var manifest = FolderSnapshots.Verify(snapshot, ct);
        if (!manifest.Files.Any(x => x.Path.Equals(Path.GetFileName(exe), StringComparison.OrdinalIgnoreCase))) throw new InvalidDataException("The runtime backup has no runner executable.");
        return snapshot;
    }
    public static void SetPrevious(RunnerProfile p, string snapshot)
    {
        if (!SafeStorage.IsStrictlyInside(snapshot, History(p))) throw new InvalidDataException("Invalid backup location.");
        Directory.CreateDirectory(RunnerService.PreviousDir(p));
        var temp = Pointer(p) + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try { File.WriteAllText(temp, Path.GetFileName(snapshot)); File.Move(temp, Pointer(p), overwrite: true); FolderSnapshots.Prune(History(p), 2, protectedSnapshot: snapshot); }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }

    /// <summary>Publish a complete build output; retain current settings and files outside the previous ownership manifest.</summary>
    public static void Publish(RunnerProfile p, string newExe, string version, string? currentExe, CancellationToken ct = default, FolderSnapshots.Manifest? expectedPayload = null)
    {
        if (RunnerService.StorageRootProblem is { } problem) throw new InvalidOperationException(problem);
        var destination = DirectoryFor(p);
        var staging = destination + ".new-" + Guid.NewGuid().ToString("N");
        if (SafeStorage.HasReparsePoint(destination)) throw new InvalidDataException("A linked runtime cannot be replaced.");
        try
        {
            var source = Path.GetDirectoryName(newExe)!;
            var files = FolderSnapshots.CopyBounded(source, staging, ct, Excluded);
            if (expectedPayload != null) {
                var expected = expectedPayload.Files.Where(x => !Excluded(x.Path)).ToDictionary(x => x.Path, StringComparer.OrdinalIgnoreCase);
                if (files.Count != expected.Count || files.Any(x => !expected.TryGetValue(x.Path, out var old) || x.Bytes != old.Bytes || !x.Sha256.Equals(old.Sha256, StringComparison.OrdinalIgnoreCase))) throw new InvalidDataException("Runtime backup changed during staging.");
            }
            var managed = files.Where(x => !IsMutable(x.Path)).Select(x => x.Path).ToList();
            // No usable current exe, but a runtime folder is there (damaged manifest or a removed exe): its state is kept.
            var stateDir = currentExe != null ? Path.GetDirectoryName(currentExe) : Directory.Exists(destination) ? destination : null;
            if (stateDir != null && Directory.Exists(stateDir))
            {
                var oldDir = stateDir;
                // A damaged ownership list counts as none: then only recognized state (saves, settings, mods...) is copied.
                Manifest? oldManifest;
                try { oldManifest = Read(oldDir); }
                catch (Exception ex) when (ex is IOException or InvalidDataException or JsonException or ArgumentException or UnauthorizedAccessException) { oldManifest = null; }
                // Legacy output has no ownership list. Copy only recognized state; never relocate its whole source tree.
                var oldManaged = oldManifest?.Files.ToHashSet(StringComparer.OrdinalIgnoreCase);
                var preserve = staging + ".state";
                try
                {
                    FolderSnapshots.CopyBounded(oldDir, preserve, ct, relative => Excluded(relative) ||
                        (!IsMutable(relative) && (oldManaged == null || oldManaged.Contains(relative)) && !Directory.Exists(Path.Combine(oldDir, relative))));
                    foreach (var file in Directory.EnumerateFiles(preserve, "*", SearchOption.AllDirectories))
                    {
                        ct.ThrowIfCancellationRequested(); var relative = Path.GetRelativePath(preserve, file);
                        if (!IsMutable(relative) && (oldManaged == null || oldManaged.Contains(relative))) continue;
                        if (!IsMutable(relative)) managed.RemoveAll(x => x.Equals(relative, StringComparison.OrdinalIgnoreCase));
                        var target = FolderSnapshots.Resolve(staging, relative); Directory.CreateDirectory(Path.GetDirectoryName(target)!); File.Copy(file, target, overwrite: true);
                    }
                }
                finally { if (Directory.Exists(preserve)) SafeStorage.DeleteOwnedDirectory(preserve, Root); }
            }
            var executable = Path.GetFileName(newExe);
            if (!File.Exists(Path.Combine(staging, executable))) throw new InvalidDataException("Runtime has no executable.");
            var owned = managed.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var integrity = files.Where(f => owned.Contains(f.Path)).ToList();
            File.WriteAllText(Path.Combine(staging, ManifestName), JsonSerializer.Serialize(new Manifest(1, executable, version, managed) { Integrity = integrity }));
            ct.ThrowIfCancellationRequested();
            SafeStorage.SwapDirectory(staging, destination);
        }
        finally { if (Directory.Exists(staging)) SafeStorage.DeleteOwnedDirectory(staging, Root); }
    }
    public static string Restore(RunnerProfile p, string currentExe, string currentVersion, CancellationToken ct = default)
    {
        var snapshot = PreviousSnapshot(p) ?? throw new FileNotFoundException("No complete runtime backup is available.");
        var metadata = FolderSnapshots.Verify(snapshot, ct);
        var exeName = metadata.EntryPoint ?? Path.GetFileName(currentExe);
        if (RunnerRegistry.ExecutableProblem(exeName) != null || Path.GetFileName(exeName) != exeName) throw new InvalidDataException("Invalid runtime entry point.");
        var previousExe = FolderSnapshots.Resolve(Path.Combine(snapshot, "payload"), exeName);
        if (!File.Exists(previousExe)) throw new InvalidDataException("The previous runtime uses another executable; select its matching runner entry.");
        var current = Capture(p, currentExe, currentVersion, ct);
        Publish(p, previousExe, metadata.Description, currentExe, ct, metadata);
        SetPrevious(p, current);
        return metadata.Description;
    }
}
