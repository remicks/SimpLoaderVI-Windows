using System.Drawing;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AmericasLauncher.Services;
using Forms = System.Windows.Forms;

namespace AmericasLauncher;

public partial class MainWindow
{
    private Forms.NotifyIcon? _trayIcon;
    private Icon? _trayImage;
    private Forms.ContextMenuStrip? _trayMenu;
    private bool _exitRequested;
    private readonly Dictionary<RadioButton, Thickness> _navigationMargins = new();

    private void InitializeShell()
    {
        ThemeService.Apply(_config);
        AppearanceModeBox.ItemsSource = ThemeCatalog.Modes;
        AppearanceModeBox.SelectedItem = ThemeCatalog.Modes.Contains(_config.ThemeMode) ? _config.ThemeMode : "Dark";
        AppearanceAccentBox.ItemsSource = ThemeCatalog.Presets.Select(p => p.Name).ToArray();
        AppearanceAccentBox.SelectedItem = ThemeCatalog.Presets.Any(p => p.Name == _config.AccentName) ? _config.AccentName : ThemeCatalog.DefaultPreset;
        AppearanceHexBox.Text = _config.CustomAccent;
        AppearanceFontBox.ItemsSource = new[] { "Segoe UI", "Segoe UI Variable Text", "Aptos", "Calibri", "Tahoma" };
        AppearanceFontBox.SelectedItem = _config.UiFont;
        AppearanceHeadingFontBox.ItemsSource = ThemeCatalog.HeadingFonts;
        AppearanceHeadingFontBox.SelectedItem = ThemeCatalog.NormalizeHeadingFont(_config.HeadingFont);
        AppearanceHeadingFontBox.SelectionChanged += (_, _) => UpdateHeadingFontHint();
        UpdateHeadingFontHint();
        MinimizeToTrayCheck.IsChecked = _config.MinimizeToTray;
        CloseToTrayCheck.IsChecked = _config.CloseToTray;
        foreach (var item in SidebarNavigation.Children.OfType<RadioButton>()) _navigationMargins[item] = item.Margin;
        UpdateShellLayout();
        SizeChanged += (_, _) => UpdateShellLayout();
        StateChanged += (_, _) => { if (_config.MinimizeToTray && WindowState == WindowState.Minimized && _trayIcon != null) Hide(); };
        Closing += (_, e) =>
        {
            if (_config.CloseToTray && !_exitRequested && _trayIcon != null && !e.Cancel)
            {
                e.Cancel = true;
                Hide();
            }
        };
        Loaded += (_, _) => InitializeTray();
        Closed += (_, _) => { _trayIcon?.Dispose(); _trayMenu?.Dispose(); _trayImage?.Dispose(); ThemeService.Dispose(); };
        InputBindings.Add(new KeyBinding(new ShellCommand(() => ToggleSidebar_Click(this, new RoutedEventArgs())), new KeyGesture(Key.B, ModifierKeys.Control)));
        InputBindings.Add(new KeyBinding(new ShellCommand(() => ToggleActivity_Click(this, new RoutedEventArgs())), new KeyGesture(Key.J, ModifierKeys.Control)));
        AutoUpdateToggle.IsEnabled = ProductInfo.UpdateRepository != null;
        AutoUpdateToggle.ToolTip = "Automatic launcher updates are unavailable until this app has its own release repository.";
    }

    private void UpdateShellLayout()
    {
        if (_config == null || NavColumn == null) return;
        var collapsed = _config.SidebarCollapsed;
        NavColumn.Width = new GridLength(collapsed ? 76 : 224);
        SidebarBrandText.Visibility = SidebarSubtitle.Visibility = SidebarSourceLink.Visibility = SidebarVersionText.Visibility = LanguageBox.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
        foreach (var (item, margin) in _navigationMargins)
        {
            item.Margin = collapsed ? new Thickness(0, 3, 0, 3) : margin;
            item.Padding = collapsed ? new Thickness(4, 0, 4, 0) : new Thickness(10, 0, 10, 0);
            if (item.Content is Grid grid)
                foreach (var label in grid.Children.OfType<TextBlock>().Where(t => Equals(t.Tag, "NavLabel")))
                    label.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
        }
        ActivityPanel.Visibility = _config.ActivityVisible ? Visibility.Visible : Visibility.Collapsed;
        var docked = ActualWidth >= 1400;
        ActivityColumn.Width = new GridLength(_config.ActivityVisible && docked ? 380 : 0);
        Grid.SetColumn(ActivityPanel, docked ? 2 : 1);
        ActivityPanel.Width = docked ? double.NaN : Math.Min(380, Math.Max(280, ActualWidth - (collapsed ? 100 : 248)));
        ActivityPanel.HorizontalAlignment = docked ? HorizontalAlignment.Stretch : HorizontalAlignment.Right;
        ActivityToggleButton.Content = _config.ActivityVisible ? "Hide activity" : "Activity";
    }

