// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Windows;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Saves page: Save Garage (experimental), the GTA VI save editor by NotHGM, run as a separate program. Install/Update
/// downloads its official Windows package and checks it against the release's Ed25519-signed SHA256SUMS.txt before it
/// is unpacked (see <see cref="SaveGarage"/>); Uninstall removes only tools\SaveGarage (its own saves and backups in
/// %LOCALAPPDATA%\SaveGarage stay). Edit in Save Garage hands a runner's saves to it and opens the editor in the
/// browser; Load edited save takes its export back through the same backup, staging and swap as Auto Save (for
/// ReVIctory a new save profile, so the original stays).
/// </summary>
public partial class MainWindow
{
    private bool _sgBusy;
    private Process? _sgProcess;
    private StreamWriter? _sgLifeline;
    private HttpClient? _sgHttp;
    private int _sgPort;
    private string _sgToken = "";
    private string? _sgLatest;

    /// <summary>What was handed to Save Garage with Edit: the runner, its saves folder and how that folder looked then.</summary>
    private sealed record SaveGarageSession(string Label, string TitleFolder, string Saves, string Fingerprint, string Title);

    private SaveGarageSession? _sgSession;

    private bool SaveGarageRunning => _sgProcess is { HasExited: false } && _sgHttp != null;

    private void RefreshSaveGarageCard()
    {
        if (SaveGarageInstallButton == null) return;
        var installed = SaveGarage.InstalledVersion(SaveGarage.Folder);
        var running = SaveGarageRunning;
        var update = installed != null && _sgLatest != null && SaveGarage.ParseVersion(_sgLatest) > SaveGarage.ParseVersion(installed);
        SaveGarageInstallButton.Content = Localizer.T(installed == null ? "Install" : "Update");
        SaveGarageInstallButton.IsEnabled = !_sgBusy;
        SaveGarageOpenButton.IsEnabled = !_sgBusy && installed != null;
        SaveGarageStopButton.IsEnabled = !_sgBusy && running;
        SaveGarageUninstallButton.IsEnabled = !_sgBusy && installed != null;
        var text = installed == null ? Localizer.T("Not installed.") : string.Format(Localizer.T("Installed: version {0}."), installed);
        if (update) text += " " + Localizer.T("Update available:") + " " + _sgLatest;
        if (running) text += " " + Localizer.T("Running.");
        if (_sgSession != null && running) text += " " + string.Format(Localizer.T("Open in it: {0} ({1})."), _sgSession.Title, SaveRunnerName(_sgSession.Label));
        SaveGarageStatusText.Text = text;
    }

    private void SaveGarageProject_Click(object sender, RoutedEventArgs e) => OpenSite(SaveGarage.ProjectPage);

    // ---------------------------------------------------------------- install, update, uninstall

