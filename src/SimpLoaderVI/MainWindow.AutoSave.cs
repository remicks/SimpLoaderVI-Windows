// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.IO.Compression;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

/// <summary>
/// Auto Save: the save zips of the saves folder in the GitHub repository. Install puts a chosen save into the saves
/// folder of Darner and/or the Victory based runners (data\TITLE_ID\saves). Every Install first copies the current saves
/// to a timestamped backup beside them (the newest <see cref="SaveBackups.DefaultKeep"/> are kept). Restore previous saves
/// lists the backups of every title and copies the chosen one back, after backing up the current saves too.
/// When a runner has more than one title folder, the user chooses which one to use.
/// </summary>
public partial class MainWindow
{
    private const string AutoSaveListUrl = "https://api.github.com/repos/isaac-btw/AmericasLauncher/contents/saves";
    // A plain list of the zip names. It's read from raw.githubusercontent.com, which has no hourly limit like the API;
    // the API listing is only the fallback when the index is missing.
    private const string AutoSaveIndexUrl = "https://raw.githubusercontent.com/isaac-btw/AmericasLauncher/main/saves/index.json";

    /// <summary>The saves named by saves/index.json (a JSON array of zip file names). Names with a path, or not ending .zip, are skipped.</summary>
    public static List<(string Name, string Url)> ParseAutoSaveIndex(string json)
    {
        var list = new List<(string Name, string Url)>();
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != System.Text.Json.JsonValueKind.Array) throw new InvalidDataException("The saves list is not a list.");
        foreach (var entry in doc.RootElement.EnumerateArray())
        {
            if (entry.ValueKind != System.Text.Json.JsonValueKind.String) continue;
            var file = entry.GetString() ?? "";
            if (file.Contains('/') || file.Contains('\\') || !file.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
            var url = AutoSaveDownloadUrl("saves/" + file);
            if (url.Length > 0) list.Add((Path.GetFileNameWithoutExtension(file), url));
        }
        return list;
    }
    private const string AutoSaveRawRoot = "https://raw.githubusercontent.com/isaac-btw/AmericasLauncher/main/";
    private const string AutoSaveDarner = "Darner";

    /// <summary>
    /// The download address of a file of the saves folder, built from its repository path with every part escaped.
    /// GitHub's own download_url leaves a % unescaped, so a save named "%20 Story" would be asked for as " Story" (404).
    /// Empty for a path outside saves/ or one with empty, . or .. parts.
    /// </summary>
    public static string AutoSaveDownloadUrl(string repoPath)
    {
        var parts = repoPath.Split('/');
        if (parts.Length < 2 || parts[0] != "saves" || parts.Any(p => p.Length == 0 || p is "." or "..")) return "";
        return AutoSaveRawRoot + string.Join('/', parts.Select(Uri.EscapeDataString));
    }
    private const string AutoSaveVictory = "VIctory";

    /// <summary>One row of the list: the save, and the runners it is installed in.</summary>
    public sealed record AutoSaveItem(string Name, string Url, string InstalledOn);

    private bool _autoSaveBusy;
    private List<(string Name, string Url)> _autoSaveSaves = new();

    /// <summary>The data folder of a runner, which holds one data\TITLE_ID\saves folder per title.</summary>
    private static string AutoSaveDataFolder(string label) =>
        label switch
        {
            AutoSaveDarner => DarnerDataFolder(),
            AutoSaveReVIctory => Path.Combine(ReVIctoryHome(), "data"),
            AutoSaveVictory => Path.Combine(VictoryBasedHome(), "data"),
            _ => throw new InvalidOperationException("This runner requires an explicit data provider.")
        };

    /// <summary>The title a runner uses now: the one the user chose, else the most recently written one, else null.</summary>
    private SaveBackups.SaveTitle? SaveTitleFor(string label)
    {
        if (IsRegisteredRunner(label))
        {
            var folder = RegisteredFolder(label, true);
            return Directory.Exists(folder) ? new SaveBackups.SaveTitle(SaveRunnerName(label), folder, Directory.GetLastWriteTimeUtc(folder)) : null;
        }
        return SaveBackups.ChooseDefault(SaveBackups.FindTitles(AutoSaveDataFolder(label)), _config.SaveTitle.GetValueOrDefault(label));
    }

