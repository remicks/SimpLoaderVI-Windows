// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Windows;
using System.Windows.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Auto Save: the save zips of the saves folder in the GitHub repository. Install puts a chosen save into the saves
/// folder of Darner and/or the Victory based runners (data\TITLE_ID\saves). The first Install keeps the current saves
/// folder as saves.old; Re-Save deletes the saves folder and renames saves.old back to saves.
/// </summary>
public partial class MainWindow
{
    private const string AutoSaveListUrl = "https://api.github.com/repos/isaac-btw/AmericasLauncher/contents/saves";
    private const string AutoSaveDarner = "Darner";
    private const string AutoSaveVictory = "VIctory";
    private const string AutoSaveBackupName = "saves.old";

    /// <summary>One row of the list: the save, and the runners it is installed in.</summary>
    public sealed record AutoSaveItem(string Name, string Url, string InstalledOn);

    private bool _autoSaveBusy;
    private List<(string Name, string Url)> _autoSaveSaves = new();

    /// <summary>The saves folder of a runner (its newest data\TITLE_ID\saves), or null when the game has not made one yet.</summary>
    private static string? AutoSaveSavesFolder(string label) =>
        label == AutoSaveDarner
            ? FindSavesFolder()
            : FindSavesFolderIn(Path.Combine(VictoryBasedHome(), "data"));

    private static string AutoSaveBackupPath(string saves) =>
        Path.Combine(Path.GetDirectoryName(saves)!, AutoSaveBackupName);

    /// <summary>True when a runner's saves.old backup exists, so Re-Save has something to bring back.</summary>
    private static bool AutoSaveHasBackup()
    {
        foreach (var label in new[] { AutoSaveDarner, AutoSaveVictory })
        {
            var saves = AutoSaveSavesFolder(label);
            if (saves != null && Directory.Exists(AutoSaveBackupPath(saves))) return true;
        }
        return false;
    }

    /// <summary>Install is off while busy; Re-Save is off while busy or until a saves.old backup exists.</summary>
    private void UpdateAutoSaveButtons()
    {
        if (AutoSaveInstallButton == null) return;
        AutoSaveInstallButton.IsEnabled = !_autoSaveBusy;
        AutoSaveReSaveButton.IsEnabled = !_autoSaveBusy && AutoSaveHasBackup();
    }

    /// <summary>Loads the list of save zips from the GitHub saves folder.</summary>
    private DateTime _autoSaveListAt = DateTime.MinValue;

