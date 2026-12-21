// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SimpLoaderVI.Services;

/// <summary>How this copy was installed, which decides how it updates.</summary>
public enum UpdateInstallKind
{
    /// <summary>Installed by Setup (its program-file list, or unins000.exe from the old Inno installer, beside the exe): the new Setup runs silently and restarts the app.</summary>
    Installer,
    /// <summary>The portable zip: the files are swapped in place with a journal, so a failure or "Restore" puts them back.</summary>
    Portable
}

public sealed record LauncherUpdateResult(
    bool HasRelease,
    bool IsUpdateAvailable,
    string? LatestVersion,
    string? ReleaseUrl,
    string? DownloadUrl,
    string? ReleaseNotes,
    string Message,
    long AssetSize = 0,
    string? Sha256 = null,
    string? ChecksumsUrl = null,
    string? AssetName = null,
    string? SignatureUrl = null);

/// <summary>
/// Self-update from this app's own GitHub releases (<see cref="ProductInfo.UpdateRepository"/>, never upstream). A release
/// carries SimpLoaderVI-vX.Y.Z-Setup-win-x64.exe, SimpLoaderVI-vX.Y.Z-Portable-win-x64.zip, SHA256SUMS.txt and
/// SHA256SUMS.txt.sig.
/// <list type="bullet">
/// <item>Only https downloads from the repository's release URLs (and GitHub's release-asset hosts they redirect to)
/// are followed, with size limits. SHA256SUMS.txt must carry a valid offline signature (<see cref="UpdateSignature"/>);
/// then each file is checked against it and, when GitHub reports one, the asset's own SHA-256 digest.</item>
/// <item>An installed copy (SimpLoaderVI Setup, or the Inno Setup installer up to 4.0.1) runs the new Setup with
/// <see cref="SetupOptions.UpdateArguments"/> and --log; Setup waits for the app to close, installs and starts it again with
/// --after-update. (4.0.1 and earlier passed the old installer's /VERYSILENT ... /AUTOUPDATE, which Setup still accepts.)</item>
/// <item>A portable copy is updated by <see cref="PortableUpdate"/> (journaled in-place swap with rollback) and restarted
/// with "--wait-pid &lt;pid&gt; --after-update &lt;old version&gt;".</item>
/// </list>
/// Programs aren't code-signed. The signed checksums stop files that were changed or published after signing (for example
/// through a taken-over GitHub account) from being installed, but they vouch for what CI built: see <see cref="UpdateSignature"/>.
/// </summary>
public sealed class LauncherUpdateService
{
    /// <summary>
    /// Version of the running launcher, from the assembly (the release workflow sets &lt;Version&gt; from the git tag).
    /// </summary>
    public static readonly string CurrentVersionString = GetCurrentVersion();

    private static string GetCurrentVersion()
    {
        var v = typeof(LauncherUpdateService).Assembly.GetName().Version;
        return v == null ? "0.0.0" : $"{v.Major}.{v.Minor}.{Math.Max(v.Build, 0)}";
    }

    public const string ExeName = "SimpLoaderVI.exe";
    /// <summary>Left beside the exe by the Inno Setup installer used up to 4.0.1 (SimpLoaderVI Setup writes <see cref="Installation.ManifestName"/>).</summary>
    public const string UninstallerName = Installation.InnoUninstaller;
    public const string ChecksumsName = "SHA256SUMS.txt";
    private const string OldSuffix = ".update-old";   // left by versions before 2.2.6; cleaned on start
    private const string WorkPrefix = "SimpLoaderVI-update-";
    public const long MaxPackageBytes = 1L << 30;     // 1 GB: a release is far below this
    private const int MaxRedirects = 5;

    /// <summary>"--wait-pid &lt;pid&gt;": the updated launcher waits for the old one to exit, then cleans up.</summary>
    public const string WaitPidArg = "--wait-pid";
    /// <summary>"--after-update &lt;version&gt;": started by an update from that version (Setup passes no version).</summary>
    public const string AfterUpdateArg = "--after-update";

    /// <summary>Set at start when this process was started by an update: the version it replaced ("" when unknown).</summary>
    public static string? UpdatedFrom { get; private set; }

    private static readonly HttpClient Http = CreateClient();
    private static readonly ReleaseCache Metadata = new(Http);

