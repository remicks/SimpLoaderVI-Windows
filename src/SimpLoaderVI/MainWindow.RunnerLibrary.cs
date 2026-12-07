// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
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
        rows[0].Height = narrow ? new GridLength(Math.Clamp(body.ActualHeight * .32, 80, 170)) : new GridLength(1, GridUnitType.Star);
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
        LibraryEditRepositoryButton.IsEnabled = LibraryRemoveRepositoryButton.IsEnabled = entry?.IsCustom == true;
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
    }

    private void AddRepository_Click(object sender, RoutedEventArgs e)
    {
        if (RefuseWhileStorageWorkActive("Adding a repository")) return;
        if ((_librarySelection?.IsLocalLoader == true || _editingLocalLoader == null) && HasLocalLoaderEdits() && !CanDiscardLocalLoaderEdits()) return;
        EditRepository(null);
    }
    private void EditRepository_Click(object sender, RoutedEventArgs e) => EditRepository(Selected);
    private bool EditRepository(RunnerProfile? profile)
    {
        if (RefuseWhileStorageWorkActive("Editing a repository")) return false;
        if (profile != null && !profile.IsCustom)
        { LocBox.Show(this, "This is a built-in runner. Use Launch options to customize it, or add your own repository entry.", "Runner library", MessageBoxButton.OK, MessageBoxImage.Information); return false; }
        var win = NewDialog(profile == null ? "Add repository" : "Edit repository", 660, 540);
        var name = new TextBox { Text = profile?.Name ?? "", Margin = new Thickness(0, 4, 0, 12) };
        var url = new TextBox { Text = profile?.GitUrl ?? "", Margin = new Thickness(0, 4, 0, 12) };
        var exe = new TextBox { Text = profile?.Exe ?? @"target\release\victory.exe", Margin = new Thickness(0, 4, 0, 12) };
        var error = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 0) };
        foreach (var box in new[] { name, url, exe }) box.Style = (Style)FindResource("ModernTextBox");
        error.SetResourceReference(TextBlock.ForegroundProperty, "DangerBrush");
        System.Windows.Automation.AutomationProperties.SetName(name, "Runner name");
        System.Windows.Automation.AutomationProperties.SetName(url, "Repository URL");
        System.Windows.Automation.AutomationProperties.SetName(exe, "Built executable relative path");
        var accepted = false;
        var save = new Button { Content = "Save", Style = (Style)FindResource("PrimaryActionButton"), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        save.Click += (_, _) =>
        {
            try
            {
                if (RunnerService.ProblemWithGitUrl(url.Text) is { } problem) throw new InvalidDataException(problem);
                if (RunnerRegistry.ExecutableProblem(exe.Text.Trim()) is { } pathProblem) throw new InvalidDataException(pathProblem);
                if (string.IsNullOrWhiteSpace(name.Text)) throw new InvalidDataException("Enter a runner name.");
                var existing = profile;
                var item = existing ?? RunnerRegistry.CreateCustom(ConfigService.LoadProfiles().First(p => p.IsCustom), name.Text, url.Text);
                var old = (item.Name, item.GitUrl, item.Exe);
                var originChanged = RunnerService.NormalizeGitUrl(item.GitUrl) != RunnerService.NormalizeGitUrl(url.Text) || item.Exe != exe.Text.Trim();
                item.Name = name.Text.Trim(); item.GitUrl = url.Text.Trim(); item.Exe = exe.Text.Trim();
                var oldTrust = new List<string>(_config.TrustedSources);
                var oldVersion = _config.InstalledVersions.GetValueOrDefault(item.Id);
                if (originChanged) { _config.TrustedSources.Remove(item.Id); _config.InstalledVersions.Remove(item.Id); }
                if (existing == null) _config.CustomRunnerProfiles.Add(item);
                if (!_configService.Save(_config))
                {
                    if (existing == null) _config.CustomRunnerProfiles.Remove(item);
                    _config.TrustedSources = oldTrust;
                    if (oldVersion == null) _config.InstalledVersions.Remove(item.Id); else _config.InstalledVersions[item.Id] = oldVersion;
                    (item.Name, item.GitUrl, item.Exe) = old;
                    throw new IOException(_configService.LastSaveError);
                }
                if (existing == null) { _profiles.Add(item); _launchProfiles.Add(item); }
                RunnerService.ForgetRemoteHeads();
                RefreshRunnerLibrary(selectProfile: item);
                accepted = true; win.Close();
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException) { error.Text = ex.Message; }
        };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), IsCancel = true };
        win.Content = DialogLayout([new TextBlock { Text = "Name" }, name, new TextBlock { Text = "HTTPS repository URL" }, url,
            new TextBlock { Text = "Built executable (relative to source)" }, exe, error], save, cancel);
        win.ShowDialog();
        return accepted;
    }

    private void RemoveRepository_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { IsCustom: true } profile || RefuseWhileStorageWorkActive("Removing a runner entry")) return;
        if (LocBox.Show(this, $"Remove '{profile.Name}' from the library? Its source, runtime and data folders stay on disk.", "Remove runner entry", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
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
        if (_librarySelection is not { } entry || RefuseWhileStorageWorkActive("Changing a runner's data location")) return;
        var saves = (sender as FrameworkElement)?.Tag as string == "saves";
        var picker = new OpenFolderDialog { Title = saves ? "Choose this runner's saves folder" : "Choose this runner's mods folder" };
        if (picker.ShowDialog(this) != true) return;
        if (SafeStorage.ProblemWithRegisteredDataFolder(picker.FolderName) is { } problem) { LocBox.Show(this, problem, "Runner data folder", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        var key = RunnerRegistry.Key(entry);
        var old = _config.RunnerDataLocations.GetValueOrDefault(key);
        var updated = new RunnerDataPaths { Saves = old?.Saves ?? "", Mods = old?.Mods ?? "" };
        if (saves) updated.Saves = picker.FolderName; else updated.Mods = picker.FolderName;
        if (updated.Saves.Length > 0 && updated.Mods.Length > 0 &&
            (SafeStorage.IsSameOrInside(updated.Saves, updated.Mods) || SafeStorage.IsSameOrInside(updated.Mods, updated.Saves)))
        { LocBox.Show(this, "Saves and mods need separate folders that do not contain each other.", "Runner data folder", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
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
    private void ApplyRegistryDataProtection() => SafeStorage.ProtectRegisteredDataFolders(
        _config.RunnerDataLocations.Values.Where(x => x != null).SelectMany(x => new[] { x.Saves, x.Mods })
            .Concat(_config.LocalLoaders.Where(x => x.LarpRuntime).SelectMany(x => new[] { x.DataDirectory, x.CacheDirectory })));

}