    /// <summary>
    /// Lets the user choose a runner's title folder (the one in use is selected) and remembers it. With a single title it
    /// is returned without asking. Null when there is none or the user cancelled.
    /// </summary>
    private SaveBackups.SaveTitle? ChooseSaveTitle(string label, string runnerName)
    {
        if (IsRegisteredRunner(label)) return SaveTitleFor(label);
        var titles = SaveBackups.FindTitles(AutoSaveDataFolder(label));
        if (titles.Count == 0) return null;
        if (titles.Count == 1) return titles[0];
        var current = SaveTitleFor(label);
        var rows = titles.Select(t => new ChoiceRow(t.TitleId + "    " + Localizer.T("last changed") + " " +
            t.LastWriteUtc.ToLocalTime().ToString("g", System.Globalization.CultureInfo.CurrentCulture), t)).ToList();
        var picked = PickFromList("Choose title", "Several title folders were found for " + runnerName + ". Choose the one whose saves you want to use:",
            rows, rows.FindIndex(r => Equals(r.Value, current)), "Use this title", 300);
        if (picked?.Value is not SaveBackups.SaveTitle title) return null;
        _config.SaveTitle[label] = title.TitleId;
        _configService.SaveInBackground(_config);
        return title;
    }

    /// <summary>Shows the Choose title button only when a runner has more than one title folder.</summary>
    private static void UpdateTitleChooserFor(int titleCount, Button button) =>
        button.Visibility = titleCount > 1 ? Visibility.Visible : Visibility.Collapsed;

    private void UpdateTitleChooser(string label, Button button) =>
        UpdateTitleChooserFor(SaveBackups.FindTitles(AutoSaveDataFolder(label)).Count, button);

    /// <summary>Under a saves folder: which title is in use when there are several, otherwise nothing.</summary>
    private void ShowTitleNote(string label, TextBlock note)
    {
        var count = SaveBackups.FindTitles(AutoSaveDataFolder(label)).Count;
        if (count < 2) { note.Visibility = Visibility.Collapsed; return; }
        note.Text = $"{count} title folders were found. Using {SaveTitleFor(label)?.TitleId}. Press Choose title to use another.";
        note.Visibility = Visibility.Visible;
    }

    /// <summary>One row of a pick-one dialog: the text shown and the item it stands for.</summary>
    private sealed record ChoiceRow(string Text, object Value)
    {
        public override string ToString() => Text;
    }

    /// <summary>A dialog with a message and a list; returns the chosen row, or null when cancelled.</summary>
    private ChoiceRow? PickFromList(string title, string message, List<ChoiceRow> rows, int selected, string okText, double listHeight) =>
        PickFromList(title, message, rows, selected, okText, listHeight, null, out _);

    /// <summary>The list dialog with an optional second action (<paramref name="altText"/>); <paramref name="alt"/> says which was used.</summary>
    private ChoiceRow? PickFromList(string title, string message, List<ChoiceRow> rows, int selected, string okText, double listHeight,
        string? altText, out bool alt)
    {
        var usedAlt = false;
        var list = new ListBox
        {
            ItemsSource = rows, FontSize = 13, Height = listHeight, SelectedIndex = Math.Max(0, selected)
        };
        ChoiceRow? picked = null;
        var win = NewDialog(title, 620, listHeight + (altText != null ? 250 : 200));
        var ok = new Button { Content = okText, Style = (Style)FindResource("PrimaryActionButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        void Accept() { picked = list.SelectedItem as ChoiceRow; if (picked != null) win.Close(); }
        ok.Click += (_, _) => Accept();
        list.MouseDoubleClick += (_, _) => Accept();
        win.Loaded += (_, _) => (list.ItemContainerGenerator.ContainerFromIndex(list.SelectedIndex) as ListBoxItem ?? (UIElement)list).Focus();
        var content = new List<UIElement> { Txt(message, 14, "#F8FAFC"), list };
        if (altText != null)
        {
            var other = new Button { Content = altText, Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8),
                HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 10, 0, 0) };
            other.Click += (_, _) => { usedAlt = true; Accept(); if (picked == null) usedAlt = false; };
            content.Add(other);
        }
        win.Content = DialogLayout(content.ToArray(), ok, cancel);
        win.ShowDialog();
        alt = usedAlt && picked != null;
        return picked;
    }

