// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Windows;

namespace AmericasLauncher;

public partial class App : Application
{
    public App()
    {
        DispatcherUnhandledException += (_, e) =>
        {
            ReportCrash(e.Exception);
            e.Handled = true;
            // While files are being written (a save swap, an install) the launcher is not closed under it: the job
            // finishes or puts things back first. It can be closed normally afterwards.
            if (IsFileWorkActive?.Invoke() == true) return;
            Shutdown(1);
        };
        AppDomain.CurrentDomain.UnhandledException += (_, e) => ReportCrash(e.ExceptionObject as Exception);
    }

    /// <summary>Set by the main window: true while a download, install or save operation is writing files.</summary>
    public static Func<bool>? IsFileWorkActive { get; set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        // Started by the self-updater: wait for the old version to exit, then delete the files it left behind.
        Services.LauncherUpdateService.FinishUpdate(e.Args);
        base.OnStartup(e);
    }

    private static void ReportCrash(Exception? ex)
    {
        var text = ex?.ToString() ?? "Unknown error";
        try
        {
            var dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Services.ProductInfo.Name);
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "crash.log"), DateTime.Now + Environment.NewLine + text);
        }
        catch { /* logging must never crash the app */ }

        MessageBox.Show(text, Services.ProductInfo.Name + " crashed", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
