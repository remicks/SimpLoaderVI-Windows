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
    private RadioButton? _lastNavigationButton;
    private List<InstalledRunnerEntry> _installedNavigation = [];
    private bool _refreshingInstalledNavigation;

    private void RefreshInstalledNavigation()
    {
        if (_refreshingInstalledNavigation || InstalledRunnerNavigation == null || _profiles == null || _config == null) return;
        _refreshingInstalledNavigation = true;
        try
        {
            var entries = InstalledRunnerLibrary.Build(_config, _profiles, RunnerInstalled,
                InstalledRunnerLibrary.Available(() => NvidiaInstalled), InstalledRunnerLibrary.Available(() => FoxHoundInstalled), InstalledRunnerLibrary.Available(() => ReVIctoryInstalled), File.Exists);
            foreach (var (button, key) in new[] { (NvidiaNavButton, "runner:nvidia"), (FoxHoundNavButton, "tool:foxhound"), (ReVIctoryNavButton, "tool:revictory") })
            {
                button.Visibility = entries.Any(x => x.Key == key) ? Visibility.Visible : Visibility.Collapsed;
                if (button.Content is Grid grid && grid.Children.OfType<TextBlock>().FirstOrDefault() is { } icon)
                    icon.Text = RunnerIcons.Resolve(_config, key).Glyph;
                button.ContextMenu ??= IconMenu(key, button.ToolTip?.ToString() ?? key);
            }
            InstalledLibraryEmpty.Visibility = entries.Count == 0 && !_config.SidebarCollapsed ? Visibility.Visible : Visibility.Collapsed;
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
                if (entry.Key == selected?.Key) { button.IsChecked = true; _lastNavigationButton = button; }
                button.Checked += Nav_Checked;
            }
            if (selected != null && entries.All(x => x.Key != selected.Key)) LaunchNavButton.IsChecked = true;
            UpdateShellLayout();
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
        if (sender is not RadioButton { Tag: InstalledRunnerEntry entry }) return true;
        if (entry.Profile == null) return true;
        if (LocalRunnerDetails.Visibility == Visibility.Visible && (_librarySelection == null || RunnerRegistry.Key(_librarySelection) != entry.Key) && !CanDiscardLocalLoaderEdits())
        {
            if (_lastNavigationButton != null) _lastNavigationButton.IsChecked = true; else LaunchNavButton.IsChecked = true;
            return false;
        }
        // Refresh under the selection guard: selecting a navigation row never starts a runner.
        RefreshRunnerLibrary(selectProfile: entry.Profile);
        UpdateConsoleState(); UpdateGpuState(); UpdateRunnerLegendAndButtons(Selected); UpdateLeilaButtons();
        _ = RefreshVersionAsync();
        ActivityTabs.SelectedIndex = 0;
        Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded, new Action(() =>
        {
            if (_librarySelection != null && RunnerRegistry.Key(_librarySelection) == entry.Key)
                RunnerLibraryDetailsScroll.ScrollToVerticalOffset(RunnerAddTools.ActualHeight + 10);
        }));
        return true;
    }

    private static TextBlock Glyph(string glyph) => new() { Text = glyph, FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"), FontSize = 18, VerticalAlignment = VerticalAlignment.Center };
    private ContextMenu IconMenu(string key, string name)
    {
        var menu = new ContextMenu();
        var item = new MenuItem { Header = "Choose icon" };
        item.Click += (_, _) => ChooseRunnerIcon(key, name);
        menu.Items.Add(item); return menu;
    }
    private void LibraryIcon_Click(object sender, RoutedEventArgs e)
    {
        if (_librarySelection is { } entry) ChooseRunnerIcon(RunnerRegistry.Key(entry), entry.Name);
    }
    private void BuiltinIcon_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string key }) ChooseRunnerIcon(key, key switch { "runner:nvidia" => "Darner", "tool:foxhound" => "FoxHound", _ => "ReVIctory" });
    }
    private void ChooseRunnerIcon(string key, string name)
    {
        var win = NewDialog("Choose icon", 520, 430);
        var selected = RunnerIcons.Resolve(_config, key).Id;
        var panel = new WrapPanel();
        var buttons = new List<RadioButton>();
        foreach (var choice in RunnerIcons.Choices)
        {
            var content = new StackPanel { Orientation = Orientation.Horizontal };
            content.Children.Add(Glyph(choice.Glyph));
            content.Children.Add(new TextBlock { Text = Localizer.T(choice.Name), Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
            var button = new RadioButton { Content = content, GroupName = "RunnerIcon", IsChecked = choice.Id == selected,
                Tag = choice.Id, MinHeight = 42, Width = 136, Margin = new Thickness(0, 0, 10, 8) };
            AutomationProperties.SetName(button, Localizer.T(choice.Name));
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
            RefreshRunnerLibrary(); RefreshInstalledNavigation(); RefreshGameLibrary(); win.Close();
        };
        var reset = new Button { Content = "Use default", Style = (Style)FindResource("SecondaryButton") };
        reset.Click += (_, _) => { foreach (var button in buttons) button.IsChecked = Equals(button.Tag, RunnerIcons.DefaultId(key)); };
        var cancel = new Button { Content = "Cancel", IsCancel = true, Style = (Style)FindResource("SecondaryButton") };
        var title = new TextBlock { Text = name, Tag = "UserContent", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 12) };
        win.Content = DialogLayout([title, panel, error], reset, save, cancel);
        win.ShowDialog();
    }
}
