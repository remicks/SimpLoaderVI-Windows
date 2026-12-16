// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private void OpenFrameComparison(Window owner)
    {
        var dialog = NewDialog("Compare frame times", 700, 600);
        dialog.Owner = owner;
        using var lifetime = new CancellationTokenSource();
        dialog.Closed += (_, _) => lifetime.Cancel();
        var panel = BuildFrameComparison(lifetime.Token, () =>
        {
            var picker = new OpenFileDialog { Title = "Select a trusted local PresentMon console capture",
                Filter = "CSV capture (*.csv)|*.csv", CheckFileExists = true, RestoreDirectory = true };
            return picker.ShowDialog(dialog) == true ? picker.FileName : null;
        });
        dialog.Content = DialogLayout([panel], new Button { Content = "Close", IsCancel = true });
        dialog.ShowDialog();
    }

    internal static StackPanel BuildFrameComparison(CancellationToken lifetime, Func<string?> select)
    {
        var panel = new StackPanel();
        TextBlock Text(string s) => new() { Text = s, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) };
        panel.Children.Add(Text("Choose two trusted PresentMon console CSVs from equivalent scenes and capture settings. This reads MsBetweenPresents (milliseconds), not displayed FPS. Nothing is saved or uploaded."));
        string? a = null, b = null;
        var labelA = new TextBox { MaxLength = 80, Margin = new Thickness(0, 0, 0, 8), Tag = "UserContent" };
        var labelB = new TextBox { MaxLength = 80, Margin = new Thickness(0, 0, 0, 8), Tag = "UserContent" };
        var chooseA = new Button { Content = "Choose capture A", HorizontalAlignment = HorizontalAlignment.Left };
        var chooseB = new Button { Content = "Choose capture B", HorizontalAlignment = HorizontalAlignment.Left };
        var compare = new Button { Content = "Compare captures", IsEnabled = false, HorizontalAlignment = HorizontalAlignment.Left };
        var result = Text("");
        var selectedA = Text("No capture A selected.");
        var selectedB = Text("No capture B selected.");
        void Pick(bool first)
        {
            if (select() is not { } file) return;
            if (first) { a = file; selectedA.Text = "Capture A selected."; }
            else { b = file; selectedB.Text = "Capture B selected."; }
            result.Text = "";
            compare.IsEnabled = a is not null && b is not null;
        }
        chooseA.Click += (_, _) => Pick(true);
        chooseB.Click += (_, _) => Pick(false);
        foreach (var c in new UIElement[] { chooseA, selectedA, Text("Optional run A label or preset"), labelA,
            chooseB, selectedB, Text("Optional run B label or preset"), labelB, compare, result }) panel.Children.Add(c);
        System.Windows.Automation.AutomationProperties.SetName(labelA, "Run A label or preset");
        System.Windows.Automation.AutomationProperties.SetName(labelB, "Run B label or preset");
        panel.Children.Add(Text("Median FPS = 1,000 ÷ median interval. 1% low = 1,000 ÷ mean of the slowest rounded-up 1% (100 valid frames minimum). Spikes exceed 33.33 ms (> 1/30 second)."));
        compare.Click += async (_, _) =>
        {
            if (a is not { } first || b is not { } second) return;
            if (string.Equals(first, second, StringComparison.OrdinalIgnoreCase))
            { result.Text = "Choose two different captures."; return; }
            var nameA = string.IsNullOrWhiteSpace(labelA.Text) ? "Run A" : labelA.Text.Trim();
            var nameB = string.IsNullOrWhiteSpace(labelB.Text) ? "Run B" : labelB.Text.Trim();
            chooseA.IsEnabled = chooseB.IsEnabled = compare.IsEnabled = false;
            result.Text = "Reading captures…";
            try
            {
                var x = await Task.Run(() => FrameTimeComparison.ReadLocal(first, lifetime), lifetime);
                var y = await Task.Run(() => FrameTimeComparison.ReadLocal(second, lifetime), lifetime);
                if (lifetime.IsCancellationRequested) return;
                result.Text = Format(nameA, x) + "\n\n" + Format(nameB, y) +
                    (FrameTimeComparison.Comparable(x, y) ? $"\n\nB − A: {y.MedianFps - x.MedianFps:+0.0;-0.0;0.0} median FPS; {y.LowFps - x.LowFps:+0.0;-0.0;0.0} 1% low FPS. Verify capture conditions match." :
                    "\n\nNo direct delta: applications differ, rows were skipped, or a capture has fewer than 100 valid frames.");
            }
            catch (InvalidDataException ex) { if (!lifetime.IsCancellationRequested) result.Text = ex.Message; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            { if (!lifetime.IsCancellationRequested) result.Text = "Couldn't read both captures. Check the file format and access."; }
            catch (OperationCanceledException) { }
            finally { if (!lifetime.IsCancellationRequested) chooseA.IsEnabled = chooseB.IsEnabled = compare.IsEnabled = true; }
        };
        return panel;
    }

    private static string Format(string label, FrameTimeComparison.Capture c) =>
        $"{label}: {c.MedianFps:N1} median FPS ({c.MedianMs:N2} ms), " +
        (c.LowFps is { } low ? $"{low:N1} 1% low FPS" : "1% low unavailable (small sample)") +
        $".\n{c.Samples:N0} samples; {c.Invalid:N0} invalid rows skipped; {c.Spikes:N0} spikes ({100d * c.Spikes / c.Samples:N1}%); longest {c.LongestMs:N2} ms.";
}
