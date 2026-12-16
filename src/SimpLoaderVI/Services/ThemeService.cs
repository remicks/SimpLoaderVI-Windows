// SPDX-License-Identifier: GPL-3.0-only
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SimpLoaderVI.Models;
using Microsoft.Win32;

namespace SimpLoaderVI.Services;

/// <summary>Shared RMPCS-style surfaces and controls, with SimpLoaderVI's own identity.</summary>
public static class ThemeService
{
    private static AppConfig? _current;
    private static bool _listening;
    public static bool IsDark { get; private set; }
    public static readonly IReadOnlyDictionary<string, string> LegacyBrushes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["#191E29"] = "WindowBrush", ["#141822"] = "WindowBrush", ["#0F131C"] = "WindowBrush", ["#0F172A"] = "WindowBrush",
        ["#EB141822"] = "SurfaceBrush", ["#212838"] = "SurfaceBrush", ["#E0212838"] = "SurfaceBrush", ["#131823"] = "RaisedBrush",
        ["#232B3B"] = "RaisedBrush", ["#1D2638"] = "RaisedBrush", ["#1D2433"] = "RaisedBrush", ["#252E42"] = "SubtleBorderBrush",
        ["#2E3A52"] = "SubtleBorderBrush", ["#273145"] = "SubtleBorderBrush", ["#3B4963"] = "BorderBrush", ["#3B5998"] = "AccentBrush",
        ["#F8FAFC"] = "TextBrush", ["#FFFFFF"] = "TextBrush", ["#F1F5F9"] = "TextBrush", ["#E2E8F0"] = "TextBrush", ["#CBD5E1"] = "MutedBrush",
        ["#94A3B8"] = "MutedBrush", ["#64748B"] = "MutedBrush", ["#2D374D"] = "HoverBrush", ["#334155"] = "SwitchOffBrush",
        ["#475569"] = "SwitchOffBrush", ["#1E40AF"] = "AccentBrush", ["#1D4ED8"] = "AccentBrush", ["#2563EB"] = "AccentBrush",
        ["#3B82F6"] = "SecondaryAccentBrush", ["#60A5FA"] = "AccentTextBrush", ["#93C5FD"] = "AccentTextBrush", ["#B91C1C"] = "AccentBrush",
        ["#DC2626"] = "AccentBrush", ["#EF4444"] = "DangerBrush", ["#22C55E"] = "SuccessBrush", ["#FBBF24"] = "WarningBrush",
        ["#BBF7D0"] = "SuccessBrush", ["#052E16"] = "RaisedBrush", ["#15803D"] = "SuccessBrush", ["#EAB308"] = "WarningBrush"
    };

    public static Brush Brush(string key) => (Brush)Application.Current.Resources[key];
    public static Brush FromLegacyHex(string hex) => LegacyBrushes.TryGetValue(hex, out var key)
        ? Brush(key) : (Brush)new BrushConverter().ConvertFromString(hex)!;

    internal static bool ResolveDark(string? mode)
    {
        if (mode != "System") return mode == "Dark";
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("AppsUseLightTheme") is int value && value == 0;
        }
        catch { return false; }
    }

    internal static (bool Dark, ThemePalette Palette, string Accent) ResolveDraft(string? mode, string preset, string? customAccent)
    {
        var dark = ResolveDark(mode);
        return (dark, ThemeCatalog.Surfaces(preset, dark),
            ThemeCatalog.EffectiveAccent(preset, customAccent));
    }

    public static void Apply(AppConfig config)
    {
        _current = config;
        config.AccentName = ThemeCatalog.NormalizePreset(config.AccentName);
        var app = Application.Current;
        var (dark, palette, accent) = ResolveDraft(config.ThemeMode, config.AccentName, config.CustomAccent); IsDark = dark;
        void Set(string key, string hex)
        {
            var color = (Color)ColorConverter.ConvertFromString(hex);
            if (app.Resources.Contains(key) && app.Resources[key] is SolidColorBrush { IsFrozen: false } existing) existing.Color = color;
            else app.Resources[key] = new SolidColorBrush(color);
        }
        Set("WindowBrush", palette.Window); Set("SurfaceBrush", palette.Surface); Set("RaisedBrush", palette.Raised);
        Set("TextBrush", palette.Text); Set("MutedBrush", palette.Muted); Set("BorderBrush", palette.Border);
        Set("SubtleBorderBrush", palette.SubtleBorder); Set("HoverBrush", palette.Hover); Set("SelectionBrush", palette.Selection);
        Set("SelectedTextBrush", palette.Text); Set("SwitchOffBrush", palette.SwitchOff); Set("SwitchThumbBrush", "#FFFFFF");
        Set("AccentBrush", accent); Set("AccentTextBrush", ThemeCatalog.ReadableAccent(accent, palette.Surface)); Set("OnAccentBrush", ThemeCatalog.OnAccent(accent));
        Set("SecondaryAccentBrush", IsDark ? "#62B9FF" : "#1765A5");
        Set("SuccessBrush", IsDark ? "#64E6BA" : "#146C43"); Set("WarningBrush", IsDark ? "#FFD080" : "#865000"); Set("DangerBrush", IsDark ? "#FF8D9C" : "#B4233A");
        // Tinted backgrounds for tips, banners and badges: the state colour over the surface, so text in the state colour stays readable.
        Set("SuccessSurfaceBrush", IsDark ? "#2664E6BA" : "#1A146C43"); Set("WarningSurfaceBrush", IsDark ? "#26FFD080" : "#1A865000");
        Set("DangerSurfaceBrush", IsDark ? "#2EFF8D9C" : "#1AB4233A");
        ApplyDecor(app, config.AccentName, palette, accent);
        var (photo, backgroundScrim) = BackgroundLayers(config.Background, config.AccentName, palette, IsDark, SystemParameters.HighContrast);
        app.Resources["BackgroundImageBrush"] = photo;
        app.Resources["BackgroundScrimBrush"] = backgroundScrim;
        var font = InterfaceFont(config.UiFont);
        app.Resources["UiFontFamily"] = font;
        var display = BundledHeadingFamily(ThemeCatalog.NormalizeHeadingFont(config.HeadingFont), font);
        app.Resources["HeadingFontFamily"] = display ?? font;
        // The display fonts come in one heavy weight and are upright; synthetic bold/italic is only for the fallback.
        app.Resources["HeadingFontWeight"] = display != null ? FontWeights.Normal : FontWeights.Bold;
        app.Resources["BrandFontStyle"] = display != null ? FontStyles.Normal : FontStyles.Italic;
        if (SystemParameters.HighContrast)
        {
            foreach (var key in new[] { "WindowBrush", "SurfaceBrush", "RaisedBrush", "SuccessSurfaceBrush", "WarningSurfaceBrush", "DangerSurfaceBrush" }) app.Resources[key] = SystemColors.WindowBrush;
            foreach (var key in new[] { "TextBrush", "MutedBrush", "BorderBrush", "SubtleBorderBrush", "AccentTextBrush", "SuccessBrush", "WarningBrush", "DangerBrush" }) app.Resources[key] = SystemColors.WindowTextBrush;
            foreach (var key in new[] { "AccentBrush", "SecondaryAccentBrush", "HoverBrush", "SelectionBrush", "SwitchOffBrush" }) app.Resources[key] = SystemColors.HighlightBrush;
            foreach (var key in new[] { "OnAccentBrush", "SelectedTextBrush", "SwitchThumbBrush" }) app.Resources[key] = SystemColors.HighlightTextBrush;
            app.Resources["BrandBrush"] = SystemColors.WindowTextBrush;
            app.Resources["TitleBrandBrush"] = SystemColors.WindowTextBrush;
            app.Resources["NavMarkerBrush"] = SystemColors.HighlightBrush;
            app.Resources["StripeBrush"] = SystemColors.HighlightBrush;
            app.Resources["BackdropBrush"] = Brushes.Transparent;
            app.Resources["BackgroundImageBrush"] = Brushes.Transparent;
            app.Resources["BackgroundScrimBrush"] = Brushes.Transparent;
            app.Resources.Remove("PrimaryGlowEffect");
        }
        if (!_listening)
        {
            SystemParameters.StaticPropertyChanged += SystemChanged;
            SystemEvents.UserPreferenceChanged += WindowsChanged;
            _listening = true;
        }
    }

    // Resources of the assembly this code is compiled into: SimpLoaderVI, or SimpLoaderVI Setup, which links this file and the fonts.
    private static readonly Uri FontBase = new("pack://application:,,,/" + typeof(ThemeService).Assembly.GetName().Name + ";component/");
    private static HashSet<string>? _bundledFamilies;

    /// <summary>Family names of the fonts bundled in assets/fonts (read once per run; empty if none could be loaded).</summary>
    public static IReadOnlySet<string> BundledFontFamilies()
    {
        if (_bundledFamilies != null) return _bundledFamilies;
        var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var family in Fonts.GetFontFamilies(new Uri(FontBase, "./assets/fonts/")))
                foreach (var name in family.FamilyNames.Values) found.Add(name);
        }
        catch { /* fonts missing or unreadable: headings fall back to the interface font */ }
        return _bundledFamilies = found;
    }

    /// <summary>Resolves the selected offline resource or Windows font, with Segoe UI fallback.</summary>
    public static FontFamily InterfaceFont(string? selection)
    {
        var name = ThemeCatalog.NormalizeUiFont(selection);
        if (ThemeCatalog.SharedUiFonts.Contains(name) && BundledFontFamilies().Contains(name))
            return new FontFamily(FontBase, "./assets/fonts/#" + name + ", Segoe UI");
        if (name == "Windows system") return SystemFonts.MessageFontFamily;
        if (ThemeCatalog.WindowsUiFonts.Contains(name))
            return new FontFamily(name == "Segoe UI" ? name : name + ", Segoe UI");
        return new FontFamily("Segoe UI");
    }

    /// <summary>The bundled heading font with the interface font as fallback, or null for "Interface font" or a missing font.</summary>
    public static FontFamily? BundledHeadingFamily(string name, FontFamily interfaceFont)
    {
        if (name == ThemeCatalog.SameAsInterfaceFont || !BundledFontFamilies().Contains(name)) return null;
        return new FontFamily(FontBase, "./assets/fonts/#" + name + ", " + interfaceFont.Source);
    }

    private static Color C(string hex) => (Color)ColorConverter.ConvertFromString(hex);

    private static Brush Frozen(Brush brush) { brush.Freeze(); return brush; }

    private static LinearGradientBrush Gradient(Point start, Point end, params (string Hex, double Offset)[] stops)
    {
        var brush = new LinearGradientBrush { StartPoint = start, EndPoint = end };
        foreach (var (hex, offset) in stops) brush.GradientStops.Add(new GradientStop(C(hex), offset));
        return brush;
    }

    /// <summary>
    /// Decorative resources: the stripe under the title bar, the brand lettering, a horizon glow behind the pages,
    /// the navigation marker and the primary-button glow. Vice Nights gets the neon sunset treatment; every other
    /// standard preset keeps the plain look; the optional herbal presets get only a static stripe and readable wordmarks.
    /// </summary>
    private static void ApplyDecor(Application app, string name, ThemePalette palette, string accent)
    {
        var across = (new Point(0, 0), new Point(1, 0));
        var down = (new Point(0, 0), new Point(0, 1));
        app.Resources["TitleBrandBrush"] = app.Resources["TextBrush"];
        if (name != ThemeCatalog.ViceNightsPreset)
        {
            app.Resources["StripeBrush"] = Frozen(Gradient(across.Item1, across.Item2, ("#F07DBB", 0), ("#B993EF", 0.5), ("#62B9FF", 1)));
            app.Resources["BrandBrush"] = Frozen(new SolidColorBrush(C(palette.Text)));
            var signature = name switch
            {
                "Grandaddy Purple" => (Ink: IsDark ? "#DEB8FF" : "#663489", Start: "#37164C", Mid: "#B987DF", End: "#CA9D53"),
                "Kush After Dark" => (Ink: IsDark ? "#C2ED82" : "#39591F", Start: "#101D13", Mid: "#436738", End: "#AFE35F"),
                "Sour Diesel" => (Ink: IsDark ? "#DFE880" : "#565516", Start: "#232721", Mid: "#C8DE35", End: "#E3A438"),
                "Northern Lights Out" => (Ink: IsDark ? "#84E8CD" : "#1E6560", Start: "#63C98D", Mid: "#278C80", End: "#164A59"),
                _ => default
            };
            if (signature.Ink is { } ink)
            {
                // This is text in two different chrome surfaces; keep the stripe decorative and the wordmark solid.
                if (ThemeCatalog.Contrast(ink, palette.Window) < 4.5 || ThemeCatalog.Contrast(ink, palette.Surface) < 4.5)
                    ink = palette.Text;
                var brand = Frozen(new SolidColorBrush(C(ink)));
                app.Resources["BrandBrush"] = brand;
                app.Resources["TitleBrandBrush"] = brand;
                app.Resources["StripeBrush"] = Frozen(Gradient(across.Item1, across.Item2, (signature.Start!, 0), (signature.Mid!, .68), (signature.End!, 1)));
            }
            app.Resources["NavMarkerBrush"] = Frozen(new SolidColorBrush(C(accent)));
            app.Resources["BackdropBrush"] = Brushes.Transparent;
            app.Resources.Remove("PrimaryGlowEffect");
            return;
        }
        // Cyan at the top to hot pink at the bottom, like the approved icon lettering; darker inks in light mode.
        app.Resources["BrandBrush"] = Frozen(IsDark
            ? Gradient(down.Item1, down.Item2, ("#4FF0F5", 0.1), ("#FF4FAE", 0.9))
            : Gradient(down.Item1, down.Item2, ("#0B7187", 0.1), ("#B80F68", 0.9)));
        app.Resources["StripeBrush"] = Frozen(Gradient(across.Item1, across.Item2,
            ("#2DE2E6", 0), ("#7B5CFF", 0.28), ("#FF2E97", 0.55), ("#FF7A3D", 0.8), ("#FFC94A", 1)));
        app.Resources["NavMarkerBrush"] = Frozen(new SolidColorBrush(C(IsDark ? "#2DE2E6" : "#0B7187")));
        // A low sunset glow along the bottom of the page area; transparent where the content sits.
        app.Resources["BackdropBrush"] = Frozen(IsDark
            ? Gradient(down.Item1, down.Item2, ("#00120822", 0), ("#00120822", 0.55), ("#262D0F5E", 0.8), ("#40D6127A", 1))
            : Gradient(down.Item1, down.Item2, ("#00FFF1E8", 0), ("#00FFF1E8", 0.6), ("#26FF7AB8", 0.85), ("#38FF9A4A", 1)));
        if (IsDark)
        {
            var glow = new System.Windows.Media.Effects.DropShadowEffect { Color = C("#FF2E97"), BlurRadius = 16, ShadowDepth = 0, Opacity = 0.55 };
            glow.Freeze();
            app.Resources["PrimaryGlowEffect"] = glow;
        }
        else app.Resources.Remove("PrimaryGlowEffect");
    }

    private static readonly Dictionary<string, ImageSource> BackgroundCache = new();

    /// <summary>The picture for a background name, decoded once (null for None or when it cannot be loaded).</summary>
    public static ImageSource? BackgroundImage(string? name, string? preset = null)
    {
        if (ThemeCatalog.BackgroundFile(name, preset) is not { } file) return null;
        if (BackgroundCache.TryGetValue(file, out var cached)) return cached;
        BackgroundCache.Clear();   // only the picture in use stays decoded (each is several MB); switching back decodes it again
        try
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri(FontBase, "assets/backgrounds/" + file);
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            return BackgroundCache[file] = image;
        }
        catch { return null; }   // a missing picture just leaves the plain window
    }

    // The picture fills the page area (anchored to the bottom, where the horizon sits); over it a scrim in the window
    // colour keeps text on the page as readable as on the plain window.
    internal static (Brush Photo, Brush Scrim) BackgroundLayers(string? name, string? preset, ThemePalette palette, bool dark, bool highContrast)
    {
        if (highContrast || BackgroundImage(name, preset) is not { } image)
            return (Brushes.Transparent, Brushes.Transparent);
        var photo = Frozen(new ImageBrush(image) { Stretch = Stretch.UniformToFill, AlignmentY = AlignmentY.Bottom });
        var scrim = C(palette.Window);
        scrim.A = (byte)Math.Round(255 * ThemeCatalog.BackgroundScrim(dark));
        return (photo, Frozen(new SolidColorBrush(scrim)));
    }

    private static void SystemChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SystemParameters.HighContrast)) Reapply();
    }
    private static void WindowsChanged(object sender, UserPreferenceChangedEventArgs e) => Reapply();
    private static void Reapply()
    {
        var app = Application.Current;
        if (_current != null && app != null && !app.Dispatcher.HasShutdownStarted)
            app.Dispatcher.BeginInvoke(() => { if (_current != null) Apply(_current); });
    }
    public static void Dispose()
    {
        if (!_listening) return;
        SystemParameters.StaticPropertyChanged -= SystemChanged;
        SystemEvents.UserPreferenceChanged -= WindowsChanged;
        _listening = false;
        _current = null;
    }
}
