// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private bool _menyooCheckBusy;
    private string _menyooCheckStatus = "";
    private string _menyooFolderStatus = "";
    private ModCatalog.Mod? CatalogSelection => ModCatalogBox.SelectedItem as ModCatalog.Mod;
    private void RefreshModCatalog()
    {
        if (ModCatalogBox.ItemsSource == null) FilterModCatalog();
        ShowCatalogSelection();
    }
    private void ModCatalogFilter_Changed(object sender, TextChangedEventArgs e) => FilterModCatalog();
    private void ModCatalogReset_Click(object sender, RoutedEventArgs e)
    {
        ModCatalogSearchBox.Clear();
        ModCatalogFilterBox.SelectedIndex = 0;
        ModCatalogSearchBox.Focus();
    }

    private void ModCatalog_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ReferenceEquals(sender, ModCatalogFilterBox)) FilterModCatalog();
        else ShowCatalogSelection();
    }
    private void FilterModCatalog()
    {
        if (ModCatalogBox == null || ModCatalogFilterBox == null || ModCatalogSearchBox == null) return;
        var previous = CatalogSelection;
        var route = ModCatalogFilterBox.SelectedIndex switch
        {
            1 => ModCatalog.Route.Managed,
            2 => ModCatalog.Route.Instructions,
            3 => ModCatalog.Route.Retired,
            _ => (ModCatalog.Route?)null
        };
        var matches = ModCatalog.Search(ModCatalogSearchBox.Text, route);
        ModCatalogBox.ItemsSource = matches;
        ModCatalogBox.SelectedItem = previous != null && matches.Contains(previous) ? previous : matches.FirstOrDefault();
        ModCatalogBox.IsEnabled = matches.Count > 0;
        ModCatalogBox.Visibility = matches.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        ModCatalogResetButton.IsEnabled = route != null || !string.IsNullOrWhiteSpace(ModCatalogSearchBox.Text);
        ShowCatalogSelection();
    }
    internal static void ApplyCatalogActions(ModCatalog.Mod? mod, FrameworkElement project, FrameworkElement downloads,
        FrameworkElement worldSmith, FrameworkElement install, FrameworkElement safety)
    {
        project.Visibility = mod is { Project.Length: > 0 } ? Visibility.Visible : Visibility.Collapsed;
        downloads.Visibility = mod is { Downloads.Length: > 0 } ? Visibility.Visible : Visibility.Collapsed;
        worldSmith.Visibility = mod?.InstallKind == "worldsmith" ? Visibility.Visible : Visibility.Collapsed;
        install.Visibility = mod?.InstallKind == "kerosene" ? Visibility.Visible : Visibility.Collapsed;
        safety.Visibility = mod != null && ModCatalog.RouteFor(mod) != ModCatalog.Route.Retired ? Visibility.Visible : Visibility.Collapsed;
    }

    internal static void ApplyMenyooAction(ModCatalog.Mod? mod, FrameworkElement check, TextBlock status, bool busy, string message,
        FrameworkElement? open = null, TextBlock? folderStatus = null, string folderMessage = "")
    {
        bool menyoo = mod?.Id == "menyoo";
        check.Visibility = menyoo ? Visibility.Visible : Visibility.Collapsed;
        status.Visibility = menyoo && message.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        check.IsEnabled = menyoo && !busy;
        status.Text = menyoo ? message : "";
        if (open is not null) open.Visibility = menyoo ? Visibility.Visible : Visibility.Collapsed;
        if (folderStatus is not null)
        {
            folderStatus.Text = menyoo ? folderMessage : "";
            folderStatus.Visibility = menyoo && folderMessage.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    private void ShowCatalogSelection()
    {
        if (CatalogWorldSmithPanel == null || CatalogRestoreButton == null) return;
        CatalogRestoreButton.IsEnabled = !_modsImportBusy && ModsFolderFor(_modsRunner).Length > 0;
        if (CatalogMenyooCheckButton == null || CatalogMenyooStatus == null ||
            CatalogMenyooFolderButton == null || CatalogMenyooFolderStatus == null) return;
        ApplyMenyooAction(CatalogSelection, CatalogMenyooCheckButton, CatalogMenyooStatus, _menyooCheckBusy, _menyooCheckStatus,
            CatalogMenyooFolderButton, CatalogMenyooFolderStatus, _menyooFolderStatus);
        ModCatalogStatus.Visibility = CatalogSelection?.InstallKind == "kerosene" ? Visibility.Visible : Visibility.Collapsed;
        var selection = CatalogSelection;
        ApplyCatalogActions(selection, CatalogProjectButton, CatalogDownloadsButton, CatalogWorldSmithPanel, CatalogInstallButton, ModCatalogSafetyText);
        if (selection is not { } mod)
        {
            ModCatalogRouteText.Text = Localizer.T("No mods found. Try another search or filter.");
            ModCatalogDescription.Text = ModCatalogCompatibility.Text = ModCatalogRequirements.Text = "";

            return;
        }
        var targetReady = _modsRunner is AutoSaveDarner or AutoSaveVictory && ModsFolderFor(_modsRunner).Length > 0;
        ModCatalogRouteText.Text = mod.InstallKind switch
        {
            "worldsmith" => Localizer.T("In-app install: choose the runners to install or update."),
            "kerosene" when targetReady => Localizer.T("In-app install target:") + " " + SaveRunnerName(_modsRunner) + " — " + ModsFolderFor(_modsRunner),
            "kerosene" => Localizer.T("Select Darner or VIctory above for in-app install. For other variants, follow the publisher instructions."),
            _ when ModCatalog.RouteFor(mod) == ModCatalog.Route.Retired => Localizer.T("Retired: no download or installation."),
            _ => Localizer.T("Publisher instructions: setup depends on the exact runner and build.")
        };
        ModCatalogDescription.Text = mod.Description;
        ModCatalogCompatibility.Text = mod.Compatibility;
        ModCatalogRequirements.Text = mod.Requirements;

        CatalogInstallButton.IsEnabled = !_modsImportBusy && targetReady;
        CatalogInstallButton.Content = "Install for " + SaveRunnerName(_modsRunner);
        CatalogInstallButton.ToolTip = targetReady ? ModsFolderFor(_modsRunner) : ModCatalogRouteText.Text;
    }
    private void ModCatalogProject_Click(object sender, RoutedEventArgs e) { if (CatalogSelection is { Project.Length: > 0 } mod) OpenSite(mod.Project); }
    private void ModCatalogDownloads_Click(object sender, RoutedEventArgs e) { if (CatalogSelection is { Downloads.Length: > 0 } mod) OpenSite(mod.Downloads); }
    private async void CatalogMenyooCheck_Click(object sender, RoutedEventArgs e)
    {
        if (CatalogSelection?.Id != "menyoo" || _menyooCheckBusy) return;
        _menyooCheckBusy = true;
        _menyooCheckStatus = "Checking the publisher’s stable Trainer release…";
        ShowCatalogSelection();
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            var json = await DownloadService.GetApiTextAsync(MenyooRelease.Api, timeout.Token, refresh: true);
            var release = MenyooRelease.ReadTrainer(json);
            _menyooCheckStatus = $"Latest listed Trainer: {release.Tag}. GitHub lists a SHA-256 for the package. " +
                "Installed version and compatibility are unknown. Nothing was downloaded or changed. " +
                MenyooRelease.RecipeReview(release) + " Use Project and instructions for your exact runner and install mode.";
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or System.Text.Json.JsonException or System.Net.Http.HttpRequestException or OperationCanceledException)
        {
            _menyooCheckStatus = "Could not confirm the publisher’s stable Trainer release. Nothing was changed. " +
                "Try again or open Official downloads.";
        }
        finally
        {
            _menyooCheckBusy = false;
            ShowCatalogSelection();
        }
    }

    private void CatalogMenyooFolder_Click(object sender, RoutedEventArgs e)
    {
        if (CatalogSelection?.Id != "menyoo") return;
        var picker = new Microsoft.Win32.OpenFileDialog
        {
            Title = Localizer.T("Choose Update-Menyoo.cmd; the script will not run"),
            Filter = "Update-Menyoo.cmd|Update-Menyoo.cmd",
            CheckFileExists = true, CheckPathExists = true, DereferenceLinks = false, Multiselect = false
        };
        if (picker.ShowDialog(this) != true || CatalogSelection?.Id != "menyoo") return;

        try
        {
            var explorer = MenyooUpdaterFolder.PrepareExplorer(picker.FileName);
            using var opened = System.Diagnostics.Process.Start(explorer);
            if (opened is null) throw new InvalidOperationException("Windows did not open File Explorer.");
            _menyooFolderStatus = Localizer.T("Opened folder only; the updater was not run:") + " " + explorer.ArgumentList[0];
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException or NotSupportedException or System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            _menyooFolderStatus = Localizer.T("Could not open a folder. Choose the exact local Update-Menyoo.cmd from the publisher; no script was run.");
        }
        ShowCatalogSelection();
    }

    private static string ModsBackupRoot(string mods) => Path.Combine(Paths.Root, "mod-backups", Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(SafeStorage.Normalize(mods).ToUpperInvariant())))[..24]);

    private async void CatalogInstall_Click(object sender, RoutedEventArgs e)
    {
        if (CatalogSelection?.InstallKind != "kerosene" || _modsRunner is not (AutoSaveDarner or AutoSaveVictory)) return;
        var key = _modsRunner;
        await QueueOperationAsync("mod-kerosene:" + key, "Install Kerosene for " + SaveRunnerName(key), () => ModsFolderFor(key), ct => CatalogInstallCoreAsync(key));
    }
    private async Task CatalogInstallCoreAsync(string key)
    {
        if (key is not (AutoSaveDarner or AutoSaveVictory)) return;
        var mods = ModsFolderFor(key);
        if (RefuseWhileStorageWorkActive("Installing Kerosene")) return;
        if (!ConfirmTrust("mod-kerosene", "Kerosene", "https://github.com/ACDevkit/Kerosene")) return;
        if (LocBox.Show(this, "Install Kerosene for " + SaveRunnerName(key) + "? Existing ViceHook.dll and Kerosene files will be replaced after a verified backup. Stop the game first.\n\n" + mods,
            "Install Kerosene", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        if (RefuseWhileStorageWorkActive("Installing Kerosene")) return;
        _modsImportBusy = true; ShowCatalogSelection();
        var workRoot = Path.Combine(Paths.Root, "mod-downloads");
        var work = Path.Combine(workRoot, Guid.NewGuid().ToString("N"));
        var stage = mods + ".new-" + Guid.NewGuid().ToString("N");
        try
        {
            if ((SafeStorage.ProblemWithModFolder(mods) ?? SafeStorage.ProblemWithGameDataDelete(mods)) is { } problem) throw new InvalidOperationException(problem);
            Directory.CreateDirectory(work);
            ModCatalogStatus.Text = "Reading Kerosene release…";
            var package = ModCatalog.ReadKeroseneRelease(await DownloadService.GetApiTextAsync("https://api.github.com/repos/ACDevkit/Kerosene/releases/latest"));
            await DownloadService.DownloadToFileAsync(package.Url, Path.Combine(work, "package.zip"), 64L << 20,
                (done, total) => Dispatcher.InvokeAsync(() => ModCatalogStatus.Text = "Downloading: " + RunnerService.FormatBytes(done)), package.Sha256, _operations.Token);
            await Task.Run(() =>
            {
                ModCatalog.ExtractKerosene(Path.Combine(work, "package.zip"), Path.Combine(work, "payload"));
                if (Directory.Exists(mods))
                {
                    FolderSnapshots.Create(mods, ModsBackupRoot(mods), "Before Kerosene " + package.Tag, _operations.Token);
                    FolderSnapshots.CopyBounded(mods, stage, _operations.Token);
                }
                else Directory.CreateDirectory(stage);
                foreach (var source in Directory.EnumerateFileSystemEntries(Path.Combine(work, "payload")))
                {
                    var target = Path.Combine(stage, Path.GetFileName(source));
                    if (Directory.Exists(target)) SafeStorage.DeleteOwnedDirectory(target, stage);
                    else if (File.Exists(target)) File.Delete(target);
                    if (Directory.Exists(source)) Directory.Move(source, target); else File.Move(source, target);
                }
                _operations.Token.ThrowIfCancellationRequested();
                SafeStorage.SwapDirectory(stage, mods);
            });
            foreach (var error in FolderSnapshots.Prune(ModsBackupRoot(mods), _config.BackupKeepCount, _config.BackupBudgetMiB * 1048576L)) Log("[Mods] Backup cleanup: " + error);
            _operations.ReportResult(true);
            ModCatalogStatus.Text = "Installed Kerosene " + package.Tag + " for " + SaveRunnerName(key) + ".";
        }
        catch (OperationCanceledException) { ModCatalogStatus.Text = "Installation cancelled."; throw; }
        catch (Exception ex) { ModCatalogStatus.Text = "Installation failed: " + ex.Message; throw; }
        finally
        {
            try { if (Directory.Exists(stage)) SafeStorage.DeleteOwnedDirectory(stage, Path.GetDirectoryName(mods)!); if (Directory.Exists(work)) SafeStorage.DeleteOwnedDirectory(work, workRoot); }
            catch (Exception ex) { Log("[Mods] Cleanup: " + ex.Message); }
            _modsImportBusy = false; RefreshModsPage();
        }
    }

    private async void CatalogRestore_Click(object sender, RoutedEventArgs e)
    {
        var mods = ModsFolderFor(_modsRunner);
        if (mods.Length == 0 || RefuseWhileStorageWorkActive("Restoring mods")) return;
        var backups = FolderSnapshots.List(ModsBackupRoot(mods)).Where(x => string.Equals(x.Metadata.Source, mods, StringComparison.OrdinalIgnoreCase)).ToList();
        if (backups.Count == 0) { ModsRestoreStatusText.Text = "No managed mods backup for this folder yet."; return; }
        var box = new ComboBox { ItemsSource = backups.Select(x => x.Metadata.CreatedUtc.ToLocalTime().ToString("g") + " — " + x.Metadata.Description), SelectedIndex = 0, MinWidth = 340 };
        var win = NewDialog("Restore mods backup", 500, 240); var accepted = false;
        var restore = new Button { Content = "Restore", IsDefault = true, Style = (Style)FindResource("PrimaryActionButton") };
        restore.Click += (_, _) => { accepted = true; win.Close(); };
        win.Content = DialogLayout(new UIElement[] { Txt("Restore this folder's mods? Current mods are backed up first. Stop the game first."), box }, restore, new Button { Content = "Cancel", IsCancel = true });
        win.ShowDialog();
        if (!accepted || box.SelectedIndex < 0) return;
        var snapshot = backups[box.SelectedIndex].Path;
        var key = _modsRunner;
        // Through the operation queue like Install: one writer at a time, recorded in Operation history, cancellable, and
        // refused if this runner's mods folder changed while it waited.
        await QueueOperationAsync("mod-restore:" + key, "Restore mods for " + SaveRunnerName(key), () => ModsFolderFor(key), ct => CatalogRestoreCoreAsync(key, mods, snapshot, ct));
    }
    private async Task CatalogRestoreCoreAsync(string key, string mods, string snapshot, CancellationToken ct)
    {
        if (!string.Equals(ModsFolderFor(key), mods, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("The mods folder changed. Choose the backup again.");
        _modsImportBusy = true; ShowCatalogSelection();
        try
        {
            if (SafeStorage.ProblemWithModFolder(mods) is { } overlap) throw new InvalidOperationException(overlap);
            await Task.Run(() => FolderSnapshots.Restore(snapshot, mods, ct), ct);
            _operations.ReportResult(true);
            ModsRestoreStatusText.Text = "Mods restored.";
        }
        catch (OperationCanceledException) { ModsRestoreStatusText.Text = "Restore cancelled."; throw; }
        catch (Exception ex) { ModsRestoreStatusText.Text = "Restore failed: " + ex.Message; throw; }
        finally { _modsImportBusy = false; RefreshModsPage(); }
    }
}
