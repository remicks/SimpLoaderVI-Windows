// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private void RunnerReadiness_Click(object sender, RoutedEventArgs e)
    {
        var key = (sender as FrameworkElement)?.Tag as string ?? "library";
        List<ReadinessItem> rows;
        switch (key)
        {
            case "darner": rows = RunnerReadiness.Inspect("Darner", NvidiaExe, null, null, StorageWorkActive, false, EditorDirty("darner")); break;
            case "foxhound": rows = RunnerReadiness.Inspect("FoxHound", FoxHoundExe, FoxGameExeBox.Text, null, StorageWorkActive, false, EditorDirty("foxhound")); break;
            case "revictory": rows = RunnerReadiness.Inspect("ReVIctory", ReVIctoryExe, ReVIctoryGameExeForArgs(), null, StorageWorkActive, false, EditorDirty("revictory")); break;
            default:
                if (LocalRunnerDetails.Visibility == Visibility.Visible)
                {
                    var draft = ReadLocalLoaderEditor();
                    rows = RunnerReadiness.Inspect(draft.Name, draft.FilePath, null, draft, StorageWorkActive, false, EditorDirty("local"));
                }
                else if (Selected is { } profile)
                    rows = RunnerReadiness.Inspect(profile.Name, profile.Id == "leila" ? LeilaExe : RunnerService.ExePath(profile), _config.GameExe, null, StorageWorkActive, profile.Id != "leila", false);
                else { LocBox.Show(this, "Select a runner or local loader first.", "Readiness report", MessageBoxButton.OK, MessageBoxImage.Information); return; }
                break;
        }
        rows.Add(new("Next steps", "Information", key is "darner" or "foxhound" or "revictory" ? "Expand Game Settings on this page to review the paths/options. Install the runner only if its executable is missing." : "Edit the selected entry in Runner library. Shared game paths are in Settings."));
        var win = NewDialog("Readiness report", 720, 570);
        var body = new TextBox { Text = string.Join("\n\n", rows.Select(x => x.Item + " — " + x.Status + "\n" + x.Detail)), IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Height = 350, Tag = "UserContent", Padding = new Thickness(10) };
        body.SetResourceReference(Control.BackgroundProperty, "SurfaceBrush"); body.SetResourceReference(Control.ForegroundProperty, "TextBrush");
        var settings = new Button { Content = "Open settings", Style = (Style)FindResource("SecondaryButton") };
        settings.Click += (_, _) => { win.Close(); if (key == "darner") NvSettingsExpander.IsExpanded = true; else if (key == "foxhound") FoxSettingsExpander.IsExpanded = true; else if (key == "revictory") ReviSettingsExpander.IsExpanded = true; else SettingsNavButton.IsChecked = true; };
        win.Content = DialogLayout([body], settings, new Button { Content = "Close", IsCancel = true, Style = (Style)FindResource("SecondaryButton") });
        win.ShowDialog();
    }
}
