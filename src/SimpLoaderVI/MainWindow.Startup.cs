// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using SimpLoaderVI.Services;
using Forms = System.Windows.Forms;

namespace SimpLoaderVI;

/// <summary>
/// Settings > Startup, window and tray: start with Windows (optionally straight into the tray), taskbar button,
/// ask before exiting, remember the window's place, and tray notifications. The options follow the user's RMPCS,
/// RustyLlama and LootDrop apps. Each switch is saved as soon as it changes.
/// </summary>
public partial class MainWindow
{
    private bool _startingInTray;
    private bool _hideReminderShown;
    private bool _loadingWindowSettings;

    /// <summary>Called once by App: honors both the saved tray preference and Windows startup arguments.</summary>
    public void Open(bool startInTray)
    {
        _startingInTray = TrayStartup.Open(this, startInTray, _config.StartInTray,
            () => { InitializeTray(); return _trayIcon != null; }, PrepareFirstShow);
        BeginBackgroundStartupChecks();
    }

    /// <summary>Another copy was started: bring this one to the front.</summary>
    public void ShowFromOtherInstance()
    {
        var scope = SingleInstance.DefaultName();
        HandleOtherInstance(scope, !scope.EndsWith(".Admin", StringComparison.Ordinal));
    }

    private void PrepareFirstShow()
    {
        _startingInTray = false;
        ApplyRememberedBounds();
        ShowInTaskbar = _config.ShowInTaskbar || _trayIcon == null;
    }

    private bool _backgroundStartupStarted;
    private void BeginBackgroundStartupChecks() => RunGuarded("Startup checks", BackgroundStartupChecksAsync, quiet: true);
    private async Task BackgroundStartupChecksAsync()
    {
        if (_backgroundStartupStarted) return;
        _backgroundStartupStarted = true;
        // Quiet checks still run when no Window.Loaded event will occur until the user opens the tray.
        if (Services.Paths.IsReview) return;
        await Task.WhenAll(AutoCheckUpdateAsync(), CheckAllRunnersHealthAsync(), RefreshVersionAsync());
    }

    /// <summary>Puts the window where it was last time, when that is still on a screen. True when it did.</summary>
    private bool ApplyRememberedBounds()
    {
        if (!_config.RememberWindow || _config.WindowWidth < MinWidth || _config.WindowHeight < MinHeight) return false;
        var bounds = new Rect(_config.WindowLeft, _config.WindowTop, _config.WindowWidth, _config.WindowHeight);
        if (!IsOnScreen(bounds)) return false;
        WindowStartupLocation = WindowStartupLocation.Manual;
        if (!_startingInTray) { Left = bounds.Left; Top = bounds.Top; }
        Width = bounds.Width;
        Height = bounds.Height;
        if (_config.WindowMaximized && !_startingInTray) WindowState = WindowState.Maximized;
        return true;
    }

    /// <summary>At least a 120 x 60 part of the title bar area is on one of the screens (in WPF units).</summary>
    public static bool IsOnScreen(Rect bounds, IReadOnlyList<Rect>? screens = null)
    {
        screens ??= Forms.Screen.AllScreens.Select(s => ScreenArea(s.WorkingArea)).ToList();
        var titleBar = new Rect(bounds.Left, bounds.Top, bounds.Width, Math.Min(60, bounds.Height));
        return screens.Any(s =>
        {
            var overlap = Rect.Intersect(s, titleBar);
            return !overlap.IsEmpty && overlap.Width >= 120 && overlap.Height >= 30;
        });
    }

    /// <summary>A screen area in device pixels as WPF units (the system DPI the window uses on start).</summary>
    private static Rect ScreenArea(System.Drawing.Rectangle r)
    {
        var scale = SystemParameters.PrimaryScreenWidth > 0 ? Forms.Screen.PrimaryScreen!.Bounds.Width / SystemParameters.PrimaryScreenWidth : 1.0;
        if (scale <= 0) scale = 1.0;
        return new Rect(r.Left / scale, r.Top / scale, r.Width / scale, r.Height / scale);
    }

    /// <summary>Notes the window's normal size and place (and whether it is maximized) for next time.</summary>
    private void RememberBounds()
    {
        if (!_config.RememberWindow || _startingInTray || !IsLoaded) return;
        var b = WindowState == WindowState.Normal ? new Rect(Left, Top, ActualWidth, ActualHeight) : RestoreBounds;
        // Remembered without the room made for the Activity panel; it is made again when the panel opens.
        if (_activityGrownBy > 0 && !b.IsEmpty) b = new Rect(b.Left + _activityMovedBy, b.Top, Math.Max(MinWidth, b.Width - _activityGrownBy), b.Height);
        if (b.IsEmpty || b.Width < MinWidth || b.Height < MinHeight) return;
        (_config.WindowLeft, _config.WindowTop, _config.WindowWidth, _config.WindowHeight) = (b.Left, b.Top, b.Width, b.Height);
        _config.WindowMaximized = WindowState == WindowState.Maximized;
    }

