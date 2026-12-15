// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

/// <summary>
/// Auto Mod Installer (Mods page): World Smith Trainer VI. Install/Update downloads worldsmith.dll from the newest
/// release on git.gtahub.st (the project left GitHub in December 2026) over https, size-limited, and places it in the
/// mods folder of Darner and/or the Victory-based runners. That host publishes no checksums, so like Darner
/// the first download of each release is remembered by its SHA-256 and a later one must match it (a digest in the
/// release answer is used when there is one). Delete removes only worldsmith.dll.
/// Adapted from isaac-btw/AmericasLauncher (MainWindow.WorldSmith.cs).
/// </summary>
public partial class MainWindow
{
    private const string WorldSmithApi = "https://git.gtahub.st/api/v1/repos/WorldSmith/WorldSmithTrainerVI/releases/latest";
    public const string WorldSmithPage = "https://git.gtahub.st/WorldSmith/WorldSmithTrainerVI";
    public const string KnownWorldSmith = "worldsmith";

    /// <summary>True only for a release file of the World Smith project on git.gtahub.st (https, no login, query or fragment).</summary>
    public static bool IsWorldSmithDownload(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps
        && string.Equals(uri.Host, "git.gtahub.st", StringComparison.OrdinalIgnoreCase) && uri.IsDefaultPort
        && uri.UserInfo.Length == 0 && uri.Query.Length == 0 && uri.Fragment.Length == 0
        && uri.AbsolutePath.StartsWith("/WorldSmith/WorldSmithTrainerVI/releases/download/", StringComparison.Ordinal)
        && !uri.AbsolutePath.Contains("/../", StringComparison.Ordinal);
    private const string WorldSmithFile = "worldsmith.dll";
    private const long WorldSmithMaxBytes = 256L * 1024 * 1024;

    // Keys of AppConfig.WorldSmithInstalled (runner -> installed tag).
    private const string WorldSmithKeyDarner = "Darner";
    private const string WorldSmithKeyVictory = "VIctory";
    private const string WorldSmithKeyReVIctory = "ReVIctory";
    private static readonly string[] WorldSmithKeys = { WorldSmithKeyDarner, WorldSmithKeyVictory, WorldSmithKeyReVIctory };

    private string? _wsLatestTag;   // null until "Check for updates" (or Install) has read the release
    private string? _wsLatestUrl;
    private string? _wsLatestSha256;
    private bool _wsBusy;

    /// <summary>Puts <paramref name="newDll"/> in place of mods\worldsmith.dll: copied beside it first, then swapped in one step.</summary>
    public static void ReplaceWorldSmithDll(string mods, string newDll, IReadOnlyList<string>? homes = null)
    {
        if (SafeStorage.ProblemWithModFolder(mods) is { } overlap) throw new InvalidOperationException(overlap);
        Directory.CreateDirectory(mods);
        var target = Path.Combine(mods, WorldSmithFile);
        if (SafeStorage.ProblemWithGameDataDelete(target, homes) is { } problem) throw new InvalidOperationException(problem);
        var staged = target + ".new-" + Guid.NewGuid().ToString("N")[..8];
        try
        {
            File.Copy(newDll, staged, overwrite: false);
            File.Move(staged, target, overwrite: true);
        }
        finally
        {
            try { if (File.Exists(staged)) File.Delete(staged); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }

    private static string WorldSmithRunnerName(string key) =>
        Localizer.T(key switch { WorldSmithKeyDarner => "Darner", WorldSmithKeyReVIctory => "ReVIctory", _ => "Victory-based runners" });

    private string WorldSmithModsFolder(string key) =>
        ModsFolderFor(key);

    /// <summary>Runners it is installed for: by this app, or a worldsmith.dll already in that mods folder (put there by hand or another launcher).</summary>
    private List<string> WorldSmithInstalledRunners() =>
        WorldSmithKeys
            .Where(k => _config.WorldSmithInstalled.ContainsKey(k) || File.Exists(Path.Combine(WorldSmithModsFolder(k), WorldSmithFile))).ToList();

    /// <summary>The installed tag, or null when the copy was not installed by this app (version unknown).</summary>
    private string? WorldSmithTag(string key) => _config.WorldSmithInstalled.TryGetValue(key, out var t) ? t : null;

    private void RefreshWorldSmithPanel()
    {
        if (WorldSmithInstallButton == null) return;
        var installed = WorldSmithInstalledRunners();
        var hasUpdate = _wsLatestTag != null && installed.Any(k => WorldSmithTag(k) is not { } tag || ReleaseVersions.IsUpdate(tag, _wsLatestTag));

        WorldSmithInstallButton.Content = Localizer.T(installed.Count == 0 ? "Install" : "Update");
        // Install stays available while installed, so another runner can be added.
        WorldSmithInstallButton.IsEnabled = !_wsBusy;
        WorldSmithCheckButton.IsEnabled = !_wsBusy;
        WorldSmithDeleteButton.IsEnabled = !_wsBusy && installed.Count > 0;

        WorldSmithRunnersText.Text = installed.Count == 0
            ? Localizer.T("Not installed for any runner.")
            : Localizer.T("Installed for:") + " " + string.Join(", ", installed.Select(k => $"{WorldSmithRunnerName(k)} ({WorldSmithTag(k) ?? Localizer.T("version unknown")})"));

        WorldSmithStatusText.Text = _wsBusy ? Localizer.T("Working...")
            : _wsLatestTag == null ? ""
            : hasUpdate ? Localizer.T("Update available:") + " " + _wsLatestTag
            : installed.Count == 0 ? Localizer.T("Latest version:") + " " + _wsLatestTag
            : Localizer.T("Up to date") + $" ({_wsLatestTag}).";
    }

    /// <summary>Reads the newest release. Returns false (after a message) when it cannot.</summary>
    private async Task<bool> WorldSmithFetchLatestAsync()
    {
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(await DownloadService.GetApiTextAsync(WorldSmithApi));
            var release = doc.RootElement;
            var tag = JsonText(release, "tag_name");
            string url = "";
            string? sha = null;
            if (release.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
                foreach (var asset in assets.EnumerateArray())
                    if (string.Equals(JsonText(asset, "name"), WorldSmithFile, StringComparison.OrdinalIgnoreCase))
                    {
                        url = JsonText(asset, "browser_download_url");
                        sha = GitHubSha256(asset);
                        break;
                    }
            if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException(Localizer.T("the newest release has no worldsmith.dll."));
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
                throw new InvalidOperationException(Localizer.T("the release's download link is not https."));
            if (!IsWorldSmithDownload(url))
                throw new InvalidDataException(Localizer.T("The release's download link is not on the World Smith project page. Use the project page."));
            if (!DownloadService.IsSha256(sha)) sha = KnownDownloadSha(KnownWorldSmith, tag);
            _wsLatestTag = tag;
            _wsLatestUrl = url;
            _wsLatestSha256 = sha;
            return true;
        }
        catch (Exception ex)
        {
            _wsLatestTag = null;
            _wsLatestUrl = null;
            _wsLatestSha256 = null;
            LocBox.Show("Could not read the World Smith Trainer VI release page: " + ex.Message, "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    private async void WorldSmithCheck_Click(object sender, RoutedEventArgs e)
    {
        DownloadService.RequestMetadataRefresh();
        if (_wsBusy) return;
        _wsBusy = true;
        RefreshWorldSmithPanel();
        try { await WorldSmithFetchLatestAsync(); }
        finally { _wsBusy = false; }
        RefreshWorldSmithPanel();
    }

    private void WorldSmithGitHub_Click(object sender, RoutedEventArgs e) => OpenSite(WorldSmithPage);

    /// <summary>Deletes only worldsmith.dll from the runners it is installed for.</summary>
    private async void WorldSmithDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_wsBusy) return;
        var installed = WorldSmithInstalledRunners();
        if (installed.Count == 0) return;
        if (LocBox.Show("Delete worldsmith.dll from: " + string.Join(", ", installed.Select(WorldSmithRunnerName)) + "? Other mods are not touched.",
                "World Smith Trainer VI", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        if (RefuseWhileStorageWorkActive("Deleting World Smith Trainer VI")) return;
        _wsBusy = true;
        RefreshWorldSmithPanel();
        var errors = new List<string>();
        foreach (var key in installed)
        {
            try
            {
                if (SafeStorage.ProblemWithModFolder(WorldSmithModsFolder(key)) is { } overlap) throw new InvalidOperationException(overlap);
                var dll = Path.Combine(WorldSmithModsFolder(key), WorldSmithFile);
                await Task.Run(() => SafeStorage.DeleteGameData(dll));
                _config.WorldSmithInstalled.Remove(key);
            }
            catch (Exception ex) { errors.Add(WorldSmithRunnerName(key) + ": " + ex.Message); }
        }
        _configService.Save(_config);
        _wsBusy = false;
        RefreshWorldSmithPanel();
        RefreshModsPage();
        _operations.ReportResult(errors.Count == 0, string.Join("; ", errors));
        if (errors.Count > 0)
            LocBox.Show("Could not delete everything: " + string.Join("; ", errors), "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    /// <summary>Asks which runner(s) to install into. Installed runners start checked (Darner when none is).</summary>
    private List<string>? WorldSmithAskRunners(List<string> preselected)
    {
        var darnerBox = new CheckBox { Content = Localizer.T("Darner"), IsChecked = preselected.Count == 0 || preselected.Contains(WorldSmithKeyDarner), Margin = new Thickness(0, 0, 0, 8), FontSize = 13 };
        var victoryBox = new CheckBox { Content = Localizer.T("Victory-based runners"), IsChecked = preselected.Contains(WorldSmithKeyVictory), Margin = new Thickness(0, 0, 0, 8), FontSize = 13 };
        var reviBox = new CheckBox { Content = "ReVIctory", IsChecked = preselected.Contains(WorldSmithKeyReVIctory), Margin = new Thickness(0, 0, 0, 8), FontSize = 13 };
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PrimaryActionButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog("World Smith Trainer VI", 620, 400);
        var picked = false;
        ok.Click += (_, _) =>
        {
            if (darnerBox.IsChecked != true && victoryBox.IsChecked != true && reviBox.IsChecked != true)
            {
                LocBox.Show(win, "Choose at least one runner.", "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        win.Content = DialogLayout(new UIElement[] { Txt(Localizer.T("Install worldsmith.dll into:"), 14, "#F8FAFC"), darnerBox, Txt(WorldSmithModsFolder(WorldSmithKeyDarner)), victoryBox, Txt(WorldSmithModsFolder(WorldSmithKeyVictory)),
            reviBox, Txt(WorldSmithModsFolder(WorldSmithKeyReVIctory)) }, ok, cancel);
        win.ShowDialog();
        if (!picked) return null;

        var chosen = new List<string>();
        if (darnerBox.IsChecked == true) chosen.Add(WorldSmithKeyDarner);
        if (victoryBox.IsChecked == true) chosen.Add(WorldSmithKeyVictory);
        if (reviBox.IsChecked == true) chosen.Add(WorldSmithKeyReVIctory);
        return chosen;
    }

    private async void WorldSmithInstall_Click(object sender, RoutedEventArgs e) => await QueueOperationAsync("mod-worldsmith", "Install World Smith", () => string.Join("|", WorldSmithKeys.Select(WorldSmithModsFolder)), ct => WorldSmithInstallCoreAsync());
    private async Task WorldSmithInstallCoreAsync()
    {
        if (_wsBusy) return;
        if (_wsLatestTag == null || _wsLatestUrl == null)
        {
            _wsBusy = true;
            RefreshWorldSmithPanel();
            try { await WorldSmithFetchLatestAsync(); }
            finally { _wsBusy = false; }
            RefreshWorldSmithPanel();
            if (_wsLatestTag == null || _wsLatestUrl == null) return;
        }

        var chosen = WorldSmithAskRunners(WorldSmithInstalledRunners());
        if (chosen == null || chosen.Count == 0) return;
        if (RefuseWhileStorageWorkActive("Installing World Smith Trainer VI")) return;
        foreach (var key in chosen)
            if (SafeStorage.ProblemWithGameDataDelete(WorldSmithModsFolder(key)) is { } problem)
            {
                LocBox.Show(WorldSmithRunnerName(key) + ": " + Localizer.T("this mods folder cannot be used:") + " " + problem, "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        if (!ConfirmTrust(TrustWorldSmith, "World Smith Trainer VI", WorldSmithPage)) return;
        var tag = _wsLatestTag!;
        var url = _wsLatestUrl!;
        var tempPath = Path.Combine(Path.GetTempPath(), "SimpLoaderVI-worldsmith-" + Guid.NewGuid().ToString("N") + ".dll");

        _wsBusy = true;
        RefreshWorldSmithPanel();
        var errors = new List<string>();
        var declined = false;
        try
        {
            var expected = _wsLatestSha256;
            try { await DownloadAsync(url, tempPath, WorldSmithMaxBytes, s => WorldSmithStatusText.Text = Localizer.T("Downloading worldsmith.dll...") + " " + s, expected); }
            catch (InvalidDataException ex) when (expected != null && ex.Message.Contains("SHA-256", StringComparison.Ordinal)) { throw ChangedReleaseError(WorldSmithFile, tag); }
            // Asked before worldsmith.dll goes into any mods folder, where a runner would load it at the next game start.
            if (!await ConfirmUnverifiedDownloadAsync(KnownWorldSmith, WorldSmithFile, url, tag, tempPath))
                throw new DownloadDeclinedException(string.Format(Localizer.T("{0} was not installed: you chose not to install the download."), WorldSmithFile));
            await RememberDownloadAsync(KnownWorldSmith, tag, tempPath);
            foreach (var key in chosen)
            {
                try
                {
                    // Update: the new worldsmith.dll is copied in under a temporary name first, then replaces the old one in a
                    // single step, so a failed copy never leaves the runner without it. Never through a link.
                    var mods = WorldSmithModsFolder(key);
                    await Task.Run(() => ReplaceWorldSmithDll(mods, tempPath));
                    _config.WorldSmithInstalled[key] = tag;
                }
                catch (Exception ex) { errors.Add(WorldSmithRunnerName(key) + ": " + ex.Message); }
            }
            _configService.Save(_config);
        }
        catch (DownloadDeclinedException ex) { declined = true; _operations.ReportResult(false, ex.Message); }
        catch (Exception ex)
        {
            errors.Add(ex.Message);
        }
        finally
        {
            _wsBusy = false;
            try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch (IOException) { }
        }
        RefreshWorldSmithPanel();
        if (declined) return;   // the user said No after seeing the host and SHA-256: nothing was installed
        RefreshModsPage();
        _operations.ReportResult(errors.Count == 0, string.Join("; ", errors));
        if (errors.Count > 0)
            LocBox.Show("Could not install World Smith Trainer VI: " + string.Join("; ", errors), "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Error);
        else if (chosen.Contains(WorldSmithKeyDarner)) OfferDarnerLoadMods();
    }

    /// <summary>Darner loads DLL mods only with DARNER_MODS=1 ("Load mods"). After installing a DLL mod for Darner,
    /// offers to turn it on; asked, never automatic, and refused while the Darner editor has other unsaved changes.</summary>
    private void OfferDarnerLoadMods()
    {
        if (!NvSettingsBody.IsEnabled || !_nvOtherControls.TryGetValue("DARNER_MODS", out var control) || control is not CheckBox box || box.IsChecked == true) return;
        if (EditorDirty("darner"))
        {
            LocBox.Show(this, "Darner loads DLL mods only when Load mods is on. Save or Revert your Darner settings, then turn on Load mods under Game Settings > Tools.", "World Smith Trainer VI", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (LocBox.Show(this, "Darner loads DLL mods only when Load mods is on. Turn it on now? It loads every DLL in Darner's mods folder the next time the game starts.",
                "World Smith Trainer VI", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.Yes) != MessageBoxResult.Yes) return;
        box.IsChecked = true;
        if (!NvSaveSettings()) box.IsChecked = false;
    }
}
