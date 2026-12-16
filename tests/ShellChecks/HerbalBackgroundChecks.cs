// SPDX-License-Identifier: GPL-3.0-only
using System.Text.Json;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class HerbalBackgroundChecks
{
    internal static void Run(Action<bool, string> check)
    {
        var names = new[] { "Grandaddy Purple", "Kush After Dark", "Sour Diesel", "Northern Lights Out" };
        var auto = ThemeCatalog.ThemeDefaultBackground;
        var none = ThemeCatalog.NoBackground;
        check(new AppConfig().Background == auto && JsonSerializer.Deserialize<AppConfig>("{\"Background\":\"None\"}")!.Background == none,
            "Fresh settings use the theme background; an explicit saved None stays off.");
        check(ThemeCatalog.BackgroundNames.Contains(auto) && ThemeCatalog.BackgroundNames.Contains(none),
            "Automatic and explicit-off choices are both visible.");
        check(ThemeCatalog.Presets.Where(p => !names.Contains(p.Name)).All(p => ThemeCatalog.BackgroundFile(auto, p.Name) == null),
            "Other presets never receive built-in wallpaper.");
        check(names.Select(n => ThemeCatalog.BackgroundFile(auto, n)).Distinct().Count() == names.Length &&
            names.All(n => ThemeCatalog.BackgroundFile(auto, n)?.StartsWith("theme-") == true),
            "Every herbal palette has its own asset.");
        foreach (var name in names)
        {
            var image = ThemeService.BackgroundImage(auto, name) as BitmapSource;
            check(image is { PixelWidth: 1920, PixelHeight: 1080, IsFrozen: true }, "Packaged theme asset loads offline: " + name);
            check(ThemeCatalog.BackgroundFile("Sad Puppy", name) == "13-sad-puppy.jpg" &&
                ThemeCatalog.BackgroundFile(none, name) == null, "User picture and None take priority over theme art.");
            foreach (bool dark in new[] { false, true })
            {
                var palette = ThemeCatalog.Surfaces(name, dark);
                var normal = ThemeService.BackgroundLayers(auto, name, palette, dark, false);
                var high = ThemeService.BackgroundLayers(auto, name, palette, dark, true);
                var off = ThemeService.BackgroundLayers(none, name, palette, dark, false);
                var plain = ThemeService.BackgroundLayers(auto, "Vice Nights", palette, dark, false);
                check(normal is ({ } photo, SolidColorBrush) && photo is ImageBrush &&
                    high == (Brushes.Transparent, Brushes.Transparent) && off == high && plain == high,
                    "Mode changes remove wallpaper/scrim on None, other presets and High Contrast.");
                var color = ((SolidColorBrush)normal.Scrim).Color;
                var blend = color.A / 255d;
                var under = dark ? 255 : 0;
                string Mix(byte over) => ((int)Math.Round(over * blend + under * (1 - blend))).ToString("X2");
                var worstPixel = "#" + Mix(color.R) + Mix(color.G) + Mix(color.B);
                check(ThemeCatalog.Contrast(palette.Text, worstPixel) >= 4.5 &&
                      ThemeCatalog.Contrast(palette.Muted, worstPixel) >= 4.5, "Text stays readable over the worst source pixel.");
            }
        }
    }
}
