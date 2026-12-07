// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.IO.Compression;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class RunnerDataProtectionChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        Directory.CreateDirectory(root);
        var mods = Path.Combine(root, "mods"); var saves = mods + ".disabled";
        Directory.CreateDirectory(mods); Directory.CreateDirectory(saves);
        var original = Path.Combine(saves, "save.dat"); File.WriteAllText(original, "preserve me");
        File.WriteAllText(Path.Combine(mods, "test.dll"), "mod");
        var paths = new[] { new RunnerDataPaths { Mods = mods }, new RunnerDataPaths { Saves = saves } };
        check(SafeStorage.ProblemWithRunnerDataLocations(paths) != null, "Disabled-mod sibling must not be registered as another runner's saves.");
        check(SafeStorage.ProblemWithRunnerDataLocations(new[] { new RunnerDataPaths { Saves = Path.Combine(saves, "nested"), Mods = mods } }) != null, "Nested saves inside disabled mods must also be refused.");
        check(SafeStorage.ProblemWithRunnerDataLocations(new[] { new RunnerDataPaths { Saves = root, Mods = mods } }) != null, "Mod folders inside saves must be refused.");
        check(SafeStorage.ProblemWithRunnerDataLocations(new[] { new RunnerDataPaths { Saves = Path.Combine(root, "safe-saves"), Mods = mods } }) == null, "Separate siblings must remain supported.");
        SafeStorage.ProtectRegisteredDataFolders(new[] { mods, saves }, new[] { saves });
        try
        {
            check(SafeStorage.ProblemWithModFolder(mods) != null, "Previously saved conflicting locations must be guarded at operation time.");
            var refused = false;
            try { SimpLoaderVI.MainWindow.SetModEnabled(mods, "test.dll", false, new[] { root }); } catch (InvalidOperationException) { refused = true; }
            check(refused && File.Exists(Path.Combine(mods, "test.dll")), "Turning off mods must refuse an overlapping saves folder without moving files.");
            check(SimpLoaderVI.MainWindow.ImportMods(mods, new[] { original }, true, new[] { root }).Errors.Count > 0, "Mod imports must refuse the conflicting location.");
            refused = false;
            try { ModSets.Scan(mods, new[] { root }); } catch (InvalidOperationException) { refused = true; }
            check(refused && File.ReadAllText(original) == "preserve me", "Mod set operations must preserve overlapping save files.");
        }
        finally { SafeStorage.ProtectRegisteredDataFolders(Array.Empty<string>()); }
        var config = new AppConfig { LibrarySearch = "private-search-fixture", LibrarySelectedKey = "loader:private", NamedModSets = new() { new NamedModSet { Name = "private-modset", States = new() { ["private-mod.dll"] = true } } } };
        var zip = Path.Combine(root, "preferences.zip");
        SettingsTransfer.Export(config, Path.Combine(root, "absent.json"), zip, new());
        using (var archive = ZipFile.OpenRead(zip))
        using (var reader = new StreamReader(archive.GetEntry(SettingsTransfer.ConfigName)!.Open()))
        {
            var text = reader.ReadToEnd();
            check(!text.Contains("private-search-fixture") && !text.Contains("private-modset") && !text.Contains("private-mod.dll") && !text.Contains("loader:private"), "Preferences exports must omit local search/selection history and private mod metadata.");
        }
        var legacy = Path.Combine(root, "legacy.zip");
        using (var archive = ZipFile.Open(legacy, ZipArchiveMode.Create))
        {
            void Write(string name, string text) { using var writer = new StreamWriter(archive.CreateEntry(name).Open()); writer.Write(text); }
            Write(SettingsTransfer.ManifestName, System.Text.Json.JsonSerializer.Serialize(new { Product = ProductInfo.Name, Format = 2, IncludedProperties = new[] { "NamedModSets", "LibrarySearch", "LibrarySelectedKey" } }));
            Write(SettingsTransfer.ConfigName, System.Text.Json.JsonSerializer.Serialize(new AppConfig()));
        }
        var oldImport = SettingsTransfer.Import(legacy, config).Config;
        check(oldImport.NamedModSets.Count == 1 && oldImport.LibrarySearch == config.LibrarySearch, "Older exports must not erase private mod sets or search state.");
        var incoming = new AppConfig { RunnerDataLocations = new() { ["runner:new"] = new() { Mods = mods } } };
        var current = new AppConfig { RunnerDataLocations = new() { ["loader:existing"] = new() { Saves = saves } } };
        var unsafeZip = Path.Combine(root, "locations.zip");
        SettingsTransfer.Export(incoming, Path.Combine(root, "absent.json"), unsafeZip, new(IncludePaths: true));
        var folderImport = SettingsTransfer.Import(unsafeZip, current);
        check(!folderImport.Config.RunnerDataLocations.ContainsKey("runner:new") && folderImport.Config.RunnerDataLocations.ContainsKey("loader:existing"), "Import must refuse derived-folder conflicts and preserve existing save registrations.");
        check(SettingsTransfer.Import(zip, config).Config.NamedModSets.Count == 1, "Preferences imports must preserve existing named mod sets.");
        var emptyZip = Path.Combine(root, "empty.zip"); SettingsTransfer.Export(new AppConfig(), Path.Combine(root, "absent.json"), emptyZip, new());
        var merged = SettingsTransfer.Import(emptyZip, config).Config;
        check(merged.NamedModSets.Count == 1 && merged.LibrarySearch == config.LibrarySearch && merged.LibrarySelectedKey == config.LibrarySelectedKey, "Empty preferences must not erase private local metadata.");
    }
}
