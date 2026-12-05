// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using AmericasLauncher.Services;
using Microsoft.Win32;

namespace AmericasLauncher;

/// <summary>Settings > Move your settings: export to one zip, import from one (see <see cref="SettingsTransfer"/>).</summary>
public partial class MainWindow
{
    private void ExportSettings_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = Localizer.T("Export settings"),
            FileName = $"SimpLoaderVI-settings-{DateTime.Now:yyyy-MM-dd}.zip",
            Filter = Localizer.T("SimpLoaderVI settings") + " (*.zip)|*.zip",
            DefaultExt = ".zip",
            AddExtension = true
        };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            _configService.Save(_config);   // the file holds what is set now
            SettingsTransfer.Export(_config, LaunchOptionsStore.FilePath, dialog.FileName);
            SettingsTransferStatus.Text = string.Format(Localizer.T("Settings exported to {0}."), Path.GetFileName(dialog.FileName));
            Log("[Settings] Exported to " + dialog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            LocBox.Show(Localizer.T("The settings could not be exported:") + " " + ex.Message, "Export settings", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void ImportSettings_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = Localizer.T("Import settings"),
            Filter = Localizer.T("SimpLoaderVI settings") + " (*.zip)|*.zip",
            CheckFileExists = true
        };
        if (dialog.ShowDialog(this) != true) return;
        if (RefuseWhileStorageWorkActive("Importing settings")) return;

        SettingsTransfer.ImportResult result;
        try { result = SettingsTransfer.Import(dialog.FileName, _config); }
        catch (InvalidDataException ex)
        {
            LocBox.Show(Localizer.T("The settings could not be imported:") + " " + ex.Message, "Import settings", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var question = Localizer.T("Take over the settings, launch options and loaders from this file? SimpLoaderVI restarts to use them.");
        question += "\n\n" + string.Format(Localizer.T("Loaders in the file: {0}."), result.Loaders);
        if (result.LoadersWithMissingFiles > 0)
            question += " " + string.Format(Localizer.T("{0} of them point to a program that is not on this PC; fix them on the Loaders page."), result.LoadersWithMissingFiles);
        if (result.SkippedPaths.Count > 0)
            question += "\n\n" + Localizer.T("These folders are not on this PC, so the ones set here stay:") + "\n" + string.Join("\n", result.SkippedPaths);
        if (LocBox.Show(question, "Import settings", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        // Launch options first: if they cannot be written, the settings stay as they were too.
        if (result.LaunchOptionsJson != null)
        {
            var temp = Path.Combine(Paths.Root, "launch-options.import-" + Guid.NewGuid().ToString("N")[..8] + ".json");
            try
            {
                File.WriteAllText(temp, result.LaunchOptionsJson);
                var imported = LaunchOptionsStore.Load(temp);
                foreach (var (runner, options) in imported.All) _launchStore.Set(runner, options);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                LocBox.Show(Localizer.T("The settings could not be imported:") + " " + ex.Message, "Import settings", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            finally
            {
                try { File.Delete(temp); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
            if (_launchStore.Save() is { } launchError)
            {
                LocBox.Show(Localizer.T("The settings could not be imported:") + " " + launchError, "Import settings", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }

        SettingsTransfer.CopyInto(result.Config, _config);
        _configService.Save(_config);
        if (_configService.LastSaveError is { } saveError)
        {
            LocBox.Show(Localizer.T("The settings could not be imported:") + " " + saveError, "Import settings", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        Log("[Settings] Imported from " + dialog.FileName);
        try
        {
            LauncherUpdateService.Restart();
            _exitRequested = true;
            Application.Current.Shutdown();
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            SettingsTransferStatus.Text = Localizer.T("Settings imported. Close and start SimpLoaderVI again to use them all.");
        }
    }
}
