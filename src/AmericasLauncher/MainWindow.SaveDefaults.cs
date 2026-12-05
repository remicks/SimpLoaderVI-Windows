// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Saves page: ReVIctory's saves card and the Default save row of every runner card. The default save is the one a
/// runner loads: the user's own saves or a save installed through Auto Save (see <see cref="SaveLibrary"/>).
/// </summary>
public partial class MainWindow
{
    private const string AutoSaveReVIctory = "ReVIctory";

    private static string SaveRunnerName(string label) => Localizer.T(label switch
    {
        AutoSaveDarner => "Darner",
        AutoSaveReVIctory => "ReVIctory",
        _ => "Victory-based runners"
    });

    /// <summary>The save profile ReVIctory starts with: save_profile= in launcher.txt ("" for its own Default saves).</summary>
    private static string ReVIctoryActiveProfile()
    {
        var name = ReadKeyValueFile(ReVIctorySettingsPath(ReVIctorySettings.LauncherFile)).GetValueOrDefault("save_profile", "").Trim();
        return SaveLibrary.IsValidProfileName(name) ? name : "";
    }

    /// <summary>Sets save_profile= in launcher.txt; the rest of the file stays as it is.</summary>
    private static void SetReVIctoryProfile(string profile)
    {
        var path = ReVIctorySettingsPath(ReVIctorySettings.LauncherFile);
        var lines = File.Exists(path) ? File.ReadAllLines(path) : Array.Empty<string>();
        WriteTextAtomic(path, string.Join("\n", SetKeyValues(lines, new[] { ("save_profile", profile, "") })) + "\n");
    }

    private ComboBox DefaultSaveBox(string label) => label switch
    {
        AutoSaveDarner => SaveDefaultBox,
        AutoSaveReVIctory => SaveReviDefaultBox,
        _ => SaveVicDefaultBox
    };

    /// <summary>The save a runner loads now: "" for the user's own saves, else the installed save's (or profile's) name.</summary>
    private string CurrentDefaultSave(string label) =>
        label == AutoSaveReVIctory ? ReVIctoryActiveProfile() : _config.AutoSaveInstalled.GetValueOrDefault(label, "");

    /// <summary>Fills a card's Default save list: own saves, the installed saves and (ReVIctory) its other profiles.</summary>
    private void FillDefaultSaveBox(string label)
    {
        var box = DefaultSaveBox(label);
        var current = CurrentDefaultSave(label);
        var rows = new List<ChoiceRow> { new(Localizer.T(label == AutoSaveReVIctory ? "Default (your own saves)" : "Your own saves"), "") };
        var names = SaveLibrary.List();
        if (label == AutoSaveReVIctory)
        {
            var title = SaveTitleFor(label);
            var profiles = title == null ? new List<string>() : SaveLibrary.Profiles(Path.GetDirectoryName(title.SavesPath)!);
            // A kept save stands for the profile it becomes; profiles made in ReVIctory itself are listed too.
            var fromSaves = names.GroupBy(SaveLibrary.ProfileNameFor, StringComparer.OrdinalIgnoreCase).Select(g => g.Key).ToList();
            foreach (var p in profiles.Union(fromSaves, StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase))
                rows.Add(new ChoiceRow(!profiles.Contains(p, StringComparer.OrdinalIgnoreCase)
                    ? p + "  (" + Localizer.T("installed save") + ")" : p, p));
        }
        else
        {
            foreach (var n in names) rows.Add(new ChoiceRow(n, n));
            if (current.Length > 0 && !names.Contains(current, StringComparer.OrdinalIgnoreCase)) rows.Add(new ChoiceRow(current, current));
        }
        box.ItemsSource = rows;
        box.SelectedItem = rows.FirstOrDefault(r => string.Equals((string)r.Value, current, StringComparison.OrdinalIgnoreCase)) ?? rows[0];
    }

