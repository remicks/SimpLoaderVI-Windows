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
        ScrollToRunnerEditor();
    }

    private void ScrollToRunnerEditor() => Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded, new Action(() =>
    {
        if (LaunchView.Visibility == Visibility.Visible) RunnerLibraryDetailsScroll.ScrollToVerticalOffset(RunnerAddTools.ActualHeight + 10);
    }));

    private void AddRepository_Click(object sender, RoutedEventArgs e)
    {
        if (RefuseWhileStorageWorkActive("Adding a repository")) return;
        if ((_librarySelection?.IsLocalLoader == true || _editingLocalLoader == null) && HasLocalLoaderEdits() && !CanDiscardLocalLoaderEdits()) return;
        EditRepository(null);
    }
    private void EditRepository_Click(object sender, RoutedEventArgs e) => EditRepository(Selected);

    /// <summary>Port Status > Add runner: opens Add repository with the project's name and address filled in and its type
    /// detected; nothing is saved until the user presses Save. A project the app already knows is added to the Library
    /// (built-in runners) or simply opened.</summary>
    private void PortAddRunner_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: RaceEntry { HasRepo: true } entry } || RunnerService.ProblemWithGitUrl(entry.RepoUrl) != null) return;
        if (LibraryRunnerFor(entry.RepoUrl) is { } known)
        {
            var key = InstalledRunnerLibrary.KeyOf(known);
            if (!known.IsCustom && !InLibrary(key) && !AddToLibrary(key)) return;
            OpenLibraryEntry(key);
            return;
        }
        AddRepositoryToLibrary(entry.Name.Length > 80 ? entry.Name[..80] : entry.Name, entry.RepoUrl);
    }

    private bool EditRepository(RunnerProfile? profile, string? suggestedName = null, string? suggestedUrl = null)
    {
        if (RefuseWhileStorageWorkActive("Editing a repository")) return false;
        if (profile != null && _runnerPages.TryGetValue(RunnerRegistry.Key(profile), out var draft) && draft.HasLocalSettings && draft.Dirty)
        { LocBox.Show(this, "Save or Revert this runner's launch settings before editing its repository.", "Runner settings", MessageBoxButton.OK, MessageBoxImage.Information); return false; }
        if (profile != null && !profile.IsCustom)
        { LocBox.Show(this, "This is a built-in runner. Use Launch options to customize it, or add your own repository entry.", "Add runners", MessageBoxButton.OK, MessageBoxImage.Information); return false; }
        var win = NewDialog(profile == null ? "Add repository" : "Edit repository", 660, 720);
        var name = new TextBox { Text = profile?.Name ?? suggestedName ?? "", Margin = new Thickness(0, 4, 0, 12) };
        var url = new TextBox { Text = profile?.GitUrl ?? suggestedUrl ?? "", Margin = new Thickness(0, 4, 0, 12) };
        var exe = new TextBox { Text = profile?.Exe ?? @"target\release\victory.exe", Margin = new Thickness(0, 4, 0, 12) };
        var branch = new TextBox { Text = profile?.Branch ?? "", MaxLength = 100, Margin = new Thickness(0, 4, 0, 12), Style = (Style)FindResource("ModernTextBox") };
        System.Windows.Automation.AutomationProperties.SetName(branch, "Branch");
        var channel = new ComboBox { ItemsSource = new[] { "Latest commit", "Newest tagged version" }, SelectedIndex = profile != null && RunnerService.UsesTags(profile) ? 1 : 0, Style = (Style)FindResource("ModernComboBox"), Margin = new Thickness(0, 4, 0, 12) };
        System.Windows.Automation.AutomationProperties.SetName(channel, "Version to download");
        channel.SelectionChanged += (_, _) => branch.IsEnabled = channel.SelectedIndex == 0;
        branch.IsEnabled = channel.SelectedIndex == 0;
        var error = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 0) };
        foreach (var box in new[] { name, url, exe }) box.Style = (Style)FindResource("ModernTextBox");
        error.SetResourceReference(TextBlock.ForegroundProperty, "DangerBrush");
        System.Windows.Automation.AutomationProperties.SetName(name, "Runner name");
        System.Windows.Automation.AutomationProperties.SetName(url, "Repository URL");
        System.Windows.Automation.AutomationProperties.SetName(exe, "Built executable relative path");
        var kind = new ComboBox { ItemsSource = new[] { "Automatic detection", "VIctory", "CNF / Larp", "Keep manual configuration" }, SelectedIndex = profile == null ? 0 : 3, Style = (Style)FindResource("ModernComboBox"), Margin = new Thickness(0, 4, 0, 8) };
        System.Windows.Automation.AutomationProperties.SetName(kind, "Repository type");
        var detection = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 8) };
        var detect = new Button { Content = "Detect type", Style = (Style)FindResource("SecondaryButton") };
        using var detectCts = new CancellationTokenSource();
        string? detectedUrl = null;
        RepositoryDetectionResult? result = null;
        var detecting = false;
        async Task<bool> Detect()
        {
            if (detecting) return false;
            detecting = true;
            var requested = url.Text.Trim();
            detect.IsEnabled = false; detection.Text = "Checking repository manifest…";
            try
            {
                result = await RepositoryDetection.DetectAsync(requested, detectCts.Token);
                if (url.Text.Trim() != requested || detectCts.IsCancellationRequested) { result = null; return false; }
                detectedUrl = requested; detection.Text = result.Detail;
                if (result.Kind == "unknown") return false;
                exe.Text = result.Kind == "larp" ? @"target\release\larp.exe" : @"target\release\victory.exe";
                if (string.IsNullOrWhiteSpace(name.Text)) name.Text = new Uri(requested).Segments.Last().TrimEnd('/').Replace(".git", "", StringComparison.OrdinalIgnoreCase);
                return true;
            }
            catch (Exception ex) when (ex is HttpRequestException or IOException or JsonException or FormatException or OperationCanceledException or InvalidOperationException)
            { result = null; detection.Text = "Detection unavailable. Choose a type manually. " + ex.Message; return false; }
            finally { detecting = false; if (!detectCts.IsCancellationRequested) detect.IsEnabled = true; }
        }
        detect.Click += async (_, _) => await Detect();
        if (profile == null && suggestedUrl != null) win.Loaded += async (_, _) => await Detect();
        kind.SelectionChanged += (_, _) =>
        {
            if (kind.SelectedIndex is 1 or 2) exe.Text = kind.SelectedIndex == 2 ? @"target\release\larp.exe" : @"target\release\victory.exe";
        };
        win.Closed += (_, _) => detectCts.Cancel();
        var accepted = false;
        var save = new Button { Content = "Save", Style = (Style)FindResource("PrimaryActionButton"), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        save.Click += async (_, _) =>
        {
            save.IsEnabled = false;
            try
            {
                if (kind.SelectedIndex == 0 && (detectedUrl != url.Text.Trim() || result == null) && !await Detect()) return;
                if (detectCts.IsCancellationRequested) return;
                if (kind.SelectedIndex == 0 && result?.Kind == "unknown") { error.Text = "Choose a repository type manually."; return; }
                if (RefuseWhileStorageWorkActive("Saving a repository")) return;
                if (RunnerService.ProblemWithGitUrl(url.Text) is { } problem) throw new InvalidDataException(problem);
                if (RunnerRegistry.ExecutableProblem(exe.Text.Trim()) is { } pathProblem) throw new InvalidDataException(pathProblem);
                if (string.IsNullOrWhiteSpace(name.Text)) throw new InvalidDataException("Enter a runner name.");
                if (RunnerService.ProblemWithBranch(branch.Text.Trim()) is { } branchProblem) throw new InvalidDataException(branchProblem);
                var wantedBranch = branch.Text.Trim().Length == 0 ? null : branch.Text.Trim();
                var existing = profile;
                var item = existing ?? RunnerRegistry.CreateCustom(ConfigService.LoadProfiles().First(p => p.IsCustom), name.Text, url.Text);
                var old = (item.Name, item.GitUrl, item.Exe, item.RepositoryKind, item.BuildCommands, item.LaunchArgs, item.Notes, item.NativeLaunch);
                var oldBranch = item.Branch;
                var oldChannel = item.Channel;
                var wantedChannel = channel.SelectedIndex == 1 ? RunnerProfile.TagsChannel : null;
                var selectedKind = kind.SelectedIndex switch { 0 => result!.Kind, 1 => "victory", 2 => "larp", _ => item.RepositoryKind };
                if (kind.SelectedIndex != 3)
                {
                    item.RepositoryKind = selectedKind;
                    item.BuildCommands = RunnerRegistry.BuildCommandsFor(selectedKind == "larp" ? "larp" : "victory");
                    item.LaunchArgs = selectedKind == "larp" ? "" : "run \"{gameExe}\" --execute";
                    if (selectedKind == "victory" && ConfigService.LoadProfiles().FirstOrDefault(p => !p.IsCustom && RunnerService.NormalizeGitUrl(p.GitUrl) == RunnerService.NormalizeGitUrl(url.Text)) is { } known) item.LaunchArgs = known.LaunchArgs;
                    item.Notes = selectedKind == "larp" ? "CNF / Larp. Install a complete Windows release package and choose its CMD/EXE launcher. Source builds are optional." : "VIctory source. Review launch options for this fork before first launch.";
                }
                var originChanged = RunnerService.NormalizeGitUrl(item.GitUrl) != RunnerService.NormalizeGitUrl(url.Text) || item.Exe != exe.Text.Trim() || old.RepositoryKind != item.RepositoryKind || !old.BuildCommands.SequenceEqual(item.BuildCommands)
                    || !string.Equals(oldBranch ?? "", wantedBranch ?? "", StringComparison.Ordinal) || !string.Equals(oldChannel ?? "", wantedChannel ?? "", StringComparison.Ordinal);
                item.Name = name.Text.Trim(); item.GitUrl = url.Text.Trim(); item.Exe = exe.Text.Trim(); item.Branch = wantedBranch; item.Channel = wantedChannel;
                var oldTrust = new List<string>(_config.TrustedSources);
                var oldVersion = _config.InstalledVersions.GetValueOrDefault(item.Id);
                if (originChanged) { item.NativeLaunch = null; _config.TrustedSources.RemoveAll(t => t.StartsWith(item.Id + "|", StringComparison.OrdinalIgnoreCase)); _config.InstalledVersions.Remove(item.Id); }
                if (existing == null) _config.CustomRunnerProfiles.Add(item);
                if (!_configService.Save(_config))
                {
                    if (existing == null) _config.CustomRunnerProfiles.Remove(item);
                    _config.TrustedSources = oldTrust;
                    if (oldVersion == null) _config.InstalledVersions.Remove(item.Id); else _config.InstalledVersions[item.Id] = oldVersion;
                    (item.Name, item.GitUrl, item.Exe, item.RepositoryKind, item.BuildCommands, item.LaunchArgs, item.Notes, item.NativeLaunch) = old;
                    item.Branch = oldBranch; item.Channel = oldChannel;
                    throw new IOException(_configService.LastSaveError);
                }
                if (existing == null) { _profiles.Add(item); _launchProfiles.Add(item); }
                if ((old.RepositoryKind == "larp") != item.IsNativeRepository && _runnerPages.Remove(RunnerRegistry.Key(item), out var oldPage))
                { InstalledRunnerView.Children.Remove(oldPage); if (_activeRunnerPageKey == RunnerRegistry.Key(item)) { _activeRunnerPageKey = null; HomeNavButton.IsChecked = true; } }
                RunnerService.ForgetRemoteHeads();
                ApplyRegistryDataProtection();
                RefreshRunnerLibrary(selectProfile: item);
                accepted = true; win.Close();
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException) { error.Text = ex.Message; }
            finally { if (!detectCts.IsCancellationRequested) save.IsEnabled = true; }
        };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), IsCancel = true };
        win.Content = DialogLayout([new TextBlock { Text = "Name" }, name, new TextBlock { Text = "HTTPS repository URL" }, url,
            new TextBlock { Text = "Version to download" }, channel,
            new TextBlock { Text = "Branch (leave empty for the repository's default branch)" }, branch,
            new TextBlock { Text = "Repository type" }, kind, detect, detection,
            new TextBlock { Text = "Built executable (relative to source)" }, exe, error], save, cancel);
        win.ShowDialog();
        return accepted;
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
