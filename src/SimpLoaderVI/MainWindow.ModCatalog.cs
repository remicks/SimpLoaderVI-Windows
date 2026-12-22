// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    // Import-only: refresh the local backup/restore control. No catalog, external
    // project links, release requests, downloads or automatic mod installation.
    private void RefreshModCatalog()
    {
        if (CatalogRestoreButton != null)
            CatalogRestoreButton.IsEnabled = !_modsImportBusy && ModsFolderFor(_modsRunner).Length > 0;
    }

    private static string ModsBackupRoot(string mods) => Path.Combine(Paths.Root, "mod-backups", Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(SafeStorage.Normalize(mods).ToUpperInvariant())))[..24]);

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
        // Through the operation queue: one writer at a time, recorded in Operation history, cancellable, and
        // refused if this runner's mods folder changed while it waited.
        await QueueOperationAsync("mod-restore:" + key, "Restore mods for " + SaveRunnerName(key), () => ModsFolderFor(key), ct => CatalogRestoreCoreAsync(key, mods, snapshot, ct));
    }
    private async Task CatalogRestoreCoreAsync(string key, string mods, string snapshot, CancellationToken ct)
    {
        if (!string.Equals(ModsFolderFor(key), mods, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("The mods folder changed. Choose the backup again.");
        _modsImportBusy = true; RefreshModCatalog();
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
