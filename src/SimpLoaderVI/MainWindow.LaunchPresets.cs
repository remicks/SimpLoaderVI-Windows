// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

/// <summary>
/// Launch presets (Settings > Launch options): named copies of a runner's extra arguments and environment variables.
/// Review changes before writing saved active settings; Undo applies only to the reviewed runner.
/// </summary>
public partial class MainWindow
{
    private readonly Dictionary<string, (RunnerLaunchOptions Before, string After)> _presetUndo = new(StringComparer.OrdinalIgnoreCase);
    private void FillLaunchPresets(RunnerLaunchOptions? options)
    {
        var selected = (LaunchPresetBox.SelectedItem as LaunchPreset)?.Name;
        var presets = options?.Presets.ToList() ?? [];
        LaunchPresetBox.ItemsSource = presets;
        LaunchPresetBox.SelectedItem = presets.FirstOrDefault(p => string.Equals(p.Name, selected, StringComparison.OrdinalIgnoreCase))
                                       ?? presets.FirstOrDefault();
        UpdateLaunchPresetButtons();
    }

    private void UpdateLaunchPresetButtons()
    {
        var hasRunner = _launchOptionsRunner != null;
        var hasPreset = LaunchPresetBox.SelectedItem is LaunchPreset;
        LaunchPresetBox.IsEnabled = hasRunner && LaunchPresetBox.Items.Count > 0;
        UsePresetButton.IsEnabled = DeletePresetButton.IsEnabled = hasRunner && hasPreset;
        SavePresetButton.IsEnabled = hasRunner;
        if (UndoPresetButton != null) UndoPresetButton.IsEnabled = _launchOptionsRunner is { } profile && _presetUndo.ContainsKey(profile.Id);
    }

