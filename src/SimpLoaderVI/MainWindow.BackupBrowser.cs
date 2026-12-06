// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private void ApplyBackupRetention()
    {
        SaveBackups.RetentionCount = _config.BackupKeepCount;
        SaveBackups.RetentionBytes = (long)_config.BackupBudgetMiB << 20;
    }

    private void BackupLimits_Click(object sender, RoutedEventArgs e)
    {
        var count = new TextBox { Text = _config.BackupKeepCount.ToString(), MaxLength = 3 };
        var budget = new TextBox { Text = _config.BackupBudgetMiB.ToString(), MaxLength = 7 };
        System.Windows.Automation.AutomationProperties.SetName(count, "Number of rotating backups");
        System.Windows.Automation.AutomationProperties.SetName(budget, "Backup budget in MiB");
        var win = NewDialog("Backup limits", 540, 390);
        var save = new Button { Content = "Save settings", Style = (Style)FindResource("PrimaryActionButton"), Margin = new Thickness(0, 0, 8, 0) };
        var close = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), IsCancel = true };
        save.Click += (_, _) =>
        {
            if (!int.TryParse(count.Text, out var number) || number is < 1 or > 100 || !int.TryParse(budget.Text, out var mib) || mib is < 0 or > 1048576)
            { LocBox.Show(this, "Use 1 to 100 backups and a budget of 0 to 1048576 MiB.", "Backup limits", MessageBoxButton.OK, MessageBoxImage.Information); return; }
            var before = (_config.BackupKeepCount, _config.BackupBudgetMiB);
            (_config.BackupKeepCount, _config.BackupBudgetMiB) = (number, mib);
            if (!_configService.Save(_config)) { (_config.BackupKeepCount, _config.BackupBudgetMiB) = before; return; }
            ApplyBackupRetention(); win.Close();
        };
        win.Content = DialogLayout([Txt("Number of rotating backups per title (1–100)"), count,
            Txt("Rotating backup budget per title in MiB (0 means unlimited)"), budget,
            Txt("Changes apply after future backups. Kept, original and interrupted-recovery backups are exempt. The newest rotating backup is always retained, even if it exceeds the budget.")], save, close);
        win.ShowDialog();
    }

    private async void BrowseBackups_Click(object sender, RoutedEventArgs e)
    {
        if (RefuseWhileStorageWorkActive("Browsing save differences")) return;
        _autoSaveBusy = true;
        try
        {
            var found = await Task.Run(() => AllSaveBackups().Select(x => (Item: x, Size: SaveBackups.Measure(x.Backup.Path))).ToList());
            var rows = found.Select(x => new ChoiceRow($"{SaveRunnerName(x.Item.Label)} / {x.Item.Title.TitleId} / {x.Item.Backup.CreatedLocal:g} / {x.Size.Files} files / {RunnerService.FormatBytes(x.Size.Bytes)}" + (x.Item.Backup.IsPinned ? " / kept" : ""), x.Item)).ToList();
            if (rows.Count == 0) { LocBox.Show(this, "There are no timestamped backups to browse yet.", "Browse backups", MessageBoxButton.OK, MessageBoxImage.Information); return; }
            var picked = PickFromList("Browse backups", "Choose a backup to compare with current saves. This preview does not restore or remove files.", rows, 0, "Preview changes", 300);
            if (picked?.Value is not ValueTuple<string, SaveBackups.SaveTitle, SaveBackups.SaveBackup> item) return;
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(45));
            var changes = await Task.Run(() => SaveBackups.DescribeChanges(item.Item3.Path, item.Item2.SavesPath, cts.Token), cts.Token);
            ShowTextPreview("Backup file changes", $"{SaveRunnerName(item.Item1)} / {item.Item2.TitleId}\n{item.Item3.CreatedLocal:g}\n\n" + string.Join("\n", changes), false);
        }
        catch (OperationCanceledException) { Log("Backup preview cancelled or timed out."); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        { LocBox.Show(this, ex.Message, "Browse backups", MessageBoxButton.OK, MessageBoxImage.Warning); }
        finally { _autoSaveBusy = false; UpdateAutoSaveButtons(); }
    }
}
