// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using SimpLoaderVI.Services;

namespace SimpLoaderVI.Setup;

/// <summary>
/// SimpLoaderVI's own per-user installer, laid out like RustyLlama's: a brand panel on the left, then Welcome, Options,
/// Installing and Done pages in the app's Vice Nights look. It installs the portable ZIP embedded in it, takes over an install
/// made by the old Inno Setup installer (so there is one Installed apps entry), and with --silent (or the Inno switches
/// SimpLoaderVI 4.0.1's updater passes) updates the existing copy without questions.
/// </summary>
internal sealed class SetupWindow : Window
{
    private enum Page { Welcome, Options, Installing, Done }
    private readonly SetupOptions options;
    private readonly string? uiTestFolder;
    private readonly Installation install;
    private string? existing;
    private Page page = Page.Welcome;
    private readonly Grid host = new();
    private readonly Dictionary<Page, FrameworkElement> pages = [];
    private readonly TextBlock heading = new() { FontSize = 26, FontWeight = FontWeights.SemiBold, Margin = new(0, 0, 0, 6), TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock intro = new() { TextWrapping = TextWrapping.Wrap, Margin = new(0, 0, 0, 18) };
    private readonly Button back = new() { Content = "Back", Width = 110, HorizontalContentAlignment = HorizontalAlignment.Center, Margin = new(0, 0, 8, 0) }, next = new() { Content = "Next", Width = 110, HorizontalContentAlignment = HorizontalAlignment.Center }, cancel = new() { Content = "Cancel", MinWidth = 90 };
    // Options
    private readonly TextBox folder = new() { Padding = new(8, 6, 8, 6) };
    private readonly CheckBox startMenu = new() { Content = "Start menu shortcut", IsChecked = true }, desktop = new() { Content = "Desktop shortcut" },
        startup = new() { Content = "Start SimpLoaderVI when I sign in to Windows" }, launch = new() { Content = "Open SimpLoaderVI when setup finishes", IsChecked = true };
    // Installing
    private readonly ProgressBar bar = new() { Height = 8, Maximum = 100, Margin = new(0, 4, 0, 10) };
    private readonly TextBlock status = new() { TextWrapping = TextWrapping.Wrap };
    private readonly TextBox log = new() { IsReadOnly = true, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Height = 210, Margin = new(0, 12, 0, 0), FontSize = 12 };
    private readonly TextBlock doneText = new() { TextWrapping = TextWrapping.Wrap };
    private CancellationTokenSource? work;
    private string installedFolder = "";
    private volatile bool installed;
    private bool silentTest, capturedFreshPages;

    /// <summary>The folder being installed into, once known: the app's crash handler starts SimpLoaderVI from it after a failed silent update.</summary>
    internal volatile string? RelaunchFolder;
    /// <summary>True once the new program files are in place (what follows only registers them).</summary>
    internal bool FilesInstalled => installed;

    /// <summary>0 installed, 1602 cancelled, 1603 failed (MSI-style, like RustyLlama's and LootDrop's setup).</summary>
    public int ExitCode { get; private set; } = Installation.ExitCancelled;
    private static readonly Version SetupVersion = Normalize(typeof(SetupWindow).Assembly.GetName().Version);
    private static string VersionText => SetupVersion.ToString(3);
    private bool Silent => options.Silent || silentTest;

    internal SetupWindow(SetupOptions options)
    {
        this.options = options;
        uiTestFolder = options.UiTestFolder == null ? null : Path.GetFullPath(options.UiTestFolder);
        var testing = uiTestFolder != null;
        // UI tests use a throwaway folder and redirected registry keys and shortcut folders; the real ones are never touched.
        install = testing ? new Installation
        {
            UninstallKey = TestKeys + @"\Uninstall\" + Installation.KeyName, InnoUninstallKey = TestKeys + @"\Uninstall\" + Installation.InnoAppId + "_is1",
            RunKey = TestKeys + @"\Run", StartMenuFolder = Path.Combine(uiTestFolder!, "start"), DesktopFolder = Path.Combine(uiTestFolder!, "desktop")
        } : new Installation();
        if (testing) PrepareUiTest();
        existing = install.ExistingFolder();

        var workArea = SystemParameters.WorkArea;
        Title = "SimpLoaderVI " + VersionText + " setup";
        Width = Math.Min(760, workArea.Width); Height = Math.Min(600, workArea.Height);
        MinWidth = Math.Min(640, workArea.Width); MinHeight = Math.Min(480, workArea.Height);
        ResizeMode = ResizeMode.CanResize;
        WindowStartupLocation = WindowStartupLocation.CenterScreen; FontSize = 14;
        Icon = new BitmapImage(new Uri("pack://application:,,,/assets/simp-loader-vi.ico"));
        DialogChrome.Apply(this);
        heading.FontFamily = new FontFamily("Segoe UI");
        intro.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
        folder.Text = options.Folder ?? existing ?? (testing ? Path.Combine(uiTestFolder!, "Programs", Installation.ProductName) : Installation.DefaultFolder);
        // Updating keeps the shortcuts and startup choice the user already has.
        if (existing != null) { startMenu.IsChecked = File.Exists(install.StartMenuShortcut); desktop.IsChecked = File.Exists(install.DesktopShortcut); }
        startup.IsChecked = install.StartsWithWindows();
        pages[Page.Welcome] = Welcome(); pages[Page.Options] = Options(); pages[Page.Installing] = Installing(); pages[Page.Done] = Done();
        foreach (var p in pages.Values) host.Children.Add(p);

        var stripe = new Border { Height = 3 }; stripe.SetResourceReference(Border.BackgroundProperty, "StripeBrush");
        next.Style = (Style)Application.Current.Resources["PrimaryButton"];
        cancel.Background = Brushes.Transparent; cancel.BorderThickness = new Thickness(0);
        var buttons = new DockPanel { Margin = new(0, 16, 0, 0), LastChildFill = false };
        DockPanel.SetDock(cancel, Dock.Left); DockPanel.SetDock(next, Dock.Right); DockPanel.SetDock(back, Dock.Right);
        buttons.Children.Add(cancel); buttons.Children.Add(next); buttons.Children.Add(back);
        back.Click += (_, _) => Go(page - 1); next.Click += async (_, _) => await NextAsync(); cancel.Click += (_, _) => { work?.Cancel(); if (page != Page.Installing) Close(); };
        var content = new DockPanel { Margin = new(30, 26, 30, 22) };
        var top = new StackPanel(); top.Children.Add(heading); top.Children.Add(intro);
        DockPanel.SetDock(top, Dock.Top); DockPanel.SetDock(buttons, Dock.Bottom);
        content.Children.Add(top); content.Children.Add(buttons); content.Children.Add(new ScrollViewer { Content = host, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false });
        // The app's low sunset glow behind the page, as on its own pages.
        var pageArea = new Border { Child = content }; pageArea.SetResourceReference(Border.BackgroundProperty, "BackdropBrush");
        var body = new DockPanel(); var brand = Brand(); DockPanel.SetDock(brand, Dock.Left); body.Children.Add(brand); body.Children.Add(pageArea);
        var root = new DockPanel(); DockPanel.SetDock(stripe, Dock.Top); root.Children.Add(stripe); root.Children.Add(body);
        Content = root;
        Closing += (_, e) => { if (page == Page.Installing && work != null) { e.Cancel = true; work.Cancel(); } };
        Go(Page.Welcome);
    }

    private const string TestKeys = @"Software\SimpLoaderVI-Tests\setup-ui";

    private static Version Normalize(Version? v) => v == null ? new Version(0, 0, 0) : new Version(v.Major, v.Minor, Math.Max(0, v.Build));

    /// <summary>The left panel: wordmark, tagline, the VI logo and what setup does, like RustyLlama's brand panel.</summary>
    private static Border Brand()
    {
        var brand = new Border { Width = 210, Padding = new(22, 28, 18, 22), BorderThickness = new(0, 0, 1, 0) };
        brand.SetResourceReference(Border.BackgroundProperty, "SurfaceBrush"); brand.SetResourceReference(Border.BorderBrushProperty, "SubtleBorderBrush");
        var stack = new StackPanel();
        var name = new TextBlock { Text = Installation.ProductName, FontSize = 30 };
        name.SetResourceReference(TextBlock.FontFamilyProperty, "HeadingFontFamily"); name.SetResourceReference(TextBlock.ForegroundProperty, "BrandBrush");
        name.SetResourceReference(TextBlock.FontWeightProperty, "HeadingFontWeight"); name.SetResourceReference(TextBlock.FontStyleProperty, "BrandFontStyle");
        // The display font is wide: shrink the wordmark to the panel rather than cutting it off.
        stack.Children.Add(new Viewbox { Child = name, Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, HorizontalAlignment = HorizontalAlignment.Left, Margin = new(0, 0, 0, 4) });
        var tag = new TextBlock { Text = "Your setup.\nYour style.", FontSize = 11, Margin = new(2, 0, 0, 22) }; tag.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
        stack.Children.Add(tag);
        stack.Children.Add(new Image { Source = new BitmapImage(new Uri("pack://application:,,,/assets/simp-loader-vi-tray.png")), Width = 150, Height = 150, HorizontalAlignment = HorizontalAlignment.Left });
        var about = new TextBlock { Text = "Version " + VersionText + "\nInstalls for this Windows user.\nNo administrator rights needed.", FontSize = 11, LineHeight = 17, Margin = new(2, 22, 0, 0) };
        about.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush"); stack.Children.Add(about);
        brand.Child = stack;
        return brand;
    }

    private static TextBlock Muted(string text, double top = 6)
    {
        var t = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 12, Margin = new(0, top, 0, 0) };
        t.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
        return t;
    }

