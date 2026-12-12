// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace SimpLoaderVI.Services;

/// <summary>
/// "SimpLoaderVI.exe --uninstall [--quiet]", the command Windows Installed apps runs for a copy installed by SimpLoaderVI Setup.
/// Removes the program files, shortcuts, startup entry and registration; settings, loaders and saves in %LOCALAPPDATA%\SimpLoaderVI
/// and the games' own folders are kept. Exit codes: 0 removed, 1602 the user said No, 1603 SimpLoaderVI is running or removal
/// failed, 1605 this copy wasn't installed by setup.
/// </summary>
[SupportedOSPlatform("windows")]
public static class UninstallCommand
{
    public static bool Requested(string[] args) => Array.Exists(args, a => a.Equals("--uninstall", StringComparison.OrdinalIgnoreCase));

    public static int Run(string[] args)
    {
        var quiet = Array.Exists(args, a => a.Equals("--quiet", StringComparison.OrdinalIgnoreCase));
        var folder = Path.TrimEndingDirectorySeparator(Path.GetFullPath(AppContext.BaseDirectory));
        var install = new Installation();
        if (install.ExistingFolder() is not { } registered || !Installation.SameFolder(registered, folder))
        {
            Tell(quiet, "This copy of SimpLoaderVI wasn't installed with SimpLoaderVI Setup, so there is nothing to uninstall. Exit it and delete its folder to remove it:\n" + folder, Information);
            return Installation.ExitNotInstalled;
        }
        // Holding the single-instance lock keeps SimpLoaderVI from starting while its files are removed.
        using var instance = new SingleInstance(TimeSpan.Zero);
        if (!instance.IsOwner)
        {
            Tell(quiet, "SimpLoaderVI is running. Close it (Exit in its tray menu), then uninstall again.", Information);
            return Installation.ExitFailed;
        }
        if (!quiet && MessageBoxW(IntPtr.Zero, "Remove SimpLoaderVI from this PC?\n\nThis removes SimpLoaderVI's program files from:\n" + folder +
                "\n\nYour settings, loaders and saves in " + Paths.Root + " and your game folders are kept in case you reinstall.", Title, YesNo | Question | DefaultSecond) != IdYes)
            return Installation.ExitCancelled;
        try
        {
            Environment.CurrentDirectory = Path.GetTempPath();
            install.Uninstall(folder, Installation.TrashFolderFor(folder));
            Tell(quiet, "SimpLoaderVI was removed. Your settings were kept in " + Paths.Root + ".", Information);
            return Installation.ExitSuccess;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or System.Security.SecurityException)
        {
            Tell(quiet, "SimpLoaderVI could not be fully removed: " + ex.Message, Warning);
            return Installation.ExitFailed;
        }
    }

    private const string Title = "Uninstall SimpLoaderVI";
    private const uint YesNo = 0x4, Information = 0x40, Warning = 0x30, Question = 0x20, DefaultSecond = 0x100;
    private const int IdYes = 6;
    private static void Tell(bool quiet, string text, uint icon) { if (!quiet) MessageBoxW(IntPtr.Zero, text, Title, icon); }
    [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern int MessageBoxW(IntPtr owner, string text, string caption, uint type);
}
