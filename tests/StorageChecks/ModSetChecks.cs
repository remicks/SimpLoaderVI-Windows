// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class ModSetChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        var home = Path.Combine(root, "mod-set-home"); var mods = Path.Combine(home, "mods"); var off = mods + ".disabled";
        var backup = Path.Combine(root, "mod-set-backups"); var homes = new[] { home };
        Directory.CreateDirectory(mods); Directory.CreateDirectory(off); Directory.CreateDirectory(Path.Combine(mods, "folder"));
        File.WriteAllText(Path.Combine(mods, "a.dll"), "original A"); File.WriteAllText(Path.Combine(off, "b.dll"), "original B");
        File.WriteAllText(Path.Combine(mods, "folder", "settings.ini"), "original folder");
        var before = ModSets.Scan(mods, homes);
        var set = new NamedModSet { Name = "Testing", RunnerKey = "fixture", States = before.ToDictionary(x => x.Key, x => !x.Value, StringComparer.OrdinalIgnoreCase) };
        check(ModSets.Preview(set, before).Count == 3, "Mod set preview must list the three requested enablement changes.");
        check(ModSets.Apply(mods, set, backup, homes) == 3 && File.ReadAllText(Path.Combine(off, "a.dll")) == "original A" && File.ReadAllText(Path.Combine(mods, "b.dll")) == "original B", "Applying a set moves existing items without changing file bytes.");
        check(File.ReadAllText(Path.Combine(off, "folder", "settings.ini")) == "original folder", "Folder mods and their settings must move intact.");
        check(FolderSnapshots.List(Path.Combine(backup, "enabled")).Count == 1 && FolderSnapshots.List(Path.Combine(backup, "disabled")).Count == 1, "Both sides must have verified snapshots before changing states.");
        foreach (var side in new[] { "enabled", "disabled" }) FolderSnapshots.Verify(FolderSnapshots.List(Path.Combine(backup, side))[0].Path);
        File.WriteAllText(Path.Combine(mods, "new.dll"), "new mod"); ModSets.Undo(mods, backup, homes);
        check(File.Exists(Path.Combine(mods, "a.dll")) && File.Exists(Path.Combine(off, "b.dll")) && File.ReadAllText(Path.Combine(mods, "new.dll")) == "new mod", "Undo must restore previous states while keeping newly added mods.");
        var failed = false;
        try { ModSets.Apply(mods, set, backup, homes, beforeMove: i => { if (i == 1) throw new IOException("fixture interruption"); }); } catch (IOException) { failed = true; }
        check(failed && File.Exists(Path.Combine(mods, "a.dll")) && File.Exists(Path.Combine(off, "b.dll")) && !ModSets.HasUndo(mods, backup), "Failure after a move must roll back the complete original selection.");
        ModSets.Apply(mods, set, backup, homes);
        SimpLoaderVI.MainWindow.SetModEnabled(mods, "new.dll", false, homes);
        ModSets.Undo(mods, backup, homes);
        check(File.Exists(Path.Combine(off, "new.dll")), "Undo must preserve later manual changes to mods that the applied set never changed.");
        var journal = Path.Combine(backup, "mod-set-undo.json");
        File.WriteAllText(journal, JsonSerializer.Serialize(new ModSets.Journal(1, SafeStorage.Normalize(mods), ModSets.Scan(mods, homes), false)));
        SimpLoaderVI.MainWindow.SetModEnabled(mods, "a.dll", false, homes);
        var refused = false; try { ModSets.Apply(mods, set, backup, homes); } catch (IOException) { refused = true; }
        check(refused && File.Exists(journal), "An interrupted journal must block another apply until explicit recovery.");
        ModSets.Undo(mods, backup, homes);
        check(File.Exists(Path.Combine(mods, "a.dll")) && !File.Exists(journal), "Explicit recovery must restore an interrupted move and remove only its journal.");
        var bad = new NamedModSet { Name = "unsafe", RunnerKey = "fixture", States = new() { ["../outside"] = true } };
        refused = false; try { ModSets.Apply(mods, bad, backup, homes); } catch (InvalidDataException) { refused = true; }
        check(refused && File.Exists(Path.Combine(mods, "a.dll")), "Traversal names must fail before changing mods.");
        bad.States = new() { ["absent.dll"] = true }; refused = false;
        try { ModSets.Apply(mods, bad, backup, homes); } catch (IOException) { refused = true; }
        check(refused && !File.Exists(journal), "Missing expected mods must fail before writing recovery state.");
        File.WriteAllText(Path.Combine(off, "a.dll"), "conflict"); refused = false;
        try { ModSets.Scan(mods, homes); } catch (IOException) { refused = true; }
        check(refused && File.ReadAllText(Path.Combine(off, "a.dll")) == "conflict", "Duplicate names in both folders must be refused without overwriting either file.");
        File.Delete(Path.Combine(off, "a.dll"));
        var current = ModSets.Scan(mods, homes); check(ModSets.Preview(set, current).Any(x => x.Contains("new.dll")), "Preview must identify newly added mods that remain unchanged.");
        using (var cts = new CancellationTokenSource()) { cts.Cancel(); refused = false; try { ModSets.Apply(mods, set, backup, homes, cts.Token); } catch (OperationCanceledException) { refused = true; } }
        check(refused && File.Exists(Path.Combine(mods, "a.dll")), "Cancellation during backup must keep original mods intact.");
        refused = false; try { ModSets.Apply(mods, set, Path.Combine(mods, "bad-backup"), homes); } catch (IOException) { refused = true; }
        check(refused && !Directory.Exists(Path.Combine(mods, "bad-backup")), "A backup destination inside mods must be refused before creating anything there.");
        refused = false;
        try { ModSets.Apply(mods, set, backup, homes, beforeMove: i => { if (i == 0) File.WriteAllText(Path.Combine(off, "a.dll"), "new conflict"); }); } catch (IOException) { refused = true; }
        check(refused && File.Exists(journal) && File.ReadAllText(Path.Combine(mods, "a.dll")) == "original A" && File.ReadAllText(Path.Combine(off, "a.dll")) == "new conflict", "A conflict appearing after backup must preserve both files and keep recovery state.");
        File.Delete(Path.Combine(off, "a.dll")); ModSets.Undo(mods, backup, homes);
        check(File.Exists(Path.Combine(mods, "a.dll")) && Directory.Exists(Path.Combine(mods, "folder")) && !File.Exists(journal), "Recovery must complete after the user resolves an external conflict.");
        File.WriteAllText(journal, "{\"Format\":99}"); var raw = File.ReadAllText(journal); refused = false;
        try { ModSets.Undo(mods, backup, homes); } catch (InvalidDataException) { refused = true; }
        check(refused && File.ReadAllText(journal) == raw && File.Exists(Path.Combine(mods, "a.dll")), "Unknown recovery schemas must preserve journal and game files.");
    }
}
