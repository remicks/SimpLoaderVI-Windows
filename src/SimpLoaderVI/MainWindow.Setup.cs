// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    /// <summary>A small window in the launcher's colours with one text box. Null when cancelled.</summary>
    private string? AskText(string title, string label, string initial)
    {
        var box = new TextBox
        {
            Text = initial, Style = (Style)FindResource("ModernTextBox"), MaxLength = 40
        };
        string? result = null;
        var win = NewDialog(title, 420, 190);
        var ok = new Button { Content = "OK", Style = (Style)FindResource("PrimaryActionButton"), Padding = new Thickness(22, 8, 22, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        ok.Click += (_, _) => { result = box.Text; win.Close(); };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new UIElement[] { Txt(label), box }, ok, cancel);
        win.Loaded += (_, _) => { box.Focus(); box.SelectAll(); };
        win.ShowDialog();
        return result;
    }

    /// <summary>
    /// Copies redacted text and says so on the button, then puts the button's own label back after a few seconds, so a
    /// "busy" message never stays on it.
    /// </summary>
    private static void CopyWithFeedback(Button copy, string text)
    {
        if (copy.Tag is not string label) copy.Tag = label = copy.Content as string ?? "Copy";
        try { Clipboard.SetText(Redact.Text(text)); copy.Content = Localizer.T("Copied"); }
        catch (Exception ex) when (ex is System.Runtime.InteropServices.ExternalException) { copy.Content = Localizer.T("The clipboard is busy. Try again."); }
        var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        timer.Tick += (_, _) => { timer.Stop(); copy.Content = Localizer.T(label); };
        timer.Start();
    }

    private static Brush Hex(string hex) => ThemeService.FromLegacyHex(hex);

    /// <summary>Dialog text; the color follows the theme, including a theme change while the dialog is open.</summary>
    private static TextBlock Txt(string text, double size = 13, string color = "#CBD5E1")
    {
        var block = new TextBlock { Text = text, FontSize = size, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) };
        if (ThemeService.LegacyBrushes.TryGetValue(color, out var key)) block.SetResourceReference(TextBlock.ForegroundProperty, key);
        else block.Foreground = Hex(color);
        return block;
    }

    private Window NewDialog(string title, double width, double height)
    {
        var win = new Window
        {
            Title = title, Owner = this, Width = Math.Min(width, Math.Max(320, SystemParameters.WorkArea.Width - 40)),
            Height = Math.Min(height, Math.Max(240, SystemParameters.WorkArea.Height - 40)), WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Icon = Icon, ShowInTaskbar = false, ResizeMode = ResizeMode.CanResize
        };
        DialogChrome.Apply(win);
        win.Loaded += (_, _) => Localizer.Apply(win);   // the launcher language
        return win;
    }

    /// <summary>
    /// Dialog buttons share the page footers' size and spacing; the main action stays accented and a delete stays red.
    /// </summary>
    private static void UseFooterStyle(Button button)
    {
        if (Application.Current?.MainWindow is not { } shell) return;
        string? Key(Style? style) => style == null ? null
            : new[] { "FooterPrimaryButton", "FooterDangerButton", "FooterButton", "PrimaryActionButton", "AccentActionButton", "PrimaryButton", "DangerButton", "SecondaryButton" }
                .FirstOrDefault(k => ReferenceEquals(shell.TryFindResource(k), style));
        var footer = Key(button.Style) switch
        {
            "FooterPrimaryButton" or "FooterDangerButton" or "FooterButton" => null,
            "PrimaryActionButton" or "AccentActionButton" or "PrimaryButton" => "FooterPrimaryButton",
            "DangerButton" => "FooterDangerButton",
            null when button.Style != null => null,   // a style of its own is kept
            _ => "FooterButton",
        };
        if (footer == null || shell.TryFindResource(footer) is not Style style) return;
        button.Style = style;
        button.ClearValue(Control.PaddingProperty);
        button.ClearValue(FrameworkElement.MarginProperty);
    }

    private static UIElement DialogLayout(IEnumerable<UIElement> body, params Button[] buttons)
    {
        // Enter runs the dialog's main action when it names none itself. Never a red (delete) button.
        if (!buttons.Any(b => b.IsDefault) && Application.Current?.MainWindow is { } shell)
        {
            var primary = shell.TryFindResource("PrimaryActionButton");
            var footerPrimary = shell.TryFindResource("FooterPrimaryButton");
            if (buttons.FirstOrDefault(b => b.Style != null && (ReferenceEquals(b.Style, primary) || ReferenceEquals(b.Style, footerPrimary))) is { } main) main.IsDefault = true;
        }
        foreach (var b in buttons) UseFooterStyle(b);
        var grid = new Grid { Margin = new Thickness(20) };
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var items = body.ToList();
        if (items.OfType<ListBox>().Count() == 1)
        {
            // A card list takes the room that's left and scrolls itself, so it's never cut off or scrolled twice.
            var fill = new Grid();
            for (var i = 0; i < items.Count; i++)
            {
                fill.RowDefinitions.Add(new RowDefinition { Height = items[i] is ListBox ? new GridLength(1, GridUnitType.Star) : GridLength.Auto });
                Grid.SetRow(items[i], i);
                fill.Children.Add(items[i]);
            }
            grid.Children.Add(fill);
        }
        else
        {
            var stack = new StackPanel();
            foreach (var e in items) stack.Children.Add(e);
            grid.Children.Add(new ScrollViewer { Content = stack, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled });
        }
        var bar = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        foreach (var b in buttons) bar.Children.Add(b);
        Grid.SetRow(bar, 1);
        grid.Children.Add(bar);
        return grid;
    }

    // ---- Home > Quick Play --------------------------------------------------------------------------------------

    private bool _oneClickUpdateReady;   // the button says "Update" (a check found something)

    private RunnerProfile? OneClickProfile =>
        string.IsNullOrEmpty(_config.OneClickRunnerId) ? null : _profiles.FirstOrDefault(p => p.Id == _config.OneClickRunnerId);

    private void UpdateOneClickState()
    {
        if (QuickPlayLaunchDetailsText != null && _quickPlayReviewedKey != null && _quickPlayReviewedKey != OneClickProfile?.Id)
        {
            QuickPlayLaunchDetailsText.Visibility = Visibility.Collapsed;
            _quickPlayReviewedKey = null;
        }
        if (OneClickInfoText == null) return;
        var p = OneClickProfile;
        var has = p != null;
        var nvidia = p != null && IsNvidiaProfile(p);
        OneClickInfoText.Text = has
            ? $"Runner: {p!.Name}. Check for runner updates, Build, then Play."
            : "Set up once: pick a runner and its settings. After that it is just Check for runner updates, Build and Play.";
        OneClickSetupButton.Visibility = has ? Visibility.Collapsed : Visibility.Visible;
        OneClickCheckButton.Visibility = OneClickBuildButton.Visibility = OneClickPlayButton.Visibility = has ? Visibility.Visible : Visibility.Collapsed;
        OneClickCheckButton.Content = _oneClickUpdateReady ? "Update runner" : "Check for runner updates";
        OneClickBuildButton.IsEnabled = has && !nvidia;
        OneClickBuildButton.ToolTip = nvidia ? "Darner has nothing to build: Update downloads darner.exe." : null;
        OneClickChangeButton.IsEnabled = has;
        OneClickDeleteButton.IsEnabled = has;
        if (!has) OneClickStatusText.Text = "";
    }

    private void OneClickGear_Click(object sender, RoutedEventArgs e) => OpenMenu(OneClickMenu, OneClickGearButton);

    /// <summary>Opens a button's menu under it (keyboard: arrows move, Enter picks, Esc closes).</summary>
    private static void OpenMenu(ContextMenu menu, FrameworkElement under)
    {
        menu.PlacementTarget = under;
        menu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
        menu.IsOpen = true;
    }

    private void OneClickDelete_Click(object sender, RoutedEventArgs e)
    {
        OneClickMenu.IsOpen = false;
        if (OneClickProfile == null) return;
        if (LocBox.Show("Delete the Quick Play setup? Installed runners and their settings are kept.", "Delete setup",
                MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK) return;
        _config.OneClickRunnerId = "";
        _configService.SaveInBackground(_config);
        _oneClickUpdateReady = false;
        UpdateOneClickState();
    }

    private void OneClickChange_Click(object sender, RoutedEventArgs e)
    {
        OneClickMenu.IsOpen = false;
        if (OneClickProfile is { } p) ShowRunnerSettingsPopup(p, finishSetup: false);
    }

    /// <summary>New Setup: pick a runner, then its settings in a pop-up; Save finishes the setup.</summary>
    private void OneClickNewSetup_Click(object sender, RoutedEventArgs e)
    {
        OneClickMenu.IsOpen = false;
        if (OneClickProfile != null &&
            LocBox.Show("Start a new setup? It replaces the current one.", "New setup", MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK)
            return;

        var list = new ListBox
        {
            ItemsSource = _profiles.ToList(), DisplayMemberPath = "Name", FontSize = 13, Height = 260
        };
        // The default runner (Darner) is picked first.
        list.SelectedItem = _profiles.FirstOrDefault(p => p.Id == new AppConfig().SelectedRunnerId) ?? _profiles.FirstOrDefault();
        RunnerProfile? picked = null;
        var win = NewDialog("New setup", 460, 440);
        var next = new Button { Content = "Next", Style = (Style)FindResource("PrimaryActionButton"), Padding = new Thickness(22, 8, 22, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        next.Click += (_, _) => { picked = list.SelectedItem as RunnerProfile; if (picked != null) win.Close(); };
        cancel.Click += (_, _) => win.Close();
        list.MouseDoubleClick += (_, _) => { picked = list.SelectedItem as RunnerProfile; if (picked != null) win.Close(); };
        win.Content = DialogLayout(new UIElement[] { Txt("1. Choose the runner for Quick Play:", 14, "#F8FAFC"), list }, next, cancel);
        win.ShowDialog();
        if (picked != null) ShowRunnerSettingsPopup(picked, finishSetup: true);
    }

    /// <summary>
    /// Shows the runner's own settings (the same controls as on the Nvidia page, or in Settings) in a pop-up: the controls are
    /// moved into the pop-up and put back when it closes. "Save" saves them, closes the pop-up and, for a new setup, finishes it.
    /// </summary>
    private void ShowRunnerSettingsPopup(RunnerProfile profile, bool finishSetup, bool repositorySettings = true)
    {
        if (profile.IsCustom && repositorySettings)
        {
            if (EditRepository(profile) && finishSetup)
            { _config.OneClickRunnerId = profile.Id; IncludeInLibrary(InstalledRunnerLibrary.KeyOf(profile)); _configService.SaveInBackground(_config); UpdateOneClickState(); RefreshInstalledNavigation(); }
            return;
        }
        Expander host;
        string title;
        if (IsNvidiaProfile(profile))
        {
            host = NvSettingsExpander;
            title = "Darner: DLSS settings";
            LoadNvidiaSettings();
        }
        else
        {
            host = RunnerSettingsExpander;
            title = $"{profile.Name}: Recommended settings & Launch options";
            _launchOptionsTarget = profile;
            LoadLaunchOptionsEditor();
        }

        if (host.Content is not UIElement content) return;

        // Cancel puts back what was there before the pop-up: launch options save themselves while typing, so a copy is kept.
        var optionsBefore = _launchStore.Get(profile.Id) is { } o
            ? new RunnerLaunchOptions { Env = new Dictionary<string, string>(o.Env, StringComparer.OrdinalIgnoreCase), ExtraArgs = o.ExtraArgs, Presets = [.. o.Presets] }
            : new RunnerLaunchOptions();

        var scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var save = new Button
        {
            Content = finishSetup ? "Save and finish setup" : "Save and close", Style = (Style)FindResource("PrimaryActionButton"),
            Padding = new Thickness(22, 8, 22, 8), Margin = new Thickness(0, 0, 8, 0)
        };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog(title, 940, 760);
        win.InputBindings.Add(new System.Windows.Input.KeyBinding(new ShellCommand(() =>
        { if (save.IsEnabled) save.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); }),
            new System.Windows.Input.KeyGesture(System.Windows.Input.Key.S, System.Windows.Input.ModifierKeys.Control)));
        win.MinWidth = 700;
        var grid = new Grid { Margin = new Thickness(20) };
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.Children.Add(scroller);
        var bar = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        if (!IsNvidiaProfile(profile))
        {
            var preset = new Button { Content = "Save as preset", Style = (Style)FindResource("SecondaryButton"),
                IsEnabled = _launchOptionsRunner != null, Margin = new Thickness(0, 0, 8, 0) };
            preset.Click += SavePreset_Click;
            bar.Children.Add(preset);
        }
        bar.Children.Add(save);
        bar.Children.Add(cancel);
        Grid.SetRow(bar, 1);
        grid.Children.Add(bar);
        win.Content = grid;

        var saved = false;
        save.Click += (_, _) =>
        {
            if (!SaveRunnerSettings(profile)) return;
            saved = true;
            win.Close();
        };
        cancel.Click += (_, _) => win.Close();
        try
        {
            host.Content = null;
            scroller.Content = content;
            win.ShowDialog();
        }
        finally
        {
            scroller.Content = null;
            host.Content = content;
        }

        if (!saved) RevertRunnerSettings(profile, optionsBefore);
        if (saved && finishSetup)
        {
            _config.OneClickRunnerId = profile.Id;
            // Quick Play's runner is one the user chose: it belongs in the Library like one added with Add runners.
            if (!profile.IsCustom) IncludeInLibrary(InstalledRunnerLibrary.KeyOf(profile));
            _configService.SaveInBackground(_config);
            RefreshInstalledNavigation();
            _oneClickUpdateReady = false;
            if (!IsNvidiaProfile(profile)) RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(p => p.Id == profile.Id);
            UpdateOneClickState();
            OneClickStatusText.Text = "Setup saved. Press Check for runner updates.";
        }
    }

    /// <summary>Saves what the pop-up shows; false (pop-up stays open) when something is missing.</summary>
    private bool SaveRunnerSettings(RunnerProfile profile)
    {
        if (IsNvidiaProfile(profile))
        {
            // Locked until the game ran once (it creates the settings file): then there is nothing to save yet.
            return !NvSettingsBody.IsEnabled || NvSaveSettings();
        }
        _launchOptionsSaveTimer?.Stop();
        return SaveLaunchOptions();
    }

    /// <summary>Cancel in the settings pop-up: the edits made in it are undone.</summary>
    private void RevertRunnerSettings(RunnerProfile profile, RunnerLaunchOptions optionsBefore)
    {
        if (IsNvidiaProfile(profile))
        {
            _nvDirty = false;
            LoadNvidiaSettings();   // shows the file again
        }
        else
        {
            _launchOptionsSaveTimer?.Stop();
            _launchStore.Set(profile.Id, optionsBefore);
            if (_launchStore.Save() is { } problem) Log("[!] " + problem);
            LoadLaunchOptionsEditor();
        }
    }

    // Check Update / Update ------------------------------------------------------------------------------------

    private async void OneClickCheck_Click(object sender, RoutedEventArgs e)
    {
        if (OneClickProfile is not { } p) return;

        if (_oneClickUpdateReady)
        {
            _oneClickUpdateReady = false;
            UpdateOneClickState();
            if (IsNvidiaProfile(p))
            {
                NvidiaNavButton.IsChecked = true;
                NvidiaInstall_Click(this, new RoutedEventArgs());
            }
            else
            {
                FocusRunner(p);   // its page shows the progress; the log is in Activity
                if (_config.ReviewBeforeBuild) UpdateSource_Click(this, new RoutedEventArgs());
                else Install_Click(this, new RoutedEventArgs());
            }
            return;
        }

        OneClickCheckButton.IsEnabled = false;
        OneClickStatusText.Text = "Checking...";
        try
        {
            if (IsNvidiaProfile(p))
            {
                if (!NvidiaInstalled) { _oneClickUpdateReady = true; OneClickStatusText.Text = "darner.exe is not downloaded yet. Press Update."; }
                else
                {
                    var latest = (await GetLatestNvidiaAsync()).Tag;
                    if (ReleaseVersions.IsUpdate(_config.NvidiaTag, latest))
                    { _oneClickUpdateReady = true; OneClickStatusText.Text = $"A new release is available ({latest}). Press Update."; }
                    else OneClickStatusText.Text = $"Up to date (release {latest}).";
                }
            }
            else if (IsMissingCustomUrl(p))
            {
                OneClickStatusText.Text = "This Custom Runner has no GitHub URL yet. Use the gear > Change Settings.";
            }
            else
            {
                var st = await _runners.CheckForUpdateAsync(p);
                switch (st)
                {
                    case UpdateStatus.UpToDate: OneClickStatusText.Text = "Up to date."; break;
                    case UpdateStatus.UpdateAvailable: _oneClickUpdateReady = true; OneClickStatusText.Text = "A new release is available. Press Update."; break;
                    case UpdateStatus.NotInstalled: _oneClickUpdateReady = true; OneClickStatusText.Text = "Not installed yet. Press Update to download it, then Build."; break;
                    default: OneClickStatusText.Text = "Could not check (offline or git missing)."; break;
                }
            }
        }
        catch (Exception ex)
        {
            OneClickStatusText.Text = "Could not check: " + ex.Message;
        }
        finally
        {
            OneClickCheckButton.IsEnabled = true;
            UpdateOneClickState();
        }
    }

    private void OneClickBuild_Click(object sender, RoutedEventArgs e)
    {
        if (OneClickProfile is not { } p || IsNvidiaProfile(p)) return;
        FocusRunner(p);
        Install_Click(this, new RoutedEventArgs());   // Build with Review Before Build on, else download and build
    }

    private void OneClickPlay_Click(object sender, RoutedEventArgs e)
    {
        if (OneClickProfile is not { } p) return;
        // Play never stops a running game (Launch_Click would treat a second click as Stop).
        if (RefuseWhileStorageWorkActive("Play")) return;
        // Not there yet: Play starts with the check (which then offers Update) instead of failing in the log.
        var installed = IsNvidiaProfile(p) ? NvidiaInstalled : RunnerInstalled(p);
        if (!installed)
        {
            OneClickCheck_Click(sender, e);
            return;
        }
        if (IsNvidiaProfile(p))
        {
            NvidiaNavButton.IsChecked = true;
            NvidiaFramegen_Click(this, new RoutedEventArgs());
            return;
        }
        FocusRunner(p);
        Launch_Click(this, new RoutedEventArgs());
    }
}