    private FrameworkElement Welcome()
    {
        var panel = new StackPanel();
        foreach (var line in new[] { "Launch your local loaders and runners from one place.", "Back up, restore and swap saves with verified backups.",
                     "Keep game setups, mod sets and runner versions in order.", "Wait in the tray and update itself when a new release is out." })
            panel.Children.Add(new TextBlock { Text = "•  " + line, Margin = new(0, 0, 0, 8), TextWrapping = TextWrapping.Wrap });
        panel.Children.Add(Muted("SimpLoaderVI is free software under the GNU GPL v3. The license is installed with it.", 8));
        if (existing != null)
            panel.Children.Add(Muted("SimpLoaderVI is already installed in " + existing + ". Setup will update it and keep your settings, loaders and saves." +
                (install.IsInnoInstall(existing) ? " It also replaces the old installer, so SimpLoaderVI keeps a single entry in Installed apps." : ""), 14));
        return panel;
    }

    private FrameworkElement Options()
    {
        var panel = new StackPanel();
        panel.Children.Add(new TextBlock { Text = "Install folder", Margin = new(0, 0, 0, 6) });
        var browse = new Button { Content = "Browse…", Margin = new(8, 0, 0, 0), MinWidth = 90 };
        browse.Click += (_, _) => { var d = new OpenFolderDialog { Title = "Choose where to install SimpLoaderVI" }; if (d.ShowDialog(this) == true) folder.Text = Path.Combine(d.FolderName, Installation.ProductName); };
        var row = new DockPanel(); DockPanel.SetDock(browse, Dock.Right); row.Children.Add(browse); row.Children.Add(folder); panel.Children.Add(row);
        panel.Children.Add(Muted("Your settings, loaders and saves are kept in " + @"%LOCALAPPDATA%\SimpLoaderVI" + " and your game folders when you update or uninstall."));
        foreach (var box in new[] { startMenu, desktop, startup, launch })
        { box.Style = (Style)Application.Current.Resources["SettingSwitch"]; box.Margin = new(0, box == startMenu ? 20 : 0, 0, 12); panel.Children.Add(box); }
        return panel;
    }

