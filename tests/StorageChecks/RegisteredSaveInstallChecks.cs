// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.IO.Compression;
using SimpLoaderVI.Services;

internal static class RegisteredSaveInstallChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        Directory.CreateDirectory(root);
        var saves = Path.Combine(root, "selected", "saves"); Directory.CreateDirectory(saves);
        var storage = Path.Combine(root, "selected", "storage"); Directory.CreateDirectory(storage);
        File.WriteAllText(Path.Combine(saves, "old.sav"), "own");
        File.WriteAllText(Path.Combine(storage, "other.dat"), "untouched");
        var backups = Path.Combine(root, "backups");
        try { RegisteredSaveInstall.ValidateDistinctDestinations([saves, Path.Combine(saves, "nested")]); throw new Exception("Nested destinations accepted."); } catch (InvalidOperationException) { }
        check(true, "Nested save destinations are refused before a multi-target install.");
        try { RegisteredSaveInstall.ValidateDistinctDestinations([saves, saves.ToUpperInvariant()]); throw new Exception("Duplicate destinations accepted."); } catch (InvalidOperationException) { }
        check(true, "Case-insensitive duplicate destinations are refused.");
        RegisteredSaveInstall.ValidateDistinctDestinations([saves, storage]);
        check(true, "Distinct sibling save destinations are accepted.");
        var zip = Path.Combine(root, "kept.zip");
        using (var archive = ZipFile.Open(zip, ZipArchiveMode.Create))
        {
            using var writer = new StreamWriter(archive.CreateEntry("saves/slot.sav").Open()); writer.Write("kept");
        }
        var backup = RegisteredSaveInstall.Install(saves, zip, backups);
        check(File.ReadAllText(Path.Combine(saves, "slot.sav")) == "kept" && !File.Exists(Path.Combine(saves, "old.sav")), "Kept ZIP loads into exactly the explicit registered folder.");
        check(FolderSnapshots.Verify(backup).Source == saves && File.ReadAllText(Path.Combine(backup, "payload", "old.sav")) == "own", "Registered install keeps a verified original snapshot.");
        check(File.ReadAllText(Path.Combine(storage, "other.dat")) == "untouched", "Registered install never widens its scope to sibling storage.");
        FolderSnapshots.Restore(backup, saves);
        check(File.ReadAllText(Path.Combine(saves, "old.sav")) == "own" && FolderSnapshots.List(backups).Count == 2, "Registered install backup restores original data and backs up the replaced save.");
        var invalid = Path.Combine(root, "empty.zip"); using (ZipFile.Open(invalid, ZipArchiveMode.Create)) { }
        try { RegisteredSaveInstall.Install(saves, invalid, backups); throw new Exception("Empty save archive accepted."); } catch (InvalidDataException) { }
        check(File.ReadAllText(Path.Combine(saves, "old.sav")) == "own" && FolderSnapshots.List(backups).Count == 2, "Invalid archive preserves current saves without a misleading new backup.");
        try { RegisteredSaveInstall.Install(saves, zip, Path.Combine(saves, "bad-backups")); throw new Exception("Overlapping backup accepted."); } catch (InvalidOperationException) { }
        check(File.ReadAllText(Path.Combine(saves, "old.sav")) == "own" && !Directory.EnumerateDirectories(Path.GetDirectoryName(saves)!).Any(p => Path.GetFileName(p).StartsWith("saves.new-")), "Failed backup cannot commit the replacement and cleans staging.");
        var missing = Path.Combine(root, "missing");
        try { RegisteredSaveInstall.Install(missing, zip, backups); throw new Exception("Missing target accepted."); } catch (DirectoryNotFoundException) { }
        check(!Directory.Exists(missing), "Missing registered destination is not silently created or redirected.");
    }
}
