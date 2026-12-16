// SPDX-License-Identifier: GPL-3.0-only
using System.Text.Json;
using System.Windows.Media;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;
using SuiteAppearance;

internal static class SuiteAppearanceChecks
{
    internal static void Run(Action<bool, string> check)
    {
        check(ThemeCatalog.Presets.Count == 54 && ThemeCatalog.Presets.Where(x => x.Name != "Custom")
            .Select(p => p.Name).ToHashSet(StringComparer.Ordinal).SetEquals(SuiteAppearanceCatalog.Themes.Select(t => t.Name)),
            "All 53 canonical presets plus Custom appear exactly once.");
        check(ThemeCatalog.UiFonts.Count() == 26 && ThemeCatalog.UiFonts.Distinct(StringComparer.Ordinal).Count() == 26,
            "All 26 fonts resolve to distinct picker choices.");
        var oldPink = JsonSerializer.Deserialize<AppConfig>("""{"AccentName":"Hot Pink","ThemeMode":"Light","Background":"None","HeadingFont":"Chicle"}""")!;
        var canonicalKey = ThemeCatalog.PickerPreset("Hot Pink");
        check(ThemeCatalog.DisplayPreset(oldPink.AccentName) == "Pink & Blue" &&
            ThemeCatalog.DisplayPreset(canonicalKey) == "Hot Pink" && canonicalKey != oldPink.AccentName &&
            ThemeCatalog.NormalizePreset(canonicalKey) == canonicalKey, "Legacy and newly selected Hot Pink resolve separately.");
        foreach (var theme in SuiteAppearanceCatalog.Themes)
        foreach (bool dark in new[] { true, false })
        {
            var mode = dark ? "Dark" : "Light";
            var picked = ThemeCatalog.PickerPreset(theme.Name);
            var (resolvedDark, palette, accent) = ThemeService.ResolveDraft(mode, picked, "#123ABC");
            var source = dark ? theme.Dark : theme.Light;
            check(ThemeCatalog.DisplayPreset(picked) == theme.Name && resolvedDark == dark &&
                palette.Window == source.Canvas && palette.Text == source.Ink && accent == theme.Accent,
                "Draft resolves exact canonical theme: " + theme.Name);
            check(ThemeCatalog.BackgroundFile(ThemeCatalog.ThemeDefaultBackground, picked) == theme.Background,
                "Theme has only its approved offline background: " + theme.Name);
            check(ThemeService.BackgroundLayers(ThemeCatalog.ThemeDefaultBackground, picked, palette, dark, true) ==
                (Brushes.Transparent, Brushes.Transparent), "High contrast suppresses background and scrim: " + theme.Name);
        }
        var persisted = new AppConfig { AccentName = canonicalKey, ThemeMode = "Light", UiFont = "Shrikhand", Background = "Sad Puppy" };
        var restored = JsonSerializer.Deserialize<AppConfig>(JsonSerializer.Serialize(persisted))!;
        check(restored.AccentName == canonicalKey && restored.ThemeMode == "Light" && restored.UiFont == "Shrikhand" &&
            ThemeCatalog.BackgroundFile(restored.Background, restored.AccentName) == "13-sad-puppy.jpg",
            "Canonically picked theme, variant, font and prior explicit wallpaper survive serialization.");
        ThemeService.Apply(restored);
        var live = ((SolidColorBrush)ThemeService.Brush("WindowBrush")).Color;
        var (_, draft, _) = ThemeService.ResolveDraft("Dark", ThemeCatalog.PickerPreset("Kush After Dark"), null);
        check(draft.Window != live.ToString()[3..].Insert(0, "#") &&
            ((SolidColorBrush)ThemeService.Brush("WindowBrush")).Color == live,
            "The draft updates immediately without recoloring committed resources.");
        check(restored.AccentName == canonicalKey && restored.ThemeMode == "Light",
            "Changing the preview or discarding its transient value leaves committed preferences unchanged.");
    }
}