    private FrameworkElement Installing() { var p = new StackPanel(); p.Children.Add(status); p.Children.Add(bar); p.Children.Add(log); return p; }
    private FrameworkElement Done() { var p = new StackPanel(); p.Children.Add(doneText); return p; }

    private void Go(Page target)
    {
        page = target;
        foreach (var (key, element) in pages) element.Visibility = key == target ? Visibility.Visible : Visibility.Collapsed;
        (heading.Text, intro.Text) = target switch
        {
            Page.Welcome => ((existing != null ? "Update SimpLoaderVI to " : "Install SimpLoaderVI ") + VersionText, "Your loaders, runners and settings, together in one place."),
            Page.Options => ("Where and how", "Choose the install folder and shortcuts. Everything SimpLoaderVI needs is included."),
            Page.Installing => (existing != null ? "Updating" : "Installing", "This only takes a moment."),
            _ => ExitCode == Installation.ExitSuccess ? ("Ready when you are", "") : ("Setup did not finish", ""),
        };
        back.Visibility = target == Page.Options ? Visibility.Visible : Visibility.Hidden;
        next.Content = target switch { Page.Welcome => "Get started", Page.Options => existing != null ? "Update" : "Install", Page.Done => "Finish", _ => "Next" };
        next.IsEnabled = target != Page.Installing; cancel.Visibility = target == Page.Done ? Visibility.Hidden : Visibility.Visible;
    }

    private async Task NextAsync()
    {
        switch (page)
        {
            case Page.Welcome: Go(Page.Options); break;
            case Page.Options:
                var path = folder.Text.Trim();
                if (!Installation.IsSafeTarget(path)) { Tell("Install folder", "Choose a dedicated folder for SimpLoaderVI (for example " + Installation.DefaultFolder + ")."); return; }
                if (!Installation.IsEmptyOrExistingInstall(Path.GetFullPath(path))) { Tell("Install folder", "That folder already has other files in it. Choose an empty folder or an existing SimpLoaderVI folder (for example " + Installation.DefaultFolder + ")."); return; }
                Go(Page.Installing); await InstallAsync(); break;
            case Page.Done:
                if (launch.IsChecked == true && installed && uiTestFolder == null) Launch(afterUpdate: false);
                Close(); break;
        }
    }

