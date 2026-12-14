// SPDX-License-Identifier: GPL-3.0-only
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class TrayPolicyChecks
{
    public static void Run(Action<bool, string> check)
    {
        foreach (var args in new[]
        {
            Array.Empty<string>(),
            new[] { "--startup" },
            new[] { "--play", "nvidia" },
            new[] { "--after-update", "4.1.1" }
        })
        {
            var requested = WindowsStartup.StartInTray(args);
            var trayCalls = 0;
            var prepared = 0;
            var shown = 0;
            bool Open(bool preference) => TrayStartup.Open(requested, preference,
                () => { trayCalls++; return true; }, () => prepared++, () => shown++);
            check(!Open(false) && trayCalls == 0 && prepared == 1 && shown == 1,
                "Without a tray request or saved preference, show the app normally.");
            check(Open(true) && trayCalls == 1 && prepared == 1 && shown == 1,
                "The saved start-in-tray preference also applies to ordinary launch without a Windows Run entry.");
        }

        var signInTray = WindowsStartup.StartInTray(["--STARTUP", "--TRAY"]);
        var visibleCalls = 0;
        check(TrayStartup.Open(signInTray, false, () => true, () => visibleCalls++, () => visibleCalls++) && visibleCalls == 0,
            "The existing explicit tray sign-in command works even with the saved preference off.");
        check(!TrayStartup.Open(signInTray, false, () => false, () => visibleCalls++, () => visibleCalls++) && visibleCalls == 2,
            "A failed tray launch falls back to a prepared, visible window.");
        check(new AppConfig().StartInTray && !WindowsStartup.StartInTray(["--tray"]),
            "The existing default and explicit sign-in flag behavior are unchanged.");

        var hiding = 0;
        var restoring = 0;
        TrayStartup.Toggle(visible: true, minimized: false, modalOpen: false, () => hiding++, () => restoring++);
        TrayStartup.Toggle(visible: false, minimized: false, modalOpen: false, () => hiding++, () => restoring++);
        TrayStartup.Toggle(visible: true, minimized: true, modalOpen: false, () => hiding++, () => restoring++);
        check(hiding == 1 && restoring == 2, "A tray click hides the open window and restores a minimized or hidden one.");
        TrayStartup.Toggle(visible: true, minimized: false, modalOpen: true, () => hiding++, () => restoring++);
        check(hiding == 1 && restoring == 2, "The tray toggle does not disrupt a modal interaction.");
    }
}
