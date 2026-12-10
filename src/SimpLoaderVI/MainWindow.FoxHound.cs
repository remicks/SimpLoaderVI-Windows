// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Windows;
using SimpLoaderVI.Services;
using System.Windows.Controls;

namespace SimpLoaderVI;

// FoxHound (git.gtahub.st/github/readmet3xt-lab--foxhound; its GitHub repository is gone): a standalone program. The launcher only downloads, unpacks and starts
// it; its settings stay in its own window and its own files (%LOCALAPPDATA%\foxhound, %LOCALAPPDATA%\victory).
public partial class MainWindow
{
    private const string FoxHoundSite = "https://git.gtahub.st";
    private const string FoxHoundRepo = "github/readmet3xt-lab--foxhound";
    private const string FoxHoundPage = FoxHoundSite + "/" + FoxHoundRepo + "/releases";

    /// <summary>Only this repository's own release downloads are used (the host and path are fixed).</summary>
    public static bool IsFoxHoundDownload(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var u) && u.Scheme == Uri.UriSchemeHttps && u.IsDefaultPort
        && string.Equals(u.Host, "git.gtahub.st", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(u.Query)
        && u.AbsolutePath.StartsWith("/" + FoxHoundRepo + "/releases/download/", StringComparison.Ordinal)
        && u.AbsolutePath.EndsWith("/" + FoxHoundZipName, StringComparison.Ordinal) && !u.AbsolutePath.Contains("/../", StringComparison.Ordinal);
    private const string FoxHoundZipName = "foxhound-windows-x64.zip";

    private bool _foxBusy;
    private Process? _foxProcess;   // Foxhound.exe started from this page, while it runs
    private bool FoxHoundRunning => _foxProcess is { HasExited: false };
    private string? _foxNote;   // the last result or problem, shown instead of the default status line

    private static readonly Models.RunnerProfile FoxRuntime = new() { Id = "foxhound", Name = "FoxHound", Exe = "Foxhound.exe" };
    private static string FoxHoundRoot => RuntimePackages.ActiveExe(FoxRuntime) is { } exe ? Path.GetDirectoryName(exe)! : Path.Combine(Paths.Root, "foxhound");
    private static string FoxHoundExe => Path.Combine(FoxHoundRoot, "Foxhound.exe");
    private static bool FoxHoundInstalled => File.Exists(FoxHoundExe);

    private void UpdateFoxHoundState()
    {
        RefreshInstalledNavigation();
        if (FoxHoundStatusText == null) return;
        if (!_foxBusy)
        {
            if (_foxNote != null) FoxHoundStatusText.Text = _foxNote;
            else FoxHoundStatusText.Text = FoxHoundInstalled
                ? $"Installed in {FoxHoundRoot}" + (string.IsNullOrEmpty(_config.FoxHoundTag) ? "" : $" (release {_config.FoxHoundTag})")
                : "Not installed yet. Click Install.";
        }
        FoxHoundInstallButton.IsEnabled = !_foxBusy && !FoxHoundRunning;
        FoxHoundCheckButton.IsEnabled = !_foxBusy && FoxHoundInstalled;
        FoxHoundOpenButton.IsEnabled = !_foxBusy && FoxHoundInstalled && !FoxHoundRunning;
    }

    /// <summary>The newest release's tag and the download address of the Windows zip (empty when the release has none).</summary>
    private static async Task<(string Tag, string Url)> GetLatestFoxHoundAsync()
    {
        using var doc = System.Text.Json.JsonDocument.Parse(await DownloadService.GetApiTextAsync($"{FoxHoundSite}/api/v1/repos/{FoxHoundRepo}/releases/latest"));
        var root = doc.RootElement;
        var tag = JsonText(root, "tag_name");
        var url = "";
        if (root.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
            foreach (var asset in assets.EnumerateArray())
                if (string.Equals(JsonText(asset, "name"), FoxHoundZipName, StringComparison.OrdinalIgnoreCase))
                    url = JsonText(asset, "browser_download_url");
        return (tag, url);
    }

    /// <summary>Every release that has the Windows zip, newest first. Prereleases (experimental) are included.</summary>
    private static async Task<List<(string Tag, string Url, bool Prerelease)>> FoxHoundReleasesAsync()
    {
        var list = new List<(string Tag, string Url, bool Prerelease)>();
        using var doc = System.Text.Json.JsonDocument.Parse(await DownloadService.GetApiTextAsync($"{FoxHoundSite}/api/v1/repos/{FoxHoundRepo}/releases?limit=30"));
        foreach (var rel in doc.RootElement.EnumerateArray())
        {
            if (rel.TryGetProperty("draft", out var draft) && draft.ValueKind == System.Text.Json.JsonValueKind.True) continue;
            var tag = JsonText(rel, "tag_name");
            var pre = rel.TryGetProperty("prerelease", out var p) && p.ValueKind == System.Text.Json.JsonValueKind.True;
            var url = "";
            if (rel.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
                foreach (var asset in assets.EnumerateArray())
                    if (string.Equals(JsonText(asset, "name"), FoxHoundZipName, StringComparison.OrdinalIgnoreCase))
                        url = JsonText(asset, "browser_download_url");
            if (tag.Length == 0 || url.Length == 0) continue;
            list.Add((tag, url, pre));
        }
        return list;
    }

    /// <summary>Install / Install ▾: the menu with Install last and Install old.</summary>
    private void FoxHoundInstall_Click(object sender, RoutedEventArgs e) => OpenMenu(FoxHoundInstallMenu, FoxHoundInstallButton);

    /// <summary>Install last: the newest stable release only ("latest" never returns a prerelease).</summary>
    private async void FoxHoundInstallLast_Click(object sender, RoutedEventArgs e)
    {
        FoxHoundInstallMenu.IsOpen = false;
        if (!ConfirmGamePathsBeforeInstall("FoxHound")) return;
        await FoxHoundInstallAsync(null, null);
    }

    /// <summary>Install old: lists every release, experimental ones included, and installs the one picked.</summary>
    private async void FoxHoundInstallOld_Click(object sender, RoutedEventArgs e)
    {
        FoxHoundInstallMenu.IsOpen = false;
        if (_foxBusy || !ConfirmGamePathsBeforeInstall("FoxHound")) return;
        _foxBusy = true;
        _foxNote = null;
        FoxHoundStatusText.Text = Localizer.T("Loading releases...");
        UpdateFoxHoundState();
        List<(string Tag, string Url, bool Prerelease)> releases;
        try { releases = await FoxHoundReleasesAsync(); }
        catch (Exception ex)
        {
            _foxNote = string.Format(Localizer.T("Could not load the FoxHound releases: {0}"), ex.Message);
            return;
        }
        finally
        {
            _foxBusy = false;
            UpdateFoxHoundState();
        }

        if (releases.Count == 0)
        {
            LocBox.Show(Localizer.T("No releases with a foxhound zip were found."), "Other versions", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var win = NewDialog("Install an older version", 520, 560);
        var list = new StackPanel();
        foreach (var (tag, url, pre) in releases)
        {
            var installed = string.Equals(tag, _config.FoxHoundTag, StringComparison.OrdinalIgnoreCase);
            var label = tag + (pre ? "  " + Localizer.T("(experimental)") : "") + (installed ? "  " + Localizer.T("(installed)") : "");
            var button = new Button
            {
                Content = label,
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6),
                ToolTip = tag
            };
            button.Click += async (_, _) =>
            {
                win.Close();
                await FoxHoundInstallAsync(tag, url);
            };
            list.Children.Add(button);
        }
        var scroll = new ScrollViewer { Content = list, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new UIElement[] { Txt(Localizer.T("Choose a FoxHound release to download:"), 14, "#F8FAFC"), scroll }, close);
        win.ShowDialog();
    }

    /// <summary>Downloads the zip of the given release (or, without one, the newest stable release) and unpacks it.</summary>
    private Task FoxHoundInstallAsync(string? pickedTag, string? pickedUrl) => QueueOperationAsync("runner:foxhound", "Install FoxHound", () => FoxHoundRoot, async ct => {
        if (RefusePinned("foxhound")) return;
        ct.ThrowIfCancellationRequested();
        await FoxHoundInstallAsyncCore(pickedTag, pickedUrl);
    });

    private async Task FoxHoundInstallAsyncCore(string? pickedTag, string? pickedUrl)
    {
        if (_foxBusy) return;
        if (FoxHoundRunning)
        {
            LocBox.Show("Close FoxHound before installing another version.", "FoxHound", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (RefuseWhileFileWorkActive("Installing FoxHound")) return;
        if (!ConfirmTrust(TrustFoxHound, "FoxHound", FoxHoundPage)) return;
        _foxBusy = true;
        _foxNote = null;
        FoxHoundStatusText.Text = Localizer.T("Downloading FoxHound...");
        UpdateFoxHoundState();
        var part = Path.Combine(Path.GetTempPath(), $"{ProductInfo.Name}-foxhound-{Guid.NewGuid():N}.zip");
        string? staging = null;
        try
        {
            var (tag, url) = pickedTag == null || pickedUrl == null ? await GetLatestFoxHoundAsync() : (pickedTag, pickedUrl);
            if (url.Length == 0)
                throw new InvalidOperationException($"the latest release has no {FoxHoundZipName}. Use the Releases page.");
            if (!IsFoxHoundDownload(url))
                throw new InvalidOperationException("the download address is not a FoxHound release on git.gtahub.st: " + url);

            var expected = KnownDownloadSha(KnownFoxHound, tag);
            try { await DownloadAsync(url, part, 1L << 30, s => FoxHoundStatusText.Text = Localizer.T("Downloading FoxHound...") + " " + s, expected); }
            catch (InvalidDataException ex) when (expected != null && ex.Message.Contains("SHA-256", StringComparison.Ordinal)) { throw ChangedReleaseError(FoxHoundZipName, tag); }
            await RememberDownloadAsync(KnownFoxHound, tag, part);

            // Unpacked into a new folder first and swapped in only when Foxhound.exe is there: a bad zip or a failed
            // unpack leaves the installed copy as it was. Its settings are not in this folder (%LOCALAPPDATA%\foxhound).
            FoxHoundStatusText.Text = Localizer.T("Unpacking...");
            staging = Path.Combine(Paths.Root, $"foxhound.new-{Guid.NewGuid():N}");
            var unpacked = await Task.Run(() => UnpackFoxHound(part, staging));
            _operations.Token.ThrowIfCancellationRequested();
            var previous = FoxHoundInstalled ? await Task.Run(() => RuntimePackages.Capture(FoxRuntime, FoxHoundExe, _config.FoxHoundTag, _operations.Token)) : null;
            await Task.Run(() => RuntimePackages.Publish(FoxRuntime, Path.Combine(unpacked, "Foxhound.exe"), tag, FoxHoundInstalled ? FoxHoundExe : null, _operations.Token));

            if (previous != null) RuntimePackages.SetPrevious(FoxRuntime, previous);
            _config.FoxHoundTag = tag;
            _configService.SaveInBackground(_config);
            _foxNote = null;
            NotifyJobDone(string.Format(Localizer.T("Installing {0}"), "FoxHound"), true);
        }
        catch (Exception ex)
        {
            _foxNote = Localizer.T("Install failed: ") + ex.Message;
            NotifyJobDone(string.Format(Localizer.T("Installing {0}"), "FoxHound"), false);
                throw;
        }
        finally
        {
            try { File.Delete(part); } catch { /* temp file */ }
            if (staging != null)
            {
                try { SafeStorage.DeleteOwnedDirectory(staging, Paths.Root); } catch { /* removed next time */ }
            }
            _foxBusy = false;
            UpdateFoxHoundState();
        }
    }

    /// <summary>
    /// Unpacks the FoxHound zip into <paramref name="staging"/> with size and path checks, and returns the folder that
    /// holds Foxhound.exe (the staging folder, or the one folder the zip wraps everything in).
    /// </summary>
    private static string UnpackFoxHound(string zipPath, string staging)
    {
        const long maxBytes = 2L * 1024 * 1024 * 1024;
        SafeStorage.ExtractZip(zipPath, staging, 20000, maxBytes, name => name, overwrite: true);
        if (File.Exists(Path.Combine(staging, "Foxhound.exe"))) return staging;
        var inner = Directory.GetDirectories(staging).FirstOrDefault(d => File.Exists(Path.Combine(d, "Foxhound.exe")));
        return inner ?? throw new InvalidDataException("Foxhound.exe was not found in the zip.");
    }

    private async void FoxHoundCheck_Click(object sender, RoutedEventArgs e)
    {
        DownloadService.RequestMetadataRefresh();
        if (_foxBusy) return;
        _foxBusy = true;
        _foxNote = null;
        FoxHoundStatusText.Text = "Checking for updates...";
        UpdateFoxHoundState();
        try
        {
            var (tag, _) = await GetLatestFoxHoundAsync();
            _foxNote = tag.Length == 0 ? "Could not read the latest release."
                : string.Equals(tag, _config.FoxHoundTag, StringComparison.OrdinalIgnoreCase) ? $"Up to date (release {tag})."
                : string.IsNullOrEmpty(_config.FoxHoundTag) ? $"Latest release: {tag}. Click Install to download it."
                : !ReleaseVersions.IsUpdate(_config.FoxHoundTag, tag) ? string.Format(Localizer.T("Up to date: you have {0}, which is newer than the latest release {1}."), _config.FoxHoundTag, tag)
                : $"A new release is available ({_config.FoxHoundTag} -> {tag}). Click Install to update.";
        }
        catch
        {
            _foxNote = "Could not check for updates (offline?).";
        }
        finally
        {
            _foxBusy = false;
            UpdateFoxHoundState();
        }
    }

    private void FoxHoundOpen_Click(object sender, RoutedEventArgs e)
    {
        if (!FoxHoundInstalled || FoxHoundRunning) return;
        try
        {
            // Tracked while it runs: FoxHound is not reinstalled, and storage is not cleaned, under it.
            var process = Process.Start(new ProcessStartInfo(FoxHoundExe) { WorkingDirectory = FoxHoundRoot, UseShellExecute = false });
            if (process != null)
            {
                _foxProcess = process;
                process.Exited += (_, _) => Dispatcher.BeginInvoke(() =>
                {
                    Log("Foxhound.exe: " + LaunchDiagnosis.Describe(process.ExitCode));
                    if (ReferenceEquals(_foxProcess, process)) _foxProcess = null;
                    process.Dispose();
                    UpdateFoxHoundState();
                });
                process.EnableRaisingEvents = true;
                UpdateFoxHoundState();
            }
        }
        catch (Exception ex)
        {
            _foxNote = "Could not start Foxhound.exe: " + ex.Message;
            UpdateFoxHoundState();
        }
    }

    private void FoxHoundReleases_Click(object sender, RoutedEventArgs e) => OpenSite(FoxHoundPage);
}

// ---- FoxHound settings: %LOCALAPPDATA%\foxhound\launcher.ini (the file its own window writes) ----
public partial class MainWindow
{
    private static string FoxIniPath => Path.Combine(
        SimpLoaderVI.Services.Paths.LocalData, "foxhound", "launcher.ini");

    // Values in this file are paths with doubled backslashes (C:\\Game6\\...).
    private static readonly string[] FoxPathKeys = { "game_exe", "streamline_dir" };

    private static string? FoxGet(IReadOnlyList<string> lines, string key)
    {
        string? value = null;
        foreach (var line in lines)
        {
            var eq = line.IndexOf('=');
            if (eq <= 0 || line[..eq].Trim() != key) continue;
            value = line[(eq + 1)..];   // the last line of a key wins
        }
        if (value == null) return null;
        return FoxPathKeys.Contains(key) ? value.Replace("\\\\", "\\") : value;
    }

    private static void FoxSet(List<string> lines, string key, string value)
    {
        var stored = FoxPathKeys.Contains(key) ? value.Replace("\\", "\\\\") : value;
        var found = false;
        for (var i = 0; i < lines.Count; i++)
        {
            var eq = lines[i].IndexOf('=');
            if (eq <= 0 || lines[i][..eq].Trim() != key) continue;
            lines[i] = key + "=" + stored;
            found = true;
        }
        if (!found) lines.Add(key + "=" + stored);
    }

    private static void FillFoxCombo(ComboBox box, params (string Tag, string Label)[] items)
    {
        if (box.Items.Count > 0) return;
        foreach (var (tag, label) in items)
            box.Items.Add(new ComboBoxItem { Tag = tag, Content = label });
    }

    /// <summary>Shows the values of launcher.ini (defaults for the keys it does not have yet).</summary>
    private void LoadFoxSettings()
    {
        if (FoxResBox == null || EditorDirty("foxhound")) return;
        FillFoxCombo(FoxResBox, ("1080", "1080p class: Series S (lightest)"), ("1440", "1440p: Series X (tested)"), ("4k", "4K: Series X profile"));
        FillFoxCombo(FoxDlssBox, ("off", "Off"), ("dlaa", "DLAA"), ("quality", "Quality"), ("balanced", "Balanced"), ("performance", "Performance"));
        FillFoxCombo(FoxFramegenBox, ("off", "Off"), ("dlss", "DLSS"), ("fsr", "FSR"));
        FillFoxCombo(FoxDisplayBox, ("fullscreen", "Fullscreen (borderless)"), ("borderless", "Borderless window"), ("window", "Window with a title bar"));
        FillFoxCombo(FoxFpsBox, ("title", "30 fps (the title's own)"), ("60", "60 fps (experimental)"));
        FillFoxCombo(FoxTexBox, ("auto", "Auto"), ("ondemand", "Detail on demand"), ("all", "All detail loaded"));
        FillFoxCombo(FoxPriorityBox, ("normal", "Normal"), ("above", "Above normal"), ("high", "High"));
        FillFoxCombo(FoxProfileBox, ("1", "Profile 1"), ("2", "Profile 2"), ("3", "Profile 3"), ("4", "Profile 4"));

        var exists = File.Exists(FoxIniPath);
        FoxSaveButton.IsEnabled = exists;
        FoxSettingsInfo.Text = exists
            ? string.Format(Localizer.T("Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are."), FoxIniPath)
            : Localizer.T("No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here.");

        List<string> lines;
        try { lines = exists ? File.ReadAllLines(FoxIniPath).ToList() : new List<string>(); }
        catch (Exception ex)
        {
            // FoxHound may be writing the file right now, or it is locked: the page still opens.
            FoxSaveButton.IsEnabled = false;
            FoxSettingsInfo.Text = Localizer.T("Could not read FoxHound's settings: ") + ex.Message;
            lines = new List<string>();
        }
        FoxGameExeBox.Text = FoxGet(lines, "game_exe") ?? "";
        FoxStreamlineBox.Text = FoxGet(lines, "streamline_dir") ?? "";
        FoxSelect(FoxResBox, FoxGet(lines, "resolution"), "1440");
        FoxSelect(FoxDlssBox, FoxGet(lines, "dlss"), "quality");
        FoxSelect(FoxFramegenBox, FoxGet(lines, "framegen"), "off");
        FoxSelect(FoxDisplayBox, FoxGet(lines, "display"), "fullscreen");
        FoxSelect(FoxFpsBox, FoxGet(lines, "fps"), "title");
        FoxSelect(FoxTexBox, FoxGet(lines, "textures"), "auto");
        FoxSelect(FoxPriorityBox, FoxGet(lines, "priority"), "normal");
        FoxSelect(FoxProfileBox, FoxGet(lines, "profile"), "1");
        FoxVramBox.Text = FoxGet(lines, "vram") ?? "auto";
        FoxAmbientBox.Text = FoxGet(lines, "ambient") ?? "0.8";
        FoxWaterBox.Text = FoxGet(lines, "water") ?? "";
        FoxLogBox.Text = FoxGet(lines, "log") ?? "warn";
        FoxSettingsStatus.Text = "";
        EditorCheckpoint("foxhound");
    }

    private static void FoxSelect(ComboBox box, string? value, string fallback) =>
        NvSelectTag(box, value ?? fallback, fallback);

    private void FoxSave_Click(object sender, RoutedEventArgs e)
    {
        if (!File.Exists(FoxIniPath))
        {
            FoxSettingsStatus.Text = "Run Foxhound.exe once first: the settings file is created then.";
            return;
        }
        try
        {
            var lines = File.ReadAllLines(FoxIniPath).ToList();
            FoxSet(lines, "game_exe", FoxGameExeBox.Text.Trim());
            FoxSet(lines, "streamline_dir", FoxStreamlineBox.Text.Trim());
            FoxSet(lines, "resolution", NvSelectedTag(FoxResBox));
            FoxSet(lines, "dlss", NvSelectedTag(FoxDlssBox));
            FoxSet(lines, "framegen", NvSelectedTag(FoxFramegenBox));
            FoxSet(lines, "display", NvSelectedTag(FoxDisplayBox));
            FoxSet(lines, "fps", NvSelectedTag(FoxFpsBox));
            FoxSet(lines, "textures", NvSelectedTag(FoxTexBox));
            FoxSet(lines, "priority", NvSelectedTag(FoxPriorityBox));
            FoxSet(lines, "profile", NvSelectedTag(FoxProfileBox));
            FoxSet(lines, "vram", FoxVramBox.Text.Trim());
            FoxSet(lines, "ambient", FoxAmbientBox.Text.Trim());
            FoxSet(lines, "log", FoxLogBox.Text.Trim());
            if (FoxWaterBox.Text.Trim().Length > 0) FoxSet(lines, "water", FoxWaterBox.Text.Trim());
            WriteTextAtomic(FoxIniPath, string.Join("\r\n", lines) + "\r\n");
            EditorCheckpoint("foxhound", saved: true);
            FoxSettingsStatus.Text = Localizer.T(FoxHoundRunning
                ? "Saved. FoxHound is running: restart it to use them."
                : "Saved. FoxHound uses them the next time it starts.");
        }
        catch (Exception ex)
        {
            FoxSettingsStatus.Text = Localizer.T("Could not save: ") + ex.Message;
        }
    }

    private void FoxBrowseExe_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new Microsoft.Win32.OpenFileDialog { Title = Localizer.T("Game exe (game_scarlett_master.exe)"), Filter = "Game executable (*.exe)|*.exe" };
        if (dlg.ShowDialog(this) == true) FoxGameExeBox.Text = dlg.FileName;
    }

    private void FoxBrowseStreamline_Click(object sender, RoutedEventArgs e)
    {
        var dlg = StartIn(new Microsoft.Win32.OpenFolderDialog { Title = Localizer.T("Streamline folder (bin\\x64)") }, FoxStreamlineBox.Text);
        if (dlg.ShowDialog(this) == true) FoxStreamlineBox.Text = dlg.FolderName;
    }
}
