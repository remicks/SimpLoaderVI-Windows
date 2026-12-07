// SPDX-License-Identifier: GPL-3.0-only
using System.IO;

namespace SimpLoaderVI.Services;

/// <summary>Release providers that replace a single executable keep exactly that payload, never the surrounding game tree.</summary>
public static class PrebuiltRollback
{
    public static string Root(string id, string? storageRoot = null) => RunnerRegistry.ValidId(id) ? Path.Combine(storageRoot ?? Paths.Root, "previous-downloads", id) : throw new InvalidDataException("Invalid provider identity.");
    public static FolderSnapshots.Snapshot? Previous(string id, string exe, string? storageRoot = null, string? currentSha256 = null) => FolderSnapshots.List(Root(id, storageRoot)).FirstOrDefault(x =>
        string.Equals(x.Metadata.Source, Path.GetDirectoryName(Path.GetFullPath(exe)), StringComparison.OrdinalIgnoreCase) && x.Metadata.Files.Count == 1 && x.Metadata.Files[0].Path.Equals(Path.GetFileName(exe), StringComparison.OrdinalIgnoreCase) && (currentSha256 == null || !x.Metadata.Files[0].Sha256.Equals(currentSha256, StringComparison.OrdinalIgnoreCase)));
    public static string? Keep(string id, string exe, string version, CancellationToken ct = default, string? storageRoot = null)
    {
        if (!File.Exists(exe)) return null;
        var name = Path.GetFileName(exe);
        var snapshot = FolderSnapshots.Create(Path.GetDirectoryName(exe)!, Root(id, storageRoot), version, ct, relative => !relative.Equals(name, StringComparison.OrdinalIgnoreCase));
        FolderSnapshots.Prune(Root(id, storageRoot), 3, protectedSnapshot: snapshot);
        return snapshot;
    }
    public static string Restore(string id, string exe, string version, CancellationToken ct = default, string? storageRoot = null)
    {
        if (SafeStorage.HasReparsePoint(exe)) throw new InvalidDataException("A linked release cannot be restored.");
        var currentHash = File.Exists(exe) ? DownloadService.Sha256FileAsync(exe, ct).GetAwaiter().GetResult() : null;
        var snapshot = Previous(id, exe, storageRoot, currentHash) ?? throw new FileNotFoundException("No previous release for this installation folder.");
        var metadata = FolderSnapshots.Verify(snapshot.Path, ct);
        if (metadata.Files.Count != 1 || !metadata.Files[0].Path.Equals(Path.GetFileName(exe), StringComparison.OrdinalIgnoreCase) || metadata.Directories.Count != 0)
            throw new InvalidDataException("The backup contains an unexpected release payload.");
        Keep(id, exe, version, ct, storageRoot);
        var staged = exe + ".restore-" + Guid.NewGuid().ToString("N");
        try
        {
            File.Copy(Path.Combine(snapshot.Path, "payload", metadata.Files[0].Path), staged);
            if (!DownloadService.Sha256FileAsync(staged, ct).GetAwaiter().GetResult().Equals(metadata.Files[0].Sha256, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("The backup changed during restore.");
            ct.ThrowIfCancellationRequested(); File.Move(staged, exe, overwrite: true);
            // The restored snapshot becomes an older choice; the just-replaced version remains the newest undo choice.
            return metadata.Description;
        }
        finally { if (File.Exists(staged)) File.Delete(staged); }
    }
}
