// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;
namespace SimpLoaderVI;
public partial class MainWindow
{
    private GameLibraryStore? _gameLibrary;
    private sealed record RunnerRow(string Key, string Name, string Glyph) { public override string ToString() => Name; }
    private void RefreshGameLibrary()
    {
        if (_profiles == null || _config == null) return;
        _gameLibrary ??= new();
        var selected = (GameProfilesBox.SelectedItem as GameSetup)?.Id;
        GameProfilesBox.ItemsSource = _gameLibrary.Data.Profiles;
        GameProfilesBox.SelectedItem = _gameLibrary.Data.Profiles.FirstOrDefault(p => p.Id == selected) ?? _gameLibrary.Data.Profiles.FirstOrDefault();
        GameLibraryStatus.Text = _gameLibrary.Problem ?? (_gameLibrary.Data.Profiles.Count == 0 ? "Save the current game setup to keep separate paths and launch options for each game." : "Profiles apply game paths/options or selected runner settings. Saves and mods stay where they are.");
    }
    private void LibrarySelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (UseProfileButton == null) return;
        UseProfileButton.IsEnabled = DeleteProfileButton.IsEnabled = GameProfilesBox.SelectedItem != null;
        PlayProfileButton.IsEnabled = GameProfilesBox.SelectedItem is GameSetup { Standalone: null };
    }
    private void LibraryProblem(Exception ex) => LocBox.Show(this, ex.Message, "Game profiles", MessageBoxButton.OK, MessageBoxImage.Warning);
    private void PersistGameLibrary(GameLibrary next)
    {
        if (!_gameLibrary!.Save(next)) throw new IOException(_gameLibrary.Problem ?? _gameLibrary.LastSaveError ?? "Game library could not be saved.");
        RefreshGameLibrary();
    }
    private void SaveGameProfile_Click(object sender, RoutedEventArgs e)
    {
        if (RefuseWhileStorageWorkActive("Game profiles")) return;
        RefreshGameLibrary();
        if (_launchOptionsRunner != null && !SaveLaunchOptions()) return;
        var name = new TextBox { MaxLength = 80, Text = "My game", MinWidth = 240, Tag = "UserContent" };
        var choices = LaunchTargets().Where(c => !c.Id.StartsWith("tool:") && _profiles.Any(p => p.Id == c.Id && !IsNvidiaProfile(p))).Select(c => new RunnerRow(c.Id, c.Name, RunnerIcons.Resolve(_config, "runner:" + c.Id).Glyph)).ToList();
        var runner = new ComboBox { ItemsSource = choices, SelectedItem = choices.FirstOrDefault(c => c.Key == _config.OneClickRunnerId) ?? choices.FirstOrDefault(c => c.Key == _config.SelectedRunnerId) ?? choices.FirstOrDefault(), Tag = "UserContent" };
        System.Windows.Automation.AutomationProperties.SetName(name, "Profile name");
        System.Windows.Automation.AutomationProperties.SetName(runner, Localizer.T("Runner"));
        var win = NewDialog("Save current setup", 620, 420);
        var save = new Button { Content = "Save profile", Style = (Style)FindResource("PrimaryActionButton") };
        var cancel = new Button { Content = "Cancel", IsCancel = true, Style = (Style)FindResource("SecondaryButton") };
        save.Click += (_, _) =>
        {
            if (runner.SelectedItem is not RunnerRow selected) return;
            try
            {
                var p = new GameSetup { Name = name.Text.Trim(), RunnerId = selected.Key, GameFolder = _config.GameFolder, GameExe = _config.GameExe,
                    SaveTitles = new(_config.SaveTitle), Options = JsonSerializer.Deserialize<RunnerLaunchOptions>(JsonSerializer.Serialize(_launchStore.Get(selected.Key) ?? new()))! };
                p.Options.Presets.Clear();
                if (GameLibraryStore.ApplyProblem(p, choices.Select(c => c.Key)) is { } problem) throw new IOException(problem);
                var next = _gameLibrary!.Copy(); var old = next.Profiles.FirstOrDefault(x => string.Equals(x.Name, p.Name, StringComparison.OrdinalIgnoreCase));
                if (old != null)
                {
                    if (LocBox.Show(this, "Replace this named profile? Game files and saves are kept.", "Game profiles", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
                    p.Id = old.Id; next.Profiles.Remove(old);
                }
                next.Profiles.Add(p); PersistGameLibrary(next); win.Close(); GameProfilesBox.SelectedItem = _gameLibrary!.Data.Profiles.First(x => x.Id == p.Id);
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or JsonException or UnauthorizedAccessException) { LibraryProblem(ex); }
        };
        win.Content = DialogLayout([Txt("Profile name"), name, Txt("Runner"), runner, Txt("Captures the current game paths, remembered save titles and this runner's saved active launch options. Set game paths and apply a launch preset before capturing it. Darner and standalone tools manage their own setup. No files are copied or launched."), Txt(_config.GameFolder + "\n" + _config.GameExe)], save, cancel);
        win.ShowDialog();
    }
    private void UseGameProfile_Click(object sender, RoutedEventArgs e) => ApplyGameProfile(false);
    private void PlayGameProfile_Click(object sender, RoutedEventArgs e) => ApplyGameProfile(true);
    private async void ApplyGameProfile(bool play)
    {
        if (RefuseWhileStorageWorkActive("Game profiles") || GameProfilesBox.SelectedItem is not GameSetup p) return;
        if (p.Standalone != null)
        {
            if (play) { GameLibraryStatus.Text = "Standalone setups apply settings only. Use the runner page to launch manually."; return; }
            await ApplyStandaloneProfileAsync(p); return;
        }
        try
        {
            if (!_configService.CanSave || _gameLibrary!.Problem != null) throw new IOException(_configService.LoadProblem ?? _gameLibrary!.Problem ?? "Settings are read-only.");
            if (GameLibraryStore.ApplyProblem(p, _profiles.Where(x => !IsNvidiaProfile(x)).Select(x => x.Id)) is { } problem) throw new IOException(problem);
            if (_launchOptionsRunner != null && !SaveLaunchOptions()) return;
            var next = JsonSerializer.Deserialize<AppConfig>(JsonSerializer.Serialize(_config))!;
            next.GameFolder = p.GameFolder; next.GameExe = p.GameExe; next.SelectedRunnerId = p.RunnerId; next.OneClickRunnerId = p.RunnerId; next.SaveTitle = new(p.SaveTitles);
            // Keep this runner's preset definitions while applying the profile's captured active values.
            var options = JsonSerializer.Deserialize<RunnerLaunchOptions>(JsonSerializer.Serialize(p.Options))!;
            options.Presets = _launchStore.Get(p.RunnerId)?.Presets.ToList() ?? [];
            var incoming = JsonSerializer.Serialize(new { runners = new Dictionary<string, object> { [p.RunnerId] = new { env = options.Env, extraArgs = options.ExtraArgs, presets = options.Presets.Select(x => new { name = x.Name, env = x.Env, extraArgs = x.ExtraArgs }) } } });
            var merged = MergeImportedLaunchOptions(incoming);
            SettingsTransaction.Commit(Paths.Root, next, merged);
            SettingsTransfer.CopyInto(next, _config); _config.SaveTitle = next.SaveTitle;
            _launchStore = LaunchOptionsStore.Load();
            if (_launchOptionsRunner != null) ShowLaunchOptions(_launchOptionsRunner);
            GameFolderBox.Text = _config.GameFolder; GameExeBox.Text = _config.GameExe;
            RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(x => x.Id == p.RunnerId);
            _oneClickUpdateReady = false; UpdateOneClickState(); UpdateMissingPathsBanner();
            GameLibraryStatus.Text = "Using profile: " + p.Name;
            if (play) LaunchTarget(p.RunnerId);
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or JsonException or UnauthorizedAccessException) { LibraryProblem(ex); }
    }
    private void DeleteGameProfile_Click(object sender, RoutedEventArgs e)
    {
        if (RefuseWhileStorageWorkActive("Game profiles") || GameProfilesBox.SelectedItem is not GameSetup p) return;
        if (LocBox.Show(this, "Delete this profile? Game files, saves and launch presets are kept.", "Game profiles", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        try { var next = _gameLibrary!.Copy(); next.Profiles.RemoveAll(x => x.Id == p.Id); PersistGameLibrary(next); } catch (Exception ex) when (ex is InvalidDataException or IOException or JsonException or UnauthorizedAccessException) { LibraryProblem(ex); }
    }
}
