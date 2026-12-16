// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text;
using System.Xml.Linq;
using SimpLoaderVI.Services;

internal static class FamilyPaletteChecks
{
    public static void Run(Action<bool, string> check)
    {
        const string canonical = """{"format":"family-palette","version":1,"accent":"#1B2C3D"}""";
        var bytes = Encoding.UTF8.GetBytes(canonical);
        check(FamilyPalette.Parse(bytes) == "#1B2C3D", "Parse the shared cross-app palette fixture.");
        check(FamilyPalette.Encode(ThemeCatalog.EffectiveAccent("Custom", "#1b2c3d")).SequenceEqual(bytes), "Export the exact shared JSON schema and uppercase accent.");
        check(FamilyPalette.Parse(Encoding.UTF8.GetBytes("""{ "version": 1, "accent": "#1b2c3d", "format": "family-palette" }""")) == "#1B2C3D", "Accept reordered, spaced fields and case-insensitive ASCII hex.");
        check(ThemeCatalog.EffectiveAccent(ThemeCatalog.ViceNightsPreset, "#5AB8F1") == "#D6127A" && ThemeCatalog.EffectiveAccent(ThemeCatalog.DefaultPreset, "#5AB8F1") == "#B3E369", "A named preset exports the shown accent, not a stale custom value.");
        var max = Enumerable.Repeat((byte)' ', FamilyPalette.MaxBytes).ToArray();
        bytes.CopyTo(max, 0);
        check(FamilyPalette.Parse(max) == "#1B2C3D", "Accept the inclusive byte limit.");
        var bom = Encoding.UTF8.GetBytes("\uFEFF" + canonical);
        var withBom = Enumerable.Repeat((byte)' ', FamilyPalette.MaxBytes).ToArray();
        bom.CopyTo(withBom, 0);
        check(FamilyPalette.Parse(withBom) == "#1B2C3D", "Accept optional UTF-8 BOM within the full byte limit.");
        try { _ = FamilyPalette.Parse(withBom.Append((byte)' ').ToArray()); throw new Exception("Oversized BOM palette accepted."); }
        catch (InvalidDataException) { check(true, "Optional UTF-8 BOM counts toward the byte limit."); }
        var rejects = new[]
        {
            canonical.Replace("family-palette", "other"), canonical.Replace(":1,", ":2,"),
            canonical.Replace(":1,", ":1.0,"), canonical.Replace(":1,", ":\"1\","),
            canonical.Replace("#1B2C3D", "#1B2C3"), canonical.Replace("#1B2C3D", "#1B2C3D99"),
            canonical.Replace("#1B2C3D", "\uFF11B2C3D"), canonical.Replace("#1B2C3D", "#1\uFF222C3D"),
            canonical.Replace("#1B2C3D", "#gggggg"), canonical.Replace("\"#1B2C3D\"", "null"),
            canonical.Replace("\"#1B2C3D\"", "[]"), canonical.Replace("\"format\":\"family-palette\",", ""),
            canonical.Replace("\"version\":1,", "\"version\":1,\"version\":1,"),
            canonical.Replace("\"accent\":", "\"accent\":\"#000000\",\"ac\\u0063ent\":"),
            canonical.Replace("\"accent\":", "\"background\":\"file:///private\",\"accent\":"),
            "[" + canonical + "]", canonical + "{}", canonical + new string(' ', FamilyPalette.MaxBytes),
            "{", "", $"{canonical}\n// comment"
        };
        foreach (var reject in rejects)
        {
            var failed = false;
            try { FamilyPalette.Parse(Encoding.UTF8.GetBytes(reject)); }
            catch (InvalidDataException) { failed = true; }
            check(failed, "Reject incompatible, non-accent, malformed or oversized palettes.");
        }
        using var input = new MemoryStream(new byte[100_000]);
        try { _ = FamilyPalette.ReadAsync(input).GetAwaiter().GetResult(); }
        catch (InvalidDataException) { }
        check(input.Position == FamilyPalette.MaxBytes + 1, "Reader must cap input before parsing and detect overflow at one extra byte.");
        using var valid = new MemoryStream(bytes);
        check(FamilyPalette.ReadAsync(valid).GetAwaiter().GetResult() == "#1B2C3D", "Stream import reads a portable palette, not complete settings.");

        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "src/SimpLoaderVI/MainWindow.xaml"))) dir = dir.Parent;
        if (dir == null) throw new IOException("Production Settings XAML not found.");
        var markup = XDocument.Load(Path.Combine(dir.FullName, "src/SimpLoaderVI/MainWindow.xaml"));
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        XElement Named(string name) => markup.Descendants().Single(e => (string?)e.Attribute(x + "Name") == name);
        var footer = Named("SettingsSaveActionBar");
        var runnerOptions = Named("LaunchOptionsCard");
        var preset = Named("SavePresetButton");
        check(runnerOptions.Descendants().Contains(preset) && !footer.Descendants().Contains(preset), "Runner preset is discoverable with runner launch options, not appearance.");
        var expectedOrder = new[] { "SettingsAppearanceCard", "SettingsStartupCard", "SettingsUpdatesCard", "SettingsGameCard",
            "LaunchOptionsCard", "SettingsTransferCard", "SettingsStorageCard", "SettingsBuildsCard" };
        check(Named("SettingsJumpLinks").Elements().Select(e => (string?)e.Attribute("Tag")).SequenceEqual(expectedOrder), "Settings jump order should match the requested sections.");
        var settings = Named("SettingsViewScroller");
        check(settings.Descendants().Select(e => (string?)e.Attribute(x + "Name")).Where(expectedOrder.Contains).SequenceEqual(expectedOrder), "Rendered section order must match jump order.");
        var appCheck = Named("CheckLauncherUpdateButton");
        check((string?)appCheck.Attribute("Click") == "CheckLauncherUpdate_Click" && (string?)appCheck.Attribute("Content") == "Check for app updates", "App update label retains existing app update action.");
        check((string?)Named("NvidiaCheckButton").Attribute("Content") == "Check for runner updates" &&
            (string?)Named("WorldSmithCheckButton").Attribute("Content") == "Check for mod updates", "Runner and mod update labels must not imply an app update.");
        check((string?)Named("StartWithWindowsCheck").Attribute("Checked") == "StartupSetting_Changed" &&
            (string?)Named("StartInTrayCheck").Attribute("Checked") == "StartupSetting_Changed" &&
            Named("StartInTrayCheck").Attribute("IsEnabled") is null, "Don't disable start-in-tray when sign-in startup is off.");
        var help = Named("HelpView");
        check(help.Descendants().Any(e => (string?)e.Attribute("Click") == "PreviewSupportInfo_Click") &&
            (string?)Named("HelpSearchBox").Attribute("PreviewKeyDown") == "HelpSearch_KeyDown", "Help exposes preview before copy and keyboard results navigation.");
        const string issue = "https://github.com/remicks/SimpLoaderVI-Windows/issues/new";
        check(SimpLoaderVI.MainWindow.ProblemReportUrl() == issue, "Opening an issue must not include a report or diagnostics in the URL.");
    }
}
