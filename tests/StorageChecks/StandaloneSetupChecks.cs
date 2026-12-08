// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text;
using System.Text.Json;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class StandaloneSetupChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        NativeDiagnosticChecks.Run(root, check);
        NativePackageChecks.Run(root, check);
        OrdinarySettingsSaveChecks.Run(root, check);
        var home = Path.Combine(root, "standalone-home"); Directory.CreateDirectory(home);
        var recovery = Path.Combine(root, "standalone-recovery");
        var launcher = Path.Combine(home, ReVIctorySettings.LauncherFile); var overlay = Path.Combine(home, ReVIctorySettings.OverlayFile);
        var paths = new Dictionary<string, string> { [ReVIctorySettings.LauncherFile] = launcher, [ReVIctorySettings.OverlayFile] = overlay };
        var fields = StandaloneSetups.Fields("revictory");
        var launchKey = fields.First(x => x.StartsWith(ReVIctorySettings.LauncherFile + "/")); var overlayKey = fields.First(x => x.StartsWith(ReVIctorySettings.OverlayFile + "/"));
        string Key(string field) => field[(field.IndexOf('/') + 1)..];
        File.WriteAllText(launcher, "# keep comment\nexe=keep-game.exe\nsave_profile=keep-profile\nunknown=private value\n" + Key(launchKey) + "=old\n");
        File.WriteAllText(overlay, "unknown_overlay=keep\n" + Key(overlayKey) + "=old\n");
        var beforeLauncher = File.ReadAllBytes(launcher); var beforeOverlay = File.ReadAllBytes(overlay);
        var setup = StandaloneSetups.Capture("revictory", paths);
        check(!setup.Values.Keys.Any(x => x.EndsWith("/exe") || x.EndsWith("/save_profile") || x.EndsWith("/unknown")), "Standalone capture must exclude save selection, executable selection and unknown keys.");
        check(StandaloneSetups.Apply(setup, paths, recovery) == 0 && File.ReadAllBytes(launcher).SequenceEqual(beforeLauncher) && !Directory.Exists(recovery), "An already matching setup must not rewrite files or create recovery data.");
        setup.Values[launchKey] = "new"; setup.Values[overlayKey] = "new";
        check(StandaloneSetups.Preview(setup, paths).Count == 2, "Standalone preview must identify exactly the requested key changes.");
        check(StandaloneSetups.Apply(setup, paths, recovery) == 2 && File.ReadAllText(launcher).Contains("unknown=private value") && File.ReadAllText(launcher).Contains("exe=keep-game.exe") && File.ReadAllText(launcher).Contains("save_profile=keep-profile"), "Applying a setup must preserve unknown keys, game selection and saves.");
        var undoFile = Path.Combine(recovery, "settings-undo.json"); var validRecord = File.ReadAllText(undoFile);
        var corrupted = JsonSerializer.Deserialize<StandaloneSetups.Journal>(validRecord)!;
        corrupted.Files[0] = corrupted.Files[0] with { Before = Encoding.UTF8.GetBytes("corrupted backup bytes") };
        File.WriteAllText(undoFile, JsonSerializer.Serialize(corrupted)); var refusedCorruption = false;
        var appliedLauncher = File.ReadAllBytes(launcher); var appliedOverlay = File.ReadAllBytes(overlay);
        try { StandaloneSetups.Undo("revictory", paths, recovery); } catch (InvalidDataException) { refusedCorruption = true; }
        check(refusedCorruption && File.ReadAllBytes(launcher).SequenceEqual(appliedLauncher) && File.ReadAllBytes(overlay).SequenceEqual(appliedOverlay), "Recovery must verify saved original bytes before touching any settings file.");
        File.WriteAllText(undoFile, validRecord);
        StandaloneSetups.Undo("revictory", paths, recovery);
        check(File.ReadAllBytes(launcher).SequenceEqual(beforeLauncher) && File.ReadAllBytes(overlay).SequenceEqual(beforeOverlay), "Undo must restore exact previous file bytes.");
        var failed = false;
        try { StandaloneSetups.Apply(setup, paths, recovery, i => { if (i == 1) throw new IOException("fixture write failure"); }); } catch (IOException) { failed = true; }
        check(failed && File.ReadAllBytes(launcher).SequenceEqual(beforeLauncher) && File.ReadAllBytes(overlay).SequenceEqual(beforeOverlay), "Second-file failure must roll back the first settings file.");
        StandaloneSetups.Apply(setup, paths, recovery); File.AppendAllText(launcher, "external_edit=keep\n"); failed = false;
        try { StandaloneSetups.Undo("revictory", paths, recovery); } catch (IOException) { failed = true; }
        check(failed && File.ReadAllText(launcher).Contains("external_edit=keep"), "Recovery must refuse to overwrite external changes after apply.");
        // The fixture resolves its external edit explicitly, then reuses the same durable record.
        var withExternal = File.ReadAllText(launcher); File.WriteAllText(launcher, withExternal.Replace("external_edit=keep\n", ""));
        StandaloneSetups.Undo("revictory", paths, recovery);
        check(File.ReadAllBytes(launcher).SequenceEqual(beforeLauncher), "Recovery must remain available after a conflict is resolved.");
        var defaults = StandaloneSetups.Capture("revictory", paths); defaults.Values[launchKey] = null;
        StandaloneSetups.Apply(defaults, paths, recovery);
        check(!File.ReadAllText(launcher).Split('\n').Any(x => x.StartsWith(Key(launchKey) + "=")) && File.ReadAllText(launcher).Contains("unknown=private value"), "Missing-key defaults must remove only the selected known key.");
        StandaloneSetups.Undo("revictory", paths, recovery);
        var bad = new StandaloneSetup { Runner = "revictory", Values = new() { ["../escape/key"] = "value" } }; failed = false;
        try { StandaloneSetups.Apply(bad, paths, recovery); } catch (InvalidDataException) { failed = true; }
        check(failed && File.ReadAllBytes(launcher).SequenceEqual(beforeLauncher), "Unknown file/key injection must fail before modifying settings.");
        bad = new() { Runner = "revictory", Values = new() { [launchKey] = "new\ninjected=1" } }; failed = false;
        try { StandaloneSetups.Validate(bad); } catch (InvalidDataException) { failed = true; }
        check(failed, "Newline injection in imported settings values must be refused.");
        var foxFile = Path.Combine(home, "launcher.ini"); File.WriteAllText(foxFile, "game_exe=C:\\Game\\game.exe\r\ncustom=keep\r\n");
        var foxPaths = new Dictionary<string, string> { ["launcher.ini"] = foxFile };
        var fox = StandaloneSetups.Capture("foxhound", foxPaths);
        check(fox.Values["launcher.ini/game_exe"] == @"C:\Game\game.exe", "FoxHound path escaping must be captured without reinterpretation.");
        fox.Values["launcher.ini/dlss"] = "quality"; var foxOriginal = File.ReadAllBytes(foxFile);
        StandaloneSetups.Apply(fox, foxPaths, Path.Combine(recovery, "fox"));
        check(File.ReadAllText(foxFile).Contains("custom=keep") && File.ReadAllText(foxFile).Contains("dlss=quality"), "FoxHound adapter must preserve unknown settings.");
        StandaloneSetups.Undo("foxhound", foxPaths, Path.Combine(recovery, "fox"));
        check(File.ReadAllBytes(foxFile).SequenceEqual(foxOriginal), "FoxHound undo must restore exact original text and line endings.");
        var darnerFile = Path.Combine(home, "darner-settings.txt"); File.WriteAllBytes(darnerFile, new byte[] { 0xEF, 0xBB, 0xBF }.Concat(Encoding.UTF8.GetBytes("DARNER_MENU_DLSS=quality\nunknown=keep\n")).ToArray());
        var darnerPaths = new Dictionary<string, string> { ["darner-settings.txt"] = darnerFile };
        var darner = StandaloneSetups.Capture("darner", darnerPaths); darner.Values["darner-settings.txt/DARNER_MENU_DLSS"] = "performance";
        StandaloneSetups.Apply(darner, darnerPaths, Path.Combine(recovery, "darner"));
        check(File.ReadAllBytes(darnerFile).Take(3).SequenceEqual(new byte[] { 0xEF, 0xBB, 0xBF }) && File.ReadAllText(darnerFile).Contains("unknown=keep"), "Darner adapter must retain its BOM and unknown lines.");
        var library = GameLibraryStore.Parse("{\"Format\":1,\"Profiles\":[],\"Favorites\":[]}");
        check(library.Format == 2, "Legacy profile libraries must migrate in memory without changing files.");
        library.Profiles.Add(new GameSetup { Name = "Standalone", RunnerId = "standalone:darner", Standalone = darner });
        var roundtrip = GameLibraryStore.Parse(GameLibraryStore.Serialize(library));
        check(roundtrip.Profiles[0].Standalone?.Values["darner-settings.txt/DARNER_MENU_DLSS"] == "performance" && GameLibraryStore.ApplyProblem(roundtrip.Profiles[0], ["standalone:darner"]) != null, "Standalone profiles must roundtrip while remaining blocked from generic launching.");
        File.Delete(overlay);
        var createOverlay = StandaloneSetups.Capture("revictory", paths); createOverlay.Values[overlayKey] = "new";
        var createRecovery = Path.Combine(recovery, "create-overlay");
        StandaloneSetups.Apply(createOverlay, paths, createRecovery); check(File.Exists(overlay), "A setup can explicitly create its missing overlay settings file.");
        StandaloneSetups.Undo("revictory", paths, createRecovery);
        check(!File.Exists(overlay) && File.ReadAllBytes(launcher).SequenceEqual(beforeLauncher), "Undo of a newly created settings file must remove only that file and keep existing settings.");
        var executable = Path.Combine(home, "fixture.exe"); File.WriteAllText(executable, "original executable fixture"); failed = false;
        try { StandaloneSetups.Apply(darner, new Dictionary<string, string> { ["darner-settings.txt"] = executable }, Path.Combine(recovery, "unsafe")); } catch (IOException) { failed = true; }
        check(failed && File.ReadAllText(executable) == "original executable fixture", "Settings adapters must refuse executable targets without rewriting them.");
        var malformed = new GameLibrary { Profiles = [new GameSetup { Name = "null options", RunnerId = "fixture", Options = null! }] };
        failed = false; try { GameLibraryStore.Parse(JsonSerializer.Serialize(malformed)); } catch (InvalidDataException) { failed = true; }
        check(failed, "Missing profile options must be rejected as data errors rather than crashing the library loader.");
        var keepRoot = Path.Combine(recovery, "keep-current");
        StandaloneSetups.Apply(setup, paths, keepRoot); File.AppendAllText(launcher, "external_keep=preserve\n");
        var currentBytes = File.ReadAllBytes(launcher);
        StandaloneSetups.KeepCurrent("revictory", paths, keepRoot);
        check(File.ReadAllBytes(launcher).SequenceEqual(currentBytes) && !StandaloneSetups.HasUndo("revictory", paths, keepRoot) && Directory.GetFiles(keepRoot, "settings-undo-retained-*.json").Length == 1, "Keeping current settings must archive only recovery metadata while preserving external edits.");
        var originalConfig = File.ReadAllBytes(launcher); var journalFile = Path.Combine(recovery, "settings-undo.json");
        File.WriteAllText(journalFile, "{\"Format\":99}"); failed = false;
        try { StandaloneSetups.Undo("revictory", paths, recovery); } catch (InvalidDataException) { failed = true; }
        check(failed && File.ReadAllText(journalFile).Contains("99") && File.ReadAllBytes(launcher).SequenceEqual(originalConfig), "Future recovery schemas must preserve all existing files.");
    }
}
