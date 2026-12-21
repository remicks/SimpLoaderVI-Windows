// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Services;
using Microsoft.Win32;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private void ExportSettings_Click(object sender, RoutedEventArgs e)
    {
        var paths = new CheckBox { Content = "Include game and runner paths", Margin = new Thickness(0, 8, 0, 8) };
        var loaders = new CheckBox { Content = "Include local loaders, their paths and arguments", Margin = new Thickness(0, 8, 0, 8) };
        var launch = new CheckBox { Content = "Include launch options and presets", Margin = new Thickness(0, 8, 0, 8) };
        var library = new CheckBox { Content = "Include game profiles (paths, launch options and runner settings)", Margin = new Thickness(0, 8, 0, 8) };
        var win = NewDialog("Export settings", 640, 460);
        SettingsTransfer.ExportOptions? selected = null;
        var next = new Button { Content = "Continue", Style = (Style)FindResource("PrimaryActionButton"), Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), IsCancel = true };
        next.Click += (_, _) => { selected = new(paths.IsChecked == true, loaders.IsChecked == true, launch.IsChecked == true, library.IsChecked == true); win.Close(); };
        win.Content = DialogLayout([Txt("Appearance and general preferences are included. Choose optional sections below before saving the file."), paths, loaders, launch, library,
            Txt("Paths may contain your user name. Arguments and environment variables may contain secrets. Include them only for your own backup or after checking them carefully. Trust approvals, installed versions, saves, mods and logs are never exported.")], next, cancel);
        win.ShowDialog();
        if (selected == null) return;
        if (selected.IncludeLaunchOptions && _launchOptionsRunner != null && !SaveLaunchOptions()) return;
        var dialog = new SaveFileDialog { Title = Localizer.T("Export settings"), FileName = $"SimpLoaderVI-settings-{DateTime.Now:yyyy-MM-dd}.zip",
            Filter = Localizer.T("SimpLoaderVI settings") + " (*.zip)|*.zip", DefaultExt = ".zip", AddExtension = true };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            SettingsTransfer.Export(_config, LaunchOptionsStore.FilePath, dialog.FileName, selected);
            SettingsTransferStatus.Text = string.Format(Localizer.T("Settings exported to {0}."), Path.GetFileName(dialog.FileName));
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or JsonException)
        { LocBox.Show(this, ex.Message, "Export settings", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    /// <summary>Every runner's incoming arguments and variable names, so nothing in the file is applied unseen.</summary>
    private static List<string> DescribeImportedLaunchOptions(string incoming)
    {
        var lines = new List<string>();
        using var doc = JsonDocument.Parse(incoming);
        if (!doc.RootElement.TryGetProperty("runners", out var runners) || runners.ValueKind != JsonValueKind.Object) return lines;
        foreach (var runner in runners.EnumerateObject())
        {
            var names = runner.Value.TryGetProperty("env", out var env) && env.ValueKind == JsonValueKind.Object ? env.EnumerateObject().Select(x => x.Name).ToList() : [];
            var args = runner.Value.TryGetProperty("extraArgs", out var a) && a.ValueKind == JsonValueKind.String ? a.GetString() ?? "" : "";
            var blocked = names.Where(n => LaunchOptionsService.BlockedName(n) != null).ToList();
            lines.Add(runner.Name + ": " + (names.Count == 0 ? "no variables" : "variables " + string.Join(", ", names)) + (args.Length > 0 ? "; arguments: " + args : "")
                      + (blocked.Count > 0 ? "  (not used at launch: " + string.Join(", ", blocked) + ")" : ""));
        }
        return lines;
    }

    private string MergeImportedLaunchOptions(string incoming)
    {
        using (var doc = JsonDocument.Parse(incoming))
            if (doc.RootElement.ValueKind != JsonValueKind.Object || !doc.RootElement.TryGetProperty("runners", out var runners) || runners.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("The launch options in the import file are invalid.");
        var work = Path.Combine(Paths.Root, "settings-preview-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        try
        {
            var target = Path.Combine(work, "merged.json");
            if (File.Exists(LaunchOptionsStore.FilePath)) File.Copy(LaunchOptionsStore.FilePath, target);
            var merged = LaunchOptionsStore.Load(target);
            if (!merged.CanSave || merged.LoadProblem != null) throw new IOException(merged.LoadProblem ?? "Current launch options are unreadable.");
            var source = Path.Combine(work, "incoming.json"); File.WriteAllText(source, incoming);
            var imported = LaunchOptionsStore.Load(source);
            if (imported.LoadProblem != null) throw new InvalidDataException(imported.LoadProblem);
            using var entries = JsonDocument.Parse(incoming);
            foreach (var entry in entries.RootElement.GetProperty("runners").EnumerateObject())
                merged.Set(entry.Name, imported.Get(entry.Name) ?? new SimpLoaderVI.Models.RunnerLaunchOptions());
            if (merged.Save(target) is { } error) throw new IOException(error);
            return File.ReadAllText(target);
        }
        finally { SafeStorage.DeleteOwnedDirectory(work, Paths.Root); }
    }

    private void ImportSettings_Click(object sender, RoutedEventArgs e)
    {
        if (RefuseWhileStorageWorkActive("Importing settings")) return;
        if (!_configService.CanSave) { LocBox.Show(this, _configService.LoadProblem ?? "Settings are read-only.", "Import settings", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        var dialog = new OpenFileDialog { Title = Localizer.T("Import settings"), Filter = Localizer.T("SimpLoaderVI settings") + " (*.zip)|*.zip", CheckFileExists = true };
        if (dialog.ShowDialog(this) != true) return;
        _storageBusy = true;
        try
        {
            var result = SettingsTransfer.Import(dialog.FileName, _config);
            var launch = result.LaunchOptionsJson == null ? null : MergeImportedLaunchOptions(result.LaunchOptionsJson);
            var currentLibrary = new GameLibraryStore();
            if (result.GameLibraryJson != null && currentLibrary.Problem != null) throw new IOException(currentLibrary.Problem);
            var library = result.GameLibraryJson == null ? null : GameLibraryStore.Serialize(GameLibraryStore.Merge(currentLibrary.Data, GameLibraryStore.Parse(result.GameLibraryJson)));
            var preview = new StringBuilder();
            preview.AppendLine(library == null ? "Game profiles: unchanged." : "Game profiles: merge by ID. No profile is activated and nothing is launched.");
            preview.AppendLine("Review before importing. The launcher restarts after applying these settings.");
            preview.AppendLine($"\nLocal loaders added or replaced: {result.Loaders}. Missing loader files: {result.LoadersWithMissingFiles}.");
            foreach (var change in result.LoaderChanges ?? []) preview.AppendLine("  " + change);
            preview.AppendLine(launch == null ? "Launch options: unchanged." : "Launch options: incoming runners merge with the existing file.");
            if (result.LaunchOptionsJson != null) foreach (var line in DescribeImportedLaunchOptions(result.LaunchOptionsJson)) preview.AppendLine("  " + line);
            preview.AppendLine("Trust approvals and machine installation state: kept locally.");
            preview.AppendLine($"\nGame folder: {_config.GameFolder}\n  → {result.Config.GameFolder}\nGame executable: {_config.GameExe}\n  → {result.Config.GameExe}");
            preview.AppendLine($"\nTheme: {_config.ThemeMode} / {_config.AccentName}\n  → {result.Config.ThemeMode} / {result.Config.AccentName}");
            foreach (var (label, before, after) in new[] {
                ("Custom runner 1 source", _config.CustomRunnerGitUrl, result.Config.CustomRunnerGitUrl),
                ("Custom runner 2 source", _config.CustomRunner2GitUrl, result.Config.CustomRunner2GitUrl),
                ("Custom runner 3 source", _config.CustomRunner3GitUrl, result.Config.CustomRunner3GitUrl) })
                if (before != after) preview.AppendLine($"\n{label}: {before}\n  → {after}");
            preview.AppendLine($"\nCustom repository entries after merge: {result.Config.CustomRunnerProfiles.Count}. Registered data locations: {result.Config.RunnerDataLocations.Count}.");
            if (result.SkippedPaths.Count > 0) preview.AppendLine("\nPaths that do not exist here were skipped:\n" + string.Join("\n", result.SkippedPaths));
            if (ShowTextPreview("Import settings", preview.ToString(), false, "Import and restart") == null) return;
            if (!CanDiscardLocalLoaderEdits() || !CanDiscardEditorChanges()) return;
            if (!_configService.Flush(TimeSpan.FromSeconds(10)))
            {
                SettingsTransferStatus.Text = Localizer.T("Pending settings could not be saved. Nothing was imported; try again after saving.");
                return;
            }
            SettingsTransaction.Commit(Paths.Root, result.Config, launch, library);
            SettingsTransfer.CopyInto(result.Config, _config);
            ApplyRegistryDataProtection(); // protections also apply if automatic restart is unavailable
            _launchStore = LaunchOptionsStore.Load();
            _gameLibrary = new GameLibraryStore(); // Also use imported metadata if automatic restart is unavailable.
            RefreshGameLibrary();
            ApplyBackupRetention();
            try { LauncherUpdateService.Restart(); _exitRequested = true; Application.Current.Shutdown(); }
            catch (Exception ex) when (ex is InvalidDataException or IOException or InvalidOperationException or System.ComponentModel.Win32Exception)
            { SettingsTransferStatus.Text = Localizer.T("Settings imported. Close and start SimpLoaderVI again to use them all."); }
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or JsonException or InvalidOperationException)
        { LocBox.Show(this, ex.Message, "Import settings", MessageBoxButton.OK, MessageBoxImage.Warning); }
        finally { _storageBusy = false; }
    }
}
