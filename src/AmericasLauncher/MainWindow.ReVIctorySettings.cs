// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// ReVIctory page > 2. Game Settings: the choices of ReVIctory's own launcher window, kept in
/// %LOCALAPPDATA%\revictory\launcher.txt and overlay.txt. Only the keys shown here are changed; every other line stays.
/// ReVIctory reads them when its window (Victory Loader) starts the game, and rewrites them from its own window then.
/// </summary>
public partial class MainWindow
{
    private readonly Dictionary<string, FrameworkElement> _reviSetControls = new();
    private bool _reviSetLoading;
    private bool _reviSetDirty;

    private static string ReVIctorySettingsPath(string file) => Path.Combine(ReVIctoryHome(), file);

    /// <summary>Builds a control for every setting, grouped: dropdowns and text fields first, then switches.</summary>
    private void BuildReVIctorySettings()
    {
        var first = true;
        foreach (var group in ReVIctorySettings.All.GroupBy(d => d.Group))
        {
            if (!first) ReviSettingsPanel.Children.Add(new Border { Style = (Style)FindResource("SettingDivider") });
            first = false;
            ReviSettingsPanel.Children.Add(new TextBlock { Text = group.Key, Style = (Style)FindResource("SettingGroupTitle") });
            var fields = new WrapPanel();
            var switches = new WrapPanel();
            foreach (var def in group) (def.IsSwitch ? switches : fields).Children.Add(BuildReVIctorySettingRow(def));
            if (fields.Children.Count > 0) ReviSettingsPanel.Children.Add(fields);
            if (switches.Children.Count > 0) ReviSettingsPanel.Children.Add(switches);
        }
    }

    private FrameworkElement BuildReVIctorySettingRow(ReVIctorySetting def)
    {
        void Changed(object s, RoutedEventArgs e) { if (!_reviSetLoading && IsLoaded) _reviSetDirty = true; }
        if (def.IsSwitch)
        {
            var box = new CheckBox { Content = def.Label, ToolTip = def.Hint, Style = (Style)FindResource("SettingSwitchCell") };
            box.Checked += Changed;
            box.Unchecked += Changed;
            _reviSetControls[def.Key] = box;
            return box;
        }
        var panel = new StackPanel { Style = (Style)FindResource("SettingCell") };
        panel.Children.Add(new TextBlock { Text = def.Label.ToUpperInvariant(), Style = (Style)FindResource("SettingLabel"), ToolTip = def.Hint });
        if (def.IsText)
        {
            var text = new TextBox { ToolTip = def.Hint, Style = (Style)FindResource("ModernTextBox"), Margin = new Thickness(0, 6, 0, 14) };
            text.TextChanged += (s, e) => Changed(s, e);
            _reviSetControls[def.Key] = text;
            panel.Children.Add(text);
            return panel;
        }
        var combo = new ComboBox { ToolTip = def.Hint, Style = (Style)FindResource("ModernComboBox") };
        foreach (var (value, label) in def.Values) combo.Items.Add(new ComboBoxItem { Tag = value, Content = label });
        combo.SelectedIndex = 0;
        combo.SelectionChanged += (s, e) => Changed(s, e);
        _reviSetControls[def.Key] = combo;
        panel.Children.Add(combo);
        return panel;
    }

