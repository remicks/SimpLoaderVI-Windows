// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private CancellationTokenSource? _readinessCts;

    private async void CheckReadiness_Click(object sender, RoutedEventArgs e)
    {
        if (_readinessCts != null) { _readinessCts.Cancel(); return; }
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(45));
        _readinessCts = cts;
        ReadinessButton.Content = "Cancel";
        try
        {
            var rows = await ReadinessService.InspectAsync(_config, _profiles, StorageWorkActive, cts.Token);
            var graphics = await GraphicsCapabilities.InspectAsync(cts.Token);
            ShowReadinessReport(rows, graphics);
        }
        catch (OperationCanceledException) { Log("Readiness check cancelled."); }
        catch (Exception ex) { LocBox.Show(this, ex.Message, "Readiness report", MessageBoxButton.OK, MessageBoxImage.Warning); }
        finally { _readinessCts = null; ReadinessButton.Content = Localizer.T("Check readiness"); }
    }

    private void ShowReadinessReport(List<ReadinessItem> localRows, GraphicsProbeResult graphics)
    {
        var win = NewDialog("Readiness report", 780, 650);
        var panel = new Controls.ReadinessReportPanel(localRows, graphics);
        var copy = new Button { Content = "Copy", Style = (Style)FindResource("SecondaryButton"), Margin = new Thickness(0, 0, 8, 0) };
        copy.Click += (_, _) =>
        {
            CopyWithFeedback(copy, panel.Report.Text);
        };
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), IsCancel = true };
        win.Content = DialogLayout([panel], copy, close);
        win.ShowDialog();
    }

    /// <summary>Local review first. Only explicitly copied text leaves via the clipboard, after redaction.</summary>
    private string? ShowTextPreview(string title, string text, bool editable, string? action = null, bool cancelDefault = false, bool allowCopy = true)
    {
        var win = NewDialog(title, 740, 620);
        var preview = new TextBox { Text = text, IsReadOnly = !editable, AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Height = 430,
            Padding = new Thickness(10), FontSize = 12, Tag = "UserContent", VerticalContentAlignment = VerticalAlignment.Top };
        preview.SetResourceReference(TextBox.BackgroundProperty, "SurfaceBrush");
        preview.SetResourceReference(TextBox.ForegroundProperty, "TextBrush");
        System.Windows.Automation.AutomationProperties.SetName(preview, Localizer.T(title));
        string? result = null;
        var copy = new Button { Content = "Copy", Style = (Style)FindResource("SecondaryButton"), Margin = new Thickness(0, 0, 8, 0) };
        copy.Click += (_, _) =>
        {
            CopyWithFeedback(copy, preview.Text);
        };
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), IsCancel = true, IsDefault = cancelDefault };
        var buttons = new List<Button>();
        if (allowCopy) buttons.Add(copy);
        // A read-only report asks for no action: "Close" as the action used to add a second Close button.
        if (action != null && action != "Close")
        {
            var accept = new Button { Content = action, Style = (Style)FindResource("PrimaryActionButton"), Margin = new Thickness(0, 0, 8, 0) };
            accept.Click += (_, _) => { result = preview.Text; win.Close(); };
            buttons.Add(accept);
        }
        buttons.Add(close);
        win.Content = DialogLayout([preview], buttons.ToArray());
        if (cancelDefault) win.Loaded += (_, _) => close.Focus();
        win.ShowDialog();
        return result;
    }
}
