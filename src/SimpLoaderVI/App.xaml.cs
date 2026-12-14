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
            e.Handled = true;
            // SimpLoaderVI waits in the tray for days: one failed click or refresh must not close it. Only an error that
            // leaves the process in doubt (out of memory, a broken runtime), one during startup, or the same kind of error
            // over and over (a layout or render loop) closes it.
            var fatal = !_started || IsFatal(e.Exception) || Repeating(e.Exception);
            ReportCrash(e.Exception, fatal);
            if (!fatal) return;
            // While files are being written (a save swap, an install) the launcher is not closed under it: the job
            // finishes or puts things back first. It can be closed normally afterwards.
            if (IsFileWorkActive?.Invoke() == true) return;
            Shutdown(1);
        };
        AppDomain.CurrentDomain.UnhandledException += (_, e) => ReportCrash(e.ExceptionObject as Exception, fatal: true);
        // Fire-and-forget tasks (update cleanup, leftover cleanup) that fail are logged, never left to surface later.
        TaskScheduler.UnobservedTaskException += (_, e) => { e.SetObserved(); WriteCrashLog("Background task error (the app kept running):", e.Exception); };
    }

    private bool _started;
    private static readonly Queue<(DateTime At, string Kind)> RecentErrors = new();

    /// <summary>Errors after which the process can't be trusted to keep going.</summary>
    public static bool IsFatal(Exception? ex)
    {
        for (var e = ex; e != null; e = e.InnerException)
            if (e is OutOfMemoryException or InsufficientExecutionStackException or AccessViolationException or InvalidProgramException
                or BadImageFormatException or TypeLoadException or MissingMemberException or TypeInitializationException
                or System.Runtime.InteropServices.SEHException) return true;
        return false;
    }

    /// <summary>True when the same kind of error came at least 5 times within 30 seconds: something keeps failing.</summary>
    private static bool Repeating(Exception ex)
    {
        var now = DateTime.UtcNow;
        var kind = ex.GetType().FullName + "|" + ex.TargetSite?.Name;
        while (RecentErrors.Count > 0 && now - RecentErrors.Peek().At > TimeSpan.FromSeconds(30)) RecentErrors.Dequeue();
        RecentErrors.Enqueue((now, kind));
        return RecentErrors.Count(x => x.Kind == kind) >= 5;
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
        var play = Services.PlayCommand.Requested(e.Args);
        var defaultScope = Services.SingleInstance.DefaultName();
        var playScope = instanceName ?? defaultScope;
        var allowFileHandoff = !defaultScope.EndsWith(".Admin", StringComparison.Ordinal);
        if (!_instance.IsOwner)
        {
            // An elevated receiver cannot trust an inbox writable by its unelevated user account.
            var queued = true;
            if (play != null)
            {
                var ticket = allowFileHandoff ? Services.PlayCommand.Enqueue(Services.Paths.Root, play, playScope) : null;
                queued = ticket != null && Services.SingleInstance.SignalOwner(instanceName);
                if (!queued)
                {
                    var notQueued = ticket == null || Services.PlayCommand.Withdraw(Services.Paths.Root, ticket, playScope);
                    var culture = System.Globalization.CultureInfo.CurrentUICulture;
                    Services.Localizer.SetLanguage(culture.Name.StartsWith("zh", StringComparison.OrdinalIgnoreCase)
                        ? culture.Name : culture.TwoLetterISOLanguageName);
                    var message = !allowFileHandoff
                        ? "Open the administrator copy of SimpLoaderVI and launch the runner from its Library page."
                        : notQueued
                            ? "The shortcut was not queued. Open SimpLoaderVI and launch the runner from its Library page."
                            : "Shortcut receipt could not be confirmed. Check SimpLoaderVI Activity before retrying.";
                    System.Windows.MessageBox.Show(Services.Localizer.T(message), Services.ProductInfo.Name,
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else if (!Services.WindowsStartup.IsStartupLaunch(e.Args)) Services.SingleInstance.SignalOwner(instanceName);
            _instance.Dispose();
            _instance = null;
            Shutdown(queued ? 0 : 1);
            return;
        }

        var window = new MainWindow();
        MainWindow = window;
        _instance.Listen(() => Dispatcher.BeginInvoke(() => window.HandleOtherInstance(playScope, allowFileHandoff)));
        if (allowFileHandoff) window.HandleOtherInstance(playScope, allowFileHandoff, showIfEmpty: false);
        window.Open(startInTray: Services.WindowsStartup.StartInTray(e.Args));
        if (play != null) window.PlayFromCommand(play);
        _started = true;
#if DEBUG
        if (Services.Paths.IsReview) window.OpenReviewController();
#endif
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _instance?.Dispose();
        base.OnExit(e);
    }

    private static string CrashLogPath => Path.Combine(Services.Paths.LocalData, Services.ProductInfo.Name, "crash.log");

    /// <summary>Writes the error to crash.log, with personal details hidden (the file is what users attach to a report).</summary>
    internal static void WriteCrashLog(string heading, Exception? ex)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(CrashLogPath)!);
            File.WriteAllText(CrashLogPath, DateTime.Now + Environment.NewLine + heading + Environment.NewLine + Services.Redact.Text(ex?.ToString() ?? "Unknown error"));
        }
        catch { /* logging must never crash the app */ }
    }

    private static bool _showingError;

    /// <summary>Logs the error and tells the user briefly (the stack trace stays in crash.log, not on screen).</summary>
    private void ReportCrash(Exception? ex, bool fatal)
    {
        WriteCrashLog(fatal ? "SimpLoaderVI stopped after this error:" : "Unexpected error (SimpLoaderVI kept running):", ex);
        string message;
        try { message = Services.Redact.Text(ex?.Message ?? "Unknown error"); }
        catch { message = "Unknown error"; }
        var text = (fatal ? "SimpLoaderVI ran into a problem it can't recover from and will close.\n\n"
                          : "Something went wrong, but SimpLoaderVI kept running. If it keeps happening, restart SimpLoaderVI.\n\n") +
                   message + "\n\nThe details were saved to " + CrashLogPath + " (Ctrl+C copies this message).";
        if (fatal)
        {
            try { MessageBox.Show(text, Services.ProductInfo.Name + " crashed", MessageBoxButton.OK, MessageBoxImage.Error); }
            catch { /* nothing more can be shown */ }
            return;
        }
        // One message at a time, shown after the handler returns; errors meanwhile are only logged.
        if (_showingError) return;
        _showingError = true;
        Dispatcher.InvokeAsync(() =>
        {
            try { Services.ThemedMessageBox.Show(null, text, Services.ProductInfo.Name, MessageBoxButton.OK, MessageBoxImage.Warning, MessageBoxResult.OK); }
            catch { /* the error is in crash.log */ }
            finally { _showingError = false; }
        });
    }
}
