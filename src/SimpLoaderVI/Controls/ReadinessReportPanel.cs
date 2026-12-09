// SPDX-License-Identifier: GPL-3.0-only
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using SimpLoaderVI.Services;

namespace SimpLoaderVI.Controls;

/// <summary>Read-only diagnostics UI, independent of launcher initialization and user settings.</summary>
public sealed class ReadinessReportPanel : StackPanel
{
    public ComboBox AdapterChooser { get; } = new() { Margin = new Thickness(0, 0, 0, 10), Tag = "UserContent" };
    public TextBox Report { get; } = new() { IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap,
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Height = 430, Padding = new Thickness(10), FontSize = 12, Tag = "UserContent", VerticalContentAlignment = VerticalAlignment.Top };

    public ReadinessReportPanel(IReadOnlyList<ReadinessItem> localRows, GraphicsProbeResult graphics)
    {
        var label = new Label { Content = Localizer.T("Graphics adapter"), Target = AdapterChooser, Padding = new Thickness(0, 0, 0, 6) };
        AutomationProperties.SetName(AdapterChooser, Localizer.T("Graphics adapter"));
        AutomationProperties.SetAutomationId(AdapterChooser, "ReadinessAdapterChooser");
        AdapterChooser.Items.Add(new ComboBoxItem { Content = Localizer.T("All detected adapters"), Tag = -1 });
        foreach (var adapter in graphics.Adapters)
            AdapterChooser.Items.Add(new ComboBoxItem { Content = $"#{adapter.Index + 1} {adapter.Name}", Tag = adapter.Index });
        Report.SetResourceReference(TextBox.BackgroundProperty, "SurfaceBrush");
        Report.SetResourceReference(TextBox.ForegroundProperty, "TextBrush");
        AutomationProperties.SetName(Report, Localizer.T("Readiness report"));
        AutomationProperties.SetAutomationId(Report, "ReadinessReportText");
        AdapterChooser.SelectionChanged += (_, _) =>
        {
            int? selected = AdapterChooser.SelectedItem is ComboBoxItem { Tag: int index } && index >= 0 ? index : null;
            var text = new StringBuilder();
            foreach (var row in localRows.Concat(ReadinessService.GraphicsRows(graphics, selected)))
                text.AppendLine($"{Localizer.T(row.Item)}: {Localizer.T(row.Status)}\n{Localizer.T(row.Detail)}\n");
            Report.Text = text.ToString();
            Report.ScrollToHome();
        };
        AdapterChooser.SelectedIndex = 0;
        Children.Add(label); Children.Add(AdapterChooser); Children.Add(Report);
    }
}
