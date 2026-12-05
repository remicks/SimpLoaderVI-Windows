// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using AmericasLauncher.Services;
using Microsoft.Win32;

namespace AmericasLauncher;

/// <summary>
/// ReVIctory (github.com/ReTerryDavis/ReVIctory), a sub-page of Launch next to Darner and FoxHound. Install downloads
/// victory.exe from a release into the folder of the game exe the user picks (https, size-limited, checked against the
/// SHA-256 GitHub publishes for the file). Launch starts it with that game; its output and an input line are in the
/// Activity panel's ReVIctory tab. Adapted from isaac-btw/AmericasLauncher (MainWindow.ReVIctory.cs).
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

    private void ReVIctoryLog(string msg) => _reviLogQueue.Enqueue(msg);

    private string ReVIctoryExe => string.IsNullOrWhiteSpace(_config.ReVIctoryFolder) ? "" : Path.Combine(_config.ReVIctoryFolder, ReVIctoryExeName);

    private bool ReVIctoryInstalled => ReVIctoryExe != "" && File.Exists(ReVIctoryExe);

    private void UpdateReVIctoryState()
    {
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
        ReVIctoryStopButton.IsEnabled = _reviRunning;
    }

    private static async Task<System.Text.Json.JsonElement> GetReVIctoryApiAsync(string path)
    {
        using var resp = await NvidiaHttp.GetAsync($"https://api.github.com/repos/{ReVIctoryRepo}/{path}");
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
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

    /// <summary>Asks for the game exe, then downloads victory.exe into its folder (the folder with the game files).</summary>
    private async Task ReVIctoryInstallAsync((string Tag, string Url, string? Sha256)? picked)
    {
        if (_reviBusy || _reviRunning) return;
        if (RefuseWhileFileWorkActive("Installing ReVIctory")) return;
        LocBox.Show("victory.exe must be downloaded into the folder where your game files and the game's exe are " +
            "(the folder that contains game_scarlett_master.exe).\n\nNext, choose the game's exe.",
            "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Information);

        var pick = new OpenFileDialog
        {
            Title = Localizer.T("Choose the game exe (game_scarlett_master.exe)"),
            Filter = "game_scarlett_master.exe|game_scarlett_master.exe|*.exe|*.exe",
            InitialDirectory = File.Exists(_config.ReVIctoryGameExe) ? Path.GetDirectoryName(_config.ReVIctoryGameExe)
                : Directory.Exists(_config.GameFolder) ? _config.GameFolder : ""
        };
        if (pick.ShowDialog(this) != true || string.IsNullOrWhiteSpace(pick.FileName)) return;

        var gameExe = Path.GetFullPath(pick.FileName);
        var folder = Path.GetDirectoryName(gameExe)!;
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
            await DownloadAsync(url, target, ReVIctoryMaxBytes, s => ReVIctoryStatusText.Text = Localizer.T("Downloading victory.exe...") + " " + s, sha256);

            _config.ReVIctoryFolder = folder;
            _config.ReVIctoryGameExe = gameExe;
            _config.ReVIctoryTag = tag;
            _configService.Save(_config);
            ReVIctoryLog($"Installed victory.exe {tag} in {folder}.");
            _reviNote = null;
        }
        catch (Exception ex)
        {
            _reviNote = Localizer.T("Install failed:") + " " + ex.Message;
        }
        finally
        {
            _reviBusy = false;
            UpdateReVIctoryState();
        }
    }

    private async void ReVIctoryCheck_Click(object sender, RoutedEventArgs e)
    {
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

    /// <summary>Launch: starts victory.exe in its folder as "victory.exe run &lt;game exe&gt; --execute".</summary>
    private async void ReVIctoryPlay_Click(object sender, RoutedEventArgs e)
    {
        if (!ReVIctoryInstalled || _reviRunning || _reviBusy) return;
        if (RefuseWhileFileWorkActive("Starting ReVIctory")) return;
        var exe = ReVIctoryExe;
        var gameExe = _config.ReVIctoryGameExe;
        if (!File.Exists(gameExe))
        {
            LocBox.Show("The game exe chosen at install was not found. Click Install and choose it again.", "ReVIctory", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var cts = new CancellationTokenSource();
        _reviCts = cts;
        _reviRunning = true;
        _reviNote = null;
        ShowActivity(2);
        UpdateReVIctoryState();
        var arguments = new[] { "run", gameExe, "--execute" };
        ReVIctoryLog($"> {exe} run \"{gameExe}\" --execute");
        try
        {
            var code = await ProcessRunner.RunInteractiveAsync(
                exe, "", Path.GetDirectoryName(exe), ReVIctoryLog,
                send => { _reviSend = send; },
                cts.Token, argumentList: arguments);
            _reviNote = string.Format(Localizer.T("victory.exe exited with code {0}."), code);
            ReVIctoryLog(_reviNote);
        }
        catch (OperationCanceledException)
        {
            _reviNote = Localizer.T("Stopped.");
            ReVIctoryLog(_reviNote);
        }
        catch (Exception ex)
        {
            _reviNote = "ERROR: " + ex.Message;
            ReVIctoryLog(_reviNote);
        }
        finally
        {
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
}
