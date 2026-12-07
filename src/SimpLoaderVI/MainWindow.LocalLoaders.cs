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

    private void InitializeLocalLoaders()
    {
        _config.LocalLoaders ??= new();
        RefreshLocalLoaders(_config.LocalLoaders.FirstOrDefault());
        if (_editingLocalLoader != null) LocalLoaderStatus.Text = "Edit settings or launch this saved loader.";
        // Unsaved edits are asked about on a real exit only (CanExitNow), not when the window hides to the tray.
    }

    private void RefreshLocalLoaders(LocalLoader? selected)
    {
        if (_profiles != null) RefreshRunnerLibrary(selectLocal: selected);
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
        LocalLarpBox.IsChecked = loader?.LarpRuntime ?? false;
        LocalLarpGameBox.Text = loader?.GameExecutable ?? "";
        LocalLarpDataBox.Text = loader?.DataDirectory ?? "";
        LocalLarpCacheBox.Text = loader?.CacheDirectory ?? "";
        LocalLarpConsoleBox.SelectedIndex = loader?.ConsoleModel == "series-x" ? 1 : 0;
        LocalLarpFrameBox.Text = (loader?.FrameRate ?? 30).ToString();
        UpdateLocalLoaderControls();
        UpdateLocalRuntimeMode();
        EditorCheckpoint("local");
    }

    private LocalLoader ReadLocalLoaderEditor() => new()
    {
        Id = _editingLocalLoader?.Id ?? Guid.NewGuid().ToString("N"),
        Name = LocalLoaderNameBox.Text.Trim(),
        FilePath = LocalLoaderPathBox.Text,
        WorkingDirectory = LocalLoaderFolderBox.Text.Trim(),
        Arguments = LocalLoaderArgsBox.Text.Replace("\r\n", "\n").Split('\n').Where(s => s.Length != 0).ToList(),
        LarpRuntime = LocalLarpBox.IsChecked == true,
        GameExecutable = LocalLarpGameBox.Text.Trim(), DataDirectory = LocalLarpDataBox.Text.Trim(), CacheDirectory = LocalLarpCacheBox.Text.Trim(),
        ConsoleModel = LocalLarpConsoleBox.SelectedIndex == 1 ? "series-x" : "series-s",
        FrameRate = int.TryParse(LocalLarpFrameBox.Text, out var fps) ? fps : 0,
        ShowConsole = LocalLoaderConsoleBox.IsChecked == true
    };

    private bool HasLocalLoaderEdits()
    {
        var draft = ReadLocalLoaderEditor();
        var saved = _editingLocalLoader ?? new LocalLoader();
        return draft.Name != saved.Name || draft.FilePath != saved.FilePath ||
               draft.WorkingDirectory != saved.WorkingDirectory || draft.ShowConsole != saved.ShowConsole ||
               draft.LarpRuntime != saved.LarpRuntime || draft.GameExecutable != saved.GameExecutable || draft.DataDirectory != saved.DataDirectory || draft.CacheDirectory != saved.CacheDirectory || draft.ConsoleModel != saved.ConsoleModel || draft.FrameRate != saved.FrameRate ||
               !draft.Arguments.SequenceEqual(saved.Arguments);
    }

    private bool CanDiscardLocalLoaderEdits() => !HasLocalLoaderEdits() ||
        LocBox.Show(this, "Discard the unsaved loader changes?", "Local Loaders",
            MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;

    private void NewLocalLoader_Click(object sender, RoutedEventArgs e)
    {
        if (!CanDiscardLocalLoaderEdits()) return;
        LaunchNavButton.IsChecked = true;
        RefreshLocalLoaders(null);
        ShowLocalRunnerDraft();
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
        var previousFolder = Path.GetDirectoryName(LocalLoaderPathBox.Text);
        if (string.IsNullOrWhiteSpace(LocalLoaderFolderBox.Text) || string.Equals(LocalLoaderFolderBox.Text, previousFolder, StringComparison.OrdinalIgnoreCase))
            LocalLoaderFolderBox.Text = ""; // use the newly chosen script/program's own folder
        LocalLoaderPathBox.Text = dialog.FileName;
        if (string.IsNullOrWhiteSpace(LocalLoaderNameBox.Text))
            LocalLoaderNameBox.Text = Path.GetFileNameWithoutExtension(dialog.FileName);
    }

    private void LocalRuntimeMode_Changed(object sender, RoutedEventArgs e) => UpdateLocalRuntimeMode();
    private void UpdateLocalRuntimeMode()
    {
        if (LocalLarpBox == null || LocalLarpDirectFields == null || LocalScriptHint == null) return;
        ApplyLocalRuntimeMode(LocalLoaderPathBox.Text, LocalLarpBox, LocalLarpDirectFields, LocalScriptHint);
    }
    public static void ApplyLocalRuntimeMode(string path, CheckBox direct, FrameworkElement fields, FrameworkElement hint)
    {
        var extension = Path.GetExtension(path);
        var script = extension.Equals(".cmd", StringComparison.OrdinalIgnoreCase) || extension.Equals(".bat", StringComparison.OrdinalIgnoreCase);
        if (script) direct.IsChecked = false;
        direct.IsEnabled = !script;
        hint.Visibility = script || string.IsNullOrWhiteSpace(path) ? Visibility.Visible : Visibility.Collapsed;
        fields.Visibility = direct.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
    }

    private void BrowseLocalLoaderFolder_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Choose the loader's working folder" };
        if (dialog.ShowDialog(this) == true) LocalLoaderFolderBox.Text = dialog.FolderName;
    }

    private void ChooseLarpPath_Click(object sender, RoutedEventArgs e)
    {
        var kind = (sender as Button)?.Tag as string;
        if (kind == "game") { var dlg = new OpenFileDialog { Filter = "Game executable (*.exe)|*.exe" }; if (dlg.ShowDialog(this) == true) LocalLarpGameBox.Text = dlg.FileName; return; }
        var folder = new OpenFolderDialog { Title = "Choose a dedicated " + kind + " folder outside the runtime" };
        if (folder.ShowDialog(this) != true) return;
        if (kind == "data") LocalLarpDataBox.Text = folder.FolderName; else LocalLarpCacheBox.Text = folder.FolderName;
    }
    private static void ValidateLocalRuntimeData(LocalLoader loader)
    {
        if (!loader.LarpRuntime) return;
        foreach (var folder in new[] { loader.DataDirectory, loader.CacheDirectory })
            if (SafeStorage.ProblemWithRegisteredDataFolder(folder) is { } problem) throw new ArgumentException(problem);
    }

    private void SaveLocalLoader_Click(object sender, RoutedEventArgs e) => SaveLocalLoader();

    /// <summary>Saves the loader shown in the editor; false (the reason in the status line) when it is not valid.</summary>
    private bool SaveLocalLoader()
    {
        var previous = _config.LocalLoaders;
        try
        {
            var loader = ReadLocalLoaderEditor();
            ValidateLocalRuntimeData(loader);
            LocalLoaderService.CreateStartInfo(loader); // validate without starting anything
            var updated = new List<LocalLoader>(previous);
            var index = _editingLocalLoader == null ? -1 : previous.IndexOf(_editingLocalLoader);
            if (index < 0) updated.Add(loader); else updated[index] = loader;
            _config.LocalLoaders = updated;
            if (!_configService.Save(_config)) throw new IOException(_configService.LastSaveError);
            ApplyRegistryDataProtection();
            RefreshLocalLoaders(loader);
            EditorCheckpoint("local", saved: true);
            LocalLoaderStatus.Text = loader.LarpRuntime ? "Runtime files checked. First launch may compile pipelines for several minutes; wait for the runtime's progress before expecting input." : "Loader saved. Ready to launch.";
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
            ValidateLocalRuntimeData(_editingLocalLoader);
            var start = LocalLoaderService.CreateStartInfo(_editingLocalLoader);
            if (_editingLocalLoader.LarpRuntime) { Directory.CreateDirectory(_editingLocalLoader.DataDirectory); Directory.CreateDirectory(_editingLocalLoader.CacheDirectory); }
            process = new Process { StartInfo = start };
            if (!process.Start()) throw new InvalidOperationException("The loader could not be started.");
            _localLoaderProcess = process;
            UpdateLocalLoaderControls();
            LocalLoaderStatus.Text = $"Running {_editingLocalLoader.Name}. Stop Loader stops this process and its attached children. Closing the launcher leaves it running." +
                (_editingLocalLoader.LarpRuntime ? " First launch may compile pipelines for several minutes; input may wait until compilation finishes." : "");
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
        RunnerBox.IsEnabled = !running;
        LocalLoaderEditor.IsEnabled = !running;
        NewLocalLoaderButton.IsEnabled = !running;
        SaveLocalLoaderButton.IsEnabled = !running;
        LaunchLocalLoaderButton.IsEnabled = !running;
        RemoveLocalLoaderButton.IsEnabled = !running && _editingLocalLoader != null;
        StopLocalLoaderButton.IsEnabled = running;
    }
}
