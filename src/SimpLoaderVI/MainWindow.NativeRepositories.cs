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
    private Task InstallNativeRepositoryAsync(RunnerProfile profile)
    {
        AddRepositoryToLibrary();
        return Task.CompletedTask;
    }
    private Task BuildNativeRepositoryAsync(RunnerProfile profile)
    {
        AddRepositoryToLibrary();
        return Task.CompletedTask;
    }
    private void RefreshNativePage(RunnerProfile profile)
    {
        if (!_runnerPages.TryGetValue(RunnerRegistry.Key(profile), out var page)) return;
        page.RefreshIdentity(profile, RunnerIcons.Resolve(_config, page.Key).Glyph);
        try { var manifest = NativePackages.Read(profile); page.Version.Text = manifest == null ? "No local runtime registered. Import a runner already on this PC." : manifest.Version + " — " + manifest.Asset; }
        catch (Exception ex) { page.Version.Text = "Runtime needs attention: " + ex.Message; }
        page.SourceButton.Visibility = Visibility.Collapsed; page.SourceButton.IsEnabled = false;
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
