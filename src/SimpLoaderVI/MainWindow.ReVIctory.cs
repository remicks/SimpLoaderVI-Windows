// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Services;
using SimpLoaderVI.Models;
using Microsoft.Win32;

namespace SimpLoaderVI;

/// <summary>
/// ReVIctory (github.com/ReTerryDavis/ReVIctory), a sub-page of Launch next to Darner. Install downloads
/// victory.exe from a release into the Game Folder set in Settings (https, size-limited, checked against the SHA-256
/// GitHub publishes for the file). ReVIctory Launcher starts victory.exe with no arguments (as upstream 2.2.8 does);
/// Launch With Arguments starts "victory.exe run &lt;game exe&gt; --execute". Output and an input line are in the
/// Activity panel's ReVIctory tab. The gear menu checks a hand-placed victory.exe and deletes it or everything about
/// ReVIctory. Adapted from isaac-btw/AmericasLauncher (MainWindow.ReVIctory.cs).
/// </summary>
public partial class MainWindow
{
    private const string ReVIctoryRepo = "ReTerryDavis/ReVIctory";
    private const string ReVIctoryExeName = "victory.exe";
    private const long ReVIctoryMaxBytes = 512L * 1024 * 1024;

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
            : Localizer.T("Not installed yet. Click Install.");
        ReVIctoryInstallButton.IsEnabled = !_reviBusy && !_reviRunning;
        ReVIctoryCheckButton.IsEnabled = !_reviBusy && installed;
        ReVIctoryPlayButton.IsEnabled = !_reviBusy && !_reviRunning && installed;
        ReVIctoryPlayArgsButton.IsEnabled = !_reviBusy && !_reviRunning && installed;
        ReVIctoryStopButton.IsEnabled = _reviRunning;
    }

    private static async Task<System.Text.Json.JsonElement> GetReVIctoryApiAsync(string path)
    {
        using var doc = System.Text.Json.JsonDocument.Parse(await DownloadService.GetApiTextAsync($"https://api.github.com/repos/{ReVIctoryRepo}/{path}"));
        return doc.RootElement.Clone();
    }

    /// <summary>The victory.exe asset of a release: its https address and the SHA-256 GitHub publishes ("" when none).</summary>
    private static (string Url, string? Sha256) ReVIctoryAsset(System.Text.Json.JsonElement release)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != System.Text.Json.JsonValueKind.Array) return ("", null);
        foreach (var asset in assets.EnumerateArray())
            if (string.Equals(JsonText(asset, "name"), ReVIctoryExeName, StringComparison.OrdinalIgnoreCase))
                return (JsonText(asset, "browser_download_url"), GitHubSha256(asset));
        return ("", null);
    }

    /// <summary>The asset's "digest" ("sha256:&lt;hex&gt;") as lower-case hex, or null when GitHub gives none.</summary>
    private static string? GitHubSha256(System.Text.Json.JsonElement asset)
    {
        var digest = JsonText(asset, "digest");
        return digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase) && digest.Length == 71 ? digest[7..].ToLowerInvariant() : null;
    }

    private static async Task<List<(string Tag, string Url, string? Sha256, bool Prerelease)>> ReVIctoryReleasesAsync()
    {
        var releases = await GetReVIctoryApiAsync("releases?per_page=30");
        var list = new List<(string Tag, string Url, string? Sha256, bool Prerelease)>();
        if (releases.ValueKind != System.Text.Json.JsonValueKind.Array) return list;
        foreach (var release in releases.EnumerateArray())
        {
            if (release.TryGetProperty("draft", out var draft) && draft.ValueKind == System.Text.Json.JsonValueKind.True) continue;
            var tag = JsonText(release, "tag_name");
            var (url, sha) = ReVIctoryAsset(release);
            if (tag.Length == 0 || url.Length == 0) continue;
            var pre = release.TryGetProperty("prerelease", out var p) && p.ValueKind == System.Text.Json.JsonValueKind.True;
            list.Add((tag, url, sha, pre));
        }
        return list;
    }

    private void ReVIctoryInstall_Click(object sender, RoutedEventArgs e) => OpenMenu(ReVIctoryInstallMenu, ReVIctoryInstallButton);

    private async void ReVIctoryInstallLast_Click(object sender, RoutedEventArgs e)
    {
        ReVIctoryInstallMenu.IsOpen = false;
        await ReVIctoryInstallAsync(null);
    }

    /// <summary>Other versions: lists the releases with a victory.exe and installs the one picked.</summary>
    private async void ReVIctoryInstallOld_Click(object sender, RoutedEventArgs e)
    {
        ReVIctoryInstallMenu.IsOpen = false;
        if (_reviBusy || _reviRunning) return;
        _reviBusy = true;
        _reviNote = Localizer.T("Loading releases...");
        UpdateReVIctoryState();
        List<(string Tag, string Url, string? Sha256, bool Prerelease)> releases;
        try { releases = await ReVIctoryReleasesAsync(); }
        catch (Exception ex)
        {
            _reviNote = Localizer.T("Could not load the ReVIctory releases:") + " " + ex.Message;
            return;
        }
        finally
        {
            _reviBusy = false;
            UpdateReVIctoryState();
        }
        _reviNote = null;
        UpdateReVIctoryState();

        if (releases.Count == 0)
        {
            LocBox.Show("No releases with a victory.exe were found.", "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var win = NewDialog("Install an older version", 520, 560);
        var list = new StackPanel();
        foreach (var release in releases)
        {
            var installed = string.Equals(release.Tag, _config.ReVIctoryTag, StringComparison.OrdinalIgnoreCase);
            var label = release.Tag + (release.Prerelease ? "  " + Localizer.T("(experimental)") : "") + (installed ? "  " + Localizer.T("(installed)") : "");
            var button = new Button
            {
                Content = label,
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6),
                ToolTip = release.Tag
            };
            button.Click += async (_, _) =>
            {
                win.Close();
                await ReVIctoryInstallAsync((release.Tag, release.Url, release.Sha256));
            };
            list.Children.Add(button);
        }
        var scroll = new ScrollViewer { Content = list, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new UIElement[] { Txt(Localizer.T("Choose a ReVIctory release to download:"), 14, "#F8FAFC"), scroll }, close);
        win.ShowDialog();
    }

    /// <summary>Downloads victory.exe into the Game Folder (set in Settings), next to the game files.</summary>
    private Task ReVIctoryInstallAsync((string Tag, string Url, string? Sha256)? picked) => QueueOperationAsync("runner:revictory", "Install ReVIctory", () => _config.GameFolder + "|" + _config.ReVIctoryFolder, async ct => {
        if (RefusePinned("revictory")) return;
        ct.ThrowIfCancellationRequested();
        await ReVIctoryInstallAsyncCore(picked);
    });

    private async Task ReVIctoryInstallAsyncCore((string Tag, string Url, string? Sha256)? picked)
    {
        if (_reviBusy || _reviRunning) return;
        if (RefuseWhileStorageWorkActive("Installing ReVIctory")) return;
        _reviBusy = true;
        UpdateReVIctoryState();
        try
        {
            if (!ConfirmTrust(TrustReVIctory, "ReVIctory", "https://github.com/" + ReVIctoryRepo)) return;
            if (ReVIctoryInstalled && !await BackupSavesBeforeUpdateAsync(AutoSaveReVIctory, "ReVIctory", ReVIctoryLog)) return;
            if (string.IsNullOrWhiteSpace(_config.GameFolder) || !Directory.Exists(_config.GameFolder))
            {
                LocBox.Show("Set the Game Folder in Settings first. victory.exe is downloaded into it.", "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var folder = Path.GetFullPath(_config.GameFolder);
            var target = Path.Combine(folder, ReVIctoryExeName);
            _reviBusy = true;
            _reviNote = Localizer.T("Downloading victory.exe...");
            UpdateReVIctoryState();
            try
            {
                string tag, url;
                string? sha256;
                if (picked is { } p) (tag, url, sha256) = p;
                else
                {
                    var release = await GetReVIctoryApiAsync("releases/latest");
                    tag = JsonText(release, "tag_name");
                    (url, sha256) = ReVIctoryAsset(release);
                    if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException(Localizer.T("The newest release has no victory.exe."));
                }
                if (sha256 == null) ReVIctoryLog($"Release {tag} publishes no SHA-256 for victory.exe: the download is size-checked only.");
                await DownloadPrebuiltAsync("revictory", _config.ReVIctoryTag, url, target, ReVIctoryMaxBytes, s => ReVIctoryStatusText.Text = Localizer.T("Downloading victory.exe...") + " " + s, sha256);

                _config.ReVIctoryFolder = folder;
                _config.ReVIctoryTag = tag;
                _configService.SaveInBackground(_config);
                ReVIctoryLog($"Installed victory.exe {tag} in {folder}.");
                _reviNote = null;
                NotifyJobDone(string.Format(Localizer.T("Installing {0}"), "ReVIctory"), true);
            }
            catch (Exception ex)
            {
                _reviNote = Localizer.T("Install failed:") + " " + ex.Message;
                NotifyJobDone(string.Format(Localizer.T("Installing {0}"), "ReVIctory"), false);
                throw;
            }
            finally
            {
                _reviBusy = false;
                UpdateReVIctoryState();
            }
        }
        finally { _reviBusy = false; UpdateReVIctoryState(); }
    }

    private async void ReVIctoryCheck_Click(object sender, RoutedEventArgs e)
    {
        DownloadService.RequestMetadataRefresh();
        if (_reviBusy || _reviRunning) return;
        _reviBusy = true;
        _reviNote = Localizer.T("Checking for updates...");
        UpdateReVIctoryState();
        try
        {
            var tag = JsonText(await GetReVIctoryApiAsync("releases/latest"), "tag_name");
            _reviNote = tag.Length == 0 ? Localizer.T("Could not read the latest release.")
                : string.IsNullOrEmpty(_config.ReVIctoryTag) ? Localizer.T("Latest release:") + $" {tag}. " + Localizer.T("Click Install to download it.")
                : string.Equals(tag, _config.ReVIctoryTag, StringComparison.OrdinalIgnoreCase) ? Localizer.T("Up to date") + $" ({tag})."
                : !ReleaseVersions.IsUpdate(_config.ReVIctoryTag, tag) ? string.Format(Localizer.T("Up to date: you have {0}, which is newer than the latest release {1}."), _config.ReVIctoryTag, tag)
                : Localizer.T("Update available:") + $" {_config.ReVIctoryTag} -> {tag}. " + Localizer.T("Click Install to update.");
        }
        catch (Exception ex)
        {
            _reviNote = Localizer.T("Could not check for updates:") + " " + ex.Message;
        }
        finally
        {
            _reviBusy = false;
            UpdateReVIctoryState();
        }
    }

    private void ReVIctoryReleases_Click(object sender, RoutedEventArgs e) => OpenSite($"https://github.com/{ReVIctoryRepo}/releases");

    /// <summary>ReVIctory Launcher: starts victory.exe in its folder with no arguments.</summary>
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
                send => { _reviSend = send; },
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

    /// <summary>Gear > Check manually added exe: a victory.exe put in place by hand. Its release is found by SHA-256.</summary>
    private async void ReVIctoryCheckManual_Click(object sender, RoutedEventArgs e)
    {
        ReVIctoryGearMenu.IsOpen = false;
        if (_reviBusy || _reviRunning)
        {
            LocBox.Show("Wait until victory.exe has finished.", "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var dlg = new OpenFileDialog
        {
            Title = Localizer.T("Choose the victory.exe you added yourself"),
            Filter = "victory.exe|victory.exe",
            InitialDirectory = Directory.Exists(_config.ReVIctoryFolder) ? _config.ReVIctoryFolder : Directory.Exists(_config.GameFolder) ? _config.GameFolder : ""
        };
        if (dlg.ShowDialog(this) != true) return;
        var path = dlg.FileName;
        if (!string.Equals(Path.GetFileName(path), ReVIctoryExeName, StringComparison.OrdinalIgnoreCase))
        {
            LocBox.Show("The file must be victory.exe.", "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _reviBusy = true;
        _reviNote = Localizer.T("Checking victory.exe against all releases...");
        UpdateReVIctoryState();
        var tag = "unknown";
        string? problem = null;
        try
        {
            var hash = (await DownloadService.Sha256FileAsync(path)).ToLowerInvariant();
            ReVIctoryLog("victory.exe SHA-256: " + hash);
            tag = await FindReVIctoryReleaseByHashAsync(hash) ?? "unknown";
        }
        catch (Exception ex) { problem = ex.Message; }
        finally { _reviBusy = false; }
        if (problem != null)
            LocBox.Show("Could not check the release page: " + problem, "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Warning);

        _config.ReVIctoryFolder = Path.GetDirectoryName(Path.GetFullPath(path))!;
        _config.ReVIctoryTag = tag;
        _configService.SaveInBackground(_config);
        ReVIctoryLog(tag == "unknown" ? "No release has this victory.exe: its version is unknown." : $"This victory.exe is release {tag}.");
        _reviNote = null;
        UpdateReVIctoryState();
    }

    /// <summary>The release whose victory.exe has this SHA-256 (GitHub's asset digest), or null.</summary>
    private static async Task<string?> FindReVIctoryReleaseByHashAsync(string sha256)
    {
        var releases = await GetReVIctoryApiAsync("releases?per_page=100");
        if (releases.ValueKind != System.Text.Json.JsonValueKind.Array) return null;
        foreach (var release in releases.EnumerateArray())
        {
            var tag = JsonText(release, "tag_name");
            if (tag.Length == 0 || !release.TryGetProperty("assets", out var assets) || assets.ValueKind != System.Text.Json.JsonValueKind.Array) continue;
            foreach (var asset in assets.EnumerateArray())
                if (string.Equals(GitHubSha256(asset), sha256, StringComparison.OrdinalIgnoreCase)) return tag;
        }
        return null;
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
            LocBox.Show("There is no victory.exe to delete yet. Install it first.", "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (LocBox.Show("Delete victory.exe from " + Path.GetDirectoryName(exe) + "?\n\nYour game files stay. Install it again from the Install menu.",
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
            LocBox.Show("There is nothing to delete yet. Install it first.", "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Information);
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
