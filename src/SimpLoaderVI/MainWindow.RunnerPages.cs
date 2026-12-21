// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Microsoft.Win32;
using SimpLoaderVI.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private readonly Dictionary<string, RunnerPage> _runnerPages = [];
    private string? _activeRunnerPageKey;
    private RunnerPage? ActiveRunnerPage => _activeRunnerPageKey != null ? _runnerPages.GetValueOrDefault(_activeRunnerPageKey) : null;
    private static string RunnerPageMemoryKey(string key) => "runner-page-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)))[..24];
    private void ShowDedicatedRunner(RunnerProfile profile)
    {
        var key = RunnerRegistry.Key(profile);
        _activeRunnerPageKey = key;
        if (!_runnerPages.TryGetValue(key, out var page))
        {
            page = new RunnerPage(profile, RunnerIcons.Resolve(_config, key).Glyph);
            _runnerPages.Add(key, page);
            page.Requested = action => RunnerPageAction(page, action);
            var memory = RunnerPageMemoryKey(key);
            if (_config.ExpandedSections.TryGetValue(memory + "-settings", out var settings)) page.SettingsSection.IsExpanded = settings;
            if (_config.ExpandedSections.TryGetValue(memory + "-data", out var data)) page.DataSection.IsExpanded = data;
            page.SettingsSection.Expanded += (_, e) => { if (ReferenceEquals(e.OriginalSource, page.SettingsSection)) RememberSection("settings", true); };
            page.SettingsSection.Collapsed += (_, e) => { if (ReferenceEquals(e.OriginalSource, page.SettingsSection)) RememberSection("settings", false); };
            page.DataSection.Expanded += (_, e) => { if (ReferenceEquals(e.OriginalSource, page.DataSection)) RememberSection("data", true); };
            page.DataSection.Collapsed += (_, e) => { if (ReferenceEquals(e.OriginalSource, page.DataSection)) RememberSection("data", false); };
            void RememberSection(string section, bool expanded) { _config.ExpandedSections[memory + "-" + section] = expanded; RememberPageChange(); }
            page.Scroller.ScrollChanged += (_, e) =>
            {
                if (!page.IsVisible || e.VerticalChange == 0 || e.ExtentHeightChange != 0) return;
                _config.PageScrollOffsets[memory] = page.Scroller.VerticalOffset; RememberPageChange();
            };
            page.Loaded += (_, _) => { if (_config.PageScrollOffsets.TryGetValue(memory, out var offset)) page.Scroller.ScrollToVerticalOffset(offset); };
        }
        page.RefreshIdentity(profile, RunnerIcons.Resolve(_config, key).Glyph);
        if (InstalledRunnerView.Children.Count != 1 || !ReferenceEquals(InstalledRunnerView.Children[0], page)) { InstalledRunnerView.Children.Clear(); InstalledRunnerView.Children.Add(page); }
        UpdateDedicatedFolders(page); RefreshDedicatedRunnerState(); RefreshProtectedBuild(page);
        if (!profile.IsLocalLoader && !profile.IsNativeRepository)
        {
            void Bind(DependencyObject target, DependencyProperty property, object source, string name) => BindingOperations.SetBinding(target, property, new Binding(name) { Source = source, Mode = BindingMode.OneWay });
            Bind(page.InstallButton, IsEnabledProperty, InstallButton, "IsEnabled"); Bind(page.InstallButton, ContentControl.ContentProperty, InstallButton, "Content");
            Bind(page.SourceButton, VisibilityProperty, UpdateSourceButton, "Visibility"); Bind(page.SourceButton, IsEnabledProperty, UpdateSourceButton, "IsEnabled");
            VersionText.Text = "Checking runner version..."; StatusText.Text = "";
            Bind(page.Version, TextBlock.TextProperty, VersionText, "Text"); Bind(page.Status, TextBlock.TextProperty, StatusText, "Text");
            UpdateConsoleState(); UpdateGpuState(); UpdateRunnerLegendAndButtons(profile); _ = RefreshVersionAsync();
        }
        else if (profile.IsNativeRepository) RefreshNativePage(profile);
    }
    private void FreezeDedicatedSourcePages()
    {
        ++_refreshCounter; // Invalidate a version request for the page being left.
        foreach (var page in _runnerPages.Values.Where(x => !x.IsLocal))
        {
            Freeze(page.InstallButton, IsEnabledProperty); Freeze(page.InstallButton, ContentControl.ContentProperty);
            Freeze(page.SourceButton, VisibilityProperty); Freeze(page.SourceButton, IsEnabledProperty);
            Freeze(page.Version, TextBlock.TextProperty); Freeze(page.Status, TextBlock.TextProperty);
        }
        static void Freeze(DependencyObject target, DependencyProperty property)
        {
            if (!BindingOperations.IsDataBound(target, property)) return;
            var value = target.GetValue(property); BindingOperations.ClearBinding(target, property); target.SetValue(property, value);
        }
    }
    private void UpdateDedicatedFolders(RunnerPage page)
    { var paths = _config.RunnerDataLocations.GetValueOrDefault(page.Key); page.SetFolders(paths?.Saves ?? "", paths?.Mods ?? ""); }
    private void RefreshDedicatedRunnerState()
    {
        foreach (var page in _runnerPages.Values)
        {
            var id = page.Profile.LocalLoader?.Id ?? (page.Profile.IsNativeRepository ? NativePackages.LoaderId(page.Profile) : null);
            var validating = id != null && _localValidationRunnerId == id;
            var own = id != null ? _localProcessRunnerId == id || validating : _launchCts != null && _launchProfile?.Id == page.Profile.Id;
            page.SetRunning(StorageWorkActive, own, validating);
        }
    }
    private async void RunnerPageAction(RunnerPage page, string action)
    {
        // Captured stable page identity, never the current Add runners selection.
        try
        {
            if (action == "icon") { ChooseRunnerIcon(page.Key, page.Profile.Name); page.RefreshIdentity(page.Profile, RunnerIcons.Resolve(_config, page.Key).Glyph); return; }
            if (action.StartsWith("browse-", StringComparison.Ordinal)) { BrowseDedicatedPath(page, action[7..]); return; }
            if (action is "choose-saves" or "choose-mods") { ChooseRunnerDataFolder(page.Profile, action == "choose-saves"); UpdateDedicatedFolders(page); return; }
            if (action == "saves") { _saveRunner = page.Key; SaveNavButton.IsChecked = true; return; }
            if (action == "mods") { _modsRunner = page.Key; ModsNavButton.IsChecked = true; return; }
            if (action == "release-preview") { ShowRunnerReleasePreview(page.Profile); return; }
            if (action == "launch-details") { await UpdateRunnerLaunchDetailsAsync(page); return; }
            if (action is "protect-build" or "restore-protected" or "relink-local") { await RunnerProtectionActionAsync(page, action); return; }
            if (action == "native-diagnostics") { await InspectNativeLogsAsync(page); return; }
            if (action == "library-remove") { RemoveFromLibrary(page.Key, page.Profile.Name); return; }
            if (action == "repository") { OpenRunnerRepository(page.Profile); return; }
            if (action == "shortcut") { CreatePlayShortcut(page.IsLocal ? page.Key : page.Profile.Id, page.Profile.Name); return; }
        if (action == "error-guide") { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(NativePackages.LarpCityErrorGuide) { UseShellExecute = true }); return; }
            if (action == "readiness")
            {
                var profile = page.Profile; var local = page.HasLocalSettings ? page.ReadLocal() : null;
                var path = local?.FilePath ?? RunnerService.ExePath(profile);
                var busy = StorageWorkActive; var game = _config.GameExe; var dirty = page.Dirty;
                var name = profile.Name; var source = !profile.IsLocalLoader;
                var remote = source ? RunnerService.RemoteProblem(profile) : null;
                var report = await InspectReadinessAsync(ct => profile.IsNativeRepository ? RunnerReadiness.InspectNative(profile, local!, busy, dirty, ct) : RunnerReadiness.Inspect(name, path, local == null ? game : null, local, busy, source, dirty, ct, remote));
                ShowTextPreview("Readiness report", string.Join("\n\n", report.Select(x => x.Item + " - " + x.Status + "\n" + x.Detail)), false, "Close"); return;
            }
            if (action == "revert" && page.Profile.IsNativeRepository) { page.LoadLocal(NativePackages.DefaultLoader(page.Profile)); return; }
            if (action == "native-launcher") { ChooseNativeLauncher(page); return; }
            if (action == "native-configure") { await RunNativeConfigurationAsync(page); return; }
            if (action == "native-folder") { OpenFolder(NativePackages.DirectoryFor(page.Profile)); return; }
            if (action == "native-build") { await BuildNativeRepositoryAsync(page.Profile); return; }
            if (action == "remove" && page.Profile.IsNativeRepository) { RemoveRepository_Click(this, new RoutedEventArgs()); return; }
            if (action == "revert") { if (page.Profile.LocalLoader is { } saved && _config.LocalLoaders.FirstOrDefault(x => x.Id == saved.Id) is { } current) page.LoadLocal(current); return; }
            if (page.HasLocalSettings && action is ("stop" or "remove" or "save" or "launch"))
            {
                if (action == "stop") { if (_localProcessRunnerId == (page.Profile.LocalLoader?.Id ?? NativePackages.LoaderId(page.Profile)) || _localValidationRunnerId == (page.Profile.LocalLoader?.Id ?? NativePackages.LoaderId(page.Profile))) StopLocalRunner(message => page.Status.Text = message); return; }
                if (action == "remove") { RemoveDedicatedLocal(page); return; }
                if (action is not ("save" or "launch")) return;
                if (RefuseWhileStorageWorkActive(action == "save" ? "Saving runner settings" : "Starting the runner")) return;
                var local = page.ReadLocal();
                var native = page.Profile.IsNativeRepository;
                if (native) EnsureNativeDefinitionCurrent(page.Profile, page.SavedDefinition); else EnsureLocalDefinitionCurrent(local.Id, page.SavedDefinition);
                if (action == "save" || page.Dirty || native && page.Profile.NativeLaunch == null)
                {
                    if (native) await SaveNativeDefinitionAsync(page.Profile, local, page.SavedDefinition); else await SaveLocalDefinitionAsync(local, page.SavedDefinition);
                    page.LoadLocal(local);
                    page.RefreshIdentity(native ? page.Profile : new RunnerProfile { Id = "local-" + local.Id, Name = local.Name, LocalLoader = local }, RunnerIcons.Resolve(_config, page.Key).Glyph);
                    page.Status.Text = "Runner settings saved.";
                }
                if (action == "launch")
                {
                    var expected = page.SavedDefinition;
                    await StartLocalRunnerAsync(local, text => page.Status.Text = text,
                        native ? () => EnsureNativeDefinitionCurrent(page.Profile, expected) : null,
                        native ? ct => NativePackages.ValidateLaunch(page.Profile, local, ct) : null);
                }
                return;
            }
            // A queued async completion may outlive its page. Source actions require this page to still be active.
            if (_activeRunnerPageKey != page.Key) return;
            switch (action)
            {
                case "install": Install_Click(page.InstallButton, new RoutedEventArgs()); break;
                case "source": UpdateSource_Click(page.SourceButton, new RoutedEventArgs()); break;
                case "updates": if (page.Profile.IsNativeRepository) await InstallNativeRepositoryAsync(page.Profile); else await RefreshVersionAsync(); break;
                case "options": ShowRunnerSettingsPopup(page.Profile, false, false); break;
                case "edit-repository": EditRepository(page.Profile); page.RefreshIdentity(page.Profile, RunnerIcons.Resolve(_config, page.Key).Glyph); break;
                case "remove": RemoveRepository_Click(this, new RoutedEventArgs()); break;
                case "stop": if (_launchProfile?.Id == page.Profile.Id) StopGame(); break;
                case "launch": if (!RefuseWhileStorageWorkActive("Starting the runner")) Launch_Click(page.LaunchButton, new RoutedEventArgs()); break;
                case "release":
                    if (RunnerService.ProblemWithGitUrl(page.Profile.GitUrl) is { } problem) throw new InvalidDataException(problem);
                    var url = page.Profile.GitUrl.TrimEnd('/'); if (url.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) url = url[..^4]; OpenSite(url + "/releases"); break;
            }
        }
        catch (Exception ex) { page.Status.Text = ex.Message; }
    }
    private void BrowseDedicatedPath(RunnerPage page, string field)
    {
        if (RefuseWhileStorageWorkActive("Editing runner paths")) return;
        if (field is "file" or "game")
        {
            var dialog = new OpenFileDialog { Filter = field == "file" ? "Supported loaders|*.exe;*.cmd;*.bat" : "Game executable|*.exe", CheckFileExists = true };
            if (dialog.ShowDialog(this) == true) { if (field == "file" && page.Profile.IsNativeRepository) page.SetNativeFile(dialog.FileName); else page.SetPath(field, dialog.FileName); }
        }
        else
        {
            var dialog = new OpenFolderDialog { Title = "Choose " + field + " folder" };
            if (dialog.ShowDialog(this) == true) page.SetPath(field, dialog.FolderName);
        }
    }
    private void RemoveDedicatedLocal(RunnerPage page)
    {
        if (RefuseWhileStorageWorkActive("Removing a runner entry")) return;
        if (LocBox.Show(this, "Remove '" + page.Profile.Name + "' from Library? Its files stay on disk. Any unsaved changes on this page will be discarded.", "Remove runner entry", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        if (RefuseWhileStorageWorkActive("Removing a runner entry")) return;
        var previous = _config.LocalLoaders;
        _config.LocalLoaders = previous.Where(x => x.Id != page.Profile.LocalLoader!.Id).ToList();
        if (!_configService.Save(_config)) { _config.LocalLoaders = previous; throw new IOException(_configService.LastSaveError); }
        _runnerPages.Remove(page.Key); _activeRunnerPageKey = null; HomeNavButton.IsChecked = true; RefreshRunnerLibrary(); ApplyRegistryDataProtection();
    }
    private bool CanDiscardRunnerPageDrafts()
    {
        var dirty = _runnerPages.Values.Where(x => x.Dirty).Select(x => x.Profile.Name).ToArray();
        return dirty.Length == 0 || LocBox.Show(this, "Discard unsaved runner settings?\n\n" + string.Join("\n", dirty), "Unsaved changes", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;
    }
}