    /// <summary>Every backup of every title of both runners, newest first.</summary>
    private List<(string Label, SaveBackups.SaveTitle Title, SaveBackups.SaveBackup Backup)> AllSaveBackups()
    {
        var normal =
        new[] { AutoSaveDarner, AutoSaveVictory, AutoSaveReVIctory }
            .SelectMany(label => SaveBackups.FindTitles(AutoSaveDataFolder(label)).Select(t => (Label: label, Title: t)))
            .SelectMany(x => SaveBackups.List(x.Title.SavesPath).Select(b => (x.Label, x.Title, Backup: b)))
            .OrderByDescending(x => x.Backup.CreatedLocal)
            .ToList();
        normal.AddRange(SaveLibrary.ProfileBackups(AutoSaveDataFolder(AutoSaveReVIctory)).Select(x => (AutoSaveReVIctory, x.Title, x.Backup)));
        return normal.OrderByDescending(x => x.Backup.CreatedLocal).ToList();
    }

    /// <summary>True when any runner has a backup, so Restore previous saves has something to bring back.</summary>
    private bool AutoSaveHasBackup() =>
        new[] { AutoSaveDarner, AutoSaveVictory, AutoSaveReVIctory }
            .SelectMany(label => SaveBackups.FindTitles(AutoSaveDataFolder(label)))
            .Any(t => SaveBackups.List(t.SavesPath).Count > 0)   // stops at the first title with a backup
        || SaveLibrary.ProfileBackups(AutoSaveDataFolder(AutoSaveReVIctory)).Any();

    /// <summary>Like RefuseWhileStorageWorkActive, for a check made while this Auto Save job already holds its own busy flag.</summary>
    private bool RefuseWhileStorageWorkActiveExceptAutoSave(string action)
    {
        var was = _autoSaveBusy;
        _autoSaveBusy = false;
        try { return RefuseWhileStorageWorkActive(action); }
        finally { _autoSaveBusy = was; }
    }

    /// <summary>Install is off while busy; Restore is off while busy or until a backup exists.</summary>
    private void UpdateAutoSaveButtons()
    {
        if (AutoSaveInstallButton == null) return;
        AutoSaveInstallButton.IsEnabled = false; AutoSaveInstallButton.Visibility = Visibility.Collapsed;
        AutoSaveReSaveButton.IsEnabled = !_autoSaveBusy && AutoSaveHasBackup();
    }

    /// <summary>Loads the list of save zips from the GitHub saves folder.</summary>
    private DateTime _autoSaveListAt = DateTime.MinValue;

    private Task RefreshAutoSaveListAsync(bool force = false)
    {
        if (AutoSaveListBox == null) return Task.CompletedTask;
        _autoSaveSaves = new();
        AutoSaveInfoText.Text = "Import local saves or restore an existing backup.";
        RebuildAutoSaveList();
        return Task.CompletedTask;
    }

