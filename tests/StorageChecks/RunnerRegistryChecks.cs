// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class RunnerRegistryChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        Directory.CreateDirectory(root);
        var template = new RunnerProfile { Id = "custom", Name = "Custom Runner 1", Exe = @"target\release\victory.exe", BuildCommands = ["cargo build --release"] };
        var catalog = new[] { template, RunnerRegistry.Clone(template), new RunnerProfile { Id = "sandbar", Name = "Built-in", Exe = @"target\release\victory.exe" } };
        catalog[1].Id = "custom2";
        var config = new AppConfig { CustomRunnerGitUrl = "https://github.com/example/runner", CustomRunnerNames = new() { ["custom"] = "Old identity" }, TrustedSources = ["custom"], InstalledVersions = new() { ["custom"] = "abc1234" } };
        var migrated = RunnerRegistry.ManagedProfiles(config, catalog);
        check(migrated.Count == 2 && config.CustomRunnerProfiles.Single().Id == "custom" && migrated.First(x => x.Id == "custom").Name == "Old identity", "configured legacy slot migrates with stable ID and name; empty stock slots disappear");
        RunnerRegistry.ManagedProfiles(config, catalog);
        check(config.CustomRunnerProfiles.Count == 1 && config.TrustedSources.Contains("custom") && config.InstalledVersions["custom"] == "abc1234", "migration idempotent and preserves trust/version keys");
        config.RemovedRunnerIds.Add("custom"); config.CustomRunnerProfiles.Clear();
        check(RunnerRegistry.ManagedProfiles(config, catalog).All(x => x.Id != "custom"), "removed legacy registration is not resurrected");
        for (var i = 0; i < 128; i++) config.CustomRunnerProfiles.Add(RunnerRegistry.CreateCustom(template, "Runner " + i, "https://github.com/example/project" + i));
        var profiles = RunnerRegistry.ManagedProfiles(config, catalog);
        check(profiles.Count == 129 && profiles.Select(x => x.Id).Distinct().Count() == profiles.Count, "custom repository registrations have no three-slot limit");
        check(template.Id == "custom" && template.GitUrl == "", "template remains unchanged");
        var before = config.CustomRunnerProfiles.Count;
        config.CustomRunnerProfiles.Add(new RunnerProfile { Id = "../escape", Name = "invalid", Exe = "game.exe" });
        config.CustomRunnerProfiles.Add(new RunnerProfile { Id = config.CustomRunnerProfiles[0].Id, Name = "duplicate", Exe = "game.exe" });
        var issues = new List<string>();
        var safe = RunnerRegistry.ManagedProfiles(config, catalog, issues.Add);
        check(issues.Count == 2 && config.CustomRunnerProfiles.Count == before + 2 && safe.All(x => RunnerRegistry.ValidId(x.Id)), "invalid/duplicate records are preserved but never used as source paths");
        var loader = new LocalLoader { Id = "stable-local", Name = "Local entry", FilePath = @"C:\fixtures\loader.exe" };
        var library = RunnerRegistry.LibraryProfiles(safe, [loader]);
        check(library.Last().LocalLoader == loader && RunnerRegistry.Key(library.Last()) == "loader:stable-local" && !library.Last().IsCustom, "one library includes local entries with distinct stable identities");
        foreach (var bad in new[] { "../x.exe", @"C:\x.exe", @"target\..\x.exe", "file.cmd", "a:stream.exe" })
            check(RunnerRegistry.ExecutableProblem(bad) != null, "escaping or non-executable artifact rejected");
        var saved = Path.Combine(root, "config.json"); var service = new ConfigService(saved);
        check(service.Save(config), "registry config written in fixture");
        var roundTrip = service.Load();
        check(roundTrip.CustomRunnerProfiles.Count == config.CustomRunnerProfiles.Count && roundTrip.RemovedRunnerIds.Contains("custom"), "registry and migration tombstones survive config round trip");
        config.RunnerDataLocations["loader:stable-local"] = new RunnerDataPaths { Saves = Path.Combine(root, "private-folder") };
        var privateZip = Path.Combine(root, "public-settings.zip");
        SettingsTransfer.Export(config, Path.Combine(root, "missing-launch.json"), privateZip, new SettingsTransfer.ExportOptions());
        using (var archive = System.IO.Compression.ZipFile.OpenRead(privateZip))
        using (var reader = new StreamReader(archive.Entries.First(x => x.Name == "config.json").Open()))
        {
            var text = reader.ReadToEnd();
            check(!text.Contains("private-folder") && !text.Contains("example/project"), "private runner definitions and registered folders excluded by default export");
        }
        var source = Path.Combine(root, "registered-saves"); Directory.CreateDirectory(Path.Combine(source, "empty-slot"));
        File.WriteAllText(Path.Combine(source, "slot.dat"), "original");
        var snapshots = Path.Combine(root, "backups");
        var backup = FolderSnapshots.Create(source, snapshots, "fixture");
        check(FolderSnapshots.Verify(backup).Files.Count == 1 && Directory.Exists(Path.Combine(backup, "payload", "empty-slot")), "snapshot verifies file hashes and empty folders");
        File.WriteAllText(Path.Combine(source, "slot.dat"), "new progress");
        FolderSnapshots.Restore(backup, source);
        check(File.ReadAllText(Path.Combine(source, "slot.dat")) == "original" && FolderSnapshots.List(snapshots).Count == 2, "restore stages replacement and keeps current progress in a new backup");
        var beforeRestore = FolderSnapshots.List(snapshots).First(x => x.Metadata.Description == "Before restore");
        check(File.ReadAllText(Path.Combine(beforeRestore.Path, "payload", "slot.dat")) == "new progress", "before-restore backup contains the actual replaced progress");
        File.WriteAllText(Path.Combine(backup, "payload", "slot.dat"), "tampered");
        try { FolderSnapshots.Restore(backup, source); throw new Exception("tampered snapshot accepted"); }
        catch (InvalidDataException) { check(File.ReadAllText(Path.Combine(source, "slot.dat")) == "original", "tampered snapshot leaves current saves untouched"); }
        try { FolderSnapshots.Resolve(root, "../escape"); throw new Exception("snapshot path escaped"); }
        catch (InvalidDataException) { check(true, "snapshot traversal rejected"); }
        try
        {
            SafeStorage.ProtectRegisteredDataFolders([source]);
            check(SafeStorage.ProblemWithOwnedDelete(source, root) != null, "registered data protected from owned cleanup");
            check(SafeStorage.ProblemWithRegisteredDataFolder(Path.GetPathRoot(root)) != null, "drive root cannot be a registered data folder");
        }
        finally { SafeStorage.ProtectRegisteredDataFolders([]); }
    }
}
