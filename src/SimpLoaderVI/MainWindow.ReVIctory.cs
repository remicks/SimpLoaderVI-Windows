// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Services;
using SimpLoaderVI.Models;
using Microsoft.Win32;

namespace SimpLoaderVI;

/// <summary>Local ReVIctory runner registration, launch, settings and data management.</summary>
public partial class MainWindow
{
    private const string ReVIctoryExeName = "victory.exe";

    private bool _reviBusy;
    private bool _reviRunning;
    private CancellationTokenSource? _reviCts;
    private string? _reviNote;
    private Action<string>? _reviSend;
    private readonly System.Collections.Concurrent.ConcurrentQueue<string> _reviLogQueue = new();

    private void ReVIctoryLog(string msg) => EnqueueLog(_reviLogQueue, msg);

    private string ReVIctoryExe => string.IsNullOrWhiteSpace(_config.ReVIctoryFolder) ? "" : Path.Combine(_config.ReVIctoryFolder, ReVIctoryExeName);

    private bool ReVIctoryInstalled => ReVIctoryExe != "" && File.Exists(ReVIctoryExe);

    private void UpdateReVIctoryState()
    {
        RefreshInstalledNavigation();
        if (ReVIctoryStatusText == null) return;
        var installed = ReVIctoryInstalled;
        if (_reviNote != null) ReVIctoryStatusText.Text = _reviNote;
        else if (_reviBusy) ReVIctoryStatusText.Text = Localizer.T("Working...");
        else if (_reviRunning) ReVIctoryStatusText.Text = Localizer.T("Running...");
        else ReVIctoryStatusText.Text = installed
            ? Localizer.T("Installed:") + " " + ReVIctoryExe + (string.IsNullOrEmpty(_config.ReVIctoryTag) ? "" : $" ({Localizer.T("release")} {_config.ReVIctoryTag})")
            : Localizer.T("No local victory.exe registered. Choose an existing file.");
        ReVIctoryInstallButton.IsEnabled = !_reviBusy && !_reviRunning;
        ReVIctoryInstallButton.Content = "Choose local victory.exe";
        ReVIctoryCheckButton.IsEnabled = false;
        ReVIctoryCheckButton.Visibility = Visibility.Collapsed;
        ReVIctoryPlayButton.IsEnabled = !_reviBusy && !_reviRunning && installed;
        ReVIctoryPlayArgsButton.IsEnabled = !_reviBusy && !_reviRunning && installed;
        ReVIctoryStopButton.IsEnabled = _reviRunning;
    }