    private static HttpClient CreateClient()
    {
        // Redirects are followed by hand, so each hop can be checked against the trusted hosts.
        var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false }) { Timeout = TimeSpan.FromMinutes(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd($"{ProductInfo.Name}/{CurrentVersionString}");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    private static string DataDir => Paths.Root;

    /// <summary>Old *.update-old files and Setup work folders the last update left behind, removed on the next start.</summary>
    private static string CleanupListPath => Path.Combine(DataDir, "update-cleanup.txt");

    /// <summary>
    /// The folder of the real exe on disk. Environment.ProcessPath is correct for single-file publish too,
    /// where AppContext.BaseDirectory can point to a temp extraction folder.
    /// </summary>
    public static string InstallDir
    {
        get
        {
            var exe = Environment.ProcessPath;
            if (string.IsNullOrEmpty(exe) || !File.Exists(exe)) exe = Path.Combine(AppContext.BaseDirectory, ExeName);
            return Path.GetDirectoryName(exe)!;
        }
    }

    public static UpdateInstallKind InstallKind => KindOf(InstallDir);

    public static UpdateInstallKind KindOf(string folder) =>
        Installation.IsSetupFolder(folder) ? UpdateInstallKind.Installer : UpdateInstallKind.Portable;

    /// <summary>True for build output (bin\Debug, bin\Release, or anything inside the source tree): never updated in place.</summary>
    public static bool IsDevelopmentFolder(string folder)
    {
        if (Regex.IsMatch(Path.GetFullPath(folder) + Path.DirectorySeparatorChar, @"[\\/]bin[\\/](Debug|Release)[\\/]", RegexOptions.IgnoreCase)) return true;
        for (var dir = new DirectoryInfo(folder); dir != null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "SimpLoaderVI.csproj"))) return true;
        return false;
    }

    /// <summary>
    /// False without a release repository, and for a development build (installing there would overwrite the build
    /// output), so the update opens the release page instead.
    /// </summary>
    public static bool CanSelfUpdate => ProductInfo.UpdateRepository != null && !IsDevelopmentFolder(InstallDir);

    // ---------------------------------------------------------------- release check

    private static string LatestReleaseApi => $"https://api.github.com/repos/{ProductInfo.UpdateRepository}/releases/latest";

    public async Task<LauncherUpdateResult> CheckForUpdateAsync(CancellationToken ct = default, bool refresh = false)
    {
        if (ProductInfo.UpdateRepository == null)
            return new(false, false, null, null, null, null,
                "Update checks will be available when a SimpLoaderVI release repository is configured.");
        string json;
        try { json = await Metadata.GetAsync(LatestReleaseApi, ct, refresh); }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        { return new(false, false, null, null, null, null, $"No releases published yet (current: v{CurrentVersionString})."); }
        return ParseRelease(json, Version.Parse(CurrentVersionString), InstallKind, ProductInfo.UpdateRepository);
    }

    /// <summary>
    /// Reads a GitHub "latest release" answer: the version from a vX.Y.Z tag, and the package for this kind of install
    /// with its checksum file. A release without a trusted package or checksum file is shown but not offered for install.
    /// </summary>
    public static LauncherUpdateResult ParseRelease(string json, Version current, UpdateInstallKind kind, string repository)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object) throw new InvalidDataException("The release information is not valid.");
        var tag = Str(root, "tag_name")?.Trim() ?? "";
        var page = Str(root, "html_url");
        if (page != null && !(Uri.TryCreate(page, UriKind.Absolute, out var pageUri) && pageUri.Scheme == Uri.UriSchemeHttps && pageUri.Host == "github.com")) page = null;
        var notes = Str(root, "body");
        if (!Regex.IsMatch(tag, @"^v?\d+\.\d+\.\d+$") || !Version.TryParse(tag.TrimStart('v', 'V'), out var latest))
            return new(true, false, tag, page, null, notes, $"Latest release: {tag} (current: v{CurrentVersionString}).");
        if (Norm(latest) <= Norm(current))
            return new(true, false, tag, page, null, notes, $"You are up to date (v{CurrentVersionString}).");

        var name = PackageName(latest, kind);
        var package = FindAsset(root, name, repository);
        var sums = FindAsset(root, ChecksumsName, repository);
        if (package is not { } p || sums is not { } s)
            return new(true, true, tag, page, null, notes, $"Update available: {tag} (current: v{CurrentVersionString}). Its download is not ready yet.");
        if (FindAsset(root, UpdateSignature.FileName, repository) is not { } sig)
            return new(true, true, tag, page, null, notes, $"Update available: {tag} (current: v{CurrentVersionString}). It isn't signed for in-app updates, so download it from the release page.");
        long size = p.TryGetProperty("size", out var sizeEl) && sizeEl.TryGetInt64(out var n) ? n : 0;
        // GitHub adds "digest": "sha256:<hex>" to assets; when present it must agree with SHA256SUMS.txt too.
        var digest = Str(p, "digest");
        var sha = digest != null && digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase) ? digest[7..].ToLowerInvariant() : null;
        return new(true, true, tag, page, Str(p, "browser_download_url"), notes,
            $"Update available: {tag} (current: v{CurrentVersionString}).", size, sha, Str(s, "browser_download_url"), name, Str(sig, "browser_download_url"));
    }

    public static string PackageName(Version version, UpdateInstallKind kind) =>
        $"{ProductInfo.Name}-v{Norm(version)}-" + (kind == UpdateInstallKind.Installer ? "Setup-win-x64.exe" : "Portable-win-x64.zip");

    private static JsonElement? FindAsset(JsonElement release, string name, string repository)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return null;
        foreach (var asset in assets.EnumerateArray())
        {
            if (Str(asset, "name") != name) continue;
            var url = Str(asset, "browser_download_url");
            return url != null && Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Host == "github.com" && TrustedAsset(uri, repository) ? asset : null;
        }
        return null;
    }

    /// <summary>
    /// The only addresses an update download may use: https on the default port, no user info, and either this
    /// repository's release downloads on github.com or GitHub's release-asset hosts that those redirect to.
    /// </summary>
    public static bool TrustedAsset(Uri uri, string repository) =>
        uri.IsAbsoluteUri && uri.Scheme == Uri.UriSchemeHttps && uri.IsDefaultPort && string.IsNullOrEmpty(uri.UserInfo) &&
        (uri.Host == "github.com" && uri.AbsolutePath.StartsWith("/" + repository + "/releases/download/", StringComparison.Ordinal) ||
         uri.Host is "release-assets.githubusercontent.com" or "objects.githubusercontent.com");

    /// <summary>The lower-case SHA-256 for <paramref name="fileName"/> in a SHA256SUMS.txt, or null when it is not listed.</summary>
    public static string? ExpectedHash(string sums, string fileName)
    {
        var m = Regex.Match(sums, @"(?m)^([a-fA-F0-9]{64})[ \t]+\*?" + Regex.Escape(fileName) + @"[ \t]*\r?$");
        return m.Success ? m.Groups[1].Value.ToLowerInvariant() : null;
    }

    private static string? Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    /// <summary>Compares major.minor.build only (assembly versions carry a 4th part, tags don't).</summary>
    private static Version Norm(Version v) => new(v.Major, Math.Max(0, v.Minor), Math.Max(0, v.Build));

    // ---------------------------------------------------------------- download

    private static async Task<HttpResponseMessage> OpenAssetAsync(Uri address, CancellationToken ct)
    {
        var repository = ProductInfo.UpdateRepository ?? throw new InvalidOperationException("No SimpLoaderVI release repository is configured.");
        for (var i = 0; i <= MaxRedirects; i++)
        {
            if (!TrustedAsset(address, repository)) throw new IOException("The update download address is not trusted: " + address.Host);
            var response = await Http.GetAsync(address, HttpCompletionOption.ResponseHeadersRead, ct);
            if ((int)response.StatusCode is 301 or 302 or 303 or 307 or 308)
            {
                var next = response.Headers.Location;
                response.Dispose();
                if (next == null) throw new IOException("The update download redirected nowhere.");
                address = next.IsAbsoluteUri ? next : new Uri(address, next);
                continue;
            }
            if (!response.IsSuccessStatusCode)
            {
                var code = (int)response.StatusCode;
                response.Dispose();
                throw new IOException("The update download is not available (HTTP " + code + ").");
            }
            return response;
        }
        throw new IOException("The update download redirected too often.");
    }

    // One budget for all redirects, response headers and body reads for each small asset.
    internal static async Task<T> WithMetadataDeadlineAsync<T>(string stage, TimeSpan budget,
        Func<CancellationToken, Task<T>> fetch, CancellationToken ct)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(budget);
        try { return await fetch(deadline.Token); }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested && deadline.IsCancellationRequested)
        {
            throw new TimeoutException($"Timed out while downloading the {stage}. Nothing was installed. Try Update app now again.");
        }
    }

    /// <summary>Downloads the package into <paramref name="work"/> and verifies it. Returns its path.</summary>
    private static async Task<string> DownloadVerifiedAsync(LauncherUpdateResult release, string work, Action<string> onStatus, CancellationToken ct)
    {
        if (release.DownloadUrl == null || release.ChecksumsUrl == null || release.AssetName == null)
            throw new InvalidOperationException("This release has no download yet.");
        if (release.SignatureUrl == null || release.LatestVersion == null)
            throw new InvalidOperationException("This release isn't signed for in-app updates. Download it from the release page.");
        var repository = ProductInfo.UpdateRepository ?? throw new InvalidOperationException("No SimpLoaderVI release repository is configured.");

        onStatus("Downloading the release checksums...");
        var sumBytes = await WithMetadataDeadlineAsync("release checksums", TimeSpan.FromSeconds(15), async token =>
        {
            using var response = await OpenAssetAsync(new Uri(release.ChecksumsUrl), token);
            return await DownloadService.ReadBoundedAsync(response.Content, UpdateSignature.MaximumSumsBytes, token);
        }, ct);
        onStatus("Downloading the release signature...");
        var signature = await WithMetadataDeadlineAsync("release signature", TimeSpan.FromSeconds(15), async token =>
        {
            using var response = await OpenAssetAsync(new Uri(release.SignatureUrl), token);
            return await DownloadService.ReadBoundedAsync(response.Content, UpdateSignature.MaximumBytes, token);
        }, ct);
        onStatus("Verifying the release signature and checksums...");
        if (!UpdateSignature.Verify(repository, release.LatestVersion, sumBytes, System.Text.Encoding.ASCII.GetString(signature)))
            throw new InvalidDataException("The release checksums aren't signed with the SimpLoaderVI release key, so nothing was downloaded. Report this on GitHub.");
        var sums = System.Text.Encoding.UTF8.GetString(sumBytes);
        var expected = ExpectedHash(sums, release.AssetName) ?? throw new InvalidDataException("The release checksums do not list " + release.AssetName + ".");
        if (release.Sha256 != null && release.Sha256 != expected)
            throw new InvalidDataException("The release checksums do not agree with GitHub's digest for " + release.AssetName + ".");

        var target = Path.Combine(work, release.AssetName);
        var partial = target + ".part";
        onStatus("Downloading update...");
        using (var resp = await OpenAssetAsync(new Uri(release.DownloadUrl), ct))
        {
            var total = resp.Content.Headers.ContentLength ?? release.AssetSize;
            if (total > MaxPackageBytes) throw new InvalidDataException("The update is larger than expected.");
            await using var source = await resp.Content.ReadAsStreamAsync(ct);
            await using var file = new FileStream(partial, FileMode.CreateNew, FileAccess.Write, FileShare.None, 131072, true);
            var buffer = new byte[131072];
            long done = 0;
            var lastPercent = -1;
            int read;
            while ((read = await source.ReadAsync(buffer, ct)) > 0)
            {
                done += read;
                if (done > MaxPackageBytes) throw new InvalidDataException("The update is larger than expected.");
                await file.WriteAsync(buffer.AsMemory(0, read), ct);
                var percent = total > 0 ? (int)Math.Min(100, done * 100 / total) : -1;
                if (percent >= 0 && percent != lastPercent)
                {
                    lastPercent = percent;
                    onStatus($"Downloading update... {percent}%");
                }
            }
        }

        onStatus("Checking the download...");
        if (release.AssetSize > 0 && new FileInfo(partial).Length != release.AssetSize)
            throw new InvalidDataException("The download is incomplete.");
        if (!string.Equals(await DownloadService.Sha256FileAsync(partial, ct), expected, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("The download does not match the release checksum.");
        File.Move(partial, target);
        return target;
    }

    // ---------------------------------------------------------------- install

    /// <summary>
    /// Downloads and verifies the update, installs it and starts the new version. The caller shuts the launcher down
    /// when this returns. On any failure the installed version stays as it was (a portable swap is rolled back).
    /// </summary>
    public async Task DownloadAndApplyUpdateAsync(LauncherUpdateResult release, Action<string> onStatus, CancellationToken ct = default, Action? onCommit = null)
    {
        if (!CanSelfUpdate) throw new InvalidOperationException("This copy of SimpLoaderVI cannot update itself. Download the new version from the release page.");
        var installDir = InstallDir;
        var kind = KindOf(installDir);
        if (kind == UpdateInstallKind.Portable) PortableUpdate.EnsureInstallable(installDir);

        // A new folder for each attempt: nothing that was already in %TEMP% is deleted or reused.
        var work = Path.Combine(Path.GetTempPath(), WorkPrefix + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        var keepWork = false;
        try
        {
            var package = await DownloadVerifiedAsync(release, work, onStatus, ct);
            ct.ThrowIfCancellationRequested();
            if (kind == UpdateInstallKind.Installer)
            {
                onCommit?.Invoke();
                ct.ThrowIfCancellationRequested();
                onStatus("Starting the installer...");
                var info = new ProcessStartInfo(package) { UseShellExecute = false, WorkingDirectory = work };
                foreach (var arg in SetupOptions.UpdateArguments) info.ArgumentList.Add(arg);
                info.ArgumentList.Add("--log");
                info.ArgumentList.Add(Path.Combine(DataDir, "update-setup.log"));
                Directory.CreateDirectory(DataDir);
                using (Process.Start(info) ?? throw new IOException("The installer could not be started.")) { }
                // Setup is running from the work folder: it is removed on the next start instead.
                keepWork = true;
                RememberForCleanup(work);
                return;
            }

            onStatus("Unpacking the update...");
            var extracted = Path.Combine(work, "files");
            var newRoot = await Task.Run(() => PortableUpdate.Extract(package, extracted), ct);
            ct.ThrowIfCancellationRequested();
            onCommit?.Invoke();
            ct.ThrowIfCancellationRequested();
            onStatus("Installing update...");
            await Task.Run(() => PortableUpdate.Apply(newRoot, installDir, CurrentVersionString, release.LatestVersion?.TrimStart('v', 'V') ?? ""));

            onStatus("Restarting launcher...");
            try
            {
                var info = new ProcessStartInfo(Path.Combine(installDir, ExeName)) { UseShellExecute = false, WorkingDirectory = installDir };
                info.ArgumentList.Add(WaitPidArg);
                info.ArgumentList.Add(Environment.ProcessId.ToString(System.Globalization.CultureInfo.InvariantCulture));
                info.ArgumentList.Add(AfterUpdateArg);
                info.ArgumentList.Add(CurrentVersionString);
                using (Process.Start(info) ?? throw new IOException("The updated launcher could not be started.")) { }
            }
            catch (Exception ex)
            {
                // The new files could not be started: put the old ones back so this copy keeps working.
                try { PortableUpdate.RestorePrevious(installDir); }
                catch (Exception restore) { LogProblem("restore after a failed restart failed: " + restore.Message); }
                throw new IOException("The updated launcher could not be started, so the previous version was put back. " + ex.Message, ex);
            }
        }
        finally
        {
            if (!keepWork)
            {
                try { SafeStorage.DeleteOwnedDirectory(work, Path.GetTempPath()); }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException) { /* %TEMP%, harmless */ }
            }
        }
    }

    /// <summary>The portable version that "Restore previous version" would bring back, or null.</summary>
    public static string? PreviousVersion
    {
        get
        {
            if (InstallKind != UpdateInstallKind.Portable) return null;
            var journal = PortableUpdate.ReadJournal(InstallDir);
            return journal != null && journal.FromVersion.Length > 0 && (journal.ToVersion == CurrentVersionString || PortableUpdate.IsInterrupted(journal))
                ? journal.FromVersion : null;
        }
    }

    /// <summary>The (from, to) versions of a portable update that was interrupted halfway, or null.</summary>
    public static (string From, string To)? InterruptedUpdate
    {
        get
        {
            if (InstallKind != UpdateInstallKind.Portable) return null;
            var journal = PortableUpdate.ReadJournal(InstallDir);
            return PortableUpdate.IsInterrupted(journal) ? (journal!.FromVersion, journal.ToVersion) : null;
        }
    }

    /// <summary>Starts this launcher again; the new copy waits for this one to exit. The caller shuts down when this returns.</summary>
    public static void Restart()
    {
        var exe = Environment.ProcessPath ?? throw new InvalidOperationException("The launcher's own file was not found.");
        var info = new ProcessStartInfo(exe) { UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(exe)! };
        info.ArgumentList.Add(WaitPidArg);
        info.ArgumentList.Add(Environment.ProcessId.ToString(System.Globalization.CultureInfo.InvariantCulture));
        using (Process.Start(info) ?? throw new IOException("SimpLoaderVI could not be started again.")) { }
    }

    /// <summary>Puts the previous portable version back and starts it. The caller shuts the launcher down when this returns.</summary>
    public static void RestorePreviousAndRestart()
    {
        var installDir = InstallDir;
        var restored = PortableUpdate.RestorePrevious(installDir);
        var info = new ProcessStartInfo(Path.Combine(installDir, ExeName)) { UseShellExecute = false, WorkingDirectory = installDir };
        info.ArgumentList.Add(WaitPidArg);
        info.ArgumentList.Add(Environment.ProcessId.ToString(System.Globalization.CultureInfo.InvariantCulture));
        using (Process.Start(info) ?? throw new IOException("Version " + restored + " was restored but could not be started. Start SimpLoaderVI again.")) { }
    }

    // ---------------------------------------------------------------- after an update

    /// <summary>Writes an update problem to %LocalAppData%\SimpLoaderVI\update.log. Never throws.</summary>
    public static void LogProblem(string text)
    {
        try
        {
            Directory.CreateDirectory(DataDir);
            File.AppendAllText(Path.Combine(DataDir, "update.log"), $"[{DateTime.Now}] v{CurrentVersionString}: {text}{Environment.NewLine}");
        }
        catch { /* logging must never break the launcher */ }
    }

    private static void RememberForCleanup(string path)
    {
        try
        {
            Directory.CreateDirectory(DataDir);
            File.AppendAllLines(CleanupListPath, new[] { path });
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { LogProblem("could not remember " + path + " for cleanup: " + e.Message); }
    }

    /// <summary>
    /// At start: notes whether an update started this process ("--after-update"), waits for the old process
    /// ("--wait-pid &lt;pid&gt;") to exit so the settings it saves while closing are the ones this one loads, then removes
    /// what earlier updates left (in the background). Never throws; anything still in use is tried again next start.
    /// </summary>
    public static void FinishUpdate(string[] args)
    {
        var after = Array.IndexOf(args, AfterUpdateArg);
        if (after >= 0)
            UpdatedFrom = after + 1 < args.Length && Regex.IsMatch(args[after + 1], @"^\d+\.\d+\.\d+$") ? args[after + 1] : "";
        var i = Array.IndexOf(args, WaitPidArg);
        if (i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out var pid))
        {
            try
            {
                using var old = Process.GetProcessById(pid);
                old.WaitForExit(10000);
            }
            catch (Exception e) when (e is ArgumentException or InvalidOperationException) { /* already gone */ }
        }

        _ = Task.Run(() =>
        {
            try
            {
                PortableUpdate.CleanTrash(InstallDir);
                if (!File.Exists(CleanupListPath)) return;
                var left = new List<string>();
                var temp = Path.GetTempPath();
                foreach (var entry in File.ReadAllLines(CleanupListPath).Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    try
                    {
                        if (entry.EndsWith(OldSuffix, StringComparison.OrdinalIgnoreCase))
                        {
                            if (File.Exists(entry)) File.Delete(entry);
                        }
                        else if (Path.GetFileName(entry).StartsWith(WorkPrefix, StringComparison.Ordinal) && SafeStorage.IsStrictlyInside(entry, temp))
                        {
                            SafeStorage.DeleteOwnedDirectory(entry, temp);
                        }
                    }
                    catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException) { left.Add(entry); }
                }
                if (left.Count == 0) File.Delete(CleanupListPath);
                else File.WriteAllLines(CleanupListPath, left);
            }
            catch (Exception e) { LogProblem("update cleanup failed: " + e.Message); }
        });
    }
}

