// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private static bool IsRegisteredRunner(string key) => key.StartsWith("runner:", StringComparison.Ordinal) || key.StartsWith("loader:", StringComparison.Ordinal);
    private IEnumerable<string> RunnerHomes => new[] { AutoSaveDarner, AutoSaveVictory, AutoSaveReVIctory }
        .Concat(RunnerRegistry.LibraryProfiles(_profiles, _config.LocalLoaders).Select(RunnerRegistry.Key));
    private string RegisteredBackupRoot(string key) => Path.Combine(Paths.Root, "runner-backups", Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key))));
    private string RegisteredFolder(string key, bool saves)
    {
        var paths = _config.RunnerDataLocations.GetValueOrDefault(key);
        var path = saves ? paths?.Saves : paths?.Mods;
        return string.IsNullOrWhiteSpace(path) || SafeStorage.ProblemWithRegisteredDataFolder(path) != null ? "" : SafeStorage.Normalize(path);
    }
    private IReadOnlyList<string>? RegisteredModsHomes(string key)
    {
        if (!IsRegisteredRunner(key)) return null;
        var path = RegisteredFolder(key, false);
        if (path.Length == 0) return Array.Empty<string>();
        return [Path.GetDirectoryName(path)!];
    }
    private bool RefreshRegisteredSaves(string key)
    {
        var registered = IsRegisteredRunner(key);
        RegisteredSaveTools.Visibility = registered ? Visibility.Visible : Visibility.Collapsed;
        BuiltinDefaultSaveTools.Visibility = registered ? Visibility.Collapsed : Visibility.Visible;
        BuiltinSaveGarageTools.Visibility = registered ? Visibility.Collapsed : Visibility.Visible;
        if (!registered) return false;
        FillRunnerBox(SaveRunnerBox, RunnerHomes, key);
        FillRunnerBox(SaveCopyTargetBox, RunnerHomes.Where(x => x != key), PickedRunner(SaveCopyTargetBox) ?? "");
        _savesFolder = RegisteredFolder(key, true);
        SavePathBox.Text = _savesFolder;
        SaveFolderHint.Text = "Explicit saves location for " + SaveRunnerName(key) + ". Backups and imports use this folder only.";
        SaveTitleButton.Visibility = Visibility.Collapsed;
        SaveOpenButton.IsEnabled = Directory.Exists(_savesFolder);
        SaveCopyButton.IsEnabled = Directory.Exists(_savesFolder) && SaveBackups.HasFiles(_savesFolder) && !_backupBusy;
        SaveInfoText.Visibility = Visibility.Visible;
        SaveInfoText.Text = _savesFolder.Length == 0 ? "Choose this entry's saves folder in Runner library first. No other runner's folder is used as a fallback."
            : $"{FolderSnapshots.List(RegisteredBackupRoot(key)).Count} backup record(s) (verified again before restore). Close the game before backing up or changing saves.";
        return true;
    }

    private async void RegisteredSaveAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: string action } || !IsRegisteredRunner(_saveRunner) || RefuseWhileStorageWorkActive("Working with registered saves")) return;
        var key = _saveRunner;
        var saves = RegisteredFolder(key, true);
        if (saves.Length == 0) { RefreshSavePage(); return; }
        var root = RegisteredBackupRoot(key);
        string? selectedBackup = null, inputZip = null, outputZip = null;
        if (action == "restore")
        {
            var backups = FolderSnapshots.List(root).Where(x => string.Equals(x.Metadata.Source, saves, StringComparison.OrdinalIgnoreCase)).ToList();
            var rows = backups.Select(x => new ChoiceRow(x.Metadata.CreatedUtc.ToLocalTime().ToString("g") + "  " + x.Metadata.Description, x.Path)).ToList();
            selectedBackup = PickFromList("Restore saves", "Choose a backup for " + SaveRunnerName(key) + ". Current saves are backed up before replacement.", rows, 0, "Restore", 300)?.Value as string;
            if (selectedBackup == null) return;
        }
        if (action == "import")
        {
            var dialog = new OpenFileDialog { Title = "Import saves", Filter = "Save archive (*.zip)|*.zip", CheckFileExists = true };
            if (dialog.ShowDialog(this) != true) return;
            inputZip = dialog.FileName;
        }
        if (action == "export")
        {
            var dialog = new SaveFileDialog { Title = "Export saves", Filter = "Save archive (*.zip)|*.zip", FileName = "saves.zip", OverwritePrompt = true };
            if (dialog.ShowDialog(this) != true) return;
            outputZip = dialog.FileName;
            if (SafeStorage.IsSameOrInside(outputZip, saves)) { LocBox.Show("Export the archive outside the saves folder.", "Export saves", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        }
        if (action is "restore" or "import" && LocBox.Show(this, "Replace the saves of " + SaveRunnerName(key) + "? A verified backup is made first.\n\n" + saves,
            "Replace saves", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        if (RefuseWhileStorageWorkActive("Working with registered saves")) return;
        _backupBusy = true;
        try
        {
            await Task.Run(() =>
            {
                if (action == "restore") { FolderSnapshots.Restore(selectedBackup!, saves); return; }
                if (action == "import")
                {
                    if (Directory.Exists(saves)) FolderSnapshots.Create(saves, root, "Before import");
                    var staging = SafeStorage.StageSavesFromZip(inputZip!, saves);
                    try { SafeStorage.SwapDirectory(staging, saves); }
                    finally { if (Directory.Exists(staging)) SafeStorage.DeleteOwnedDirectory(staging, Path.GetDirectoryName(saves)!); }
                    return;
                }
                var snapshot = FolderSnapshots.Create(saves, root, action == "export" ? "Before export" : "Manual backup");
                if (action == "export")
                {
                    var temporary = outputZip + "." + Guid.NewGuid().ToString("N") + ".tmp";
                    try {
                        using (var zip = ZipFile.Open(temporary, ZipArchiveMode.Create))
                            foreach (var file in Directory.EnumerateFiles(Path.Combine(snapshot, "payload"), "*", SearchOption.AllDirectories))
                                zip.CreateEntryFromFile(file, "saves/" + Path.GetRelativePath(Path.Combine(snapshot, "payload"), file).Replace('\\', '/'));
                        File.Move(temporary, outputZip!, overwrite: true);
                    }
                    finally { if (File.Exists(temporary)) File.Delete(temporary); }
                }
            });
            foreach (var error in await Task.Run(() => FolderSnapshots.Prune(root, _config.BackupKeepCount, _config.BackupBudgetMiB * 1048576L))) Log("[Saves] Backup cleanup: " + error);
            Log("[Saves] " + action + " completed for " + SaveRunnerName(key) + ".");
        }
        catch (Exception ex) { LocBox.Show(this, ex.Message, "Registered saves", MessageBoxButton.OK, MessageBoxImage.Warning); }
        finally { _backupBusy = false; RefreshSavePage(); }
    }
}