    private void SaveShellState()
    {
        try { _configService.Save(_config); }
        catch (Exception ex) { Log("Could not save window preferences: " + ex.Message); }
    }
    private void ToggleSidebar_Click(object sender, RoutedEventArgs e)
    {
        _config.SidebarCollapsed = !_config.SidebarCollapsed;
        UpdateShellLayout();
        SaveShellState();
    }
    private void ToggleActivity_Click(object sender, RoutedEventArgs e)
    {
        _config.ActivityVisible = !_config.ActivityVisible;
        UpdateShellLayout();
        SaveShellState();
    }
    private void OpenLocalLoaders_Click(object sender, RoutedEventArgs e) => LocalLoadersNavButton.IsChecked = true;
    private void ShowActivity(int tab = 0)
    {
        _config.ActivityVisible = true;
        ActivityTabs.SelectedIndex = tab;
        UpdateShellLayout();
    }

    private void SaveAppearance_Click(object sender, RoutedEventArgs e)
    {
        if (AppearanceAccentBox.SelectedItem as string == "Custom" && !ThemeCatalog.ValidHex(AppearanceHexBox.Text))
        {
            ThemeSettingsStatus.Text = "Enter a color in #RRGGBB format.";
            AppearanceHexBox.Focus();
            return;
        }
        var before = (_config.ThemeMode, _config.AccentName, _config.CustomAccent, _config.UiFont, _config.HeadingFont, _config.MinimizeToTray, _config.CloseToTray);
        try
        {
            _config.ThemeMode = AppearanceModeBox.SelectedItem as string ?? "Dark";
            _config.AccentName = AppearanceAccentBox.SelectedItem as string ?? ThemeCatalog.DefaultPreset;
            if (ThemeCatalog.ValidHex(AppearanceHexBox.Text)) _config.CustomAccent = ThemeCatalog.NormalizeHex(AppearanceHexBox.Text);
            _config.UiFont = AppearanceFontBox.SelectedItem as string ?? "Segoe UI";
            _config.HeadingFont = ThemeCatalog.NormalizeHeadingFont(AppearanceHeadingFontBox.SelectedItem as string);
            _config.MinimizeToTray = MinimizeToTrayCheck.IsChecked == true;
            _config.CloseToTray = CloseToTrayCheck.IsChecked == true;
            _configService.Save(_config);
            ThemeService.Apply(_config);
            ThemeSettingsStatus.Text = "Appearance and tray settings saved.";
        }
        catch (Exception ex)
        {
            (_config.ThemeMode, _config.AccentName, _config.CustomAccent, _config.UiFont, _config.HeadingFont, _config.MinimizeToTray, _config.CloseToTray) = before;
            ThemeSettingsStatus.Text = "Could not save settings: " + ex.Message;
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

    private void InitializeTray()
    {
        if (_trayIcon != null) return;
        try
        {
            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("SimpLoaderVI.Icon")
                ?? throw new InvalidOperationException("The tray icon resource is missing.");
            using var icon = new Icon(stream);
            _trayImage = (Icon)icon.Clone();
            var menu = _trayMenu = new Forms.ContextMenuStrip();
            void Add(string label, Action action) => menu.Items.Add(label, null, (_, _) => Dispatcher.BeginInvoke(action));
            Add("Show / Hide", () => { if (IsVisible && WindowState != WindowState.Minimized) Hide(); else RestoreFromTray(); });
            Add("Local Loaders", () => { RestoreFromTray(); LocalLoadersNavButton.IsChecked = true; });
            Add("Activity", () => { RestoreFromTray(); ShowActivity(); });
            menu.Items.Add(new Forms.ToolStripSeparator());
            Add("Check for updates", () => { RestoreFromTray(); SettingsNavButton.IsChecked = true; CheckLauncherUpdate_Click(this, new RoutedEventArgs()); });
            Add("Exit", () => { _exitRequested = true; Close(); if (IsLoaded) _exitRequested = false; });
            _trayIcon = new Forms.NotifyIcon { Icon = _trayImage, Text = ProductInfo.Name, ContextMenuStrip = menu, Visible = true };
            _trayIcon.DoubleClick += (_, _) => Dispatcher.BeginInvoke(RestoreFromTray);
        }
        catch (Exception ex)
        {
            _trayIcon?.Dispose(); _trayIcon = null;
            _trayMenu?.Dispose(); _trayMenu = null;
            _trayImage?.Dispose(); _trayImage = null;
            Log("Tray icon unavailable: " + ex.Message);
        }
    }

    private void RestoreFromTray()
    {
        Show();
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        Activate();
    }

    private sealed class ShellCommand(Action execute) : ICommand
    {
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => execute();
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