/// <summary>
/// Installs a verified portable zip over the running app folder. Windows allows renaming files that are in use, so each
/// file the update replaces is moved into _previous-version (same volume) and the new file is copied in, with a journal
/// written after every step. Files not in the package (loaders, user files) are never touched. Any failure restores the
/// backup; "Restore previous version" uses the same journal. Ported from RustyLlama's updater.
/// </summary>
public static class PortableUpdate
{
    public const string BackupFolderName = "_previous-version";
    public const string TrashFolderName = "_update-trash";
    private const string JournalName = "update-journal.json";
    public const int MaxEntries = 5000;
    public const long MaxUnpackedBytes = 2L * 1024 * 1024 * 1024;

    public sealed class Journal
    {
        public string FromVersion { get; set; } = "";
        public string ToVersion { get; set; } = "";
        public List<string> Replaced { get; set; } = [];
        public List<string> Added { get; set; } = [];
        /// <summary>
        /// True once every file is in place, false while the update is running (so false after it was interrupted, e.g.
        /// by a power cut). Null in journals written before 2.2.13, which only ever finished or rolled back.
        /// </summary>
        public bool? Completed { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public string? RecoveryProblem { get; set; }
    }

    /// <summary>True when the journal belongs to an update that was interrupted before all of its files were in place.</summary>
    public static bool IsInterrupted(Journal? journal) => journal is { Completed: false } && journal.FromVersion.Length > 0;

