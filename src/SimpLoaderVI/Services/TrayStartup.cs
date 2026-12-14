// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;

namespace SimpLoaderVI.Services;

/// <summary>Creates the tray before deciding whether a first native window is needed.</summary>
public static class TrayStartup
{
    /// <returns>True when the application started hidden and has not shown its main window.</returns>
    public static bool Open(Window window, bool requested, bool preference, Func<bool> tryCreateTray, Action prepareVisibleWindow) =>
        Open(requested, preference, tryCreateTray, prepareVisibleWindow, window.Show);

    internal static bool Open(bool requested, bool preference, Func<bool> tryCreateTray, Action prepareVisibleWindow, Action showWindow)
    {
        // Never Show/Hide or move a window off-screen to start in the tray. WPF/Windows may paint that
        // native surface before Loaded runs, especially when restoring a maximized window at sign-in.
        if ((requested || preference) && tryCreateTray()) return true;
        // If the tray cannot be created, keep the application reachable with a normal window.
        prepareVisibleWindow();
        showWindow();
        return false;
    }

    internal static bool ShouldHide(bool visible, bool minimized) => visible && !minimized;

    internal static void Toggle(bool visible, bool minimized, bool modalOpen, Action hide, Action restore)
    {
        // Do not hide a window or its owned dialog while a modal interaction is active.
        if (modalOpen) return;
        if (ShouldHide(visible, minimized)) hide();
        else restore();
    }
}
