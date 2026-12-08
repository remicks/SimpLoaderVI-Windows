// SPDX-License-Identifier: GPL-3.0-only
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using SimpLoaderVI.Services;

internal static class TranslationScheduleChecks
{
    public static void Run(Action<bool, string> check)
    {
        var tick = typeof(Localizer).GetMethod("OnTick", BindingFlags.NonPublic | BindingFlags.Static)!;
        var timerField = typeof(Localizer).GetField("_timer", BindingFlags.NonPublic | BindingFlags.Static)!;
        void Refresh() => tick.Invoke(null, [null, EventArgs.Empty]);
        DispatcherTimer Timer() => (DispatcherTimer)timerField.GetValue(null)!;
        var label = new TextBlock();
        var window = new Window { Content = label, Width = 140, Height = 80, Left = -10000, Top = -10000, ShowInTaskbar = false, ShowActivated = false };
        try
        {
            Localizer.SetLanguage(Localizer.Spanish); label.Text = "Save and launch";
            Refresh();
            check(label.Text == "Save and launch", "Background refresh must skip a hidden window.");
            check(Timer().Interval == TimeSpan.FromSeconds(2), "Hidden/inactive windows must not retain the 300ms background cadence.");
            window.Show(); window.UpdateLayout();
            var frame = new DispatcherFrame(); Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() => frame.Continue = false)); Dispatcher.PushFrame(frame);
            Refresh();
            check(label.Text == "Guardar y lanzar", "A newly shown dialog must translate without waiting for an idle interval.");
            label.Text = "Save and launch"; window.WindowState = WindowState.Minimized; Refresh();
            check(label.Text == "Save and launch", "Background refresh must not walk a minimized window.");
            window.WindowState = WindowState.Normal; Refresh();
            check(label.Text == "Guardar y lanzar", "Restored windows must refresh dynamic labels.");
            if (window.Activate())
            {
                check(Timer().Interval == TimeSpan.FromMilliseconds(300), "An activated window restores responsive dynamic translation.");
                label.Text = "Save and launch"; Refresh(); check(label.Text == "Guardar y lanzar", "Active dynamic text remains translated.");
            }
            else Console.WriteLine("NOTE: OS declined offscreen fixture activation; active-window cadence remains code-inspected on this host.");
            window.Hide(); label.Text = "Save and launch"; Refresh();
            check(label.Text == "Save and launch", "Hiding again stops recurring tree walks for this window.");
            Localizer.SetLanguage(Localizer.English);
            check(!Timer().IsEnabled, "English disables the refresh timer.");
        }
        finally { window.Close(); Localizer.SetLanguage(Localizer.English); }
    }
}
