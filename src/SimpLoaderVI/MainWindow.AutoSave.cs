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
            ItemsSource = rows, Background = Hex("#131823"), Foreground = Hex("#F8FAFC"), BorderBrush = Hex("#2E3A52"),
            FontSize = 13, Height = listHeight, SelectedIndex = Math.Max(0, selected)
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
            List<(string Name, string Url)> list;
            try { list = ParseAutoSaveIndex(await DownloadService.GetApiTextAsync(AutoSaveIndexUrl, refresh: force)); }
            catch (Exception ex) when (ex is not OperationCanceledException) { list = await AutoSaveListFromApiAsync(); }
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

    private async void AutoSaveInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_autoSaveBusy) return;
        if (RefuseWhileStorageWorkActive("Installing a save")) return;
        if (AutoSaveListBox.SelectedItem is not AutoSaveItem save)
        {
            LocBox.Show("Choose a save in the list first.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        // Busy from here on, so the choices, backup and install cannot overlap another save operation.
        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        var zipPath = Path.Combine(Path.GetTempPath(), ProductInfo.Name + "-save-" + Guid.NewGuid().ToString("N") + ".zip");
        var done = new List<string>();
        try
        {
            // 1) Which runner(s) to install the save into.
            var darnerBox = new CheckBox { Content = "Darner", IsChecked = _saveRunner == AutoSaveDarner, Margin = new Thickness(0, 0, 0, 8), FontSize = 13 };
            var victoryBox = new CheckBox { Content = "VIctory based runners", IsChecked = _saveRunner == AutoSaveVictory, Margin = new Thickness(0, 0, 0, 8), FontSize = 13 };
            var reviBox = new CheckBox { Content = "ReVIctory", IsChecked = _saveRunner == AutoSaveReVIctory, Margin = new Thickness(0, 0, 0, 8), FontSize = 13, ToolTip = Localizer.T("Becomes a save profile of its own in ReVIctory, used at its next start. ReVIctory's own saves stay as they are.") };
            var registered = RunnerHomes.Where(IsRegisteredRunner).Distinct().Select(key => (Key: key, Folder: RegisteredFolder(key, true)))
                .Where(x => Directory.Exists(x.Folder)).ToList();
            var registeredBoxes = registered.Select(x => new CheckBox { Content = new TextBlock { Text = SaveRunnerName(x.Key) + "\n" + x.Folder, TextWrapping = TextWrapping.Wrap },
                ToolTip = x.Folder, IsChecked = x.Key == _saveRunner, Margin = new Thickness(0, 0, 0, 10) }).ToList();
            var ok = new Button { Content = "Install", Style = (Style)FindResource("PrimaryActionButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
            var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
            var win = NewDialog("Install save", 640, 540);
            var picked = false;
            ok.Click += (_, _) =>
            {
                if (darnerBox.IsChecked != true && victoryBox.IsChecked != true && reviBox.IsChecked != true && !registeredBoxes.Any(x => x.IsChecked == true))
                {
                    LocBox.Show(win, "Choose at least one runner.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                picked = true;
                win.Close();
            };
            var destinationControls = new List<UIElement>
            {
                Txt("Install \"" + save.Name + "\" into:", 14, "#F8FAFC"),
                darnerBox,
                victoryBox,
                reviBox,
                Txt("Registered destinations use only their chosen saves folder. Choose only runners whose save format you know is compatible; this does not convert saves or copy a separate storage folder.", 12)
            };
            destinationControls.AddRange(registeredBoxes);
            destinationControls.Add(Txt("Your current saves are backed up first, so you can restore them later.", 12));
            win.Content = DialogLayout(destinationControls.ToArray(), ok, cancel);
            win.ShowDialog();
            if (!picked) return;

            var labels = new List<string>();
            if (darnerBox.IsChecked == true) labels.Add(AutoSaveDarner);
            if (victoryBox.IsChecked == true) labels.Add(AutoSaveVictory);
            if (reviBox.IsChecked == true) labels.Add(AutoSaveReVIctory);
            for (var index = 0; index < registered.Count; index++)
                if (registeredBoxes[index].IsChecked == true) labels.Add(registered[index].Key);

            // 2) Which title folder of each runner. A runner with several asks; one without any is skipped.
            var targets = new List<(string Label, string Saves)>();
            var missing = new List<string>();
            foreach (var label in labels)
            {
                if (IsRegisteredRunner(label))
                {
                    var folder = RegisteredFolder(label, true);
                    if (!Directory.Exists(folder)) throw new IOException("A registered saves destination is no longer available. Choose it again in Add runners.");
                    targets.Add((label, folder));
                    continue;
                }
                var titles = SaveBackups.FindTitles(AutoSaveDataFolder(label));
                if (titles.Count == 0) { missing.Add(label); continue; }
                var title = ChooseSaveTitle(label, SaveRunnerName(label));
                if (title == null) return;   // cancelled: nothing is installed anywhere
                targets.Add((label, title.SavesPath));
            }
            if (missing.Count > 0)
            {
                LocBox.Show("Start " + string.Join(" and ", missing.Select(SaveRunnerName)) + " once first, so its saves folder (data\\<TITLE_ID>\\saves) is created. Nothing was installed there.",
                    "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
                if (targets.Count == 0) return;
            }
            // The dialogs were open a while: something else may have started meanwhile.
            if (RefuseWhileStorageWorkActiveExceptAutoSave("Installing a save")) return;
            RegisteredSaveInstall.ValidateDistinctDestinations(targets.Select(target => target.Saves));

            // 3) Download the zip, back up each current saves folder, then put the zip's saves folder in its place.
            AutoSaveInfoText.Text = "Installing " + save.Name + "...";
            await DownloadAsync(save.Url, zipPath, 512L * 1024 * 1024, s => AutoSaveInfoText.Text = Localizer.T("Downloading") + " " + save.Name + "... " + s);
            // Kept, so it can be chosen as a default save later without a download.
            try { SaveLibrary.Keep(zipPath, save.Name); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Log("Could not keep the save " + save.Name + ": " + ex.Message); }
            var pruneErrors = new List<string>();
            foreach (var (label, saves) in targets)
            {
                if (IsRegisteredRunner(label))
                {
                    await LoadRegisteredArchiveAsync(label, saves, zipPath);
                }
                else if (label == AutoSaveReVIctory)
                {
                    // A profile of its own; one of that name is replaced only after asking (it is backed up first).
                    var titleFolder = Path.GetDirectoryName(saves)!;
                    var profile = SaveLibrary.ProfileNameFor(save.Name);
                    if (SaveBackups.HasFiles(SaveLibrary.ProfileSaves(titleFolder, profile)))
                    {
                        var answer = LocBox.Show(string.Format(Localizer.T("ReVIctory already has a save profile named {0}. Replace it with this save? It is backed up first. No uses it as it is."), profile),
                            "Auto Save", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                        if (answer == MessageBoxResult.Cancel) continue;
                        if (answer == MessageBoxResult.Yes) await Task.Run(() => InstallReVIctoryProfile(titleFolder, profile, zipPath));
                    }
                    else await Task.Run(() => InstallReVIctoryProfile(titleFolder, profile, zipPath));
                    SetReVIctoryProfile(profile);
                }
                else
                {
                    var errors = await Task.Run(() => LoadZipIntoSaves(label, saves, zipPath));
                    pruneErrors.AddRange(errors);
                }
                _config.AutoSaveInstalled[label] = save.Name;
                done.Add(label);
            }
            AutoSaveInfoText.Text = "Backed up your saves, then installed " + save.Name + " into " + string.Join(", ", done.Select(SaveRunnerName)) + ".";
            if (pruneErrors.Count > 0)
                LocBox.Show("Some old backups could not be removed:\n" + string.Join("\n", pruneErrors), "Auto Save", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            LocBox.Show("Install failed: " + ex.Message, "Auto Save", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            try { File.Delete(zipPath); } catch { /* the temp file is removed by Windows later */ }
            if (done.Count > 0) _configService.SaveInBackground(_config);
            _autoSaveBusy = false;
            UpdateAutoSaveButtons();
            RebuildAutoSaveList();
            RefreshSavePage();
        }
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