    private async Task RefreshAutoSaveListAsync(bool force = false)
    {
        if (AutoSaveListBox == null) return;
        // GitHub allows few anonymous API calls an hour: the list is asked for again only after five minutes.
        if (!force && _autoSaveSaves.Count > 0 && DateTime.UtcNow - _autoSaveListAt < TimeSpan.FromMinutes(5)) return;
        AutoSaveInfoText.Text = "Loading saves...";
        try
        {
            using var resp = await NvidiaHttp.GetAsync(AutoSaveListUrl);
            resp.EnsureSuccessStatusCode();
            using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            var list = new List<(string Name, string Url)>();
            foreach (var entry in doc.RootElement.EnumerateArray())
            {
                var file = JsonText(entry, "name");
                var url = JsonText(entry, "download_url");
                if (JsonText(entry, "type") != "file" || url.Length == 0 || !file.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
                list.Add((Path.GetFileNameWithoutExtension(file), url));
            }
            _autoSaveSaves = list.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToList();
            _autoSaveListAt = DateTime.UtcNow;
            AutoSaveInfoText.Text = _autoSaveSaves.Count == 0 ? "No saves in the list yet." : "";
        }
        catch (Exception ex)
        {
            _autoSaveSaves = new();
            AutoSaveInfoText.Text = "Could not load the saves list: " + ex.Message;
        }
        RebuildAutoSaveList();
    }

    private void RebuildAutoSaveList()
    {
        if (AutoSaveListBox == null) return;
        UpdateAutoSaveButtons();
        var installed = _config.AutoSaveInstalled;
        AutoSaveListBox.ItemsSource = _autoSaveSaves.Select(save =>
        {
            var runners = new List<string>();
            if (installed.TryGetValue(AutoSaveDarner, out var d) && d == save.Name) runners.Add(AutoSaveDarner);
            if (installed.TryGetValue(AutoSaveVictory, out var v) && v == save.Name) runners.Add(AutoSaveVictory);
            return new AutoSaveItem(save.Name, save.Url, runners.Count == 0 ? "" : "   Installed: " + string.Join(", ", runners));
        }).ToList();
    }

    private async void AutoSaveInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_autoSaveBusy) return;
        if (RefuseWhileStorageWorkActive("Installing a save")) return;
        if (AutoSaveListBox.SelectedItem is not AutoSaveItem save)
        {
            LocBox.Show("Choose a save in the list first.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        // 1) The first Install keeps the current saves folder of each runner as saves.old. Made only when there is none yet.
        // Busy from here on, so the backup and the install cannot overlap another save operation.
        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        var made = new List<string>();
        try
        {
            foreach (var label in new[] { AutoSaveDarner, AutoSaveVictory })
            {
                var saves = AutoSaveSavesFolder(label);
                if (saves == null) continue;
                var backup = AutoSaveBackupPath(saves);
                if (Directory.Exists(backup)) continue;
                await Task.Run(() => SafeStorage.CopyTreeTo(saves, backup));
                made.Add(label);
            }
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not make the saves.old backup: " + ex.Message, "Auto Save", MessageBoxButton.OK, MessageBoxImage.Error);
            _autoSaveBusy = false;
            UpdateAutoSaveButtons();
            return;
        }
        if (made.Count > 0)
        {
            LocBox.Show(
                "Your current save was kept in a backup folder called saves.old, next to the saves folder, for: " +
                string.Join(", ", made) + ".\n\n" +
                "This backup stays the same from now on, however often you install. To bring your current save back, press Restore previous saves.",
                "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // 2) Which runner(s) to install the save into.
        var darnerBox = new CheckBox { Content = "Darner", IsChecked = true, Margin = new Thickness(0, 0, 0, 8), FontSize = 13 };
        var victoryBox = new CheckBox { Content = "VIctory Based Runners", IsChecked = false, Margin = new Thickness(0, 0, 0, 8), FontSize = 13 };
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PrimaryActionButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog("Install save", 460, 250);
        var picked = false;
        ok.Click += (_, _) =>
        {
            if (darnerBox.IsChecked != true && victoryBox.IsChecked != true)
            {
                LocBox.Show(win, "Choose at least one runner.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        win.Content = DialogLayout(new UIElement[]
        {
            Txt("Install \"" + save.Name + "\" into:", 14, "#F8FAFC"),
            darnerBox,
            victoryBox
        }, ok, cancel);
        win.ShowDialog();
        if (!picked) { _autoSaveBusy = false; UpdateAutoSaveButtons(); return; }

        var targets = new List<string>();
        if (darnerBox.IsChecked == true) targets.Add(AutoSaveDarner);
        if (victoryBox.IsChecked == true) targets.Add(AutoSaveVictory);
        var missing = targets.Where(t => AutoSaveSavesFolder(t) == null).ToList();
        if (missing.Count > 0)
        {
            LocBox.Show("Start " + string.Join(" and ", missing) + " once first, so its saves folder (data\\<TITLE_ID>\\saves) is created. Nothing was installed there.",
                "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
            targets = targets.Except(missing).ToList();
            if (targets.Count == 0) { _autoSaveBusy = false; UpdateAutoSaveButtons(); return; }
        }

        // 3) Download the zip and put its saves folder in place of the current one.
        var zipPath = Path.Combine(Path.GetTempPath(), ProductInfo.Name + "-save-" + Guid.NewGuid().ToString("N") + ".zip");
        var done = new List<string>();
        try
        {
            AutoSaveInfoText.Text = "Installing " + save.Name + "...";
            await DownloadAsync(save.Url, zipPath, 512L * 1024 * 1024, s => AutoSaveInfoText.Text = Localizer.T("Downloading") + " " + save.Name + "... " + s);
            foreach (var label in targets)
            {
                var saves = AutoSaveSavesFolder(label)!;
                await Task.Run(() => ReplaceSavesFolder(zipPath, saves));
                _config.AutoSaveInstalled[label] = save.Name;
                done.Add(label);
            }
            AutoSaveInfoText.Text = "Installed " + save.Name + " into " + string.Join(", ", done) + ".";
        }
        catch (Exception ex)
        {
            LocBox.Show("Install failed: " + ex.Message, "Auto Save", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            try { File.Delete(zipPath); } catch { /* the temp file is removed by Windows later */ }
            if (done.Count > 0) _configService.Save(_config);
            _autoSaveBusy = false;
            UpdateAutoSaveButtons();
            RebuildAutoSaveList();
        }
    }

    private async void AutoSaveReSave_Click(object sender, RoutedEventArgs e)
    {
        if (_autoSaveBusy) return;
        if (RefuseWhileStorageWorkActive("Restoring previous saves")) return;
        if (!AutoSaveHasBackup()) { UpdateAutoSaveButtons(); return; }
        var backups = new List<(string Label, string Saves, string Backup)>();
        foreach (var label in new[] { AutoSaveDarner, AutoSaveVictory })
        {
            var saves = AutoSaveSavesFolder(label);
            if (saves == null) continue;
            var backup = AutoSaveBackupPath(saves);
            if (Directory.Exists(backup)) backups.Add((label, saves, backup));
        }
        if (backups.Count == 0)
        {
            LocBox.Show("There is no saves.old backup to bring back yet. A backup is made the first time you press Install.",
                "Restore previous saves", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var names = string.Join(", ", backups.Select(b => b.Label));
        if (LocBox.Show("This brings back the saves you had before your first install, for: " + names + ". The current saves folder is deleted. Continue?",
                "Restore previous saves", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        try
        {
            await Task.Run(() =>
            {
                // Each restore swaps saves.old into place; the current saves are only removed once that worked.
                foreach (var b in backups) SafeStorage.SwapDirectory(b.Backup, b.Saves);
            });
            foreach (var b in backups) _config.AutoSaveInstalled.Remove(b.Label);
            _configService.Save(_config);
            AutoSaveInfoText.Text = "Previous saves restored: " + names + ".";
        }
        catch (Exception ex)
        {
            LocBox.Show("Restoring the previous saves failed: " + ex.Message, "Restore previous saves", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _autoSaveBusy = false;
            UpdateAutoSaveButtons();
            RebuildAutoSaveList();
        }
    }

    /// <summary>
    /// Extracts the "saves" folder of the zip and puts it in place of the given saves folder. The archive is unpacked
    /// and checked beside it first (it must contain save files), then swapped in; the previous saves are only removed
    /// once the new folder is in place. A broken, empty or unsafe zip leaves the current saves as they were.
    /// </summary>
    internal static void ReplaceSavesFolder(string zipPath, string saves)
    {
        var staging = SafeStorage.StageSavesFromZip(zipPath, saves);
        try
        {
            SafeStorage.SwapDirectory(staging, saves);
        }
        finally
        {
            if (Directory.Exists(staging)) SafeStorage.DeleteTreeNoFollow(staging);
        }
    }
}