    private static async Task<List<(string Name, string Url)>> AutoSaveListFromApiAsync()
    {
        {
            using var doc = System.Text.Json.JsonDocument.Parse(await DownloadService.GetApiTextAsync(AutoSaveListUrl));
            var list = new List<(string Name, string Url)>();
            foreach (var entry in doc.RootElement.EnumerateArray())
            {
                var file = JsonText(entry, "name");
                var url = AutoSaveDownloadUrl(JsonText(entry, "path"));
                if (JsonText(entry, "type") != "file" || url.Length == 0 || !file.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
                list.Add((Path.GetFileNameWithoutExtension(file), url));
            }
            return list;
        }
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
            if (installed.TryGetValue(AutoSaveReVIctory, out var r) && r == save.Name) runners.Add(AutoSaveReVIctory);
            runners.AddRange(RunnerHomes.Where(IsRegisteredRunner).Where(key => installed.GetValueOrDefault(key) == save.Name));
            return new AutoSaveItem(save.Name, save.Url, runners.Count == 0 ? "" : "   " + Localizer.T("Installed:") + " " + string.Join(", ", runners.Select(SaveRunnerName)));
        }).ToList();
    }

    private void AutoSaveInstall_Click(object sender, RoutedEventArgs e)
    {
        AutoSaveInfoText.Text = DownloadService.ImportOnlyMessage;
    }

    private async void AutoSaveReSave_Click(object sender, RoutedEventArgs e)
    {
        if (_autoSaveBusy) return;
        if (RefuseWhileStorageWorkActive("Restoring previous saves")) return;
        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        try
        {
            // 1) Every backup of every title, with its size, newest first. Measuring can take a moment on big saves.
            AutoSaveInfoText.Text = "Looking for backups...";
            var found = await Task.Run(() => AllSaveBackups().Select(b => (Item: b, Size: SaveBackups.Measure(b.Backup.Path))).ToList());
            AutoSaveInfoText.Text = "";
            if (found.Count == 0)
            {
                LocBox.Show("There is no backup to bring back yet. A backup is made each time you press Install.",
                    "Restore previous saves", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var severalTitles = found.Select(f => (f.Item.Label, f.Item.Title.TitleId)).Distinct().Count() > found.Select(f => f.Item.Label).Distinct().Count();
            var rows = found.Select(f =>
            {
                var b = f.Item.Backup;
                var when = b.CreatedLocal.ToString("g", System.Globalization.CultureInfo.CurrentCulture);
                var kind = b.IsOriginal ? "  (" + Localizer.T("original backup") + ")" : b.IsPinned ? "  (" + Localizer.T("kept") + ")" : "";
                var title = severalTitles ? "  ·  " + f.Item.Title.TitleId : "";
                var text = f.Item.Label + title + "  ·  " + when + kind + "  ·  " + Localizer.T($"{f.Size.Files} files") + ", " + RunnerService.FormatBytes(f.Size.Bytes);
                return new ChoiceRow(text, f.Item);
            }).ToList();

            // 2) The user picks one and confirms.
            var picked = PickFromList("Restore previous saves",
                "Choose the backup to bring back. Your current saves are backed up first, so you can undo this. Keep or stop keeping marks a backup so it is never removed automatically.",
                rows, 0, "Restore", 320, "Keep or stop keeping", out var togglePin);
            if (picked?.Value is not ValueTuple<string, SaveBackups.SaveTitle, SaveBackups.SaveBackup> choice) return;
            var (label, saveTitle, backup) = choice;
            if (togglePin)
            {
                if (backup.ProfileTitle != null) { LocBox.Show(this, "ReVIctory profile backups are retained separately and are not removed by the rotating backup limits.", "Restore previous saves", MessageBoxButton.OK, MessageBoxImage.Information); return; }
                if (backup.IsOriginal)
                {
                    LocBox.Show("The original backup is always kept.", "Restore previous saves", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                await Task.Run(() => SaveBackups.SetPinned(backup, !backup.IsPinned));
                AutoSaveInfoText.Text = backup.IsPinned
                    ? Localizer.T("That backup is no longer kept: it is removed when it gets old, like the others.")
                    : Localizer.T("That backup is kept: it is never removed automatically.");
                return;
            }
            if (LocBox.Show("Replace the current " + label + " saves with the backup from " +
                    backup.CreatedLocal.ToString("g", System.Globalization.CultureInfo.CurrentCulture) + "?\n\n" + saveTitle.SavesPath,
                    "Restore previous saves", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;
            if (RefuseWhileStorageWorkActiveExceptAutoSave("Restoring previous saves")) return;

            // 3) Copy it into place (the backup stays), then drop backups beyond the newest few, never the one just used.
            var pruneErrors = await Task.Run(() =>
            {
                if (backup.ProfileTitle != null && backup.ProfileName != null)
                {
                    SaveLibrary.BackupProfile(backup.ProfileTitle, backup.ProfileName, DateTimeOffset.Now);
                    SaveLibrary.CopySaves(backup.Path, saveTitle.SavesPath);
                    return new List<string>();
                }
                SaveBackups.Restore(backup.Path, saveTitle.SavesPath, DateTime.Now);
                return SaveBackups.Prune(saveTitle.SavesPath, keepAlso: backup.Path);
            });
            _config.AutoSaveInstalled.Remove(label);
            _configService.SaveInBackground(_config);
            AutoSaveInfoText.Text = "Previous saves restored: " + label + ".";
            if (pruneErrors.Count > 0)
                LocBox.Show("Some old backups could not be removed:\n" + string.Join("\n", pruneErrors), "Restore previous saves", MessageBoxButton.OK, MessageBoxImage.Warning);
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
            RefreshSavePage();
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
