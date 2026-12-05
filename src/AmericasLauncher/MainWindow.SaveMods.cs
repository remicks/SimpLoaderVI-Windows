// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Windows;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Save and Mods pages (Darner, and the Victory based runners): they show a folder and open it. Only "Clear all mods" changes it.
public partial class MainWindow
{
    private const int MaxListedFiles = 500;

    /// <summary>
    /// Darner's home folder: VICTORY_HOME if set (Darner reads the same variable), else %LOCALAPPDATA%\darner.
    /// Its saves, mods, cache and darner-settings.txt are here.
    /// </summary>
    private static string DarnerHome()
    {
        // The way darner.exe finds it: DARNER_HOME, else the older VICTORY_HOME (a full path only), else %LOCALAPPDATA%\darner.
        foreach (var name in new[] { "DARNER_HOME", "VICTORY_HOME" })
            if (Environment.GetEnvironmentVariable(name) is { Length: > 0 } home && Path.IsPathFullyQualified(home)) return home;
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "darner");
    }

    /// <summary>
    /// Writes a settings file that another program also reads: to a temporary file beside it first, then moved over
    /// it, so the program never sees half a file.
    /// </summary>
    private static void WriteTextAtomic(string path, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temp = path + "." + Guid.NewGuid().ToString("N")[..8] + ".tmp";
        try
        {
            File.WriteAllText(temp, text, new System.Text.UTF8Encoding(false));
            File.Move(temp, path, overwrite: true);
        }
        catch
        {
            try { File.Delete(temp); } catch { /* nothing was written */ }
            throw;
        }
    }

    /// <summary>The Victory based runners' home: %LOCALAPPDATA%\victory (their saves and mods live here).</summary>
    private static string VictoryBasedHome() =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "victory");

    /// <summary>
    /// The saves folder: data\&lt;TITLE_ID&gt;\saves inside the given data folder. The title ID differs per computer and there is
    /// normally just one, so the launcher looks for it (the newest one that has a saves folder).
    /// </summary>
    private static string? FindSavesFolderIn(string data)
    {
        try
        {
            if (!Directory.Exists(data)) return null;
            return Directory.EnumerateDirectories(data)
                .Select(d => Path.Combine(d, "saves"))
                .Where(Directory.Exists)
                .OrderByDescending(Directory.GetLastWriteTimeUtc)
                .FirstOrDefault();
        }
        catch { return null; }
    }

    private static string? FindSavesFolder()
    {
        var dataOverride = Environment.GetEnvironmentVariable("VICTORY_DATA_DIR");
        return FindSavesFolderIn(string.IsNullOrWhiteSpace(dataOverride) ? Path.Combine(DarnerHome(), "data") : dataOverride);
    }

    private static string FileListText(string root, out int count, bool filesOnly, bool topLevelOnly = false)
    {
        var names = new List<string>();
        count = 0;
        try
        {
            foreach (var entry in Directory.EnumerateFileSystemEntries(root, "*", topLevelOnly ? SearchOption.TopDirectoryOnly : SearchOption.AllDirectories))
            {
                if (filesOnly && Directory.Exists(entry)) continue;
                count++;
                if (names.Count < MaxListedFiles)
                    names.Add(Path.GetRelativePath(root, entry) + (Directory.Exists(entry) ? "\\" : ""));
            }
        }
        catch { /* a folder that cannot be read is shown as empty */ }
        names.Sort(StringComparer.OrdinalIgnoreCase);
        if (count > names.Count) names.Add($"... and {count - names.Count} more");
        return string.Join(Environment.NewLine, names);
    }

    private static void OpenFolder(string path)
    {
        try { Process.Start(new ProcessStartInfo("explorer.exe", $"\"{path}\"") { UseShellExecute = true }); }
        catch (Exception ex) { LocBox.Show("Could not open the folder: " + ex.Message, "Open folder", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private string? _savesFolder;

    private void RefreshSavePage()
    {
        if (SavePathBox == null) return;
        _savesFolder = FindSavesFolder();
        SaveOpenButton.IsEnabled = _savesFolder != null;
        if (_savesFolder == null)
        {
            SavePathBox.Text = Path.Combine(DarnerHome(), "data", "<TITLE_ID>", "saves");
            SaveInfoText.Text = "No save folder yet. Install the Darner runner and run the game once; the folder is created automatically.";
            SaveInfoText.Visibility = Visibility.Visible;
            return;
        }
        SavePathBox.Text = _savesFolder;
        SaveInfoText.Visibility = Visibility.Collapsed;
    }

    private void SaveRefresh_Click(object sender, RoutedEventArgs e) => RefreshSavePage();

    private void SaveOpen_Click(object sender, RoutedEventArgs e)
    {
        if (_savesFolder != null && Directory.Exists(_savesFolder)) OpenFolder(_savesFolder);
    }

    private string? _modsFolder;

    // async: a mods folder with many files is listed off the window's thread.
    private async void RefreshModsPage()
    {
        if (ModsPathBox == null) return;
        RefreshViceXPanel();
        RefreshWorldSmithPanel();
        _modsFolder = Path.Combine(DarnerHome(), "mods");
        try { Directory.CreateDirectory(_modsFolder); }
        catch (Exception ex)
        {
            ModsOpenButton.IsEnabled = false;
            ModsPathBox.Text = _modsFolder;
            ModsInfoText.Text = "The mods folder could not be created: " + ex.Message;
            ModsListBox.Text = "";
            return;
        }
        ModsOpenButton.IsEnabled = true;
        ModsPathBox.Text = _modsFolder;
        var folder = _modsFolder;
        ModsInfoText.Text = Localizer.T("Loading...");
        var (text, count) = await Task.Run(() => (FileListText(folder, out var c, filesOnly: false, topLevelOnly: true), c));
        if (!string.Equals(folder, _modsFolder, StringComparison.OrdinalIgnoreCase)) return;   // refreshed again meanwhile
        ModsInfoText.Text = count == 0 ? "No mods are installed." : $"Installed in the mods folder: {count}";
        ModsListBox.Text = count == 0 ? "No mods are installed." : text;
    }

    private void ModsRefresh_Click(object sender, RoutedEventArgs e) => RefreshModsPage();

    private void ModsOpen_Click(object sender, RoutedEventArgs e)
    {
        if (_modsFolder != null && Directory.Exists(_modsFolder)) OpenFolder(_modsFolder);
    }

    // ---- Victory based runners: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves and %LOCALAPPDATA%\victory\mods ----

    private string? _vicSavesFolder;

    private void RefreshVictorySavePage()
    {
        if (SaveVicPathBox == null) return;
        var data = Path.Combine(VictoryBasedHome(), "data");
        _vicSavesFolder = FindSavesFolderIn(data);
        SaveVicOpenButton.IsEnabled = _vicSavesFolder != null;
        if (_vicSavesFolder == null)
        {
            SaveVicPathBox.Text = Path.Combine(data, "<TITLE_ID>", "saves");
            SaveVicInfoText.Text = "No save folder yet. Run a Victory-based runner once; the folder is created automatically.";
            SaveVicInfoText.Visibility = Visibility.Visible;
            return;
        }
        SaveVicPathBox.Text = _vicSavesFolder;
        SaveVicInfoText.Visibility = Visibility.Collapsed;
    }

    private void SaveVicRefresh_Click(object sender, RoutedEventArgs e) => RefreshVictorySavePage();

    private void SaveVicOpen_Click(object sender, RoutedEventArgs e)
    {
        if (_vicSavesFolder != null && Directory.Exists(_vicSavesFolder)) OpenFolder(_vicSavesFolder);
    }

    private string? _vicModsFolder;

    // async: a mods folder with many files is listed off the window's thread.
    private async void RefreshVictoryModsPage()
    {
        if (ModsVicPathBox == null) return;
        _vicModsFolder = Path.Combine(VictoryBasedHome(), "mods");
        try { Directory.CreateDirectory(_vicModsFolder); }
        catch (Exception ex)
        {
            ModsVicOpenButton.IsEnabled = false;
            ModsVicPathBox.Text = _vicModsFolder;
            ModsVicInfoText.Text = "The mods folder could not be created: " + ex.Message;
            ModsVicListBox.Text = "";
            return;
        }
        ModsVicOpenButton.IsEnabled = true;
        ModsVicPathBox.Text = _vicModsFolder;
        var folder = _vicModsFolder;
        ModsVicInfoText.Text = Localizer.T("Loading...");
        var (text, count) = await Task.Run(() => (FileListText(folder, out var c, filesOnly: false, topLevelOnly: true), c));
        if (!string.Equals(folder, _vicModsFolder, StringComparison.OrdinalIgnoreCase)) return;   // refreshed again meanwhile
        ModsVicInfoText.Text = count == 0 ? "No mods are installed." : $"Installed in the mods folder: {count}";
        ModsVicListBox.Text = count == 0 ? "No mods are installed." : text;
    }

    private void ModsVicRefresh_Click(object sender, RoutedEventArgs e) => RefreshVictoryModsPage();

    private async void ModsClear_Click(object sender, RoutedEventArgs e)
    {
        if (await ClearModsFolderAsync(Path.Combine(DarnerHome(), "mods"), "Darner"))
        {
            _config.ViceXInstalled.Remove(ViceXKeyDarner);
            _config.WorldSmithInstalled.Remove(WorldSmithKeyDarner);
        }
        _configService.Save(_config);
        RefreshModsPage();
    }

    private async void ModsVicClear_Click(object sender, RoutedEventArgs e)
    {
        if (await ClearModsFolderAsync(Path.Combine(VictoryBasedHome(), "mods"), "Victory-based runners"))
        {
            _config.WorldSmithInstalled.Remove(WorldSmithKeyVictory);
            _configService.Save(_config);
        }
        RefreshWorldSmithPanel();
        RefreshVictoryModsPage();
    }

    /// <summary>
    /// Deletes everything inside one runner's mods folder after a confirmation (the folder itself stays). Only a mods folder
    /// in a known game home is cleared, never through a link. True when the folder ends up empty.
    /// </summary>
    private async Task<bool> ClearModsFolderAsync(string folder, string runner)
    {
        if (!Directory.Exists(folder) || !Directory.EnumerateFileSystemEntries(folder).Any())
        {
            LocBox.Show("The mods folder is already empty.", "Mods", MessageBoxButton.OK, MessageBoxImage.Information);
            return true;
        }
        if (SafeStorage.ProblemWithGameDataDelete(folder) is { } problem)
        {
            LocBox.Show("This mods folder cannot be cleared from here: " + problem, "Mods", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
        if (RefuseWhileStorageWorkActive("Clearing mods")) return false;
        if (LocBox.Show("Permanently delete everything in the mods folder of " + runner + "? It cannot be undone.\n\n" + folder,
                "Mods", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return false;
        var errors = new List<string>();
        await Task.Run(() =>
        {
            foreach (var entry in Directory.EnumerateFileSystemEntries(folder).ToList())
            {
                try { SafeStorage.DeleteGameData(entry); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
                {
                    lock (errors) errors.Add(Path.GetFileName(entry) + ": " + ex.Message);
                }
            }
        });
        if (errors.Count > 0)
            LocBox.Show("Some files could not be deleted:\n" + string.Join("\n", errors), "Mods", MessageBoxButton.OK, MessageBoxImage.Error);
        return errors.Count == 0;
    }

    private void ModsVicOpen_Click(object sender, RoutedEventArgs e)
    {
        if (_vicModsFolder != null && Directory.Exists(_vicModsFolder)) OpenFolder(_vicModsFolder);
    }
}