    private void Launch(bool afterUpdate)
    {
        try { Start(installedFolder, afterUpdate); }
        catch (System.ComponentModel.Win32Exception ex) { Log("SimpLoaderVI could not be started: " + ex.Message); }
    }

    private static void Start(string folder, bool afterUpdate)
    {
        var exe = Path.Combine(folder, Installation.ExeName);
        if (!File.Exists(exe)) return;
        var info = new ProcessStartInfo(exe) { UseShellExecute = false, WorkingDirectory = folder };
        // The same switch the old installer passed after an in-app update: the app waits for the old copy and shows what's new.
        if (afterUpdate) info.ArgumentList.Add(LauncherUpdateArgs.AfterUpdate);
        Process.Start(info)?.Dispose();
    }

    /// <summary>
    /// After a silent update that failed: the in-app updater closed SimpLoaderVI, so start the copy that is in the folder now
    /// (the new one when its files were installed, otherwise the old one, which an install failure puts back). Nothing is
    /// started when a copy from that folder is still running.
    /// </summary>
    internal static void RelaunchAfterFailure(string? folder, bool filesInstalled)
    {
        if (string.IsNullOrWhiteSpace(folder) || !Installation.IsSafeTarget(folder)) return;
        var running = RunningCopies(folder);
        var any = running.Count > 0;
        foreach (var p in running) p.Dispose();
        if (!any) Start(folder, afterUpdate: filesInstalled);
    }

    private void Log(string line)
    {
        log.AppendText(line + Environment.NewLine); log.ScrollToEnd(); status.Text = line;
        if (options.LogFile is { } file)
            try { File.AppendAllText(file, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + line + Environment.NewLine); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { }
    }

    private Stream? Payload() => options.Payload != null ? File.OpenRead(options.Payload) : typeof(SetupWindow).Assembly.GetManifestResourceStream("SimpLoaderVI-app.zip");

    /// <summary>SimpLoaderVI processes running from the install folder.</summary>
    private static List<Process> RunningCopies(string target)
    {
        var exe = Path.Combine(target, Installation.ExeName);
        var found = new List<Process>();
        foreach (var process in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(Installation.ExeName)))
        {
            try { if (process.MainModule?.FileName is { } f && string.Equals(Path.GetFullPath(f), exe, StringComparison.OrdinalIgnoreCase)) { found.Add(process); continue; } }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { }
            process.Dispose();
        }
        return found;
    }

    /// <summary>Waits for SimpLoaderVI running from the install folder to exit: asks interactively, waits quietly (up to a minute) when silent.</summary>
    private async Task WaitForSimpLoaderToCloseAsync(string target, CancellationToken token)
    {
        var deadline = DateTime.UtcNow.AddSeconds(60);
        while (true)
        {
            var running = RunningCopies(target);
            var any = running.Count > 0;
            foreach (var p in running) p.Dispose();
            if (!any) return;
            if (Silent)
            {
                if (DateTime.UtcNow > deadline) throw new InvalidOperationException("SimpLoaderVI is still running from " + target + ". Close it and run setup again.");
                Log("Waiting for SimpLoaderVI to close…");
                await Task.Delay(1000, token);
                continue;
            }
            if (!Ask("Close SimpLoaderVI", "SimpLoaderVI is running from " + target + ".\n\nClose it (Exit in its tray menu), then press Try again.", "Try again", "Cancel setup"))
                throw new OperationCanceledException();
        }
    }

