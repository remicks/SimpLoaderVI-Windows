// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;

namespace SimpLoaderVI;

public partial class App : Application
{
    public App()
    {
        // Even an unhandled native driver fault in the helper must not invoke the launcher's crash-file/dialog path.
        if (Services.GraphicsCapabilities.IsProbeInvocation(Environment.GetCommandLineArgs().Skip(1).ToArray())) return;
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

    private Services.SingleInstance? _instance;

    protected override void OnStartup(StartupEventArgs e)
    {
        // Native driver queries never initialize the launcher, settings, tray, updater or single-instance listener.
        if (Services.GraphicsCapabilities.IsProbeInvocation(e.Args))
        {
            try
            {
                var result = Services.NativeGraphicsProbe.Inspect();
                using var output = new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true };
                output.Write(System.Text.Json.JsonSerializer.Serialize(result));
                Shutdown(0);
            }
            catch { Shutdown(1); }
            return;
        }
        if (e.Args.FirstOrDefault() == Services.LogRelay.Switch)
        {
            try { Shutdown(Task.Run(() => Services.LogRelay.RunAsync(e.Args)).GetAwaiter().GetResult()); }
            catch { Shutdown(1); }
            return;
        }
        // Windows Installed apps runs "SimpLoaderVI.exe --uninstall" for a copy installed by SimpLoaderVI Setup.
        if (Services.UninstallCommand.Requested(e.Args) && !Services.Paths.IsReview)
        {
            Shutdown(Services.UninstallCommand.Run(e.Args));
            return;
        }
        // Started by the self-updater: wait for the old version to exit, then delete the files it left behind.
        if (!Services.Paths.IsReview) Services.LauncherUpdateService.FinishUpdate(e.Args);
        // Temporary downloads and work folders that an interrupted operation left behind (older than half a day).
        if (!Services.Paths.IsReview) Services.Leftovers.CleanInBackground();
        base.OnStartup(e);

        // One copy per Windows sign-in. After a self-update the old copy may still be closing, so wait for it a while;
        // otherwise a second copy shows the running one (unless Windows started it at sign-in) and exits.
        var afterUpdate = e.Args.Contains(Services.LauncherUpdateService.WaitPidArg) || e.Args.Contains(Services.LauncherUpdateService.AfterUpdateArg);
        var instanceName = Services.Paths.IsReview ? "SimpLoaderVI.Review." + Path.GetFileName(Services.Paths.Root) : null;
        _instance = new Services.SingleInstance(TimeSpan.FromSeconds(afterUpdate ? 20 : 0), instanceName);
        if (!_instance.IsOwner)
        {
            if (!Services.WindowsStartup.IsStartupLaunch(e.Args)) Services.SingleInstance.SignalOwner(instanceName);
            _instance.Dispose();
            _instance = null;
            Shutdown(0);
            return;
        }

        var window = new MainWindow();
        MainWindow = window;
        _instance.Listen(() => Dispatcher.BeginInvoke(window.ShowFromOtherInstance));
        window.Open(startInTray: Services.WindowsStartup.StartInTray(e.Args));
#if DEBUG
        if (Services.Paths.IsReview) window.OpenReviewController();
#endif
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _instance?.Dispose();
        base.OnExit(e);
    }

    private static void ReportCrash(Exception? ex)
    {
        var text = ex?.ToString() ?? "Unknown error";
        try
        {
            var dir = Path.Combine(
                SimpLoaderVI.Services.Paths.LocalData, Services.ProductInfo.Name);
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "crash.log"), DateTime.Now + Environment.NewLine + text);
        }
        catch { /* logging must never crash the app */ }

        MessageBox.Show(text, Services.ProductInfo.Name + " crashed", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
