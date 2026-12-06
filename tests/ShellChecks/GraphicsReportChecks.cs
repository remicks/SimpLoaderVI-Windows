// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using SimpLoaderVI.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class GraphicsReportChecks
{
    public static void Run(Action<bool, string> check)
    {
        var first = new GraphicsAdapterInfo(0, "GPU One", 0x1002, 16UL << 30, true, 0x66, true, true, "fixture");
        var result = new GraphicsProbeResult([first, first with { Index = 1, Name = "GPU Two", MeshShaders = false }], "fixture");
        foreach (var mode in new[] { "Dark", "Light" })
        {
            ThemeService.Apply(new AppConfig { ThemeMode = mode });
            var panel = new ReadinessReportPanel([], result);
            check(panel.Report.IsReadOnly && panel.Report.Text.Contains("GPU One") && panel.Report.Text.Contains("GPU Two"), "read-only all-adapter report " + mode);
            panel.AdapterChooser.SelectedIndex = 2;
            check(panel.Report.Text.Contains("GPU Two") && !panel.Report.Text.Contains("GPU One"), "adapter selection filters real report " + mode);
            check(panel.Report.Text.Contains("Unsupported") && panel.Report.Text.Contains("launching remains available"), "unsupported features remain advisory " + mode);
            check(panel.AdapterChooser.Focusable && panel.Report.Focusable, "report controls keyboard focusable " + mode);
            check(AutomationProperties.GetName(panel.AdapterChooser) == "Graphics adapter" && AutomationProperties.GetName(panel.Report) == "Readiness report", "graphics UI accessible names " + mode);
            panel.Measure(new Size(520, 550)); panel.Arrange(new Rect(0, 0, 520, 550)); panel.UpdateLayout();
            check(panel.Report.ActualWidth <= 520 && panel.AdapterChooser.ActualWidth <= 520, "narrow report layout bounded " + mode);
        }
        var unknown = new ReadinessReportPanel([], GraphicsCapabilities.Unknown("Probe unavailable"));
        check(unknown.AdapterChooser.Items.Count == 1 && unknown.Report.Text.Contains("Unknown"), "unknown probe has usable read-only report");
    }
}
