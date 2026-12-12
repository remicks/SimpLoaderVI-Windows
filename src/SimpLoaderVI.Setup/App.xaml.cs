// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI.Setup;

/// <summary>SimpLoaderVI's default look (Vice Nights, dark, Bowlby One); the user's own theme lives in the app and is not read here.</summary>
public partial class SetupApp : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ThemeService.Apply(new AppConfig());
        var options = SetupOptions.Parse(e.Args);
        var window = new SetupWindow(options);
        MainWindow = window;
        if (options.Silent && options.UiTestFolder == null)
        {
            // The in-app updater's one-step update: no pages, no questions.
            Shutdown(await window.RunSilentAsync());
            return;
        }
        window.Closed += (_, _) => Shutdown(window.ExitCode);
        window.Show();
    }
}
