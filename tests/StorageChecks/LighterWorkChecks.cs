// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

// Background settings saves (newest wins, flushed on request) and mod-set backups that copy only the mods a set moves.
// Disposable fixtures under the given root only.
internal static class LighterWorkChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        Directory.CreateDirectory(root);
        BackgroundSaves(Path.Combine(root, "settings"), check);
        ModSetBackups(Path.Combine(root, "mods"), check);
    }

    private static string GameFolderIn(string file) =>
        JsonDocument.Parse(File.ReadAllText(file)).RootElement.GetProperty(nameof(AppConfig.GameFolder)).GetString() ?? "";

    private static void BackgroundSaves(string root, Action<bool, string> check)
    {
        Directory.CreateDirectory(root);
        var file = Path.Combine(root, "config.json");
        var service = new ConfigService(file);
        var config = service.Load();

        for (var i = 0; i < 50; i++) { config.GameFolder = @"C:\Games\GTA" + i; service.SaveInBackground(config); }
        check(service.Flush(TimeSpan.FromSeconds(30)), "Queued saves must finish.");
        check(GameFolderIn(file) == @"C:\Games\GTA49", "After many quick changes the newest settings are the ones on disk.");
        check(!Directory.EnumerateFiles(root, "*.tmp").Any(), "No temporary settings file may be left.");

        config.GameFolder = @"C:\Games\Background";
        service.SaveInBackground(config);   // copied now, possibly written after the save below
        config.GameFolder = @"C:\Games\Waited";
        check(service.Save(config), "A waited save must succeed.");
        service.Flush(TimeSpan.FromSeconds(30));
        check(GameFolderIn(file) == @"C:\Games\Waited", "An older queued save must never overwrite a newer one that already finished.");

        config.GameFolder = @"C:\Games\AfterChange";
        service.SaveInBackground(config);
        config.GameFolder = @"C:\Games\NotSavedYet";   // a later edit, not saved: the queued copy must not see it
        service.Flush(TimeSpan.FromSeconds(30));
        check(GameFolderIn(file) == @"C:\Games\AfterChange", "A background save writes the settings as they were when it was asked for.");

        string? reported = "unset";
        service.SaveCompleted += error => reported = error;
        using (new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            service.SaveInBackground(config);
            service.Flush(TimeSpan.FromSeconds(30));
        }
        check(reported != null && service.LastSaveError != null, "A background save that cannot write reports why.");
        check(GameFolderIn(file) == @"C:\Games\AfterChange", "A failed write keeps the previous settings file.");
        service.SaveInBackground(config);
        service.Flush(TimeSpan.FromSeconds(30));
        check(reported == null && service.LastSaveError == null && GameFolderIn(file) == @"C:\Games\NotSavedYet", "The next save after the file is free works again.");
        check(service.Flush(TimeSpan.FromSeconds(1)), "Flush with nothing queued returns at once.");
    }

    private static void ModSetBackups(string root, Action<bool, string> check)
    {
        var home = Path.Combine(root, "home"); var mods = Path.Combine(home, "mods"); var off = mods + ".disabled";
        var backup = Path.Combine(root, "backups"); var homes = new[] { home };
        Directory.CreateDirectory(Path.Combine(mods, "BigMod", "data")); Directory.CreateDirectory(off);
        File.WriteAllBytes(Path.Combine(mods, "BigMod", "data", "textures.pak"), new byte[1 << 20]);
        File.WriteAllText(Path.Combine(mods, "a.dll"), "A");
        Directory.CreateDirectory(Path.Combine(mods, "Folder"));
        File.WriteAllText(Path.Combine(mods, "Folder", "settings.ini"), "folder");
        File.WriteAllText(Path.Combine(off, "b.dll"), "B");

        var states = ModSets.Scan(mods, homes);
        states["a.dll"] = false; states["Folder"] = false;   // BigMod stays on, b.dll stays off
        var set = new NamedModSet { Name = "Light", RunnerKey = "fixture", States = states };
        check(ModSets.Apply(mods, set, backup, homes) == 2, "Two mods are moved.");
        var enabled = FolderSnapshots.List(Path.Combine(backup, "enabled"));
        check(enabled.Count == 1, "The side that loses mods has one snapshot.");
        var files = enabled[0].Metadata.Files.Select(f => f.Path.Replace('\\', '/')).OrderBy(x => x, StringComparer.Ordinal).ToList();
        check(files.SequenceEqual(["Folder/settings.ini", "a.dll"]), "Only the moved mods are copied, not the unchanged ones: " + string.Join(", ", files));
        FolderSnapshots.Verify(enabled[0].Path);
        check(FolderSnapshots.List(Path.Combine(backup, "disabled")).Count == 0, "A side where nothing moves gets no snapshot.");
        check(File.Exists(Path.Combine(mods, "BigMod", "data", "textures.pak")) && File.ReadAllText(Path.Combine(off, "Folder", "settings.ini")) == "folder",
            "Unchanged mods stay and moved mods arrive intact.");

        ModSets.Undo(mods, backup, homes);
        check(File.ReadAllText(Path.Combine(mods, "a.dll")) == "A" && Directory.Exists(Path.Combine(mods, "Folder")), "Undo still restores the previous states.");

        var only = ModSets.OnlyItems(new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Keep" });
        check(!only("keep") && !only(Path.Combine("Keep", "x.ini")) && only("Other") && only(Path.Combine("Other", "Keep")),
            "The filter keeps named top-level items and everything inside them, matched without case.");
    }
}
