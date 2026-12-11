// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private List<InstalledRunnerEntry> _installedNavigation = [];
    private bool _refreshingInstalledNavigation;

    private void RefreshInstalledNavigation()
    {
        if (_refreshingInstalledNavigation || InstalledRunnerNavigation == null || _profiles == null || _config == null) return;
        _refreshingInstalledNavigation = true;
        try
        {
            if (_config.LibraryRunners == null)
            {
                _config.LibraryRunners = InstalledRunnerLibrary.Migrate(_profiles, RunnerInstalled,
                    InstalledRunnerLibrary.Available(() => NvidiaInstalled), InstalledRunnerLibrary.Available(() => ReVIctoryInstalled));
                _configService.SaveInBackground(_config);
            }
            var entries = InstalledRunnerLibrary.Build(_config, _profiles);
            foreach (var entry in entries.Where(x => x.Profile != null))
                if (_runnerPages.TryGetValue(entry.Key, out var page)) page.RefreshIdentity(entry.Profile!, entry.Glyph);
            foreach (var (button, key) in new[] { (NvidiaNavButton, InstalledRunnerLibrary.DarnerKey), (ReVIctoryNavButton, InstalledRunnerLibrary.ReVIctoryKey) })
            {
                button.Visibility = entries.Any(x => x.Key == key) ? Visibility.Visible : Visibility.Collapsed;
                if (button.Visibility != Visibility.Visible && button.IsChecked == true) HomeNavButton.IsChecked = true;
                if (button.Content is Grid grid && grid.Children.OfType<TextBlock>().FirstOrDefault() is { } icon)
                    icon.Text = RunnerIcons.Resolve(_config, key).Glyph;
                button.ContextMenu ??= IconMenu(key, button.ToolTip?.ToString() ?? key);
            }
            LibraryAddNavButton.Visibility = entries.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            if (_installedNavigation.Select(x => (x.Key, x.Name, x.IconId)).SequenceEqual(entries.Select(x => (x.Key, x.Name, x.IconId))))
            {
                foreach (var row in InstalledRunnerNavigation.Children.OfType<RadioButton>())
                    if (row.Tag is InstalledRunnerEntry old) row.Tag = entries.First(x => x.Key == old.Key);
                return;
            }
            var selected = InstalledRunnerNavigation.Children.OfType<RadioButton>().FirstOrDefault(x => x.IsChecked == true)?.Tag as InstalledRunnerEntry;
            foreach (var old in InstalledRunnerNavigation.Children.OfType<RadioButton>()) _navigationMargins.Remove(old);
            InstalledRunnerNavigation.Children.Clear();
            _installedNavigation = entries;
            foreach (var entry in entries.Where(x => x.Profile != null))
            {
                var button = CreateInstalledRunnerButton(entry, (Style)FindResource("NavRadioStyle"));
                button.ContextMenu = IconMenu(entry.Key, entry.Name);
                InstalledRunnerNavigation.Children.Add(button);
                _navigationMargins[button] = button.Margin;
                if (entry.Key == selected?.Key) button.IsChecked = true;
                button.Checked += Nav_Checked;
            }
            if (selected != null && entries.All(x => x.Key != selected.Key)) { _activeRunnerPageKey = null; HomeNavButton.IsChecked = true; }
            UpdateShellLayout();
            // Settings > Launch from the tray menu offers the Library: keep it and the tray item in step with it.
            FillTrayLaunchBox();
            UpdateTrayLaunchItem();
        }
        finally { _refreshingInstalledNavigation = false; }
    }

    /// <summary>Used by the isolated render checks as well as the live sidebar.</summary>
    public static RadioButton CreateInstalledRunnerButton(InstalledRunnerEntry entry, Style style)
    {
        var grid = new Grid { Tag = "UserContent" };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24) });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        var icon = Glyph(entry.Glyph); icon.SetResourceReference(TextBlock.ForegroundProperty, "AccentTextBrush");
        var label = new TextBlock { Text = entry.Name, Tag = "NavLabel", Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.NoWrap, TextTrimming = TextTrimming.CharacterEllipsis };
        Grid.SetColumn(label, 1); grid.Children.Add(icon); grid.Children.Add(label);
        var button = new RadioButton { GroupName = "Nav", Content = grid, Tag = entry, ToolTip = entry.Name, Style = style };
        AutomationProperties.SetName(button, entry.Name);
        return button;
    }

    private bool AcceptInstalledNavigation(object sender)
    {
        FreezeDedicatedSourcePages();
        if (sender is not RadioButton { Tag: InstalledRunnerEntry entry })
        {
            _activeRunnerPageKey = null;
            return true;
        }
        if (entry.Profile == null) return true;
        ShowDedicatedRunner(entry.Profile);
        ActivityTabs.SelectedIndex = 0;
        return true;
    }

    private bool OpenInstalledRunnerPage(RunnerProfile profile)
    {
        RefreshInstalledNavigation();
        var key = RunnerRegistry.Key(profile);
        var button = InstalledRunnerNavigation.Children.OfType<RadioButton>().FirstOrDefault(x => x.Tag is InstalledRunnerEntry entry && entry.Key == key);
        if (button == null) return false;
        button.IsChecked = true;
        return _activeRunnerPageKey == key;
    }

    /// <summary>
    /// Shows a runner's page so Install, Build and Launch act on it (Quick Play, the tray). A built-in runner that is not
    /// in the Library yet is added: using it from there is choosing it.
    /// </summary>
    private void FocusRunner(RunnerProfile profile)
    {
        var key = InstalledRunnerLibrary.KeyOf(profile);
        if (!profile.IsCustom && !InLibrary(key)) { IncludeInLibrary(key); _configService.SaveInBackground(_config); }
        if (OpenInstalledRunnerPage(profile)) return;
        // Not shown in the Library (its settings could not be saved): act on it without a page.
        _activeRunnerPageKey = null;
        HomeNavButton.IsChecked = true;
        RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(x => x.Id == profile.Id);
    }

    private bool InLibrary(string key) => _config.LibraryRunners?.Contains(key) == true;

    /// <summary>Adds a built-in runner to the Library in memory; the caller saves the settings.</summary>
    private void IncludeInLibrary(string key)
    {
        _config.LibraryRunners ??= [];
        if (!_config.LibraryRunners.Contains(key)) _config.LibraryRunners.Add(key);
    }

    /// <summary>Adds a built-in runner to the Library and saves; rolled back when the settings cannot be written.</summary>
    private bool AddToLibrary(string key)
    {
        if (InLibrary(key)) return true;
        IncludeInLibrary(key);
        if (!_configService.Save(_config))
        {
            _config.LibraryRunners!.Remove(key);
            LocBox.Show(this, Localizer.T("The Library could not be saved: ") + _configService.LastSaveError, Localizer.T("Add runners"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
        RefreshInstalledNavigation();
        return true;
    }

    /// <summary>Opens a Library entry: Darner's and ReVIctory's own pages, or the runner's page.</summary>
    private void OpenLibraryEntry(string key)
    {
        RefreshInstalledNavigation();
        if (key == InstalledRunnerLibrary.DarnerKey) { NvidiaNavButton.IsChecked = true; return; }
        if (key == InstalledRunnerLibrary.ReVIctoryKey) { ReVIctoryNavButton.IsChecked = true; return; }
        var button = InstalledRunnerNavigation.Children.OfType<RadioButton>().FirstOrDefault(x => x.Tag is InstalledRunnerEntry entry && entry.Key == key);
        if (button != null) button.IsChecked = true;
    }

    /// <summary>Takes a built-in runner out of the Library. Nothing is deleted: its files, saves and settings stay.</summary>
    private void RemoveFromLibrary(string key, string name)
    {
        if (!InLibrary(key) || RefuseWhileStorageWorkActive("Changing the Library")) return;
        if (LocBox.Show(this, string.Format(Localizer.T("Remove {0} from your Library? Its installed files, saves and settings stay on this PC. Add it again with Add runners."), name),
                Localizer.T("Remove from Library"), MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        var index = _config.LibraryRunners!.IndexOf(key);
        _config.LibraryRunners.RemoveAt(index);
        if (!_configService.Save(_config))
        {
            _config.LibraryRunners.Insert(index, key);
            LocBox.Show(this, Localizer.T("The Library could not be saved: ") + _configService.LastSaveError, Localizer.T("Remove from Library"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (_activeRunnerPageKey == key) { _activeRunnerPageKey = null; HomeNavButton.IsChecked = true; }
        RefreshInstalledNavigation();
    }

    private void RemoveBuiltinFromLibrary_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: string key }) RemoveFromLibrary(key, key == InstalledRunnerLibrary.DarnerKey ? "Darner" : "ReVIctory");
    }

    private void LibraryAddNav_Checked(object sender, RoutedEventArgs e)
    {
        LibraryAddNavButton.IsChecked = false;   // an action, not a page: the open page stays selected
        OpenAddRunnersWizard();
    }

    private static TextBlock Glyph(string glyph) => new() { Text = glyph, FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"), FontSize = 18, VerticalAlignment = VerticalAlignment.Center };
    private ContextMenu IconMenu(string key, string name)
    {
        var menu = new ContextMenu();
        var item = new MenuItem { Header = "Choose icon" };
        item.Click += (_, _) => ChooseRunnerIcon(key, name);
        menu.Items.Add(item);
        if (!key.StartsWith("loader:", StringComparison.Ordinal) && !key.StartsWith("runner:custom", StringComparison.OrdinalIgnoreCase))
        {
            var remove = new MenuItem { Header = "Remove from Library" };
            remove.Click += (_, _) => RemoveFromLibrary(key, name);
            menu.Items.Add(remove);
        }
        return menu;
    }
    private void LibraryIcon_Click(object sender, RoutedEventArgs e)
    {
        if (_librarySelection is { } entry) ChooseRunnerIcon(RunnerRegistry.Key(entry), entry.Name);
    }
    private void BuiltinIcon_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string key }) ChooseRunnerIcon(key, key == "runner:nvidia" ? "Darner" : "ReVIctory");
    }
    private void ChooseRunnerIcon(string key, string name)
    {
        var win = NewDialog("Choose icon", 520, 430);
        var selected = RunnerIcons.Resolve(_config, key).Id;
        var panel = new WrapPanel();
        var buttons = new List<RadioButton>();
        foreach (var choice in RunnerIcons.Choices)
        {
            var button = CreateRunnerIconChoice(choice, selected, (Style)FindResource("RunnerIconChoice"));
            buttons.Add(button); panel.Children.Add(button);
        }
        var error = new TextBlock { TextWrapping = TextWrapping.Wrap }; error.SetResourceReference(TextBlock.ForegroundProperty, "DangerBrush");
        var save = new Button { Content = "Save", IsDefault = true, Style = (Style)FindResource("PrimaryActionButton") };
        save.Click += (_, _) =>
        {
            var choice = buttons.FirstOrDefault(x => x.IsChecked == true)?.Tag as string;
            if (choice == null) return;
            var previous = _config.RunnerIcons.GetValueOrDefault(key);
            _config.RunnerIcons[key] = choice;
            if (!_configService.Save(_config))
            {
                if (previous == null) _config.RunnerIcons.Remove(key); else _config.RunnerIcons[key] = previous;
                error.Text = _configService.LastSaveError; return;
            }
            RefreshRunnerLibrary(); RefreshInstalledNavigation(); RefreshGameLibrary();
            if (_runnerPages.TryGetValue(key, out var page)) page.RefreshIdentity(page.Profile, RunnerIcons.Resolve(_config, key).Glyph);
            win.Close();
        };
        var reset = new Button { Content = "Use default", Style = (Style)FindResource("SecondaryButton") };
        reset.Click += (_, _) => { foreach (var button in buttons) button.IsChecked = Equals(button.Tag, RunnerIcons.DefaultId(key)); };
        var cancel = new Button { Content = "Cancel", IsCancel = true, Style = (Style)FindResource("SecondaryButton") };
        var title = new TextBlock { Text = name, Tag = "UserContent", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 12) };
        win.Content = DialogLayout([title, panel, error], reset, save, cancel);
        win.ShowDialog();
    }
    public static RadioButton CreateRunnerIconChoice(RunnerIcons.Choice choice, string selected, Style style)
    {
        var content = new StackPanel { Orientation = Orientation.Horizontal };
        content.Children.Add(Glyph(choice.Glyph));
        content.Children.Add(new TextBlock { Text = Localizer.T(choice.Name), Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        foreach (var label in content.Children.OfType<TextBlock>()) label.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
        var button = new RadioButton { Style = style, Content = content, GroupName = "RunnerIcon", IsChecked = choice.Id == selected,
            Tag = choice.Id, MinHeight = 42, Width = 136, Margin = new Thickness(0, 0, 10, 8) };
        AutomationProperties.SetName(button, Localizer.T(choice.Name));
        return button;
    }
}
