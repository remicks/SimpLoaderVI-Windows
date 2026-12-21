// SPDX-License-Identifier: GPL-3.0-only
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;
using System.Windows.Threading;
using SimpLoaderVI.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;
using Microsoft.Win32;

namespace SimpLoaderVI;

public partial class MainWindow : Window
{
    private readonly ConfigService _configService = new();
    private readonly RunnerService _runners = new();
    private readonly LaunchService _launcher = new();
    private readonly LauncherUpdateService _launcherUpdates = new();
    private readonly PortStatusService _portStatus = new();
    private readonly AppConfig _config;
    private readonly List<RunnerProfile> _profiles;
    private readonly List<RunnerProfile> _launchProfiles;   // _profiles without the Nvidia page runner
    private bool _portLoadedOnce;
    private string? _latestReleaseUrl;
    private LauncherUpdateResult? _latestUpdate;   // the newer release, when one was found

    private Process? _runningProcess;
    private Task<bool>? _gitAvailability;
    private bool _reportedMissingGit;

    // Non-null from the moment Launch is clicked  until the game has exited or was stopped.
    private CancellationTokenSource? _launchCts;
    private RunnerProfile? _launchProfile;

    public MainWindow()
    {
        InitializeComponent();
        _runners.ConfirmBuiltExe = ConfirmBuiltExeAsync;
        InitializeOperations();

        // 1600x900 by default, but never larger than the usable area of a smaller screen.
        Width = Math.Min(1360, SystemParameters.WorkArea.Width);
        Height = Math.Min(860, SystemParameters.WorkArea.Height);
        BuildNvOtherSettings();
        BuildReVIctorySettings();

        // The version always comes from the assembly (csproj / release tag), never from hard-coded text.
        var version = LauncherUpdateService.CurrentVersionString;
        Title = ProductInfo.Name;
        TitleBarText.Text = Title;
        SidebarVersionText.Text = $"v{version}";
        if (ProductInfo.EditionLabel(version) is { } edition)
        {
            AboutEditionText.Text = edition;
            AboutEditionText.Visibility = Visibility.Visible;
        }
        LauncherUpdateStatusText.Text = Localizer.T("Ready to check for app updates.");

        _config = _configService.Load();
        RefreshLauncherVersionDetails();
        _configService.PreservePreV3Config();
        if (ProductInfo.EditionLabel(version) != null) _configService.ApplyKushEditionOnce(_config);
        _configService.SaveCompleted += error => Dispatcher.BeginInvoke(() =>
        {
            PersistenceWarning.Visibility = error == null ? Visibility.Collapsed : Visibility.Visible;
            PersistenceWarningText.Text = error == null ? "" : Localizer.T("Settings could not be saved. Your edits are still open; try saving again.") + " " + error;
            PersistenceFixButton.Visibility = error != null && _configService.BlockingAttributes() != 0 ? Visibility.Visible : Visibility.Collapsed;
            if (error != null) Log("[!!] Settings not saved: " + error);
        });
        ThemeService.Apply(_config);
        ApplyBackupRetention();
        InitializeLocalLoaders();
        InitializeShell();
        InitializeGamepad();
        _profiles = RunnerRegistry.ManagedProfiles(_config, ConfigService.LoadProfiles(), message => Log("[!] " + message));
        _launchStore = LaunchOptionsStore.Load();   // never throws; an unreadable file is set aside
        if (_launchStore.LoadProblem != null) Log("[!] " + _launchStore.LoadProblem);
        if (_configService.LoadProblem != null) Log("[!] " + _configService.LoadProblem);

        // Darner has its own page (Launch > Darner), not a card.
        _launchProfiles = _profiles.Where(p => !IsNvidiaProfile(p)).ToList();
        RunnerBox.ItemsSource = RunnerRegistry.LibraryProfiles(_launchProfiles, _config.LocalLoaders);
        FillTrayLaunchBox();      // the runners are loaded now
        UpdateTrayLaunchItem();
        RunnerService.CustomRunnersRoot = _config.CustomRunnersDir;
        RunnerService.CustomCacheRoot = _config.CustomCacheDir;
        ApplyRegistryDataProtection();
        // Older versions accepted any folder. Keep using a saved choice (deletion is ownership-checked regardless),
        // but say so when it would no longer be accepted.
        if (!string.IsNullOrWhiteSpace(_config.CustomRunnersDir) && SafeStorage.ProblemWithCustomFolder(_config.CustomRunnersDir) is { } runnersProblem)
            Log("[!] Custom runners folder " + _config.CustomRunnersDir + ": " + runnersProblem + " Choose a dedicated folder in Settings > Storage.");
        if (!string.IsNullOrWhiteSpace(_config.CustomCacheDir) && SafeStorage.ProblemWithCustomFolder(_config.CustomCacheDir) is { } cacheProblem)
            Log("[!] Custom cache folder " + _config.CustomCacheDir + ": " + cacheProblem + " Choose a dedicated folder in Settings > Storage.");

        // A runner that no longer exists (XCL and CGBJ were removed: their repositories are gone) falls back to the default one.
        RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(p => p.Id == _config.SelectedRunnerId)
            ?? _launchProfiles.FirstOrDefault(p => !p.IsCustom) ?? _launchProfiles.FirstOrDefault();   // Darner (the default) has its own page
        GameFolderBox.Text = _config.GameFolder;
        GameExeBox.Text = _config.GameExe;
        AutoUpdateToggle.IsChecked = _config.AutoUpdate;

        // Launcher language (English / Russian / Spanish / French / Turkish / Polish / Portuguese / Simplified Chinese / Italian).
        _languageInit = true;
        LanguageBox.SelectedIndex = _config.Language == Localizer.Russian ? 1 : _config.Language == Localizer.Spanish ? 2 : _config.Language == Localizer.French ? 3 : _config.Language == Localizer.Turkish ? 4 : _config.Language == Localizer.Polish ? 5 : _config.Language == Localizer.Portuguese ? 6 : _config.Language == Localizer.SimplifiedChinese ? 7 : _config.Language == Localizer.Italian ? 8 : 0;
        _languageInit = false;
        Localizer.SetLanguage(_config.Language);
        UseRecommendedToggle.IsChecked = _config.UseRecommended;
        ReviewBeforeBuildToggle.IsChecked = _config.ReviewBeforeBuild;
        ApplyReviewBeforeBuild();
        UpdateMissingPathsBanner();
        UpdateConsoleState();
        UpdateGpuState();
        UpdateCustomDirBoxes();
        EnsureLogTimer();


        Loaded += (_, _) => { RefreshRunnerLibrary(); ShowRunnerLibrarySelection(); LoadReleaseNotes(); RefreshGameLibrary(); UpdateOneClickState(); Localizer.ApplyAll(); };   // the launcher opens on Home
        Loaded += (_, _) => { InitializeEditors(); InitializePageMemory(); };
        Loaded += (_, _) => OfferRestoreAfterInterruptedUpdate();

        UpdateRunnerLegendAndButtons(Selected);

        // Attached after the initial selection so it does not fire during setup.
        RunnerBox.SelectionChanged += async (_, _) =>
        {
            if (!AcceptRunnerLibrarySelection()) return;
            ShowRunnerLibrarySelection();
            ScrollToRunnerEditor();
            if (Selected is { } profile)
            {
                _config.SelectedRunnerId = profile.Id;
                _configService.SaveInBackground(_config);
            }
            UpdateConsoleState();
            UpdateGpuState();
            UpdateRunnerLegendAndButtons(Selected);
            await RefreshVersionAsync();
        };
        Closing += (_, _) => FlushLaunchOptionsSave();   // a launch-options edit made just before closing is saved
        Closed += (_, _) => _readinessCts?.Cancel();
        Closed += (_, _) => StopSaveGarageOnExit();       // the Save Garage this app started ends with it
        StateChanged += (_, _) =>
        {
            var isMax = WindowState == WindowState.Maximized;
            RootGrid.Margin = isMax ? new Thickness(7) : new Thickness(0);
            MaxRestoreIcon.Data = Geometry.Parse(isMax ? "M0,2 H7 V9 H0 Z M2,2 V0 H9 V7 H7" : "M0,0 H9 V9 H0 Z");
        };
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void Maximize_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private RunnerProfile? Selected => (_activeRunnerPageKey != null ? ActiveRunnerPage?.Profile : RunnerBox.SelectedItem as RunnerProfile ?? _librarySelection) is { IsLocalLoader: false } profile ? profile : null;

    // Queue both logs so runner output can be received independently of UI rendering.
    private readonly ConcurrentQueue<string> _logQueue = new();
    private readonly ConcurrentQueue<string> _nvidiaLogQueue = new();
    private DispatcherTimer? _logTimer;

    private void Log(string msg) => EnqueueLog(_logQueue, msg);

    // A runner that prints without pause must not fill memory faster than the log shows it: past this many waiting
    // lines the oldest are dropped, and the log says how many.
    private const int MaxQueuedLogLines = 20_000;
    // Lines alone allowed 20,000 lines of up to 8,192 characters (about 330 MB) per queue; the text is bounded too.
    private const long MaxQueuedLogChars = 4_000_000;
    private readonly System.Runtime.CompilerServices.ConditionalWeakTable<ConcurrentQueue<string>, System.Runtime.CompilerServices.StrongBox<long>> _queuedLogChars = new();
    private System.Runtime.CompilerServices.StrongBox<long> QueuedChars(ConcurrentQueue<string> queue) => _queuedLogChars.GetValue(queue, _ => new(0));
    private int _droppedLogLines;

    private OperationProgress? _pendingProgress;
    private DateTime _progressAt;
    private DateTime _progressRenderedAt;

    private void EnqueueLog(ConcurrentQueue<string> queue, string msg)
    {
        if (OperationProgress.Parse(msg) is { } phase) Interlocked.Exchange(ref _pendingProgress, phase);
        if (msg.Length > LogRelay.MaxChunkChars) msg = "[..] " + msg[^LogRelay.MaxChunkChars..];
        queue.Enqueue(msg);
        var chars = QueuedChars(queue);
        Interlocked.Add(ref chars.Value, msg.Length);
        while ((queue.Count > MaxQueuedLogLines || Interlocked.Read(ref chars.Value) > MaxQueuedLogChars) && queue.TryDequeue(out var dropped))
        {
            Interlocked.Add(ref chars.Value, -dropped.Length);
            Interlocked.Increment(ref _droppedLogLines);
        }
    }

    private void EnsureLogTimer()
    {
        if (_logTimer != null) return;
        _logTimer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(50) };
        _logTimer.Tick += (_, _) =>
        {
            var dropped = Interlocked.Exchange(ref _droppedLogLines, 0);
            if (dropped > 0) LogBox.AppendLines(new[] { $"[..] {dropped} lines were skipped (output was faster than the log)." });
            if (DateTime.UtcNow - _progressRenderedAt >= TimeSpan.FromMilliseconds(150) && Interlocked.Exchange(ref _pendingProgress, null) is { } phase)
            {
                _progressAt = _progressRenderedAt = DateTime.UtcNow;
                OperationPhase.Text = phase.Phase + ": " + phase.Detail;
                if (_mainBusy || _launchCts != null)
                {
                    Progress.IsIndeterminate = phase.Percent == null;
                    Progress.Value = phase.Percent ?? 0;
                    Progress.ToolTip = OperationPhase.Text;
                }
            }
            else if (DateTime.UtcNow - _progressAt > TimeSpan.FromSeconds(5))
            {
                OperationPhase.Text = "";
                Progress.IsIndeterminate = _mainBusy || _launchCts != null;
                Progress.Value = 0;
            }
            FlushLog(_logQueue, LogBox);
            FlushLog(_nvidiaLogQueue, NvidiaLogBox);
            FlushLog(_reviLogQueue, ReVIctoryLogBox);
        };
        _logTimer.Start();
        Closed += (_, _) => _logTimer!.Stop();
    }

    private void FlushLog(ConcurrentQueue<string> queue, AnsiLogBox log)
    {
        if (queue.IsEmpty) return;
        var lines = new List<string>();
        var queuedChars = QueuedChars(queue);
        while (lines.Count < 80 && queue.TryDequeue(out var line))
        {
            Interlocked.Add(ref queuedChars.Value, -line.Length);
            lines.Add(line);
        }
        log.AppendLines(lines);
    }

    private int _refreshCounter;

    /// <summary>Shows the runner status in a theme colour: MutedBrush, SuccessBrush, WarningBrush or DangerBrush.</summary>
    private void SetStatus(string text, string brushKey)
    {
        StatusText.Text = text;
        StatusText.SetResourceReference(System.Windows.Controls.TextBlock.ForegroundProperty, brushKey);
    }

