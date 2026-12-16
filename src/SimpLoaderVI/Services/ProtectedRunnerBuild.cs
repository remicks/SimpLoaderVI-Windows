// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

/// <summary>One explicit checkpoint per managed source runner, outside automatic rotation.</summary>
public static class ProtectedRunnerBuild
{
    public static string Root => Path.Combine(RunnerService.EffectiveRunnersRoot, "protected-runtimes");
    private static string Slot(RunnerProfile profile) => RunnerRegistry.ValidId(profile.Id)
        ? Path.Combine(Root, profile.Id) : throw new InvalidDataException("Invalid runner identity.");

    private static (string Directory, RuntimePackages.Manifest Manifest) Managed(RunnerProfile profile)
    {
        if (profile.IsLocalLoader || profile.IsNativeRepository) throw new InvalidDataException("Protection currently supports managed source builds only.");
        if (RunnerService.StorageRootProblem is { } problem) throw new InvalidOperationException(problem);
        var directory = RuntimePackages.DirectoryFor(profile);
        var manifest = RuntimePackages.Read(directory) ?? throw new InvalidDataException("No verified managed-runtime ownership list. Manual and legacy builds are not supported.");
        if (string.IsNullOrWhiteSpace(manifest.Version) || manifest.Version.Length > 128 || manifest.Version.Any(char.IsControl) ||
            RunnerRegistry.ExecutableProblem(manifest.Exe) != null || Path.GetFileName(manifest.Exe) != manifest.Exe)
            throw new InvalidDataException("Missing or invalid managed runtime version or entry point.");
        var owned = FileSet(manifest.Files, manifest.Exe);
        if (manifest.Integrity is not { } integrity || integrity.Count != owned.Count ||
            integrity.Any(e => e is null || e.Bytes < 1 || !DownloadService.IsSha256(e.Sha256)) ||
            !owned.SetEquals(integrity.Select(e => e.Path)))
            throw new InvalidDataException("This runtime has no verified build-time file digests. Use the normal managed rebuild to enable protection.");
        return (directory, manifest);
    }

