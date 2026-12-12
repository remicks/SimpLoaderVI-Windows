// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Windows;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

/// <summary>
/// Darner page tools: get-dlss / get-fsr, opening darner-settings.txt, checking a darner.exe the user placed, and deleting
/// everything about Darner. Adapted from isaac-btw/AmericasLauncher (MainWindow.DarnerTools.cs and the Darner gear menu).
/// </summary>
public partial class MainWindow
{
    private async void NvGetDlss_Click(object sender, RoutedEventArgs e) => await RunDarnerCommandAsync("get-dlss");

    private async void NvGetFsr_Click(object sender, RoutedEventArgs e) => await RunDarnerCommandAsync("get-fsr");

    /// <summary>Runs one of Darner's own download commands; its output and questions appear in the Darner log.</summary>
    private async Task RunDarnerCommandAsync(string command)
    {
        if (!NvidiaInstalled)
        {
            LocBox.Show("Install darner.exe first (Install last or Install old).", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (_nvidiaRunning || _nvidiaBusy)
        {
            LocBox.Show("Wait until darner has finished.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (RefuseWhileFileWorkActive("Running darner " + command)) return;
        await RunDarnerAsync(command, null);
    }

    private void NvOpenSettingsTxt_Click(object sender, RoutedEventArgs e)
    {
        var path = NvSettingsPath();
        if (!File.Exists(path))
        {
            LocBox.Show("darner-settings.txt does not exist yet. Start Darner once: the game creates it.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try { Process.Start(new ProcessStartInfo(ProcessRunner.RequireTool("notepad.exe")) { ArgumentList = { path }, UseShellExecute = false }); }
        catch (Exception ex)
        {
            LocBox.Show("Could not open the file: " + ex.Message, "Darner", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Gear > Check manually added exe: uses a darner.exe the user put in place, as if it had been downloaded. Its release
    /// is found by its SHA-256 among all releases (asset digest or a hash in the release notes); otherwise "unknown".
    /// </summary>
    private async void NvidiaCheckManual_Click(object sender, RoutedEventArgs e)
    {
        NvidiaGearMenu.IsOpen = false;
        if (_nvidiaBusy || _nvidiaRunning)
        {
            LocBox.Show("Wait until darner has finished.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var dlg = new Microsoft.Win32.OpenFileDialog
        {
            Title = Localizer.T("Choose the darner.exe you added yourself"),
            Filter = "darner.exe|darner.exe",
            InitialDirectory = Directory.Exists(_config.NvidiaFolder) ? _config.NvidiaFolder : ""
        };
        if (dlg.ShowDialog(this) != true) return;
        var path = dlg.FileName;
        if (!string.Equals(Path.GetFileName(path), "darner.exe", StringComparison.OrdinalIgnoreCase))
        {
            LocBox.Show("The file must be darner.exe.", "Darner", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _nvidiaBusy = true;
        UpdateNvidiaState();
        NvidiaStatusText.Text = "Checking darner.exe against all releases...";
        var tag = "unknown";
        string? problem = null;
        try
        {
            var hash = (await DownloadService.Sha256FileAsync(path)).ToLowerInvariant();
            NvidiaLog("darner.exe SHA-256: " + hash);
            tag = await FindNvidiaReleaseByHashAsync(hash) ?? "unknown";
        }
        catch (Exception ex) { problem = ex.Message; }
        finally { _nvidiaBusy = false; }
        if (problem != null)
            LocBox.Show("Could not check the release page: " + problem, "Darner", MessageBoxButton.OK, MessageBoxImage.Warning);

        _config.NvidiaFolder = Path.GetDirectoryName(path)!;
        _config.NvidiaTag = tag;
        _configService.SaveInBackground(_config);
        NvidiaLog(tag == "unknown" ? "No release has this darner.exe: its version is unknown." : $"This darner.exe is release {tag}.");
        UpdateNvidiaState();
        if (!File.Exists(Path.Combine(_config.NvidiaFolder, "game_scarlett_master.exe")))
            LocBox.Show("darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder.",
                "Darner", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    /// <summary>
    /// The release tag whose darner.exe has this SHA-256: from the asset's digest ("sha256:&lt;hex&gt;") or a hash in the
    /// release notes. Reads every page of the releases (at most 50 pages). Null when no release has it.
    /// </summary>
    private static async Task<string?> FindNvidiaReleaseByHashAsync(string sha256)
    {
        for (var page = 1; page <= 50; page++)
        {
            var releases = await GetNvidiaApiAsync($"releases?limit=50&page={page}");
            if (releases.ValueKind != System.Text.Json.JsonValueKind.Array) break;
            var count = 0;
            foreach (var release in releases.EnumerateArray())
            {
                count++;
                var tag = JsonText(release, "tag_name");
                if (tag.Length == 0) continue;
                if (release.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
                    foreach (var asset in assets.EnumerateArray())
                    {
                        var digest = JsonText(asset, "digest");
                        if (digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)
                            && string.Equals(digest[7..], sha256, StringComparison.OrdinalIgnoreCase))
                            return tag;
                    }
                if (JsonText(release, "body").Contains(sha256, StringComparison.OrdinalIgnoreCase)) return tag;
            }
            if (count < 50) break;
        }
        return null;
    }

    /// <summary>
    /// Gear > Delete everything about darner: darner.exe and Darner's home folder (settings, cache, NVIDIA files, mods and
    /// Darner saves). The home folder is deleted only when it is the known one in %LOCALAPPDATA% (never through a link).
    /// </summary>
    private async void NvidiaDeleteAll_Click(object sender, RoutedEventArgs e)
    {
        NvidiaGearMenu.IsOpen = false;
        if (_nvidiaBusy || _nvidiaRunning)
        {
            LocBox.Show("Stop the game before deleting darner.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (RefuseWhileStorageWorkActive("Deleting Darner")) return;
        var home = DarnerHome();
        var exe = NvidiaExe;
        var hasExe = exe != "" && (File.Exists(exe) || File.Exists(exe + ".part"));
        if (!hasExe && !Directory.Exists(home))
        {
            LocBox.Show("There is nothing to delete yet. Install the runner first.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (Directory.Exists(home) && SafeStorage.ProblemWithGameDataDelete(home) is { } problem)
        {
            LocBox.Show("Darner's folder " + home + " cannot be deleted from here: " + problem, "Darner", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (LocBox.Show("This permanently deletes darner.exe and the whole folder " + home +
                ", including its settings, cache, NVIDIA files, mods and every Darner save. It cannot be undone. Continue?",
                "Darner", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var keepSaves = Directory.Exists(home) ? AskKeepSavesBeforeDelete("Darner", home) : false;
        if (keepSaves == null) return;
        if (RefuseWhileStorageWorkActive("Deleting Darner")) return;

        _nvidiaBusy = true;
        UpdateNvidiaState();
        try
        {
            // The copy comes first: when it fails, nothing is deleted.
            if (keepSaves == true && await Task.Run(() => SaveBackups.CopyBeforeDelete(home, DeletedSavesFolder, "darner", DateTime.Now)) is { } copy)
                NvidiaLog("Saves copied to " + copy + " before deleting.");
            if (hasExe)
            {
                if (File.Exists(exe)) File.Delete(exe);
                if (File.Exists(exe + ".part")) File.Delete(exe + ".part");
            }
            await Task.Run(() => SafeStorage.DeleteGameData(home));
            NvidiaLog("Deleted darner.exe and " + home + ".");
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not delete everything about darner: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            // Whatever is gone is no longer installed: the saves, mods and darner.exe marks go with it.
            if (!NvidiaInstalled) _config.NvidiaTag = "";
            if (!Directory.Exists(home))
            {
                _config.AutoSaveInstalled.Remove(AutoSaveDarner);
            }
            _configService.Save(_config);
            _nvidiaBusy = false;
            UpdateNvidiaState();
            LoadNvidiaSettings();
            RebuildAutoSaveList();
                RefreshModsPage();
        }
    }
}