    /// <summary>The asset's "digest" ("sha256:&lt;hex&gt;") as lower-case hex, or null when GitHub gives none.</summary>
    private static string? GitHubSha256(System.Text.Json.JsonElement asset)
    {
        var digest = JsonText(asset, "digest");
        return digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase) && digest.Length == 71 ? digest[7..].ToLowerInvariant() : null;
    }

    private void ReVIctoryInstall_Click(object sender, RoutedEventArgs e) => ReVIctoryCheckManual_Click(sender, e);
    private void ReVIctoryInstallLast_Click(object sender, RoutedEventArgs e) => AddRepositoryToLibrary();
    private void ReVIctoryInstallOld_Click(object sender, RoutedEventArgs e) => AddRepositoryToLibrary();
    private void ReVIctoryCheck_Click(object sender, RoutedEventArgs e) => AddRepositoryToLibrary();
    private void ReVIctoryReleases_Click(object sender, RoutedEventArgs e) => AddRepositoryToLibrary();

    private async void ReVIctoryPlay_Click(object sender, RoutedEventArgs e) => await RunReVIctoryAsync(withArguments: false);

    /// <summary>Launch With Arguments: "victory.exe run &lt;game exe&gt; --execute", with the Game Exe from Settings.</summary>
    private async void ReVIctoryPlayArgs_Click(object sender, RoutedEventArgs e) => await RunReVIctoryAsync(withArguments: true);

    /// <summary>The game exe for Launch With Arguments: the Game Exe in Settings, else game_scarlett_master.exe next to victory.exe.</summary>
    private string ReVIctoryGameExeForArgs()
    {
        if (File.Exists(_config.GameExe)) return Path.GetFullPath(_config.GameExe);
        var beside = Path.Combine(_config.ReVIctoryFolder, "game_scarlett_master.exe");
        if (File.Exists(beside)) return beside;
        return File.Exists(_config.ReVIctoryGameExe) ? _config.ReVIctoryGameExe : "";
    }

    private async Task RunReVIctoryAsync(bool withArguments)
    {
        if (!ReVIctoryInstalled || _reviRunning || _reviBusy) return;
        if (RefuseWhileStorageWorkActive("Starting ReVIctory")) return;   // also: one game at a time
        if (!RecoverReviSettingsSave()) return;
        var exe = ReVIctoryExe;
        string[] arguments = [];
        if (withArguments)
        {
            var gameExe = ReVIctoryGameExeForArgs();
            if (gameExe == "")
            {
                LocBox.Show("Launch With Arguments needs the game exe. Set the Game Exe in Settings (game_scarlett_master.exe).", "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            arguments = ["run", gameExe, "--execute"];
        }
        if (!AcceptReviewedLaunch(withArguments ? "revictory:args" : "revictory", () => ReviLaunchReview(exe, withArguments, withArguments ? arguments[1] : ""),
            note => ReVIctoryStatusText.Text = note)) return;
        var cts = new CancellationTokenSource();
        _reviCts = cts;
        _reviRunning = true;
        _reviNote = null;
        ShowActivity(2);
        UpdateReVIctoryState();
        var mark = BeginSession("revictory", _config.ReVIctoryTag);
        var outcome = RunnerSessionOutcome.StartFailed;
        var diagnosis = new LaunchDiagnosis("revictory");
        ReVIctoryLog("> " + exe + string.Concat(arguments.Select(x => x.Contains(' ') ? $" \"{x}\"" : " " + x)));
        try
        {
            // Through the log relay, so exiting the launcher never breaks victory.exe's output pipe.
            var code = await LaunchService.RunRelayedAsync(
                exe, LogRelay.JoinArguments(arguments), Path.GetDirectoryName(exe)!, LaunchService.ReVIctoryLogPath, line => { diagnosis.Observe(line); ReVIctoryLog(line); },
                send => { _reviSend = send; SetNowPlaying(cts, "ReVIctory", AutoSaveReVIctory, FolderOf(exe)); },
                cts.Token);
            // Like Darner: the exit goes to the log; the status line keeps showing what is installed.
            outcome = ExitOutcome(code);
            ReVIctoryLog("victory.exe: " + diagnosis.Explain(code));
        }
        catch (OperationCanceledException)
        {
            outcome = RunnerSessionOutcome.Stopped;
            ReVIctoryLog(Localizer.T("Stopped."));
        }
        catch (Exception ex)
        {
            _reviNote = "ERROR: " + ex.Message;
            ReVIctoryLog(_reviNote);
        }
        finally
        {
            FinishSession(mark, outcome);
            ClearNowPlaying(cts);
            _reviSend = null;
            _reviCts = null;
            cts.Dispose();
            _reviRunning = false;
            UpdateReVIctoryState();
        }
    }

    private void ReVIctoryStop_Click(object sender, RoutedEventArgs e) => _reviCts?.Cancel();

    private void ShowReVIctoryLog_Click(object sender, RoutedEventArgs e) => ShowActivity(2);

    private void ReVIctoryInputBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != System.Windows.Input.Key.Enter) return;
        e.Handled = true;
        SendReVIctoryInput();
    }

    private void ReVIctorySend_Click(object sender, RoutedEventArgs e) => SendReVIctoryInput();

    /// <summary>The input line works at any time; it reaches victory.exe only while it is running.</summary>
    private void SendReVIctoryInput()
    {
        var text = ReVIctoryInputBox.Text;
        ReVIctoryInputBox.Clear();
        ReVIctoryLog($"> {text}");
        if (_reviSend != null) _reviSend(text);
        else ReVIctoryLog("(victory.exe is not running, so nothing received this.)");
    }

    // ---- Gear menu (upstream 2.2.8) ----

    /// <summary>ReVIctory's own home: %LOCALAPPDATA%\revictory (settings, cache, saves). A known game home in SafeStorage.</summary>
    private static string ReVIctoryHome() => Path.Combine(SimpLoaderVI.Services.Paths.LocalData, "revictory");

    private void ReVIctoryGear_Click(object sender, RoutedEventArgs e) => OpenMenu(ReVIctoryGearMenu, ReVIctoryGearButton);

    /// <summary>Registers an existing local victory.exe without remote metadata or acquisition.</summary>
    private void ReVIctoryCheckManual_Click(object sender, RoutedEventArgs e)
    {
        ReVIctoryGearMenu.IsOpen = false;
        if (_reviBusy || _reviRunning || RefuseWhileStorageWorkActive("Choosing a local runner")) return;
        var dlg = new OpenFileDialog
        {
            Title = Localizer.T("Choose the victory.exe you added yourself"),
            Filter = "victory.exe|victory.exe",
            CheckFileExists = true,
            InitialDirectory = Directory.Exists(_config.ReVIctoryFolder) ? _config.ReVIctoryFolder : Directory.Exists(_config.GameFolder) ? _config.GameFolder : ""
        };
        if (dlg.ShowDialog(this) != true || _reviBusy || _reviRunning || RefuseWhileStorageWorkActive("Choosing a local runner")) return;
        var path = Path.GetFullPath(dlg.FileName);
        if (!File.Exists(path) || !string.Equals(Path.GetFileName(path), ReVIctoryExeName, StringComparison.OrdinalIgnoreCase))
        {
            LocBox.Show("Choose an existing victory.exe.", "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var previousFolder = _config.ReVIctoryFolder;
        var previousTag = _config.ReVIctoryTag;
        var wasInLibrary = InLibrary(InstalledRunnerLibrary.ReVIctoryKey);
        _config.ReVIctoryFolder = Path.GetDirectoryName(path)!;
        _config.ReVIctoryTag = "unknown";
        IncludeInLibrary(InstalledRunnerLibrary.ReVIctoryKey);
        if (!_configService.Save(_config))
        {
            _config.ReVIctoryFolder = previousFolder;
            _config.ReVIctoryTag = previousTag;
            if (!wasInLibrary) _config.LibraryRunners!.Remove(InstalledRunnerLibrary.ReVIctoryKey);
            LocBox.Show("Could not save the local runner: " + _configService.LastSaveError, "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        _reviNote = null;
        ReVIctoryLog("Local victory.exe registered. Publisher version not checked.");
        ApplyRegistryDataProtection();
        UpdateReVIctoryState();
        OpenLibraryEntry(InstalledRunnerLibrary.ReVIctoryKey);
    }

    /// <summary>Gear > Delete victory.exe in folder: removes only victory.exe (and a leftover download) from that folder.</summary>
    private void ReVIctoryDeleteExe_Click(object sender, RoutedEventArgs e)
    {
        ReVIctoryGearMenu.IsOpen = false;
        if (_reviBusy || _reviRunning)
        {
            LocBox.Show("Stop the game before deleting victory.exe.", "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var exe = ReVIctoryExe;
        if (exe == "" || !File.Exists(exe))
        {
            LocBox.Show("There is no victory.exe to delete yet. Choose an existing local file first.", "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (LocBox.Show("Delete victory.exe from " + Path.GetDirectoryName(exe) + "?\n\nYour game files stay. Choose another existing local file to use ReVIctory again.",
                "ReVIctory", MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK)
            return;
        try
        {
            File.Delete(exe);
            if (File.Exists(exe + ".part")) File.Delete(exe + ".part");
            _config.ReVIctoryTag = "";
            _configService.SaveInBackground(_config);
            ReVIctoryLog("Deleted " + exe + ".");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LocBox.Show("Could not delete victory.exe: " + ex.Message, "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        UpdateReVIctoryState();
    }

    /// <summary>Gear > Delete everything about ReVIctory: victory.exe and %LOCALAPPDATA%\revictory, after a confirmation.</summary>
    private async void ReVIctoryDeleteAll_Click(object sender, RoutedEventArgs e)
    {
        ReVIctoryGearMenu.IsOpen = false;
        if (_reviBusy || _reviRunning)
        {
            LocBox.Show("Stop the game before deleting ReVIctory.", "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (RefuseWhileStorageWorkActive("Deleting ReVIctory")) return;
        var home = ReVIctoryHome();
        var exe = ReVIctoryExe;
        var hasExe = exe != "" && (File.Exists(exe) || File.Exists(exe + ".part"));
        if (!hasExe && !Directory.Exists(home))
        {
            LocBox.Show("There is nothing to delete yet. Choose an existing local file first.", "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (Directory.Exists(home) && SafeStorage.ProblemWithGameDataDelete(home) is { } problem)
        {
            LocBox.Show("ReVIctory's folder " + home + " cannot be deleted from here: " + problem, "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (LocBox.Show("This permanently deletes victory.exe and the whole folder " + home +
                ", including its settings, cache and saves. It cannot be undone. Continue?",
                "ReVIctory", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var keepSaves = Directory.Exists(home) ? AskKeepSavesBeforeDelete("ReVIctory", home) : false;
        if (keepSaves == null) return;
        if (RefuseWhileStorageWorkActive("Deleting ReVIctory")) return;

        _reviBusy = true;
        UpdateReVIctoryState();
        try
        {
            // The copy comes first: when it fails, nothing is deleted.
            if (keepSaves == true && await Task.Run(() => SaveBackups.CopyBeforeDelete(home, DeletedSavesFolder, "revictory", DateTime.Now)) is { } copy)
                ReVIctoryLog("Saves copied to " + copy + " before deleting.");
            if (hasExe)
            {
                if (File.Exists(exe)) File.Delete(exe);
                if (File.Exists(exe + ".part")) File.Delete(exe + ".part");
            }
            await Task.Run(() => SafeStorage.DeleteGameData(home));
            ReVIctoryLog("Deleted victory.exe and " + home + ".");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException)
        {
            LocBox.Show("Could not delete everything about ReVIctory: " + ex.Message, "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            if (!ReVIctoryInstalled) _config.ReVIctoryTag = "";
            _configService.SaveInBackground(_config);
            _reviBusy = false;
            UpdateReVIctoryState();
        }
    }
}
