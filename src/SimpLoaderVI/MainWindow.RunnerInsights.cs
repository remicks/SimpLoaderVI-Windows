// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private sealed record SessionMark(string Key, string? Version, DateTimeOffset Start, long StopwatchTicks, int Epoch)
    { internal bool Completed { get; set; } }
    private int _sessionEpoch;
    private RunnerSessionStore? _sessionStore;
    private RunnerSessionStore SessionStore => _sessionStore ??= new(Paths.Root);
    private SessionMark? BeginSession(string key, string? version) => _config.RecordRunnerSessions && !Paths.IsReview && PlayCommand.IsValidId(key)
        ? new(key, version, DateTimeOffset.UtcNow, Stopwatch.GetTimestamp(), _sessionEpoch) : null;

    private void FinishSession(SessionMark? mark, RunnerSessionOutcome outcome)
    {
        if (mark == null || mark.Completed || !_config.RecordRunnerSessions || mark.Epoch != _sessionEpoch) return;
        mark.Completed = true;
        var rows = RunnerInsights.Add(SessionStore.Read(), mark.Key, mark.Version, mark.Start,
            Stopwatch.GetElapsedTime(mark.StopwatchTicks), outcome);
        if (!SessionStore.Save(rows)) Log("[!] Could not save the local runner session summary.");
    }

    private static RunnerSessionOutcome ExitOutcome(int code) => code == 0 ? RunnerSessionOutcome.Exited : RunnerSessionOutcome.NonZeroExit;

    private sealed record InsightRunner(string Key, string Name, string? Installed, string? ReleaseApi, bool Present = true)
    { public override string ToString() => Name; }

    private static string? InsightEndpoint(RunnerProfile profile)
    {
        if (NativePackages.SourceOf(profile.GitUrl) is not { } source) return null;
        if (source.IsGitHub && !profile.IsNativeRepository && !RunnerService.UsesTags(profile))
            return source.Api + "/commits/" + Uri.EscapeDataString(RunnerService.BranchOf(profile) ?? "HEAD");
        return source.Api + "/releases/latest";
    }

    private void RunnerInsights_Click(object sender, RoutedEventArgs e)
    {
        var choices = _profiles.Where(p => p.Id != "nvidia")
            .Select(p => (Profile: p, Present: RunnerInstalled(p)))
            .Where(row => row.Present || _config.PinnedRunnerVersions.ContainsKey(row.Profile.Id))
            .Select(row => new InsightRunner(row.Profile.Id, row.Profile.Name, BuiltVersion(row.Profile),
                InsightEndpoint(row.Profile), row.Present)).ToList();
        if (NvidiaInstalled || _config.PinnedRunnerVersions.ContainsKey("darner")) choices.Add(new("darner", "Darner", _config.NvidiaTag, $"{NvidiaSite}/api/v1/repos/{NvidiaRepo}/releases/latest", NvidiaInstalled));
        if (ReVIctoryInstalled || _config.PinnedRunnerVersions.ContainsKey("revictory")) choices.Add(new("revictory", "ReVIctory", _config.ReVIctoryTag, $"https://api.github.com/repos/{ReVIctoryRepo}/releases/latest", ReVIctoryInstalled));
        choices.AddRange(_config.LocalLoaders.Select(l => new InsightRunner(RunnerRegistry.LoaderKey(l.Id), l.Name, null, null)));

        var win = NewDialog("Runner insights", 780, 670);
        using var lifetime = new CancellationTokenSource();
        win.Closed += (_, _) => lifetime.Cancel();
        var runners = new ComboBox { ItemsSource = choices, SelectedIndex = choices.Count > 0 ? 0 : -1, Margin = new Thickness(0, 0, 0, 8) };
        System.Windows.Automation.AutomationProperties.SetName(runners, "Runner for insights");
        var installed = Txt("");
        var pinned = Txt("");
        var available = Txt("");
        var meta = Txt("");
        var notes = new TextBox { IsReadOnly = true, TextWrapping = TextWrapping.Wrap, MaxHeight = 150,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Tag = "UserContent" };
        System.Windows.Automation.AutomationProperties.SetName(notes, "Publisher changelog");
        var checkUpdates = new Button { Content = "Read available version and changelog", Style = (Style)FindResource("SecondaryButton") };
        var displays = new ComboBox { Margin = new Thickness(0, 0, 0, 8), Style = (Style)FindResource("ModernComboBox") };
        System.Windows.Automation.AutomationProperties.SetName(displays, "Monitor for readiness");
        var hdr = new CheckBox { Content = "Check Windows HDR and Advanced Color for this runner" };
        var displayStatus = Txt("Select a monitor or use the runner default.");
        var refreshDisplay = new Button { Content = "Check display readiness", Style = (Style)FindResource("SecondaryButton") };
        var tracking = new CheckBox { Content = "Keep the last 40 runner session summaries on this PC", IsChecked = _config.RecordRunnerSessions };
        var clear = new Button { Content = "Clear session summaries", Style = (Style)FindResource("SecondaryButton") };
        var history = new TextBox { IsReadOnly = true, TextWrapping = TextWrapping.Wrap, MaxHeight = 140,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Tag = "UserContent" };
        System.Windows.Automation.AutomationProperties.SetName(history, "Local runner session summaries");
        var loading = false;
        var status = Txt("");
        var monitorRows = Array.Empty<DisplayReadiness.Display>();
        var queryGeneration = 0;
        var readingDisplays = false;
        InsightRunner? Choice() => runners.SelectedItem as InsightRunner;
        void ReadDisplayPreference()
        {
            var pref = Choice() is { } item ? _config.RunnerDisplayPreferences.GetValueOrDefault(item.Key) : null;
            var wanted = pref?.Display;
            var active = monitorRows.ToList();
            if (wanted != null && !active.Any(d => d.Id == wanted)) active.Add(new(wanted, "Saved monitor (disconnected or not detected)", null, null));
            loading = true;
            try
            {
                displays.ItemsSource = new object[] { "Runner default" }.Concat(active).ToArray();
                displays.SelectedIndex = wanted == null ? 0 : active.FindIndex(d => d.Id == wanted) + 1;
                hdr.IsChecked = pref?.CheckHdr == true;
                displayStatus.Text = wanted != null && RunnerInsights.ResolveDisplay(wanted, monitorRows.Select(d => d.Id)) == null
                    ? "Saved monitor is not connected. Runner default remains in effect." : "Readiness only. Window placement and Windows settings are not changed.";
            }
            finally { loading = false; }
        }
        void UpdateHistory()
        {
            var item = Choice();
            var rows = SessionStore.Read().Where(s => s != null && s.Runner == item?.Key).Take(RunnerInsights.SessionLimit);
            history.Text = string.Join("\n", rows.Select(s =>
                $"{s.StartedUtc.LocalDateTime:g} | {RunnerInsights.Version(s.Version)} | {TimeSpan.FromSeconds(Math.Clamp(s.Seconds, 0, 604800)):g} | {s.Outcome}"));
            if (history.Text.Length == 0) history.Text = "No tracked sessions for this runner.";
            history.Text += "\nFrame time unavailable: no trusted frame timing source is connected. Process duration is not frame time.";
        }
        void UpdateChoice()
        {
            var item = Choice();
            queryGeneration++;
            installed.Text = "Installed: " + (item is { Present: false } ? "Not installed" : RunnerInsights.Version(item?.Installed));
            pinned.Text = "Pinned: " + (item == null || !_config.PinnedRunnerVersions.TryGetValue(item.Key, out var tag) ? "Not pinned" : RunnerInsights.Version(tag));
            available.Text = "Available: Not checked";
            notes.Clear();
            meta.Text = "Verification: no package checked.";
            checkUpdates.IsEnabled = item?.ReleaseApi != null;
            displays.IsEnabled = hdr.IsEnabled = item != null;
            refreshDisplay.IsEnabled = item != null && !readingDisplays;
            ReadDisplayPreference();
            UpdateHistory();
        }
        void SaveDisplay()
        {
            if (loading || Choice() is not { } item) return;
            _config.RunnerDisplayPreferences[item.Key] = new((displays.SelectedItem as DisplayReadiness.Display)?.Id, hdr.IsChecked == true);
            _configService.SaveInBackground(_config);
        }
        displays.SelectionChanged += (_, _) => SaveDisplay();
        hdr.Checked += (_, _) => SaveDisplay();
        hdr.Unchecked += (_, _) => SaveDisplay();
        runners.SelectionChanged += (_, _) => UpdateChoice();
        tracking.Click += (_, _) =>
        {
            ++_sessionEpoch;
            _config.RecordRunnerSessions = tracking.IsChecked == true;
            _configService.SaveInBackground(_config);
            status.Text = _config.RecordRunnerSessions ? "New sessions will be recorded locally." : "Recording off. Existing summaries remain until cleared.";
        };
        clear.Click += (_, _) =>
        {
            if (LocBox.Show(win, "Clear all local runner session summaries?", "Session summaries", MessageBoxButton.YesNo,
                MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            ++_sessionEpoch;
            if (!SessionStore.Clear())
            {
                status.Text = "Could not clear the local history. No change was made.";
                return;
            }
            status.Text = "Local runner session summaries cleared.";
            UpdateHistory();
        };
        checkUpdates.Click += async (_, _) =>
        {
            var item = Choice();
            if (item?.ReleaseApi == null) return;
            var generation = ++queryGeneration;
            checkUpdates.IsEnabled = false;
            notes.Clear();
            meta.Text = "Verification: no package checked.";
            available.Text = "Available: Checking publisher metadata…";
            try
            {
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);
                timeout.CancelAfter(TimeSpan.FromSeconds(12));
                var release = RunnerInsights.DescribeRelease(await DownloadService.GetApiTextAsync(item.ReleaseApi, timeout.Token));
                if (lifetime.IsCancellationRequested || queryGeneration != generation) return;
                available.Text = "Available: " + release.Version + (item.ReleaseApi.Contains("/commits/", StringComparison.Ordinal) ? " (source)" : " (published release)");
                notes.Text = release.Notes.Length == 0 ? "No changelog provided." : release.Notes;
                meta.Text = release.Metadata;
            }
            catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or System.IO.IOException or System.Text.Json.JsonException or OperationCanceledException or InvalidOperationException)
            {
                if (!lifetime.IsCancellationRequested && queryGeneration == generation) available.Text = "Available: Publisher metadata unavailable";
            }
            finally { if (!lifetime.IsCancellationRequested && queryGeneration == generation) checkUpdates.IsEnabled = true; }
        };
        async Task ReadDisplays(bool report)
        {
            var item = Choice();
            if (readingDisplays) return;
            readingDisplays = true;
            refreshDisplay.IsEnabled = false;
            try
            {
                var readColor = report && hdr.IsChecked == true;
                var output = await Task.Run(() => DisplayReadiness.Inspect(readColor));
                if (lifetime.IsCancellationRequested) return;
                monitorRows = output;
                ReadDisplayPreference();
                if (!report || Choice() != item || item == null) return;
                var pref = _config.RunnerDisplayPreferences.GetValueOrDefault(item.Key);
                var target = RunnerInsights.ResolveDisplay(pref?.Display, monitorRows.Select(d => d.Id));
                if (pref?.Display != null && target == null)
                    displayStatus.Text = "Saved monitor is not connected. Runner default remains in effect.";
                else if (output.FirstOrDefault(d => d.Id == target) is { } connected)
                    displayStatus.Text = connected.Name + " is connected. Window placement remains runner-controlled.";
                else
                    displayStatus.Text = "Runner default selected. The app cannot predict which monitor it will use.";
                if (pref?.CheckHdr == true) displayStatus.Text += "\n" + DisplayReadiness.DescribeColor(output.FirstOrDefault(d => d.Id == target));
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception or System.Security.SecurityException)
            {
                if (!lifetime.IsCancellationRequested) displayStatus.Text = "Display readiness unavailable. Runner defaults are unchanged.";
            }
            finally { readingDisplays = false; if (!lifetime.IsCancellationRequested) refreshDisplay.IsEnabled = Choice() != null; }
        }
        refreshDisplay.Click += async (_, _) => await ReadDisplays(true);
        win.Loaded += async (_, _) => await ReadDisplays(false);
        var frameTimes = new Button { Content = "Compare frame-time captures", Style = (Style)FindResource("SecondaryButton") };
        frameTimes.Click += (_, _) => OpenFrameComparison(win);
        var versionGrid = new UniformGrid { Columns = 3, Margin = new Thickness(0, 0, 0, 8) };
        versionGrid.Children.Add(installed); versionGrid.Children.Add(pinned); versionGrid.Children.Add(available);
        win.Content = DialogLayout([Txt("Read-only runner versions and display readiness. This does not install or launch anything."),
            runners, versionGrid, checkUpdates, meta, notes, Txt("Monitor and HDR readiness"),
            displays, hdr, refreshDisplay, displayStatus, Txt("Local session summaries"), tracking, history, clear, status, frameTimes],
            new Button { Content = "Close", IsCancel = true });
        UpdateChoice();
        win.ShowDialog();
    }
}
