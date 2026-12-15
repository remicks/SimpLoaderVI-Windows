// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using SimpLoaderVI.Services;

// Dynamic text is translated when the screen changes (load, show, restore, activate, a layout pass), never by polling:
// a window whose text doesn't change costs no tree walks.
internal static class TranslationScheduleChecks
{
    public static void Run(Action<bool, string> check)
    {
        // Lets the dispatcher run (layout, render, the translation's short wait) for about the given time.
        static void Pump(int milliseconds)
        {
            var frame = new DispatcherFrame();
            var stop = new DispatcherTimer(DispatcherPriority.ApplicationIdle) { Interval = TimeSpan.FromMilliseconds(milliseconds) };
            stop.Tick += (_, _) => { stop.Stop(); frame.Continue = false; };
            stop.Start();
            Dispatcher.PushFrame(frame);
        }
        var label = new TextBlock();
        var window = new Window { Content = label, Width = 140, Height = 80, Opacity = 0, Left = -10000, Top = -10000, ShowInTaskbar = false, ShowActivated = false };
        try
        {
            Localizer.SetLanguage(Localizer.Spanish); label.Text = "Save and launch";
            Pump(600);
            check(label.Text == "Save and launch", "A window that isn't shown is not walked.");
            window.Show(); Pump(600);
            check(label.Text == "Guardar y lanzar", "A newly shown window translates without waiting for a timer.");
            label.Text = "Save and launch"; Pump(600);
            check(label.Text == "Guardar y lanzar", "Text that code sets on a shown window is translated after the layout pass it causes.");
            Pump(800);   // the walk after the translation's own change settles first
            var walks = Localizer.Walks;
            Pump(900);
            check(Localizer.Walks == walks, "While nothing on screen changes, the translation does no work (no polling).");
            label.Text = "Save and launch"; window.WindowState = WindowState.Minimized; Pump(600);
            check(label.Text == "Save and launch", "A minimized window is not walked.");
            window.WindowState = WindowState.Normal; Pump(600);
            check(label.Text == "Guardar y lanzar", "A restored window translates text that changed while it was minimized.");
            window.Hide(); label.Text = "Save and launch"; Pump(600);
            check(label.Text == "Save and launch", "A hidden window is not walked.");
            window.Show(); Pump(600);
            check(label.Text == "Guardar y lanzar", "Showing it again translates it.");

            // Texts with digits change all the time (progress, sizes): translated, but never cached.
            Localizer.T("Save and launch");
            var cached = Localizer.CachedTexts;
            for (var i = 0; i < 50; i++) Localizer.T("Downloading " + i + "%");
            check(Localizer.CachedTexts == cached, "Texts with digits must not fill the translation cache.");

            Localizer.SetLanguage(Localizer.English);
            check(label.Text == "Save and launch", "Back in English, the text shows its English original.");
            walks = Localizer.Walks;
            label.Text = "Load mods"; Pump(600);
            check(Localizer.Walks == walks && label.Text == "Load mods", "In English, layout changes start no walks.");
        }
        finally { window.Close(); Localizer.SetLanguage(Localizer.English); }
    }
}
