// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private void RunnerLibraryBody_SizeChanged(object sender, SizeChangedEventArgs e) => ArrangeRunnerLibrary(RunnerLibraryBody, RunnerLibraryDetailsScroll);
    public static void ArrangeRunnerLibrary(Grid body, ScrollViewer details)
    {
        if (body == null || details == null) return;
        var narrow = body.ActualWidth < 640;
        var columns = body.ColumnDefinitions; var rows = body.RowDefinitions;
        columns[0].MinWidth = narrow ? 0 : 220; columns[2].MinWidth = narrow ? 0 : 280;
        columns[0].Width = new GridLength(narrow ? 1 : .9, GridUnitType.Star);
        columns[1].Width = new GridLength(narrow ? 0 : 14); columns[2].Width = narrow ? new GridLength(0) : new GridLength(1.6, GridUnitType.Star);
        if (body.Children.OfType<ComboBox>().FirstOrDefault(x => x.Name == "RunnerCompactBox") is { } compact) compact.Visibility = narrow ? Visibility.Visible : Visibility.Collapsed;
        if (body.Children.OfType<ListBox>().FirstOrDefault() is { } list) list.Visibility = narrow ? Visibility.Collapsed : Visibility.Visible;
        rows[0].Height = narrow ? GridLength.Auto : new GridLength(1, GridUnitType.Star);
        rows[1].Height = new GridLength(narrow ? 10 : 0); rows[2].Height = narrow ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        Grid.SetColumn(details, narrow ? 0 : 2); Grid.SetRow(details, narrow ? 2 : 0);
    }
    private bool _refreshingRunnerLibrary;
    private RunnerProfile? _librarySelection;

    private void RunnerLibraryFilter_Changed(object sender, RoutedEventArgs e)
    { if (_profiles != null) RefreshRunnerLibrary(); }

    private void RefreshRunnerLibrary(LocalLoader? selectLocal = null, RunnerProfile? selectProfile = null)
    {
        if (RunnerBox == null || _profiles == null || _launchProfiles == null) return;
        var selectedKey = selectLocal != null ? RunnerRegistry.LoaderKey(selectLocal.Id)
            : selectProfile != null ? RunnerRegistry.Key(selectProfile)
            : _librarySelection != null ? RunnerRegistry.Key(_librarySelection)
            : RunnerBox.SelectedItem is RunnerProfile current ? RunnerRegistry.Key(current) : null;
        var all = RunnerRegistry.LibraryProfiles(_launchProfiles, _config.LocalLoaders);
        foreach (var profile in all) profile.IconGlyph = RunnerIcons.Resolve(_config, RunnerRegistry.Key(profile)).Glyph;
        var query = RunnerLibrarySearch.Text.Trim();
        var kind = RunnerLibraryKindBox.SelectedIndex;
        var visible = all.Where(p => (query.Length == 0 || p.Name.Contains(query, StringComparison.OrdinalIgnoreCase) || (p.Notes ?? "").Contains(query, StringComparison.OrdinalIgnoreCase)) &&
            (kind <= 0 || kind == 1 && !p.IsCustom && !p.IsLocalLoader || kind == 2 && p.IsCustom || kind == 3 && p.IsLocalLoader)).ToList();
        _refreshingRunnerLibrary = true;
        try
        {
            RunnerBox.ItemsSource = visible;
            RunnerBox.SelectedItem = visible.FirstOrDefault(p => RunnerRegistry.Key(p) == selectedKey);
            RunnerLibraryCount.Text = $"{visible.Count} / {all.Count}";
        }
        finally { _refreshingRunnerLibrary = false; }
        // Filtering does not discard an editor's draft or silently change the selected operation target.
        if (RunnerBox.SelectedItem is RunnerProfile selected) _librarySelection = selected;
        else if (selectLocal != null || selectProfile != null)
            _librarySelection = all.FirstOrDefault(p => RunnerRegistry.Key(p) == selectedKey);
        ShowRunnerLibrarySelection();
        RefreshInstalledNavigation();
    }

    private bool AcceptRunnerLibrarySelection()
    {
        if (_refreshingRunnerLibrary) return false;
        if (LocalRunnerDetails.Visibility == Visibility.Visible && !CanDiscardLocalLoaderEdits())
        {
            _refreshingRunnerLibrary = true;
            RunnerBox.SelectedItem = _librarySelection;
            _refreshingRunnerLibrary = false;
            return false;
        }
        if (LocalRunnerDetails.Visibility == Visibility.Visible) LoadLocalLoaderEditor(_editingLocalLoader);
        _librarySelection = RunnerBox.SelectedItem as RunnerProfile;
        return true;
    }

    private void ShowRunnerLibrarySelection()
    {
        if (SourceRunnerDetails == null) return;
        var entry = _librarySelection ?? RunnerBox.SelectedItem as RunnerProfile;
        _librarySelection = entry;
        if (entry is { IsLocalLoader: false }) UpdateMissingPathsBanner(); else MissingPathsBanner.Visibility = Visibility.Collapsed;
        if (entry != null) RunnerColorLegendTitle.Text = entry.Name;
        LibraryIconButton.Visibility = entry != null ? Visibility.Visible : Visibility.Collapsed;
        LibraryEditRepositoryButton.IsEnabled = false;
        LibraryEditRepositoryButton.Visibility = Visibility.Collapsed;
        LibraryRemoveRepositoryButton.IsEnabled = entry?.IsCustom == true;
        SourceRunnerDetails.Visibility = entry is { IsLocalLoader: false } ? Visibility.Visible : Visibility.Collapsed;
        LocalRunnerDetails.Visibility = entry?.IsLocalLoader == true ? Visibility.Visible : Visibility.Collapsed;
        RunnerDataDetails.Visibility = entry != null ? Visibility.Visible : Visibility.Collapsed;
        RunnerLibraryEmpty.Visibility = entry == null ? Visibility.Visible : Visibility.Collapsed;
        if (entry?.LocalLoader is { } loader && _editingLocalLoader?.Id != loader.Id) LoadLocalLoaderEditor(loader);
        if (entry != null)
        {
            var paths = _config.RunnerDataLocations.GetValueOrDefault(RunnerRegistry.Key(entry));
            LibrarySavesFolder.Text = paths?.Saves ?? "";
            LibraryModsFolder.Text = paths?.Mods ?? "";
        }
    }

    private void ShowLocalRunnerDraft()
    {
        _refreshingRunnerLibrary = true;
        RunnerBox.SelectedItem = null;
        _librarySelection = null;
        _refreshingRunnerLibrary = false;
        SourceRunnerDetails.Visibility = Visibility.Collapsed;
        LocalRunnerDetails.Visibility = Visibility.Visible;
        RunnerDataDetails.Visibility = Visibility.Collapsed;
        RunnerLibraryEmpty.Visibility = Visibility.Collapsed;
        ScrollToRunnerEditor();
    }

    private void ScrollToRunnerEditor() => Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded, new Action(() =>
    {
        if (LaunchView.Visibility == Visibility.Visible) RunnerLibraryDetailsScroll.ScrollToVerticalOffset(RunnerAddTools.ActualHeight + 10);
    }));

    private void AddRepository_Click(object sender, RoutedEventArgs e) => AddRepositoryToLibrary();
    private void EditRepository_Click(object sender, RoutedEventArgs e) => AddRepositoryToLibrary();
    private void PortAddRunner_Click(object sender, RoutedEventArgs e) => AddRepositoryToLibrary();
    private bool EditRepository(RunnerProfile? profile, string? suggestedName = null, string? suggestedUrl = null)
    {
        AddRepositoryToLibrary();
        return false;
    }

    private void RemoveRepository_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { IsCustom: true } profile || RefuseWhileStorageWorkActive("Removing a runner entry")) return;
        if (LocBox.Show(this, $"Remove '{profile.Name}' from the library? Its source, runtime and data folders stay on disk.", "Remove runner entry", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        if (RefuseWhileStorageWorkActive("Removing a runner entry")) return;
        var previous = _config.CustomRunnerProfiles;
        _config.CustomRunnerProfiles = previous.Where(p => p.Id != profile.Id).ToList();
        var wasRemoved = _config.RemovedRunnerIds.Contains(profile.Id);
        if (!wasRemoved) _config.RemovedRunnerIds.Add(profile.Id);
        if (!_configService.Save(_config)) { _config.CustomRunnerProfiles = previous; if (!wasRemoved) _config.RemovedRunnerIds.Remove(profile.Id); return; }
        _profiles.Remove(profile); _launchProfiles.Remove(profile); _librarySelection = null;
        // Retain legacy metadata and on-disk files for recovery; tombstones prevent migration from recreating a removed legacy entry.
        RefreshRunnerLibrary();
    }

    private void LibraryLaunchOptions_Click(object sender, RoutedEventArgs e)
    { if (Selected is { } profile) ShowRunnerSettingsPopup(profile, finishSetup: false, repositorySettings: false); }

    private void ChooseLibraryDataFolder_Click(object sender, RoutedEventArgs e)
    {
        if (_librarySelection is { } entry) ChooseRunnerDataFolder(entry, (sender as FrameworkElement)?.Tag as string == "saves");
    }
    private void ChooseRunnerDataFolder(RunnerProfile entry, bool saves)
    {
        if (RefuseWhileStorageWorkActive("Changing a runner's data location")) return;
        var picker = new OpenFolderDialog { Title = saves ? "Choose this runner's saves folder" : "Choose this runner's mods folder" };
        if (picker.ShowDialog(this) != true) return;
        if (RefuseWhileStorageWorkActive("Changing a runner's data location")) return;
        if (SafeStorage.ProblemWithRegisteredDataFolder(picker.FolderName) is { } problem) { LocBox.Show(this, problem, "Runner data folder", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        var key = RunnerRegistry.Key(entry);
        var old = _config.RunnerDataLocations.GetValueOrDefault(key);
        var updated = new RunnerDataPaths { Saves = old?.Saves ?? "", Mods = old?.Mods ?? "" };
        if (saves) updated.Saves = picker.FolderName; else updated.Mods = picker.FolderName;
        var candidates = _config.RunnerDataLocations.Where(x => x.Key != key).Select(x => x.Value).Append(updated);
        if (SafeStorage.ProblemWithRunnerDataLocations(candidates) is { } overlap)
        { LocBox.Show(this, overlap, "Runner data folder", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        _config.RunnerDataLocations[key] = updated;
        if (!_configService.Save(_config))
        { if (old == null) _config.RunnerDataLocations.Remove(key); else _config.RunnerDataLocations[key] = old; return; }
        ApplyRegistryDataProtection();
        ShowRunnerLibrarySelection();
    }
    private void LibraryViewSaves_Click(object sender, RoutedEventArgs e)
    { if (_librarySelection is { } entry) { _saveRunner = RunnerRegistry.Key(entry); SaveNavButton.IsChecked = true; RefreshSavePage(); } }
    private void LibraryViewMods_Click(object sender, RoutedEventArgs e)
    { if (_librarySelection is { } entry) { _modsRunner = RunnerRegistry.Key(entry); ModsNavButton.IsChecked = true; RefreshModsPage(); } }
    private void ApplyRegistryDataProtection()
    {
        var native = NativePackages.Protection(); SafeStorage.ProtectManagedRuntimeFolders(native.Roots, native.Data);
        SafeStorage.ProtectRegisteredDataFolders(
        _config.RunnerDataLocations.Values.Where(x => x != null).SelectMany(x => new[] { x.Saves, x.Mods })
            .Concat(_config.LocalLoaders.Concat(_config.CustomRunnerProfiles.Where(p => p.NativeLaunch != null).Select(p => p.NativeLaunch!)).Where(x => x.LarpRuntime).SelectMany(x => new[] { x.DataDirectory, x.CacheDirectory })).Append(NativePackages.PersistentRoot),
        _config.RunnerDataLocations.Values.Where(x => x != null).Select(x => x.Saves));
    }

}