    private void SaveDefaultLoad_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: string label }) _ = LoadDefaultSaveAsync(label);
    }

    /// <summary>Loads the save chosen in a card's Default save list into that runner.</summary>
    private async Task LoadDefaultSaveAsync(string label)
    {
        if (_autoSaveBusy) return;
        if (DefaultSaveBox(label).SelectedItem is not ChoiceRow { Value: string picked }) return;
        var runner = SaveRunnerName(label);
        if (string.Equals(picked, CurrentDefaultSave(label), StringComparison.OrdinalIgnoreCase))
        {
            LocBox.Show(string.Format(Localizer.T("{0} already loads this save."), runner), "Default save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var title = SaveTitleFor(label);
        if (title == null)
        {
            LocBox.Show(string.Format(Localizer.T("Start {0} once first, so its saves folder is created."), runner), "Default save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (RefuseWhileStorageWorkActive("Loading a save")) return;
        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        try
        {
            if (label == AutoSaveReVIctory) await LoadReVIctoryDefaultAsync(title, picked);
            else await LoadRunnerDefaultAsync(label, title, picked);
        }
        catch (Exception ex)
        {
            LocBox.Show(Localizer.T("Loading the save failed:") + " " + ex.Message, "Default save", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _autoSaveBusy = false;
            UpdateAutoSaveButtons();
            RebuildAutoSaveList();
            RefreshSavePage();
            RefreshVictorySavePage();
        }
    }

    /// <summary>Darner and the Victory-based runners: puts an installed save, or the user's own saves, into the saves folder.</summary>
    private async Task LoadRunnerDefaultAsync(string label, SaveBackups.SaveTitle title, string picked)
    {
        var runner = SaveRunnerName(label);
        var saves = title.SavesPath;
        if (picked.Length == 0)
        {
            var own = SaveLibrary.OwnSavesFor(saves);
            if (!Directory.Exists(own))
            {
                LocBox.Show(Localizer.T("No copy of your own saves was kept, so there is nothing to bring back. Restore previous saves lists every backup."),
                    "Default save", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (LocBox.Show(string.Format(Localizer.T("Bring your own saves back into {0}?"), runner) + "\n\n" +
                    Localizer.T("The saves there now are backed up first, so you can restore them later."),
                    "Default save", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            var errors = await Task.Run(() =>
            {
                SaveBackups.Restore(own, saves, DateTime.Now);
                return SaveBackups.Prune(saves);
            });
            _config.AutoSaveInstalled.Remove(label);
            _configService.Save(_config);
            AutoSaveInfoText.Text = string.Format(Localizer.T("{0} loads your own saves again."), runner);
            ShowPruneErrors(errors);
            return;
        }

        var zip = SaveLibrary.ZipFor(picked);
        if (!File.Exists(zip))
        {
            LocBox.Show(Localizer.T("This save is no longer kept. Install it again from the Auto Save list."), "Default save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (LocBox.Show(string.Format(Localizer.T("Load \"{0}\" into {1}?"), picked, runner) + "\n\n" +
                Localizer.T("Your own saves are kept, so you can bring them back here. The saves there now are backed up first."),
                "Default save", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        ShowPruneErrors(await Task.Run(() => LoadZipIntoSaves(label, saves, zip)));
        _config.AutoSaveInstalled[label] = picked;
        _configService.Save(_config);
        AutoSaveInfoText.Text = string.Format(Localizer.T("{0} now loads {1}."), runner, picked);
    }

    /// <summary>
    /// Puts a save zip into a runner's saves folder: the user's own saves are kept as saves.own first (when they are
    /// what is loaded now), then the current saves are backed up, then the zip's saves are swapped in. Returns prune errors.
    /// </summary>
    private List<string> LoadZipIntoSaves(string label, string saves, string zip)
    {
        if (!_config.AutoSaveInstalled.ContainsKey(label)) SaveLibrary.KeepOwnSaves(saves);
        SaveBackups.Create(saves, DateTime.Now);   // throws, and nothing is installed, when the backup fails
        ReplaceSavesFolder(zip, saves);
        return SaveBackups.Prune(saves);
    }

    /// <summary>ReVIctory: makes the chosen profile the one it starts with, creating it from an installed save if needed.</summary>
    private async Task LoadReVIctoryDefaultAsync(SaveBackups.SaveTitle title, string profile)
    {
        if (profile.Length > 0)
        {
            var titleFolder = Path.GetDirectoryName(title.SavesPath)!;
            if (!SaveLibrary.Profiles(titleFolder).Contains(profile, StringComparer.OrdinalIgnoreCase))
            {
                var save = SaveLibrary.List().FirstOrDefault(n => string.Equals(SaveLibrary.ProfileNameFor(n), profile, StringComparison.OrdinalIgnoreCase));
                if (save == null) return;
                await Task.Run(() => InstallReVIctoryProfile(titleFolder, profile, SaveLibrary.ZipFor(save)));
            }
        }
        SetReVIctoryProfile(profile);
        if (profile.Length == 0) _config.AutoSaveInstalled.Remove(AutoSaveReVIctory);
        else if (SaveLibrary.List().FirstOrDefault(n => string.Equals(SaveLibrary.ProfileNameFor(n), profile, StringComparison.OrdinalIgnoreCase)) is { } name)
            _config.AutoSaveInstalled[AutoSaveReVIctory] = name;
        else _config.AutoSaveInstalled.Remove(AutoSaveReVIctory);
        _configService.Save(_config);
        AutoSaveInfoText.Text = string.Format(Localizer.T("ReVIctory starts with the {0} save profile next time. If its window is open, close it first."),
            profile.Length == 0 ? "Default" : profile);
    }

    /// <summary>Puts a save zip into a ReVIctory profile folder; an existing profile is backed up the way ReVIctory does first.</summary>
    private static void InstallReVIctoryProfile(string titleFolder, string profile, string zip)
    {
        var target = SaveLibrary.ProfileSaves(titleFolder, profile);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        if (Directory.Exists(target)) SaveLibrary.BackupProfile(titleFolder, profile, DateTimeOffset.Now);
        ReplaceSavesFolder(zip, target);
    }

    private static void ShowPruneErrors(List<string> errors)
    {
        if (errors.Count > 0)
            LocBox.Show("Some old backups could not be removed:\n" + string.Join("\n", errors), "Auto Save", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    // ---- ReVIctory saves card ----

    private string? _reviSavesFolder;

    private void RefreshReVIctorySaveCard()
    {
        if (SaveReviPathBox == null) return;
        var title = SaveTitleFor(AutoSaveReVIctory);
        UpdateTitleChooser(AutoSaveReVIctory, SaveReviTitleButton);
        FillDefaultSaveBox(AutoSaveReVIctory);
        _reviSavesFolder = title == null ? null : SaveLibrary.ProfileSaves(Path.GetDirectoryName(title.SavesPath)!, ReVIctoryActiveProfile());
        SaveReviOpenButton.IsEnabled = _reviSavesFolder != null && Directory.Exists(_reviSavesFolder);
        if (title == null)
        {
            SaveReviPathBox.Text = Path.Combine(ReVIctoryHome(), "data", "<TITLE_ID>", "saves");
            SaveReviInfoText.Text = Localizer.T("No save folder yet. Run ReVIctory once; the folder is created automatically.");
            SaveReviInfoText.Visibility = Visibility.Visible;
            return;
        }
        SaveReviPathBox.Text = _reviSavesFolder;
        ShowTitleNote(AutoSaveReVIctory, SaveReviInfoText);
    }

    private void SaveReviTitle_Click(object sender, RoutedEventArgs e)
    {
        if (ChooseSaveTitle(AutoSaveReVIctory, "ReVIctory") != null) RefreshReVIctorySaveCard();
    }

    private void SaveReviRefresh_Click(object sender, RoutedEventArgs e) => RefreshReVIctorySaveCard();

    private void SaveReviOpen_Click(object sender, RoutedEventArgs e)
    {
        if (_reviSavesFolder != null && Directory.Exists(_reviSavesFolder)) OpenFolder(_reviSavesFolder);
    }
}
