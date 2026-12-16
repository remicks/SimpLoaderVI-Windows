// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class HerbalAppearanceChecks
{
    internal static void Run(Action<bool, string> check)
    {
        string[] themes = ["Grandaddy Purple", "Kush After Dark", "Sour Diesel", "Northern Lights Out"];
        string[] fonts = ["Chicle", "Shrikhand"];
        var defaults = new AppConfig();
        check(defaults.AccentName == ThemeCatalog.DefaultPreset && defaults.HeadingFont == ThemeCatalog.DefaultHeadingFont,
            "New appearance options do not change the default theme or heading font.");
        check(themes.All(n => ThemeCatalog.NormalizePreset(n) == n) && ThemeCatalog.Presets.Select(p => p.Name).Distinct().Count() == ThemeCatalog.Presets.Count,
            "All four optional themes have unique saved names.");
        check(fonts.All(n => ThemeCatalog.HeadingFonts.Contains(n) && ThemeService.BundledFontFamilies().Contains(n) &&
            !ThemeCatalog.SharedUiFonts.Contains(n)), "New display fonts resolve from bundled WPF resources without changing the family interface font list.");
        foreach (var theme in themes)
        foreach (var mode in new[] { "Dark", "Light" })
        {
            var palette = ThemeCatalog.Surfaces(theme, mode == "Dark");
            var accent = ThemeCatalog.Accent(theme, "#000000");
            check(new[] { palette.Window, palette.Surface, palette.Raised, palette.Hover, palette.Selection }
                .All(surface => ThemeCatalog.Contrast(palette.Text, surface) >= 4.5 &&
                    ThemeCatalog.Contrast(palette.Muted, surface) >= 4.5),
                "Both text levels meet accessibility contrast: " + theme + " " + mode);
            check(ThemeCatalog.Contrast(ThemeCatalog.OnAccent(accent), accent) >= 4.5 &&
                ThemeCatalog.Contrast(ThemeCatalog.ReadableAccent(accent, palette.Surface), palette.Surface) >= 4.5,
                "Accent text and primary-button text are readable: " + theme + " " + mode);
            foreach (var font in fonts)
            {
                ThemeService.Apply(new AppConfig { ThemeMode = mode, AccentName = theme, HeadingFont = font });
                var heading = (FontFamily)Application.Current.Resources["HeadingFontFamily"];
                check(heading.Source.Contains("#" + font + ",", StringComparison.Ordinal) &&
                    heading.Source.Contains("Segoe UI", StringComparison.Ordinal), "Production heading resource uses the offline face and glyph fallback.");
                var resources = Application.Current.Resources;
                var brand = (SolidColorBrush)resources["BrandBrush"];
                var caption = (SolidColorBrush)resources["TitleBrandBrush"];
                string Hex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";
                if (!SystemParameters.HighContrast)
                {
                    check(ReferenceEquals(brand, caption) && brand.IsFrozen &&
                        ThemeCatalog.Contrast(Hex(brand.Color), palette.Window) >= 4.5 &&
                        ThemeCatalog.Contrast(Hex(brand.Color), palette.Surface) >= 4.5,
                        "Both chrome locations use one frozen, contrast-safe wordmark color.");
                    check(resources["StripeBrush"] is LinearGradientBrush { IsFrozen: true } stripe &&
                        stripe.GradientStops.Count == 3 && stripe.GradientStops.Select(stop => stop.Color).Distinct().Count() == 3 &&
                        resources["BackdropBrush"] == Brushes.Transparent && !resources.Contains("PrimaryGlowEffect"),
                        "Herbal header is a three-color static stripe without glow or backdrop changes.");
                }
                else check(brand == SystemColors.WindowTextBrush && caption == SystemColors.WindowTextBrush &&
                    resources["StripeBrush"] == SystemColors.HighlightBrush, "High contrast overrides both wordmarks and the stripe.");
                var chrome = new StackPanel();
                chrome.Children.Add(new TextBlock { Text = "SimpLoaderVI", FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = caption });
                chrome.Children.Add(new Viewbox { StretchDirection = StretchDirection.DownOnly, MaxWidth = 150,
                    Child = new TextBlock { Text = "SimpLoaderVI", FontSize = 19, FontFamily = heading, Foreground = brand } });
                chrome.Children.Add(new Border { Height = 3, Background = (Brush)resources["StripeBrush"] });
                chrome.Measure(new Size(150, 96));
                chrome.Arrange(new Rect(0, 0, 150, chrome.DesiredSize.Height));
                var headerBitmap = new RenderTargetBitmap(150, 96, 96, 96, PixelFormats.Pbgra32);
                headerBitmap.Render(chrome);
                check(chrome.DesiredSize.Width <= 150 && chrome.DesiredSize.Height is > 3 and <= 96,
                    "A detached title/wordmark/stripe sample fits the sidebar's actual 150-pixel limit.");
                var title = new TextBlock { Text = "Runner Insights • Настройки • 运行设置", FontSize = 24,
                    FontFamily = heading, Foreground = (Brush)Application.Current.Resources["TextBrush"], TextWrapping = TextWrapping.Wrap };
                title.Measure(new Size(340, double.PositiveInfinity));
                title.Arrange(new Rect(0, 0, 340, title.DesiredSize.Height));
                var bitmap = new RenderTargetBitmap(340, 112, 96, 96, PixelFormats.Pbgra32);
                bitmap.Render(title);
                var pixels = new byte[340 * 112 * 4];
                bitmap.CopyPixels(pixels, 340 * 4, 0);
                check(title.DesiredSize.Width <= 340 && title.DesiredSize.Height is > 0 and <= 112 && pixels.Any(p => p != 0),
                    "Localized heading paints offscreen without clipping at a narrow content width.");
            }
        }
    }
}
