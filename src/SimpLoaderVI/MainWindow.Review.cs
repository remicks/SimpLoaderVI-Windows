// SPDX-License-Identifier: GPL-3.0-only
#if DEBUG
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    // Available only in a Debug build with a validated, disposable review root. Never shipped in release packages.
    internal void OpenReviewController()
    {
        if (!Paths.IsReview) throw new InvalidOperationException("Isolated review required.");
        var status = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(10) };
        var initial = $"Initial main window: visible={IsVisible}; nativeHandle={new WindowInteropHelper(this).Handle}; tray={_trayIcon != null}.";
        File.WriteAllText(Path.Combine(Paths.Root, "interactive-review.txt"), initial);
        var show = new Button { Content = "Show main window", Margin = new Thickness(6) };
        show.Click += (_, _) => ShowFromOtherInstance();
        var toggle = new Button { Content = "Toggle tray", Margin = new Thickness(6) };
        toggle.Click += (_, _) => TrayIconClicked();
        var run = new Button { Content = "Queue disposable progress operation", Margin = new Thickness(6) };
        run.Click += async (_, _) => await QueueOperationAsync("review-" + Guid.NewGuid().ToString("N"), "Disposable progress fixture", () => Paths.Root, async ct => {
            SetBusy(true);
            try { for (var i = 0; i <= 600; i++) { ct.ThrowIfCancellationRequested(); Log($"Building {i}/600"); await Task.Delay(100, ct); } }
            finally { SetBusy(false); }
        });
        var controls = new StackPanel(); controls.Children.Add(new TextBlock { Text = initial, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(10) });
        controls.Children.Add(status); controls.Children.Add(show); controls.Children.Add(toggle); controls.Children.Add(run);
        var controller = new Window { Title = "SimpLoaderVI isolated review controls", Width = 460, Height = 310, Content = controls, Icon = Icon };
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        timer.Tick += (_, _) => status.Text = $"Main visible={IsVisible}; state={WindowState}; tray={_trayIcon != null}; activity detached={ActivityDetached}; file work={FileWorkActive}.\nAll settings and runner homes are isolated. Progress operations are synthetic and cancellable.";
        timer.Start(); controller.Closed += (_, _) => timer.Stop();
        Closed += (_, _) => controller.Close(); controller.Show();
    }
}
#endif
