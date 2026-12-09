// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private bool _runnerReadinessBusy;
    private async Task<List<ReadinessItem>> InspectReadinessAsync(Func<CancellationToken, List<ReadinessItem>> inspect)
    {
        if (_runnerReadinessBusy) throw new InvalidOperationException("A readiness check is already running. Wait for it to finish.");
        _runnerReadinessBusy = true;
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        try { return await Task.Run(() => inspect(timeout.Token), timeout.Token); }
        catch (OperationCanceledException) { throw new TimeoutException("Readiness inspection took too long. Check that the runner's drive is responding, then try again."); }
        finally { _runnerReadinessBusy = false; }
    }
    private async void RunnerReadiness_Click(object sender, RoutedEventArgs e)
    {
        var key = (sender as FrameworkElement)?.Tag as string ?? "library";
        try
        {
        // Capture every UI value before leaving the dispatcher.
        var busy = StorageWorkActive;
        string name, executable; string? game = null; SimpLoaderVI.Models.LocalLoader? local = null;
        SimpLoaderVI.Models.RunnerProfile? native = null;
        bool source = false, dirty;
        switch (key)
        {
            case "darner": name = "Darner"; executable = NvidiaExe; dirty = EditorDirty("darner"); break;
            case "foxhound": name = "FoxHound"; executable = FoxHoundExe; game = FoxGameExeBox.Text; dirty = EditorDirty("foxhound"); break;
            case "revictory": name = "ReVIctory"; executable = ReVIctoryExe; game = ReVIctoryGameExeForArgs(); dirty = EditorDirty("revictory"); break;
            default:
                if (LocalRunnerDetails.Visibility == Visibility.Visible)
                { local = ReadLocalLoaderEditor(); name = local.Name; executable = local.FilePath; dirty = EditorDirty("local"); }
                else if (Selected is { } profile)
                { name = profile.Name; executable = IsLeila(profile) ? LeilaExe : RunnerService.ExePath(profile); game = _config.GameExe; source = !IsLeila(profile); dirty = false; if (profile.IsNativeRepository) { native = profile; local = NativePackages.DefaultLoader(profile); executable = local.FilePath; game = null; } }
                else { LocBox.Show(this, "Select a runner or local loader first.", "Readiness report", MessageBoxButton.OK, MessageBoxImage.Information); return; }
                break;
        }
        var rows = await InspectReadinessAsync(ct => native != null ? RunnerReadiness.InspectNative(native, local!, busy, dirty, ct) : RunnerReadiness.Inspect(name, executable, game, local, busy, source, dirty, ct));
        rows.Add(new("Next steps", "Information", key is "darner" or "foxhound" or "revictory" ? "Expand Game Settings on this page to review the paths/options. Install the runner only if its executable is missing." : "Edit the selected entry in Add runners. Shared game paths are in Settings."));
        var win = NewDialog("Readiness report", 720, 570);
        var body = new TextBox { Text = string.Join("\n\n", rows.Select(x => x.Item + " — " + x.Status + "\n" + x.Detail)), IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Height = 350, Tag = "UserContent", Padding = new Thickness(10), VerticalContentAlignment = VerticalAlignment.Top };
        body.SetResourceReference(Control.BackgroundProperty, "SurfaceBrush"); body.SetResourceReference(Control.ForegroundProperty, "TextBrush");
        var settings = new Button { Content = "Open settings", Style = (Style)FindResource("SecondaryButton") };
        settings.Click += (_, _) => { win.Close(); if (key == "darner") NvSettingsExpander.IsExpanded = true; else if (key == "foxhound") FoxSettingsExpander.IsExpanded = true; else if (key == "revictory") ReviSettingsExpander.IsExpanded = true; else SettingsNavButton.IsChecked = true; };
        // Same actions as the full readiness report: Copy (redacted) beside Close.
        var copy = new Button { Content = "Copy", Style = (Style)FindResource("SecondaryButton") };
        copy.Click += (_, _) =>
        {
            try { Clipboard.SetText(Redact.Text(body.Text)); copy.Content = Localizer.T("Copied"); }
            catch (System.Runtime.InteropServices.ExternalException) { copy.Content = Localizer.T("The clipboard is busy. Try again."); }
        };
        win.Content = DialogLayout([body], settings, copy, new Button { Content = "Close", IsCancel = true, Style = (Style)FindResource("SecondaryButton") });
        win.ShowDialog();
        }
        catch (Exception ex) { Log("Readiness check: " + ex.Message); }
    }
}
