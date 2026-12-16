// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using SimpLoaderVI;
using SimpLoaderVI.Services;

internal static class FrameTimeChecks
{
    internal static void Run(Action<bool, string> check)
    {
        const string header = "Application,ProcessID,SwapChainAddress,MsBetweenPresents";
        string Rows(string ms, int n) => string.Join("\n", Enumerable.Repeat($"game.exe,1,0xff,{ms}", n));
        FrameTimeComparison.Capture Read(string body) => FrameTimeComparison.Read(new StringReader(header + "\n" + body));
        var a = Read(Rows("10", 99) + "\n" + Rows("50", 1));
        var b = Read(Rows("20", 100));
        check(a is { Samples: 100, MedianFps: 100, LowFps: 20, Spikes: 1, LongestMs: 50 }, "Present intervals produce expected inverse median and slow-tail FPS.");
        check(b.MedianFps == 50 && FrameTimeComparison.Comparable(a, b), "Equivalent capture streams produce comparable metrics.");
        var small = Read(Rows("20", 3) + "\ngame.exe,1,0xff,NaN");
        check(small.LowFps is null && small.Invalid == 1 && !FrameTimeComparison.Comparable(a, small), "Small and invalid samples suppress the direct comparison.");
        check(!FrameTimeComparison.Comparable(a, b with { Application = "other.exe" }), "Different applications suppress the direct comparison.");
        bool Reject(string csv)
        { try { FrameTimeComparison.Read(new StringReader(csv)); return false; } catch (InvalidDataException) { return true; } }
        check(Reject("Frametime\n10"), "Unknown metrics and units are refused.");
        check(Reject(header + "\n" + Rows("10", 1) + "\ngame.exe,1,0xaa,10"), "Multiple swap chains are refused.");
        check(Read("\"game, demo.exe\",1,0xff,20").Samples == 1, "Quoted CSV fields keep delimiters inside the field.");

        var dir = Path.Combine(Path.GetTempPath(), "SimpFrameChecks-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var fileA = Path.Combine(dir, "a.csv");
        var fileB = Path.Combine(dir, "b.csv");
        try
        {
            File.WriteAllText(fileA, header + "\n" + Rows("10", 100));
            File.WriteAllText(fileB, header + "\n" + Rows("20", 100));
            var files = new Queue<string>([fileA, fileB]);
            var panel = MainWindow.BuildFrameComparison(default, () => files.Dequeue());
            panel.Measure(new Size(420, double.PositiveInfinity));
            panel.Arrange(new Rect(0, 0, 420, panel.DesiredSize.Height));
            check(panel.DesiredSize.Width <= 420 && panel.DesiredSize.Height > 0, "Production comparison panel measures offscreen at narrow width.");
            var buttons = panel.Children.OfType<Button>().ToArray();
            check(!buttons[2].IsEnabled, "Compare stays disabled until both files are selected.");
            var context = SynchronizationContext.Current;
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());
            try { foreach (var button in buttons) button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); }
            finally { SynchronizationContext.SetSynchronizationContext(context); }
            var until = DateTime.UtcNow.AddSeconds(5);
            var frame = new DispatcherFrame();
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(20) };
            timer.Tick += (_, _) => { if (buttons[2].IsEnabled || DateTime.UtcNow >= until) frame.Continue = false; };
            timer.Start(); Dispatcher.PushFrame(frame); timer.Stop();
            var output = string.Join("\n", panel.Children.OfType<TextBlock>().Select(t => t.Text));
            check(output.Contains("B − A") && !output.Contains(dir, StringComparison.OrdinalIgnoreCase), "Production control compares selected fixture CSVs without showing paths.");
        }
        finally { File.Delete(fileA); File.Delete(fileB); Directory.Delete(dir); }
    }
}