    /// <summary>Refuses development output, folders without the exe, and folders the current user cannot write.</summary>
    public static void EnsureInstallable(string appDir)
    {
        var full = Path.GetFullPath(appDir);
        if (LauncherUpdateService.IsDevelopmentFolder(full))
            throw new InvalidOperationException("This copy is a development build. Updates install only into a SimpLoaderVI folder made from a release.");
        if (!File.Exists(Path.Combine(full, LauncherUpdateService.ExeName)))
            throw new InvalidOperationException("The app folder does not contain " + LauncherUpdateService.ExeName + ".");
        if (SafeStorage.HasReparsePoint(full)) throw new InvalidOperationException("The app folder is (or is inside) a link or junction. Update manually.");
        var probe = Path.Combine(full, ".update-probe-" + Guid.NewGuid().ToString("N"));
        try { File.WriteAllText(probe, ""); File.Delete(probe); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException("SimpLoaderVI cannot write to its folder (" + full + "). Move the portable folder somewhere your account can write, or update manually.", ex);
        }
    }

    /// <summary>
    /// Checks the archive (entry count, sizes, no absolute/escaping/duplicate/link entries, no reserved folder names,
    /// the exe present at the root or in one wrapping folder) and returns that root's prefix ("" or "Folder/").
    /// </summary>
    public static string InspectPackage(string zipPath)
    {
        using var zip = ZipFile.OpenRead(zipPath);
        if (zip.Entries.Count is < 1 or > MaxEntries) throw new InvalidDataException("The update archive has an unexpected number of entries.");
        long size = 0;
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in zip.Entries)
        {
            var name = e.FullName.Replace('\\', '/');
            size += e.Length;
            if (name.Length > 512 || name.StartsWith('/') || name.Contains(':') || name.Split('/').Any(x => x == "..") || !names.Add(name) ||
                (e.ExternalAttributes >> 16 & 0xF000) == 0xA000 || size > MaxUnpackedBytes)
                throw new InvalidDataException("The update archive is unsafe or too large: " + e.FullName);
        }
        var exe = LauncherUpdateService.ExeName;
        string prefix;
        if (names.Contains(exe)) prefix = "";
        else
        {
            var wrapped = names.Where(n => n.Count(c => c == '/') == 1 && n.EndsWith("/" + exe, StringComparison.OrdinalIgnoreCase)).ToList();
            if (wrapped.Count != 1) throw new InvalidDataException(exe + " was not found in the update archive. Please update manually.");
            prefix = wrapped[0][..^exe.Length];
        }
        foreach (var name in names)
        {
            if (!name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("The update archive has files outside its app folder.");
            var top = name[prefix.Length..].Split('/')[0];
            if (top.Equals(BackupFolderName, StringComparison.OrdinalIgnoreCase) || top.Equals(TrashFolderName, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The update archive uses a reserved folder name.");
        }
        return prefix;
    }

    /// <summary>Extracts a checked package into a new empty folder and returns the folder that holds the exe.</summary>
    public static string Extract(string zipPath, string destination)
    {
        var prefix = InspectPackage(zipPath);
        if (Directory.Exists(destination)) throw new IOException("The unpack folder already exists: " + destination);
        SafeStorage.ExtractZip(zipPath, destination, MaxEntries, MaxUnpackedBytes, name => name);
        return prefix.Length == 0 ? Path.GetFullPath(destination) : Path.GetFullPath(Path.Combine(destination, prefix.TrimEnd('/')));
    }

    private static string Inside(string root, string relative)
    {
        var baseDir = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        var full = Path.GetFullPath(Path.Combine(baseDir, relative));
        if (!full.StartsWith(baseDir, StringComparison.OrdinalIgnoreCase)) throw new IOException("Path escapes the app folder: " + relative);
        return full;
    }

    private static void MoveInto(string source, string destination)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.Move(source, destination, true);
    }

    public static Journal? ReadJournal(string appDir)
    {
        var folder = Path.Combine(appDir, BackupFolderName);
        if (!Directory.Exists(folder)) return null;
        try
        {
            if (SafeStorage.HasReparsePoint(folder)) throw new IOException("Recovery folder is a link.");
            var journalPath = Path.Combine(folder, JournalName);
            // Stopped before the journal was written: nothing was replaced yet (any file it moved would be here), so
            // there is nothing to recover and later updates may go ahead. Leftover *.tmp journals do not count.
            if (!File.Exists(journalPath) && !Directory.EnumerateFileSystemEntries(folder).Any(e => !e.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase)))
                return null;
            var journal = JsonSerializer.Deserialize<Journal>(File.ReadAllText(journalPath));
            if (journal == null || string.IsNullOrWhiteSpace(journal.FromVersion) || journal.Replaced == null || journal.Added == null)
                throw new IOException("Recovery journal is incomplete.");
            foreach (var relative in journal.Replaced.Concat(journal.Added))
                if (string.IsNullOrWhiteSpace(relative) || Path.IsPathRooted(relative) || relative.Contains(':') || relative.Replace('\\', '/').Split('/').Any(p => p is ".." or "."))
                    throw new IOException("Recovery journal contains an invalid path.");
            return journal;
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return new Journal { FromVersion = "unknown", Completed = false,
                RecoveryProblem = "The recovery journal cannot be read. Keep " + folder + " and recover the previous files manually. " + ex.Message };
        }
    }

