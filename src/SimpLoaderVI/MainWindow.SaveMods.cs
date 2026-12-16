// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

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
        if (Paths.IsReview) return Path.Combine(Paths.LocalData, "darner");
        // The way darner.exe finds it: DARNER_HOME, else the older VICTORY_HOME (a full path only), else %LOCALAPPDATA%\darner.
        foreach (var name in new[] { "DARNER_HOME", "VICTORY_HOME" })
            if (Environment.GetEnvironmentVariable(name) is { Length: > 0 } home && Path.IsPathFullyQualified(home)) return home;
        return Path.Combine(SimpLoaderVI.Services.Paths.LocalData, "darner");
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
        Path.Combine(SimpLoaderVI.Services.Paths.LocalData, "victory");

    /// <summary>Darner's data folder: VICTORY_DATA_DIR if set, else &lt;Darner home&gt;\data.</summary>
    private static string DarnerDataFolder()
    {
        var dataOverride = Paths.IsReview ? null : Environment.GetEnvironmentVariable("VICTORY_DATA_DIR");
        return string.IsNullOrWhiteSpace(dataOverride) ? Path.Combine(DarnerHome(), "data") : dataOverride;
    }


    private static void OpenFolder(string path)
    {
        try { Process.Start(new ProcessStartInfo(ProcessRunner.RequireTool("explorer.exe")) { ArgumentList = { path }, UseShellExecute = true }); }
        catch (Exception ex) { LocBox.Show("Could not open the folder: " + ex.Message, "Open folder", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    // ---- One Saves card and one Mods card; a runner picker chooses whose folder they show ----

    /// <summary>The three save and mod homes, as the labels/keys used everywhere (Darner, the Victory-based runners, ReVIctory).</summary>

    private string _saveRunner = AutoSaveDarner;
    private string _modsRunner = AutoSaveDarner;
    private long _modsRefreshGeneration;
    private bool _fillingRunnerBox;

    /// <summary>Fills a runner picker (names in the current language) and selects <paramref name="selected"/>.</summary>
    private string? FillRunnerBox(ComboBox box, IEnumerable<string> labels, string selected)
    {
        _fillingRunnerBox = true;
        try
        {
            var names = _profiles.ToDictionary(p => RunnerRegistry.SourceKey(p.Id), p => p.Name, StringComparer.OrdinalIgnoreCase);
            foreach (var loader in _config.LocalLoaders) names[RunnerRegistry.LoaderKey(loader.Id)] = loader.Name;
            var rows = labels.Select(l => (Name: IsRegisteredRunner(l) ? names.GetValueOrDefault(l, "Unavailable runner") : SaveRunnerName(l), Key: l));
            return SetRunnerChoices(box, rows, selected);
        }
        finally { _fillingRunnerBox = false; }
    }

    internal static string? SetRunnerChoices(ComboBox box, IEnumerable<(string Name, string Key)> choices, string selected)
    {
        var rows = choices.Select(x => new ChoiceRow(x.Name, x.Key)).ToList();
        if (box.ItemsSource is not IEnumerable<ChoiceRow> current || !rows.SequenceEqual(current)) box.ItemsSource = rows;
        else rows = current.ToList(); // retain existing selection objects and the open drop-down when the options have not changed
        box.SelectedItem = rows.FirstOrDefault(r => (string)r.Value == selected) ?? rows.FirstOrDefault();
        box.IsEnabled = rows.Count > 0;
        return PickedRunner(box);
    }

    internal static string? PickedRunner(ComboBox box) => box.SelectedItem is ChoiceRow { Value: string label } ? label : null;

    // ---- Saves card ----

    private string? _savesFolder;

    private void SaveRunnerBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_fillingRunnerBox || PickedRunner(SaveRunnerBox) is not { } label || label == _saveRunner) return;
        _saveRunner = label;
        RefreshSavePage();
    }

    private void RefreshSavePage()
    {
        if (SavePathBox == null) return;
        if (RefreshRegisteredSaves(_saveRunner)) return;
        RefreshSaveGarageCard();
        var label = _saveRunner;
        FillRunnerBox(SaveRunnerBox, RunnerHomes, label);
        FillRunnerBox(SaveCopyTargetBox, RunnerHomes.Where(l => l != label), PickedRunner(SaveCopyTargetBox) ?? "");
        SaveDefaultLoadButton.Tag = SaveGarageEditButton.Tag = SaveGarageLoadButton.Tag = label;
        SaveFolderHint.Text = Localizer.T(label switch
        {
            AutoSaveDarner => @"Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use.",
            AutoSaveReVIctory => @"Found automatically: %LOCALAPPDATA%\revictory\data\<TITLE_ID>\saves, or save-profiles\<NAME> for the save profile ReVIctory starts with. If there is more than one title, you can choose which one to use.",
            _ => @"Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. If there is more than one, you can choose which title to use."
        });
        var defaultTip = Localizer.T(label == AutoSaveReVIctory
            ? "The save profile ReVIctory starts with: Default (your own saves), a profile made in ReVIctory, or a save installed with Auto Save (it becomes a profile). Nothing is overwritten."
            : "The save this runner loads: your own saves or a save installed with Auto Save. Load save puts it in the saves folder; your own saves are kept and the current ones are backed up first.");
        SaveDefaultBox.ToolTip = SaveDefaultLoadButton.ToolTip = defaultTip;
        FillDefaultSaveBox(label);

        _savesFolder = SaveGarageFoldersFor(label)?.Saves;
        SaveOpenButton.IsEnabled = _savesFolder != null && Directory.Exists(_savesFolder);
        SaveCopyButton.IsEnabled = !_autoSaveBusy && _savesFolder != null && SaveBackups.HasFiles(_savesFolder);
        UpdateTitleChooser(label, SaveTitleButton);
        if (_savesFolder == null)
        {
            SavePathBox.Text = Path.Combine(AutoSaveDataFolder(label), "<TITLE_ID>", "saves");
            SaveInfoText.Text = Localizer.T(label switch
            {
                AutoSaveDarner => "No save folder yet. Install the Darner runner and run the game once; the folder is created automatically.",
                AutoSaveReVIctory => "No save folder yet. Run ReVIctory once; the folder is created automatically.",
                _ => "No save folder yet. Run a Victory-based runner once; the folder is created automatically."
            });
            SaveInfoText.Visibility = Visibility.Visible;
            return;
        }
        SavePathBox.Text = _savesFolder;
        ShowTitleNote(label, SaveInfoText);
    }

    private void SaveTitle_Click(object sender, RoutedEventArgs e)
    {
        if (ChooseSaveTitle(_saveRunner, SaveRunnerName(_saveRunner)) != null) RefreshSavePage();
    }

    private void SaveRefresh_Click(object sender, RoutedEventArgs e) => RefreshSavePage();

    private void SaveOpen_Click(object sender, RoutedEventArgs e)
    {
        if (_savesFolder != null && Directory.Exists(_savesFolder)) OpenFolder(_savesFolder);
    }

    private void SaveCopy_Click(object sender, RoutedEventArgs e)
    {
        if (PickedRunner(SaveCopyTargetBox) is { } to) _ = CopySavesAsync(_saveRunner, to);
    }

    /// <summary>
    /// Copies the saves one runner uses now (ReVIctory: its active save profile) into the folder another runner loads,
    /// so progress carries over. The target's saves are backed up first (Restore previous saves lists them); the source is
    /// only read.
    /// </summary>
    private async Task CopySavesAsync(string from, string to)
    {
        if (_autoSaveBusy || from == to) return;
        var fromName = SaveRunnerName(from);
        var toName = SaveRunnerName(to);
        if (SaveGarageFoldersFor(from) is not { } source || !SaveBackups.HasFiles(source.Saves))
        {
            LocBox.Show(string.Format(Localizer.T("{0} has no saves to copy yet."), fromName), "Copy saves", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (SaveGarageFoldersFor(to) is not { } target)
        {
            LocBox.Show(string.Format(Localizer.T("Start {0} once first, so its saves folder is created."), toName), "Copy saves", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var profile = to == AutoSaveReVIctory ? ReVIctoryActiveProfile() : "";
        var where = profile.Length > 0 ? string.Format(Localizer.T("the {0} save profile of ReVIctory"), profile) : toName;
        if (LocBox.Show(string.Format(Localizer.T("Copy the saves of {0} into {1}?"), fromName, where) + "\n\n" +
                Localizer.T("The saves there now are backed up first, so you can restore them later.") + "\nUse saves from the same game and compatible build; this does not convert save formats.\n\n" +
                source.Saves + "\n→ " + target.Saves,
                "Copy saves", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        if (RefuseWhileStorageWorkActive("Copying saves")) return;

        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        string? done = null;
        try
        {
            var errors = await Task.Run(() =>
            {
                if (profile.Length > 0)
                {
                    // A named ReVIctory profile is backed up the way ReVIctory does it.
                    SaveLibrary.BackupProfile(target.TitleFolder, profile, DateTimeOffset.Now);
                    SaveLibrary.CopySaves(source.Saves, target.Saves);
                    return new List<string>();
                }
                if (IsRegisteredRunner(to))
                {
                    if (Directory.Exists(target.Saves)) FolderSnapshots.Create(target.Saves, RegisteredBackupRoot(to), "Before copying saves");
                    SaveLibrary.CopySaves(source.Saves, target.Saves);
                    return new List<string>();
                }
                if (SaveBackups.HasFiles(target.Saves)) SaveBackups.Create(target.Saves, DateTime.Now);   // throws, and nothing is copied, when it fails
                SaveLibrary.CopySaves(source.Saves, target.Saves);
                return SaveBackups.Prune(target.Saves);
            });
            // The copied saves are the user's own progress now, not an installed save.
            if (to != AutoSaveReVIctory && _config.AutoSaveInstalled.Remove(to)) _configService.SaveInBackground(_config);
            done = string.Format(Localizer.T("Copied the saves of {0} into {1}. The saves that were there are backed up."), fromName, where);
            Log("[Saves] " + done);
            ShowPruneErrors(errors);
        }
        catch (Exception ex)
        {
            LocBox.Show(Localizer.T("Copying the saves failed:") + " " + ex.Message, "Copy saves", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _autoSaveBusy = false;
            UpdateAutoSaveButtons();
            RebuildAutoSaveList();
            RefreshSavePage();
            if (done != null)
            {
                SaveInfoText.Text = done;
                SaveInfoText.Visibility = Visibility.Visible;
            }
        }
    }

    // ---- Mods card: list with on/off, add, open, clear ----

    private string? _modsFolder;

    /// <summary>One item of a mods folder, or of the mods.disabled folder beside it (turned off).</summary>
    public sealed record ModEntry(string Name, bool IsFolder, bool Enabled);

    /// <summary>Where turned-off mods are kept: mods.disabled beside the mods folder, so the runner does not load them.</summary>
    public static string DisabledModsFolder(string mods) => SafeStorage.Normalize(mods) + ".disabled";

    /// <summary>The top-level items of the mods folder (on) and of mods.disabled (off), by name.</summary>
    public static List<ModEntry> ListMods(string mods)
    {
        var list = new List<ModEntry>();
        foreach (var (folder, enabled) in new[] { (mods, true), (DisabledModsFolder(mods), false) })
        {
            if (!Directory.Exists(folder)) continue;
            try
            {
                foreach (var entry in Directory.EnumerateFileSystemEntries(folder).Take(MaxListedFiles + 1))
                    list.Add(new ModEntry(Path.GetFileName(entry), Directory.Exists(entry), enabled));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* an unreadable folder lists nothing */ }
        }
        return list.OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase).ThenBy(m => !m.Enabled).ToList();
    }

    /// <summary>
    /// Turns a mod on or off by moving it between the mods folder and mods.disabled. Only the item itself is moved (a link
    /// is moved as a link), only inside a known game home, and never over an item of the same name.
    /// </summary>
    public static void SetModEnabled(string mods, string name, bool enabled, IReadOnlyList<string>? homes = null)
    {
        if (SafeStorage.ProblemWithModFolder(mods) is { } overlap) throw new InvalidOperationException(overlap);
        if (name.Length == 0 || name is "." or ".." || name != Path.GetFileName(name))
            throw new InvalidOperationException("Not a mod name: " + name);
        var off = DisabledModsFolder(mods);
        var from = Path.Combine(enabled ? off : mods, name);
        var toFolder = enabled ? mods : off;
        var to = Path.Combine(toFolder, name);
        if (!File.Exists(from) && !Directory.Exists(from)) throw new FileNotFoundException("The mod is no longer there: " + name);
        if (File.Exists(to) || Directory.Exists(to))
            throw new IOException(string.Format(Localizer.T("There is already a mod called {0} in {1}. Remove one of them first."), name, toFolder));
        foreach (var path in new[] { from, to })
            if (SafeStorage.ProblemWithGameDataDelete(path, homes) is { } problem) throw new InvalidOperationException(problem);
        Directory.CreateDirectory(toFolder);
        if (SafeStorage.ProblemWithGameDataDelete(to, homes) is { } linked) throw new InvalidOperationException(linked);
        if (Directory.Exists(from)) Directory.Move(from, to);
        else File.Move(from, to);
    }

    private void ModsRunnerBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_fillingRunnerBox || PickedRunner(ModsRunnerBox) is not { } key || key == _modsRunner) return;
        _modsRunner = key;
        RefreshModsPage();
    }

    // async: a mods folder with many files is listed off the window's thread.
    private void RefreshModsPage() => RunGuarded("Refreshing the Mods page", RefreshModsPageAsync, quiet: true);
    private async Task RefreshModsPageAsync()
    {
        if (ModsPathBox == null) return;
        var generation = ++_modsRefreshGeneration;
        var key = FillRunnerBox(ModsRunnerBox, RunnerHomes, _modsRunner) ?? "";
        _modsRunner = key; // The shown selection and every operation must use the same fallback after a runner is removed.
        RefreshWorldSmithPanel();
        RefreshModCatalog();
        ModsFolderHint.Text = Localizer.T(key switch
        {
            WorldSmithKeyDarner => @"%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here.",
            WorldSmithKeyReVIctory => @"%LOCALAPPDATA%\revictory\mods. The launcher creates it if it is missing. The folder cannot be changed here.",
            _ when IsRegisteredRunner(key) || key.Length == 0 => "",
            _ => @"%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here."
        });
        var folder = key.Length == 0 ? "" : ModsFolderFor(key);
        var targetProblem = folder.Length == 0 ? Localizer.T("No mods folder is configured for this runner.") : SafeStorage.ProblemWithModFolder(folder);
        ModsTargetStatus.Text = key.Length == 0 ? Localizer.T("No runner is available.") : targetProblem ?? "";
        ModsTargetStatus.Visibility = targetProblem == null ? Visibility.Collapsed : Visibility.Visible;
        ModsCard.IsEnabled = targetProblem == null;
        if (!string.Equals(folder, _modsFolder, StringComparison.OrdinalIgnoreCase))
        {
            ModsListBox.Items.Clear();
            ModsRestoreStatusText.Text = ModsImportResultText.Text = "";
        }
        _modsFolder = folder;
        ModsPathBox.Text = folder;
        if (targetProblem != null)
        { ModsOpenButton.IsEnabled = false; ModsInfoText.Text = targetProblem; ModsListBox.Items.Clear(); return; }
        // Looking at the page never creates the folder: a runner that isn't installed must not get a data folder from it.
        // Installing or importing a mod, or turning one on, creates it when needed.
        if (!Directory.Exists(folder) && !Directory.Exists(DisabledModsFolder(folder)))
        {
            ModsOpenButton.IsEnabled = false;
            ModsInfoText.Text = Localizer.T("There's no mods folder yet. It's created when the runner first starts, or when you install or import a mod.");
            ModsListBox.Items.Clear();
            return;
        }
        ModsOpenButton.IsEnabled = Directory.Exists(folder);
        ModsInfoText.Text = Localizer.T("Loading...");
        var mods = await Task.Run(() => ListMods(folder));
        if (generation != _modsRefreshGeneration) return; // a newer target or refresh already owns the list
        ModsListBox.Items.Clear();
        foreach (var mod in mods.Take(MaxListedFiles))
        {
            var box = new CheckBox
            {
                Content = mod.Name + (mod.IsFolder ? "\\" : ""), IsChecked = mod.Enabled, Tag = mod, Margin = new Thickness(2, 3, 2, 3),
                ToolTip = Localizer.T(mod.Enabled ? "On: the runner loads it. Untick to turn it off." : "Off: kept in mods.disabled. Tick to turn it on.")
            };
            box.SetResourceReference(ForegroundProperty, mod.Enabled ? "TextBrush" : "MutedBrush");
            box.Click += ModToggle_Click;
            ModsListBox.Items.Add(box);
        }
        var on = mods.Count(m => m.Enabled);
        var off = mods.Count - on;
        ModsInfoText.Text = mods.Count == 0 ? Localizer.T("No mods are installed.")
            : off == 0 ? string.Format(Localizer.T("Installed in the mods folder: {0}"), on)
            : string.Format(Localizer.T("Mods: {0} on, {1} off."), on, off);
        if (mods.Count > MaxListedFiles) ModsInfoText.Text += " " + string.Format(Localizer.T("The first {0} are listed."), MaxListedFiles);
    }

    private void ModToggle_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not CheckBox { Tag: ModEntry mod } box || _modsFolder == null) return;
        var enable = box.IsChecked == true;
        if (RefuseWhileStorageWorkActive("Turning mods on or off"))
        {
            box.IsChecked = !enable;
            return;
        }
        try
        {
            SetModEnabled(_modsFolder, mod.Name, enable, RegisteredModsHomes(_modsRunner));
            Log($"[Mods] {mod.Name}: {(enable ? "on" : "off")} ({SaveRunnerName(_modsRunner)}).");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            LocBox.Show(Localizer.T("The mod could not be moved:") + " " + ex.Message, "Mods", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        RefreshModsPage();
    }

    private void ModsRefresh_Click(object sender, RoutedEventArgs e) => RefreshModsPage();

    private void ModsOpen_Click(object sender, RoutedEventArgs e)
    {
        if (_modsFolder != null && Directory.Exists(_modsFolder)) OpenFolder(_modsFolder);
    }

    private async void ModsClear_Click(object sender, RoutedEventArgs e)
    {
        var key = _modsRunner;
        if (IsRegisteredRunner(key) && RegisteredFolder(key, false).Length == 0) return;
        if (await ClearModsFolderAsync(ModsFolderFor(key), SaveRunnerName(key), RegisteredModsHomes(key)))
        {
            _config.WorldSmithInstalled.Remove(key);
            _configService.SaveInBackground(_config);
        }
        RefreshModsPage();
    }

    /// <summary>
    /// Deletes every mod of one runner after a confirmation: the mods folder's contents (the folder itself stays) and the
    /// turned-off mods in mods.disabled. Only inside a known game home, never through a link. True when nothing is left.
    /// </summary>
    private async Task<bool> ClearModsFolderAsync(string folder, string runner, IReadOnlyList<string>? homes = null)
    {
        if (SafeStorage.ProblemWithModFolder(folder) is { } overlap)
        { LocBox.Show(this, overlap, "Mods", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }
        var folders = new[] { folder, DisabledModsFolder(folder) }.Where(Directory.Exists).ToList();
        bool anything;
        try { anything = folders.Any(f => Directory.EnumerateFileSystemEntries(f).Any()); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { LocBox.Show(this, Localizer.T("The mods folder cannot be read:") + " " + ex.Message, "Mods", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }
        if (!anything)
        {
            LocBox.Show("The mods folder is already empty.", "Mods", MessageBoxButton.OK, MessageBoxImage.Information);
            return true;
        }
        foreach (var f in folders)
        {
            if (SafeStorage.ProblemWithGameDataDelete(f, homes) is { } problem)
            {
                LocBox.Show("This mods folder cannot be cleared from here: " + problem, "Mods", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
        }
        if (RefuseWhileStorageWorkActive("Clearing mods")) return false;
        if (LocBox.Show(string.Format(Localizer.T("Permanently delete every mod of {0}, the ones turned off too? It cannot be undone."), runner) + "\n\n" + string.Join("\n", folders),
                "Mods", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return false;
        if (RefuseWhileStorageWorkActive("Clearing mods")) return false;
        var errors = new List<string>();
        _modsImportBusy = true;
        try
        {
        await Task.Run(() =>
        {
            if (SafeStorage.ProblemWithModFolder(folder) is { } changed) { errors.Add(changed); return; }
            List<string> entries;
            try { entries = folders.SelectMany(f => Directory.EnumerateFileSystemEntries(f).ToList()).ToList(); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { errors.Add(ex.Message); return; }
            foreach (var entry in entries)
            {
                try { SafeStorage.DeleteGameData(entry, homes); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
                {
                    lock (errors) errors.Add(Path.GetFileName(entry) + ": " + ex.Message);
                }
            }
        });
        }
        finally { _modsImportBusy = false; }
        if (errors.Count > 0)
            LocBox.Show("Some files could not be deleted:\n" + string.Join("\n", errors), "Mods", MessageBoxButton.OK, MessageBoxImage.Error);
        return errors.Count == 0;
    }
}