    /// <summary>Reads the newest release: its version and the https links of the package, the list and its signature.</summary>
    private static async Task<(string Version, string Zip, string? ZipDigest, string Sums, string Sig)> SaveGarageLatestAsync()
    {
        using var resp = await NvidiaHttp.GetAsync(SaveGarage.LatestReleaseApi);
        resp.EnsureSuccessStatusCode();
        using var doc = System.Text.Json.JsonDocument.Parse(await DownloadService.ReadApiTextAsync(resp.Content));
        var release = doc.RootElement;
        var version = SaveGarage.VersionFromTag(JsonText(release, "tag_name"))
            ?? throw new InvalidDataException(Localizer.T("the newest release has no plain version number."));
        string zip = "", sums = "", sig = "";
        string? digest = null;
        if (release.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
            foreach (var asset in assets.EnumerateArray())
            {
                var name = JsonText(asset, "name");
                var url = JsonText(asset, "browser_download_url");
                // Only this repository's own release files, over https.
                if (url != SaveGarage.ReleaseDownloadPrefix + "v" + version + "/" + name) continue;
                if (name == SaveGarage.PackageName(version)) { zip = url; digest = GitHubSha256(asset); }
                else if (name == SaveGarage.SumsName) sums = url;
                else if (name == SaveGarage.SignatureName) sig = url;
            }
        if (zip.Length == 0 || sums.Length == 0 || sig.Length == 0)
            throw new InvalidDataException(Localizer.T("the newest release has no signed Windows package."));
        return (version, zip, digest, sums, sig);
    }

    private async void SaveGarageInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_sgBusy) return;
        if (RefuseWhileFileWorkActive("Installing Save Garage")) return;
        _sgBusy = true;
        RefreshSaveGarageCard();
        var temp = Path.Combine(Path.GetTempPath(), ProductInfo.Name + "-savegarage-" + Guid.NewGuid().ToString("N"));
        string? staging = null;
        try
        {
            SaveGarageStatusText.Text = Localizer.T("Checking for updates...");
            var latest = await SaveGarageLatestAsync();
            _sgLatest = latest.Version;
            var installed = SaveGarage.InstalledVersion(SaveGarage.Folder);
            if (installed != null && SaveGarage.ParseVersion(installed) >= SaveGarage.ParseVersion(latest.Version))
            {
                LocBox.Show(string.Format(Localizer.T("Save Garage is up to date ({0})."), installed), "Save Garage", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (SaveGarageRunning)
            {
                if (LocBox.Show("Save Garage is running. Stop it to update? Edits you have not saved there are lost.", "Save Garage",
                        MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
                await StopSaveGarageAsync();
            }

            Directory.CreateDirectory(temp);
            var sumsPath = Path.Combine(temp, SaveGarage.SumsName);
            var sigPath = Path.Combine(temp, SaveGarage.SignatureName);
            var zipPath = Path.Combine(temp, SaveGarage.PackageName(latest.Version));
            await DownloadAsync(latest.Sums, sumsPath, 64 * 1024, null);
            await DownloadAsync(latest.Sig, sigPath, 1024, null);
            // The signed list decides which package is the real one; GitHub's own digest must agree with it.
            var list = SaveGarage.VerifiedSums(await File.ReadAllBytesAsync(sumsPath), await File.ReadAllBytesAsync(sigPath), latest.Version);
            if (!list.TryGetValue(SaveGarage.PackageName(latest.Version), out var sha))
                throw new InvalidDataException(Localizer.T("the signed list does not name the Windows package."));
            if (latest.ZipDigest != null && latest.ZipDigest != sha)
                throw new InvalidDataException(Localizer.T("GitHub's checksum of the package differs from the signed one."));
            await DownloadAsync(latest.Zip, zipPath, SaveGarage.MaxPackageBytes,
                s => SaveGarageStatusText.Text = Localizer.T("Downloading Save Garage...") + " " + s, sha);

            SaveGarageStatusText.Text = Localizer.T("Unpacking...");
            await Task.Run(() =>
            {
                staging = SaveGarage.StagePackage(zipPath, SaveGarage.Folder, latest.Version);
                SafeStorage.SwapDirectory(staging, SaveGarage.Folder);
            });
            Log($"Save Garage {latest.Version} installed in {SaveGarage.Folder} (signature and checksum checked).");
        }
        catch (Exception ex)
        {
            LocBox.Show(Localizer.T("Could not install Save Garage:") + " " + ex.Message, "Save Garage", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            try { if (staging != null && Directory.Exists(staging)) SafeStorage.DeleteOwnedDirectory(staging, SaveGarage.ToolsFolder); } catch { /* left for the next install */ }
            try { if (Directory.Exists(temp)) SafeStorage.DeleteTreeNoFollow(temp); } catch { /* temporary files: Windows clears them */ }
            _sgBusy = false;
            RefreshSaveGarageCard();
        }
    }

    private async void SaveGarageUninstall_Click(object sender, RoutedEventArgs e)
    {
        if (_sgBusy || SaveGarage.InstalledVersion(SaveGarage.Folder) == null) return;
        if (LocBox.Show("Remove Save Garage from SimpLoaderVI? Only its program folder goes:\n\n" + SaveGarage.Folder +
                "\n\nIts own saves, downloads and backups in %LOCALAPPDATA%\\SaveGarage are kept.",
                "Save Garage", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        _sgBusy = true;
        RefreshSaveGarageCard();
        try
        {
            await StopSaveGarageAsync();
            await Task.Run(() => SafeStorage.DeleteOwnedDirectory(SaveGarage.Folder, SaveGarage.ToolsFolder));
            Log("Save Garage removed from " + SaveGarage.Folder + ".");
        }
        catch (Exception ex)
        {
            LocBox.Show(Localizer.T("Could not remove Save Garage:") + " " + ex.Message, "Save Garage", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _sgBusy = false;
            RefreshSaveGarageCard();
        }
    }

    // ---------------------------------------------------------------- running it

    /// <summary>Starts Save Garage when it is not running and waits until it answers. False (after a message) when it cannot.</summary>
    private async Task<bool> EnsureSaveGarageAsync()
    {
        if (SaveGarageRunning) return true;
        if (SaveGarage.InstalledVersion(SaveGarage.Folder) == null)
        {
            LocBox.Show("Save Garage is not installed yet. Press Install on the Save Garage card first.", "Save Garage", MessageBoxButton.OK, MessageBoxImage.Information);
            return false;
        }
        if (SafeStorage.HasReparsePoint(SaveGarage.Folder))
        {
            LocBox.Show("Save Garage's folder is a link, so it is not started.", "Save Garage", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
        var token = SaveGarage.NewToken();
        var port = SaveGarage.FreePort();
        var output = new Queue<string>();
        Process process;
        try
        {
            process = new Process { StartInfo = SaveGarage.StartInfo(SaveGarage.Folder, port, token), EnableRaisingEvents = true };
            void Keep(string? line)
            {
                if (string.IsNullOrWhiteSpace(line)) return;
                lock (output) { output.Enqueue(line); while (output.Count > 20) output.Dequeue(); }
            }
            process.OutputDataReceived += (_, a) => Keep(a.Data);
            process.ErrorDataReceived += (_, a) => Keep(a.Data);
            process.Exited += (_, _) => Dispatcher.BeginInvoke(() => SaveGarageExited(process));
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
        }
        catch (Exception ex)
        {
            LocBox.Show(Localizer.T("Could not start Save Garage:") + " " + ex.Message, "Save Garage", MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }
        // The other end of its standard input stays here: when this app ends, however it ends, Save Garage ends too.
        _sgLifeline = process.StandardInput;
        _sgProcess = process;
        _sgPort = port;
        _sgToken = token;
        var http = new HttpClient(new SocketsHttpHandler { UseProxy = false, AllowAutoRedirect = false })
        {
            BaseAddress = new Uri($"http://127.0.0.1:{port}/"),
            Timeout = TimeSpan.FromMinutes(3)
        };
        http.DefaultRequestHeaders.Add("X-SaveGarage-Token", token);
        SaveGarageStatusText.Text = Localizer.T("Starting Save Garage...");
        // The first start can take a while (it may set up an update it downloaded before).
        var until = DateTime.UtcNow.AddSeconds(90);
        while (DateTime.UtcNow < until && !process.HasExited)
        {
            try
            {
                using var probe = await http.GetAsync("api/state");
                if (probe.IsSuccessStatusCode)
                {
                    _sgHttp = http;
                    Log($"Save Garage started on 127.0.0.1:{port}.");
                    RefreshSaveGarageCard();
                    return true;
                }
            }
            catch (HttpRequestException) { }
            catch (TaskCanceledException) { }
            await Task.Delay(500);
        }
        string last;
        lock (output) last = string.Join("\n", output.TakeLast(6));
        http.Dispose();
        await StopSaveGarageAsync();
        LocBox.Show(Localizer.T("Save Garage did not start.") + (last.Length > 0 ? "\n\n" + last : ""), "Save Garage", MessageBoxButton.OK, MessageBoxImage.Error);
        return false;
    }

    private void SaveGarageExited(Process process)
    {
        if (!ReferenceEquals(process, _sgProcess)) return;
        Log("Save Garage stopped.");
        ForgetSaveGarage();
        RefreshSaveGarageCard();
    }

    private void ForgetSaveGarage()
    {
        _sgHttp?.Dispose();
        _sgHttp = null;
        try { _sgLifeline?.Dispose(); } catch { /* the pipe may be gone already */ }
        _sgLifeline = null;
        _sgProcess?.Dispose();
        _sgProcess = null;
        _sgToken = "";
        _sgSession = null;
    }

    /// <summary>Stops the Save Garage this app started (never any other): asks it to quit, then ends it and its helpers.</summary>
    private async Task StopSaveGarageAsync()
    {
        var process = _sgProcess;
        if (process == null) return;
        try
        {
            if (!process.HasExited && _sgHttp != null)
            {
                try { using var quit = await _sgHttp.PostAsync("api/quit", null); } catch { /* it may already be going */ }
                await Task.WhenAny(process.WaitForExitAsync(), Task.Delay(3000));
            }
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                await Task.WhenAny(process.WaitForExitAsync(), Task.Delay(5000));   // its files are free once it is gone
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { /* already exited */ }
        if (ReferenceEquals(process, _sgProcess)) ForgetSaveGarage();
        RefreshSaveGarageCard();
    }

    /// <summary>When the window closes for good: ends the Save Garage it started (the lifeline would end it anyway).</summary>
    private void StopSaveGarageOnExit()
    {
        try { if (_sgProcess is { HasExited: false } p) p.Kill(entireProcessTree: true); } catch { /* already exited */ }
        ForgetSaveGarage();
    }

    private async void SaveGarageOpen_Click(object sender, RoutedEventArgs e)
    {
        if (_sgBusy) return;
        _sgBusy = true;
        RefreshSaveGarageCard();
        try { if (await EnsureSaveGarageAsync()) OpenSaveGaragePage(); }
        catch (Exception ex) { ShowSaveGarageError(ex); }
        finally { _sgBusy = false; RefreshSaveGarageCard(); }
    }

    private async void SaveGarageStop_Click(object sender, RoutedEventArgs e)
    {
        if (_sgBusy) return;
        _sgBusy = true;
        try { await StopSaveGarageAsync(); }
        finally { _sgBusy = false; RefreshSaveGarageCard(); }
    }

    /// <summary>Opens the editor in the browser. The token in the address only sets a session cookie for 127.0.0.1 and this run.</summary>
    private void OpenSaveGaragePage()
    {
        if (!SaveGarageRunning) return;
        OpenSite($"http://127.0.0.1:{_sgPort}/?sg_token={_sgToken}");
    }

    /// <summary>A request Save Garage refused, with its error code ("busy", "xbox_keys_missing", …).</summary>
    private sealed class SaveGarageRefusal(string code, string message) : Exception(message)
    {
        public string Code { get; } = code;
    }

    private static async Task<string> SaveGarageAnswerAsync(HttpResponseMessage resp)
    {
        var body = await DownloadService.ReadApiTextAsync(resp.Content);
        if (!resp.IsSuccessStatusCode)
            throw new SaveGarageRefusal(SaveGarage.ErrorCode(body), SaveGarage.ErrorText(body) is { Length: > 0 } t ? t : "HTTP " + (int)resp.StatusCode);
        return body;
    }

    private async Task<System.Text.Json.JsonElement> SaveGaragePostAsync(string path, object body)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(body);
        using var resp = await _sgHttp!.PostAsync(path, new StringContent(json, Encoding.UTF8, "application/json"));
        using var doc = System.Text.Json.JsonDocument.Parse(await SaveGarageAnswerAsync(resp));
        return doc.RootElement.Clone();
    }

    private async Task<System.Text.Json.JsonElement> SaveGarageStateAsync()
    {
        using var resp = await _sgHttp!.GetAsync("api/state");
        using var doc = System.Text.Json.JsonDocument.Parse(await SaveGarageAnswerAsync(resp));
        return doc.RootElement.Clone();
    }

    private static bool SaveGarageLocalEdit(System.Text.Json.JsonElement state) =>
        state.TryGetProperty("localEdit", out var le) && le.ValueKind == System.Text.Json.JsonValueKind.True;

    /// <summary>Save Garage needs the key file for encrypted saves: says so and opens its page, where it offers to get it.</summary>
    private void ShowSaveGarageNeedsKeys()
    {
        LocBox.Show("Save Garage needs its key file to open these saves. In the Save Garage page that opens now, choose Download the key file (or Load the file myself), then press Edit in Save Garage again.",
            "Save Garage", MessageBoxButton.OK, MessageBoxImage.Information);
        OpenSaveGaragePage();
    }

    // ---------------------------------------------------------------- saves to and from it

    /// <summary>A runner's title folder and the saves folder it uses now (ReVIctory: its active save profile), or null.</summary>
    private (string TitleFolder, string Saves)? SaveGarageFoldersFor(string label)
    {
        var title = SaveTitleFor(label);
        if (title == null) return null;
        var titleFolder = Path.GetDirectoryName(title.SavesPath)!;
        var saves = label == AutoSaveReVIctory ? SaveLibrary.ProfileSaves(titleFolder, ReVIctoryActiveProfile()) : title.SavesPath;
        return (titleFolder, saves);
    }

    private async void SaveGarageEdit_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: string label }) return;
        try { await SaveGarageEditAsync(label); }
        catch (Exception ex) { ShowSaveGarageError(ex); }
    }

    private async void SaveGarageLoad_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: string label }) return;
        try { await SaveGarageLoadAsync(label); }
        catch (Exception ex) { ShowSaveGarageError(ex); }
    }

    /// <summary>An unexpected failure (a locked save, no free port) is shown instead of being lost or closing the app.</summary>
    private static void ShowSaveGarageError(Exception ex) =>
        LocBox.Show(Localizer.T("Save Garage could not finish:") + " " + ex.Message, "Save Garage", MessageBoxButton.OK, MessageBoxImage.Warning);

    /// <summary>Hands a runner's saves to Save Garage, lets the user choose one of them, opens it there and shows the editor.</summary>
    private async Task SaveGarageEditAsync(string label)
    {
        if (_sgBusy) return;
        var runner = SaveRunnerName(label);
        if (SaveGarageFoldersFor(label) is not { } folders || !SaveBackups.HasFiles(folders.Saves))
        {
            LocBox.Show(string.Format(Localizer.T("{0} has no saves yet. Play until the game saves once, then try again."), runner), "Save Garage", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        _sgBusy = true;
        RefreshSaveGarageCard();
        var zip = Path.Combine(Path.GetTempPath(), ProductInfo.Name + "-savegarage-" + Guid.NewGuid().ToString("N") + ".zip");
        try
        {
            if (!await EnsureSaveGarageAsync()) return;
            SaveGarageStatusText.Text = Localizer.T("Handing the saves to Save Garage...");
            var titleId = Path.GetFileName(folders.TitleFolder);
            var storage = Path.Combine(folders.TitleFolder, "storage");
            var fingerprint = await Task.Run(() =>
            {
                SaveGarage.BuildUploadZip(titleId, folders.Saves, storage, zip);
                return SaveGarage.Fingerprint(folders.Saves);
            });
            SaveGarage.Inspection found;
            await using (var stream = File.OpenRead(zip))
            {
                using var content = new StreamContent(stream);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
                using var resp = await _sgHttp!.PostAsync("api/platform/inspect?name=" + Uri.EscapeDataString(titleId + " saves.zip"), content);
                found = SaveGarage.ParseInspection(await SaveGarageAnswerAsync(resp));
            }
            var usable = found.Saves.Where(s => s.Supported).ToList();
            if (usable.Count == 0)
            {
                LocBox.Show(Localizer.T("Save Garage found no story save it can open in these saves.") + (found.Why != null ? " (" + found.Why + ")" : ""),
                    "Save Garage", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var rows = usable.Select(s => new ChoiceRow(
                s.Slot + "  ·  " + (s.Title.Length > 0 ? s.Title : Localizer.T("untitled")) +
                (s.Percent is { } p ? "  ·  " + p.ToString("0.#", System.Globalization.CultureInfo.CurrentCulture) + "%" : "") +
                (s.Autosave ? "  ·  " + Localizer.T("Autosave") : ""), s)).ToList();
            var picked = PickFromList("Edit in Save Garage",
                Localizer.T("Choose the save to edit. Save Garage's support for PC saves is experimental: keep the backup SimpLoaderVI makes when you load the edited save."),
                rows, 0, "Open in Save Garage", 260);
            if (picked?.Value is not SaveGarage.FoundSave save) return;

            // Save Garage edits one file at a time: one that is open already is closed first, after asking.
            var state = await SaveGarageStateAsync();
            if (SaveGarageLocalEdit(state))
            {
                if (LocBox.Show("Another save is open in Save Garage. Close it and open this one? Edits not saved there are lost.", "Save Garage",
                        MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
                await SaveGaragePostAsync("api/local-close", new { selectionId = JsonText(state, "selectionId") });
            }
            await SaveGaragePostAsync("api/platform/open", new { id = found.Id, save = save.Id, platform = SaveGarage.PlatformFor(found) });
            _sgSession = new SaveGarageSession(label, folders.TitleFolder, folders.Saves, fingerprint, save.Title.Length > 0 ? save.Title : save.Slot);
            Log($"Save Garage: {save.Slot} of {runner} opened for editing.");
            OpenSaveGaragePage();
        }
        catch (SaveGarageRefusal r) when (r.Code == "xbox_keys_missing")
        {
            ShowSaveGarageNeedsKeys();
        }
        catch (Exception ex)
        {
            LocBox.Show(Localizer.T("Could not open the saves in Save Garage:") + " " + ex.Message, "Save Garage", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            try { File.Delete(zip); } catch { /* temporary file */ }
            _sgBusy = false;
            RefreshSaveGarageCard();
        }
    }

    /// <summary>
    /// Takes the save edited in Save Garage back into the runner it came from: Save Garage writes the title-folder backup
    /// it was given with only that save changed, and its saves folder goes in through the usual backup and swap.
    /// ReVIctory gets it as a new save profile instead, so the profile it came from stays as it was.
    /// </summary>
    private async Task SaveGarageLoadAsync(string label)
    {
        if (_sgBusy) return;
        var runner = SaveRunnerName(label);
        var session = _sgSession;
        if (!SaveGarageRunning || session == null || session.Label != label)
        {
            LocBox.Show(string.Format(Localizer.T("Press Edit in Save Garage on the {0} card first, edit the save there and press Save in Save Garage. Then come back here."), runner),
                "Save Garage", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var reviProfile = label == AutoSaveReVIctory ? SaveGarage.NewProfileName(session.TitleFolder) : null;
        var question = string.Format(Localizer.T("Load the save edited in Save Garage ({0}) into {1}?"), session.Title, runner) + "\n\n" +
            Localizer.T("Only edits you saved in Save Garage are included. Experimental: Save Garage has not been tested with PC saves yet.") + "\n\n" +
            (reviProfile != null
                ? string.Format(Localizer.T("It becomes a new ReVIctory save profile, {0}, used at the next start. The profile it came from stays as it is."), reviProfile)
                : Localizer.T("The saves there now are backed up first, so you can restore them with Restore previous saves."));
        if (LocBox.Show(question, "Save Garage", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        if (reviProfile == null && SaveGarage.Fingerprint(session.Saves) != session.Fingerprint &&
            LocBox.Show(string.Format(Localizer.T("The {0} saves changed after they were opened in Save Garage, probably because the game saved. Loading the edited save replaces those newer saves too (they are backed up first). Load it anyway?"), runner),
                "Save Garage", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        if (RefuseWhileStorageWorkActive("Loading the edited save")) return;

        _sgBusy = true;
        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        RefreshSaveGarageCard();
        var temp = Path.Combine(Path.GetTempPath(), ProductInfo.Name + "-savegarage-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(temp);
            var state = await SaveGarageStateAsync();
            var selection = JsonText(state, "selectionId");
            if (!SaveGarageLocalEdit(state) || selection.Length == 0 || !state.TryGetProperty("platform", out var pl) || pl.ValueKind != System.Text.Json.JsonValueKind.Object)
                throw new InvalidOperationException(Localizer.T("No save handed over from here is open in Save Garage now. Press Edit in Save Garage again."));

            // The whole title folder handed over, with only the edited save changed. When Save Garage cannot write that
            // (it did not read the hand-over as a title folder), it writes the edited slot's folder alone, which goes over
            // a copy of the current saves instead.
            System.Text.Json.JsonElement made;
            var merge = false;
            try
            {
                made = await SaveGaragePostAsync("api/platform/export", new { target = "whiplash", mode = "backup", selectionId = selection, @base = "source" });
            }
            catch (SaveGarageRefusal r) when (r.Code is "platform_need_profile" or "platform_not_a_profile" or "bad_request")
            {
                made = await SaveGaragePostAsync("api/platform/export", new { target = "whiplash", mode = "folder", selectionId = selection });
                merge = true;
            }
            var exportId = JsonText(made, "id");
            if (!System.Text.RegularExpressions.Regex.IsMatch(exportId, "^[0-9a-f]{24}$")) throw new InvalidDataException(Localizer.T("Save Garage did not make the edited save."));

            var exportZip = Path.Combine(temp, "export.zip");
            using (var resp = await _sgHttp!.GetAsync("api/platform/download?id=" + exportId, HttpCompletionOption.ResponseHeadersRead))
            {
                if (!resp.IsSuccessStatusCode) await SaveGarageAnswerAsync(resp);
                if (resp.Content.Headers.ContentLength > SaveGarage.MaxExportBytes) throw new InvalidDataException(Localizer.T("The edited save is too large."));
                await using var from = await resp.Content.ReadAsStreamAsync();
                await using var to = File.Create(exportZip);
                var buffer = new byte[81920];
                long total = 0;
                int n;
                while ((n = await from.ReadAsync(buffer)) > 0)
                {
                    total += n;
                    if (total > SaveGarage.MaxExportBytes) throw new InvalidDataException(Localizer.T("The edited save is too large."));
                    await to.WriteAsync(buffer.AsMemory(0, n));
                }
            }
            var savesZip = Path.Combine(temp, "saves.zip");
            if (reviProfile != null)
            {
                await Task.Run(() =>
                {
                    SaveGarage.SavesFromExport(exportZip, savesZip, merge ? session.Saves : null);
                    InstallReVIctoryProfile(session.TitleFolder, reviProfile, savesZip);
                });
                SetReVIctoryProfile(reviProfile);
                AutoSaveInfoText.Text = string.Format(Localizer.T("ReVIctory starts with the {0} save profile next time. If its window is open, close it first."), reviProfile);
            }
            else
            {
                var errors = await Task.Run(() =>
                {
                    SaveGarage.SavesFromExport(exportZip, savesZip, merge ? session.Saves : null);
                    SaveBackups.Create(session.Saves, DateTime.Now);   // throws, and nothing changes, when the backup fails
                    ReplaceSavesFolder(savesZip, session.Saves);
                    return SaveBackups.Prune(session.Saves);
                });
                ShowPruneErrors(errors);
                AutoSaveInfoText.Text = string.Format(Localizer.T("Backed up your saves, then loaded the save edited in Save Garage into {0}."), runner);
            }
            Log($"Save Garage: the edited save went into {runner}" + (reviProfile != null ? $" as the save profile {reviProfile}." : "."));
            _sgSession = session with { Fingerprint = reviProfile == null ? SaveGarage.Fingerprint(session.Saves) : session.Fingerprint };
        }
        catch (SaveGarageRefusal r) when (r.Code == "xbox_keys_missing")
        {
            ShowSaveGarageNeedsKeys();
        }
        catch (Exception ex)
        {
            LocBox.Show(Localizer.T("Loading the edited save failed:") + " " + ex.Message, "Save Garage", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            try { if (Directory.Exists(temp)) SafeStorage.DeleteTreeNoFollow(temp); } catch { /* temporary files */ }
            _sgBusy = false;
            _autoSaveBusy = false;
            UpdateAutoSaveButtons();
            RefreshSaveGarageCard();
            RefreshSavePage();
            RefreshVictorySavePage();
        }
    }
}