    /// <summary>The game paths a runner needs to start the game that are not set (or no longer exist).</summary>
    public static List<string> MissingGamePaths(string? folder, string? exe)
    {
        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) missing.Add("game folder");
        if (string.IsNullOrWhiteSpace(exe) || !File.Exists(exe)) missing.Add("game exe");
        return missing;
    }

    /// <summary>
    /// Before a runner install: when the game folder or game exe is not set, says the runner cannot start the game
    /// without them and offers to choose the folder now. True to go on with the install (paths set, chosen now, or
    /// Install anyway); false when cancelled. Installs never need the game itself, so this never blocks for good.
    /// </summary>
    private bool ConfirmGamePathsBeforeInstall(string runner)
    {
        if (MissingGamePaths(_config.GameFolder, _config.GameExe).Count == 0) return true;
        var go = false;
        var win = NewDialog("Game not chosen yet", 520, 300);
        var text = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 13, Margin = new Thickness(0, 0, 0, 8),
            Text = string.Format(Localizer.T("{0} can be installed now, but it cannot start the game until the game folder and game exe are chosen."), runner) };
        var hint = new TextBlock { TextWrapping = TextWrapping.Wrap, Text = Localizer.T("Choose the game folder now and the game exe in it is found for you. You can also do this later in Settings.") };
        hint.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
        var choose = new Button { Content = "Choose game folder", Style = (Style)FindResource("PrimaryActionButton"), Margin = new Thickness(0, 0, 8, 0) };
        var anyway = new Button { Content = "Install anyway", Style = (Style)FindResource("SecondaryButton"), Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), IsCancel = true };
        choose.Click += (s, e) => { win.Hide(); ChooseGameFolder_Click(s, e); go = MissingGamePaths(_config.GameFolder, _config.GameExe).Count == 0; win.Close(); };
        anyway.Click += (_, _) => { go = true; win.Close(); };
        win.Content = DialogLayout([text, hint], choose, anyway, cancel);
        win.ShowDialog();
        return go;
    }

    private void UpdateMissingPathsBanner()
    {
        if (MissingPathsBanner == null) return;
        var missing = string.IsNullOrWhiteSpace(_config.GameFolder) || string.IsNullOrWhiteSpace(_config.GameExe);
        MissingPathsBanner.Visibility = missing ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>"amd", "nvidia", or "off": the graphics card whose recommended settings are used for the selected runner.</summary>

    private string SelectedGpu => Selected == null ? "amd" :
        _config.RunnerGpu.TryGetValue(Selected.Id, out var g) && (g == "amd" || g == "nvidia" || g == "off") ? g
        : "off"; // every runner starts with the GPU setting off; the user picks AMD or Nvidia

    private bool _syncingRunnerBoxes;   // set while the boxes are filled from the settings, so that is not saved back

    private static void SelectByTag(System.Windows.Controls.ComboBox box, string tag) =>
        box.SelectedItem = box.Items.OfType<System.Windows.Controls.ComboBoxItem>().FirstOrDefault(i => (string?)i.Tag == tag);

    private bool RunnerInstalled(RunnerProfile p) => _runners.IsInstalled(p);

    private void UpdateGpuState()
    {
        if (GpuBox == null) return;
        _syncingRunnerBoxes = true;
        GpuBox.IsEnabled = Selected != null;
        SelectByTag(GpuBox, SelectedGpu);
        _syncingRunnerBoxes = false;
        GpuBox.ToolTip = "Your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are not used.";
        UpdateRecommendedText();
    }

    private void GpuBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (_syncingRunnerBoxes || Selected == null || (GpuBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Tag is not string tag || tag == "na") return;
        _config.RunnerGpu[Selected.Id] = tag;
        _configService.SaveInBackground(_config);
        UpdateGpuState();
    }

    private void UseRecommended_Changed(object sender, RoutedEventArgs e)
    {
        if (UseRecommendedToggle == null) return;
        _config.UseRecommended = UseRecommendedToggle.IsChecked == true;
        _configService.SaveInBackground(_config);
    }

    /// <summary>Settings > Recommended Settings: what the selected runner's project recommends, and what each setting does.</summary>
    private void UpdateRecommendedText()
    {
        if (RecommendedTitleText == null || RecommendedBodyText == null) return;
        if (Selected is not { } profile)
        {
            RecommendedTitleText.Text = "";
            RecommendedBodyText.Text = "";
            return;
        }

        var gpu = SelectedGpu;
        var gpuLabel = gpu switch { "nvidia" => "Nvidia", "off" => "Off", _ => "AMD" };
        RecommendedTitleText.Text = $"{profile.Name} — {gpuLabel}";
        if (string.Equals(profile.Id, "nvidia", StringComparison.OrdinalIgnoreCase))
        {
            RecommendedBodyText.Text = "Recommended settings are disabled for Darner (the runner manages its own settings).";
            return;
        }
        if (gpu == "off")
        {
            RecommendedBodyText.Text = "GPU is set to Off — recommended settings are disabled.";
            return;
        }
        var preset = profile.PresetFor(gpu);
        if (preset == null)
        {
            RecommendedBodyText.Text = "This runner has no recommended settings.";
            return;
        }

        var sb = new System.Text.StringBuilder();
        sb.AppendLine(preset.Summary);
        if (!string.IsNullOrWhiteSpace(preset.Args)) sb.AppendLine().AppendLine($"Arguments: {preset.Args}");
        if (preset.Env.Count == 0)
        {
            sb.AppendLine().Append("Environment variables: none.");
        }
        else
        {
            sb.AppendLine().AppendLine("Environment variables:");
            foreach (var e in preset.Env)
                sb.AppendLine($"  {e.Name} = {e.Value}").AppendLine($"      {e.Description}");
        }
        RecommendedBodyText.Text = sb.ToString().TrimEnd();
    }

    private static bool IsCustomId(string? id) => id?.StartsWith("custom", StringComparison.OrdinalIgnoreCase) == true;
    private string CustomUrl(string id) => _profiles.FirstOrDefault(p => p.Id == id)?.GitUrl ?? "";
    private void UpdateCustomDirBoxes()
    {
        if (CustomRunnersDirBox != null)
            CustomRunnersDirBox.Text = string.IsNullOrWhiteSpace(_config.CustomRunnersDir) ? Paths.Root : _config.CustomRunnersDir;
        if (CustomCacheDirBox != null)
            CustomCacheDirBox.Text = string.IsNullOrWhiteSpace(_config.CustomCacheDir) ? RunnerService.PipelineCacheDir : _config.CustomCacheDir;
    }

    /// <summary>
    /// True while anything may be reading or writing runner, cache or save storage: a build/update/install, a running
    /// game or local loader, a Darner or ReVIctory job, a save install/restore, or another cleanup.
    /// Storage locations must not change and nothing may be deleted meanwhile.
    /// </summary>
    private bool StorageWorkActive => (_operations.HasWork && !_operations.OwnsLease) ||
        _backupBusy || _mainBusy || _storageBusy || _launchCts != null || _autoSaveBusy ||
        _nvidiaBusy || _nvidiaRunning || _localLoaderProcess != null || _reviBusy || _reviRunning || _wsBusy || _modsImportBusy || _launcherUpdateBusy || _sgBusy;

    private bool _mainBusy;
    private bool _storageBusy;

    /// <summary>
    /// True while files are being written: a download, install, build, save install/restore or cleanup. Unlike
    /// <see cref="StorageWorkActive"/> a running game or loader does not count, since it only reads.
    /// </summary>
    private bool FileWorkActive => (_operations.HasWork && !_operations.OwnsLease) ||
        _backupBusy || _mainBusy || _storageBusy || _autoSaveBusy || _nvidiaBusy || _reviBusy || _wsBusy || _modsImportBusy || _launcherUpdateBusy || _sgBusy;

    /// <summary>Shows a message and returns true when another job is writing files, so the caller stops.</summary>
    private bool RefuseWhileFileWorkActive(string action)
    {
        if (!FileWorkActive) return false;
        LocBox.Show(action + " is not available while another download, install or save operation is running. Wait for it to finish.",
            "Busy", MessageBoxButton.OK, MessageBoxImage.Information);
        return true;
    }

    /// <summary>Shows a message and returns true when storage work is active, so the caller stops.</summary>
    private bool RefuseWhileStorageWorkActive(string action)
    {
        if (!StorageWorkActive) return false;
        LocBox.Show(action + " is not available while a game, loader, install, download or save operation is running. Stop or finish it first.",
            "Busy", MessageBoxButton.OK, MessageBoxImage.Information);
        return true;
    }

    /// <summary>Where a picker opens: the folder already chosen or, when that is gone, its nearest existing parent.
    /// Null (Windows decides) for an empty or relative path.</summary>
    public static string? PickerStart(string? path)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path.Trim())) return null;
            for (var dir = Path.GetFullPath(path.Trim()); !string.IsNullOrEmpty(dir); dir = Path.GetDirectoryName(dir))
                if (Directory.Exists(dir)) return dir;
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException or IOException or UnauthorizedAccessException) { }
        return null;
    }

    private static T StartIn<T>(T dialog, string? path) where T : Microsoft.Win32.CommonItemDialog
    {
        if (PickerStart(path) is { } start) dialog.InitialDirectory = start;
        return dialog;
    }

    /// <summary>Asks for a custom folder and returns it, or null when cancelled or not acceptable (the reason is shown).</summary>
    private string? PickCustomStorageFolder(string title)
    {
        var dlg = new OpenFolderDialog { Title = Localizer.T(title) };
        if (dlg.ShowDialog() != true) return null;
        if (SafeStorage.ProblemWithCustomFolder(dlg.FolderName) is { } problem)
        {
            LocBox.Show("That folder cannot be used: " + problem, "Choose a folder", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        return SafeStorage.Normalize(dlg.FolderName);
    }

    private void BrowseCustomRunnersDir_Click(object sender, RoutedEventArgs e)
    {
        if (RefuseWhileStorageWorkActive("Changing the runners folder")) return;
        if (PickCustomStorageFolder("Select Custom Runners Directory") is { } folder)
        {
            _config.CustomRunnersDir = folder;
            RunnerService.CustomRunnersRoot = folder;
            _configService.SaveInBackground(_config);
            UpdateCustomDirBoxes();
            RefreshStorage_Click(this, new RoutedEventArgs());
            _ = CheckAllRunnersHealthAsync();
            _ = RefreshVersionAsync();
        }
    }

    private void ResetCustomRunnersDir_Click(object sender, RoutedEventArgs e)
    {
        if (RefuseWhileStorageWorkActive("Changing the runners folder")) return;
        _config.CustomRunnersDir = "";
        RunnerService.CustomRunnersRoot = "";
        _configService.SaveInBackground(_config);
        UpdateCustomDirBoxes();
        RefreshStorage_Click(this, new RoutedEventArgs());
        _ = CheckAllRunnersHealthAsync();
        _ = RefreshVersionAsync();
    }

    private void BrowseCustomCacheDir_Click(object sender, RoutedEventArgs e)
    {
        if (RefuseWhileStorageWorkActive("Changing the cache folder")) return;
        if (PickCustomStorageFolder("Select Custom Pipeline / Shader Cache Directory") is { } folder)
        {
            _config.CustomCacheDir = folder;
            RunnerService.CustomCacheRoot = folder;
            _configService.SaveInBackground(_config);
            UpdateCustomDirBoxes();
            RefreshStorage_Click(this, new RoutedEventArgs());
            LocBox.Show("The cache will be kept in its own folder inside the one you chose:\n\n" + RunnerService.PipelineCacheDir +
                "\n\nClearing the cache only ever removes that folder.", "Cache folder", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void ResetCustomCacheDir_Click(object sender, RoutedEventArgs e)
    {
        if (RefuseWhileStorageWorkActive("Changing the cache folder")) return;
        _config.CustomCacheDir = "";
        RunnerService.CustomCacheRoot = "";
        _configService.SaveInBackground(_config);
        UpdateCustomDirBoxes();
        RefreshStorage_Click(this, new RoutedEventArgs());
    }

    /// <summary>
    /// What Cool Start removes: SimpLoaderVI's own folder, the runner source folders, and the shader/pipeline caches.
    /// Each entry is a folder and the container it must sit strictly inside. Game homes (darner, victory, xcl) only
    /// lose their cache folder: saves, mods and logs are kept.
    /// </summary>
    private static List<(string Target, string Container)> CoolStartTargets()
    {
        var localAppData = SimpLoaderVI.Services.Paths.LocalData;
        var list = new List<(string, string)>
        {
            (Paths.Root, localAppData),
            (RunnerService.SourcesRoot, RunnerService.EffectiveRunnersRoot),
            (RunnerService.PipelineCacheDir, RunnerService.PipelineCacheContainer)
        };
        foreach (var home in SafeStorage.GameHomes) list.Add((Path.Combine(home, "cache"), home));
        return list
            .Select(t => (SafeStorage.Normalize(t.Item1), SafeStorage.Normalize(t.Item2)))
            .DistinctBy(t => t.Item1, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private void CoolStart_Click(object sender, RoutedEventArgs e) => RunGuarded("Cool Start", CoolStartAsync);
    private async Task CoolStartAsync()
    {
        if (RefuseWhileStorageWorkActive("Cool Start")) return;
        var targets = CoolStartTargets().Where(t => Directory.Exists(t.Target)).ToList();
        // A folder inside another target goes with it, so list only the outermost ones.
        targets = targets.Where(t => !targets.Any(o => SafeStorage.IsStrictlyInside(t.Target, o.Target))).ToList();
        if (targets.Count == 0)
        {
            LocBox.Show("There is nothing to reset: no runner, cache or SimpLoaderVI folders were found.", "Cool Start", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var confirm = LocBox.Show(
            "Cool Start permanently deletes these folders:\n\n" + string.Join("\n", targets.Select(t => "  " + t.Target)) +
            "\n\nYour game saves and mods are kept. Your settings and local loaders are saved again afterwards.\n\nStart fresh?",
            "Cool Start (Clean Reset)",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);
        if (confirm != MessageBoxResult.Yes) return;
        if (RefuseWhileStorageWorkActive("Cool Start")) return;

        _storageBusy = true;
        var skipped = new List<string>();
        try
        {
            await Task.Run(() =>
            {
                foreach (var (target, container) in targets)
                {
                    if (SafeStorage.ProblemWithOwnedDelete(target, container) is { } problem)
                    {
                        lock (skipped) skipped.Add(target + " (" + problem + ")");
                        continue;
                    }
                    SafeStorage.DeleteOwnedDirectory(target, container);
                }
            });

            _config.InstalledVersions.Clear();
            _config.CustomRunnersDir = "";
            _config.CustomCacheDir = "";
            RunnerService.CustomRunnersRoot = "";
            RunnerService.CustomCacheRoot = "";
            _configService.SaveInBackground(_config);

            UpdateCustomDirBoxes();
            RefreshStorage_Click(this, new RoutedEventArgs());
            _ = CheckAllRunnersHealthAsync();
            _ = RefreshVersionAsync();
            LocBox.Show(skipped.Count == 0
                    ? "Cool Start complete. Runners, caches and SimpLoaderVI's local files were reset. Saves and mods were kept."
                    : "Cool Start finished, but these folders were left alone because they are not safe to delete:\n\n" + string.Join("\n", skipped),
                "Cool Start", MessageBoxButton.OK, skipped.Count == 0 ? MessageBoxImage.Information : MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            LocBox.Show("Cool Start failed: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _storageBusy = false;
        }
    }

    private string SelectedConsoleMode
    {
        get
        {
            if (Selected == null) return "x";
            if (_config.ConsoleMode.TryGetValue(Selected.Id, out var m) && (m == "x" || m == "s" || m == "off"))
                return m;
            // Every runner starts with the console setting off; a choice the user made (or an old Series S choice) is kept.
            if (_config.SeriesS.TryGetValue(Selected.Id, out var s) && s)
                return "s";
            return "off";
        }
    }

    private void UpdateConsoleState()
    {
        if (ConsoleBox == null) return;
        var supported = Selected is { SupportsConsole: true };
        _syncingRunnerBoxes = true;
        ConsoleBox.IsEnabled = supported;
        SelectByTag(ConsoleBox, supported ? SelectedConsoleMode : "na");
        _syncingRunnerBoxes = false;
        ConsoleBox.ToolTip = supported
            ? "The console this runner reports: Series X, Series S (faster), or Off."
            : "This runner has no console selection.";
    }

    private void ConsoleBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (_syncingRunnerBoxes || Selected is not { SupportsConsole: true } profile ||
            (ConsoleBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Tag is not string tag || tag == "na") return;
        _config.ConsoleMode[profile.Id] = tag;
        _configService.SaveInBackground(_config);
        UpdateConsoleState();
    }

    private void SetUpdateIndicator(bool available)
    {
        var v = available ? Visibility.Visible : Visibility.Collapsed;
        TitleUpdateText.Visibility = v;
        SettingsUpdateDot.Visibility = v;
    }

    // ---- Darner page ----------------------------------------------------------------------------

    private static bool IsNvidiaProfile(RunnerProfile p) => string.Equals(p.Id, "nvidia", StringComparison.OrdinalIgnoreCase);

    private const string NvidiaSite = "https://git.gtahub.st";
    private const string NvidiaRepo = "TrustNo1/Darner";

    private void NvidiaReleases_Click(object sender, RoutedEventArgs e) => OpenSite($"{NvidiaSite}/{NvidiaRepo}/releases");

    /// <summary>Release lists and link files: short answers, so a short time limit (downloads use <see cref="DownloadAsync"/>).</summary>

    // Downloads that are running; the title bar's "Cancel download" stops them all.
    private readonly HashSet<CancellationTokenSource> _downloads = new();

    /// <summary>
    /// Downloads a file for one of the pages (https only, size-limited, written under a temporary name first) and shows
    /// "Cancel download" while it runs. <paramref name="status"/> gets a short progress text.
    /// </summary>
    private async Task DownloadAsync(string url, string target, long maxBytes, Action<string>? status, string? sha256 = null)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(_operations.Token);
        _downloads.Add(cts);
        CancelDownloadButton.Visibility = Visibility.Visible;
        try
        {
            await DownloadService.DownloadToFileAsync(url, target, maxBytes,
                (done, total) => status?.Invoke(DownloadService.Describe(done, total)), sha256, cts.Token);
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            throw new OperationCanceledException(Localizer.T("The download was cancelled."));
        }
        finally
        {
            _downloads.Remove(cts);
            if (_downloads.Count == 0) CancelDownloadButton.Visibility = Visibility.Collapsed;
        }
    }

    private void CancelDownload_Click(object sender, RoutedEventArgs e)
    {
        foreach (var cts in _downloads.ToList()) cts.Cancel();
        _operations.CancelActive();
    }

    private string NvidiaExe => string.IsNullOrWhiteSpace(_config.NvidiaFolder) ? "" : Path.Combine(_config.NvidiaFolder, "darner.exe");

    private bool NvidiaInstalled => NvidiaExe != "" && File.Exists(NvidiaExe);

    private bool _nvidiaBusy;
    private bool _nvidiaRunning;
    private CancellationTokenSource? _nvidiaCts;
    private Action<string>? _nvidiaSend;

    private void UpdateNvidiaState()
    {
        RefreshInstalledNavigation();
        if (NvidiaStatusText == null) return;
        var installed = NvidiaInstalled;
        if (!_nvidiaBusy)
            NvidiaStatusText.Text = installed
                ? $"Installed: {NvidiaExe}" + (string.IsNullOrEmpty(_config.NvidiaTag) ? "" : $" (release {_config.NvidiaTag})")
                : "Not installed yet. Click Install.";
        NvidiaInstallButton.IsEnabled = !_nvidiaBusy && !_nvidiaRunning;
        NvidiaCheckButton.IsEnabled = !_nvidiaBusy && installed;
        NvidiaFramegenButton.IsEnabled = !_nvidiaBusy && !_nvidiaRunning && installed;
        NvidiaStopButton.IsEnabled = _nvidiaRunning;
    }

    private void NvidiaLog(string msg) => EnqueueLog(_nvidiaLogQueue, msg);

    /// <summary>Reads a JSON answer of the Darner releases API (on the release host).</summary>
    private static async Task<System.Text.Json.JsonElement> GetNvidiaApiAsync(string path)
    {
        using var doc = System.Text.Json.JsonDocument.Parse(await DownloadService.GetApiTextAsync($"{NvidiaSite}/api/v1/repos/{NvidiaRepo}/{path}"));
        return doc.RootElement.Clone();
    }

    /// <summary>Latest chooses only the host's stable entry, never a preview or a different source.</summary>
    private static async Task<RunnerBinaryOffer> GetLatestNvidiaAsync()
    {
        var release = await GetNvidiaApiAsync("releases/latest");
        var offer = RunnerBinaryOffer.Read(release, "darner.exe", allowUniqueAlternateDarner: true);
        return offer is { Preview: false } ? offer : throw new InvalidOperationException("No unambiguous stable Darner executable was reported. Choose a release explicitly under Other versions.");
    }

    /// <summary>
    /// Install old: every release with a darner.exe on the release host, newest first. (Fixed links to attachment hosts
    /// are not kept here: they expire.) If the release host cannot be read, the list is empty and the reason is in Warning.
    /// </summary>
    private static async Task<(List<RunnerBinaryOffer> Versions, string? Warning)> GetNvidiaLinksAsync()
    {
        var list = new List<RunnerBinaryOffer>();
        string? warning = null;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            var releases = await GetNvidiaApiAsync("releases?limit=50");
            if (releases.ValueKind == System.Text.Json.JsonValueKind.Array)
                foreach (var release in releases.EnumerateArray())
                {
                    var offer = RunnerBinaryOffer.Read(release, "darner.exe", allowUniqueAlternateDarner: true);
                    if (offer == null || !seen.Add(offer.Tag)) continue;
                    list.Add(offer);
                }
        }
        catch (Exception ex)
        {
            warning = ex.Message;
        }
        return (list, warning);
    }

    private void NvidiaInstall_Click(object sender, RoutedEventArgs e) => OpenMenu(NvidiaInstallMenu, NvidiaInstallButton);

    private void NvidiaGear_Click(object sender, RoutedEventArgs e) => OpenMenu(NvidiaGearMenu, NvidiaGearButton);

    /// <summary>Gear > Delete darner.exe in folder: removes the darner.exe of the folder chosen at Install.</summary>
    private void NvidiaDeleteExe_Click(object sender, RoutedEventArgs e)
    {
        NvidiaGearMenu.IsOpen = false;
        if (_nvidiaBusy || _nvidiaRunning)
        {
            LocBox.Show("Stop the game before deleting darner.exe.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var exe = NvidiaExe;
        if (exe == "" || !File.Exists(exe))
        {
            LocBox.Show("There is no darner.exe to delete yet. Install the runner first.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (LocBox.Show("Delete darner.exe from " + Path.GetDirectoryName(exe) + "?\n\nYour game files and Darner's settings stay. Install it again from the Install menu.",
                "Darner", MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK)
            return;
        try
        {
            File.Delete(exe);
            if (File.Exists(exe + ".part")) File.Delete(exe + ".part");
            _config.NvidiaTag = "";
            _configService.SaveInBackground(_config);
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not delete darner.exe: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        UpdateNvidiaState();
    }

    private async void NvidiaInstallLast_Click(object sender, RoutedEventArgs e)
    {
        NvidiaInstallMenu.IsOpen = false;
        if (!ConfirmGamePathsBeforeInstall("Darner")) return;
        await NvidiaInstallAsync(null);
    }

    private async void NvidiaInstallOld_Click(object sender, RoutedEventArgs e)
    {
        NvidiaInstallMenu.IsOpen = false;
        if (!ConfirmGamePathsBeforeInstall("Darner")) return;
        await ShowNvidiaOldReleasesAsync();
    }

    /// <summary>Downloads darner.exe into a folder the user picks. No tag = the newest release; else that release's file.</summary>
    /// <summary>Asks for the folder with the game's files and exe; null when cancelled.</summary>
    private string? PickDarnerFolder()
    {
        var dlg = new OpenFolderDialog
        {
            Title = Localizer.T("Choose the folder with your game files and exe"),
            InitialDirectory = Directory.Exists(_config.NvidiaFolder) ? _config.NvidiaFolder
                : Directory.Exists(_config.GameFolder) ? _config.GameFolder : ""
        };
        return dlg.ShowDialog(this) == true && !string.IsNullOrWhiteSpace(dlg.FolderName) ? dlg.FolderName : null;
    }

    /// <summary>Gear > Change folder: sets the folder darner.exe is kept in. Nothing is downloaded, moved or deleted.</summary>
    private void NvidiaChangeFolder_Click(object sender, RoutedEventArgs e)
    {
        if (_nvidiaBusy || _nvidiaRunning)
        {
            LocBox.Show("Wait until Darner has finished.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (PickDarnerFolder() is not { } folder) return;
        _config.NvidiaFolder = folder;
        _configService.SaveInBackground(_config);
        if (!File.Exists(NvidiaExe))
            LocBox.Show("No darner.exe is in that folder yet. Click Install to download it there.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
        UpdateNvidiaState();
    }

    private Task NvidiaInstallAsync(RunnerBinaryOffer? picked) => QueueOperationAsync("runner:darner", "Install Darner", () => _config.NvidiaFolder, async ct => {
        if (RefusePinned("darner")) return;
        ct.ThrowIfCancellationRequested();
        await NvidiaInstallAsyncCore(picked);
    });

    private async Task NvidiaInstallAsyncCore(RunnerBinaryOffer? picked)
    {
        if (_nvidiaBusy || _nvidiaRunning) return;
        if (RefuseWhileStorageWorkActive("Installing Darner")) return;
        _nvidiaBusy = true;
        UpdateNvidiaState();
        try
        {

            // Asked only the first time: later installs and updates reuse the folder darner.exe was saved in
            // (Gear > Change folder picks another one).
            string folder;
            if (!string.IsNullOrWhiteSpace(_config.NvidiaFolder) && Directory.Exists(_config.NvidiaFolder))
                folder = _config.NvidiaFolder;
            else
            {
                LocBox.Show(
                    "darner.exe must be downloaded into the folder where your game files and the game's exe are " +
                    "(the folder that contains game_scarlett_master.exe).\n\nNext, choose that folder.",
                    "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
                if (PickDarnerFolder() is not { } chosenFolder) return;
                folder = chosenFolder;
            }
            var target = Path.Combine(folder, "darner.exe");
            var part = target + ".part";
            _nvidiaBusy = true;
            UpdateNvidiaState();
            ShowActivity(1);
            NvidiaStatusText.Text = Localizer.T("Checking for updates...");
            try
            {
                var offer = picked ?? await GetLatestNvidiaAsync();
                var tag = offer.Tag;
                var exeUrl = offer.Url;
                var known = KnownDownloadSha(KnownDarner, tag);
                if (known != null && offer.Sha256 != null && !string.Equals(known, offer.Sha256, StringComparison.OrdinalIgnoreCase))
                    throw ChangedReleaseError("darner.exe", tag);
                var expected = known ?? offer.Sha256;
                var checksum = known != null ? "Previously accepted SHA-256; checked after download." :
                    offer.Sha256 != null ? "Published SHA-256; checked after download." : "No SHA-256 published. You will review the staged file's computed checksum before replacement.";
                if (!ConfirmBinaryOffer("Darner", offer, "NVIDIA runner", target, checksum) ||
                    !ConfirmTrust(TrustDarner, "Darner", $"{NvidiaSite}/{NvidiaRepo}") || RefusePinned("darner")) return;
                if (NvidiaInstalled && !await BackupSavesBeforeUpdateAsync(AutoSaveDarner, "Darner", NvidiaLog)) return;
                NvidiaLog($"Downloading {offer.Name} ({tag}) from {NvidiaSite}/{NvidiaRepo}/releases ...");
                try
                {
                    await DownloadPrebuiltAsync("darner", _config.NvidiaTag, exeUrl, target, 1L << 30, s => NvidiaStatusText.Text = Localizer.T("Downloading darner.exe...") + " " + s, expected,
                        staged => ConfirmUnverifiedDownloadAsync(KnownDarner, "darner.exe", exeUrl, tag, staged));
                }
                catch (InvalidDataException ex) when (expected != null && ex.Message.Contains("SHA-256", StringComparison.Ordinal)) { throw ChangedReleaseError("darner.exe", tag); }
                var sha = await RememberDownloadAsync(KnownDarner, tag, target);
                NvidiaLog($"SHA-256: {sha}" + (known != null ? " (the same file as the earlier download of this release)" : tag.Length > 0 ? " (remembered for this release)" : ""));

                _config.NvidiaFolder = folder;
                _config.NvidiaTag = tag;
                _configService.SaveInBackground(_config);
                NvidiaLog($"Downloaded: {target}" + (tag.Length > 0 ? $" (release {tag})" : ""));
                NotifyJobDone(string.Format(Localizer.T("Installing {0}"), "Darner"), true);
            }
            catch (DownloadDeclinedException ex)
            {
                // The user said No after seeing the host and SHA-256: nothing was replaced.
                NvidiaLog(ex.Message);
                NvidiaStatusText.Text = ex.Message;
                _operations.ReportResult(false, ex.Message);
            }
            catch (Exception ex)
            {
                try { if (File.Exists(part)) File.Delete(part); } catch { /* ignore */ }
                NvidiaLog("Install failed: " + ex.Message);
                NvidiaStatusText.Text = "Install failed: " + ex.Message;
                NotifyJobDone(string.Format(Localizer.T("Installing {0}"), "Darner"), false);
                throw;
            }
            finally
            {
                _nvidiaBusy = false;
                UpdateNvidiaState();
            }
        }
        finally { _nvidiaBusy = false; UpdateNvidiaState(); }
    }

    private async void NvidiaCheck_Click(object sender, RoutedEventArgs e)
    {
        DownloadService.RequestMetadataRefresh();
        _nvidiaBusy = true;
        UpdateNvidiaState();
        NvidiaStatusText.Text = "Checking for updates...";
        string message;
        try
        {
            var latest = (await GetLatestNvidiaAsync()).Tag;
            if (string.IsNullOrEmpty(_config.NvidiaTag)) message = $"Latest release: {latest}. The installed version is unknown: click Install to update.";
            else if (string.Equals(latest, _config.NvidiaTag, StringComparison.OrdinalIgnoreCase)) message = $"Up to date (release {latest}).";
            else if (!ReleaseVersions.IsUpdate(_config.NvidiaTag, latest)) message = string.Format(Localizer.T("Up to date: you have {0}, which is newer than the latest release {1}."), _config.NvidiaTag, latest);
            else message = $"An update is available ({_config.NvidiaTag} -> {latest}). Click Install to update.";
        }
        catch
        {
            message = "Could not check (offline?).";
        }
        _nvidiaBusy = false;
        UpdateNvidiaState();
        NvidiaStatusText.Text = message;
    }

    private async void NvidiaFramegen_Click(object sender, RoutedEventArgs e)
    {
        if (!NvidiaInstalled || _nvidiaRunning || _nvidiaBusy) return;
        if (RefuseWhileFileWorkActive("Starting Darner")) return;
        // "Preload shaders" is for this start only.
        var preload = NvPreloadCheck.IsChecked == true;
        if (!AcceptReviewedLaunch("darner", () => DarnerLaunchReview(preload), note => { NvidiaStatusText.Text = note; OneClickStatusText.Text = note; })) return;
        if (preload)
        {
            NvPreloadCheck.IsChecked = false;
            NvidiaLog("Preloading shaders first (VICTORY_PRELOAD=1): this can take a while.");
        }
        await RunDarnerAsync(null, preload ? new Dictionary<string, string?> { ["VICTORY_PRELOAD"] = "1" } : null);
    }

    /// <summary>
    /// Runs darner.exe in its folder, with its output in the Darner log and the input box connected. <paramref name="command"/>
    /// is one of Darner's own fixed commands (get-dlss, get-fsr) or null to play.
    /// </summary>
    private async Task RunDarnerAsync(string? command, IReadOnlyDictionary<string, string?>? environment)
    {
        if (!NvidiaInstalled || _nvidiaRunning || _nvidiaBusy) return;
        if (command == null && RefuseWhileStorageWorkActive("Starting Darner")) return;   // one game at a time
        var exe = NvidiaExe;
        var cts = new CancellationTokenSource();
        _nvidiaCts = cts;
        _nvidiaRunning = true;
        ShowActivity(1);
        UpdateNvidiaState();
        var mark = command == null ? BeginSession("darner", _config.NvidiaTag) : null;
        var outcome = RunnerSessionOutcome.StartFailed;
        var diagnosis = new LaunchDiagnosis("darner");
        NvidiaLog(command == null ? $"> {exe}" : $"> {exe} {command}");
        try
        {
            // Through the log relay, so exiting the launcher never breaks darner.exe's output pipe.
            var code = await LaunchService.RunRelayedAsync(
                exe, command ?? "", Path.GetDirectoryName(exe)!, LaunchService.DarnerLogPath, line => { diagnosis.Observe(line); NvidiaLog(line); },
                send => { _nvidiaSend = send; if (command == null) SetNowPlaying(cts, "Darner", AutoSaveDarner, FolderOf(exe)); },
                cts.Token,
                environment);
            outcome = ExitOutcome(code);
            NvidiaLog($"darner.exe: {diagnosis.Explain(code)}");
        }
        catch (OperationCanceledException)
        {
            outcome = RunnerSessionOutcome.Stopped;
            NvidiaLog("Stopped.");
        }
        catch (Exception ex)
        {
            NvidiaLog("ERROR: " + ex.Message);
        }
        finally
        {
            FinishSession(mark, outcome);
            ClearNowPlaying(cts);
            _nvidiaSend = null;
            _nvidiaCts = null;
            cts.Dispose();
            _nvidiaRunning = false;
            UpdateNvidiaState();
            LoadNvidiaSettings();   // the first run creates the settings file
        }
    }

    private void NvidiaStop_Click(object sender, RoutedEventArgs e) => _nvidiaCts?.Cancel();

    private void NvidiaInputBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != System.Windows.Input.Key.Enter) return;
        e.Handled = true;
        SendNvidiaInput();
    }

    private void NvidiaInputSend_Click(object sender, RoutedEventArgs e) => SendNvidiaInput();

    private void SendNvidiaInput()
    {
        var text = NvidiaInputBox.Text;
        NvidiaInputBox.Clear();
        NvidiaLog($"> {text}");
        if (_nvidiaSend != null) _nvidiaSend(text);
        else NvidiaLog("(darner.exe is not running, so nothing received this.)");
    }

    // ---- Darner: DLSS settings (the game's own settings file) -----------------------------------

    /// <summary>The Series S scene sizes and the DLSS mode of each: one choice (1080 = DLAA, 720 = Quality, ...).</summary>
    private static readonly (string Size, string Mode)[] NvSeriesSModes =
        { ("1080", "dlaa"), ("720", "quality"), ("626", "balanced"), ("540", "performance"), ("360", "ultraperformance") };

    private bool _nvLoading;
    private bool _nvDirty;

    /// <summary>
    /// The file the game's F1 menu saves to, found the way darner.exe finds it: DARNER_MENU_FILE (a full path), else
    /// darner-settings.txt in Darner's home folder.
    /// </summary>
    private static string NvSettingsPath() =>
        Environment.GetEnvironmentVariable("DARNER_MENU_FILE") is { Length: > 0 } file && Path.IsPathFullyQualified(file)
            ? file
            : Path.Combine(DarnerHome(), "darner-settings.txt");

    private string _nvFileStamp = "";
    private System.Windows.Threading.DispatcherTimer? _nvWatchTimer;

    /// <summary>Changes when the settings file is created or saved by the game (or by anything else).</summary>
    private static string NvSettingsStamp()
    {
        try
        {
            var path = NvSettingsPath();
            return File.Exists(path) ? path + "|" + File.GetLastWriteTimeUtc(path).Ticks : "";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return ""; }
    }

    /// <summary>While the Darner page is open, reloads the settings whenever the file appears or changes (unless edited here).
    /// The check stops when another page is opened and starts again with the Darner page.</summary>
    private void NvWatchSettingsFile()
    {
        if (_nvWatchTimer != null) { _nvWatchTimer.Start(); return; }
        _nvWatchTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        _nvWatchTimer.Tick += (_, _) =>
        {
            if (NvidiaNavButton.IsChecked != true) { _nvWatchTimer?.Stop(); return; }
            if (_nvLoading || _nvDirty) return;
            if (NvSettingsStamp() != _nvFileStamp) LoadNvidiaSettings();
        };
        _nvWatchTimer.Start();
        Closed += (_, _) => _nvWatchTimer?.Stop();
    }

    /// <summary>KEY=value lines of the file (the last one of a key wins); a missing file is empty.</summary>
    private static Dictionary<string, string> NvReadSettings()
    {
        var d = new Dictionary<string, string>(StringComparer.Ordinal);
        try
        {
            var path = NvSettingsPath();
            if (!File.Exists(path)) return d;
            foreach (var line in File.ReadAllLines(path))
            {
                var i = line.IndexOf('=');
                if (i <= 0) continue;
                var key = line[..i].Trim();
                if (key.StartsWith("DARNER_", StringComparison.Ordinal)) d[key] = line[(i + 1)..].Trim();
            }
        }
        catch { /* unreadable: the defaults are shown */ }
        return d;
    }

    private static string NvSelectedTag(System.Windows.Controls.ComboBox box) =>
        (box.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Tag as string ?? "";

    private static void NvSelectTag(System.Windows.Controls.ComboBox box, string tag, string fallback)
    {
        foreach (var o in box.Items)
            if (o is System.Windows.Controls.ComboBoxItem it && string.Equals(it.Tag as string, tag, StringComparison.Ordinal))
            {
                box.SelectedItem = it;
                return;
            }
        if (tag != fallback) NvSelectTag(box, fallback, fallback);
    }

    private static string NvSizeForMode(string mode) =>
        NvSeriesSModes.FirstOrDefault(m => m.Mode == mode).Size ?? "720";

    /// <summary>Shows what the settings file holds (the game's own defaults for what it does not hold).</summary>
    private void LoadNvidiaSettings()
    {
        if (NvDlssBox == null) return;
        NvWatchSettingsFile();
        _nvFileStamp = NvSettingsStamp();
        // The file is created by the game's first run: without it the settings stay locked.
        var exists = File.Exists(NvSettingsPath());
        NvSettingsBody.IsEnabled = exists;
        NvSettingsLockText.Visibility = exists ? Visibility.Collapsed : Visibility.Visible;
        if (!exists) { NvSettingsStatus.Text = ""; return; }
        if (_nvDirty) return;
        var d = NvReadSettings();
        string Get(string key, string def) => d.TryGetValue(key, out var v) ? v : def;

        _nvLoading = true;
        try
        {
            var dlss = Get("DARNER_MENU_DLSS", "quality");
            NvSelectTag(NvDlssBox, dlss, "quality");
            NvSelectTag(NvXInputBox, dlss, "quality");   // Series X input is the DLSS mode
            NvSelectTag(NvSResBox, dlss, "quality");     // Series S input is the DLSS mode too
            var fg = Get("DARNER_MENU_FRAMEGEN", "0");
            NvSelectTag(NvFramegenBox, fg == "1" ? "2" : fg, "0");   // "1" is from an older file: 2x
            NvSelectTag(NvFgTypeBox, Get("DARNER_MENU_FG_TYPE", "auto"), "auto");
            NvSelectTag(NvFpsBox, Get("DARNER_MENU_FPS", "1000"), "1000");
            NvSelectTag(NvReflexBox, Get("DARNER_REFLEX", ""), "");
            NvSelectTag(NvConsoleBox, Get("DARNER_MENU_CONSOLE", "series-x"), "series-x");
            NvSelectTag(NvXResBox, Get("DARNER_MENU_RES", "1440"), "1440");
            NvSelectTag(NvAspectBox, Get("DARNER_ASPECT", ""), "");
            NvSelectTag(NvSOutBox, Get("DARNER_MENU_S_OUT", ""), "");
            NvSelectTag(NvModelBox, Get("DARNER_DLSS_PRESET", ""), "");
            NvSelectTag(NvTexQualityBox, Get("DARNER_TEXTURE_QUALITY", "full"), "full");
            NvMfgCheck.IsChecked = Get("DARNER_MFG_UNLOCKER", "") == "1";
            NvFpsLineCheck.IsChecked = Get("DARNER_FPS_LINE", "1") != "0";
            NvPanelCheck.IsChecked = Get("DARNER_PANEL", "0") == "1";
            NvFullscreenCheck.IsChecked = Get("DARNER_FULLSCREEN", "") == "1";
            NvMouseCheck.IsChecked = Get("DARNER_MOUSE_CAPTURE", "") == "1";
            NvMnkCheck.IsChecked = Get("DARNER_MNK", "") == "1";
            LoadNvOther(d);
            NvUpdatePictureRows();
            UpdateUpscaleInfo();
        }
        finally { _nvLoading = false; }
        NvSettingsStatus.Text = "Loaded from " + NvSettingsPath();
        EditorCheckpoint("darner");
    }

    private void NvSettingsExpander_Expanded(object sender, RoutedEventArgs e) => LoadNvidiaSettings();

    /// <summary>The default mouse and keyboard keys (bindings.ini); the game's F1 > KEY BINDINGS changes them.</summary>
    private void NvKeybinds_Click(object sender, RoutedEventArgs e)
    {
        new KeybindsWindow(Path.GetDirectoryName(NvSettingsPath()) ?? "") { Owner = this }.ShowDialog();
    }

    // ---- Darner: "Other settings" (the rest of the game's F1 menu) ---------------------------------

    private readonly Dictionary<string, FrameworkElement> _nvOtherControls = new();

    /// <summary>Builds the controls of every F1 menu setting that has no control of its own above.</summary>
    private void BuildNvOtherSettings()
    {
        // Each group: its title, then its dropdowns and text fields, then its on/off switches in rows of their own,
        // so switches never sit beside a labelled field at a different height. Groups are split by a line.
        var first = true;
        foreach (var group in NvOtherSettings.All.GroupBy(d => d.Group))
        {
            if (!first) NvOtherPanel.Children.Add(new System.Windows.Controls.Border { Style = (Style)FindResource("SettingDivider") });
            first = false;
            NvOtherPanel.Children.Add(new System.Windows.Controls.TextBlock { Text = group.Key, Style = (Style)FindResource("SettingGroupTitle") });
            var fields = new System.Windows.Controls.WrapPanel();
            var switches = new System.Windows.Controls.WrapPanel();
            foreach (var def in group) (NvIsSwitch(def) ? switches : fields).Children.Add(BuildNvOtherRow(def));
            if (fields.Children.Count > 0) NvOtherPanel.Children.Add(fields);
            if (switches.Children.Count > 0) NvOtherPanel.Children.Add(switches);
        }
    }

    private static bool NvIsSwitch(NvOtherSetting def) =>
        !def.IsText && def.Values.Length == 2 &&
        def.Values.Any(v => v.Label == "On") && def.Values.Any(v => v.Label == "Off");

    private FrameworkElement BuildNvOtherRow(NvOtherSetting def)
    {
        if (NvIsSwitch(def))
        {
            var box = new System.Windows.Controls.CheckBox
            {
                Content = def.Label,
                ToolTip = def.Hint,
                Style = (Style)FindResource("SettingSwitchCell")
            };
            box.Checked += NvSetting_Changed;
            box.Unchecked += NvSetting_Changed;
            _nvOtherControls[def.Key] = box;
            return box;
        }

        var panel = new System.Windows.Controls.StackPanel { Style = (Style)FindResource("SettingCell") };
        panel.Children.Add(new System.Windows.Controls.TextBlock
        {
            Text = def.Label.ToUpperInvariant(),
            Style = (Style)FindResource("SettingLabel"),
            ToolTip = def.Hint
        });

        if (def.IsText)
        {
            // Same height, padding and font as the dropdowns beside it; the gap under it matches theirs too.
            var text = new System.Windows.Controls.TextBox
            {
                ToolTip = def.Hint,
                Style = (Style)FindResource("ModernTextBox"),
                Margin = new Thickness(0, 6, 0, 14)
            };
            text.TextChanged += (_, _) => { if (!_nvLoading && IsLoaded) _nvDirty = true; };
            _nvOtherControls[def.Key] = text;
            panel.Children.Add(text);
            return panel;
        }

        var combo = new System.Windows.Controls.ComboBox { ToolTip = def.Hint, Style = (Style)FindResource("ModernComboBox") };
        foreach (var (value, label) in def.Values)
            combo.Items.Add(new System.Windows.Controls.ComboBoxItem { Tag = value, Content = label });
        combo.SelectedIndex = 0;
        combo.SelectionChanged += NvSetting_Changed;
        _nvOtherControls[def.Key] = combo;
        panel.Children.Add(combo);
        return panel;
    }

    /// <summary>Shows what the settings file holds for the other settings (the game's own default for what it does not hold).</summary>
    private void LoadNvOther(Dictionary<string, string> file)
    {
        foreach (var def in NvOtherSettings.All)
        {
            if (!_nvOtherControls.TryGetValue(def.Key, out var control)) continue;
            var value = file.TryGetValue(def.Key, out var v) ? v : def.Default;
            // The game's own reading: water light is on unless "0"; an empty shadow lift is 0.
            if (def.Key == "DARNER_WATER_LIGHT" && value != "0") value = "";
            if (def.Key == "DARNER_SHADOW_LIFT" && value == "") value = "0";

            switch (control)
            {
                case System.Windows.Controls.CheckBox box:
                    box.IsChecked = value == def.Values.First(x => x.Label == "On").Value;
                    break;
                case System.Windows.Controls.TextBox text:
                    text.Text = value;
                    break;
                case System.Windows.Controls.ComboBox combo:
                    NvSelectTag(combo, value, def.Default);
                    break;
            }
        }
    }

    /// <summary>The key / value / game-default triples of the other settings, for the settings file.</summary>
    private IEnumerable<(string Key, string Value, string Default)> NvOtherWanted()
    {
        foreach (var def in NvOtherSettings.All)
        {
            if (!_nvOtherControls.TryGetValue(def.Key, out var control)) continue;
            string value = control switch
            {
                System.Windows.Controls.CheckBox box =>
                    def.Values.First(x => x.Label == (box.IsChecked == true ? "On" : "Off")).Value,
                System.Windows.Controls.TextBox text =>
                    text.Text.Replace("\r", "").Replace("\n", "").Trim(),
                System.Windows.Controls.ComboBox combo => NvSelectedTag(combo),
                _ => def.Default
            };
            yield return (def.Key, value, def.Default);
        }
    }

    private void NvUpdatePictureRows()
    {
        var s = NvSelectedTag(NvConsoleBox) == "series-s";
        NvSResRow.Visibility = s ? Visibility.Visible : Visibility.Collapsed;
        NvSOutRow.Visibility = s ? Visibility.Visible : Visibility.Collapsed;
        NvXInputRow.Visibility = s ? Visibility.Collapsed : Visibility.Visible;
        NvXResRow.Visibility = s ? Visibility.Collapsed : Visibility.Visible;
        NvAspectRow.Visibility = s ? Visibility.Collapsed : Visibility.Visible;
    }

    private void NvSetting_Changed(object sender, RoutedEventArgs e)
    {
        UpdateUpscaleInfo();
        if (!_nvLoading && IsLoaded) _nvDirty = true;
    }

    /// <summary>The DLSS mode, the Series X input and the Series S input are one setting: each one sets the others.</summary>
    private void NvDlss_Changed(object sender, RoutedEventArgs e) => NvSetDlssMode(NvDlssBox);

    private void NvXInput_Changed(object sender, RoutedEventArgs e) => NvSetDlssMode(NvXInputBox);

    private void NvSRes_Changed(object sender, RoutedEventArgs e) => NvSetDlssMode(NvSResBox);

    private void NvSetDlssMode(System.Windows.Controls.ComboBox source)
    {
        if (_nvLoading || !IsLoaded) { UpdateUpscaleInfo(); return; }   // (also skips the events of InitializeComponent)
        _nvDirty = true;
        var mode = NvSelectedTag(source);
        _nvLoading = true;
        try
        {
            foreach (var box in new[] { NvDlssBox, NvXInputBox, NvSResBox })
                if (box != source) NvSelectTag(box, mode, "quality");
        }
        finally { _nvLoading = false; }
        UpdateUpscaleInfo();
    }

    private void NvConsole_Changed(object sender, RoutedEventArgs e)
    {
        UpdateUpscaleInfo();
        if (_nvLoading || !IsLoaded) return;   // (also skips the events of InitializeComponent)
        _nvDirty = true;
        NvUpdatePictureRows();
    }

    /// <summary>Writes the settings above into darner-settings.txt; every other line of the file stays as it is.</summary>
    private void NvSaveSettings_Click(object sender, RoutedEventArgs e) => NvSaveSettings();

    /// <summary>Writes the Darner settings shown on the page; false (with the reason in the status line) when it could not.</summary>
    private bool NvSaveSettings()
    {
        try
        {
            var dlss = NvSelectedTag(NvDlssBox);
            var series = NvSelectedTag(NvConsoleBox);
            // (key, value, the value the game assumes when the key is missing: then a missing key stays missing)
            var wanted = new List<(string Key, string Value, string Default)>
            {
                ("DARNER_MENU_DLSS", dlss, "quality"),
                ("DARNER_MENU_FRAMEGEN", NvSelectedTag(NvFramegenBox), "0"),
                ("DARNER_MENU_FG_TYPE", NvSelectedTag(NvFgTypeBox), "auto"),
                ("DARNER_MFG_UNLOCKER", NvMfgCheck.IsChecked == true ? "1" : "", ""),
                ("DARNER_MENU_FPS", NvSelectedTag(NvFpsBox), "1000"),
                ("DARNER_REFLEX", NvSelectedTag(NvReflexBox), ""),
                ("DARNER_FPS_LINE", NvFpsLineCheck.IsChecked == true ? "1" : "0", "1"),
                ("DARNER_PANEL", NvPanelCheck.IsChecked == true ? "1" : "0", "0"),
                ("DARNER_FULLSCREEN", NvFullscreenCheck.IsChecked == true ? "1" : "", ""),
                ("DARNER_MOUSE_CAPTURE", NvMouseCheck.IsChecked == true ? "1" : "", ""),
                ("DARNER_MNK", NvMnkCheck.IsChecked == true ? "1" : "", ""),
                ("DARNER_MENU_CONSOLE", series, "series-x"),
                ("DARNER_DLSS_PRESET", NvSelectedTag(NvModelBox), ""),
                ("DARNER_TEXTURE_QUALITY", NvSelectedTag(NvTexQualityBox), "full")
            };
            if (series == "series-s")
            {
                // The Series S scene size follows the DLSS mode; the output size is a setting of its own.
                wanted.Add(("DARNER_MENU_S_RES", NvSizeForMode(dlss), NvSizeForMode(dlss)));
                wanted.Add(("DARNER_MENU_S_OUT", NvSelectedTag(NvSOutBox), ""));
            }
            else
            {
                wanted.Add(("DARNER_MENU_RES", NvSelectedTag(NvXResBox), "1440"));
                wanted.Add(("DARNER_ASPECT", NvSelectedTag(NvAspectBox), ""));
            }

            wanted.AddRange(NvOtherWanted());

            var path = NvSettingsPath();
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : new List<string>();

            foreach (var (key, value, def) in wanted)
            {
                var found = false;
                for (var i = 0; i < lines.Count; i++)
                {
                    var eq = lines[i].IndexOf('=');
                    if (eq <= 0 || lines[i][..eq].Trim() != key) continue;
                    lines[i] = key + "=" + value;
                    found = true;
                }
                if (!found && value != def) lines.Add(key + "=" + value);
            }
            if (lines.Count == 0 || !lines.Any(l => l.Trim().Length > 0))
                lines.Insert(0, "# Saved by the F1 menu; applied over the play settings at every start (an empty value: unset).");

            WriteTextAtomic(path, string.Join("\r\n", lines) + "\r\n");
            _nvDirty = false;
            EditorCheckpoint("darner", saved: true);
            // Darner reads the file when it starts, and its F1 menu may write it again while it runs.
            NvSettingsStatus.Text = _nvidiaRunning
                ? "Saved. Darner is running: restart it to use them (its F1 menu may overwrite them meanwhile)."
                : "Saved. Applies at the next start of darner.exe.";
            NvidiaLog("Settings saved to " + path);
            return true;
        }
        catch (Exception ex)
        {
            NvSettingsStatus.Text = "Could not save: " + ex.Message;
            return false;
        }
    }

    // ---- Home: every release note ---------------------------------------------------------------------------------

    private bool _releaseNotesLoaded;
    private const int ReleaseNotesShown = 5;
    private readonly List<UIElement[]> _releaseNoteBlocks = [];

    private void ReleaseNotesToggle_Click(object sender, RoutedEventArgs e)
    {
        _config.ReleaseNotesExpanded = !_config.ReleaseNotesExpanded;
        ApplyReleaseNotesExpanded();
        SaveShellState();
    }

    /// <summary>Folded: only the newest version. Unfolded: the last five, and a link to the full history on GitHub.</summary>
    private void ApplyReleaseNotesExpanded()
    {
        var expanded = _config.ReleaseNotesExpanded;
        for (var i = 0; i < _releaseNoteBlocks.Count; i++)
            foreach (var element in _releaseNoteBlocks[i])
                element.Visibility = i == 0 || (expanded && i < ReleaseNotesShown) ? Visibility.Visible : Visibility.Collapsed;
        ReleaseHistoryLink.Visibility = expanded ? Visibility.Visible : Visibility.Collapsed;
        ReleaseNotesToggle.Content = Localizer.T(expanded ? "Show less" : "Show more");
        ReleaseNotesToggle.ToolTip = Localizer.T(expanded ? "Shows only the newest version's notes" : "Shows the notes of the last five versions");
        ReleaseNotesToggle.Visibility = _releaseNoteBlocks.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void LoadReleaseNotes()
    {
        if (_releaseNotesLoaded) return;
        _releaseNotesLoaded = true;
        try
        {
            var asm = typeof(MainWindow).Assembly;
            var notes = asm.GetManifestResourceNames()
                .Where(n => n.StartsWith("relnotes/", StringComparison.Ordinal) && n.EndsWith(".md", StringComparison.OrdinalIgnoreCase))
                .Select(n =>
                {
                    var tag = Path.GetFileNameWithoutExtension(n["relnotes/".Length..]);
                    Version.TryParse(tag.TrimStart('v', 'V'), out var v);
                    return (Name: n, Tag: tag, Version: v ?? new Version(0, 0));
                })
                .OrderByDescending(n => n.Version)
                .Take(ReleaseNotesShown)
                .ToList();

            foreach (var note in notes)
            {
                using var stream = asm.GetManifestResourceStream(note.Name);
                if (stream == null) continue;
                using var reader = new StreamReader(stream);
                // Notes follow release-notes/README.md: a title line, then one-line bullets. Only the bullets are shown;
                // anything after a "## " section (GitHub-only details) is skipped.
                var lines = new List<string>();
                foreach (var raw in reader.ReadToEnd().Split('\n'))
                {
                    var line = raw.TrimEnd('\r').Trim();
                    if (line.StartsWith("## ", StringComparison.Ordinal)) break;
                    if (!line.StartsWith("- ", StringComparison.Ordinal)) continue;
                    lines.Add("•  " + line[2..].Replace("**", "").Replace("`", ""));
                }
                if (lines.Count == 0) continue;
                var body = string.Join(Environment.NewLine, lines);

                // Theme brushes (not fixed colours), so the notes stay readable in light mode and after a theme change.
                var heading = new System.Windows.Controls.TextBlock
                {
                    Text = note.Tag,
                    FontSize = 15,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, _releaseNoteBlocks.Count == 0 ? 6 : 14, 0, 4)
                };
                heading.SetResourceReference(System.Windows.Controls.TextBlock.ForegroundProperty, "TextBrush");
                ReleaseNotesPanel.Children.Add(heading);
                var text = new System.Windows.Controls.TextBlock
                {
                    Text = body,
                    FontSize = 12.5,
                    TextWrapping = TextWrapping.Wrap
                };
                text.SetResourceReference(System.Windows.Controls.TextBlock.ForegroundProperty, "MutedBrush");
                ReleaseNotesPanel.Children.Add(text);
                _releaseNoteBlocks.Add([heading, text]);
            }
        }
        catch { /* release notes are optional */ }
        // No notes yet (they start with the next release): the card is hidden and Quick Play uses the whole width.
        ApplyReleaseNotesExpanded();
        var hasNotes = ReleaseNotesPanel.Children.Count > 0;
        ReleaseNotesColumn.Visibility = hasNotes ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Nav_Checked(object sender, RoutedEventArgs e) => RunGuarded("Opening the page", () => NavCheckedAsync(sender));
    private async Task NavCheckedAsync(object sender)
    {
        if (LaunchView == null || PortStatusView == null || HelpView == null || SettingsView == null || NvidiaView == null || ReVIctoryView == null || HomeView == null || SaveView == null || ModsView == null) return;
        if (!AcceptInstalledNavigation(sender)) return;
        FlushLaunchOptionsSave();   // an edit made just before leaving Settings is saved
        HomeView.Visibility = HomeNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (HomeNavButton.IsChecked == true) { RefreshNowPlaying(); LoadReleaseNotes(); RefreshGameLibrary(); UpdateOneClickState(); }
        SaveView.Visibility = SaveNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (SaveNavButton.IsChecked == true) { RefreshSavePage(); _ = RefreshAutoSaveListAsync(); }
        ModsView.Visibility = ModsNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (ModsNavButton.IsChecked == true) RefreshModsPage();
        LaunchView.Visibility = Visibility.Collapsed;   // plumbing for the runner pages, never a page of its own
        InstalledRunnerView.Visibility = _activeRunnerPageKey != null ? Visibility.Visible : Visibility.Collapsed;
        NvidiaView.Visibility = NvidiaNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (NvidiaNavButton.IsChecked == true) { UpdateNvidiaState(); LoadNvidiaSettings(); }
        ReVIctoryView.Visibility = ReVIctoryNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (ReVIctoryNavButton.IsChecked == true) { UpdateReVIctoryState(); LoadReVIctorySettings(); }
        // The Activity panel shows the log of the page that is open (Runners, Darner or ReVIctory).
        if (NvidiaNavButton.IsChecked == true) ActivityTabs.SelectedIndex = 1;
        else if (ReVIctoryNavButton.IsChecked == true) ActivityTabs.SelectedIndex = 2;
        PortStatusView.Visibility = PortStatusNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        HelpView.Visibility = HelpNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (HelpView.Visibility == Visibility.Visible)
            _ = Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Input, new Action(() =>
            {
                if (HelpView.IsVisible) HelpSearchBox.Focus();
            }));
        SettingsView.Visibility = SettingsNavButton.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        RefreshDedicatedRunnerState();
        RefreshInstalledNavigation();
        if (Localizer.Translating) Localizer.ApplyAll();

        if (PortStatusNavButton.IsChecked == true && !_portLoadedOnce)
        {
            _portLoadedOnce = true;
            await LoadPortStatusAsync();
        }

        if (SettingsNavButton.IsChecked == true)
        {
            LoadLaunchOptionsEditor();
            // Folder sizes are counted again only after a minute (or with Refresh / after a delete): big caches take a while.
            if (DateTime.UtcNow - _storageCountedAt > TimeSpan.FromMinutes(1)) await RefreshStorageAsync();
        }
    }

    private DateTime _storageCountedAt = DateTime.MinValue;

    // Settings > Launch Options: the runner shown in the editor and its variable rows. Changes save automatically.
    private LaunchOptionsStore _launchStore;
    private RunnerProfile? _launchOptionsRunner;   // the runner whose rows the editor shows
    private RunnerProfile? _launchOptionsTarget;   // set by a card's gear: show this one next
    private readonly System.Collections.ObjectModel.ObservableCollection<EnvVarRow> _envRows = new();
    private bool _loadingLaunchOptions;
    private DispatcherTimer? _launchOptionsSaveTimer;

    /// <summary>
    /// Fills the runner dropdown with the installed runners and shows one runner's settings: the one already
    /// shown if it is still installed, else the runner selected on the Launch page, else the first installed one.
    /// </summary>
    private void LoadLaunchOptionsEditor()
    {
        FlushLaunchOptionsSave();
        LaunchEnvRows.ItemsSource = _envRows;

        var installed = _launchProfiles.ToList();
        var requested = _launchOptionsTarget;
        _launchOptionsTarget = null;
        // Quick Play sets a runner up before it is installed: it is listed anyway.
        if (requested != null && installed.All(p => p.Id != requested.Id) && _launchProfiles.Any(p => p.Id == requested.Id))
            installed.Add(requested);
        var target = installed.FirstOrDefault(p => p.Id == requested?.Id)
                     ?? installed.FirstOrDefault(p => p.Id == _launchOptionsRunner?.Id)
                     ?? installed.FirstOrDefault(p => p.Id == Selected?.Id)
                     ?? installed.FirstOrDefault();

        _loadingLaunchOptions = true;
        LaunchOptionsRunnerBox.ItemsSource = installed;
        LaunchOptionsRunnerBox.SelectedItem = target;
        _loadingLaunchOptions = false;

        var enabled = target != null;
        LaunchOptionsRunnerBox.IsEnabled = LaunchOptionsArgsBox.IsEnabled = enabled;
        AddEnvRowButton.IsEnabled = PasteEnvListButton.IsEnabled = RemoveAllEnvRowsButton.IsEnabled = enabled;

        if (target == null)
        {
            _launchOptionsRunner = null;
            FillLaunchPresets(null);
            _loadingLaunchOptions = true;
            ClearEnvRows();
            LaunchOptionsArgsBox.Text = "";
            _loadingLaunchOptions = false;
            UpdateEnvRowsEmptyText();
            SetLaunchOptionsStatus("No runners are installed yet. Install one on the Runners page first.", "MutedBrush");
            return;
        }

        ShowLaunchOptions(target);
    }

    /// <summary>Loads one runner's saved launch options into the editor.</summary>
    private void ShowLaunchOptions(RunnerProfile profile)
    {
        _launchOptionsRunner = profile;
        var options = _launchStore.Get(profile.Id);

        _loadingLaunchOptions = true;
        ClearEnvRows();
        if (options != null)
            foreach (var (name, value) in options.Env) AddEnvRow(name, value);
        LaunchOptionsArgsBox.Text = options?.ExtraArgs ?? "";
        _loadingLaunchOptions = false;

        UpdateEnvRowsEmptyText();
        FillLaunchPresets(options);
        if (_launchStore.LoadProblem is { } problem)
            SetLaunchOptionsStatus(problem, "WarningBrush");
        else
            SetLaunchOptionsStatus(DescribeLaunchOptions(options), "MutedBrush");
    }


    private void LaunchOptionsRunner_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (_loadingLaunchOptions || LaunchOptionsRunnerBox.SelectedItem is not RunnerProfile profile) return;
        if (profile.Id == _launchOptionsRunner?.Id) return;
        FlushLaunchOptionsSave();   // the previous runner's last edit is saved before switching
        ShowLaunchOptions(profile);
    }

    private EnvVarRow AddEnvRow(string name = "", string value = "")
    {
        var row = new EnvVarRow { Name = name, Value = value };
        row.PropertyChanged += EnvRow_PropertyChanged;
        _envRows.Add(row);
        UpdateEnvRowsEmptyText();
        return row;
    }

    private void ClearEnvRows()
    {
        foreach (var row in _envRows) row.PropertyChanged -= EnvRow_PropertyChanged;
        _envRows.Clear();
    }

    private void UpdateEnvRowsEmptyText()
    {
        var empty = _envRows.Count == 0;
        LaunchEnvEmptyText.Visibility = empty ? Visibility.Visible : Visibility.Collapsed;
        LaunchEnvHeader.Visibility = empty ? Visibility.Collapsed : Visibility.Visible;
    }

    private void EnvRow_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(EnvVarRow.Name) or nameof(EnvVarRow.Value)) ScheduleLaunchOptionsSave();
    }

    private void LaunchOptionsArgs_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e) =>
        ScheduleLaunchOptionsSave();

    private void AddEnvRow_Click(object sender, RoutedEventArgs e) => AddEnvRow();

    private void RemoveEnvRow_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not System.Windows.Controls.Button { Tag: EnvVarRow row }) return;
        row.PropertyChanged -= EnvRow_PropertyChanged;
        _envRows.Remove(row);
        UpdateEnvRowsEmptyText();
        ScheduleLaunchOptionsSave();
    }

    private void RemoveAllEnvRows_Click(object sender, RoutedEventArgs e)
    {
        if (_launchOptionsRunner is not { } profile || _envRows.Count == 0) return;
        var answer = LocBox.Show(this, $"Remove all {_envRows.Count} environment variable(s) for {profile.Name}?",
            "Remove all variables", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;
        ClearEnvRows();
        UpdateEnvRowsEmptyText();
        ScheduleLaunchOptionsSave();
    }

    /// <summary>Adds NAME=value lines from the clipboard; a name that already has a row gets the new value.</summary>
    private void PasteEnvList_Click(object sender, RoutedEventArgs e)
    {
        string text;
        try { text = Clipboard.GetText(); }
        catch { text = ""; }

        var env = LaunchOptionsService.ParseEnv(text, out var errors);
        if (env.Count == 0)
        {
            SetLaunchOptionsStatus("Nothing to paste: copy lines like NAME=value first.", "DangerBrush");
            return;
        }

        // Drop empty rows left from "Add variable" so the pasted list is not split by blanks.
        foreach (var blank in _envRows.Where(r => r.Name.Trim() == "" && r.Value.Trim() == "").ToList())
        {
            blank.PropertyChanged -= EnvRow_PropertyChanged;
            _envRows.Remove(blank);
        }

        foreach (var (name, value) in env)
        {
            var existing = _envRows.FirstOrDefault(r => string.Equals(r.Name.Trim(), name, StringComparison.OrdinalIgnoreCase));
            if (existing != null) existing.Value = value;
            else AddEnvRow(name, value);
        }

        UpdateEnvRowsEmptyText();
        FlushLaunchOptionsSave(force: true);
        if (errors.Count > 0)
            SetLaunchOptionsStatus(LaunchOptionsStatusText.Text + $" Skipped {errors.Count} line(s). {errors[0]}", "WarningBrush");
    }

    /// <summary>Copies the variables as NAME=value lines (what Paste list reads), plus the extra arguments as a comment.</summary>
    private void CopyEnvList_Click(object sender, RoutedEventArgs e)
    {
        var rows = _envRows.Where(r => r.Name.Trim() != "").ToList();
        var args = LaunchOptionsArgsBox.Text.Trim();
        if (rows.Count == 0 && args == "")
        {
            SetLaunchOptionsStatus("Nothing to copy yet.", "MutedBrush");
            return;
        }

        var sb = new System.Text.StringBuilder();
        if (_launchOptionsRunner != null) sb.Append("# ").Append(_launchOptionsRunner.Name).AppendLine(" launch options");
        if (args != "") sb.Append("# Extra arguments: ").AppendLine(args);
        foreach (var row in rows) sb.Append(row.Name.Trim()).Append('=').AppendLine(row.Value);

        try
        {
            Clipboard.SetText(sb.ToString());
            SetLaunchOptionsStatus($"Copied {rows.Count} variable(s) to the clipboard.", "SuccessBrush");
        }
        catch (Exception ex)
        {
            SetLaunchOptionsStatus("Could not copy: " + ex.Message, "DangerBrush");
        }
    }

    /// <summary>Saves shortly after the last change, so typing does not write the file on every key.</summary>
    private void ScheduleLaunchOptionsSave()
    {
        if (_loadingLaunchOptions || _launchOptionsRunner == null) return;
        if (_launchOptionsSaveTimer == null)
        {
            _launchOptionsSaveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
            _launchOptionsSaveTimer.Tick += (_, _) => FlushLaunchOptionsSave(force: true);
        }
        _launchOptionsSaveTimer.Stop();
        _launchOptionsSaveTimer.Start();
    }

    /// <summary>Saves now if a save is waiting (or always, with <paramref name="force"/>).</summary>
    private void FlushLaunchOptionsSave(bool force = false)
    {
        var pending = _launchOptionsSaveTimer?.IsEnabled == true;
        _launchOptionsSaveTimer?.Stop();
        if (pending || force) SaveLaunchOptions();
    }

    /// <summary>
    /// Saves the rows that are valid. A row with a missing, invalid or repeated name is marked and left out,
    /// and the status line says why. A fully empty row is ignored.
    /// </summary>
    private bool SaveLaunchOptions()
    {
        if (_launchOptionsRunner is not { } profile) return false;

        var env = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var problems = 0;
        string? firstProblem = null;
        for (var i = 0; i < _envRows.Count; i++)
        {
            var row = _envRows[i];
            var name = row.Name.Trim();
            var value = row.Value;   // used exactly as typed: spaces can matter in a value

            if (name == "" && value.Trim() == "") { row.Error = null; continue; }
            if (name == "") row.Error = "Add a name.";
            else if (!LaunchOptionsService.IsValidName(name)) row.Error = "A name cannot contain =.";
            else if (LaunchOptionsService.BlockedName(name) is { } blocked) row.Error = blocked;
            else if (env.ContainsKey(name)) row.Error = "This name is already in a row above.";
            else if (LaunchOptionsService.CheckValue(value) is { } valueProblem) row.Error = valueProblem;
            else { env[name] = value; row.Error = null; continue; }

            problems++;
            firstProblem ??= $"Row {i + 1}: {row.Error}";
        }

        if (LaunchOptionsService.CheckArgs(LaunchOptionsArgsBox.Text.Trim()) is { } argsProblem)
        {
            SetLaunchOptionsStatus("Not saved: " + argsProblem, "DangerBrush");
            return false;
        }
        if (problems > 0) { SetLaunchOptionsStatus("Not saved: " + firstProblem, "DangerBrush"); return false; }
        // The presets are kept: only the arguments and variables come from the boxes.
        var options = new RunnerLaunchOptions { Env = env, ExtraArgs = LaunchOptionsArgsBox.Text.Trim(), Presets = _launchStore.Get(profile.Id)?.Presets ?? [] };
        _launchStore.Set(profile.Id, options);
        if (_launchStore.Save() is { } saveError)
        {
            SetLaunchOptionsStatus("Not saved: " + saveError, "DangerBrush");
            return false;
        }

        var saved = "Saved. " + DescribeLaunchOptions(options);
        if (_launchStore.TakeNotice() is { } notice)
            SetLaunchOptionsStatus($"{saved} {notice}", "WarningBrush");
        else if (problems > 0)
            SetLaunchOptionsStatus($"{saved} {problems} row(s) skipped. {firstProblem}", "WarningBrush");
        else
            SetLaunchOptionsStatus(saved, "SuccessBrush");
        return true;
    }

    private static string DescribeLaunchOptions(RunnerLaunchOptions? options)
    {
        if (options is not { HasNoActiveOptions: false }) return "No launch options. It starts normally.";
        var text = $"{options.Env.Count} variable(s)";
        if (!string.IsNullOrWhiteSpace(options.ExtraArgs)) text += $", arguments: {options.ExtraArgs.Trim()}";
        return text + ".";
    }

    /// <summary>Shows a status line in a theme colour: MutedBrush, SuccessBrush, WarningBrush or DangerBrush.</summary>
    private void SetLaunchOptionsStatus(string text, string brushKey)
    {
        LaunchOptionsStatusText.Text = text;
        LaunchOptionsStatusText.SetResourceReference(System.Windows.Controls.TextBlock.ForegroundProperty, brushKey);
    }

    private sealed record RunnerStorageItem(RunnerProfile Profile, string Name, string SizeText, bool CanDelete,
        string LeftoversText, bool HasLeftovers, string PreviousText, bool HasPrevious)
    {
        public Visibility ExtrasVisibility => HasLeftovers || HasPrevious ? Visibility.Visible : Visibility.Collapsed;
    }

    private async void RefreshStorage_Click(object sender, RoutedEventArgs e) => await RefreshStorageAsync();

    private async Task RefreshStorageAsync()
    {
        _storageCountedAt = DateTime.UtcNow;
        var cacheDir = RunnerService.PipelineCacheDir;
        PipelineCachePathText.Text = cacheDir;

        var (cacheBytes, items) = await Task.Run(() =>
        {
            var cBytes = RunnerService.GetDirectorySize(cacheDir);
            var list = _profiles.Select(p =>
            {
                var dir = RunnerService.SourceDir(p);
                var bytes = RunnerService.GetDirectorySize(dir) + RunnerService.GetDirectorySize(RuntimePackages.DirectoryFor(p));
                var exists = Directory.Exists(dir);
                var leftovers = exists ? RunnerService.BuildLeftoversSize(p) : 0;
                var previousExe = RunnerService.PreviousExe(p);
                var previousVersion = previousExe == null ? "" : RunnerService.PreviousVersion(p);
                var previousBytes = previousExe == null ? 0 : RunnerService.GetDirectorySize(RunnerService.PreviousDir(p));
                return new RunnerStorageItem(
                    p,
                    p.Name,
                    exists ? RunnerService.FormatBytes(bytes) : "Not installed",
                    exists,
                    Localizer.T("Build files") + ": " + RunnerService.FormatBytes(leftovers),
                    leftovers > 0,
                    previousExe == null ? Localizer.T("No previous build")
                        : Localizer.T("Previous build") + ": " + (previousVersion.Length > 0 ? previousVersion + ", " : "") + RunnerService.FormatBytes(previousBytes),
                    previousExe != null);
            }).ToList();
            return (cBytes, list);
        });

        PipelineCacheSizeText.Text = Directory.Exists(cacheDir) ? RunnerService.FormatBytes(cacheBytes) : "0 B";
        DeletePipelineCacheButton.IsEnabled = Directory.Exists(cacheDir);
        RunnerStorageList.ItemsSource = items;

        var darnerCache = DarnerCacheDir;
        var darnerBytes = await Task.Run(() => RunnerService.GetDirectorySize(darnerCache));
        DarnerCachePathText.Text = darnerCache;
        DarnerCacheSizeText.Text = Directory.Exists(darnerCache) ? RunnerService.FormatBytes(darnerBytes) : "0 B";
        DeleteDarnerCacheButton.IsEnabled = Directory.Exists(darnerCache);
    }

    /// <summary>The cache folder inside Darner's home folder.</summary>
    private static string DarnerCacheDir => Path.Combine(DarnerHome(), "cache");

    /// <summary>Deletes one app-owned folder after confirming the exact path. Returns false when cancelled or refused.</summary>
    private async Task<bool> DeleteOwnedFolderAsync(string what, string target, string container)
    {
        if (RefuseWhileStorageWorkActive("Deleting " + what)) return false;
        if (!Directory.Exists(target)) return true;
        if (SafeStorage.ProblemWithOwnedDelete(target, container) is { } problem)
        {
            LocBox.Show("SimpLoaderVI will not delete " + target + ": " + problem, "Not deleted", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
        if (LocBox.Show("Permanently delete " + what + "?\n\n" + target, "Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return false;
        _storageBusy = true;
        try
        {
            await Task.Run(() => SafeStorage.DeleteOwnedDirectory(target, container));
            return true;
        }
        finally
        {
            _storageBusy = false;
        }
    }

    private async void DeleteDarnerCache_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await DeleteOwnedFolderAsync("the Darner cache", DarnerCacheDir, Path.GetDirectoryName(DarnerCacheDir)!);
            await RefreshStorageAsync();
        }
        catch (Exception ex)
        {
            LocBox.Show("Failed to delete Darner cache: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void DeletePipelineCache_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await DeleteOwnedFolderAsync("the pipeline cache", RunnerService.PipelineCacheDir, RunnerService.PipelineCacheContainer);
            await RefreshStorageAsync();
        }
        catch (Exception ex)
        {
            LocBox.Show("Failed to delete pipeline cache: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Deletes a runner's intermediate build files. It still starts; its next build takes longer.</summary>
    private async void CleanBuildFiles_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not System.Windows.Controls.Button { Tag: RunnerProfile profile }) return;
        if (RefuseWhileStorageWorkActive("Cleaning build files")) return;
        if (LocBox.Show(string.Format(Localizer.T("Delete {0}'s build files?"), profile.Name) + "\n\n"
                + Localizer.T("The runner keeps working. Its next update or build takes longer, because they are made again."),
                "Clean build files", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        _storageBusy = true;
        try
        {
            var dir = RunnerService.SourceDir(profile);
            await Task.Run(() => RunnerService.CleanBuildLeftovers(dir, RunnerService.SourcesRoot));
        }
        catch (Exception ex)
        {
            LocBox.Show(string.Format(Localizer.T("Could not delete {0}'s build files: {1}"), profile.Name, ex.Message), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally { _storageBusy = false; }
        await RefreshStorageAsync();
    }

    private async void DeletePreviousBuild_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not System.Windows.Controls.Button { Tag: RunnerProfile profile }) return;
        try
        {
            if (!await DeleteOwnedFolderAsync(string.Format(Localizer.T("{0}'s previous build"), profile.Name), RunnerService.PreviousDir(profile), RunnerService.PreviousRoot)) return;
            UpdateRestorePreviousButton();
            await RefreshStorageAsync();
        }
        catch (Exception ex)
        {
            LocBox.Show(string.Format(Localizer.T("Could not delete {0}'s previous build: {1}"), profile.Name, ex.Message), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void DeleteRunner_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not System.Windows.Controls.Button { Tag: RunnerProfile profile }) return;
        try
        {
            if (!await DeleteOwnedFolderAsync(profile.Name, RunnerService.SourceDir(profile), RunnerService.SourcesRoot)) return;
            if (!await DeleteOwnedFolderAsync(profile.Name + " runtime (including files kept beside it)", RuntimePackages.DirectoryFor(profile), RuntimePackages.Root)) return;
            await Task.Run(() => RunnerService.DeletePreviousBuild(profile));
            if (profile.IsNativeRepository)
            {
                Log("Source/build files removed. The installed native runtime and its persistent data were kept at " + NativePackages.DirectoryFor(profile));
                await RefreshVersionAsync(); await RefreshStorageAsync(); return;
            }
            _config.PinnedRunnerVersions.Remove(profile.Id);
            _config.InstalledVersions.Remove(profile.Id);
            _configService.SaveInBackground(_config);

            // Show it as not installed right away: card colour, its launch-options gear, and the Launch Options list.
            SyncCardInstallState(profile, installed: false);
            LoadLaunchOptionsEditor();

            await RefreshStorageAsync();
            await RefreshVersionAsync();
            await CheckAllRunnersHealthAsync();   // also refreshes anything else that counts installed runners
        }
        catch (Exception ex)
        {
            LocBox.Show($"Failed to delete {profile.Name}: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        e.Handled = true;
        // Only web links are opened from the pages' text.
        if (e.Uri is { IsAbsoluteUri: true } uri && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp))
            OpenSite(uri.AbsoluteUri);
    }

    private async void PortRefresh_Click(object sender, RoutedEventArgs e) => await LoadPortStatusAsync();

    private IReadOnlyList<RaceEntry> _portRace = [];

    /// <summary>RunnerService.ConfirmBuiltExe: asks on the window's thread, saves the Custom Runner's new executable and
    /// rolls it back when the settings file cannot be written.</summary>
    private Task<bool> ConfirmBuiltExeAsync(RunnerProfile profile, string relative) => Dispatcher.InvokeAsync(() =>
    {
        if (!profile.IsCustom || !_config.CustomRunnerProfiles.Contains(profile) || RunnerRegistry.ExecutableProblem(relative) != null) return false;
        if (LocBox.Show(this, string.Format(Localizer.T("The build finished, but {0} was not found. It wrote {1} instead. Use {1} as this runner's executable?"), profile.Exe, relative),
                Localizer.T("Runner executable"), MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.Yes) != MessageBoxResult.Yes) return false;
        var previous = profile.Exe;
        profile.Exe = relative;
        if (_configService.Save(_config)) return true;
        profile.Exe = previous;
        LocBox.Show(this, Localizer.T("The runner executable could not be saved: ") + _configService.LastSaveError, Localizer.T("Runner executable"), MessageBoxButton.OK, MessageBoxImage.Warning);
        return false;
    }).Task;

    /// <summary>The runner in the library built from this repository, or null.</summary>
    private RunnerProfile? LibraryRunnerFor(string repoUrl)
    {
        if (RunnerService.ProblemWithGitUrl(repoUrl) != null) return null;
        var wanted = RunnerService.NormalizeGitUrl(repoUrl);
        return _profiles.FirstOrDefault(p => !string.IsNullOrWhiteSpace(p.GitUrl) && RunnerService.NormalizeGitUrl(p.GitUrl) == wanted)
            ?? (PortStatusService.IsLarpCityRepository(repoUrl)
                ? _profiles.FirstOrDefault(p => PortStatusService.IsLarpCityRepository(p.GitUrl)) : null);
    }

    /// <summary>Marks Port Status cards whose project is already a runner, from the library's last health check. Read-only:
    /// nothing is fetched here.</summary>
    private void ShowPortLibraryState()
    {
        if (_portRace.Count == 0) return;
        PortRaceList.ItemsSource = _portRace.Select(entry =>
        {
            if (!entry.HasRepo) return entry with { Status = Localizer.T(entry.Status), AddButtonText = Localizer.T("Add runner"), AddButtonTip = Localizer.T(entry.Status) };
            if (LibraryRunnerFor(entry.RepoUrl) is not { } runner || !runner.IsCustom && !InLibrary(InstalledRunnerLibrary.KeyOf(runner)))
                return entry with { AddButtonText = Localizer.T("Add runner"), AddButtonTip = Localizer.T("Add this project to your runners. You check the details before anything is saved.") };
            var state = runner.HealthState switch
            {
                RunnerHealthState.UpdateAvailable => "Update available",
                RunnerHealthState.UpToDate => "Installed",
                RunnerHealthState.NotInstalled => "Not installed",
                RunnerHealthState.Broken => "Needs attention",
                _ => ""
            };
            return entry with
            {
                LibraryText = Localizer.T("In your runners") + (state.Length == 0 ? "" : " · " + Localizer.T(state)),
                AddButtonText = Localizer.T("Open runner"),
                AddButtonTip = string.Format(Localizer.T("Show {0} in Add runners."), runner.Name)
            };
        }).ToList();
    }

    private async Task LoadPortStatusAsync()
    {
        PortRefreshButton.IsEnabled = false;
        PortUpdatedText.Text = "Loading...";
        try
        {
            var report = await _portStatus.FetchAsync();
            var leader = report.Leader;
            PortUpdatedText.Text = string.IsNullOrWhiteSpace(report.UpdatedAt) ? "Updated" : $"Updated: {report.UpdatedAt}";
            PortLeaderNameText.Text = leader?.Name ?? "-";
            PortOverallScoreText.Text = leader == null ? "--%" : leader.ScoreText;
            PortOverallProgressBar.Value = leader?.Score ?? 0;
            PortTop3Text.Text = $"Top 3 avg: {report.Top3Average:0.0}% · Reached: {leader?.Reached ?? "-"}";
            _portRace = report.Race;
            ShowPortLibraryState();
        }
        catch (Exception ex)
        {
            PortUpdatedText.Text = "Failed to load: " + ex.Message;
        }
        finally
        {
            PortRefreshButton.IsEnabled = true;
        }
    }

    private void PortReport_Click(object sender, RoutedEventArgs e) => OpenSite(PortStatusService.SiteUrl);

    private void PortRepo_Click(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button { Tag: string url } && url.Length > 0) OpenSite(url);
    }

    private static void OpenSite(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch (Exception ex) { LocBox.Show("Could not open browser: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private async void CheckLauncherUpdate_Click(object sender, RoutedEventArgs e)
    {
        if (!CheckLauncherUpdateButton.IsEnabled || _launcherUpdateBusy) return;
        CheckLauncherUpdateButton.IsEnabled = false;
        OpenReleaseButton.Visibility = Visibility.Collapsed;
        LauncherUpdateStatusText.Text = Localizer.T("Checking for app updates…");
        LauncherUpdateStatusText.SetResourceReference(System.Windows.Controls.TextBlock.ForegroundProperty, "MutedBrush");
        RaiseLiveStatus(LauncherUpdateStatusText);

        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var res = await _launcherUpdates.CheckForUpdateAsync(timeout.Token, refresh: true);
            _config.LastLauncherUpdateCheck = DateTime.UtcNow;
            _configService.SaveInBackground(_config);
            ShowUpdateResult(res);
        }
        catch (Exception ex)
        {
            LauncherUpdateStatusText.Text = "Could not check for app updates: " + (ex is OperationCanceledException ? "GitHub did not answer in time." : ex.Message);
            RaiseLiveStatus(LauncherUpdateStatusText);
            LauncherUpdateStatusText.SetResourceReference(System.Windows.Controls.TextBlock.ForegroundProperty, "DangerBrush");
        }
        finally
        {
            CheckLauncherUpdateButton.IsEnabled = true;
        }
    }

    /// <summary>Shows a check's result: the message, the title-bar dot, and Update Now (or Open Release when it cannot install).</summary>
    private void ShowUpdateResult(LauncherUpdateResult res)
    {
        RefreshLauncherVersionDetails(res.LatestVersion);
        SetUpdateIndicator(res.IsUpdateAvailable);
        LauncherUpdateStatusText.Text = res.Message;
        RaiseLiveStatus(LauncherUpdateStatusText);
        LauncherUpdateStatusText.SetResourceReference(System.Windows.Controls.TextBlock.ForegroundProperty, res.IsUpdateAvailable
            ? "WarningBrush"
            : res.HasRelease ? "SuccessBrush" : "MutedBrush");
        _latestReleaseUrl = res.ReleaseUrl;
        _latestUpdate = res.IsUpdateAvailable ? res : null;
        OpenReleaseButton.Content = CanInstall(res) ? "Update app now" : "Open release page";
        OpenReleaseButton.Visibility = res.IsUpdateAvailable &&
            (!string.IsNullOrWhiteSpace(res.DownloadUrl) || !string.IsNullOrWhiteSpace(res.ReleaseUrl))
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private bool _launcherUpdateBusy;
    private CancellationTokenSource? _launcherUpdateCancel;

    private void CancelLauncherUpdate_Click(object sender, RoutedEventArgs e)
    {
        if (_launcherUpdateCancel == null) return;
        CancelLauncherUpdateButton.IsEnabled = false;
        _launcherUpdateCancel.Cancel();
    }

    private async void OpenRelease_Click(object sender, RoutedEventArgs e)
    {
        if (_latestUpdate is { } update && CanInstall(update))
        {
            if (RefuseWhileStorageWorkActive("Updating SimpLoaderVI")) return;
            var how = LauncherUpdateService.InstallKind == UpdateInstallKind.Installer
                ? "SimpLoaderVI downloads and checks the installer, closes, installs it silently and opens again."
                : "SimpLoaderVI downloads and checks the update, replaces its program files and restarts. The current version is kept so you can restore it.";
            if (LocBox.Show("Install SimpLoaderVI " + update.LatestVersion + " now?\n\n" + how + "\n\nYour settings, loaders, saves and mods are not changed.",
                    "Update SimpLoaderVI", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;
            await InstallLauncherUpdateAsync(update, msg => LauncherUpdateStatusText.Text = msg);
            return;
        }

        if (!string.IsNullOrWhiteSpace(_latestReleaseUrl) && _latestReleaseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            OpenSite(_latestReleaseUrl);
    }

    /// <summary>Downloads, verifies and installs an update, then closes so the new version (or Setup) takes over.</summary>
    private async Task InstallLauncherUpdateAsync(LauncherUpdateResult update, Action<string> status)
    {
        if (_launcherUpdateBusy || !CanDiscardLocalLoaderEdits() || !CanDiscardEditorChanges()) return;
        using var userCancellation = new CancellationTokenSource();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(userCancellation.Token);
        timeout.CancelAfter(TimeSpan.FromMinutes(15));
        _launcherUpdateCancel = userCancellation;
        _launcherUpdateBusy = true;
        CancelLauncherUpdateButton.IsEnabled = true;
        CancelLauncherUpdateButton.Visibility = Visibility.Visible;
        CheckLauncherUpdateButton.IsEnabled = false;
        OpenReleaseButton.IsEnabled = false;
        RestorePreviousVersionButton.IsEnabled = false;
        AutoUpdateBannerText.Text = $"Updating to {update.LatestVersion}... SimpLoaderVI restarts by itself.";
        AutoUpdateBanner.Visibility = Visibility.Visible;
        try
        {
            await _launcherUpdates.DownloadAndApplyUpdateAsync(update, msg => Dispatcher.Invoke(() =>
            {
                status(msg);
                AutoUpdateBannerText.Text = $"Updating to {update.LatestVersion}: {msg}";
                RaiseLiveStatus(LauncherUpdateStatusText);
            }), timeout.Token, () => Dispatcher.Invoke(() =>
            {
                _launcherUpdateCancel = null;
                CancelLauncherUpdateButton.Visibility = Visibility.Collapsed;
            }));
            _exitRequested = true;   // the update is in place: close without the exit questions
            Application.Current.Shutdown();
        }
        catch (Exception ex)
        {
            LauncherUpdateService.LogProblem($"update to {update.LatestVersion} failed: " + ex);
            AutoUpdateBanner.Visibility = Visibility.Collapsed;
            LauncherUpdateStatusText.Text = ex is OperationCanceledException
                ? userCancellation.IsCancellationRequested
                    ? "Update canceled. Nothing was installed. Choose Update app now to try again."
                    : "Update timed out. Nothing was installed. Choose Update app now to try again."
                : "Update failed: " + ex.Message;
            RaiseLiveStatus(LauncherUpdateStatusText);
            LauncherUpdateStatusText.SetResourceReference(System.Windows.Controls.TextBlock.ForegroundProperty, "DangerBrush");
            CheckLauncherUpdateButton.IsEnabled = true;
            OpenReleaseButton.IsEnabled = true;
            RestorePreviousVersionButton.IsEnabled = true;
            _launcherUpdateBusy = false;
        }
        finally
        {
            _launcherUpdateCancel = null;
            CancelLauncherUpdateButton.Visibility = Visibility.Collapsed;
        }
    }

    /// <summary>"Update now" installs; a release without its files yet, or a development build, opens the page.</summary>
    private static bool CanInstall(LauncherUpdateResult res) =>
        res.IsUpdateAvailable && !string.IsNullOrWhiteSpace(res.DownloadUrl) && LauncherUpdateService.CanSelfUpdate;

    /// <summary>Shows "Restore vX" after a portable update, and "Updated from vX" right after one.</summary>
    private void RefreshLauncherVersionState()
    {
        var previous = LauncherUpdateService.PreviousVersion;
        RestorePreviousVersionButton.Visibility = previous != null ? Visibility.Visible : Visibility.Collapsed;
        if (previous != null) RestorePreviousVersionButton.Content = "Restore v" + previous;
        if (LauncherUpdateService.UpdatedFrom is { } from)
        {
            LauncherUpdateStatusText.Text = from.Length > 0
                ? $"Updated from v{from} to v{LauncherUpdateService.CurrentVersionString}."
                : $"Updated to v{LauncherUpdateService.CurrentVersionString}.";
            LauncherUpdateStatusText.SetResourceReference(System.Windows.Controls.TextBlock.ForegroundProperty, "SuccessBrush");
        }
    }

    /// <summary>
    /// A portable update that was cut off (power loss, the process ended) leaves old and new files mixed. At the next start
    /// the user is offered to put the previous version back from the update's backup.
    /// </summary>
    private void OfferRestoreAfterInterruptedUpdate()
    {
        if (LauncherUpdateService.InterruptedUpdate is not { } interrupted) return;
        LauncherUpdateService.LogProblem($"the update from {interrupted.From} to {interrupted.To} did not finish");
        if (LocBox.Show(string.Format(Localizer.T("The update from SimpLoaderVI v{0} to v{1} did not finish, so some files are from each version. Put v{0} back now and restart?"),
                    interrupted.From, interrupted.To),
                "Restore previous version", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
        {
            RefreshLauncherVersionState();
            return;
        }
        try
        {
            LauncherUpdateService.RestorePreviousAndRestart();
            _exitRequested = true;
            Application.Current.Shutdown();
        }
        catch (Exception ex)
        {
            LauncherUpdateService.LogProblem("restore after an interrupted update failed: " + ex);
            LocBox.Show(Localizer.T("Restore failed:") + " " + ex.Message, "Restore previous version", MessageBoxButton.OK, MessageBoxImage.Error);
            RefreshLauncherVersionState();
        }
    }

    private void RestorePreviousVersion_Click(object sender, RoutedEventArgs e)
    {
        var previous = LauncherUpdateService.PreviousVersion;
        if (previous == null) { RefreshLauncherVersionState(); return; }
        if (RefuseWhileStorageWorkActive("Restoring the previous version")) return;
        if (LocBox.Show("Put SimpLoaderVI v" + previous + " back and restart?", "Restore previous version",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;
        try
        {
            LauncherUpdateService.RestorePreviousAndRestart();
            _exitRequested = true;
            Application.Current.Shutdown();
        }
        catch (Exception ex)
        {
            LauncherUpdateService.LogProblem("restore previous version failed: " + ex);
            LauncherUpdateStatusText.Text = "Restore failed: " + ex.Message;
            LauncherUpdateStatusText.SetResourceReference(System.Windows.Controls.TextBlock.ForegroundProperty, "DangerBrush");
            RefreshLauncherVersionState();
        }
    }

    private async Task AutoCheckUpdateAsync()
    {
        if (Paths.IsReview || _startedToPlay) return;   // a --play start goes straight to the game; the next normal start checks
        RefreshLauncherVersionState();
        // At most one quiet check every 20 hours (GitHub allows few anonymous calls). A failed check is tried once more.
        var sinceLastCheck = DateTime.UtcNow - _config.LastLauncherUpdateCheck;
        if (ProductInfo.UpdateRepository == null || (sinceLastCheck >= TimeSpan.Zero && sinceLastCheck < TimeSpan.FromHours(20))) return;
        await Task.Delay(TimeSpan.FromSeconds(5));
        for (var attempt = 1; attempt <= 2; attempt++)
        {
            try
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                var res = await _launcherUpdates.CheckForUpdateAsync(timeout.Token);
                _config.LastLauncherUpdateCheck = DateTime.UtcNow;
                _configService.SaveInBackground(_config);
                if (!res.IsUpdateAvailable)
                {
                    RefreshLauncherVersionDetails(res.LatestVersion);
                    return;
                }
                ShowUpdateResult(res);
                if (!IsVisible) Notify(ProductInfo.Name, string.Format(Localizer.T("SimpLoaderVI {0} is available. Open Settings to update."), res.LatestVersion));
                // Update automatically ON: installed right away, no click needed, unless something is running or writing
                // files, or this is a development build (it never installs over its own build output).
                if (!_config.AutoUpdate || !CanInstall(res)) return;
                if (StorageWorkActive)
                {
                    LauncherUpdateService.LogProblem($"auto update to {res.LatestVersion} skipped: the launcher was busy");
                    return;
                }
                await InstallLauncherUpdateAsync(res, msg => LauncherUpdateStatusText.Text = msg);
                return;
            }
            catch (Exception ex)
            {
                // Silent on startup, but written to %LocalAppData%\SimpLoaderVI\update.log
                LauncherUpdateService.LogProblem($"startup update check failed (attempt {attempt}): " + ex.Message);
                if (attempt == 2) { LauncherUpdateStatusText.Text = "Could not check for updates: " + ex.Message; return; }
                await Task.Delay(TimeSpan.FromSeconds(3));
            }
        }
    }

    private bool _languageInit;

    private void Language_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (_languageInit || !IsLoaded || LanguageBox.SelectedItem is not System.Windows.Controls.ComboBoxItem { Tag: string language }) return;
        _config.Language = language;
        _configService.SaveInBackground(_config);
        Localizer.SetLanguage(language);
        TranslateTrayMenu();
        RefreshLauncherVersionDetails();
        RefreshAppearancePreview();
        UpdateHelpSearch();
        ShowPortLibraryState();   // card labels are set in code, not by the window's translation
    }

    private GamepadNavigator? _gamepad;

    /// <summary>Controller navigation: on unless turned off in Settings; it acts only while this app's window is in front.</summary>
    private void InitializeGamepad()
    {
        _gamepad = new GamepadNavigator(Dispatcher, SidebarPages, () =>
        {
            if (OneClickPlayButton.IsVisible && OneClickPlayButton.IsEnabled) GamepadNavigator.Press(OneClickPlayButton);
        });
        _gamepad.Enabled = _config.ControllerNavigation;
        Closed += (_, _) => _gamepad.Dispose();
    }

    /// <summary>The sidebar's page buttons, top to bottom, including Library runners and Settings.</summary>
    private IEnumerable<System.Windows.Controls.Primitives.ToggleButton> SidebarPages()
    {
        IEnumerable<System.Windows.Controls.Primitives.ToggleButton> Walk(DependencyObject root)
        {
            foreach (var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
            {
                if (child is RadioButton { GroupName: "Nav" } nav) yield return nav;
                else foreach (var inner in Walk(child)) yield return inner;
            }
        }
        return Walk(SidebarNavigation).Concat(Walk(SidebarFooterNav));
    }

    /// <summary>Help search: shows only the topics whose title or text contains the words typed, in the language shown, and opens them.</summary>
    private void HelpSearch_Changed(object sender, TextChangedEventArgs e) => UpdateHelpSearch();

    private void UpdateHelpSearch()
    {
        if (HelpTopicsPanel == null) return;
        var query = HelpSearchBox.Text.Trim();
        HelpSearchHint.Visibility = HelpSearchBox.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var shown = 0;
        foreach (var topic in HelpTopicsPanel.Children.OfType<Border>().Where(b => Equals(b.Tag, "HelpTopic")))
        {
            if (topic.Child is not Expander expander) continue;
            var text = string.Join(" ", HelpTexts(expander));
            var match = words.All(w => text.Contains(w, StringComparison.CurrentCultureIgnoreCase));
            topic.Visibility = match ? Visibility.Visible : Visibility.Collapsed;
            if (match) shown++;
            if (words.Length > 0) expander.IsExpanded = match;
        }
        HelpNoMatch.Visibility = shown == 0 ? Visibility.Visible : Visibility.Collapsed;
        HelpSearchResultStatus.Text = words.Length == 0 || shown == 0 ? "" :
            string.Format(Localizer.T("Matching topics: {0}. Press Enter to go to the first result."), shown);
        RaiseLiveStatus(shown == 0 ? HelpNoMatch : HelpSearchResultStatus);
    }

    private static IEnumerable<string> HelpTexts(Expander expander)
    {
        if (expander.Header is TextBlock title) yield return title.Text;
        if (expander.Content is Panel body)
            foreach (var line in body.Children.OfType<TextBlock>()) yield return line.Text;
    }

    /// <summary>Settings jump links: scrolls the section named by the button's Tag to the top of the page.</summary>
    private void SettingsJump_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: string name } || FindName(name) is not FrameworkElement card) return;
        FocusSettingsSection(card);
    }

    private void FocusSettingsSection(FrameworkElement card)
    {
        if (card is Border border)
        {
            if (border.Child is Expander expander)
            {
                expander.IsExpanded = true;
                FocusHelpOrSettingsExpander(expander);
            }
            else if (border.Child is Panel panel && panel.Children.OfType<TextBlock>().FirstOrDefault() is { } heading)
            {
                heading.Focus();
            }
        }
        try
        {
            var top = card.TransformToAncestor(SettingsViewScroller).Transform(new Point(0, 0)).Y;
            SettingsViewScroller.ScrollToVerticalOffset(SettingsViewScroller.VerticalOffset + top - 8);
        }
        catch (InvalidOperationException) { card.BringIntoView(); }   // not laid out yet
    }

    /// <summary>Allow saving: clears the attributes that stop the settings file being replaced, then saves again.</summary>
    private void PersistenceFix_Click(object sender, RoutedEventArgs e)
    {
        if (_configService.ClearBlockingAttributes() is { } error)
        {
            PersistenceWarningText.Text = Localizer.T("The settings file's attributes could not be changed:") + " " + error;
            return;
        }
        Log("[OK] Cleared read-only, hidden and system on the settings file.");
        _configService.Save(_config);
    }

    private void AutoUpdate_Changed(object sender, RoutedEventArgs e)
    {
        var enabled = AutoUpdateToggle.IsChecked == true;
        _config.AutoUpdate = enabled;
        _configService.SaveInBackground(_config);
    }

    private void ReviewBeforeBuild_Changed(object sender, RoutedEventArgs e)
    {
        var enabled = ReviewBeforeBuildToggle.IsChecked == true;
        if (_config.ReviewBeforeBuild == enabled) return;   // set at startup
        _config.ReviewBeforeBuild = enabled;
        _configService.SaveInBackground(_config);
        ApplyReviewBeforeBuild();
        _ = RefreshVersionAsync();
    }

    /// <summary>
    /// Off: one "Install / update" button (download and build). On: "Update Source" (download only)
    /// and "Build" (build the downloaded source only), so new runner code can be checked in between.
    /// </summary>
    private void ApplyReviewBeforeBuild()
    {
        var review = _config.ReviewBeforeBuild;
        UpdateSourceButton.Visibility = review ? Visibility.Visible : Visibility.Collapsed;
        InstallButton.Content = review ? "⚙  Build" : "Install / update";
        InstallButton.ToolTip = review ? "Build the source that is already downloaded. The source is not updated." : null;
        UpdateRunnerLegendAndButtons(Selected);
    }

    /// <summary>Opens a runner's repository in the browser (its page's Open repository). Only an https repository address is opened.</summary>
    private void OpenRunnerRepository(RunnerProfile profile)
    {
        var url = (profile.GitUrl ?? "").Trim();
        if (string.IsNullOrWhiteSpace(url))
        {
            LocBox.Show("No repository address is set for this runner yet.", "Runners", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (url.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
            url = url[..^4];
        // Only an https repository address is handed to the shell, never a file path or another scheme.
        if (RunnerService.ProblemWithGitUrl(url) is { } problem)
        {
            LocBox.Show("This runner's URL cannot be opened. " + problem, "Runners", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not open browser: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Keeps a runner card in step with what is on disk after an install or delete (its colour and its
    /// launch-options gear). Only the installed / not installed change is made: any other state the
    /// startup health check set (an update, a broken repository) is left as it is.
    /// </summary>
    private void SyncCardInstallState(RunnerProfile profile, bool installed, bool updateAvailable = false, bool checkedUpstream = false)
    {
        var before = profile.HealthState;
        if (!installed && before != RunnerHealthState.NotInstalled && before != RunnerHealthState.Broken)
            profile.HealthState = RunnerHealthState.NotInstalled;
        else if (installed && before == RunnerHealthState.NotInstalled)
            profile.HealthState = updateAvailable ? RunnerHealthState.UpdateAvailable : RunnerHealthState.UpToDate;
        else if (installed && checkedUpstream && before == RunnerHealthState.UpdateAvailable && !updateAvailable)
            profile.HealthState = RunnerHealthState.UpToDate;   // it was updated: the yellow card turns green again

        if (profile.HealthState != before && Selected?.Id == profile.Id) UpdateRunnerLegendAndButtons(profile);
    }

    private async Task<bool> CanCheckRunnerUpdatesAsync()
    {
        if (_gitAvailability is null || _gitAvailability.IsCompleted)
            _gitAvailability = DependencyService.IsCommandAvailableAsync("git.exe");

        var available = await _gitAvailability;
        if (!available && !_reportedMissingGit)
            Log("[!] Git is unavailable. Install Git or add it to PATH, then reopen SimpLoaderVI to check for runner updates.");

        _reportedMissingGit = !available;
        return available;
    }

    /// <summary>Shows the installed version and whether a newer one exists upstream.</summary>
    /// <summary>Restore previous build shows only when the selected runner has a kept previous build.</summary>
    private void UpdateRestorePreviousButton()
    {
        var previous = Selected is { } p ? RunnerService.PreviousExe(p) : null;
        RestorePreviousButton.Visibility = previous != null ? Visibility.Visible : Visibility.Collapsed;
        if (previous != null && Selected is { } profile)
        {
            var version = RunnerService.PreviousVersion(profile);
            RestorePreviousButton.ToolTip = Localizer.T("Goes back to the build before the last update. The current build is kept, so this can be undone the same way.")
                + (version.Length > 0 ? "\n" + Localizer.T("Previous build") + ": " + version : "");
        }
    }

    private async void RestorePreviousBuild_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || RunnerService.PreviousExe(profile) == null) return;
        if (RefuseWhileStorageWorkActive("Restoring the previous build") || RefusePinned(profile.Id)) return;
        var previousVersion = RunnerService.PreviousVersion(profile);
        if (LocBox.Show(string.Format(Localizer.T("Go back to {0}'s previous build?"), profile.Name)
                + (previousVersion.Length > 0 ? "\n\n" + Localizer.T("Previous build") + ": " + previousVersion : "")
                + "\n\n" + Localizer.T("The current build is kept in its place, so this can be undone the same way."),
                "Restore previous build", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        try
        {
            // Through the operation queue like install and build: it waits its turn, can be cancelled before the swap
            // and is recorded in operation history.
            await QueueOperationAsync("runner:" + profile.Id, "Restore previous build: " + profile.Name, () => RunnerDefinition(profile), async ct =>
            {
                SetBusy(true);
                try
                {
                    if (RefusePinned(profile.Id)) return;
                    if (!await BackupSavesForProfileAsync(profile, Log, ct)) return;
                    ct.ThrowIfCancellationRequested();
                    var current = BuiltVersion(profile) ?? "";
                    var restored = await Task.Run(() => RunnerService.RestorePreviousBuild(profile, current));
                    _config.InstalledVersions[profile.Id] = restored.Length > 0 ? restored : "unknown";
                    _configService.SaveInBackground(_config);
                    _operations.ReportResult(true);
                    Log(string.Format(Localizer.T("{0}: the previous build is back in use."), profile.Name) + (restored.Length > 0 ? " (" + restored + ")" : ""));
                }
                finally { SetBusy(false); }
            });
        }
        catch (Exception ex)
        {
            Log("ERROR: " + ex.Message);
            LocBox.Show(string.Format(Localizer.T("Could not restore {0}'s previous build: {1}"), profile.Name, ex.Message), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        await RefreshVersionAsync();
        await CheckAllRunnersHealthAsync();
    }

    private async Task RefreshVersionAsync()
    {
        RefreshInstalledNavigation();
        var ticket = ++_refreshCounter;   // ignore results if the selection changed meanwhile
        UpdateRestorePreviousButton();

        if (Selected is not { } profile)
        {
            VersionText.Text = "Emulator version: -";
            SetStatus("", "MutedBrush");
            return;
        }

        if (profile.IsNativeRepository)
        {
            NativePackages.Manifest? runtime;
            try { runtime = NativePackages.Read(profile); }
            catch (Exception ex) { VersionText.Text = "Runtime needs attention"; SetStatus(ex.Message, "WarningBrush"); return; }
            var installed = NativePackages.ActiveExe(profile) != null;
            VersionText.Text = !installed ? "No complete native runtime installed" : runtime!.Version + " — " + runtime.Asset;
            profile.HealthState = !installed ? RunnerHealthState.NotInstalled : RunnerHealthState.Unknown;
            UpdateRunnerLegendAndButtons(profile); UpdateSourceButton.Visibility = Visibility.Visible;
            InstallButton.Content = "Install runtime / update";
            SetStatus(!installed ? "Install a complete Windows ZIP; a bare source-built exe or missing runtime files cannot launch." : "Use this runner's page to choose and configure its packaged launcher.", "MutedBrush");
            return;
        }
        try
        {
            var gitAvailable = await CanCheckRunnerUpdatesAsync();
            if (ticket != _refreshCounter) return;
            if (!gitAvailable)
            {
                VersionText.Text = RunnerInstalled(profile)
                    ? "Emulator version: " + (BuiltVersion(profile) ?? "unknown")
                    : "Emulator version: not installed";
                SetStatus("Git is unavailable", "MutedBrush");
                return;
            }

            if (!RunnerInstalled(profile))
            {
                var source = await _runners.GetSourceVersionAsync(profile);
                if (ticket != _refreshCounter) return;
                if (source != "")
                {
                    VersionText.Text = $"Source: {source} · not built yet";
                    SetStatus("Downloaded, not built", "WarningBrush");
                }
                else
                {
                    VersionText.Text = "Emulator version: not installed";
                    SetStatus("Not installed", "MutedBrush");
                }
                SyncCardInstallState(profile, installed: false);
                return;
            }

            var version = await _runners.GetInstalledVersionAsync(profile);
            if (ticket != _refreshCounter) return;
            var built = BuiltVersion(profile);
            var needsBuild = built != null && version != "" && !string.Equals(built, version, StringComparison.OrdinalIgnoreCase);
            VersionText.Text = needsBuild
                ? $"Source: {version} · built: {built}"
                : "Emulator version: " + (version == "" ? "unknown" : version);
            SetStatus("Checking for updates...", "MutedBrush");

            var status = await _runners.CheckForUpdateAsync(profile);
            if (ticket != _refreshCounter) return;
            SyncCardInstallState(profile, installed: true,
                updateAvailable: status == UpdateStatus.UpdateAvailable || needsBuild,
                checkedUpstream: status != UpdateStatus.Unknown);

            switch (status)
            {
                case UpdateStatus.UpToDate when needsBuild:
                    SetStatus("Source newer than build", "WarningBrush");
                    break;
                case UpdateStatus.UpToDate:
                    SetStatus("Up to date", "SuccessBrush");
                    break;
                case UpdateStatus.UpdateAvailable:
                    SetStatus("New update available", "WarningBrush");
                    break;
                default:
                    SetStatus("Could not check for updates", "MutedBrush");
                    break;
            }
        }
        catch
        {
            if (ticket == _refreshCounter) SetStatus("Could not check for updates", "MutedBrush");
        }
    }

    /// <summary>The short revision this runner was last built from, or null if the launcher does not know.</summary>
    private string? BuiltVersion(RunnerProfile profile) =>
        _config.InstalledVersions.TryGetValue(profile.Id, out var v) && !string.IsNullOrWhiteSpace(v) ? v : null;

    private bool IsMissingCustomUrl(RunnerProfile? profile) =>
        profile != null &&
        IsCustomId(profile.Id) &&
        string.IsNullOrWhiteSpace(CustomUrl(profile.Id));

    private void ResetOperationProgress()
    {
        Interlocked.Exchange(ref _pendingProgress, null);
        OperationPhase.Text = "";
        Progress.ToolTip = null;
        Progress.Value = 0;
    }

    private void SetBusy(bool busy)
    {
        _mainBusy = busy;
        RefreshDedicatedRunnerState();
        if (busy) ShowActivity();
        var isBroken = Selected?.HealthState == RunnerHealthState.Broken;
        var missingCustom = IsMissingCustomUrl(Selected);
        UpdateSourceButton.IsEnabled = !isBroken && !missingCustom;
        InstallButton.IsEnabled = !isBroken && !missingCustom;
        LaunchButton.IsEnabled = !busy && !missingCustom;
        RunnerBox.IsEnabled = true;
        RestorePreviousButton.IsEnabled = !busy;
        ResetOperationProgress();
        Progress.IsIndeterminate = busy;
    }

    /// <summary>Switches the Launch button between "Launch game" and "Stop game" and locks the rest of the UI.</summary>
    private void SetLaunchUi(bool active)
    {
        RefreshDedicatedRunnerState();
        var isBroken = Selected?.HealthState == RunnerHealthState.Broken;
        var missingCustom = IsMissingCustomUrl(Selected);
        LaunchButton.Content = active ? "■  Stop game" : "▶  Launch game";
        LaunchButton.IsEnabled = active || !missingCustom;   // while active this is the Stop button, so it must stay clickable
        UpdateSourceButton.IsEnabled = !active && !isBroken && !missingCustom;
        InstallButton.IsEnabled = !active && !isBroken && !missingCustom;
        RestorePreviousButton.IsEnabled = !active;
        RunnerBox.IsEnabled = !active;
        ResetOperationProgress();
        Progress.IsIndeterminate = active;
    }

    private void EndLaunch(CancellationTokenSource cts)
    {
        if (!ReferenceEquals(_launchCts, cts)) return;   // already ended
        ClearNowPlaying(cts);
        _launchCts = null;
        _launchProfile = null;
        var finished = _runningProcess;
        _runningProcess = null;
        SetLogInputSender(null);
        cts.Dispose();
        // The process has exited (or never started) by now: its exit code was already logged, so its handle can go.
        try { finished?.Dispose(); } catch (InvalidOperationException) { }
        SetLaunchUi(false);
    }

    /// <summary>
    /// Works at any time after Launch was clicked: while the game runs.
    /// Stops the game and any leftover process of the runner's exe (e.g. darner.exe).
    /// </summary>
    private async void StopGame()
    {
        var cts = _launchCts;
        var profile = _launchProfile;
        if (cts == null) return;

        Log("Stopping...");
        LaunchButton.IsEnabled = false;   // prevent double clicks until the launch has fully ended

        try { cts.Cancel(); } catch (ObjectDisposedException) { }

        // Asked to close first (the runtime saves its shader cache and state), force-stopped after a bounded wait.
        // Only the process tree this launcher started is owned. Matching another exe's path is not ownership.
        if (_runningProcess is { } process)
        {
            try { await OwnedProcessStop.StopAsync(process, OwnedProcessStop.DefaultGrace, Log); }
            catch (Exception ex) when (ex is InvalidOperationException or ObjectDisposedException or System.ComponentModel.Win32Exception) { /* already exited */ }
        }

        Log("Stopped.");
        EndLaunch(cts);
    }

    // Each health check gets a number; a check that was overtaken by a newer one (a second install, a folder
    // change) is stopped and its late answers are not shown over the newer ones.
    private int _healthGeneration;
    private CancellationTokenSource? _healthCts;

    private async Task CheckAllRunnersHealthAsync()
    {
        if (Paths.IsReview) return;
        var gitAvailable = await CanCheckRunnerUpdatesAsync();

        var generation = ++_healthGeneration;
        _healthCts?.Cancel();
        var cts = new CancellationTokenSource();
        _healthCts = cts;
        using var limiter = new SemaphoreSlim(3);
        var tasks = _launchProfiles.ToArray().Select(async p =>
        {
            try
            {
                await limiter.WaitAsync(cts.Token);
                try
                {
            var state = gitAvailable ? await _runners.CheckHealthAsync(p, cts.Token) : RunnerHealthState.Unknown;
            // Source already updated but not built yet: show it like an update (yellow).
            if (state == RunnerHealthState.UpToDate && BuiltVersion(p) is { } built)
            {
                var source = await _runners.GetSourceVersionAsync(p, cts.Token);
                if (source != "" && !string.Equals(source, built, StringComparison.OrdinalIgnoreCase))
                    state = RunnerHealthState.UpdateAvailable;
            }
            // This continues on the window's thread (no Dispatcher call needed).
            if (generation != _healthGeneration) return;
            p.HealthState = state;
            if (Selected?.Id == p.Id)
                UpdateRunnerLegendAndButtons(p);
                }
                finally { limiter.Release(); }
            }
            catch (OperationCanceledException) { }
        });
        try { await Task.WhenAll(tasks); }
        finally
        {
            if (ReferenceEquals(_healthCts, cts)) _healthCts = null;
            cts.Dispose();
        }
        if (generation == _healthGeneration) ShowPortLibraryState();
    }

    private void UpdateRunnerLegendAndButtons(RunnerProfile? profile)
    {
        if (profile == null)
        {
            RunnerColorLegendText.Text = "Please select a runner";
            UpdateSourceButton.IsEnabled = false;
            InstallButton.IsEnabled = false;
            return;
        }

        var review = _config.ReviewBeforeBuild;
        RunnerColorLegendText.Text = profile.HealthState switch
        {
            RunnerHealthState.UpToDate => "Green: Runner is installed and up to date.",
            RunnerHealthState.Broken => "Repository unavailable",
            RunnerHealthState.Unknown => "Update status unknown. Local files can still be used.",
            RunnerHealthState.UpdateAvailable => review
                ? "Yellow: New source upstream (Update Source), or downloaded but not built yet (Build)."
                : "Yellow: Runner is installed, but an update is available.",
            _ => review ? "Black: Runner is not built yet." : "Black: Runner is not installed yet."
        };

        LaunchButton.Content = profile.IsNativeRepository ? "▶  Launch game" : _launchCts != null ? "■  Stop game" : "▶  Launch game";
        var missingCustom = IsMissingCustomUrl(profile);
        var enabled = profile.HealthState != RunnerHealthState.Broken && (!_mainBusy || _operations.HasWork) && _launchCts == null && !missingCustom;
        UpdateSourceButton.IsEnabled = enabled;
        InstallButton.IsEnabled = enabled;
        LaunchButton.IsEnabled = _launchCts != null || (!_mainBusy && !missingCustom);
    }

    private void BrowseFolder_Click(object sender, RoutedEventArgs e)
    {
        var dlg = StartIn(new OpenFolderDialog { Title = Localizer.T("Select the game folder") }, _config.GameFolder);
        if (dlg.ShowDialog() == true)
        {
            GameFolderBox.Text = _config.GameFolder = dlg.FolderName;
            _configService.SaveInBackground(_config);
            UpdateMissingPathsBanner();
        }
    }

    /// <summary>
    /// One step from the Runners page: pick the game folder; the game exe in it (game_scarlett_master.exe, or the only
    /// exe there) is chosen too. If it cannot be told, the exe picker opens in that folder.
    /// </summary>
    private void ChooseGameFolder_Click(object sender, RoutedEventArgs e)
    {
        var dlg = StartIn(new OpenFolderDialog { Title = Localizer.T("Select the game folder") }, _config.GameFolder);
        if (dlg.ShowDialog(this) != true) return;
        var folder = dlg.FolderName;
        GameFolderBox.Text = _config.GameFolder = folder;
        var exe = FindGameExe(folder);
        if (exe != null) GameExeBox.Text = _config.GameExe = exe;
        _configService.SaveInBackground(_config);
        UpdateMissingPathsBanner();
        if (exe == null) BrowseExe_Click(sender, e);
        else Log("Game exe: " + exe);
    }

    private static string? FindGameExe(string folder)
    {
        try
        {
            var known = Path.Combine(folder, GameExe.KnownName);
            if (File.Exists(known) && GameExe.Problem(known) == null) return known;
            // Otherwise the only exe there that could be the game: runners and 32-bit tools are left out.
            var exes = Directory.GetFiles(folder, "*.exe", SearchOption.TopDirectoryOnly)
                .Where(f => GameExe.Problem(f) == null)
                .ToList();
            return exes.Count == 1 ? exes[0] : null;
        }
        catch { return null; }
    }

    private void BrowseExe_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = Localizer.T("Select the game exe (Game.exe)"),
            Filter = "Game executable (*.exe)|*.exe|All files|*.*"
        };
        if (!string.IsNullOrWhiteSpace(_config.GameFolder) && Directory.Exists(_config.GameFolder))
            dlg.InitialDirectory = _config.GameFolder;

        if (dlg.ShowDialog() == true)
        {
            if (GameExe.Problem(dlg.FileName) is { } problem)
            {
                LocBox.Show(problem, "Game exe", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            GameExeBox.Text = _config.GameExe = dlg.FileName;

            // Convenience: if no folder was chosen yet, use the exe's folder.
            if (string.IsNullOrWhiteSpace(_config.GameFolder))
                GameFolderBox.Text = _config.GameFolder = Path.GetDirectoryName(dlg.FileName) ?? "";

            _configService.SaveInBackground(_config);
            UpdateMissingPathsBanner();
        }
    }

    private async void UpdateSource_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || RefusePinned(profile.Id)) return;
        if (!ConfirmSourceOperation(profile, build: false) || !ConfirmTrust(profile.Id, profile.Name, profile.GitUrl)) return;
        await QueueOperationAsync("runner:" + profile.Id, "Update source: " + profile.Name, () => RunnerDefinition(profile), async ct => {
            if (RefusePinned(profile.Id)) return;
            SetBusy(true);
            try {
                if (!await _runners.UpdateSourceAsync(profile, Log, ct: ct)) throw new InvalidOperationException("Source update did not finish. Check Activity.");
                _operations.ReportResult(true);
                await RefreshVersionAsync();
            } finally { SetBusy(false); }
        });
    }

    private async void Install_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || RefusePinned(profile.Id)) return;
        if (!ConfirmGamePathsBeforeInstall(profile.Name)) return;
        if (profile.IsNativeRepository) { await InstallNativeRepositoryAsync(profile); return; }
        if (!ConfirmSourceOperation(profile, build: true) || !ConfirmTrust(profile.Id, profile.Name, profile.GitUrl)) return;
        await QueueOperationAsync("runner:" + profile.Id, "Install / build: " + profile.Name, () => RunnerDefinition(profile), async ct => {
            if (RefusePinned(profile.Id)) return;
            SetBusy(true);
            try {
                if (RunnerInstalled(profile) && !await BackupSavesForProfileAsync(profile, Log, ct)) return;
                var ok = _config.ReviewBeforeBuild ? await _runners.BuildAsync(profile, _config, Log, ct) : await _runners.InstallOrUpdateAsync(profile, _config, Log, ct);
                _configService.SaveInBackground(_config);
                if (!ok) throw new InvalidOperationException("Setup did not finish. Check Activity.");
                _operations.ReportResult(true);
                NotifyJobDone("Installing " + profile.Name, true);
                await RefreshVersionAsync();
            } finally { SetBusy(false); }
        });
    }

    private async Task<bool> BackupSavesForProfileAsync(RunnerProfile profile, Action<string> log, CancellationToken ct = default)
    {
        var key = RunnerRegistry.Key(profile);
        if (_config.RunnerDataLocations.ContainsKey(key)) {
            var saves = RegisteredFolder(key, true);
            if (!_config.BackupSavesBeforeUpdate || !Directory.Exists(saves)) return true;
            await Task.Run(() => FolderSnapshots.Create(saves, RegisteredBackupRoot(key), "Before runner update", ct), ct);
            return true;
        }
        if (profile.IsCustom) {
            if (_config.BackupSavesBeforeUpdate) log("[Saves] No saves location is registered for " + profile.Name + ". Choose its actual saves folder in Add runners to include it in automatic backups.");
            return true; // No implicit VIctory data mapping for unregistered custom sources.
        }
        return await BackupSavesBeforeUpdateAsync(AutoSaveVictory, profile.Name, log);
    }

    private void Launch_Click(object sender, RoutedEventArgs e) => RunGuarded("Starting the game", LaunchClickAsync);
    private async Task LaunchClickAsync()
    {
        // The button is "Stop game" from the first moment of the launch.
        if (_launchCts != null)
        {
            StopGame();
            return;
        }

        if (Selected is not { } profile) return;
        // A runner that is being built, or saves that are being replaced, are not used half-written; and only one game
        // runs at a time (two copies would write the same saves).
        if (RefuseWhileStorageWorkActive("Starting the game")) return;
        FlushLaunchOptionsSave();

        if (profile.IsNativeRepository)
        {
            if (!RunnerInstalled(profile)) { await InstallNativeRepositoryAsync(profile); return; }
            if (OpenInstalledRunnerPage(profile) && ActiveRunnerPage is { } page) RunnerPageAction(page, "launch");
            return;
        }

        if (!RunnerInstalled(profile))
        {
            Log(_config.ReviewBeforeBuild ? "Click 'Update Source', then 'Build' first." : "Click 'Install / Update' first.");
            return;
        }
        if (string.IsNullOrWhiteSpace(_config.GameFolder) || string.IsNullOrWhiteSpace(_config.GameExe))
        {
            UpdateMissingPathsBanner();
            Log("Game Folder and Game Exe are not selected. Please select them in Settings.");
            return;
        }

        string folder, exe;
        try
        {
            folder = Path.GetFullPath(_config.GameFolder).TrimEnd('\\') + "\\";
            exe = Path.GetFullPath(_config.GameExe);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException or System.Security.SecurityException)
        {
            UpdateMissingPathsBanner();
            Log("The Game Folder or Game Exe setting is not a valid path. Choose them again in Settings.");
            return;
        }
        if (!exe.StartsWith(folder, StringComparison.OrdinalIgnoreCase))
        {
            Log("The game exe must be inside the selected game folder.");
            return;
        }

        // Tell the player what changed before the game starts; Cancel keeps the game from starting.
        var notice = LocBox.Show(
            "Before the game starts:\n\n" +
            "• The Pipeline option no longer exists. The game already collects its cache while you play. " +
            "By the second or third time you play, the pipelines are built.\n\n" +
            "• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, " +
            "try the other Xbox Series version.\n\n" +
            "• Using each runner's recommended settings is advised. You can see the recommended settings and what " +
            "they do in Settings.",
            "Before you launch", MessageBoxButton.OKCancel, MessageBoxImage.Information);
        if (notice != MessageBoxResult.OK) return;
        if (!AcceptReviewedLaunch("source:" + profile.Id, () => SourceLaunchReview(profile), note => { OneClickStatusText.Text = note; if (ActiveRunnerPage is { } active) active.Status.Text = note; Log(note); })) return;

        var cts = new CancellationTokenSource();
        _launchCts = cts;
        _launchProfile = profile;
        var mark = BeginSession(profile.Id, BuiltVersion(profile));
        ShowActivity();
        SetLaunchUi(true);

        try
        {
            var options = _launchStore.Get(profile.Id);
            var process = await _launcher.Launch(
                profile, _config.GameFolder, _config.GameExe, Log,
                onExited: code =>
                {
                    try { Dispatcher.Invoke(() => { FinishSession(mark, cts.IsCancellationRequested ? RunnerSessionOutcome.Stopped : ExitOutcome(code)); EndLaunch(cts); }); }
                    catch { /* the window is closing */ }
                },
                ct: cts.Token,
                options: options,
                consoleMode: SelectedConsoleMode,
                gpu: SelectedGpu,
                useRecommended: _config.UseRecommended);

            // Stop was clicked just as the game process was being started: close it right away.
            if (!ReferenceEquals(_launchCts, cts))
            {
                try { process.Kill(entireProcessTree: true); } catch { /* already exited */ }
                return;
            }

            _runningProcess = process;
            SetNowPlaying(cts, profile.Name, RunnerRegistry.Key(profile), process.StartInfo.WorkingDirectory, process);
            // The log's input box writes to the game's input.
            SetLogInputSender(text =>
            {
                try
                {
                    if (!process.HasExited)
                    {
                        process.StandardInput.WriteLine(text);
                        process.StandardInput.Flush();
                    }
                }
                catch { /* the game has exited */ }
            });
            Log("Started.");
        }
        catch (OperationCanceledException)
        {
            // Stop game: StopGame() has already cleaned up and logged.
            FinishSession(mark, RunnerSessionOutcome.Stopped);
            EndLaunch(cts);
        }
        catch (Exception ex)
        {
            if (ReferenceEquals(_launchCts, cts)) Log("ERROR: " + ex.Message);
            FinishSession(mark, RunnerSessionOutcome.StartFailed);
            EndLaunch(cts);
        }
    }

    private Action<string>? _sendLogInput;

    private void SetLogInputSender(Action<string>? sender)
    {
        _sendLogInput = sender;
        Dispatcher.Invoke(() =>
        {
            if (sender != null)
                LogInputBox?.Focus();
        });
    }

    private void LogInputBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.Enter)
        {
            e.Handled = true;
            SendCurrentLogInput();
        }
    }

    private void LogInputSend_Click(object sender, RoutedEventArgs e) => SendCurrentLogInput();

    private void SendCurrentLogInput()
    {
        if (LogInputBox == null) return;
        var text = LogInputBox.Text;
        LogInputBox.Clear();
        Log($"> {text}");
        if (_sendLogInput != null) _sendLogInput(text);
        else Log("(Nothing is running that can receive this.)");
    }

}
