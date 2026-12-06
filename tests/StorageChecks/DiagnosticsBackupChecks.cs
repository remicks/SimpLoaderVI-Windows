// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.IO.Compression;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class DiagnosticsBackupChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        Directory.CreateDirectory(root);
        var configPath = Path.Combine(root, "config.json");
        var launchPath = Path.Combine(root, "launch-options.json");
        var service = new ConfigService(configPath);
        service.Save(new AppConfig { UiFont = "Tahoma" }); File.WriteAllText(launchPath, "{\"runners\":{}}");
        var oldConfig = File.ReadAllText(configPath); var oldLaunch = File.ReadAllText(launchPath);
        File.SetAttributes(launchPath, FileAttributes.ReadOnly);
        try
        {
            var failed = false;
            try { SettingsTransaction.Commit(root, new AppConfig { UiFont = "Calibri" }, "{\"runners\":{\"fixture\":{}}}"); }
            catch (IOException) { failed = true; }
            catch (UnauthorizedAccessException) { failed = true; }
            check(failed && File.ReadAllText(configPath) == oldConfig && File.ReadAllText(launchPath) == oldLaunch,
                "Failure replacing launch options must leave both original settings files intact.");
        }
        finally { File.SetAttributes(launchPath, FileAttributes.Normal); }
        check(SettingsTransaction.Recover(root) == null, "Interrupted settings import must be recoverable after the file becomes writable.");
        SettingsTransaction.Commit(root, new AppConfig { UiFont = "Calibri" }, "{\"runners\":{\"fixture\":{}}}");
        check(File.ReadAllText(configPath).Contains("Calibri") && File.ReadAllText(launchPath).Contains("fixture"), "A committed import must replace both files.");

        using (var held = SettingsTransaction.TryEnter(root))
        {
            check(held != null && !Task.Run(() => { using var other = SettingsTransaction.TryEnter(root); return other != null; }).GetAwaiter().GetResult(),
                "Settings transactions must exclude another thread/window.");
        }
        var recovery = Path.Combine(root, "settings-import-pending"); Directory.CreateDirectory(recovery);
        File.WriteAllText(Path.Combine(recovery, "journal.json"), "{}");
        check(SettingsTransaction.Recover(root) != null && Directory.Exists(recovery), "An invalid import journal must preserve recovery files.");
        SafeStorage.DeleteOwnedDirectory(recovery, root);

        var zip = Path.Combine(root, "preferences.zip");
        var settings = new AppConfig { UiFont = "Tahoma", GameFolder = root };
        settings.LocalLoaders.Add(new LocalLoader { Id = "private", FilePath = Path.Combine(root, "private.exe"), Arguments = ["private-value"] });
        SettingsTransfer.Export(settings, launchPath, zip, new SettingsTransfer.ExportOptions());
        using (var archive = ZipFile.OpenRead(zip))
        {
            check(archive.GetEntry(SettingsTransfer.LaunchOptionsName) == null, "A preference-only export must omit launch options.");
            using var reader = new StreamReader(archive.GetEntry(SettingsTransfer.ConfigName)!.Open());
            var text = reader.ReadToEnd();
            check(!text.Contains("private.exe") && !text.Contains("private-value"), "Preference-only export must not contain loader paths or arguments.");
        }
        var current = new AppConfig { GameFolder = root, UiFont = "Calibri" };
        var imported = SettingsTransfer.Import(zip, current);
        check(imported.Config.GameFolder == root && imported.Config.UiFont == "Tahoma", "Selective import must keep omitted local paths and apply included preferences.");

        var title = Path.Combine(root, "data", "TITLE"); var saves = Path.Combine(title, "saves"); Directory.CreateDirectory(saves);
        File.WriteAllText(Path.Combine(saves, "same.sav"), "same");
        var backup = SaveBackups.CreateVerified(saves, DateTime.Now)!;
        File.WriteAllText(Path.Combine(saves, "same.sav"), "changed"); File.WriteAllText(Path.Combine(saves, "new.sav"), "new");
        var changes = SaveBackups.DescribeChanges(backup, saves, CancellationToken.None);
        check(changes.Any(x => x.Contains("Changed: same.sav")) && changes.Any(x => x.Contains("Only in current saves: new.sav")), "Backup preview must identify changed and added files.");
        var keep = SaveBackups.RetentionCount; var budget = SaveBackups.RetentionBytes;
        try
        {
            SaveBackups.RetentionCount = 2; SaveBackups.RetentionBytes = 1;
            SaveBackups.CreateVerified(saves, DateTime.Now.AddSeconds(1));
            var newest = SaveBackups.CreateVerified(saves, DateTime.Now.AddSeconds(2))!;
            SaveBackups.SetPinned(SaveBackups.List(saves).Single(x => x.Path == backup), true);
            SaveBackups.Prune(saves, homes: [Path.Combine(root, "data")]);
            var left = SaveBackups.List(saves);
            check(left.Count == 2 && left.Any(x => x.IsPinned) && Directory.Exists(newest), "Budget pruning must retain pinned and newest backups even when over budget.");
        }
        finally { SaveBackups.RetentionCount = keep; SaveBackups.RetentionBytes = budget; }

        var profileTitle = Path.Combine(root, "profile-data", "TITLE2");
        var profileSaves = SaveLibrary.ProfileSaves(profileTitle, "Fixture"); Directory.CreateDirectory(profileSaves);
        File.WriteAllText(Path.Combine(profileSaves, "progress.sav"), "one");
        var profileBackup = SaveLibrary.BackupProfile(profileTitle, "Fixture", DateTimeOffset.Now)!;
        var listed = SaveLibrary.ProfileBackups(Path.Combine(root, "profile-data"));
        check(listed.Count == 1 && listed[0].Backup.ProfileName == "Fixture" && listed[0].Backup.SavesPath == profileSaves,
            "ReVIctory backup browser must retain the exact title/profile destination.");
        File.WriteAllText(Path.Combine(profileSaves, "progress.sav"), "two");
        SaveLibrary.BackupProfile(profileTitle, "Fixture", DateTimeOffset.Now.AddSeconds(1));
        SaveLibrary.CopySaves(profileBackup, profileSaves);
        check(File.ReadAllText(Path.Combine(profileSaves, "progress.sav")) == "one" && SaveLibrary.ProfileBackups(Path.Combine(root, "profile-data")).Count == 2,
            "A profile restore must preserve both the source backup and the newly backed-up current saves.");
    }
}