    /// <summary>key=value lines of one of ReVIctory's files (the last one of a key wins); a missing file is empty.</summary>
    public static Dictionary<string, string> ReadKeyValueFile(string path)
    {
        var d = new Dictionary<string, string>(StringComparer.Ordinal);
        try
        {
            if (!File.Exists(path)) return d;
            foreach (var line in File.ReadAllLines(path))
            {
                var i = line.IndexOf('=');
                if (i > 0) d[line[..i].Trim()] = line[(i + 1)..].Trim();
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* unreadable: the defaults are shown */ }
        return d;
    }

    /// <summary>
    /// <paramref name="lines"/> with each key set to its value. A key already there is changed in place; a missing one is
    /// added unless its value is ReVIctory's default for a missing key. Other lines stay as they are.
    /// </summary>
    public static List<string> SetKeyValues(IEnumerable<string> lines, IEnumerable<(string Key, string Value, string Default)> wanted)
    {
        var list = lines.ToList();
        foreach (var (key, raw, def) in wanted)
        {
            var value = raw.Replace("\r", " ").Replace("\n", " ").Trim();
            var found = false;
            for (var i = 0; i < list.Count; i++)
            {
                var eq = list[i].IndexOf('=');
                if (eq <= 0 || list[i][..eq].Trim() != key) continue;
                list[i] = key + "=" + value;
                found = true;
            }
            if (!found && value != def) list.Add(key + "=" + value);
        }
        return list;
    }

    private void LoadReVIctorySettings()
    {
        if (ReviSettingsPanel == null) return;
        var exists = File.Exists(ReVIctorySettingsPath(ReVIctorySettings.LauncherFile));
        ReviSettingsBody.IsEnabled = exists;
        ReviSettingsLockText.Visibility = exists ? Visibility.Collapsed : Visibility.Visible;
        if (!exists) { ReviSettingsStatus.Text = ""; return; }
        if (_reviSetDirty) return;
        var files = new Dictionary<string, Dictionary<string, string>>
        {
            [ReVIctorySettings.LauncherFile] = ReadKeyValueFile(ReVIctorySettingsPath(ReVIctorySettings.LauncherFile)),
            [ReVIctorySettings.OverlayFile] = ReadKeyValueFile(ReVIctorySettingsPath(ReVIctorySettings.OverlayFile))
        };
        _reviSetLoading = true;
        try
        {
            foreach (var def in ReVIctorySettings.All)
            {
                if (!_reviSetControls.TryGetValue(def.Key, out var control)) continue;
                var value = files[def.File].TryGetValue(def.Key, out var v) ? v : def.Default;
                switch (control)
                {
                    case CheckBox box: box.IsChecked = value == "1"; break;
                    case TextBox text: text.Text = value; break;
                    case ComboBox combo:
                        // A number written another way (16.67 for 16.667) or an unknown value shows the default.
                        NvSelectTag(combo, value, def.Default);
                        break;
                }
            }
        }
        finally { _reviSetLoading = false; }
        ReviSettingsStatus.Text = Localizer.T("Loaded from") + " " + ReVIctoryHome();
    }

    private void ReviSettingsExpander_Expanded(object sender, RoutedEventArgs e) => LoadReVIctorySettings();

    private void ReviSaveSettings_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            foreach (var file in new[] { ReVIctorySettings.LauncherFile, ReVIctorySettings.OverlayFile })
            {
                var wanted = ReVIctorySettings.All.Where(d => d.File == file && _reviSetControls.ContainsKey(d.Key)).Select(d =>
                {
                    var value = _reviSetControls[d.Key] switch
                    {
                        CheckBox box => box.IsChecked == true ? "1" : "0",
                        TextBox text => text.Text,
                        ComboBox combo => NvSelectedTag(combo),
                        _ => d.Default
                    };
                    return (d.Key, value, d.Default);
                }).ToList();
                var path = ReVIctorySettingsPath(file);
                var lines = File.Exists(path) ? File.ReadAllLines(path) : Array.Empty<string>();
                WriteTextAtomic(path, string.Join("\n", SetKeyValues(lines, wanted)) + "\n");
            }
            _reviSetDirty = false;
            ReviSettingsStatus.Text = Localizer.T(_reviRunning
                ? "Saved. ReVIctory is running: close it, then start it again with Victory Loader."
                : "Saved. Victory Loader uses them at its next start.");
            ReVIctoryLog(Localizer.T("Settings saved to") + " " + ReVIctoryHome());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ReviSettingsStatus.Text = Localizer.T("Could not save:") + " " + ex.Message;
        }
    }

    private void ReviOpenSettingsTxt_Click(object sender, RoutedEventArgs e)
    {
        var path = ReVIctorySettingsPath(ReVIctorySettings.LauncherFile);
        if (!File.Exists(path))
        {
            LocBox.Show("launcher.txt does not exist yet. Start ReVIctory once with Victory Loader: it creates the file.", "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try { Process.Start(new ProcessStartInfo("notepad.exe") { ArgumentList = { path }, UseShellExecute = false }); }
        catch (Exception ex)
        {
            LocBox.Show("Could not open the file: " + ex.Message, "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
