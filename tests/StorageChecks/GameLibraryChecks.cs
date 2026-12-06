// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.IO.Compression;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;
internal static class GameLibraryChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        Directory.CreateDirectory(root);
        var path = Path.Combine(root, "game-library.json");
        var store = new GameLibraryStore(path);
        check(store.Problem == null && store.Data.Profiles.Count == 0 && !File.Exists(path), "Loading absent library must not write or launch anything.");
        var exe = Path.Combine(root, "game.exe"); File.WriteAllText(exe, "not executable");
        var p = new GameSetup { Name = "Fixture", RunnerId = "fixture", GameFolder = root, GameExe = exe, SaveTitles = new() { ["fixture"] = "TITLE" }, Options = new() { ExtraArgs = "--fixture", Env = new() { ["FIXTURE"] = "yes" } } };
        var next = store.Copy(); next.Profiles.Add(p); next.Favorites.Add("runner:fixture"); next.Favorites.Add("loader:stable-id");
        check(store.Save(next), "Profile and favorites save failed.");
        var loaded = new GameLibraryStore(path);
        check(loaded.Data.Profiles.Single().Id == p.Id && loaded.Data.Profiles[0].Options.Env["FIXTURE"] == "yes" && loaded.Data.Profiles[0].SaveTitles["fixture"] == "TITLE", "Profile snapshot round trip lost data.");
        check(GameLibraryStore.ApplyProblem(p, ["fixture"]) == null, "Existing profile paths rejected.");
        check(GameLibraryStore.ApplyProblem(p, ["other"]) != null, "Unknown runner must not be used.");
        p.GameExe = Path.Combine(root, "missing.exe"); check(GameLibraryStore.ApplyProblem(p, ["fixture"]) != null, "Missing game must not be launched."); p.GameExe = exe;
        var second = store.Copy(); second.Profiles.Add(new() { Name = "Second", RunnerId = "fixture", GameFolder = root, GameExe = exe });
        check(store.Save(second) && File.Exists(path + ".previous"), "Previous good library must survive replacement.");
        var merged = GameLibraryStore.Merge(store.Data, new() { Profiles = [new() { Name = "Imported", RunnerId = "unavailable", GameFolder = "missing", GameExe = "missing" }] });
        check(merged.Profiles.Count == 3 && store.Data.Profiles.Count == 2 && merged.Favorites.Contains("loader:stable-id"), "Import merge must preserve local data and remain inactive.");
        var original = File.ReadAllText(path); File.WriteAllText(path, "{\"Format\":99}");
        var newer = new GameLibraryStore(path);
        check(newer.Problem != null && !newer.Save(new()) && File.ReadAllText(path) == "{\"Format\":99}", "Newer libraries must remain untouched and read-only.");
        File.WriteAllText(path, "invalid"); var invalid = new GameLibraryStore(path);
        check(invalid.Problem != null && !invalid.Save(new()) && File.ReadAllText(path) == "invalid", "Damaged library must remain untouched."); File.WriteAllText(path, original);
        var bad = store.Copy(); bad.Profiles[0].Options.ExtraArgs = "& unsafe";
        bool refused = false; try { GameLibraryStore.Serialize(bad); } catch (InvalidDataException) { refused = true; }
        check(refused, "Unsafe imported launch arguments must be rejected.");
        bad = store.Copy(); bad.Profiles[0].SaveTitles["fixture"] = "../escape"; refused = false;
        try { GameLibraryStore.Serialize(bad); } catch (InvalidDataException) { refused = true; } check(refused, "Saved title traversal must be rejected.");
        var zip = Path.Combine(root, "preferences.zip"); var launch = Path.Combine(root, "launch-options.json"); File.WriteAllText(launch, "{\"runners\":{}}");
        SettingsTransfer.Export(new(), launch, zip, new(), path);
        using (var archive = ZipFile.OpenRead(zip)) check(archive.GetEntry("game-library.json") == null, "Default export must not contain private profiles.");
        var full = Path.Combine(root, "profiles.zip"); SettingsTransfer.Export(new(), launch, full, new(IncludeGameLibrary: true), path);
        var imported = SettingsTransfer.Import(full, new()); check(imported.GameLibraryJson != null && GameLibraryStore.Parse(imported.GameLibraryJson).Profiles.Count == 2, "Opt-in profile export/import failed.");
        var before = File.ReadAllText(path); var config = new AppConfig { UiFont = "Before" }; new ConfigService(Path.Combine(root, "config.json")).Save(config);
        File.SetAttributes(path, FileAttributes.ReadOnly); refused = false;
        try { SettingsTransaction.Commit(root, new() { UiFont = "After" }, "{\"runners\":{\"other\":{}}}", GameLibraryStore.Serialize(merged)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { refused = true; }
        finally { File.SetAttributes(path, FileAttributes.Normal); }
        check(refused && File.ReadAllText(path) == before && File.ReadAllText(launch) == "{\"runners\":{}}" && new ConfigService(Path.Combine(root, "config.json")).Load().UiFont == "Before", "Three-file failure must restore every original.");
        SettingsTransaction.Commit(root, new() { UiFont = "After" }, null, GameLibraryStore.Serialize(merged));
        check(new GameLibraryStore(path).Data.Profiles.Count == 3 && !SettingsTransaction.HasPending(root), "Three-file-capable transaction commit failed.");
    }
}
