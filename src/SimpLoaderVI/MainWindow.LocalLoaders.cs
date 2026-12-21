// SPDX-License-Identifier: GPL-3.0-only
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
    private string? _localProcessRunnerId;
    private string? _localEditorBaseline;
    private CancellationTokenSource? _localValidationCts;
    private string? _localValidationRunnerId;
    private bool _localValidationCancelled;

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
        _localEditorBaseline = loader == null ? null : System.Text.Json.JsonSerializer.Serialize(loader);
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
        var dialog = StartIn(new OpenFolderDialog { Title = "Choose the loader's working folder" }, LocalLoaderFolderBox.Text.Length > 0 ? LocalLoaderFolderBox.Text : Path.GetDirectoryName(LocalLoaderPathBox.Text));
        if (dialog.ShowDialog(this) == true) LocalLoaderFolderBox.Text = dialog.FolderName;
    }

    private void ChooseLarpPath_Click(object sender, RoutedEventArgs e)
    {
        var kind = (sender as Button)?.Tag as string;
        if (kind == "game") { var dlg = new OpenFileDialog { Filter = "Game executable (*.exe)|*.exe" }; if (dlg.ShowDialog(this) == true) LocalLarpGameBox.Text = dlg.FileName; return; }
        var folder = StartIn(new OpenFolderDialog { Title = "Choose a dedicated " + kind + " folder outside the runtime" }, kind == "data" ? LocalLarpDataBox.Text : LocalLarpCacheBox.Text);
        if (folder.ShowDialog(this) != true) return;
        if (kind == "data") LocalLarpDataBox.Text = folder.FolderName; else LocalLarpCacheBox.Text = folder.FolderName;
    }
    private static void ValidateLocalRuntimeData(LocalLoader loader)
    {
        if (!loader.LarpRuntime) return;
        foreach (var folder in new[] { loader.DataDirectory, loader.CacheDirectory })
            if (SafeStorage.ProblemWithRegisteredDataFolder(folder) is { } problem) throw new ArgumentException(problem);
    }

    private async void SaveLocalLoader_Click(object sender, RoutedEventArgs e) => await SaveLocalLoaderAsync();

    /// <summary>Saves the loader shown in the editor; false (the reason in the status line) when it is not valid.</summary>
    private async Task<bool> SaveLocalLoaderAsync()
    {
        try
        {
            var loader = ReadLocalLoaderEditor();
            LocalLoaderStatus.Text = "Checking runner files...";
            await SaveLocalDefinitionAsync(loader, _editingLocalLoader == null ? null : _localEditorBaseline);
            RefreshLocalLoaders(loader);
            EditorCheckpoint("local", saved: true);
            LocalLoaderStatus.Text = loader.LarpRuntime ? "Runtime files checked. First launch may compile pipelines for several minutes; wait for the runtime's progress before expecting input." : "Loader saved. Ready to launch.";
            return true;
        }
        catch (Exception ex)
        {
            LocalLoaderStatus.Text = "Could not save loader: " + ex.Message;
            return false;
        }
    }

    private void RemoveLocalLoader_Click(object sender, RoutedEventArgs e)
    {
        if (_editingLocalLoader == null) return;
        if (LocBox.Show(this, $"Remove '{_editingLocalLoader.Name}' from the launcher? Its files will stay on disk.",
                "Remove loader entry", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        if (RefuseWhileStorageWorkActive("Removing a runner entry")) return;
        var previous = _config.LocalLoaders;
        try
        {
            _config.LocalLoaders = previous.Where(l => l.Id != _editingLocalLoader.Id).ToList();
            if (!_configService.Save(_config)) throw new IOException(_configService.LastSaveError);
            _runnerPages.Remove(RunnerRegistry.LoaderKey(_editingLocalLoader.Id));
            RefreshLocalLoaders(null);
            ApplyRegistryDataProtection();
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
        if ((_editingLocalLoader == null || HasLocalLoaderEdits()) && !await SaveLocalLoaderAsync()) return;
        if (_editingLocalLoader == null) return;
        try { EnsureLocalDefinitionCurrent(_editingLocalLoader.Id, _localEditorBaseline!); await StartLocalRunnerAsync(_editingLocalLoader, message => LocalLoaderStatus.Text = message); }
        catch (Exception ex) { LocalLoaderStatus.Text = ex.Message; }
    }

    private async Task SaveLocalDefinitionAsync(LocalLoader loader, string? expected = null)
    {
        if (RefuseWhileStorageWorkActive("Saving runner settings")) throw new InvalidOperationException("Wait for the current game or file operation before saving runner settings.");
        if (expected != null) EnsureLocalDefinitionCurrent(loader.Id, expected);
        await ValidateLocalDefinitionAsync(loader);
        if (RefuseWhileStorageWorkActive("Saving runner settings")) throw new InvalidOperationException("Another operation started while validating the runner.");
        if (expected != null) EnsureLocalDefinitionCurrent(loader.Id, expected);
        var previous = _config.LocalLoaders;
        var updated = new List<LocalLoader>(previous);
        var index = updated.FindIndex(x => x.Id == loader.Id);
        if (index < 0) updated.Add(loader); else updated[index] = loader;
        _config.LocalLoaders = updated;
        if (!_configService.Save(_config)) { _config.LocalLoaders = previous; throw new IOException(_configService.LastSaveError); }
        ApplyRegistryDataProtection();
        RefreshRunnerLibrary();
        if (_editingLocalLoader?.Id == loader.Id && !HasLocalLoaderEdits()) LoadLocalLoaderEditor(loader);
    }

    private void EnsureLocalDefinitionCurrent(string id, string expected)
    {
        var current = _config.LocalLoaders.FirstOrDefault(x => x.Id == id);
        if (current == null || System.Text.Json.JsonSerializer.Serialize(current) != expected)
            throw new InvalidOperationException("This runner changed in another editor. Revert to reload its saved settings before saving or launching.");
    }

    private readonly Dictionary<string, (string Definition, NativeRunDiagnostics.Session Session)> _nativeLogSessions = [];
    private async Task InspectNativeLogsAsync(SimpLoaderVI.Controls.RunnerPage page)
    {
        var loader = page.ReadLocal();
        var definition = System.Text.Json.JsonSerializer.Serialize(loader);
        if (!_nativeLogSessions.TryGetValue(loader.Id, out var session) || session.Definition != definition)
        { page.Status.Text = "No matching native launch baseline in this session. Save and launch this runner first, then inspect again. Historical logs are not treated as a new failure."; return; }
        var report = await InspectReadinessAsync(ct => [new ReadinessItem("Native logs since the last tracked launch", "Advisory", session.Session.Finish(ct))]);
        if (_activeRunnerPageKey != page.Key || System.Text.Json.JsonSerializer.Serialize(page.ReadLocal()) != definition) return;
        ShowTextPreview("Native log evidence", report[0].Detail, false, "Close");
    }
    private async Task StartLocalRunnerAsync(LocalLoader loader, Action<string> status, Action? verifyCurrent = null, Action<CancellationToken>? extraValidation = null, bool reviewPlay = true)
    {
        if (_localLoaderProcess != null || RefuseWhileStorageWorkActive("Starting the loader")) return;
        Process? process = null;
        var nativeProfile = _profiles.FirstOrDefault(p => p.IsNativeRepository && NativePackages.LoaderId(p) == loader.Id);
        var mark = BeginSession(nativeProfile?.Id ?? RunnerRegistry.LoaderKey(loader.Id), nativeProfile == null ? null : BuiltVersion(nativeProfile));
        RunnerSessionOutcome? outcome = null;
        var started = false;
        try
        {
            var expected = System.Text.Json.JsonSerializer.Serialize(loader);
            status("Checking runner files...");
            NativeRunDiagnostics.Session? diagnostics = null;
            var start = await ValidateLocalDefinitionAsync(loader, ct =>
            {
                extraValidation?.Invoke(ct);
                var target = NativeRunDiagnostics.Resolve(loader);
                if (target != null) { NativeRunDiagnostics.ValidateGame(target); diagnostics = NativeRunDiagnostics.Capture(target); }
            });
            if (RefuseWhileStorageWorkActive("Starting the loader")) return;
            if (verifyCurrent == null) EnsureLocalDefinitionCurrent(loader.Id, expected); else verifyCurrent();
            if (reviewPlay && !AcceptReviewedLaunch("local:" + loader.Id, () => LaunchReview.Local(loader, start), status)) return;
            if (loader.LarpRuntime) { Directory.CreateDirectory(loader.DataDirectory); Directory.CreateDirectory(loader.CacheDirectory); }
            process = new Process { StartInfo = start };
            if (!process.Start()) throw new InvalidOperationException("The loader could not be started.");
            started = true;
            _localLoaderProcess = process; _localProcessRunnerId = loader.Id;
            SetNowPlaying(process, loader.Name, nativeProfile == null ? RunnerRegistry.LoaderKey(loader.Id) : RunnerRegistry.Key(nativeProfile), FolderOf(loader.FilePath), process);
            if (diagnostics != null)
            {
                _nativeLogSessions[loader.Id] = (expected, diagnostics);
                if (_nativeLogSessions.Count > 64) _nativeLogSessions.Remove(_nativeLogSessions.Keys.First());
            }
            UpdateLocalLoaderControls();
            status($"Running {loader.Name}. Stop stops this process and its attached children. Programs it starts separately may continue independently.");
            await process.WaitForExitAsync();
            outcome = ExitOutcome(process.ExitCode);
            var result = new LaunchDiagnosis(loader.LarpRuntime ? "larp" : "other").Explain(process.ExitCode) + " Programs it started separately may still be running.";
            if (diagnostics != null)
            {
                // Keep the operation/owned-process guard until bounded log inspection finishes.
                var evidence = await Task.Run(() => diagnostics.Finish());
                result += " " + evidence;
                Log("[Native diagnostics] " + evidence);
            }
            status(result);
        }
        catch (OperationCanceledException) { outcome = RunnerSessionOutcome.Stopped; status("Loader check canceled."); }
        catch (Exception ex) { outcome ??= started ? RunnerSessionOutcome.TrackingEnded : RunnerSessionOutcome.StartFailed; status("Could not run loader: " + ex.Message); }
        finally
        {
            if (outcome is { } result) FinishSession(mark, result);
            if (process != null) ClearNowPlaying(process);
            _localLoaderProcess = null; _localProcessRunnerId = null;
            process?.Dispose(); UpdateLocalLoaderControls();
        }
    }

    private void StopLocalLoader_Click(object sender, RoutedEventArgs e)
    {
        if (_editingLocalLoader is { } loader && (loader.Id == _localProcessRunnerId || loader.Id == _localValidationRunnerId)) StopLocalRunner(message => LocalLoaderStatus.Text = message);
    }

    private void StopLocalRunner(Action<string> status)
    {
        if (_localValidationCts is { } validation) { _localValidationCancelled = true; validation.Cancel(); status("Canceling runner validation..."); return; }
        try
        {
            if (_localLoaderProcess is { HasExited: false } process)
            {
                StopLocalLoaderButton.IsEnabled = false;
                status("Stopping loader...");
                _ = OwnedProcessStop.StopAsync(process, OwnedProcessStop.DefaultGrace, status);
            }
        }
        catch (Exception ex) { status("Could not stop loader: " + ex.Message); }
    }

    private void UpdateLocalLoaderControls()
    {
        var running = _localLoaderProcess != null;
        var busy = running || _storageBusy;
        RunnerBox.IsEnabled = !busy;
        LocalLoaderEditor.IsEnabled = !busy;
        NewLocalLoaderButton.IsEnabled = !busy;
        SaveLocalLoaderButton.IsEnabled = !busy;
        LaunchLocalLoaderButton.IsEnabled = !busy;
        RemoveLocalLoaderButton.IsEnabled = !busy && _editingLocalLoader != null;
        StopLocalLoaderButton.IsEnabled = _editingLocalLoader is { } editing && (editing.Id == _localProcessRunnerId || editing.Id == _localValidationRunnerId);
        StopLocalLoaderButton.Content = _localValidationCts != null ? "Cancel check" : "Stop loader";
        RefreshDedicatedRunnerState();
    }
    private async Task<ProcessStartInfo> ValidateLocalDefinitionAsync(LocalLoader loader, Action<CancellationToken>? extraValidation = null)
    {
        // Hold the file-work guard across the await. No save/process starts on the worker.
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        _localValidationCts = timeout; _localValidationRunnerId = loader.Id; _localValidationCancelled = false;
        _storageBusy = true; UpdateLocalLoaderControls();
        try
        {
            var start = await Task.Run(() => { ValidateLocalRuntimeData(loader); extraValidation?.Invoke(timeout.Token); return LocalLoaderService.CreateStartInfo(loader, timeout.Token); }, timeout.Token);
            timeout.Token.ThrowIfCancellationRequested();
            return start;
        }
        catch (OperationCanceledException) when (_localValidationCancelled) { throw new OperationCanceledException("Runner validation canceled. No runner was started."); }
        catch (OperationCanceledException) { throw new TimeoutException("Runtime validation took too long. Check that the package's drive is responding, then try again."); }
        finally { _localValidationCts = null; _localValidationRunnerId = null; _storageBusy = false; UpdateLocalLoaderControls(); }
    }
}
