using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using AmericasLauncher.Models;
using Microsoft.Win32;

namespace AmericasLauncher.Services;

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

    public static void Apply(AppConfig config)
    {
        _current = config;
        var app = Application.Current;
        bool systemDark = false;
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            systemDark = key?.GetValue("AppsUseLightTheme") is int value && value == 0;
        }
        catch { /* explicit Light and Dark modes still work */ }
        IsDark = config.ThemeMode == "Dark" || config.ThemeMode == "System" && systemDark;
        var palette = ThemeCatalog.Surfaces(config.AccentName is "Pink & Blue" or "Custom" ? "Graphite" : config.AccentName, IsDark);
        var accent = config.AccentName == "Custom" ? ThemeCatalog.NormalizeHex(config.CustomAccent) : ThemeCatalog.Accent(config.AccentName, config.CustomAccent);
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
        var font = new FontFamily(config.UiFont is "Segoe UI" or "Segoe UI Variable Text" or "Aptos" or "Calibri" or "Tahoma" ? config.UiFont + ", Segoe UI" : "Segoe UI");
        app.Resources["UiFontFamily"] = font;
        app.Resources["HeadingFontFamily"] = font;
        if (SystemParameters.HighContrast)
        {
            foreach (var key in new[] { "WindowBrush", "SurfaceBrush", "RaisedBrush" }) app.Resources[key] = SystemColors.WindowBrush;
            foreach (var key in new[] { "TextBrush", "MutedBrush", "BorderBrush", "SubtleBorderBrush", "AccentTextBrush", "SuccessBrush", "WarningBrush", "DangerBrush" }) app.Resources[key] = SystemColors.WindowTextBrush;
            foreach (var key in new[] { "AccentBrush", "SecondaryAccentBrush", "HoverBrush", "SelectionBrush", "SwitchOffBrush" }) app.Resources[key] = SystemColors.HighlightBrush;
            foreach (var key in new[] { "OnAccentBrush", "SelectedTextBrush", "SwitchThumbBrush" }) app.Resources[key] = SystemColors.HighlightTextBrush;
        }
        if (!_listening)
        {
            SystemParameters.StaticPropertyChanged += SystemChanged;
            SystemEvents.UserPreferenceChanged += WindowsChanged;
            _listening = true;
        }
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
