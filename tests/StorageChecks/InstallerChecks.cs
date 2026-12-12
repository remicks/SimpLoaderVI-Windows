// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.IO.Compression;
using Microsoft.Win32;
using SimpLoaderVI.Services;

// SimpLoaderVI Setup replaces the Inno Setup installer. These checks use redirected registry keys under
// HKCU\Software\SimpLoaderVI-Tests and folders inside the harness directory; the real Installed apps, Run and Start menu are untouched.
internal static class InstallerChecks
{
    private const string TestRoot = @"Software\SimpLoaderVI-Tests\checks";

    private static string Zip(string folder, params (string Name, string Text)[] entries)
    {
        var path = Path.Combine(folder, "payload-" + Guid.NewGuid().ToString("N") + ".zip");
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        foreach (var (name, text) in entries) { using var writer = new StreamWriter(zip.CreateEntry(name).Open()); writer.Write(text); }
        return path;
    }

    private static bool Refused(Action action)
    {
        try { action(); return false; }
        catch (Exception ex) when (ex is InvalidDataException or InvalidOperationException or IOException) { return true; }
    }

    private static string Repo()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "src", "SimpLoaderVI", "SimpLoaderVI.csproj"))) dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("Repository root not found.");
    }

    public static void Run(string root, Action<bool, string> check)
    {
        // Command line: SimpLoaderVI 4.0.1 passes Inno switches to a downloaded setup; they must still install silently and reopen it.
        var old = SetupOptions.Parse(new[] { "/VERYSILENT", "/SUPPRESSMSGBOXES", "/NORESTART", "/CLOSEAPPLICATIONS", "/NOCANCEL", "/AUTOUPDATE", @"/LOG=C:\Temp\update-setup.log" });
        check(old.Silent && old.Relaunch && old.LogFile == @"C:\Temp\update-setup.log" && old.Folder == null && old.UiTestFolder == null,
            "Setup accepts the Inno switches SimpLoaderVI 4.0.1's in-app updater passes");
        var current = SetupOptions.Parse(SetupOptions.UpdateArguments.ToArray());
        check(current.Silent && current.Relaunch, "Setup's own update switches are --silent --relaunch");
        var plain = SetupOptions.Parse(Array.Empty<string>());
        check(!plain.Silent && !plain.Relaunch && plain.Payload == null && plain.LogFile == null, "Setup started with no switches shows its pages");
        check(SetupOptions.Parse(new[] { "/VERYSILENT", "/DIR=\"C:\\Games\\SimpLoaderVI\"" }).Folder == @"C:\Games\SimpLoaderVI" && SetupOptions.Parse(new[] { "--ui-test", "x", "--payload", "y.zip" }) is { UiTestFolder: "x", Payload: "y.zip" },
            "Setup reads /DIR=, --ui-test and --payload");
        check(SetupOptions.Parse(new[] { "--ui-test" }).UiTestFolder == null && SetupOptions.Parse(new[] { "--dir", " " }).Folder == null, "Setup ignores a switch whose value is missing");
        check(SetupOptions.Parse(SetupOptions.UpdateArguments.Concat(new[] { "--log", @"C:\Temp\update-setup.log" }).ToArray()) is { Silent: true, Relaunch: true, LogFile: @"C:\Temp\update-setup.log", Folder: null },
            "What the updater passes (the update switches and --log) installs silently, reopens SimpLoaderVI and writes the log");
        check(LauncherUpdateService.AfterUpdateArg == "--after-update", "The updater and Setup agree on --after-update");

        // Versions and wiring.
        var repo = Repo();
        string Version(string project) => System.Xml.Linq.XDocument.Load(Path.Combine(repo, project)).Descendants("Version").First().Value;
        check(Version(Path.Combine("src", "SimpLoaderVI", "SimpLoaderVI.csproj")) == Version(Path.Combine("src", "SimpLoaderVI.Setup", "SimpLoaderVI.Setup.csproj")), "SimpLoaderVI and SimpLoaderVI Setup have the same version");
        var build = File.ReadAllText(Path.Combine(repo, "scripts", "Build-Release.ps1"));
        check(build.Contains("-p:AppZip=") && build.Contains("--ui-test") && build.Contains("StartsWith('PASS:')") && !build.Contains("ISCC", StringComparison.OrdinalIgnoreCase) &&
              build.Contains("SimpLoaderVI-v$Version-Setup-win-x64.exe") && build.Contains("SimpLoaderVI-v$Version-Portable-win-x64.zip"),
            "The release build embeds the portable ZIP in Setup, runs the setup UI test, keeps the asset names and no longer needs Inno Setup");
        var project = File.ReadAllText(Path.Combine(repo, "src", "SimpLoaderVI.Setup", "SimpLoaderVI.Setup.csproj"));
        check(project.Contains("LogicalName=\"SimpLoaderVI-app.zip\"") && project.Contains(@"..\SimpLoaderVI\Services\Installation.cs") && project.Contains(@"..\SimpLoaderVI\Themes\ThemeStyles.xaml") && project.Contains(@"..\SimpLoaderVI\Services\ThemeService.cs"),
            "Setup embeds the app ZIP and links SimpLoaderVI's own install code, theme and styles");
        check(File.ReadAllText(Path.Combine(repo, "src", "SimpLoaderVI.Setup", "app.manifest")).Contains("level=\"asInvoker\""), "Setup runs without administrator rights");
        check(!File.Exists(Path.Combine(repo, "installer", "SimpLoaderVI.iss")), "The Inno Setup script is gone");
        var appManifest = File.ReadAllText(Path.Combine(repo, "src", "SimpLoaderVI", "app.manifest"));
        check(File.ReadAllText(Path.Combine(repo, "src", "SimpLoaderVI", "SimpLoaderVI.csproj")).Contains("<ApplicationManifest>app.manifest</ApplicationManifest>") &&
              appManifest.Contains("level=\"asInvoker\"") && appManifest.Contains(">PerMonitorV2<") && appManifest.Contains("<longPathAware") && appManifest.Contains(">true</longPathAware>"),
            "SimpLoaderVI declares per-monitor DPI and long paths like Setup, without administrator rights");
        if (!OperatingSystem.IsWindows()) return;

        Registry.CurrentUser.DeleteSubKeyTree(@"Software\SimpLoaderVI-Tests", false);
        var work = Path.Combine(root, "installer-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        var install = new Installation
        {
            UninstallKey = TestRoot + @"\Uninstall\SimpLoaderVI", InnoUninstallKey = TestRoot + @"\Uninstall\" + Installation.InnoAppId + "_is1",
            RunKey = TestRoot + @"\Run", StartMenuFolder = Path.Combine(work, "start"), DesktopFolder = Path.Combine(work, "desktop")
        };
        try
        {
            check(new Installation().UninstallKey == @"Software\Microsoft\Windows\CurrentVersion\Uninstall\SimpLoaderVI" &&
                new Installation().InnoUninstallKey == @"Software\Microsoft\Windows\CurrentVersion\Uninstall\{61A74670-915D-47F0-94CC-A2AA03670C7E}_is1" &&
                new Installation().RunKey == WindowsStartup.RunKey && Installation.RunValueName == WindowsStartup.ValueName,
                "Setup registers under HKCU ...\\Uninstall\\SimpLoaderVI, knows the old Inno key and uses SimpLoaderVI's own Run value");
            check(Installation.ExitSuccess == 0 && Installation.ExitCancelled == 1602 && Installation.ExitFailed == 1603 && Installation.ExitNotInstalled == 1605, "Setup and --uninstall use MSI-style exit codes");
            check(Installation.DefaultFolder.EndsWith(Path.Combine("Programs", "SimpLoaderVI"), StringComparison.OrdinalIgnoreCase), "The default folder is %LOCALAPPDATA%\\Programs\\SimpLoaderVI, as with the old installer");

            // Where setup may install.
            var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            foreach (var bad in new[] { @"C:\", local, Path.Combine(local, "Programs"), Path.Combine(local, "SimpLoaderVI"), Path.Combine(local, "SimpLoaderVI-NativeData"),
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                @"\\server\share\SimpLoaderVI", "//server/share/SimpLoaderVI", @"relative\SimpLoaderVI", "", "   ", @"C:\Games\Simp*Loader" })
                check(!Installation.IsSafeTarget(bad), "Setup refuses to install into " + (bad.Trim().Length == 0 ? "an empty path" : bad));
            check(Installation.IsSafeTarget(Installation.DefaultFolder) && Installation.IsSafeTarget(Path.Combine(work, "SimpLoaderVI")), "Setup installs into the default or a dedicated folder");
            var other = Path.Combine(work, "other"); Directory.CreateDirectory(other); File.WriteAllText(Path.Combine(other, "notes.txt"), "mine");
            var empty = Path.Combine(work, "empty"); Directory.CreateDirectory(empty);
            check(Installation.IsEmptyOrExistingInstall(Path.Combine(work, "missing")) && Installation.IsEmptyOrExistingInstall(empty) && !Installation.IsEmptyOrExistingInstall(other),
                "Setup accepts a new or empty folder and refuses one with unrelated files");
            check(Refused(() => Installation.InstallFiles(Zip(work, ("SimpLoaderVI.exe", "x")), other, work, null)) && File.ReadAllText(Path.Combine(other, "notes.txt")) == "mine" && Directory.GetFiles(other).Length == 1,
                "Installing into a folder with unrelated files changes nothing");

            // The payload.
            check(Refused(() => Installation.ExtractPayload(Zip(work, ("../evil.exe", "x"), ("SimpLoaderVI.exe", "x")), work, null)), "A payload path that climbs out of the folder is refused");
            check(Refused(() => Installation.ExtractPayload(Zip(work, ("C:/evil.exe", "x"), ("SimpLoaderVI.exe", "x")), work, null)), "A payload with a drive path is refused");
            check(Refused(() => Installation.ExtractPayload(Zip(work, ("readme.txt", "x")), work, null)), "A payload without SimpLoaderVI.exe is refused");
            check(Refused(() => Installation.ExtractPayload(Zip(work, ("SimpLoaderVI.exe", "x"), ("simploadervi.EXE", "y")), work, null)), "A payload with two SimpLoaderVI.exe files is refused");
            check(Refused(() => Installation.ExtractPayload(Zip(work, ("sub/SimpLoaderVI.exe", "x")), work, null)), "SimpLoaderVI.exe must be at the payload's root");
            check(Refused(() => Installation.ExtractPayload(Zip(work, ("SimpLoaderVI.exe", "x")), work, new Version(9, 9, 9))), "A payload that isn't setup's version is refused");

            // Fresh install.
            var folder = Path.Combine(work, "Programs", "SimpLoaderVI");
            var payload = Zip(work, ("SimpLoaderVI.exe", "build 1"), ("Data/runners.json", "{}"), ("licenses/OFL-BowlbyOne.txt", "ofl"));
            var files = Installation.InstallFiles(payload, folder, work, null);
            check(File.ReadAllText(Path.Combine(folder, "SimpLoaderVI.exe")) == "build 1" && File.Exists(Path.Combine(folder, "Data", "runners.json")) && files.Count == 3,
                "Setup installs the payload's program files");
            check(Installation.ReadProgramFiles(folder) is { } listed && listed.Contains("SimpLoaderVI.exe") && listed.Contains(Path.Combine("Data", "runners.json")) && Installation.IsSetupFolder(folder),
                "Setup records the program files it installed, which marks the folder as installed for the updater");
            File.WriteAllText(Path.Combine(folder, "user-notes.txt"), "keep me");
            Installation.InstallFiles(Zip(work, ("SimpLoaderVI.exe", "build 2")), folder, work, null);
            check(File.ReadAllText(Path.Combine(folder, "SimpLoaderVI.exe")) == "build 2" && File.Exists(Path.Combine(folder, "Data", "runners.json")) && File.Exists(Path.Combine(folder, "user-notes.txt")) &&
                !Directory.EnumerateDirectories(folder, ".setup-backup-*").Any(), "Updating replaces program files, keeps other files and leaves no backup behind");
            var locked = Path.Combine(folder, "Data", "runners.json");
            using (new FileStream(locked, FileMode.Open, FileAccess.Read, FileShare.None))
                check(Refused(() => Installation.InstallFiles(Zip(work, ("SimpLoaderVI.exe", "build 3"), ("Data/runners.json", "new")), folder, work, null)) &&
                    File.ReadAllText(Path.Combine(folder, "SimpLoaderVI.exe")) == "build 2", "A failed update puts the previous program files back");

            // Registration and finding the install.
            check(install.ExistingFolder() == null, "No install is found before setup registers one");
            install.Register(folder, 1234567, new Version(4, 0, 2));
            using (var key = Registry.CurrentUser.OpenSubKey(install.UninstallKey)!)
            {
                var exe = Path.Combine(folder, "SimpLoaderVI.exe");
                check(key.GetValue("DisplayName") as string == "SimpLoaderVI" && key.GetValue("DisplayVersion") as string == "4.0.2" && key.GetValue("Publisher") as string == "remicks" &&
                    key.GetValue("InstallLocation") as string == folder && key.GetValue("DisplayIcon") as string == exe + ",0", "The Installed apps entry names SimpLoaderVI, its version, publisher, folder and icon");
                check(key.GetValue("UninstallString") as string == "\"" + exe + "\" --uninstall" && key.GetValue("QuietUninstallString") as string == "\"" + exe + "\" --uninstall --quiet" &&
                    (int)key.GetValue("NoModify")! == 1 && (int)key.GetValue("NoRepair")! == 1 && (int)key.GetValue("EstimatedSize")! == 1205, "Installed apps uninstalls with SimpLoaderVI.exe --uninstall");
            }
            check(install.ExistingFolder() == folder && !install.IsInnoInstall(folder), "Setup finds its own install");

            // Shortcuts and start with Windows.
            install.CreateShortcuts(folder, startMenu: true, desktop: true);
            check(Shortcut.TargetOf(install.StartMenuShortcut) == Path.Combine(folder, "SimpLoaderVI.exe") && File.Exists(install.DesktopShortcut), "Setup creates the Start menu and desktop shortcuts");
            check(Path.GetFileName(install.StartMenuShortcut) == "SimpLoaderVI.lnk" && Path.GetFileName(install.DesktopShortcut) == "SimpLoaderVI.lnk", "The shortcuts keep the old installer's names");
            install.CreateShortcuts(folder, startMenu: true, desktop: false);
            check(File.Exists(install.StartMenuShortcut) && !File.Exists(install.DesktopShortcut), "Turning a shortcut off removes it");
            install.SetStartWithWindows(folder, true);
            check(install.StartsWithWindows() && install.StartupCommand() == "\"" + Path.Combine(folder, "SimpLoaderVI.exe") + "\" --startup",
                "Start with Windows writes the same --startup command SimpLoaderVI's own setting does");
            check(Installation.RunCommand(folder) == WindowsStartup.Command(Path.Combine(folder, "SimpLoaderVI.exe"), inTray: false), "Setup's startup command matches WindowsStartup.Command");
            using (var run = Registry.CurrentUser.CreateSubKey(install.RunKey)) run.SetValue(Installation.RunValueName, "\"" + Path.Combine(folder, "SimpLoaderVI.exe") + "\" --startup --tray");
            install.SetStartWithWindows(folder, true);
            check(install.StartupCommand()!.EndsWith("--tray", StringComparison.Ordinal), "An existing start-in-tray choice for this copy is kept");

            // Uninstall keeps user files and settings.
            check(Refused(() => install.Uninstall(other, Path.Combine(work, "trash"))) && File.Exists(Path.Combine(other, "notes.txt")), "Uninstall refuses a folder that isn't a SimpLoaderVI install");
            var trash = Path.Combine(work, "trash");
            install.Uninstall(folder, trash);
            check(!File.Exists(Path.Combine(folder, "SimpLoaderVI.exe")) && !File.Exists(Path.Combine(folder, "Data", "runners.json")) && !File.Exists(Path.Combine(folder, Installation.ManifestName)) &&
                File.ReadAllText(Path.Combine(folder, "user-notes.txt")) == "keep me", "Uninstall removes the program files and keeps files setup didn't install");
            check(install.ExistingFolder() == null && Registry.CurrentUser.OpenSubKey(install.UninstallKey) == null && !install.StartsWithWindows() && !File.Exists(install.StartMenuShortcut),
                "Uninstall removes the Installed apps entry, start with Windows and shortcuts");

            // Taking over an install made by the old Inno Setup installer.
            var inno = Path.Combine(work, "Inno", "SimpLoaderVI");
            Directory.CreateDirectory(inno);
            foreach (var name in new[] { "SimpLoaderVI.exe", "unins000.exe", "unins000.dat", "notes.txt" }) File.WriteAllText(Path.Combine(inno, name), name);
            using (var key = Registry.CurrentUser.CreateSubKey(install.InnoUninstallKey))
            { key.SetValue("InstallLocation", inno + "\\"); key.SetValue("UninstallString", "\"" + Path.Combine(inno, "unins000.exe") + "\""); key.SetValue("DisplayVersion", "4.0.1"); }
            check(install.ExistingFolder() == inno && install.IsInnoInstall(inno) && install.IsInnoInstall(inno + "\\") && Installation.IsSetupFolder(inno), "Setup finds an install made by the old Inno Setup installer");
            check(Installation.IsEmptyOrExistingInstall(inno), "Setup may install over an Inno install's folder");
            Installation.InstallFiles(Zip(work, ("SimpLoaderVI.exe", "new")), inno, work, null);
            install.RemoveInnoLeftovers(inno);
            install.Register(inno, 1, new Version(4, 0, 2));
            check(!File.Exists(Path.Combine(inno, "unins000.exe")) && !File.Exists(Path.Combine(inno, "unins000.dat")) && File.Exists(Path.Combine(inno, "notes.txt")) &&
                Registry.CurrentUser.OpenSubKey(install.InnoUninstallKey) == null && install.ExistingFolder() == inno, "Setup removes the Inno uninstaller and its Installed apps entry, so SimpLoaderVI has one entry");
            using (var key = Registry.CurrentUser.CreateSubKey(install.InnoUninstallKey)) key.SetValue("InstallLocation", other);
            install.RemoveInnoLeftovers(inno);
            check(Registry.CurrentUser.OpenSubKey(install.InnoUninstallKey) != null, "An Inno entry for a different, existing folder is left alone");
            Registry.CurrentUser.DeleteSubKeyTree(install.InnoUninstallKey, false);

            // Registrations that can't be trusted are ignored.
            foreach (var location in new[] { @"\\server\share\SimpLoaderVI", "relative", Path.Combine(work, "nothing-here") })
            {
                using (var key = Registry.CurrentUser.CreateSubKey(TestRoot + @"\Bad")) key.SetValue("InstallLocation", location);
                check(Installation.RegisteredFolder(TestRoot + @"\Bad") == null, "A registration pointing at " + location + " is ignored");
            }
            install.Uninstall(inno, trash);
            check(!File.Exists(Path.Combine(inno, "SimpLoaderVI.exe")) && File.Exists(Path.Combine(inno, "notes.txt")) && install.ExistingFolder() == null, "Uninstalling a taken-over install keeps the user's own files");

            check(UninstallCommand.Requested(new[] { "--uninstall", "--quiet" }) && !UninstallCommand.Requested(new[] { "--tray" }), "SimpLoaderVI.exe recognises --uninstall");

            // Files in use at uninstall go to a trash folder that a helper removes after SimpLoaderVI exits (the helper is not started here).
            var trashFolder = Installation.TrashFolderFor(folder);
            var cleanup = UninstallCommand.TrashCleanup(trashFolder);
            check(cleanup != null && !cleanup.UseShellExecute && cleanup.Environment[UninstallCommand.TrashVariable] == Path.TrimEndingDirectorySeparator(Path.GetFullPath(trashFolder)) &&
                cleanup.Arguments.Contains("rmdir /s /q \"%" + UninstallCommand.TrashVariable + "%\"") && !cleanup.Arguments.Contains(trashFolder, StringComparison.OrdinalIgnoreCase),
                "The uninstall trash folder is removed after exit, with its path passed as data");
            foreach (var notTrash in new[] { work, folder, Path.Combine(work, "SimpLoaderVI-uninstall-notaguid"), Path.Combine(work, "Other-uninstall-" + Guid.NewGuid().ToString("N")), @"\\server\share\SimpLoaderVI-uninstall-" + Guid.NewGuid().ToString("N") })
                check(UninstallCommand.TrashCleanup(notTrash) == null, "Only an uninstall trash folder is removed after exit: " + notTrash);
        }
        finally
        {
            Registry.CurrentUser.DeleteSubKeyTree(@"Software\SimpLoaderVI-Tests", false);
        }
    }
}