    private static HashSet<string> FileSet(IEnumerable<string> paths, string executable)
    {
        var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var path in paths)
        {
            if (RuntimePackages.IsMutable(path) || !new[] { ".exe", ".dll", ".spv", ".dxil", ".cso" }.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase) ||
                !result.Add(path))
                throw new InvalidDataException("Runtime inventory includes an unsupported, mutable or duplicate file. Nothing was changed.");
        }
        if (!result.Contains(executable)) throw new InvalidDataException("Inventory does not own the executable.");
        return result;
    }

    public static bool Available(RunnerProfile profile) => !profile.IsLocalLoader && !profile.IsNativeRepository && RuntimePackages.ActiveExe(profile) is not null;
    public static bool HasSlot(RunnerProfile profile) => Directory.Exists(Slot(profile));
    public static string CheckpointIdentity(RunnerProfile profile)
    {
        if (!HasSlot(profile)) return "";
        var metadata = Path.Combine(Slot(profile), "snapshot.json");
        if (SafeStorage.HasReparsePoint(metadata) || new FileInfo(metadata).Length > 8L << 20)
            throw new InvalidDataException("Protected checkpoint metadata cannot be verified.");
        return FolderSnapshots.Hash(metadata, CancellationToken.None);
    }
    public static string? Version(RunnerProfile profile)
    {
        // This is only a label; do not treat unverified status as authority to restore.
        var slot = Slot(profile);
        if (!Directory.Exists(slot)) return null;
        var file = Path.Combine(slot, "snapshot.json");
        try
        {
            if (SafeStorage.HasReparsePoint(file) || new FileInfo(file).Length > 8L << 20) return null;
            var version = JsonSerializer.Deserialize<FolderSnapshots.Manifest>(File.ReadAllText(file))?.Description;
            return version is { Length: > 0 and <= 128 } && !version.Any(char.IsControl) ? version : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { return null; }
    }

    public static string Protect(RunnerProfile profile, string? expectedProtectedVersion, CancellationToken token = default)
    {
        var (source, managed) = Managed(profile);
        var slot = Slot(profile);
        if (HasSlot(profile) && (expectedProtectedVersion == null || Version(profile) != expectedProtectedVersion))
            throw new InvalidDataException("Protected slot changed or is damaged. This operation will not replace it.");
        if (!HasSlot(profile) && expectedProtectedVersion != null) throw new InvalidDataException("Protected slot changed.");
        if (!Directory.Exists(slot) && Directory.Exists(Root) && Directory.EnumerateFileSystemEntries(Root).Take(12).Count() >= 12)
            throw new InvalidDataException("The protected-build storage already contains twelve entries. No existing checkpoint was removed.");
        var keep = FileSet(managed.Files, managed.Exe);
        var folders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var integrity = managed.Integrity!.ToDictionary(x => x.Path, StringComparer.OrdinalIgnoreCase);
        long size = 0;
        foreach (var relative in keep)
        {
            var target = FolderSnapshots.Resolve(source, relative);
            if (!File.Exists(target)) throw new FileNotFoundException("A declared runtime file is missing.");
            long bytes = new FileInfo(target).Length;
            if (bytes != integrity[relative].Bytes || bytes > (512L << 20) - size)
                throw new InvalidDataException("Runtime differs from its build inventory or exceeds the 512 MiB protected-copy limit.");
            size += bytes;
            for (var parent = Path.GetDirectoryName(relative); !string.IsNullOrEmpty(parent); parent = Path.GetDirectoryName(parent))
                folders.Add(parent);
        }

        var stagingRoot = Path.Combine(Root, ".stage-" + Guid.NewGuid().ToString("N"));
        try
        {
            var staged = FolderSnapshots.Create(source, stagingRoot, managed.Version, token,
                relative => !keep.Contains(relative) && !folders.Contains(relative), managed.Exe);
            var snapshot = FolderSnapshots.Verify(staged, token);
            if (!keep.SetEquals(snapshot.Files.Select(x => x.Path)) || !folders.SetEquals(snapshot.Directories) ||
                snapshot.Files.Any(f => f.Bytes != integrity[f.Path].Bytes || !f.Sha256.Equals(integrity[f.Path].Sha256, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidDataException("Staged build does not match the owned inventory.");
            foreach (var entry in snapshot.Files)
            {
                var live = FolderSnapshots.Resolve(source, entry.Path);
                if (new FileInfo(live).Length != entry.Bytes || FolderSnapshots.Hash(live, token) != entry.Sha256)
                    throw new InvalidDataException("Runtime files changed while preparing the protected copy.");
            }
            var again = RuntimePackages.Read(source);
            if (again is null || again.Version != managed.Version || again.Exe != managed.Exe || !again.Files.SequenceEqual(managed.Files) || again.Integrity == null || !again.Integrity.SequenceEqual(managed.Integrity!) ||
                Version(profile) != expectedProtectedVersion || (HasSlot(profile) && expectedProtectedVersion is null))
                throw new InvalidDataException("Runtime or checkpoint changed while preparing the protected copy.");
            token.ThrowIfCancellationRequested();
            SafeStorage.SwapDirectory(staged, slot);
            return managed.Version;
        }
        finally
        {
            if (Directory.Exists(stagingRoot)) SafeStorage.DeleteOwnedDirectory(stagingRoot, Root);
        }
    }

    public static string Restore(RunnerProfile profile, string expectedVersion, CancellationToken token = default)
    {
        var (source, current) = Managed(profile);
        var metadata = FolderSnapshots.Verify(Slot(profile), token);
        if (metadata.Source != source || metadata.EntryPoint != current.Exe || metadata.Description != expectedVersion)
            throw new InvalidDataException("The protected checkpoint does not match the reviewed runner, path, entry point or version.");
        var reviewed = FileSet(metadata.Files.Select(f => f.Path), current.Exe);
        var parents = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in reviewed)
            for (var parent = Path.GetDirectoryName(file); !string.IsNullOrEmpty(parent); parent = Path.GetDirectoryName(parent)) parents.Add(parent);
        if (!parents.SetEquals(metadata.Directories) || metadata.Files.Sum(f => f.Bytes) > (512L << 20))
            throw new InvalidDataException("Protected inventory contains unexpected directories or exceeds its size limit.");
        var existing = FileSet(current.Files, current.Exe);
        if (!reviewed.SetEquals(existing)) throw new InvalidDataException("The current and protected runtime inventories differ. Use the normal reviewed repair or change-version flow.");
        var currentFiles = current.Integrity!.ToDictionary(f => f.Path, StringComparer.OrdinalIgnoreCase);
        var currentFolders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var relative in existing)
        {
            var file = FolderSnapshots.Resolve(source, relative);
            var wanted = currentFiles[relative];
            if (new FileInfo(file).Length != wanted.Bytes || !FolderSnapshots.Hash(file, token).Equals(wanted.Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The current managed runtime was modified. Restore would replace user changes.");
            for (var parent = Path.GetDirectoryName(relative); !string.IsNullOrEmpty(parent); parent = Path.GetDirectoryName(parent)) currentFolders.Add(parent);
        }
        var currentExe = FolderSnapshots.Resolve(source, current.Exe);
        var checkpointExe = FolderSnapshots.Resolve(Path.Combine(Slot(profile), "payload"), current.Exe);
        var undo = FolderSnapshots.Create(source, RuntimePackages.History(profile), current.Version, token,
            path => !existing.Contains(path) && !currentFolders.Contains(path), current.Exe);
        bool applied = false;
        try
        {
            var undoManifest = FolderSnapshots.Verify(undo, token);
            if (!existing.SetEquals(undoManifest.Files.Select(x => x.Path)) ||
                undoManifest.Files.Any(f => f.Bytes != currentFiles[f.Path].Bytes || !f.Sha256.Equals(currentFiles[f.Path].Sha256, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidDataException("The current runtime changed while creating the undo copy.");
            RuntimePackages.Publish(profile, checkpointExe, metadata.Description, currentExe, token, metadata);
            applied = true;
            try { RuntimePackages.SetPrevious(profile, undo); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            { throw new IOException("The protected build is installed, but its undo pointer could not be saved. The undo files were retained at " + undo, ex); }
        }
        finally
        {
            if (!applied && Directory.Exists(undo)) SafeStorage.DeleteOwnedDirectory(undo, RuntimePackages.History(profile));
        }
        return metadata.Description;
    }
}
