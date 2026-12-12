// SPDX-License-Identifier: GPL-3.0-only
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace SimpLoaderVI.Services;

/// <summary>
/// Gives the app's secondary windows (dialogs, the Activity window, message boxes) the theme's colors, font and a
/// title bar that matches them, instead of the white Windows title bar. Older Windows versions keep their own title bar.
/// </summary>
public static class DialogChrome
{
    private const int DwmUseImmersiveDarkMode = 20, DwmBorderColor = 34, DwmCaptionColor = 35, DwmTextColor = 36;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    /// <summary>Theme colors and font for a window, and a matching title bar once it has a handle.</summary>
    public static void Apply(Window win, string background = "WindowBrush")
    {
        win.SetResourceReference(Window.BackgroundProperty, background);
        win.SetResourceReference(Window.ForegroundProperty, "TextBrush");
        win.SetResourceReference(Window.FontFamilyProperty, "UiFontFamily");
        win.SourceInitialized += (_, _) => ApplyTitleBar(win, background);
    }

    public static void ApplyTitleBar(Window win, string background = "WindowBrush")
    {
        try
        {
            var hwnd = new WindowInteropHelper(win).Handle;
            if (hwnd == IntPtr.Zero) return;
            var dark = ThemeService.IsDark ? 1 : 0;
            DwmSetWindowAttribute(hwnd, DwmUseImmersiveDarkMode, ref dark, sizeof(int));
            // Windows 11: caption, text and border in the theme's own colors. Earlier versions ignore these.
            if (Color(win, background) is { } caption) { var c = ColorRef(caption); DwmSetWindowAttribute(hwnd, DwmCaptionColor, ref c, sizeof(int)); }
            if (Color(win, "TextBrush") is { } text) { var t = ColorRef(text); DwmSetWindowAttribute(hwnd, DwmTextColor, ref t, sizeof(int)); }
            if (Color(win, "SubtleBorderBrush") is { } border) { var b = ColorRef(border); DwmSetWindowAttribute(hwnd, DwmBorderColor, ref b, sizeof(int)); }
        }
        catch (DllNotFoundException) { }
        catch (EntryPointNotFoundException) { }
    }

    private static Color? Color(FrameworkElement scope, string key) =>
        scope.TryFindResource(key) is SolidColorBrush brush ? brush.Color : null;

    /// <summary>COLORREF is 0x00BBGGRR.</summary>
    public static int ColorRef(Color c) => c.R | (c.G << 8) | (c.B << 16);
}