    private void LaunchPresetBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e) => UpdateLaunchPresetButtons();

    private void UsePreset_Click(object sender, RoutedEventArgs e)
    {
        if (_launchOptionsRunner is not { } profile || LaunchPresetBox.SelectedItem is not LaunchPreset preset ||
            RefuseWhileStorageWorkActive("Applying launch preset")) return;
        var current = _launchStore.Get(profile.Id) ?? new RunnerLaunchOptions();
        if (!PresetEditorMatches(current)) return;
        var (next, changes, unsupported) = ReviewedLaunchPreset.Plan(current, preset);
        var report = preset.Name + "\n\n" + string.Join("\n", changes.Concat(unsupported));
        if (changes.Count == 0)
        {
            ShowTextPreview("Preview launch preset", report + "\n\nNo supported changes to apply.", false, "Close");
            return;
        }
        if (ShowTextPreview("Preview launch preset", report + "\n\nOnly this runner's saved launch options change. The game is not launched. Undo is available until the app closes.", false, "Apply preset") == null) return;
        if (_launchOptionsRunner?.Id != profile.Id || !PresetEditorMatches(current) || RefuseWhileStorageWorkActive("Applying launch preset")) return;
        if (!CommitReviewedPreset(profile, current, next)) return;
        _presetUndo[profile.Id] = (current, LaunchOptionsStore.Fingerprint(next));
        UpdateLaunchPresetButtons();
        SetLaunchOptionsStatus("Preset applied. Use Undo preset to restore the previous values.", "SuccessBrush");
    }

    private bool PresetEditorMatches(RunnerLaunchOptions saved)
    {
        if (_launchOptionsSaveTimer?.IsEnabled != true && LaunchOptionsArgsBox.Text.Trim() == saved.ExtraArgs)
        {
            var rows = _envRows.Where(r => r.Name.Trim().Length > 0 || r.Value.Trim().Length > 0).ToArray();
            if (rows.Length == saved.Env.Count && rows.Select(r => r.Name.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() == rows.Length &&
                rows.All(r => saved.Env.TryGetValue(r.Name.Trim(), out var value) && value == r.Value)) return true;
        }
        SetLaunchOptionsStatus("Save or revert pending launch-option edits before using a preset.", "WarningBrush");
        return false;
    }

    private bool CommitReviewedPreset(RunnerProfile profile, RunnerLaunchOptions expected, RunnerLaunchOptions next)
    {
        if (!_launchStore.CanSave) return false;
        var store = new LaunchOptionsStore();
        store.Set(profile.Id, next);
        if (store.Save(LaunchOptionsStore.FilePath, profile.Id, LaunchOptionsStore.Fingerprint(expected)) is { } error)
        {
            SetLaunchOptionsStatus("Not saved: " + error, "DangerBrush");
            return false;
        }
        _launchStore = store;
        ShowLaunchOptions(profile);
        return true;
    }

    private void UndoPreset_Click(object sender, RoutedEventArgs e)
    {
        if (_launchOptionsRunner is not { } profile || !_presetUndo.TryGetValue(profile.Id, out var undo) ||
            RefuseWhileStorageWorkActive("Undoing launch preset")) return;
        var current = _launchStore.Get(profile.Id) ?? new RunnerLaunchOptions();
        if (LaunchOptionsStore.Fingerprint(current) != undo.After)
        {
            SetLaunchOptionsStatus("Launch options changed since the preset was applied; Undo will not overwrite them.", "WarningBrush");
            return;
        }
        if (!PresetEditorMatches(current) || !CommitReviewedPreset(profile, current, undo.Before)) return;
        _presetUndo.Remove(profile.Id);
        UpdateLaunchPresetButtons();
        SetLaunchOptionsStatus("Previous launch options restored.", "SuccessBrush");
    }

    private void SavePreset_Click(object sender, RoutedEventArgs e)
    {
        if (_launchOptionsRunner is not { } profile) return;
        _launchOptionsSaveTimer?.Stop();
        if (!SaveLaunchOptions()) return;   // never snapshot stale values after validation/save failed
        var current = _launchStore.Get(profile.Id) ?? new RunnerLaunchOptions();
        var suggested = (LaunchPresetBox.SelectedItem as LaunchPreset)?.Name ?? "";
        var name = AskText(Localizer.T("Save as preset"), Localizer.T("Preset name"), suggested)?.Trim();
        if (string.IsNullOrEmpty(name)) return;
        if (name.Length > LaunchPreset.MaxNameLength)
        {
            LocBox.Show(string.Format(Localizer.T("A preset name can be at most {0} characters."), LaunchPreset.MaxNameLength), "Save as preset", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var existing = current.Presets.FindIndex(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        if (existing >= 0)
        {
            if (LocBox.Show(string.Format(Localizer.T("Replace the preset {0}?"), current.Presets[existing].Name), "Save as preset",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        }
        else if (current.Presets.Count >= LaunchPreset.MaxPerRunner)
        {
            LocBox.Show(string.Format(Localizer.T("A runner can have at most {0} presets. Delete one first."), LaunchPreset.MaxPerRunner), "Save as preset", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var preset = new LaunchPreset
        {
            Name = name,
            Env = new Dictionary<string, string>(current.Env, StringComparer.OrdinalIgnoreCase),
            ExtraArgs = current.ExtraArgs
        };
        var presets = current.Presets.ToList();
        if (existing >= 0) presets[existing] = preset;
        else presets.Add(preset);
        if (!StorePresets(profile, current, presets)) return;
        LaunchPresetBox.SelectedItem = ((IEnumerable<LaunchPreset>)LaunchPresetBox.ItemsSource).FirstOrDefault(p => p.Name == preset.Name);
        SetLaunchOptionsStatus(string.Format(Localizer.T("Saved the preset {0}."), preset.Name), "SuccessBrush");
    }

    private void DeletePreset_Click(object sender, RoutedEventArgs e)
    {
        if (_launchOptionsRunner is not { } profile || LaunchPresetBox.SelectedItem is not LaunchPreset preset) return;
        if (LocBox.Show(string.Format(Localizer.T("Delete the preset {0}?"), preset.Name), "Delete preset",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        FlushLaunchOptionsSave();
        var current = _launchStore.Get(profile.Id) ?? new RunnerLaunchOptions();
        var presets = current.Presets.Where(p => !string.Equals(p.Name, preset.Name, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!StorePresets(profile, current, presets)) return;
        SetLaunchOptionsStatus(string.Format(Localizer.T("Deleted the preset {0}."), preset.Name), "MutedBrush");
    }

    /// <summary>Saves a runner's presets with its current arguments and variables, and refreshes the list.</summary>
    private bool StorePresets(RunnerProfile profile, RunnerLaunchOptions current, List<LaunchPreset> presets)
    {
        var options = new RunnerLaunchOptions { Env = current.Env, ExtraArgs = current.ExtraArgs, Presets = presets };
        _launchStore.Set(profile.Id, options);
        if (_launchStore.Save() is { } saveError)
        {
            SetLaunchOptionsStatus("Not saved: " + saveError, "DangerBrush");
            return false;
        }
        FillLaunchPresets(options);
        return true;
    }
}