    /// <summary>Removes leftovers of earlier swaps (files of an exited process can be deleted by now). Failures are ignored.</summary>
    public static void CleanTrash(string appDir)
    {
        var trash = Path.Combine(appDir, TrashFolderName);
        try { if (Directory.Exists(trash)) SafeStorage.DeleteOwnedDirectory(trash, appDir); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException) { /* tried again next start */ }
    }

    /// <summary>Applies the extracted update to <paramref name="appDir"/>. On failure the original files are restored and the error rethrown.</summary>
    public static void Apply(string extractedDir, string appDir, string fromVersion, string toVersion)
    {
        appDir = Path.GetFullPath(appDir);
        extractedDir = Path.GetFullPath(extractedDir);
        var backup = Path.Combine(appDir, BackupFolderName);
        var trash = Path.Combine(appDir, TrashFolderName);
        // An unfinished earlier update keeps the only copy of the files it replaced: it must be restored first, never retired.
        if (IsInterrupted(ReadJournal(appDir)))
            throw new InvalidOperationException("An earlier update did not finish. Use Restore previous version first.");
        // Retire the previous backup. Its files may have belonged to a process that has exited since, so move rather than delete.
        if (Directory.Exists(backup)) MoveDirectory(backup, Path.Combine(trash, "old-backup-" + Guid.NewGuid().ToString("N")));
        Directory.CreateDirectory(backup);
        var journal = new Journal { FromVersion = fromVersion, ToVersion = toVersion, Completed = false };
        var journalPath = Path.Combine(backup, JournalName);
        void Save()
        {
            var temp = journalPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    JsonSerializer.Serialize(stream, journal);
                    stream.Flush(true);
                }
                File.Move(temp, journalPath, true);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
        Save();
        try
        {
            var files = Directory.EnumerateFiles(extractedDir, "*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint })
                .Select(f => Path.GetRelativePath(extractedDir, f))
                // The exe goes last, so a failure leaves the old one in place for as long as possible.
                .OrderBy(r => r.Equals(LauncherUpdateService.ExeName, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var relative in files)
            {
                var target = Inside(appDir, relative);
                var replacing = File.Exists(target);
                if (replacing) journal.Replaced.Add(relative);
                else journal.Added.Add(relative);
                // Record intent durably BEFORE moving the only copy. Restore tolerates an intent not yet executed.
                Save();
                if (replacing) MoveInto(target, Inside(backup, relative));
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Copy(Path.Combine(extractedDir, relative), target, false);
            }
            journal.Completed = true;
            Save();
        }
        catch
        {
            Restore(appDir, journal);
            throw;
        }
    }

    /// <summary>Restores the version recorded in the backup folder and returns it.</summary>
    public static string RestorePrevious(string appDir)
    {
        appDir = Path.GetFullPath(appDir);
        var journal = ReadJournal(appDir) ?? throw new InvalidOperationException("No previous version is available to restore.");
        if (journal.RecoveryProblem != null) throw new InvalidOperationException(journal.RecoveryProblem);
        Restore(appDir, journal);
        return journal.FromVersion;
    }

    private static void Restore(string appDir, Journal journal)
    {
        var backup = Path.Combine(appDir, BackupFolderName);
        var trash = Path.Combine(appDir, TrashFolderName, "rollback-" + Guid.NewGuid().ToString("N"));
        var errors = new List<string>();
        foreach (var relative in journal.Added)
        {
            try { var current = Inside(appDir, relative); if (File.Exists(current)) MoveInto(current, Inside(trash, relative)); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { errors.Add(relative + ": " + ex.Message); }
        }
        foreach (var relative in journal.Replaced)
        {
            try
            {
                var saved = Inside(backup, relative);
                var current = Inside(appDir, relative);
                // No saved file: intent had not executed, or this file was already restored. Keep current untouched.
                if (File.Exists(saved))
                {
                    if (File.Exists(current)) MoveInto(current, Inside(trash, relative));
                    MoveInto(saved, current);
                }
                else if (!File.Exists(current)) errors.Add(relative + ": both current and previous files are missing");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { errors.Add(relative + ": " + ex.Message); }
        }
        if (errors.Count == 0) MoveDirectory(backup, Path.Combine(appDir, TrashFolderName, "used-backup-" + Guid.NewGuid().ToString("N")));
        else throw new IOException("Some files could not be restored. The previous files remain in " + backup + ".\n" + string.Join("\n", errors.Take(5)));
    }

    private static void MoveDirectory(string source, string destination)
    {
        if (!Directory.Exists(source)) return;
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        Directory.Move(source, destination);
    }
}