    private async Task InstallAsync()
    {
        work = new CancellationTokenSource();
        var temp = Path.Combine(Path.GetTempPath(), "SimpLoaderVI-setup-" + Guid.NewGuid().ToString("N"));
        var target = "";
        var updating = false;
        var warnings = new List<string>();
        // After the program files are in place nothing can undo them, so a later step that fails is a warning, not a failed install.
        void Step(string what, Action action)
        {
            try { action(); }
            catch (Exception ex)
            {
                warnings.Add(what + ": " + ex.Message);
                Log("Warning: " + what + " did not work: " + ex.Message);
            }
        }
        try
        {
            target = Path.TrimEndingDirectorySeparator(Path.GetFullPath(folder.Text.Trim()));
            RelaunchFolder = target;
            updating = File.Exists(Path.Combine(target, Installation.ExeName));
            await WaitForSimpLoaderToCloseAsync(target, work.Token);
            Directory.CreateDirectory(temp);
            Log("Unpacking SimpLoaderVI " + VersionText + "…"); bar.Value = 5;
            var zip = Path.Combine(temp, "app.zip");
            await using (var payload = Payload() ?? throw new InvalidOperationException("This setup file does not contain SimpLoaderVI. Download the Setup file again from the releases page."))
            await using (var output = File.Create(zip)) await payload.CopyToAsync(output, work.Token);
            bar.Value = 25;
            Log(updating ? "Updating the program files in " + target + "…" : "Copying program files to " + target + "…");
            var token = work.Token;
            // The size for Installed apps is that of the files setup installed, counted off the UI thread.
            var bytes = await Task.Run(() => Installation.InstallFiles(zip, target, temp, SetupVersion).Sum(f => SizeOf(Path.Combine(target, f))), token);
            installedFolder = target; installed = true; bar.Value = 70;
            // From here on a cancel is not honoured: the registration below takes a moment and keeps the install complete.
            Step("Replacing the old installer", () =>
            {
                if (!install.IsInnoInstall(target) && !Directory.EnumerateFiles(target, "unins*").Any()) return;
                Log("Replacing the old installer's uninstaller and Installed apps entry…");
                install.RemoveInnoLeftovers(target);
            });
            Log("Adding shortcuts and the Installed apps entry…");
            Step("Adding the Installed apps entry", () => install.Register(target, bytes, SetupVersion));
            if (!Silent || !updating)
            {
                Step("Creating the shortcuts", () => install.CreateShortcuts(target, startMenu.IsChecked == true, desktop.IsChecked == true));
                Step("Setting start with Windows", () => install.SetStartWithWindows(target, startup.IsChecked == true));
            }
            bar.Value = 100;
            Log("SimpLoaderVI " + VersionText + " is installed" + (warnings.Count > 0 ? ", with warnings." : "."));
            if (uiTestFolder != null && !capturedFreshPages) { await Task.Delay(100); Snap("3-installing"); }
            ExitCode = Installation.ExitSuccess;
            doneText.Text = "SimpLoaderVI " + VersionText + " is installed in " + target + "." +
                (warnings.Count > 0 ? "\n\nSome finishing steps did not work. Run setup again to finish them:\n• " + string.Join("\n• ", warnings) : "") +
                "\n\nYour settings, loader entries, saves and game files stay in place." +
                "\n\nMake it yours in Settings: themes, fonts, backgrounds and tray behavior. Uninstall any time from Windows Settings > Apps > Installed apps.";
        }
        catch (OperationCanceledException)
        {
            // A cancel can only land before the files are installed; if it ever lands after, the install is not complete.
            ExitCode = installed ? Installation.ExitFailed : Installation.ExitCancelled;
            Log("Setup was cancelled.");
            doneText.Text = installed ? "Setup stopped after installing the program files. Run setup again to finish." : "Setup was cancelled. Nothing was installed or changed.";
            launch.IsChecked = false;
        }
        catch (Exception ex)
        {
            // Any error, not only file errors: a COM, Win32 or path error must end here too, with 1603 and a log line.
            ExitCode = Installation.ExitFailed;
            Log("Setup failed: " + ex.Message + " (" + ex.GetType().Name + ")");
            doneText.Text = "SimpLoaderVI could not be " + (updating ? "updated" : "installed") + ":\n" + ex.Message +
                (installed ? "\n\nThe program files were installed, but setup could not finish. Run setup again." : "\n\nNo program files were changed.");
            launch.IsChecked = false;
        }
        finally
        {
            work.Dispose(); work = null;
            try { if (Directory.Exists(temp)) Directory.Delete(temp, true); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
        Go(Page.Done);
    }

    private static long SizeOf(string file)
    {
        try { return new FileInfo(file).Length; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return 0; }
    }

    /// <summary>--silent: the in-app updater's one-step install over the existing copy, then (with --relaunch or /AUTOUPDATE) SimpLoaderVI reopens.</summary>
    public async Task<int> RunSilentAsync()
    {
        var path = folder.Text.Trim();
        if (!Installation.IsSafeTarget(path) || !Installation.IsEmptyOrExistingInstall(Path.GetFullPath(path)))
        { Log("Setup failed: " + path + " is not a folder SimpLoaderVI can be installed in."); return ExitCode = Installation.ExitFailed; }
        Go(Page.Installing);
        await InstallAsync();
        if (options.Relaunch)
        {
            if (installed) Launch(afterUpdate: true);
            // A failed update puts the previous program files back: start that copy, as the updater closed it.
            else if (ExitCode == Installation.ExitFailed)
            {
                try { RelaunchAfterFailure(RelaunchFolder, filesInstalled: false); }
                catch (System.ComponentModel.Win32Exception ex) { Log("SimpLoaderVI could not be started: " + ex.Message); }
            }
        }
        return ExitCode;
    }

    private void Tell(string title, string message) => Ask(title, message, "OK", null);

    /// <summary>A small dialog in setup's own look, instead of the white Windows message box.</summary>
    private bool Ask(string title, string message, string ok, string? cancelText)
    {
        var dialog = new Window
        {
            Title = title, Width = 460, SizeToContent = SizeToContent.Height, ResizeMode = ResizeMode.NoResize, ShowInTaskbar = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, Owner = IsVisible ? this : null, Icon = Icon, FontSize = 14
        };
        DialogChrome.Apply(dialog);
        var yes = new Button { Content = ok, MinWidth = 100, IsDefault = true, Style = (Style)Application.Current.Resources["PrimaryButton"] };
        yes.Click += (_, _) => dialog.DialogResult = true;
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new(0, 16, 0, 0) };
        if (cancelText != null) { var no = new Button { Content = cancelText, MinWidth = 100, IsCancel = true, Margin = new(0, 0, 8, 0) }; buttons.Children.Add(no); }
        buttons.Children.Add(yes);
        var titleText = new TextBlock { Text = title, FontSize = 18, Margin = new(0, 0, 0, 12) };
        titleText.SetResourceReference(TextBlock.FontFamilyProperty, "HeadingFontFamily"); titleText.SetResourceReference(TextBlock.FontWeightProperty, "HeadingFontWeight");
        var panel = new StackPanel { Margin = new(24, 20, 24, 20) };
        panel.Children.Add(titleText); panel.Children.Add(new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap }); panel.Children.Add(buttons);
        dialog.Content = panel;
        return dialog.ShowDialog() == true;
    }

