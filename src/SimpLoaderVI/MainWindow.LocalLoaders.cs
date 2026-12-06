using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;
using Microsoft.Win32;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private LocalLoader? _editingLocalLoader;
    private Process? _localLoaderProcess;
    private bool _loadingLocalLoader;

    private void InitializeLocalLoaders()
    {
        _config.LocalLoaders ??= new();
        RefreshLocalLoaders(_config.LocalLoaders.FirstOrDefault());
        if (_editingLocalLoader != null) LocalLoaderStatus.Text = "Edit settings or launch this saved loader.";
        // Unsaved edits are asked about on a real exit only (CanExitNow), not when the window hides to the tray.
    }

    private void RefreshLocalLoaders(LocalLoader? selected)
    {
        _loadingLocalLoader = true;
        LocalLoaderList.ItemsSource = null;
        LocalLoaderList.ItemsSource = _config.LocalLoaders;
        LocalLoaderList.SelectedItem = selected;
        _loadingLocalLoader = false;
        LoadLocalLoaderEditor(selected);
    }

    private void LoadLocalLoaderEditor(LocalLoader? loader)
    {
        _editingLocalLoader = loader;
        LocalLoaderNameBox.Text = loader?.Name ?? "";
        LocalLoaderPathBox.Text = loader?.FilePath ?? "";
        LocalLoaderFolderBox.Text = loader?.WorkingDirectory ?? "";
        LocalLoaderArgsBox.Text = string.Join(Environment.NewLine, loader?.Arguments ?? new());
        LocalLoaderConsoleBox.IsChecked = loader?.ShowConsole ?? true;
        UpdateLocalLoaderControls();
    }

    private LocalLoader ReadLocalLoaderEditor() => new()
    {
        Id = _editingLocalLoader?.Id ?? Guid.NewGuid().ToString("N"),
        Name = LocalLoaderNameBox.Text.Trim(),
        FilePath = LocalLoaderPathBox.Text,
        WorkingDirectory = LocalLoaderFolderBox.Text.Trim(),
        Arguments = LocalLoaderArgsBox.Text.Replace("\r\n", "\n").Split('\n').Where(s => s.Length != 0).ToList(),
        ShowConsole = LocalLoaderConsoleBox.IsChecked == true
    };

    private bool HasLocalLoaderEdits()
    {
        var draft = ReadLocalLoaderEditor();
        var saved = _editingLocalLoader ?? new LocalLoader();
        return draft.Name != saved.Name || draft.FilePath != saved.FilePath ||
               draft.WorkingDirectory != saved.WorkingDirectory || draft.ShowConsole != saved.ShowConsole ||
               !draft.Arguments.SequenceEqual(saved.Arguments);
    }

    private bool CanDiscardLocalLoaderEdits() => !HasLocalLoaderEdits() ||
        LocBox.Show(this, "Discard the unsaved loader changes?", "Local Loaders",
            MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;

    private void LocalLoader_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loadingLocalLoader) return;
        if (!CanDiscardLocalLoaderEdits())
        {
            _loadingLocalLoader = true;
            LocalLoaderList.SelectedItem = _editingLocalLoader;
            _loadingLocalLoader = false;
            return;
        }
        LoadLocalLoaderEditor(LocalLoaderList.SelectedItem as LocalLoader);
        LocalLoaderStatus.Text = _editingLocalLoader == null ? "Choose Add Loader to create an entry." : "Edit settings or launch this saved loader.";
    }

    private void NewLocalLoader_Click(object sender, RoutedEventArgs e)
    {
        if (!CanDiscardLocalLoaderEdits()) return;
        RefreshLocalLoaders(null);
        LocalLoaderStatus.Text = "Browse to a loader, give it a name, then choose Save Loader.";
        BrowseLocalLoader_Click(sender, e);
    }

    private void BrowseLocalLoader_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Choose a local loader",
            Filter = "Supported loaders (*.bat;*.cmd;*.exe)|*.bat;*.cmd;*.exe|Batch files (*.bat;*.cmd)|*.bat;*.cmd|Programs (*.exe)|*.exe",
            CheckFileExists = true,
            Multiselect = false
        };
        if (dialog.ShowDialog(this) != true) return;
        LocalLoaderPathBox.Text = dialog.FileName;
        if (string.IsNullOrWhiteSpace(LocalLoaderNameBox.Text))
            LocalLoaderNameBox.Text = Path.GetFileNameWithoutExtension(dialog.FileName);
    }

    private void BrowseLocalLoaderFolder_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Choose the loader's working folder" };
        if (dialog.ShowDialog(this) == true) LocalLoaderFolderBox.Text = dialog.FolderName;
    }

    private void SaveLocalLoader_Click(object sender, RoutedEventArgs e) => SaveLocalLoader();

    /// <summary>Saves the loader shown in the editor; false (the reason in the status line) when it is not valid.</summary>
    private bool SaveLocalLoader()
    {
        var previous = _config.LocalLoaders;
        try
        {
            var loader = ReadLocalLoaderEditor();
            LocalLoaderService.CreateStartInfo(loader); // validate without starting anything
            var updated = new List<LocalLoader>(previous);
            var index = _editingLocalLoader == null ? -1 : previous.IndexOf(_editingLocalLoader);
            if (index < 0) updated.Add(loader); else updated[index] = loader;
            _config.LocalLoaders = updated;
            if (!_configService.Save(_config)) throw new IOException(_configService.LastSaveError);
            RefreshLocalLoaders(loader);
            LocalLoaderStatus.Text = "Loader saved. Ready to launch.";
            return true;
        }
        catch (Exception ex)
        {
            _config.LocalLoaders = previous;
            LocalLoaderStatus.Text = "Could not save loader: " + ex.Message;
            return false;
        }
    }

    private void RemoveLocalLoader_Click(object sender, RoutedEventArgs e)
    {
        if (_editingLocalLoader == null) return;
        if (LocBox.Show(this, $"Remove '{_editingLocalLoader.Name}' from the launcher? Its files will stay on disk.",
                "Remove loader entry", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        var previous = _config.LocalLoaders;
        try
        {
            _config.LocalLoaders = previous.Where(l => !ReferenceEquals(l, _editingLocalLoader)).ToList();
            if (!_configService.Save(_config)) throw new IOException(_configService.LastSaveError);
            RefreshLocalLoaders(null);
            LocalLoaderStatus.Text = "Entry removed. No files were deleted.";
        }
        catch (Exception ex)
        {
            _config.LocalLoaders = previous;
            LocalLoaderStatus.Text = "Could not remove entry: " + ex.Message;
        }
    }

    private async void LaunchLocalLoader_Click(object sender, RoutedEventArgs e)
    {
        if (_localLoaderProcess != null) return;
        if (RefuseWhileStorageWorkActive("Starting the loader")) return;   // one game at a time
        // One step: changes in the editor (or a new loader) are saved first, then it starts.
        if ((_editingLocalLoader == null || HasLocalLoaderEdits()) && !SaveLocalLoader()) return;
        if (_editingLocalLoader == null) return;
        Process? process = null;
        try
        {
            var start = LocalLoaderService.CreateStartInfo(_editingLocalLoader);
            process = new Process { StartInfo = start };
            if (!process.Start()) throw new InvalidOperationException("The loader could not be started.");
            _localLoaderProcess = process;
            UpdateLocalLoaderControls();
            LocalLoaderStatus.Text = $"Running {_editingLocalLoader.Name}. Stop Loader stops this process and its attached children. Closing the launcher leaves it running.";
            await process.WaitForExitAsync();
            LocalLoaderStatus.Text = $"{LaunchDiagnosis.Describe(process.ExitCode)} Programs it started separately may still be running.";
        }
        catch (Exception ex)
        {
            LocalLoaderStatus.Text = "Could not run loader: " + ex.Message;
        }
        finally
        {
            _localLoaderProcess = null;
            process?.Dispose();
            UpdateLocalLoaderControls();
        }
    }

    private void StopLocalLoader_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (_localLoaderProcess is { HasExited: false } process)
            {
                process.Kill(entireProcessTree: true);
                StopLocalLoaderButton.IsEnabled = false;
                LocalLoaderStatus.Text = "Stopping loader...";
            }
        }
        catch (Exception ex) { LocalLoaderStatus.Text = "Could not stop loader: " + ex.Message; }
    }

    private void UpdateLocalLoaderControls()
    {
        var running = _localLoaderProcess != null;
        LocalLoaderList.IsEnabled = !running;
        LocalLoaderEditor.IsEnabled = !running;
        NewLocalLoaderButton.IsEnabled = !running;
        SaveLocalLoaderButton.IsEnabled = !running;
        LaunchLocalLoaderButton.IsEnabled = !running;
        RemoveLocalLoaderButton.IsEnabled = !running && _editingLocalLoader != null;
        StopLocalLoaderButton.IsEnabled = running;
    }
}
