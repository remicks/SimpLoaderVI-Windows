// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

/// <summary>
/// Launch presets (Settings > Launch options): named copies of a runner's extra arguments and environment variables.
/// Use puts a preset back into the boxes, where it is saved like any edit; only the boxes are used at launch.
/// </summary>
public partial class MainWindow
{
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
    }

    private void LaunchPresetBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e) => UpdateLaunchPresetButtons();

    private void UsePreset_Click(object sender, RoutedEventArgs e)
    {
        if (_launchOptionsRunner == null || LaunchPresetBox.SelectedItem is not LaunchPreset preset) return;
        _loadingLaunchOptions = true;
        ClearEnvRows();
        foreach (var (name, value) in preset.Env) AddEnvRow(name, value);
        LaunchOptionsArgsBox.Text = preset.ExtraArgs;
        _loadingLaunchOptions = false;
        UpdateEnvRowsEmptyText();
        if (!SaveLaunchOptions()) return;
        SetLaunchOptionsStatus(string.Format(Localizer.T("Using the preset {0}."), preset.Name) + " " + LaunchOptionsStatusText.Text, "SuccessBrush");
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