    // ---------- --ui-test <folder> ----------

    /// <summary>A fake Inno Setup install of 4.0.1 in the test folder, registered under the redirected test keys, so the test covers taking it over.</summary>
    private void PrepareUiTest()
    {
        // Only a new or empty folder, or one an earlier UI test made, is used: the test never deletes anything else.
        if (Directory.Exists(uiTestFolder) && Directory.EnumerateFileSystemEntries(uiTestFolder!).Any())
        {
            if (!File.Exists(Path.Combine(uiTestFolder!, "setup-ui-result.txt"))) throw new InvalidOperationException("--ui-test needs a new or empty folder: " + uiTestFolder);
            Directory.Delete(uiTestFolder!, true);
        }
        Directory.CreateDirectory(uiTestFolder!);
        Registry.CurrentUser.DeleteSubKeyTree(@"Software\SimpLoaderVI-Tests", false);
        CreateFakeInnoInstall();
    }

    private string CreateFakeInnoInstall()
    {
        var old = Path.Combine(uiTestFolder!, "Programs", Installation.ProductName);
        Directory.CreateDirectory(old);
        File.WriteAllText(Path.Combine(old, Installation.ExeName), "old SimpLoaderVI 4.0.1 placeholder");
        File.WriteAllText(Path.Combine(old, "unins000.exe"), "old Inno uninstaller placeholder");
        File.WriteAllText(Path.Combine(old, "unins000.dat"), "old Inno uninstall log placeholder");
        using var inno = Registry.CurrentUser.CreateSubKey(install.InnoUninstallKey);
        inno.SetValue("InstallLocation", old + "\\"); inno.SetValue("DisplayVersion", "4.0.1"); inno.SetValue("DisplayName", "SimpLoaderVI 4.0.1");
        inno.SetValue("UninstallString", "\"" + Path.Combine(old, "unins000.exe") + "\"");
        // Inno made the Start menu shortcut by default; the desktop one was opt-in.
        Shortcut.Create(install.StartMenuShortcut, Path.Combine(old, Installation.ExeName), old, "SimpLoaderVI");
        return old;
    }

