// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private readonly OperationCoordinator _operations = new();
    private OperationHistory? _operationHistory;
    private readonly Dictionary<Guid, OperationRetry> _operationRetries = new();
    private void InitializeOperations()
    {
        OperationQueue.ItemsSource = _operations.Pending;
        _operations.Changed += () =>
        {
            RefreshDedicatedRunnerState();
            if (_operations.HasWork) QueueExpander.IsExpanded = true;
            QueueActiveText.Text = _operations.Active is { } job ? "Running: " + job.Name : "No operation running";
            QueueCancelButton.IsEnabled = _operations.Active != null;
            OperationQueue.Visibility = _operations.Pending.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        };
        _operations.Message += message => Log("[Queue] " + message);
    }
    /// <summary>
    /// The shared guard for async event handlers: an error the handler didn't expect is written to Activity and crash.log
    /// and, unless <paramref name="quiet"/>, shown in a short message. SimpLoaderVI keeps running; only errors that leave the
    /// process in doubt (<see cref="App.IsFatal"/>) still go to the app's crash handler.
    /// </summary>
    private async void RunGuarded(string action, Func<Task> work, bool quiet = false)
    {
        try { await work(); }
        catch (OperationCanceledException) { Log("[" + action + "] Cancelled."); }
        catch (Exception ex) when (!App.IsFatal(ex))
        {
            Log("[!] " + action + ": " + ex.Message);
            App.WriteCrashLog(action + " failed (SimpLoaderVI kept running):", ex);
            if (!quiet)
                LocBox.Show(this, string.Format(Localizer.T("{0} did not work: {1}"), Localizer.T(action), ex.Message), ProductInfo.Name, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async Task QueueOperationAsync(string key, string name, Func<string> definition, Func<CancellationToken, Task> run)
    {
        if (!_operations.HasWork && RefuseWhileStorageWorkActive(name)) return;
        _operationHistory ??= new OperationHistory(Path.Combine(Paths.Root, "operation-history.json"));
        var id = Guid.NewGuid(); var queued = DateTime.UtcNow; var started = queued;
        var state = "Not applied"; var detail = "No successful change was reported; review Activity.";
        string expected;
        try { expected = definition(); }
        catch (Exception ex) { Log("[Queue] Could not validate operation: " + ex.Message); return; }
        try
        {
            ShowActivity();
            await _operations.Enqueue(key, name, async ct =>
            {
                started = DateTime.UtcNow;
                ct.ThrowIfCancellationRequested();
                if (definition() != expected) throw new InvalidOperationException("This entry or its storage location changed while waiting. Queue it again after review.");
                if (RefuseWhileStorageWorkActive(name)) throw new InvalidOperationException("Another operation or game is active.");
                await run(ct);
                ct.ThrowIfCancellationRequested();
                state = _operations.Active?.Succeeded == true ? "Succeeded" : "Not applied";
                detail = _operations.Active?.Detail ?? "";
            });
        }
        catch (OperationCanceledException) { state = "Cancelled"; detail = "Cancelled. Completed file swaps were kept."; Log("[Queue] Cancelled " + name + "."); }
        catch (Exception ex) { state = "Failed"; detail = ex.Message; Log("[Queue] " + name + ": " + ex.Message); }
        finally
        {
            _operationRetries[id] = new(definition, expected, () => QueueOperationAsync(key, name, definition, run));
            _operationHistory.Append(new(id, name, state, started, Math.Max(0, (DateTime.UtcNow - started).TotalSeconds), detail));
            var keep = _operationHistory.Entries.Select(x => x.Id).ToHashSet();
            foreach (var old in _operationRetries.Keys.Where(x => !keep.Contains(x)).ToArray()) _operationRetries.Remove(old);
        }
    }
    private void OperationHistory_Click(object sender, RoutedEventArgs e)
    {
        _operationHistory ??= new OperationHistory(Path.Combine(Paths.Root, "operation-history.json"));
        var win = NewDialog("Operation history", 780, 510);
        var list = new ListBox { ItemsSource = _operationHistory.Entries.ToArray(), MinHeight = 130, MaxHeight = 270, Tag = "UserContent" };
        var detail = Txt("Recent results are stored locally. Retry is available for failed/cancelled operations from this session only; nothing resumes automatically.");
        if (_operationHistory.Problem != null) detail.Text += "\n" + _operationHistory.Problem;
        var retry = new Button { Content = "Retry", Style = (Style)FindResource("PrimaryActionButton"), IsEnabled = false };
        var clear = new Button { Content = "Clear history", Style = (Style)FindResource("SecondaryButton"), IsEnabled = _operationHistory.Problem == null };
        list.SelectionChanged += (_, _) =>
        {
            if (list.SelectedItem is not OperationResult item) return;
            detail.Text = item.Detail + (_operationHistory.Problem == null ? "" : "\n" + _operationHistory.Problem);
            retry.IsEnabled = item.State is "Failed" or "Cancelled" && _operationRetries.ContainsKey(item.Id) && !_operations.HasWork;
        };
        retry.Click += async (_, _) =>
        {
            if (list.SelectedItem is not OperationResult item || !_operationRetries.TryGetValue(item.Id, out var action)) return;
            if (action.Problem is { } problem) { detail.Text = problem; retry.IsEnabled = false; return; }
            if (RefuseWhileStorageWorkActive("Retrying the operation")) return;
            if (LocBox.Show(win, "Retry this operation?\n\n" + item.Name, "Operation history", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            win.Close();
            try { await action.RunAsync(); } catch (Exception ex) { Log("[Queue] Retry refused: " + ex.Message); }
        };
        clear.Click += (_, _) => { _operationHistory.Clear(); _operationRetries.Clear(); list.ItemsSource = Array.Empty<OperationResult>(); retry.IsEnabled = false; detail.Text = _operationHistory.Problem ?? "History cleared."; };
        win.Content = DialogLayout([list, detail], retry, clear, new Button { Content = "Close", IsCancel = true, Style = (Style)FindResource("SecondaryButton") });
        win.ShowDialog();
    }
    private string RunnerDefinition(RunnerProfile p) => JsonSerializer.Serialize(_profiles.FirstOrDefault(x => x.Id == p.Id)) + "|" + RunnerService.EffectiveRunnersRoot + "|" + _config.ReviewBeforeBuild;
    private void QueueCancel_Click(object sender, RoutedEventArgs e) => _operations.CancelActive();
    private void QueueRemove_Click(object sender, RoutedEventArgs e) { if (OperationQueue.SelectedItem is OperationCoordinator.Job job) _operations.Remove(job); }
    private void QueueUp_Click(object sender, RoutedEventArgs e) { if (OperationQueue.SelectedItem is OperationCoordinator.Job job) _operations.Move(job, -1); }
    private void QueueDown_Click(object sender, RoutedEventArgs e) { if (OperationQueue.SelectedItem is OperationCoordinator.Job job) _operations.Move(job, 1); }

    /// <param name="approve">Asked with the downloaded file before anything is replaced; false stops with <see cref="DownloadDeclinedException"/>.</param>
    private async Task DownloadPrebuiltAsync(string id, string currentVersion, string url, string target, long maxBytes, Action<string>? status, string? sha256, Func<string, Task<bool>>? approve = null)
    {
        if (SafeStorage.HasReparsePoint(target)) throw new InvalidDataException("A linked installation cannot be updated.");
        var staged = target + ".download-" + Guid.NewGuid().ToString("N");
        try {
            await DownloadAsync(url, staged, maxBytes, status, sha256);
            _operations.Token.ThrowIfCancellationRequested();
            if (approve != null && !await approve(staged))
                throw new DownloadDeclinedException(string.Format(Localizer.T("{0} was not installed: you chose not to install the download."), Path.GetFileName(target)));
            await Task.Run(() => PrebuiltRollback.Keep(id, target, currentVersion, _operations.Token));
            _operations.Token.ThrowIfCancellationRequested();
            File.Move(staged, target, overwrite: true);
        } finally { TryDeleteTempFile(staged); }
    }

    /// <summary>
    /// Removes a temporary download in a finally block. A locked or vanished file must not replace the real error
    /// (or skip what follows it), so failures are only logged.
    /// </summary>
    private void TryDeleteTempFile(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Log("[!] Could not remove the temporary file " + Path.GetFileName(path) + ": " + ex.Message); }
    }

    private bool RefusePinned(string id)
    {
        if (!_config.PinnedRunnerVersions.TryGetValue(id, out var version)) return false;
        LocBox.Show(this, "This runner is pinned to " + version + ". Unpin it in Versions before updating or rebuilding.", "Pinned version", MessageBoxButton.OK, MessageBoxImage.Information);
        return true;
    }
    private void RunnerVersions_Click(object sender, RoutedEventArgs e)
    {
        var choices = _profiles.Where(p => p.Id != "nvidia" && (RunnerInstalled(p) || _config.PinnedRunnerVersions.ContainsKey(p.Id))).Select(p => (p.Id, p.Name, Version: BuiltVersion(p) ?? "unknown")).ToList();
        if (NvidiaInstalled || _config.PinnedRunnerVersions.ContainsKey("darner")) choices.Add(("darner", "Darner", _config.NvidiaTag));
        if (ReVIctoryInstalled || _config.PinnedRunnerVersions.ContainsKey("revictory")) choices.Add(("revictory", "ReVIctory", _config.ReVIctoryTag));
        if (choices.Count == 0) { LocBox.Show(this, "Install a runner first. Local files are managed externally.", "Versions", MessageBoxButton.OK, MessageBoxImage.Information); return; }
        var list = new ComboBox { ItemsSource = choices.Select(x => x.Name + " — " + x.Version), SelectedIndex = 0, Margin = new Thickness(0, 10, 0, 10) };
        var state = new TextBlock { TextWrapping = TextWrapping.Wrap };
        var pin = new Button { Style = (Style)FindResource("PrimaryActionButton") };
        var restore = new Button { Content = "Restore previous build", Style = (Style)FindResource("SecondaryButton") };
        string? ProviderExe(string id) => id switch { "darner" => NvidiaExe, "revictory" => ReVIctoryExe, _ => null };
        restore.Click += async (_, _) => {
            var item = choices[list.SelectedIndex];
            if (RefuseWhileStorageWorkActive("Restoring a release")) return;
            if (LocBox.Show(this, "Restore " + item.Name + "'s previous downloaded runtime? Current files are backed up first. Saves and current settings stay in place.", "Restore release", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            if (RefuseWhileStorageWorkActive("Restoring a release")) return;
            var restoredIndex = list.SelectedIndex;
            _storageBusy = true; restore.IsEnabled = list.IsEnabled = pin.IsEnabled = false;
            try {
                var restored = await Task.Run(() => PrebuiltRollback.Restore(item.Id, ProviderExe(item.Id)!, item.Version));
                switch (item.Id) { case "darner": _config.NvidiaTag = restored; break; case "revictory": _config.ReVIctoryTag = restored; break; }
                if (_config.PinnedRunnerVersions.ContainsKey(item.Id)) _config.PinnedRunnerVersions[item.Id] = restored;
                _configService.SaveInBackground(_config); UpdateNvidiaState(); UpdateReVIctoryState(); await RefreshVersionAsync();
                var selectedIndex = restoredIndex;
                choices[selectedIndex] = (item.Id, item.Name, restored);
                list.ItemsSource = choices.Select(x => x.Name + " — " + x.Version).ToArray(); list.SelectedIndex = selectedIndex;
                state.Text = "Restored " + item.Name + " " + restored + ". Close and reopen Versions to refresh the list.";
            } catch (Exception ex) { state.Text = "Restore failed: " + ex.Message; }
            finally { _storageBusy = false; restore.IsEnabled = list.IsEnabled = pin.IsEnabled = true; }
        };
        void Refresh() { if (list.SelectedIndex < 0) return; var item = choices[list.SelectedIndex]; var pinned = _config.PinnedRunnerVersions.ContainsKey(item.Id); pin.Content = pinned ? "Unpin version" : "Pin installed version"; restore.Visibility = ProviderExe(item.Id) != null ? Visibility.Visible : Visibility.Collapsed; state.Text = pinned ? "Pinned: in-app installs, source updates and rebuilds are blocked." : "Updates are allowed. Pinning keeps this installed version until you unpin it."; }
        list.SelectionChanged += (_, _) => Refresh();
        pin.Click += (_, _) => { if (RefuseWhileStorageWorkActive("Changing a version pin")) return; var item = choices[list.SelectedIndex]; var old = _config.PinnedRunnerVersions.GetValueOrDefault(item.Id); if (old != null) _config.PinnedRunnerVersions.Remove(item.Id); else _config.PinnedRunnerVersions[item.Id] = item.Version; if (!_configService.Save(_config)) { if (old != null) _config.PinnedRunnerVersions[item.Id] = old; else _config.PinnedRunnerVersions.Remove(item.Id); } Refresh(); };
        var win = NewDialog("Runner versions", 560, 310);
        win.Content = DialogLayout([Txt("Pin a working version. Restore previous build is available on each source runner's detail panel; release-based runners also offer Other versions."), list, state], pin, restore, new Button { Content = "Close", IsCancel = true });
        Refresh(); win.ShowDialog();
    }
}
