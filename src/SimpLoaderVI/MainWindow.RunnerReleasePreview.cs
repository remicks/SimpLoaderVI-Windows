// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private void ShowRunnerReleasePreview(RunnerProfile profile)
    {
        var url = InsightEndpoint(profile);
        if (url == null)
        {
            LocBox.Show(this, "A publisher metadata endpoint is not available for this runner.", "Preview runner changes", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var installed = BuiltVersion(profile);
        var pinned = _config.PinnedRunnerVersions.GetValueOrDefault(profile.Id);
        var win = NewDialog("Preview runner changes", 720, 535);
        using var lifetime = new CancellationTokenSource();
        win.Closed += (_, _) => lifetime.Cancel();
        var preview = new TextBox
        {
            IsReadOnly = true, TextWrapping = TextWrapping.Wrap, MinHeight = 170, MaxHeight = 275, Tag = "UserContent",
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto
        };
        System.Windows.Automation.AutomationProperties.SetName(preview, "Publisher release notes (plain text)");
        var status = Txt("Reading publisher metadata…");
        var retry = new Button { Content = "Retry", IsEnabled = false, Style = (Style)FindResource("SecondaryButton") };
        async Task LoadAsync(bool refresh)
        {
            retry.IsEnabled = false;
            preview.Clear();
            status.Text = "Reading publisher metadata…";
            try
            {
                using var deadline = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);
                deadline.CancelAfter(TimeSpan.FromSeconds(12));
                var release = RunnerInsights.DescribeRelease(await DownloadService.GetApiTextAsync(url, deadline.Token, refresh));
                if (lifetime.IsCancellationRequested) return;
                preview.Text = RunnerInsights.PreviewText(installed, pinned, release);
                status.Text = "Metadata only. No package was downloaded or verified.";
            }
            catch (Exception ex) when (ex is HttpRequestException or IOException or JsonException or OperationCanceledException or InvalidOperationException)
            {
                if (!lifetime.IsCancellationRequested) status.Text = "Publisher metadata is unavailable. Try again when online.";
            }
            finally { if (!lifetime.IsCancellationRequested) retry.IsEnabled = true; }
        }
        retry.Click += async (_, _) => await LoadAsync(true);
        win.Loaded += async (_, _) => await LoadAsync(false);
        win.Content = DialogLayout([Txt("Shows the installed and pinned versions alongside the publisher’s current notes. This won’t start an update."),
            status, preview, retry], new Button { Content = "Close", IsCancel = true });
        win.ShowDialog();
    }
}
