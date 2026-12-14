// SPDX-License-Identifier: GPL-3.0-only
using System.Drawing;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using SimpLoaderVI.Services;
using Forms = System.Windows.Forms;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private Forms.NotifyIcon? _trayIcon;
    private Icon? _trayImage;
    private Forms.ContextMenuStrip? _trayMenu;
    private Forms.ToolStripItem? _trayToggleItem;
    private bool _exitRequested;
    private readonly Dictionary<RadioButton, Thickness> _navigationMargins = new();

    private void InitializeShell()
    {
        // The theme is already applied by the constructor just before this; applying it again rebuilt every brush.
        AppearanceModeBox.ItemsSource = ThemeCatalog.Modes;
        AppearanceModeBox.SelectedItem = ThemeCatalog.Modes.Contains(_config.ThemeMode) ? _config.ThemeMode : "Dark";
        AppearanceAccentBox.ItemsSource = ThemeCatalog.Presets.Select(p => p.Name).ToArray();
        AppearanceAccentBox.SelectedItem = ThemeCatalog.NormalizePreset(_config.AccentName);
        AppearanceHexBox.Text = _config.CustomAccent;
        // Typing a colour means "use my colour": the preset switches to Custom so Save applies it.
        AppearanceHexBox.TextChanged += (_, _) =>
        {
            if (AppearanceHexBox.IsKeyboardFocusWithin && ThemeCatalog.ValidHex(AppearanceHexBox.Text))
                AppearanceAccentBox.SelectedItem = "Custom";
        };
        AppearanceFontBox.ItemsSource = ThemeCatalog.UiFonts.ToArray();
        AppearanceFontBox.SelectedItem = ThemeCatalog.NormalizeUiFont(_config.UiFont);
        AppearanceHeadingFontBox.ItemsSource = ThemeCatalog.HeadingFonts;
        AppearanceHeadingFontBox.SelectedItem = ThemeCatalog.NormalizeHeadingFont(_config.HeadingFont);
        AppearanceHeadingFontBox.SelectionChanged += (_, _) => UpdateHeadingFontHint();
        UpdateHeadingFontHint();
        AppearanceBackgroundBox.ItemsSource = ThemeCatalog.BackgroundNames.ToList();
        AppearanceBackgroundBox.SelectedItem = ThemeCatalog.NormalizeBackground(_config.Background);
        InitializeAppearancePreview();
        LoadWindowSettings();
        ShowInTaskbar = _config.ShowInTaskbar;
        foreach (var item in SidebarNavigation.Children.OfType<RadioButton>().Concat(SidebarFooterNav.Children.OfType<RadioButton>()))
            _navigationMargins[item] = item.Margin;
        UpdateShellLayout();
        SizeChanged += (_, _) => UpdateShellLayout();
        // Without a taskbar button a minimized window would have nowhere to go, so it goes to the tray.
        StateChanged += (_, _) =>
        {
            if (WindowState == WindowState.Minimized && _trayIcon != null && (_config.MinimizeToTray || !ShowInTaskbar)) HideToTray();
        };
        // Signing out or shutting down: close without questions (Windows would wait on a dialog nobody sees).
        if (Application.Current != null) Application.Current.SessionEnding += (_, _) => { _exitRequested = true; RememberBounds(); CloseActivityWindowForExit(); SaveShellState(); _configService.Flush(TimeSpan.FromSeconds(5)); };
        Closing += (_, e) =>
        {
            if (e.Cancel) return;
            if (_config.CloseToTray && !_exitRequested && _trayIcon != null)
            {
                e.Cancel = true;
                HideToTray();
                return;
            }
            // A real exit (not hiding to the tray): only then are unsaved edits and running work asked about. The tray's
            // Exit asks before it calls Close (RequestExit), because a closing window cannot be shown again.
            if (!_exitRequested && !CanExitNow(windowClosing: true)) { e.Cancel = true; return; }
            RememberBounds();
            CloseActivityWindowForExit();
            SaveShellState();
        };
        // The window is gone: queued settings writes finish before the process ends.
        Closed += (_, _) => _configService.Flush(TimeSpan.FromSeconds(5));
        Loaded += (_, _) =>
        {
            InitializeTray();
            ShowInTaskbar = _config.ShowInTaskbar || _trayIcon == null;
            // Activity was open last time: make room for it the same way as when it is opened.
            if (_config.ActivityVisible && _config.ActivityDetached) { if (!_startingInTray) DetachActivity(); }
            else if (_config.ActivityVisible && !_startingInTray) { GrowForActivity(); UpdateShellLayout(); }
        };
        App.IsFileWorkActive = () => FileWorkActive;
        Closed += (_, _) => { _trayIcon?.Dispose(); _trayMenu?.Dispose(); _trayImage?.Dispose(); ThemeService.Dispose(); };
        InputBindings.Add(new KeyBinding(new ShellCommand(() => ToggleSidebar_Click(this, new RoutedEventArgs())), new KeyGesture(Key.B, ModifierKeys.Control)));
        InputBindings.Add(new KeyBinding(new ShellCommand(() => ToggleActivity_Click(this, new RoutedEventArgs())), new KeyGesture(Key.J, ModifierKeys.Control)));
        // Launcher updates need a release repository (ProductInfo.UpdateRepository), which is not set yet: until then the
        // update controls are hidden instead of showing buttons that cannot work.
        if (ProductInfo.UpdateRepository == null)
        {
            CheckLauncherUpdateButton.Visibility = Visibility.Collapsed;
            AutoUpdateToggle.Visibility = Visibility.Collapsed;
            LauncherUpdateStatusText.Text = $"SimpLoaderVI v{LauncherUpdateService.CurrentVersionString}. New versions are shared as release downloads.";
            HelpAppUpdatesButton.Visibility = Visibility.Collapsed;
        }
    }

    /// <summary>
    /// Whether the launcher may close now. Never while files are being written (a half-replaced save or runner
    /// folder must not be left behind); asks first when a game or loader is running or a loader has unsaved edits.
    /// </summary>
    private bool CanExitNow(bool windowClosing)
    {
        // Exit from the tray: the questions need the window. WPF refuses Show() on a window that is already closing
        // (InvalidOperationException), so a hidden window is only brought back before Close() is called.
        var gameRunning = _launchCts != null || _nvidiaRunning || _reviRunning || _localLoaderProcess != null;
        if (!IsVisible && !windowClosing && (FileWorkActive || gameRunning || HasLocalLoaderEdits() || _editors.Values.Any(x => x.Draft.Dirty) || _runnerPages.Values.Any(x => x.Dirty))) RestoreFromTray();
        if (FileWorkActive)
        {
            LocBox.Show(this, "A download, install or save operation is still running. Wait for it to finish, then exit.",
                ProductInfo.Name, MessageBoxButton.OK, MessageBoxImage.Information);
            return false;
        }
        if (gameRunning)
        {
            var answer = LocBox.Show(this, "A game or loader is still running. Exit the launcher anyway?",
                ProductInfo.Name, MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes) return false;
        }
        if (!CanDiscardLocalLoaderEdits() || !CanDiscardEditorChanges()) return false;
        // Ask before exiting (Settings): only when nothing above already asked.
        if (_config.ConfirmExit && !gameRunning && !HasLocalLoaderEdits())
        {
            if (!IsVisible && !windowClosing) RestoreFromTray();
            return LocBox.Show(this, "Exit SimpLoaderVI?", ProductInfo.Name, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
        }
        return true;
    }

    private void UpdateShellLayout()
    {
        if (_config == null || NavColumn == null) return;
        var collapsed = _config.SidebarCollapsed;
        NavColumn.Width = new GridLength(collapsed ? 76 : 224);
        LibraryAddNavButton.Visibility = _installedNavigation.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        SidebarBrandBlock.Visibility = SidebarFooter.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
        // Folded: the group names give way to thin rules between the groups.
        foreach (var element in SidebarNavigation.Children.OfType<FrameworkElement>())
        {
            if (Equals(element.Tag, "NavGroup")) element.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
            else if (Equals(element.Tag, "NavRule")) element.Visibility = collapsed ? Visibility.Visible : Visibility.Collapsed;
        }
        foreach (var (item, margin) in _navigationMargins)
        {
            item.Margin = collapsed ? new Thickness(0, 3, 0, 3) : margin;
            item.Padding = collapsed ? new Thickness(4, 0, 4, 0) : new Thickness(10, 0, 10, 0);
            if (item.Content is Grid grid)
                foreach (var label in grid.Children.OfType<TextBlock>().Where(t => Equals(t.Tag, "NavLabel")))
                    label.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
        }
        // In its own window the panel takes no room here.
        var inPanel = _config.ActivityVisible && !ActivityDetached;
        ActivityPanel.Visibility = inPanel ? Visibility.Visible : Visibility.Collapsed;
        // Keep page actions accessible even when a small/maximized screen cannot grow.
        ActivityColumn.Width = new GridLength(inPanel ? ActivityPanelWidth : 0);
        Grid.SetColumn(ActivityPanel, 2);
        ActivityPanel.Width = double.NaN;
        ActivityPanel.HorizontalAlignment = HorizontalAlignment.Stretch;
        ActivityToggleButton.Content = _config.ActivityVisible ? "Hide activity" : "Activity";
    }

    /// <summary>Window layout and other small state: written in the background, never waited for.</summary>
    private void SaveShellState() => _configService.SaveInBackground(_config);
    private void ToggleSidebar_Click(object sender, RoutedEventArgs e)
    {
        _config.SidebarCollapsed = !_config.SidebarCollapsed;
        UpdateShellLayout();
        SaveShellState();
    }
    private void ToggleActivity_Click(object sender, RoutedEventArgs e)
    {
        SetActivityVisible(!_config.ActivityVisible);
        SaveShellState();
    }

    private const double ActivityWidth = 380;
    private double _activityGrownBy;      // how much opening the Activity panel widened the window (0: it did not)
    private double _activityMovedBy;      // how far left it had to move for that, at a screen's right edge

    /// <summary>
    /// Opens or closes the Activity panel. A normal window narrower than 1400 grows to the right by the panel's width
    /// (moving left only as far as the screen's edge needs, as far as the screen allows), so the panel sits beside
    /// the page instead of covering it; closing gives the space back.
    /// </summary>
    private void SetActivityVisible(bool visible)
    {
        if (_activityWindow is { } window)
        {
            // In its own window: Activity shows or hides that window.
            _config.ActivityVisible = visible;
            if (visible) { window.Show(); window.Activate(); }
            else window.Hide();
            UpdateShellLayout();
            return;
        }
        if (visible != _config.ActivityVisible)
        {
            _config.ActivityVisible = visible;
            if (visible) GrowForActivity();
            else ShrinkAfterActivity();
        }
        UpdateShellLayout();
    }

    private void GrowForActivity()
    {
        if (!IsLoaded || WindowState != WindowState.Normal || _activityGrownBy > 0 || ActualWidth >= 1400) return;
        var handle = new System.Windows.Interop.WindowInteropHelper(this).Handle;
        var area = ScreenArea(System.Windows.Forms.Screen.FromHandle(handle).WorkingArea);
        var width = Math.Min(ActualWidth + ActivityPanelWidth, area.Width);
        var grow = width - ActualWidth;
        if (grow < ActivityPanelWidth * 0.75) return;   // no room to grow: the page shares the available width instead
        var moveBy = Math.Max(0, Left + width - area.Right);
        _activityMovedBy = Math.Min(moveBy, Left - area.Left);
        Left -= _activityMovedBy;
        _activityGrownBy = grow;
        Width = width;
    }

    private void ShrinkAfterActivity()
    {
        if (_activityGrownBy <= 0) return;
        if (WindowState == WindowState.Normal)
        {
            Width = Math.Max(MinWidth, ActualWidth - _activityGrownBy);
            Left += _activityMovedBy;
        }
        _activityGrownBy = _activityMovedBy = 0;
    }
    private void OpenMainRepository_Click(object sender, RoutedEventArgs e) => OpenSite("https://github.com/remicks/SimpLoaderVI-Windows");

    private void GoDarner_Click(object sender, RoutedEventArgs e) => NvidiaNavButton.IsChecked = true;
    private void GoReVIctory_Click(object sender, RoutedEventArgs e) => ReVIctoryNavButton.IsChecked = true;
    private void ShowDarnerLog_Click(object sender, RoutedEventArgs e) => ShowActivity(1);

    private void ShowActivity(int tab = 0)
    {
        ActivityTabs.SelectedIndex = tab;
        SetActivityVisible(true);
    }

    private void SaveAppearance_Click(object sender, RoutedEventArgs e)
    {
        if (AppearanceAccentBox.SelectedItem as string == "Custom" && !ThemeCatalog.ValidHex(AppearanceHexBox.Text))
        {
            ThemeSettingsStatus.Text = Localizer.T("Enter a color in #RRGGBB format.");
            RaiseLiveStatus(ThemeSettingsStatus);
            AppearanceHexBox.Focus();
            return;
        }
        _appearanceDraftRevision.Changed();
        var before = (_config.ThemeMode, _config.AccentName, _config.CustomAccent, _config.UiFont, _config.HeadingFont, _config.Background);
        try
        {
            _config.ThemeMode = AppearanceModeBox.SelectedItem as string ?? "Dark";
            _config.AccentName = AppearanceAccentBox.SelectedItem as string ?? ThemeCatalog.DefaultPreset;
            if (ThemeCatalog.ValidHex(AppearanceHexBox.Text)) _config.CustomAccent = ThemeCatalog.NormalizeHex(AppearanceHexBox.Text);
            _config.UiFont = AppearanceFontBox.SelectedItem as string ?? "Segoe UI";
            _config.HeadingFont = ThemeCatalog.NormalizeHeadingFont(AppearanceHeadingFontBox.SelectedItem as string);
            _config.Background = ThemeCatalog.NormalizeBackground(AppearanceBackgroundBox.SelectedItem as string);
            if (!_configService.Save(_config)) throw new System.IO.IOException(_configService.LastSaveError);
            ThemeService.Apply(_config);
            ThemeSettingsStatus.Text = "Appearance saved.";
            PaletteTransferStatus.Text = "";
            EditorCheckpoint("appearance", saved: true);
        }
        catch (Exception ex)
        {
            (_config.ThemeMode, _config.AccentName, _config.CustomAccent, _config.UiFont, _config.HeadingFont, _config.Background) = before;
            ThemeSettingsStatus.Text = "Could not save settings: " + ex.Message;
            RaiseLiveStatus(ThemeSettingsStatus);
        }
    }

    /// <summary>Says so when the chosen heading font is missing from this build, so headings use the interface font.</summary>
    private void UpdateHeadingFontHint()
    {
        var name = AppearanceHeadingFontBox.SelectedItem as string;
        var missing = name != null && name != ThemeCatalog.SameAsInterfaceFont && !ThemeService.BundledFontFamilies().Contains(name);
        HeadingFontHint.Text = missing ? name + " could not be loaded from this build, so headings use the interface font." : "";
        HeadingFontHint.Visibility = missing ? Visibility.Visible : Visibility.Collapsed;
    }

    // The tray menu is a Windows Forms menu, outside the window: its labels are translated here on a language change.
    private readonly List<(Forms.ToolStripItem Item, string English)> _trayLabels = new();

    private void TranslateTrayMenu()
    {
        foreach (var (item, english) in _trayLabels) item.Text = Localizer.T(english);
        UpdateTrayLaunchItem();
        UpdateTrayToggleItem();
    }

    private void UpdateTrayToggleItem()
    {
        if (_trayToggleItem == null) return;
        _trayToggleItem.Text = Localizer.T(TrayStartup.ShouldHide(IsVisible, WindowState == WindowState.Minimized) ? "Hide" : "Open");
        _trayToggleItem.Enabled = !ComponentDispatcher.IsThreadModal;
    }

    private void OpenTraySettings()
    {
        if (ComponentDispatcher.IsThreadModal) return;
        RestoreFromTray();
        SettingsNavButton.IsChecked = true;
    }

    private void InitializeTray()
    {
        if (_trayIcon != null) return;
        try
        {
            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("SimpLoaderVI.TrayIcon")
                ?? throw new InvalidOperationException("The tray icon resource is missing.");
            using var icon = new Icon(stream);
            _trayImage = (Icon)icon.Clone();
            var menu = _trayMenu = new Forms.ContextMenuStrip();
            void Add(string label, Action action)
            {
                var item = menu.Items.Add(Localizer.T(label), null, (_, _) => Dispatcher.BeginInvoke(action));
                _trayLabels.Add((item, label));
            }
            _trayToggleItem = menu.Items.Add(Localizer.T("Open"), null, (_, _) => Dispatcher.BeginInvoke(TrayIconClicked));
            menu.Opening += (_, _) => UpdateTrayToggleItem();
            _trayLaunchItem = new Forms.ToolStripMenuItem("", null, (_, _) => Dispatcher.BeginInvoke(TrayLaunch))
            {
                Font = new System.Drawing.Font(menu.Font, System.Drawing.FontStyle.Bold)   // the one action that starts something
            };
            menu.Items.Add(_trayLaunchItem);
            UpdateTrayLaunchItem();
            Add("Add runners", () => { RestoreFromTray(); OpenAddRunnersWizard(); });
            Add("Activity", () => { RestoreFromTray(); ShowActivity(); });
            Add("Settings", OpenTraySettings);
            menu.Items.Add(new Forms.ToolStripSeparator());
            // No release repository yet: there is nothing to check, so the menu does not offer it.
            if (ProductInfo.UpdateRepository != null)
                Add("Check for app updates", () => { if (ComponentDispatcher.IsThreadModal) return; OpenTraySettings(); FocusSettingsSection(SettingsUpdatesCard); CheckLauncherUpdate_Click(this, new RoutedEventArgs()); });
            Add("Exit", RequestExit);
            _trayIcon = new Forms.NotifyIcon { Icon = _trayImage, Text = ProductInfo.Name, ContextMenuStrip = menu, Visible = true };
            // One left click opens or hides the window (a double click counts once: Windows sends one click for it).
            _trayIcon.MouseClick += (_, e) => { if (e.Button == Forms.MouseButtons.Left) Dispatcher.BeginInvoke(TrayIconClicked); };
        }
        catch (Exception ex)
        {
            _trayIcon?.Dispose(); _trayIcon = null;
            _trayMenu?.Dispose(); _trayMenu = null;
            _trayToggleItem = null;
            _trayLaunchItem = null;
            _trayLabels.Clear();
            _trayImage?.Dispose(); _trayImage = null;
            Log("Tray icon unavailable: " + ex.Message);
        }
    }

    private void RestoreFromTray()
    {
        if (_startingInTray) PrepareFirstShow();
        Show();
        if (_config.ActivityVisible) _activityWindow?.Show();
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        Activate();
    }

    /// <summary>Exit from the tray menu: asks its questions first (the window may be hidden), then closes for real.</summary>
    private void RequestExit()
    {
        if (!CanExitNow(windowClosing: false)) return;
        _exitRequested = true;
        Close();
        if (IsLoaded) _exitRequested = false;   // something else cancelled the close
    }

    private sealed class ShellCommand(Action execute) : ICommand
    {
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => execute();
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
