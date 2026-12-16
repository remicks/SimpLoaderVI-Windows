// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private async Task InstallNativeRepositoryAsync(RunnerProfile profile)
    {
        if (RefuseWhileStorageWorkActive("Installing a native runtime") || RefusePinned(profile.Id)) return;
        try
        {
            var reviewedDefinition = RunnerDefinition(profile);
            var reviewedTarget = NativePackages.DirectoryFor(profile);
            Log("Checking complete Windows runtime releases for " + profile.Name + "...");
            List<NativePackages.Asset> assets;
            try { assets = await NativePackages.ReleasesAsync(profile, CancellationToken.None, Log); }
            catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or IOException or InvalidDataException or JsonException or InvalidOperationException or OperationCanceledException)
            { assets = []; Log("Release lookup unavailable: " + ex.Message + ". A reviewed local source build remains available."); }
            var win = NewDialog("Install " + profile.Name, 780, 550);
            var list = new ListBox { ItemsSource = assets, MinHeight = 180, MaxHeight = 300, Tag = "UserContent", HorizontalContentAlignment = HorizontalAlignment.Stretch };
            var details = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 10) }; details.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
            var install = new Button { Content = "Install selected package", IsEnabled = false, Style = (Style)FindResource("FooterPrimaryButton") };
            var source = new Button { Content = "Build from source", Style = (Style)FindResource("FooterButton") };
            var cancel = new Button { Content = "Cancel", IsCancel = true, Style = (Style)FindResource("FooterButton") };
            NativePackages.Asset? selected = null; var build = false;
            list.SelectionChanged += (_, _) => { selected = list.SelectedItem as NativePackages.Asset; install.IsEnabled = selected != null; details.Text = selected == null ? "" : NativeInstallReview(profile, selected); };
            install.Click += (_, _) => win.DialogResult = true;
            source.Click += (_, _) => { build = true; win.DialogResult = true; };
            cancel.Click += (_, _) => win.Close();
            var help = new TextBlock { Text = assets.Count == 0 ? "No complete Windows ZIP with a published checksum was found. Source builds must include all runtime companions before they can be installed." : "Choose the release for your GPU. AMD builds may be marked preview; nothing is selected automatically. UPDATE, Linux and source archives are excluded. A complete release package needs no Rust/C++ build.", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 12) }; help.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
            win.Content = DialogLayout([help, list, details], source, install, cancel);
            if (win.ShowDialog() != true) return;
            if (build) { await BuildNativeRepositoryAsync(profile); return; }
            if (selected == null || RefuseWhileStorageWorkActive("Installing a native runtime")) return;
            if (!ConfirmTrust(profile.Id, profile.Name, profile.GitUrl)) return;
            if (NativePackages.Read(profile) != null && LocBox.Show(this, "Close this runner and all of its launcher windows before updating. Existing settings, saves, mods and cache are kept. Continue?", "Update runtime", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            if (RunnerDefinition(profile) != reviewedDefinition || !string.Equals(NativePackages.DirectoryFor(profile), reviewedTarget, StringComparison.OrdinalIgnoreCase))
                throw new IOException("Runtime destination or settings changed. Review the package again.");
            var asset = selected;
            await QueueOperationAsync("runner:" + profile.Id, "Install runtime: " + profile.Name, () => RunnerDefinition(profile), async ct =>
            {
                SetBusy(true);
                var archive = Path.Combine(Path.GetTempPath(), "SimpLoaderVI-native-" + Guid.NewGuid().ToString("N") + ".zip");
                try
                {
                    if (RefusePinned(profile.Id)) return;
                    if (NativePackages.ActiveExe(profile) != null && !await BackupSavesForProfileAsync(profile, Log, ct)) return;
                    var current = await NativePackages.ReleasesAsync(profile, ct);
                    if (!current.Contains(asset)) throw new IOException("The selected release changed. Review the package list again.");
                    Log("Downloading complete package: " + asset.Name);
                    await DownloadAsync(asset.Url, archive, 1L << 30, Log, asset.Sha256);
                    ct.ThrowIfCancellationRequested();
                    if (RunnerDefinition(profile) != reviewedDefinition || !string.Equals(NativePackages.DirectoryFor(profile), reviewedTarget, StringComparison.OrdinalIgnoreCase))
                        throw new IOException("Runtime destination or settings changed. The downloaded package was not installed.");
                    await Task.Run(() => NativePackages.InstallArchive(profile, archive, asset, ct), ct);
                    _config.InstalledVersions[profile.Id] = asset.Tag;
                    if (!_configService.Save(_config)) Log("[!] Runtime installed, but version preferences could not be saved: " + _configService.LastSaveError);
                    _operations.ReportResult(true); ApplyRegistryDataProtection(); RefreshRunnerLibrary();
                    RefreshNativePage(profile);
                    Log("Installed " + asset.Name + ". Choose its packaged launcher; use configure.cmd once if required. No package scripts were run during installation.");
                }
                finally { SetBusy(false); TryDeleteTempFile(archive); }
            });
        }
        catch (Exception ex) { Log("Native runtime installation: " + ex.Message); LocBox.Show(this, ex.Message, "Native runtime installation", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }
    private async Task BuildNativeRepositoryAsync(RunnerProfile profile)
    {
        if (RefuseWhileStorageWorkActive("Building a native runtime") || RefusePinned(profile.Id)) return;
        if (!ConfirmSourceOperation(profile, build: true)) return;
        if (RefuseWhileStorageWorkActive("Building a native runtime") || RefusePinned(profile.Id)) return;
        if (!ConfirmTrust(profile.Id, profile.Name, profile.GitUrl)) return;
        await QueueOperationAsync("runner:" + profile.Id, "Build native source: " + profile.Name, () => RunnerDefinition(profile), async ct =>
        {
            SetBusy(true);
            try
            {
                var ok = _config.ReviewBeforeBuild ? await _runners.BuildAsync(profile, _config, Log, ct) : await _runners.InstallOrUpdateAsync(profile, _config, Log, ct);
                if (!ok) throw new InvalidOperationException("The native build did not finish. Review Activity.");
                _configService.SaveInBackground(_config); _operations.ReportResult(true); ApplyRegistryDataProtection(); RefreshRunnerLibrary(); RefreshNativePage(profile);
            }
            finally { SetBusy(false); }
        });
    }
    private void RefreshNativePage(RunnerProfile profile)
    {
        if (!_runnerPages.TryGetValue(RunnerRegistry.Key(profile), out var page)) return;
        page.RefreshIdentity(profile, RunnerIcons.Resolve(_config, page.Key).Glyph);
        try { var manifest = NativePackages.Read(profile); page.Version.Text = manifest == null ? "No complete runtime installed. Install a full Windows package." : manifest.Version + " — " + manifest.Asset; }
        catch (Exception ex) { page.Version.Text = "Runtime needs attention: " + ex.Message; }
        page.SourceButton.Visibility = Visibility.Visible; page.SourceButton.Content = "Update source";
    }
    private void ChooseNativeLauncher(RunnerPage page)
    {
        if (RefuseWhileStorageWorkActive("Choosing a native launcher")) return;
        var manifest = NativePackages.Read(page.Profile) ?? throw new InvalidDataException("Install a complete runtime first.");
        var win = NewDialog("Choose packaged launcher", 660, 420);
        var list = new ListBox { ItemsSource = manifest.Layout.Launchers, Tag = "UserContent", MinHeight = 140, MaxHeight = 240 };
        var choose = new Button { Content = "Use selected launcher", IsEnabled = false, Style = (Style)FindResource("FooterPrimaryButton") };
        list.SelectionChanged += (_, _) => choose.IsEnabled = list.SelectedItem is string;
        choose.Click += (_, _) => { if (list.SelectedItem is string relative) { var path = NativePackages.EntryPath(page.Profile, relative); page.SetNativeFile(path); if (page.ReadLocal().GameExecutable.Length == 0) page.SetPath("game", _config.GameExe); win.Close(); } };
        var help = new TextBlock { Text = "Choose series-s.cmd / series-x.cmd for configured scripts, launcher.cmd for the package's own launcher, or larp.exe for advanced direct launch. No game path needs entering here when a script already has its configuration.", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 12) }; help.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
        win.Content = DialogLayout([help, list], choose, new Button { Content = "Cancel", IsCancel = true, Style = (Style)FindResource("FooterButton") }); win.ShowDialog();
    }
    private void EnsureNativeDefinitionCurrent(RunnerProfile profile, string expected)
    {
        if (!_profiles.Contains(profile) || !_config.CustomRunnerProfiles.Contains(profile) || JsonSerializer.Serialize(NativePackages.DefaultLoader(profile)) != expected)
            throw new InvalidOperationException("This native runner changed in another editor. Revert before saving or launching again.");
    }
    private async Task SaveNativeDefinitionAsync(RunnerProfile profile, LocalLoader loader, string expected)
    {
        if (RefuseWhileStorageWorkActive("Saving native runner settings")) throw new InvalidOperationException("Wait for the current operation before saving native settings.");
        EnsureNativeDefinitionCurrent(profile, expected);
        await ValidateLocalDefinitionAsync(loader, ct => NativePackages.ValidateLaunch(profile, loader, ct));
        if (RefuseWhileStorageWorkActive("Saving native runner settings")) throw new IOException("Another operation started during validation.");
        EnsureNativeDefinitionCurrent(profile, expected);
        var previous = profile.NativeLaunch; profile.NativeLaunch = loader;
        if (!_configService.Save(_config)) { profile.NativeLaunch = previous; throw new IOException(_configService.LastSaveError); }
        ApplyRegistryDataProtection(); RefreshRunnerLibrary();
    }
    private async Task RunNativeConfigurationAsync(RunnerPage page)
    {
        if (RefuseWhileStorageWorkActive("Running native configuration")) return;
        var manifest = NativePackages.Read(page.Profile) ?? throw new InvalidDataException("Install a complete runtime first.");
        if (manifest.Layout.ConfigureScripts.Count != 1) throw new InvalidDataException("This package has no unique configure.cmd. Choose its launcher application, or open the runtime folder and follow that release's setup instructions.");
        var file = NativePackages.EntryPath(page.Profile, manifest.Layout.ConfigureScripts[0]);
        var definition = JsonSerializer.Serialize(page.Profile.NativeLaunch);
        var loader = new LocalLoader { Id = NativePackages.LoaderId(page.Profile), Name = page.Profile.Name + " setup", FilePath = file, ShowConsole = true };
        await StartLocalRunnerAsync(loader, text => page.Status.Text = text,
            () => { if (!_profiles.Contains(page.Profile) || JsonSerializer.Serialize(page.Profile.NativeLaunch) != definition) throw new IOException("Runner settings changed during validation."); },
            ct => NativePackages.ValidateLaunch(page.Profile, loader, ct), reviewPlay: false);
    }
}