    /// <summary>Hides the window to the tray, with a one-time reminder that SimpLoaderVI keeps running there.</summary>
    private void HideToTray()
    {
        RememberBounds();
        SaveShellState();
        _activityWindow?.Hide();
        Hide();
        if (_hideReminderShown || !_config.TrayNotifications) return;
        _hideReminderShown = true;
        Notify(ProductInfo.Name, Localizer.T("SimpLoaderVI is still running in the tray. Click its icon to open it, or right-click it for Exit."));
    }

    /// <summary>
    /// When a long job (download, install, build) ends while the window is hidden, minimised or in the background, a tray
    /// notification says so. Nothing is shown while the user is looking at the window.
    /// </summary>
    private void NotifyJobDone(string what, bool ok)
    {
        _operations.ReportResult(ok);
        if (!ok) HighlightProblemReport();
        if (IsVisible && WindowState != WindowState.Minimized && IsActive) return;
        Notify(ProductInfo.Name, string.Format(Localizer.T(ok ? "{0} finished." : "{0} did not finish. Open SimpLoaderVI to see why."), what));
    }

    /// <summary>A tray notification, only while the window is hidden and notifications are on.</summary>
    private void Notify(string title, string text)
    {
        if (_trayIcon == null || !_config.TrayNotifications) return;
        try { _trayIcon.ShowBalloonTip(5000, title, text, Forms.ToolTipIcon.Info); }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException) { /* notifications are optional */ }
    }

    /// <summary>One click on the tray icon: hide when the window is open, otherwise open it.</summary>
    private void TrayIconClicked() =>
        TrayStartup.Toggle(IsVisible, WindowState == WindowState.Minimized, ComponentDispatcher.IsThreadModal, HideToTray, RestoreFromTray);

    // ---- Settings card ----

    private void LoadWindowSettings()
    {
        _loadingWindowSettings = true;
        try
        {
            var (enabled, inTray, thisExe) = WindowsStartup.Read();
            if (enabled) _config.StartInTray = inTray; // Keep the launch preference consistent with the setting shown.
            StartWithWindowsCheck.IsChecked = enabled;
            StartInTrayCheck.IsChecked = enabled ? inTray : _config.StartInTray;
            StartInTrayCheck.IsEnabled = true;
            StartupMovedText.Visibility = enabled && !thisExe ? Visibility.Visible : Visibility.Collapsed;
            MinimizeToTrayCheck.IsChecked = _config.MinimizeToTray;
            CloseToTrayCheck.IsChecked = _config.CloseToTray;
            ShowInTaskbarCheck.IsChecked = _config.ShowInTaskbar;
            ConfirmExitCheck.IsChecked = _config.ConfirmExit;
            RememberWindowCheck.IsChecked = _config.RememberWindow;
            TrayNotificationsCheck.IsChecked = _config.TrayNotifications;
            ControllerNavigationCheck.IsChecked = _config.ControllerNavigation;
            BackupSavesBeforeUpdateCheck.IsChecked = _config.BackupSavesBeforeUpdate;
            FillTrayLaunchBox();
        }
        finally { _loadingWindowSettings = false; }
    }

    private void StartupSetting_Changed(object sender, RoutedEventArgs e)
    {
        if (_loadingWindowSettings) return;
        var enabled = StartWithWindowsCheck.IsChecked == true;
        var inTray = StartInTrayCheck.IsChecked == true;
        try
        {
            WindowsStartup.Apply(enabled, inTray);
            _config.StartInTray = inTray;
            SaveShellState();
            WindowSettingsStatus.Text = Localizer.T(enabled
                ? inTray ? "SimpLoaderVI starts with Windows, in the tray." : "SimpLoaderVI starts with Windows."
                : "SimpLoaderVI does not start with Windows.");
        }
        catch (Exception ex) when (ex is ArgumentException or System.IO.IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            WindowSettingsStatus.Text = Localizer.T("Could not change starting with Windows:") + " " + ex.Message;
        }
        LoadWindowSettings();
    }

    private void WindowSetting_Changed(object sender, RoutedEventArgs e)
    {
        if (_loadingWindowSettings) return;
        _config.MinimizeToTray = MinimizeToTrayCheck.IsChecked == true;
        _config.CloseToTray = CloseToTrayCheck.IsChecked == true;
        _config.ShowInTaskbar = ShowInTaskbarCheck.IsChecked == true;
        _config.ConfirmExit = ConfirmExitCheck.IsChecked == true;
        _config.RememberWindow = RememberWindowCheck.IsChecked == true;
        _config.TrayNotifications = TrayNotificationsCheck.IsChecked == true;
        _config.ControllerNavigation = ControllerNavigationCheck.IsChecked == true;
        if (_gamepad != null) _gamepad.Enabled = _config.ControllerNavigation;
        ShowInTaskbar = _config.ShowInTaskbar || _trayIcon == null;
        if (_config.RememberWindow) RememberBounds();
        WindowSettingsStatus.Text = _configService.Save(_config) ? Localizer.T("Saved.") : Localizer.T("Not saved: ") + _configService.LastSaveError;
    }
}
