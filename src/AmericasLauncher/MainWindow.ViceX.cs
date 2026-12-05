// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.IO.Compression;
using System.Windows;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Auto Mod Installer (Mods page): ViceX-Darner from its release page, for Darner only. Install/Update downloads the
/// release's zip (https, size-limited, cancellable), unpacks only vicex.dll and the vicex folder into a staging folder,
/// then replaces the old ones in Darner's mods folder. Other mods are never touched.
/// Adapted from isaac-btw/AmericasLauncher (MainWindow.ViceX.cs).
/// </summary>
public partial class MainWindow
{
    private const string ViceXSite = "https://git.gtahub.st";
    private const string ViceXRepo = "Draco/ViceX-darner";
    private const string ViceXPageUrl = ViceXSite + "/" + ViceXRepo;

    /// <summary>Key of AppConfig.ViceXInstalled for Darner (the only runner ViceX-Darner works with).</summary>
    private const string ViceXKeyDarner = "Darner";

    // Download and unpack limits for the ViceX zip.
    private const long ViceXMaxZipBytes = 512L * 1024 * 1024;
    private const long ViceXMaxUnpackedBytes = 2L * 1024 * 1024 * 1024;
    private const int ViceXMaxEntries = 20_000;

    private string? _viceXLatestTag;   // null until "Check for updates" (or Install) has read the release page
    private string? _viceXLatestUrl;
    private bool _viceXBusy;

    private static string ViceXModsFolder() => Path.Combine(DarnerHome(), "mods");

    /// <summary>Installed by this app, or a vicex.dll already in Darner's mods folder (put there by hand or another launcher).</summary>
    private bool ViceXInstalled =>
        _config.ViceXInstalled.ContainsKey(ViceXKeyDarner) || File.Exists(Path.Combine(ViceXModsFolder(), "vicex.dll"));

    private void RefreshViceXPanel()
    {
        if (ViceXInstallButton == null) return;
        var installed = ViceXInstalled;
        var knownTag = _config.ViceXInstalled.TryGetValue(ViceXKeyDarner, out var t) ? t : null;
        var installedTag = knownTag ?? Localizer.T("version unknown");
        // A copy of unknown version can always be updated; a known one when a newer release was found.
        var hasUpdate = installed && (knownTag == null
            || (_viceXLatestTag != null && !string.Equals(knownTag, _viceXLatestTag, StringComparison.OrdinalIgnoreCase)));

        ViceXInstallButton.Content = Localizer.T(installed ? "Update" : "Install");
        ViceXInstallButton.IsEnabled = !_viceXBusy && (!installed || hasUpdate);
        ViceXCheckButton.IsEnabled = !_viceXBusy;
        ViceXDeleteButton.IsEnabled = !_viceXBusy && installed;

        ViceXRunnersText.Text = installed
            ? Localizer.T("Installed for Darner:") + " " + installedTag
            : Localizer.T("Not installed for any runner.");
        ViceXStatusText.Text = _viceXBusy ? Localizer.T("Working...")
            : _viceXLatestTag == null ? ""
            : hasUpdate && knownTag != null ? Localizer.T("Update available:") + " " + _viceXLatestTag
            : knownTag == null && installed ? Localizer.T("Latest version:") + " " + _viceXLatestTag
            : !installed ? Localizer.T("Latest version:") + " " + _viceXLatestTag
            : Localizer.T("Up to date") + $" ({_viceXLatestTag}).";
    }

