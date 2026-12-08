// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class OrdinarySettingsSaveChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        var home = Path.Combine(root, "ordinary-save-home"); Directory.CreateDirectory(home);
        var paths = new Dictionary<string, string> { [ReVIctorySettings.LauncherFile] = Path.Combine(home, ReVIctorySettings.LauncherFile), [ReVIctorySettings.OverlayFile] = Path.Combine(home, ReVIctorySettings.OverlayFile) };
        var launcherKey = StandaloneSetups.Fields("revictory").First(k => k.StartsWith(ReVIctorySettings.LauncherFile + "/"));
        var overlayKey = StandaloneSetups.Fields("revictory").First(k => k.StartsWith(ReVIctorySettings.OverlayFile + "/"));
        var setup = new StandaloneSetup { Runner = "revictory", Values = new() { [launcherKey] = "named", [overlayKey] = "named" } };
        File.WriteAllText(paths[ReVIctorySettings.LauncherFile], "exe=keep.exe\nsave_profile=keep\nunknown=private\n");
        File.WriteAllText(paths[ReVIctorySettings.OverlayFile], "unknown_overlay=keep\n");
        var namedRoot = Path.Combine(root, "named-setup-recovery"); var saveRoot = Path.Combine(root, "ordinary-save-recovery");
        StandaloneSetups.Apply(setup, paths, namedRoot);
        var namedJournal = File.ReadAllBytes(Path.Combine(namedRoot, "settings-undo.json"));
        var before = paths.ToDictionary(p => p.Key, p => File.ReadAllBytes(p.Value));
        setup.Values[launcherKey] = "ordinary"; setup.Values[overlayKey] = "ordinary";
        var failed = false;
        try { StandaloneSetups.Save(setup, paths, saveRoot, i => { if (i == 1) throw new IOException("fixture second-write failure"); }); }
        catch (IOException) { failed = true; }
        check(failed && paths.All(p => File.ReadAllBytes(p.Value).SequenceEqual(before[p.Key])), "Ordinary Save must roll back both files if its second write fails.");
        check(File.ReadAllBytes(Path.Combine(namedRoot, "settings-undo.json")).SequenceEqual(namedJournal), "Ordinary Save failure must preserve the named-setup Undo record.");
        check(StandaloneSetups.Save(setup, paths, saveRoot) == 2, "Ordinary Save must commit both requested files.");
        check(File.ReadAllText(paths[ReVIctorySettings.LauncherFile]).Contains("exe=keep.exe\nsave_profile=keep\nunknown=private"), "Ordinary Save must preserve game/profile selections and unknown settings.");
        var committed = paths.ToDictionary(p => p.Key, p => File.ReadAllBytes(p.Value));
        StandaloneSetups.RecoverPendingSave("revictory", paths, saveRoot);
        check(paths.All(p => File.ReadAllBytes(p.Value).SequenceEqual(committed[p.Key])), "Recovery must not undo an ordinary Save that fully committed.");
        var journalPath = Path.Combine(saveRoot, "settings-undo.json");
        var journal = JsonSerializer.Deserialize<StandaloneSetups.Journal>(File.ReadAllText(journalPath))!;
        File.WriteAllText(journalPath, JsonSerializer.Serialize(journal with { Committed = false }));
        File.WriteAllBytes(paths[ReVIctorySettings.OverlayFile], before[ReVIctorySettings.OverlayFile]); // interrupted after file one
        StandaloneSetups.RecoverPendingSave("revictory", paths, saveRoot);
        check(paths.All(p => File.ReadAllBytes(p.Value).SequenceEqual(before[p.Key])) && !File.Exists(journalPath), "An interrupted ordinary Save must recover exact original bytes before another save/launch.");
        check(File.ReadAllBytes(Path.Combine(namedRoot, "settings-undo.json")).SequenceEqual(namedJournal), "Interrupted ordinary recovery must not replace named-setup Undo.");
        StandaloneSetups.Save(setup, paths, saveRoot);
        journal = JsonSerializer.Deserialize<StandaloneSetups.Journal>(File.ReadAllText(journalPath))!;
        File.WriteAllText(journalPath, JsonSerializer.Serialize(journal with { Committed = false }));
        File.AppendAllText(paths[ReVIctorySettings.LauncherFile], "external=preserve\n"); failed = false;
        try { StandaloneSetups.RecoverPendingSave("revictory", paths, saveRoot); } catch (IOException) { failed = true; }
        check(failed && File.ReadAllText(paths[ReVIctorySettings.LauncherFile]).Contains("external=preserve") && File.Exists(journalPath), "Recovery conflicts must preserve external edits and the recovery record.");
        File.WriteAllBytes(paths[ReVIctorySettings.LauncherFile], committed[ReVIctorySettings.LauncherFile]);
        StandaloneSetups.Save(setup, paths, saveRoot);
        check(paths.All(p => File.ReadAllBytes(p.Value).SequenceEqual(committed[p.Key])), "Save must recover an interrupted write before applying the new values.");
        foreach (var path in paths.Values) File.Delete(path);
        Directory.Delete(home);
        StandaloneSetups.RecoverPendingSave("revictory", paths, saveRoot);
        check(!Directory.Exists(home), "A completed old save must not prevent first launch after settings were removed externally.");
    }
}
