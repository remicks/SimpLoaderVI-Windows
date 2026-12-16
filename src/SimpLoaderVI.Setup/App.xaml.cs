// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI.Setup;

/// <summary>SimpLoaderVI's installer look (Vice Nights, dark, Bowlby One); the user's own theme lives in the app and is not read here.</summary>
public partial class SetupApp : Application
{
    private SetupOptions? options;
    private SetupWindow? window;
    private int failed;

    public SetupApp()
    {
        // An unexpected error (a COM error from the shell, an odd path, a Win32 error) must not end in the Windows crash
        // dialog: it is logged, setup exits with 1603 and, in the in-app updater's silent mode, SimpLoaderVI is started again.
        DispatcherUnhandledException += (_, e) => { e.Handled = true; Fail(e.Exception, terminating: false); };
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Fail(e.ExceptionObject as Exception, terminating: true);
        TaskScheduler.UnobservedTaskException += (_, e) => { e.SetObserved(); WriteLog("Background task error: " + e.Exception.GetBaseException().Message); };
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        options = SetupOptions.Parse(e.Args);
        ThemeService.Apply(new AppConfig { AccentName = ThemeCatalog.ViceNightsPreset });
        window = new SetupWindow(options);
        MainWindow = window;
        if (options.Silent && options.UiTestFolder == null)
        {
            // The in-app updater's one-step update: no pages, no questions.
            Shutdown(await window.RunSilentAsync());
            return;
        }
        window.Closed += (_, _) => Shutdown(window.ExitCode);
        if (options.UiTestFolder != null) await window.RunUiTestAsync();
        else window.Show();
    }

    private void Fail(Exception? ex, bool terminating)
    {
        if (Interlocked.Exchange(ref failed, 1) != 0) return;
        WriteLog("Setup failed: unexpected error: " + (ex?.ToString() ?? "unknown error"));
        if (options is { Silent: true, Relaunch: true, UiTestFolder: null })
        {
            // SimpLoaderVI closed for the update: start whatever copy is in the folder now, so the user isn't left without it.
            try { SetupWindow.RelaunchAfterFailure(window?.RelaunchFolder ?? options.Folder ?? new Installation().ExistingFolder(), window?.FilesInstalled == true); }
            catch (Exception relaunch) { WriteLog("SimpLoaderVI could not be started again: " + relaunch.Message); }
        }
        else if (options is { Silent: false, UiTestFolder: null } && !terminating)
        {
            try
            {
                MessageBox.Show("Setup ran into an unexpected problem and stopped:\n" + (ex?.Message ?? "unknown error") +
                    (window?.FilesInstalled == true ? "\n\nThe program files were installed, but setup could not finish. Run setup again." : "") +
                    "\n\nDetails were written to " + LogPath + ".", "SimpLoaderVI setup", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception) { /* nothing more can be shown */ }
        }
        if (terminating) Environment.Exit(Installation.ExitFailed);
        else Shutdown(Installation.ExitFailed);
    }

    /// <summary>The /LOG= or --log file the updater asked for, otherwise a file in %TEMP%.</summary>
    private string LogPath => options?.LogFile ?? Path.Combine(Path.GetTempPath(), "SimpLoaderVI-setup.log");

    private void WriteLog(string line)
    {
        try { File.AppendAllText(LogPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + line + Environment.NewLine); }
        catch (Exception) { /* logging must never fail setup a second time */ }
    }
}