    /// <summary>The zip of a release: the one named vicex*.zip, else the first zip ("" when there is none).</summary>
    private static string ViceXAssetUrl(System.Text.Json.JsonElement release)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != System.Text.Json.JsonValueKind.Array) return "";
        var fallback = "";
        foreach (var asset in assets.EnumerateArray())
        {
            var name = JsonText(asset, "name");
            var url = JsonText(asset, "browser_download_url");
            if (!name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
            if (name.StartsWith("vicex", StringComparison.OrdinalIgnoreCase)) return url;
            if (fallback.Length == 0) fallback = url;
        }
        return fallback;
    }

    /// <summary>Reads the newest release. Returns false (after a message) when it cannot.</summary>
    private async Task<bool> ViceXFetchLatestAsync()
    {
        try
        {
            using var resp = await NvidiaHttp.GetAsync($"{ViceXSite}/api/v1/repos/{ViceXRepo}/releases/latest");
            resp.EnsureSuccessStatusCode();
            using var doc = System.Text.Json.JsonDocument.Parse(await DownloadService.ReadApiTextAsync(resp.Content));
            var tag = JsonText(doc.RootElement, "tag_name");
            var url = ViceXAssetUrl(doc.RootElement);
            if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException(Localizer.T("the newest release has no ViceX zip."));
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
                throw new InvalidOperationException(Localizer.T("the release's download link is not https."));
            _viceXLatestTag = tag;
            _viceXLatestUrl = url;
            return true;
        }
        catch (Exception ex)
        {
            _viceXLatestTag = null;
            _viceXLatestUrl = null;
            LocBox.Show("Could not read the ViceX-Darner release page: " + ex.Message, "ViceX-Darner", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    private async void ViceXCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_viceXBusy) return;
        _viceXBusy = true;
        RefreshViceXPanel();
        try { await ViceXFetchLatestAsync(); }
        finally { _viceXBusy = false; }
        RefreshViceXPanel();
    }

    private void ViceXPage_Click(object sender, RoutedEventArgs e) => OpenSite(ViceXPageUrl);

    /// <summary>Deletes only ViceX-Darner (vicex.dll and the vicex folder) from Darner's mods folder.</summary>
    private async void ViceXDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_viceXBusy || !ViceXInstalled) return;
        if (LocBox.Show("Delete ViceX-Darner (vicex.dll and the vicex folder) from Darner's mods folder? Other mods are not touched.",
                "ViceX-Darner", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        if (RefuseWhileStorageWorkActive("Deleting ViceX-Darner")) return;
        _viceXBusy = true;
        RefreshViceXPanel();
        try
        {
            var mods = ViceXModsFolder();
            await Task.Run(() =>
            {
                SafeStorage.DeleteGameData(Path.Combine(mods, "vicex.dll"));
                SafeStorage.DeleteGameData(Path.Combine(mods, "vicex"));
            });
            _config.ViceXInstalled.Remove(ViceXKeyDarner);
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not delete ViceX-Darner: " + ex.Message, "ViceX-Darner", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally { _viceXBusy = false; }
        RefreshViceXPanel();
        RefreshModsPage();
    }

    private async void ViceXInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_viceXBusy) return;
        if (RefuseWhileStorageWorkActive("Installing ViceX-Darner")) return;
        _viceXBusy = true;
        RefreshViceXPanel();
        var zipPath = Path.Combine(Path.GetTempPath(), "SimpLoaderVI-vicex-" + Guid.NewGuid().ToString("N") + ".zip");
        try
        {
            if (_viceXLatestTag == null || _viceXLatestUrl == null)
                if (!await ViceXFetchLatestAsync()) return;
            var tag = _viceXLatestTag!;
            var mods = ViceXModsFolder();
            if (SafeStorage.ProblemWithGameDataDelete(mods) is { } problem)
                throw new InvalidOperationException(Localizer.T("Darner's mods folder cannot be used:") + " " + problem);

            await DownloadAsync(_viceXLatestUrl!, zipPath, ViceXMaxZipBytes, s => ViceXStatusText.Text = Localizer.T("Downloading ViceX-Darner...") + " " + s);
            await Task.Run(() => ViceXInstallInto(mods, zipPath));
            _config.ViceXInstalled[ViceXKeyDarner] = tag;
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not install ViceX-Darner: " + ex.Message, "ViceX-Darner", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _viceXBusy = false;
            try { if (File.Exists(zipPath)) File.Delete(zipPath); } catch (IOException) { }
            RefreshViceXPanel();
            RefreshModsPage();
        }
    }

    /// <summary>
    /// Unpacks vicex.dll and the vicex folder of the zip into a new staging folder inside <paramref name="mods"/>, checks
    /// every path and the size limits, then replaces the old vicex.dll and vicex folder with them.
    /// </summary>
    /// <summary>
    /// Swap: the old vicex.dll and vicex folder are moved aside first, the staged ones moved in, and only then is the old
    /// copy deleted. If anything fails (a locked file), the new files go back to staging and the old ones are put back,
    /// so ViceX is never left half removed.
    /// </summary>
    private static void SwapViceX(string mods, string staging, IReadOnlyList<string>? homes)
    {
        var dll = Path.Combine(mods, "vicex.dll");
        var folder = Path.Combine(mods, "vicex");
        foreach (var existing in new[] { dll, folder })
            if ((File.Exists(existing) || Directory.Exists(existing)) && SafeStorage.ProblemWithGameDataDelete(existing, homes) is { } problem)
                throw new InvalidOperationException(problem);

        var aside = Path.Combine(mods, ".vicex-old-" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(aside);
        bool dllAside = false, folderAside = false, dllIn = false, folderIn = false, done = false;
        try
        {
            if (File.Exists(dll)) { File.Move(dll, Path.Combine(aside, "vicex.dll")); dllAside = true; }
            if (Directory.Exists(folder)) { Directory.Move(folder, Path.Combine(aside, "vicex")); folderAside = true; }
            File.Move(Path.Combine(staging, "vicex.dll"), dll);
            dllIn = true;
            if (Directory.Exists(Path.Combine(staging, "vicex")))
            {
                Directory.Move(Path.Combine(staging, "vicex"), folder);
                folderIn = true;
            }
            done = true;
        }
        catch
        {
            // Back as it was: the new files return to staging (removed with it), the old ones to their places.
            try { if (folderIn) Directory.Move(folder, Path.Combine(staging, "vicex")); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            try { if (dllIn) File.Move(dll, Path.Combine(staging, "vicex.dll")); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            try { if (folderAside && !Directory.Exists(folder)) Directory.Move(Path.Combine(aside, "vicex"), folder); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            try { if (dllAside && !File.Exists(dll)) File.Move(Path.Combine(aside, "vicex.dll"), dll); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            throw;
        }
        finally
        {
            // After a rollback the aside folder is empty (or keeps what could not be put back, which is better than losing it).
            try
            {
                if (done || !Directory.EnumerateFileSystemEntries(aside).Any()) SafeStorage.DeleteGameData(aside, homes);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException) { /* a leftover .vicex-old folder only */ }
        }
    }

    public static void ViceXInstallInto(string mods, string zipPath, IReadOnlyList<string>? homes = null)
    {
        Directory.CreateDirectory(mods);
        var staging = Path.Combine(mods, ".vicex-new-" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(staging);
        try
        {
            // Only vicex.dll and the vicex folder; INSTALL.txt and the like stay out.
            SafeStorage.ExtractZip(zipPath, staging, ViceXMaxEntries, ViceXMaxUnpackedBytes, name =>
                string.Equals(name, "vicex.dll", StringComparison.OrdinalIgnoreCase) || name.StartsWith("vicex/", StringComparison.OrdinalIgnoreCase) ? name : null);
            if (!File.Exists(Path.Combine(staging, "vicex.dll"))) throw new InvalidDataException(Localizer.T("The zip has no vicex.dll."));

            SwapViceX(mods, staging, homes);
        }
        finally
        {
            try { SafeStorage.DeleteGameData(staging, homes); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException) { }
        }
    }
}