    private void Snap(string name)
    {
        if (Content is not FrameworkElement root || uiTestFolder == null) return;
        var folderText = folder.Text;
        var done = doneText.Text;
        var activity = log.Text;
        var phase = status.Text;
        var width = root.Width; var height = root.Height;
        const string publicPath = @"C:\Apps\SimpLoaderVI";
        try
        {
            root.Width = 760; root.Height = 600;
            folder.Text = publicPath;
            if (!string.IsNullOrEmpty(installedFolder))
            {
                doneText.Text = done.Replace(installedFolder, publicPath, StringComparison.OrdinalIgnoreCase);
                log.Text = activity.Replace(installedFolder, publicPath, StringComparison.OrdinalIgnoreCase);
                status.Text = phase.Replace(installedFolder, publicPath, StringComparison.OrdinalIgnoreCase);
            }
            // Render the production layout directly without creating or showing a native window.
            root.Measure(new Size(760, 600));
            root.Arrange(new Rect(0, 0, 760, 600));
            root.UpdateLayout();
            var (w, h) = ((int)Math.Ceiling(root.ActualWidth), (int)Math.Ceiling(root.ActualHeight));
            if (w <= 0 || h <= 0) return;
            var visual = new DrawingVisual();
            using (var dc = visual.RenderOpen())
            {
                dc.DrawRectangle(Background, null, new Rect(0, 0, w, h));
                dc.DrawRectangle(new VisualBrush(root), null, new Rect(0, 0, w, h));
            }
            var bitmap = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32); bitmap.Render(visual);
            var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using var file = File.Create(Path.Combine(uiTestFolder, "setup-" + name + ".png")); encoder.Save(file);
        }
        finally { root.Width = width; root.Height = height; folder.Text = folderText; doneText.Text = done; log.Text = activity; status.Text = phase; }
    }

    /// <summary>
    /// --ui-test &lt;folder&gt;: walks every page, takes over a fake Inno install, installs the real payload into the folder with
    /// redirected registry keys and shortcut folders, saves a PNG per page, uninstalls, runs the quiet in-app update with the old
    /// installer's switches, and writes setup-ui-result.txt (PASS or FAIL).
    /// </summary>
    internal async Task RunUiTestAsync()
    {
        var result = Path.Combine(uiTestFolder!, "setup-ui-result.txt");
        var passed = false;
        try
        {
            void Expect(bool ok, string what) { if (!ok) throw new InvalidOperationException(what + "\n\nLog:\n" + log.Text); }
            await Task.Delay(400);
            Expect(existing != null && heading.Text.StartsWith("Update", StringComparison.Ordinal), "The fake Inno install was not detected");
            // Exercise a real fresh install into an isolated fixture folder for the review images.
            var fresh = Path.Combine(uiTestFolder!, "Fresh", Installation.ProductName);
            existing = null; folder.Text = fresh;
            startMenu.IsChecked = true; desktop.IsChecked = startup.IsChecked = false;
            Go(Page.Welcome); Snap("1-welcome");
            await NextAsync(); Snap("2-options");
            Expect((string)next.Content == "Install", "Fresh Options does not offer Install");
            await NextAsync(); Snap("4-done"); capturedFreshPages = true;
            Expect(ExitCode == Installation.ExitSuccess && Installation.SameFolder(installedFolder, fresh), "Fresh fixture install did not complete");
            install.Uninstall(fresh, Path.Combine(uiTestFolder!, "trash"));
            // The fresh install replaced the alternate Installed Apps entry; restore the original fixture.
            existing = CreateFakeInnoInstall();
            folder.Text = existing;
            installed = false; installedFolder = ""; ExitCode = Installation.ExitCancelled;
            Go(Page.Welcome);
            await NextAsync(); Expect(startMenu.IsChecked == true && desktop.IsChecked == false, "Existing shortcuts were not detected");
            startup.IsChecked = true;
            Expect(page == Page.Options && back.Visibility == Visibility.Visible && (string)next.Content == "Update", "Options page buttons are wrong");
            await NextAsync();
            var folderPath = installedFolder;
            var exe = Path.Combine(folderPath, Installation.ExeName);
            Expect(page == Page.Done && installed && ExitCode == Installation.ExitSuccess, "Install did not complete");
            Expect(Installation.ProgramVersion(folderPath) == SetupVersion, "Installed SimpLoaderVI is not version " + VersionText);
            Expect(File.Exists(Path.Combine(folderPath, "Data", "runners.json")) && File.Exists(Path.Combine(folderPath, "coreclr.dll")), "The installed copy is missing runner data or the .NET runtime");
            Expect(!Directory.EnumerateFiles(folderPath, "unins*").Any(), "Old Inno uninstaller files were left behind");
            Expect(Registry.CurrentUser.OpenSubKey(install.InnoUninstallKey) == null, "The old Inno Installed apps entry was left behind");
            Expect(Installation.ReadProgramFiles(folderPath)?.Contains(Installation.ExeName) == true, "The program-file list is missing");
            Expect(LauncherUpdateArgs.KindIsInstaller(folderPath), "The in-app updater would not treat this copy as installed");
            using (var key = Registry.CurrentUser.OpenSubKey(install.UninstallKey))
            {
                Expect(key != null, "No Installed apps entry");
                Expect(key!.GetValue("DisplayName") as string == Installation.ProductName && key.GetValue("DisplayVersion") as string == VersionText && key.GetValue("Publisher") as string == Installation.Publisher, "Installed apps name, version or publisher is wrong");
                Expect(Installation.SameFolder((string)key.GetValue("InstallLocation")!, folderPath), "InstallLocation is wrong");
                Expect(key.GetValue("UninstallString") as string == "\"" + exe + "\" --uninstall" && key.GetValue("QuietUninstallString") as string == "\"" + exe + "\" --uninstall --quiet", "Uninstall command is wrong");
            }
            Expect(install.ExistingFolder() is { } found && Installation.SameFolder(found, folderPath), "Setup does not find its own install");
            Expect(File.Exists(install.StartMenuShortcut) && Shortcut.TargetOf(install.StartMenuShortcut) is { } link && link.Equals(exe, StringComparison.OrdinalIgnoreCase), "Start menu shortcut is missing or wrong");
            Expect(!File.Exists(install.DesktopShortcut), "A desktop shortcut was added although the old install had none");
            using (var run = Registry.CurrentUser.OpenSubKey(install.RunKey))
                Expect(run?.GetValue(Installation.RunValueName) as string == Installation.RunCommand(folderPath), "Start with Windows was not set");
            install.Uninstall(folderPath, Path.Combine(uiTestFolder!, "trash"));
            Expect(!Directory.Exists(folderPath), "Uninstall left the install folder");
            Expect(install.ExistingFolder() == null && Registry.CurrentUser.OpenSubKey(install.UninstallKey) == null, "Uninstall left the Installed apps entry");
            Expect(!File.Exists(install.StartMenuShortcut) && !File.Exists(install.DesktopShortcut), "Uninstall left shortcuts");
            using (var run = Registry.CurrentUser.OpenSubKey(install.RunKey))
                Expect(run?.GetValue(Installation.RunValueName) == null, "Uninstall left Start with Windows");

            // The quiet update SimpLoaderVI 4.0.1's in-app updater runs, over another fake Inno install.
            var quiet = SetupOptions.Parse(new[] { "/VERYSILENT", "/SUPPRESSMSGBOXES", "/NORESTART", "/CLOSEAPPLICATIONS", "/NOCANCEL", "/AUTOUPDATE", "/LOG=" + Path.Combine(uiTestFolder!, "update-setup.log") });
            Expect(quiet.Silent && quiet.Relaunch && quiet.LogFile != null, "The old installer's update switches are not understood");
            var old = CreateFakeInnoInstall();
            silentTest = true; installed = false; installedFolder = ""; ExitCode = Installation.ExitCancelled;
            existing = install.ExistingFolder(); folder.Text = existing ?? ""; desktop.IsChecked = true; startup.IsChecked = false;
            Go(Page.Installing); await InstallAsync();
            Expect(installed && ExitCode == Installation.ExitSuccess && Installation.SameFolder(installedFolder, old), "The quiet update did not complete");
            Expect(Installation.ProgramVersion(old) == SetupVersion && !Directory.EnumerateFiles(old, "unins*").Any() &&
                Registry.CurrentUser.OpenSubKey(install.InnoUninstallKey) == null && install.ExistingFolder() is { } quietFound && Installation.SameFolder(quietFound, old),
                "The quiet update did not take over the Inno install");
            Expect(File.Exists(install.StartMenuShortcut) && !File.Exists(install.DesktopShortcut) && !install.StartsWithWindows(), "The quiet update changed the user's shortcuts or startup choice");
            install.Uninstall(old, Path.Combine(uiTestFolder!, "trash"));
            Expect(!Directory.Exists(old) && install.ExistingFolder() == null, "Uninstall after the quiet update did not clean up");
            File.WriteAllText(result, "PASS: SimpLoaderVI Setup " + VersionText + ": welcome, options, installing and done pages; takeover of an Inno install; files, shortcuts, " +
                "start with Windows, Installed apps entry and uninstall; quiet in-app update with the old installer's switches (test registry keys and folders only).");
            passed = true;
        }
        catch (Exception ex) { File.WriteAllText(result, "FAIL: " + ex); }
        finally
        {
            try { Registry.CurrentUser.DeleteSubKeyTree(@"Software\SimpLoaderVI-Tests", false); } catch (Exception) { }
            ExitCode = passed ? 0 : 1;
            Close();
        }
    }
}

/// <summary>What setup shares with SimpLoaderVI's in-app updater (LauncherUpdateService is not linked into setup).</summary>
internal static class LauncherUpdateArgs
{
    /// <summary>Same as LauncherUpdateService.AfterUpdateArg.</summary>
    public const string AfterUpdate = "--after-update";
    /// <summary>Same rule as LauncherUpdateService.KindOf: a folder setup installed updates through Setup.</summary>
    public static bool KindIsInstaller(string folder) => Installation.IsSetupFolder(folder);
}
