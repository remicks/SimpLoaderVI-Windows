// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

// Mod replacement, retried library writes, relay argument quoting, wider redaction and empty export entries.
// Disposable fixtures under the given root only.
internal static class MediumFixChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        Directory.CreateDirectory(root);

        // ---- Replacing a mod whose files are in use keeps the old mod and leaves nothing behind ----
        var home = Path.Combine(root, "home");
        var mods = Path.Combine(home, "mods");
        var old = Path.Combine(mods, "modA");
        Directory.CreateDirectory(old);
        File.WriteAllText(Path.Combine(old, "mod.pak"), "old");
        var incoming = Path.Combine(root, "incoming", "modA");
        Directory.CreateDirectory(incoming);
        File.WriteAllText(Path.Combine(incoming, "mod.pak"), "new");
        using (new FileStream(Path.Combine(old, "mod.pak"), FileMode.Open, FileAccess.Read, FileShare.None))
        {
            var locked = MainWindow.ImportMods(mods, [incoming], replaceExisting: true, homes: [home]);
            check(locked.Errors.Count == 1 && locked.Added.Count == 0, "A mod in use must be reported, not replaced.");
        }
        check(File.ReadAllText(Path.Combine(old, "mod.pak")) == "old", "A failed replacement must keep the old mod.");
        check(Directory.EnumerateDirectories(mods).Count() == 1, "A failed replacement must leave no staging folder in the mods folder.");
        var replaced = MainWindow.ImportMods(mods, [incoming], replaceExisting: true, homes: [home]);
        check(replaced.Errors.Count == 0 && File.ReadAllText(Path.Combine(old, "mod.pak")) == "new" && Directory.EnumerateDirectories(mods).Count() == 1,
            "Replacing a mod must swap in the new copy and remove the old one.");

        // ---- One failed game library write does not turn saving off ----
        var libraryPath = Path.Combine(root, "library", "game-library.json");
        Directory.CreateDirectory(Path.GetDirectoryName(libraryPath)!);
        var store = new GameLibraryStore(libraryPath);
        check(store.Save(new GameLibrary()), "A game library must save in a fresh folder.");
        using (new FileStream(libraryPath, FileMode.Open, FileAccess.Read, FileShare.None))
            check(!store.Save(new GameLibrary()) && store.LastSaveError != null && store.Problem == null, "A locked library file must fail this save only.");
        check(store.Save(new GameLibrary()) && store.LastSaveError == null, "The next save must try again and succeed.");

        // ---- The log relay gets each argument back exactly ----
        check(LogRelay.JoinArguments(["run", @"C:\Games\Grand Theft\game.exe", "--execute"]) == "run \"C:\\Games\\Grand Theft\\game.exe\" --execute",
            "An argument with spaces must be quoted once.");
        check(LogRelay.JoinArguments([@"C:\path with space\", "say \"hi\"", ""]) == "\"C:\\path with space\\\\\" \"say \\\"hi\\\"\" \"\"",
            "Trailing backslashes, quotes and empty arguments must survive quoting.");
        check(LaunchService.IsRelayLog(Path.GetFullPath(LaunchService.DarnerLogPath)) && !LaunchService.IsRelayLog(Path.Combine(root, "other.log")),
            "The relay may write only the launcher's own run logs.");

        // ---- Redaction covers more secret forms ----
        var text = Redact.Text("HF_TOKEN=abc123 AWS_SECRET_ACCESS_KEY=zzz https://discord.com/api/webhooks/123/SECRETPART https://x.blob.core.windows.net/a?sv=1&sig=SIGNED&se=2",
            "fixtureuser", "fixturepc", @"C:\Users\fixtureuser", @"C:\Users\fixtureuser\AppData\Local", @"C:\Users\fixtureuser\AppData\Roaming");
        check(!text.Contains("abc123") && !text.Contains("zzz") && !text.Contains("SECRETPART") && !text.Contains("SIGNED"),
            "Tokens in names, webhook tokens and signed-link parameters must be hidden.");
        check(text.Contains("sv=1") && text.Contains("webhooks/123/"), "Redaction must keep the harmless parts of a link.");

        // ---- An empty entry in the settings never stops an export ----
        var zip = Path.Combine(root, "export.zip");
        var config = new AppConfig { CustomRunnerProfiles = [null!, new RunnerProfile { Id = "custom-x", Name = "X" }], LocalLoaders = [null!] };
        var exported = true;
        try { SettingsTransfer.Export(config, Path.Combine(root, "no-launch-options.json"), zip, new SettingsTransfer.ExportOptions(IncludeLoaders: true)); }
        catch (NullReferenceException) { exported = false; }
        check(exported && File.Exists(zip), "Exporting with an empty custom repository entry must work.");
    }
}
