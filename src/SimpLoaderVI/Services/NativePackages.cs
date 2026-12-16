// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

/// <summary>Complete native Windows runtimes. No archive scripts are executed during installation.</summary>
public static class NativePackages
{
    public sealed record Asset(string Tag, bool Preview, string Name, string Url, long Bytes, string Sha256)
    { public override string ToString() => Tag + (Preview ? " (preview)" : "") + " — " + Name; }
    internal static string GpuLabel(string name)
    {
        var channel = Channel(name);
        if (channel == "amd") return "AMD";
        if (channel == "intel") return "Intel";
        var words = System.Text.RegularExpressions.Regex.Split(name.ToLowerInvariant(), "[^a-z0-9]+");
        return words.Any(w => w is "nvidia" or "geforce") ? "NVIDIA" : "Not specified by the filename";
    }

    public sealed record Layout(string RuntimeExe, List<string> Launchers, List<string> ConfigureScripts);
    public sealed record Manifest(int Format, string Repository, string Version, string Asset, Layout Layout, List<FolderSnapshots.Entry> Files);
    private const string Metadata = ".simploader-native.json";
    public static string PersistentRoot => Path.Combine(Paths.LocalData, "SimpLoaderVI-NativeData");
    public static string Root => Path.Combine(RunnerService.EffectiveRunnersRoot, "native-runtimes");
    public static string OriginKey(RunnerProfile profile) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(RunnerService.NormalizeGitUrl(profile.GitUrl))))[..16];
    public static string DirectoryFor(RunnerProfile profile) => RunnerRegistry.ValidId(profile.Id) ? Path.Combine(Root, profile.Id, OriginKey(profile)) : throw new InvalidDataException("Invalid runner identity.");
    public static string LoaderId(RunnerProfile profile) => "native-" + profile.Id;
    public static string? GitHubRepository(string url)
    {
        if (RunnerService.ProblemWithGitUrl(url) != null || !Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Host != "github.com") return null;
        var parts = uri.AbsolutePath.Trim('/').Split('/');
        return parts.Length == 2 ? parts[0] + "/" + (parts[1].EndsWith(".git", StringComparison.OrdinalIgnoreCase) ? parts[1][..^4] : parts[1]) : null;
    }
    /// <summary>The release channel of a package by its file name: AMD, Intel or the default (NVIDIA / any GPU) builds.
    /// File names change over time (-windows-nvidia-FULL.zip became -windows-FULL.zip), so only the GPU is compared.</summary>
    public static string Channel(string assetName)
    {
        var words = System.Text.RegularExpressions.Regex.Split(assetName.ToLowerInvariant(), "[^a-z0-9]+");
        return words.Any(w => w is "amd" or "radeon") ? "amd" : words.Any(w => w is "intel" or "arc") ? "intel" : "default";
    }

    /// <summary>
    /// Whether a newer package exists in the installed package's own channel. Previews count only when the installed
    /// package is one. An installed build newer than the channel's latest is up to date; tags that cannot be ordered
    /// give Unknown, never a false update. Read-only: nothing is installed.
    /// </summary>
    public static UpdateStatus StatusFor(Manifest installed, IReadOnlyList<Asset> assets)
    {
        var channel = Channel(installed.Asset);
        var installedPreview = assets.FirstOrDefault(a => string.Equals(a.Tag, installed.Version, StringComparison.OrdinalIgnoreCase))?.Preview ?? false;
        var newest = ReleaseVersions.Newest(assets.Where(a => Channel(a.Name) == channel && (installedPreview || !a.Preview)).Select(a => a.Tag));
        if (newest == null) return UpdateStatus.Unknown;
        if (string.Equals(newest, installed.Version, StringComparison.OrdinalIgnoreCase)) return UpdateStatus.UpToDate;
        return ReleaseVersions.Compare(newest, installed.Version) switch { > 0 => UpdateStatus.UpdateAvailable, null => UpdateStatus.Unknown, _ => UpdateStatus.UpToDate };
    }

    public static List<Asset> ParseAssets(string json, string repository)
    {
        if (GitHubRepository("https://github.com/" + repository) != repository) throw new InvalidDataException("Invalid release repository.");
        using var document = JsonDocument.Parse(json);
        var result = new List<Asset>();
        foreach (var release in document.RootElement.EnumerateArray().Take(50))
        {
            if (release.GetProperty("draft").GetBoolean()) continue;
            var tag = release.GetProperty("tag_name").GetString() ?? "";
            foreach (var asset in release.GetProperty("assets").EnumerateArray().Take(100))
            {
                var name = asset.GetProperty("name").GetString() ?? "";
                if (!IsPackageName(name)) continue;
                var url = asset.GetProperty("browser_download_url").GetString() ?? "";
                if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != "https" || uri.Host != "github.com" || uri.UserInfo.Length != 0 || uri.Query.Length != 0 || uri.Fragment.Length != 0 || !uri.AbsolutePath.StartsWith("/" + repository + "/releases/download/", StringComparison.Ordinal)) continue;
                var size = asset.GetProperty("size").GetInt64();
                var digest = asset.TryGetProperty("digest", out var hash) ? hash.GetString() ?? "" : "";
                if (size <= 0 || size > 1L << 30 || !digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase) || !DownloadService.IsSha256(digest[7..])) continue;
                result.Add(new(tag, release.GetProperty("prerelease").GetBoolean(), name, url, size, digest[7..]));
            }
        }
        return result;
    }
    /// <summary>A complete Windows package by file name: a .zip that is not an update, another OS, source or symbols.</summary>
    public static bool IsPackageName(string name)
    {
        var lower = name.ToLowerInvariant();
        return lower.EndsWith(".zip") && !new[] { "update", "linux", "proton", "darwin", "macos", "arm64", "aarch64", "source", "symbols", "pdb" }.Any(lower.Contains);
    }

    /// <summary>
    /// Gitea / Forgejo sites whose releases are read like GitHub's. They publish no per-file digests, so a package is
    /// offered only when its release's SHA256SUMS.txt names it; the download is then checked against that hash.
    /// </summary>
    public static readonly IReadOnlyList<string> GiteaHosts = ["git.larpcity.xyz", "git.gtahub.st"];

    /// <summary>LarpCity's own page of known errors and their fixes.</summary>
    public const string LarpCityErrorGuide = "https://larpcity.xyz/wiki/errors.html";

    /// <summary>True for a LarpCity repository: on git.larpcity.xyz, or its GitHub names (larpcity/larp, gamingwithhomie/larp).</summary>
    public static bool IsLarpCity(string? gitUrl)
    {
        if (string.IsNullOrWhiteSpace(gitUrl) || !Uri.TryCreate(gitUrl.Trim(), UriKind.Absolute, out var uri)) return false;
        if (uri.Host.Equals("git.larpcity.xyz", StringComparison.OrdinalIgnoreCase)) return true;
        if (!uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase)) return false;
        var path = uri.AbsolutePath.Trim('/');
        if (path.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) path = path[..^4];
        return path.Equals("larpcity/larp", StringComparison.OrdinalIgnoreCase) || path.Equals("gamingwithhomie/larp", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Projects known to have moved their releases off GitHub: old owner/name → new repository page.</summary>
    public static readonly IReadOnlyDictionary<string, string> KnownHomes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["larpcity/larp"] = "https://git.larpcity.xyz/larpcity/larp",
        ["gamingwithhomie/larp"] = "https://git.larpcity.xyz/larpcity/larp",
    };

    public sealed record ReleaseSource(string Host, string Repository)
    {
        public bool IsGitHub => Host == "github.com";
        public string Api => IsGitHub ? "https://api.github.com/repos/" + Repository : "https://" + Host + "/api/v1/repos/" + Repository;
    }

    /// <summary>Where a repository URL's releases are read from: github.com or an allowed Gitea site, else null.</summary>
    public static ReleaseSource? SourceOf(string? url)
    {
        if (RunnerService.ProblemWithGitUrl(url) != null || !Uri.TryCreate(url!.Trim(), UriKind.Absolute, out var uri) || !uri.IsDefaultPort) return null;
        var host = uri.Host.ToLowerInvariant();
        if (host != "github.com" && !GiteaHosts.Contains(host)) return null;
        var parts = uri.AbsolutePath.Trim('/').Split('/');
        if (parts.Length != 2) return null;
        var name = parts[1].EndsWith(".git", StringComparison.OrdinalIgnoreCase) ? parts[1][..^4] : parts[1];
        static bool Part(string s) => s is not ("." or "..") && Regex.IsMatch(s, "^[A-Za-z0-9_.-]{1,100}$");
        return Part(parts[0]) && Part(name) ? new(host, parts[0] + "/" + name) : null;
    }

    /// <summary>A file of one of the source's own releases, over https on its own host, with nothing extra in the address.</summary>
    public static bool IsReleaseFile(string? url, ReleaseSource source) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps && uri.IsDefaultPort
        && string.Equals(uri.Host, source.Host, StringComparison.OrdinalIgnoreCase) && uri.UserInfo.Length == 0 && uri.Query.Length == 0 && uri.Fragment.Length == 0
        && uri.AbsolutePath.StartsWith("/" + source.Repository + "/releases/download/", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// A release whose packages are checked against a checksum file it publishes: its SHA256SUMS.txt
    /// (<paramref name="SumsUrl"/>, empty when there is none) or a "&lt;package&gt;.sha256" file beside a package
    /// (<paramref name="Sidecars"/>, by package name).
    /// </summary>
    public sealed record GiteaRelease(string Tag, bool Preview, string SumsUrl, List<(string Name, string Url, long Bytes)> Packages,
        Dictionary<string, string>? Sidecars = null);

    /// <summary>Gitea releases that publish checksums and at least one complete Windows package. Parsing only.</summary>
    public static List<GiteaRelease> ParseGiteaReleases(string json, ReleaseSource source)
    {
        if (source.IsGitHub) throw new InvalidDataException("Not a Gitea source.");
        return ParseChecksumReleases(json, source, skipDigested: false);
    }

    /// <summary>
    /// GitHub releases with packages that GitHub gives no SHA-256 digest for (files uploaded before GitHub added them),
    /// when the release publishes its own checksums for them. Packages with a digest are checked by it instead.
    /// </summary>
    public static List<GiteaRelease> ParseUndigestedGitHubReleases(string json, string repository) =>
        ParseChecksumReleases(json, new ReleaseSource("github.com", repository), skipDigested: true);

    private static List<GiteaRelease> ParseChecksumReleases(string json, ReleaseSource source, bool skipDigested)
    {
        using var document = JsonDocument.Parse(json);
        var result = new List<GiteaRelease>();
        if (document.RootElement.ValueKind != JsonValueKind.Array) return result;
        foreach (var release in document.RootElement.EnumerateArray().Take(50))
        {
            if (release.ValueKind != JsonValueKind.Object || (release.TryGetProperty("draft", out var draft) && draft.ValueKind == JsonValueKind.True)) continue;
            if (!release.TryGetProperty("tag_name", out var tagValue) || tagValue.GetString() is not { Length: > 0 and <= 120 } tag || !release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) continue;
            string? sums = null;
            var packages = new List<(string Name, string Url, long Bytes)>();
            var sidecars = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var asset in assets.EnumerateArray().Take(100))
            {
                var name = asset.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
                var url = asset.TryGetProperty("browser_download_url", out var u) ? u.GetString() ?? "" : "";
                var size = asset.TryGetProperty("size", out var s) && s.TryGetInt64(out var bytes) ? bytes : 0;
                if (!IsReleaseFile(url, source) || size <= 0) continue;
                if (name.Equals("SHA256SUMS.txt", StringComparison.OrdinalIgnoreCase)) { if (size <= 65536) sums = url; }
                else if (name.EndsWith(".zip.sha256", StringComparison.OrdinalIgnoreCase)) { if (size <= 1024) sidecars[name[..^7]] = url; }
                else if (IsPackageName(name) && size <= 1L << 30)
                {
                    var digest = asset.TryGetProperty("digest", out var d) && d.ValueKind == JsonValueKind.String ? d.GetString() ?? "" : "";
                    if (skipDigested && digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase) && DownloadService.IsSha256(digest[7..])) continue;
                    packages.Add((name, url, size));
                }
            }
            var checkable = packages.Where(p => sums != null || sidecars.ContainsKey(p.Name)).ToList();
            if (checkable.Count > 0)
                result.Add(new(tag, release.TryGetProperty("prerelease", out var pre) && pre.ValueKind == JsonValueKind.True, sums ?? "", checkable,
                    sidecars.Where(x => checkable.Any(p => p.Name == x.Key)).ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal)));
        }
        return result;
    }

    /// <summary>"hash  file" lines of a SHA256SUMS.txt. A file listed twice with different hashes is left out.</summary>
    public static Dictionary<string, string> ParseSums(string text)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        var conflicting = new HashSet<string>(StringComparer.Ordinal);
        foreach (var line in text.Split('\n').Take(2000))
        {
            var match = Regex.Match(line.TrimEnd('\r'), @"^([0-9A-Fa-f]{64}) [ *]?([^\s/\\][^/\\]{0,250})$");
            if (!match.Success) continue;
            var (hash, name) = (match.Groups[1].Value.ToUpperInvariant(), match.Groups[2].Value.Trim());
            if (result.TryGetValue(name, out var known) && known != hash) conflicting.Add(name);
            result[name] = hash;
        }
        foreach (var name in conflicting) result.Remove(name);
        return result;
    }

    public static async Task<List<Asset>> ReleasesAsync(RunnerProfile profile, CancellationToken ct, Action<string>? log = null)
    {
        using var primary = CancellationTokenSource.CreateLinkedTokenSource(ct);
        primary.CancelAfter(TimeSpan.FromSeconds(30));

        var source = SourceOf(profile.GitUrl) ?? throw new InvalidDataException("Runtime release installation supports GitHub, git.larpcity.xyz and git.gtahub.st repositories. Use a complete local package for other hosts.");
        if (!source.IsGitHub) return await GiteaAssetsAsync(source, primary.Token, log);
        var registered = source.Repository;
        // A renamed or moved repository still answers under its old name, but its files are served from the new one.
        var repository = CanonicalRepository(await DownloadService.GetApiTextAsync("https://api.github.com/repos/" + registered, primary.Token), registered);
        if (!string.Equals(repository, registered, StringComparison.Ordinal))
            log?.Invoke($"{registered} is now {repository} on GitHub. Its releases are read from there; Edit repository can update the saved URL.");
        var json = await DownloadService.GetApiTextAsync("https://api.github.com/repos/" + repository + "/releases?per_page=30", primary.Token);
        var assets = ParseAssets(json, repository);
        // Older uploads have no GitHub digest: they are offered when the release's own checksum file lists them.
        assets.AddRange(await OptionalLegacyAssetsAsync(
            token => ChecksummedAssetsAsync(ParseUndigestedGitHubReleases(json, repository), token, log),
            ct, log, TimeSpan.FromSeconds(4)));
        if (assets.Count == 0 && (KnownHomes.TryGetValue(repository, out var home) || KnownHomes.TryGetValue(registered, out home)))
            log?.Invoke($"{repository} no longer publishes packages on GitHub; its releases are now at {home}. Use Edit repository to change the URL to {home}.");
        return assets;
    }

    internal static async Task<List<Asset>> OptionalLegacyAssetsAsync(
        Func<CancellationToken, Task<List<Asset>>> fetch, CancellationToken caller, Action<string>? log, TimeSpan budget)
    {
        caller.ThrowIfCancellationRequested();
        using var optional = CancellationTokenSource.CreateLinkedTokenSource(caller);
        optional.CancelAfter(budget);
        try
        {
            var result = await fetch(optional.Token);
            caller.ThrowIfCancellationRequested();
            return result;
        }
        catch (OperationCanceledException) when (!caller.IsCancellationRequested && optional.IsCancellationRequested)
        {
            log?.Invoke("Optional legacy checksum lookup timed out; releases with GitHub digests are still available.");
            return [];
        }
    }

    private static async Task<List<Asset>> GiteaAssetsAsync(ReleaseSource source, CancellationToken ct, Action<string>? log) =>
        await ChecksummedAssetsAsync(ParseGiteaReleases(await DownloadService.GetApiTextAsync(source.Api + "/releases?limit=30", ct), source), ct, log);

    /// <summary>
    /// Packages whose SHA-256 comes from the release's own SHA256SUMS.txt or "&lt;package&gt;.sha256" file. When both
    /// name a package they must agree; a package neither lists, or with conflicting hashes, is not offered.
    /// </summary>
    private static async Task<List<Asset>> ChecksummedAssetsAsync(IEnumerable<GiteaRelease> releases, CancellationToken ct, Action<string>? log)
    {
        var result = new List<Asset>();
        var unlisted = 0;
        // Each checksum file is a separate small request; the newest releases are enough to choose from.
        foreach (var release in releases.Take(12))
        {
            var sums = new Dictionary<string, string>(StringComparer.Ordinal);
            if (release.SumsUrl.Length > 0)
            {
                try { sums = ParseSums(await DownloadService.GetApiTextAsync(release.SumsUrl, ct)); }
                catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or IOException)
                { log?.Invoke($"{release.Tag}: its SHA256SUMS.txt could not be read ({ex.Message})."); }
            }
            foreach (var (name, url, bytes) in release.Packages)
            {
                string? sidecar = null;
                if (release.Sidecars?.TryGetValue(name, out var sidecarUrl) == true)
                {
                    try { sidecar = ParseSidecar(await DownloadService.GetApiTextAsync(sidecarUrl, ct)); }
                    catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or IOException)
                    { log?.Invoke($"{release.Tag}: {name}.sha256 could not be read ({ex.Message})."); }
                }
                sums.TryGetValue(name, out var listed);
                if (listed != null && sidecar != null && !string.Equals(listed, sidecar, StringComparison.OrdinalIgnoreCase))
                {
                    log?.Invoke($"{release.Tag}: SHA256SUMS.txt and {name}.sha256 give different hashes, so {name} is not offered.");
                    continue;
                }
                if ((listed ?? sidecar) is { } hash) result.Add(new(release.Tag, release.Preview, name, url, bytes, hash.ToUpperInvariant()));
                else unlisted++;
            }
        }
        if (unlisted > 0) log?.Invoke($"{unlisted} package(s) have no published checksum and are not offered.");
        return result;
    }

    /// <summary>The hash in a "&lt;file&gt;.sha256" file: its first word when that is 64 hex characters, else null.</summary>
    public static string? ParseSidecar(string text)
    {
        var first = text.Trim().Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";
        return DownloadService.IsSha256(first) ? first.ToUpperInvariant() : null;
    }

    /// <summary>The repository's current owner/name as GitHub reports it (after a rename or transfer), or
    /// <paramref name="registered"/> when the answer has no valid one.</summary>
    public static string CanonicalRepository(string json, string registered)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            var name = document.RootElement.ValueKind == JsonValueKind.Object && document.RootElement.TryGetProperty("full_name", out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "";
            return name.Length > 0 && name.Length <= 200 && GitHubRepository("https://github.com/" + name) == name ? name : registered;
        }
        catch (JsonException) { return registered; }
    }
    public static Layout Inspect(string directory, CancellationToken ct = default)
    {
        var files = FolderSnapshots.EnumerateFiles(directory, ct).ToList();
        var runtimes = files.Where(p => Path.GetFileName(p).Equals("larp.exe", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (runtimes.Length != 1) throw new InvalidDataException("Choose a complete Windows runtime ZIP containing exactly one larp.exe, not an UPDATE or source-code archive.");
        ValidateExecutable(runtimes[0]);
        LocalLoaderService.InspectLarpRuntime(runtimes[0], ct);
        string Relative(string path) => Path.GetRelativePath(directory, path);
        bool Script(string path) => Path.GetExtension(path).ToLowerInvariant() is ".cmd" or ".bat";
        bool Setup(string path) => Path.GetFileNameWithoutExtension(path).Equals("configure", StringComparison.OrdinalIgnoreCase);
        var launchers = files.Where(p => Script(p) && System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileNameWithoutExtension(p), @"^(series[-_ ]?[sx]|launcher|launch|start|play|run)([-_ ].*)?$", System.Text.RegularExpressions.RegexOptions.IgnoreCase) && !new[] { "admin", "defender", "exclusion", "install", "update", "reset", "clean", "delete", "clear", "compile" }.Any(x => Path.GetFileNameWithoutExtension(p).Contains(x, StringComparison.OrdinalIgnoreCase)))
            .Concat(files.Where(p => Path.GetExtension(p).Equals(".exe", StringComparison.OrdinalIgnoreCase) && (Path.GetFileNameWithoutExtension(p).Contains("launcher", StringComparison.OrdinalIgnoreCase) || Path.GetFileNameWithoutExtension(p).Equals("launch", StringComparison.OrdinalIgnoreCase))))
            .Append(runtimes[0]).Select(Relative).Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase).ToList();
        var configurations = files.Where(p => Script(p) && Setup(p)).Select(Relative).ToList();
        foreach (var file in launchers.Concat(configurations).Where(p => Script(p))) ScriptReferences(directory, FolderSnapshots.Resolve(directory, file));
        return new(Relative(runtimes[0]), launchers, configurations);
    }
    public static Manifest? Read(RunnerProfile profile)
    {
        var directory = DirectoryFor(profile); var file = Path.Combine(directory, Metadata);
        if (!File.Exists(file)) return null;
        if (SafeStorage.HasReparsePoint(file) || new FileInfo(file).Length > 8L << 20) throw new InvalidDataException("Invalid native runtime metadata.");
        var manifest = JsonSerializer.Deserialize<Manifest>(File.ReadAllText(file));
        if (manifest is not { Format: 1, Layout: not null, Files: not null } || manifest.Repository != RunnerService.NormalizeGitUrl(profile.GitUrl) || manifest.Files.Count > FolderSnapshots.MaxFiles || string.IsNullOrWhiteSpace(manifest.Layout.RuntimeExe) || manifest.Layout.Launchers == null || manifest.Layout.Launchers.Count > 256 || manifest.Layout.ConfigureScripts == null || manifest.Layout.ConfigureScripts.Count > 32) throw new InvalidDataException("Invalid native runtime metadata.");
        foreach (var relative in manifest.Layout.Launchers.Concat(manifest.Layout.ConfigureScripts).Append(manifest.Layout.RuntimeExe)) FolderSnapshots.Resolve(directory, relative);
        foreach (var entry in manifest.Files) { if (entry == null || entry.Bytes < 0 || !DownloadService.IsSha256(entry.Sha256)) throw new InvalidDataException("Invalid runtime file metadata."); FolderSnapshots.Resolve(directory, entry.Path); }
        return manifest;
    }
    // The full check (every listed file, PE headers, shaders) is costly and the UI asks often: its answer is kept until
    // the metadata file, the exe or SDL3.dll changes, and only while the shader file it found is still there.
    private sealed record ActiveCacheEntry(string Repository, (long, DateTime) MetadataStamp, (long, DateTime) ExeStamp, (long, DateTime) SdlStamp, string Exe, string Shader);
    private static readonly Dictionary<string, ActiveCacheEntry> ActiveCache = new(StringComparer.OrdinalIgnoreCase);
    private static (long, DateTime) Stamp(string path) { var info = new FileInfo(path); return info.Exists ? (info.Length, info.LastWriteTimeUtc) : (-1, default); }

    public static string? ActiveExe(RunnerProfile profile)
    {
        try
        {
            var directory = DirectoryFor(profile);
            var metadataStamp = Stamp(Path.Combine(directory, Metadata));
            if (metadataStamp.Item1 < 0) return null;
            ActiveCacheEntry? hit;
            lock (ActiveCache) ActiveCache.TryGetValue(directory, out hit);
            if (hit != null && hit.Repository == RunnerService.NormalizeGitUrl(profile.GitUrl) && hit.MetadataStamp == metadataStamp && hit.ExeStamp == Stamp(hit.Exe)
                && hit.SdlStamp == Stamp(Path.Combine(Path.GetDirectoryName(hit.Exe)!, "SDL3.dll")) && File.Exists(hit.Shader))
                return hit.Exe;
            var found = ActiveExeChecked(profile, out var shaderPath);
            lock (ActiveCache)
            {
                if (found != null && shaderPath != null)
                    ActiveCache[directory] = new(RunnerService.NormalizeGitUrl(profile.GitUrl), metadataStamp, Stamp(found), Stamp(Path.Combine(Path.GetDirectoryName(found)!, "SDL3.dll")), found, shaderPath);
                else ActiveCache.Remove(directory);
            }
            return found;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or ArgumentException or UnauthorizedAccessException or NotSupportedException) { return null; }
    }

    private static string? ActiveExeChecked(RunnerProfile profile, out string? shaderPath)
    {
        shaderPath = null;
        try
        {
            var manifest = Read(profile); if (manifest == null) return null;
            var exe = FolderSnapshots.Resolve(DirectoryFor(profile), manifest.Layout.RuntimeExe);
            ValidateExecutable(exe);
            var directory = DirectoryFor(profile); var bin = Path.GetDirectoryName(exe)!;
            var shaderPrefix = Path.GetRelativePath(directory, Path.Combine(bin, "shader-replace")) + Path.DirectorySeparatorChar;
            var shader = manifest.Files.FirstOrDefault(entry => entry.Path.StartsWith(shaderPrefix, StringComparison.OrdinalIgnoreCase) && Path.GetExtension(entry.Path).Equals(".dxil", StringComparison.OrdinalIgnoreCase) && File.Exists(FolderSnapshots.Resolve(directory, entry.Path)) && new FileInfo(FolderSnapshots.Resolve(directory, entry.Path)).Length > 0);
            if (shader == null) return null;
            shaderPath = FolderSnapshots.Resolve(directory, shader.Path);
            var sdl = Path.Combine(bin, "SDL3.dll");
            if (LocalLoaderService.RequiresSdl3(exe) && (SafeStorage.HasReparsePoint(sdl) || !File.Exists(sdl) || new FileInfo(sdl).Length == 0)) return null;
            return exe;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or BadImageFormatException or JsonException or ArgumentException or UnauthorizedAccessException) { return null; }
    }

    public static string EntryPath(RunnerProfile profile, string relative)
    {
        var manifest = Read(profile) ?? throw new InvalidDataException("Install the complete runtime package first.");
        if (!manifest.Layout.Launchers.Concat(manifest.Layout.ConfigureScripts).Contains(relative, StringComparer.OrdinalIgnoreCase)) throw new InvalidDataException("The selected file is not a packaged launcher.");
        var path = FolderSnapshots.Resolve(DirectoryFor(profile), relative);
        if (!File.Exists(path)) throw new FileNotFoundException("The selected launcher is missing. Reinstall the complete package.", path);
        return path;
    }
    public static LocalLoader DefaultLoader(RunnerProfile profile, string game = "")
    {
        var loader = profile.NativeLaunch == null ? new LocalLoader { Id = LoaderId(profile), Name = profile.Name, GameExecutable = game } : JsonSerializer.Deserialize<LocalLoader>(JsonSerializer.Serialize(profile.NativeLaunch))!;
        loader.Id = LoaderId(profile); loader.Name = profile.Name;
        loader.FilePath ??= ""; loader.WorkingDirectory ??= ""; loader.GameExecutable ??= "";
        loader.DataDirectory ??= ""; loader.CacheDirectory ??= "";
        loader.Arguments = (loader.Arguments ?? []).Where(x => x != null).ToList();
        if (loader.ConsoleModel is not ("series-s" or "series-x")) loader.ConsoleModel = "series-s";
        if (loader.FrameRate is < 1 or > 240) loader.FrameRate = 30;
        if (string.IsNullOrWhiteSpace(loader.FilePath) && Read(profile) is { } manifest)
        {
            var choices = manifest.Layout.Launchers.Where(x => !Path.GetFileName(x).Equals("larp.exe", StringComparison.OrdinalIgnoreCase)).ToArray();
            var gui = choices.FirstOrDefault(x => Path.GetFileNameWithoutExtension(x).Equals("launcher", StringComparison.OrdinalIgnoreCase));
            if (gui != null || choices.Length == 1) loader.FilePath = EntryPath(profile, gui ?? choices[0]);
        }
        var home = Path.Combine(PersistentRoot, profile.Id, OriginKey(profile));
        if (string.IsNullOrEmpty(loader.DataDirectory)) loader.DataDirectory = Path.Combine(home, "data");
        if (string.IsNullOrEmpty(loader.CacheDirectory)) loader.CacheDirectory = Path.Combine(home, "cache");
        return loader;
    }
    public static void ValidateLaunch(RunnerProfile profile, LocalLoader loader, CancellationToken ct = default)
    {
        if (loader.Id != LoaderId(profile)) throw new InvalidDataException("The native runner identity changed.");
        var manifest = Read(profile) ?? throw new InvalidDataException("Install the complete runtime package first.");
        var runtime = FolderSnapshots.Resolve(DirectoryFor(profile), manifest.Layout.RuntimeExe);
        ValidateExecutable(runtime); LocalLoaderService.InspectLarpRuntime(runtime, ct);
        foreach (var entry in manifest.Files.Where(x => !Mutable(x.Path)))
        {
            ct.ThrowIfCancellationRequested();
            var companion = FolderSnapshots.Resolve(DirectoryFor(profile), entry.Path);
            if (!File.Exists(companion) || new FileInfo(companion).Length == 0 && entry.Bytes > 0)
                throw new InvalidDataException("A packaged runtime file is missing or empty: " + entry.Path + ". Reinstall the complete package.");
        }
        var allowed = manifest.Layout.Launchers.Concat(manifest.Layout.ConfigureScripts).Select(x => EntryPath(profile, x));
        if (!allowed.Contains(loader.FilePath, StringComparer.OrdinalIgnoreCase)) throw new InvalidDataException("Choose a launcher from this runner's installed package. Use Add local runner for files outside that package.");
        if (Path.GetFileNameWithoutExtension(loader.FilePath).ToLowerInvariant() is "series-s" or "series-x")
        {
            foreach (var reference in ScriptReferences(DirectoryFor(profile), loader.FilePath))
            {
                var script = File.ReadAllText(reference);
                if (!script.Contains("run configure.cmd first", StringComparison.OrdinalIgnoreCase) || !script.Contains("game-dir.txt", StringComparison.OrdinalIgnoreCase)) continue;
                var gameFile = Path.Combine(Path.GetDirectoryName(loader.FilePath)!, "game-dir.txt");
                if (!File.Exists(gameFile)) throw new InvalidDataException("Run configure.cmd once for this installed package before launching Series S/X. It saves the game location; you do not need to enter it again in SimpLoader.");
                if (SafeStorage.HasReparsePoint(gameFile) || new FileInfo(gameFile).Length > 32768) throw new InvalidDataException("The package's saved game location is invalid. Run configure.cmd again.");
                var game = File.ReadAllText(gameFile).Trim().Trim('"');
                if (script.Contains("game_scarlett_master.exe", StringComparison.OrdinalIgnoreCase) && (!Path.IsPathFullyQualified(game) || !File.Exists(Path.Combine(game, "game_scarlett_master.exe")))) throw new InvalidDataException("This package's saved game folder no longer contains game_scarlett_master.exe. Run its configure.cmd again; SimpLoader does not need a second game path.");
            }
        }
        if (Path.GetFileName(loader.FilePath).Equals("larp.exe", StringComparison.OrdinalIgnoreCase) && !loader.LarpRuntime) throw new InvalidDataException("Direct larp.exe launch needs the advanced game/data/cache settings. A packaged launcher script or launcher application handles its own setup.");
    }
    public static void InstallArchive(RunnerProfile profile, string archive, Asset asset, CancellationToken ct = default)
    {
        ValidateLocation(profile);
        if (!DownloadService.IsSha256(asset.Sha256) || !FolderSnapshots.Hash(archive, ct).Equals(asset.Sha256, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Runtime ZIP checksum mismatch. The current installation was kept.");
        if (new FileInfo(archive).Length != asset.Bytes) throw new InvalidDataException("Runtime ZIP size mismatch.");
        var directory = DirectoryFor(profile); var staging = directory + ".new-" + Guid.NewGuid().ToString("N");
        try
        {
            SafeStorage.ExtractZip(archive, staging, FolderSnapshots.MaxFiles, FolderSnapshots.MaxBytes, name => Path.GetFileName(name).Equals(Metadata, StringComparison.OrdinalIgnoreCase) ? throw new InvalidDataException("The archive contains reserved ownership metadata.") : name);
            PublishStaging(profile, staging, asset.Tag, asset.Name, ct);
        }
        finally { if (Directory.Exists(staging)) SafeStorage.DeleteOwnedDirectory(staging, Root); }
    }
    public static void PublishBuild(RunnerProfile profile, string builtExe, string version, CancellationToken ct)
    {
        ValidateLocation(profile);
        LocalLoaderService.InspectLarpRuntime(builtExe, ct);
        var staging = DirectoryFor(profile) + ".new-" + Guid.NewGuid().ToString("N");
        try
        {
            FolderSnapshots.CopyBounded(Path.GetDirectoryName(builtExe)!, staging, ct, relative => relative.Replace('\\', '/').Split('/').Any(x => x is "deps" or "build" or "incremental" or ".fingerprint" or ".git") || new[] { ".pdb", ".rlib", ".rmeta", ".lib", ".exp", ".d" }.Contains(Path.GetExtension(relative), StringComparer.OrdinalIgnoreCase));
            PublishStaging(profile, staging, version, "Source build", ct);
        }
        finally { if (Directory.Exists(staging)) SafeStorage.DeleteOwnedDirectory(staging, Root); }
    }
    private static void PublishStaging(RunnerProfile profile, string staging, string version, string asset, CancellationToken ct)
    {
        if (RunnerService.StorageRootProblem is { } problem) throw new InvalidDataException(problem);
        var layout = Inspect(staging, ct); var directory = DirectoryFor(profile);
        var payload = FolderSnapshots.EnumerateFiles(staging, ct).Select(file => new FolderSnapshots.Entry(Path.GetRelativePath(staging, file), new FileInfo(file).Length, FolderSnapshots.Hash(file, ct))).ToList();
        if (Directory.Exists(directory))
        {
            var previous = Read(profile) ?? throw new InvalidDataException("The existing runtime folder has no ownership record. Its files were kept.");
            if (PackageHome(previous.Layout) != PackageHome(layout)) throw new InvalidDataException("This release changes the runtime folder layout. Add it as a separate runner entry so existing data and folder registrations remain intact.");
            var managed = previous.Files.ToDictionary(x => x.Path, StringComparer.OrdinalIgnoreCase);
            foreach (var old in previous.Files.Where(x => Path.GetExtension(x.Path).ToLowerInvariant() is ".cmd" or ".bat" or ".ps1"))
            {
                var path = FolderSnapshots.Resolve(directory, old.Path);
                if (File.Exists(path) && !FolderSnapshots.Hash(path, ct).Equals(old.Sha256, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("A packaged script has been edited: " + old.Path + ". The current installation was kept; review your edits before updating.");
            }
            var preserve = staging + ".state";
            try
            {
                // Copy only mutable/unmanaged state. Limits fail before the live installation is touched.
                FolderSnapshots.CopyBounded(directory, preserve, ct, relative => relative == Metadata || managed.ContainsKey(relative) && !Mutable(relative) && !Directory.Exists(Path.Combine(directory, relative)));
                foreach (var entry in FolderSnapshots.EnumerateFiles(preserve, ct))
                {
                    var relative = Path.GetRelativePath(preserve, entry); var target = FolderSnapshots.Resolve(staging, relative);
                    if (File.Exists(target) && !Mutable(relative)) throw new InvalidDataException("A user file conflicts with the new package: " + relative + ". The current installation was kept.");
                    Directory.CreateDirectory(Path.GetDirectoryName(target)!); File.Copy(entry, target, true);
                }
            }
            finally { if (Directory.Exists(preserve)) SafeStorage.DeleteOwnedDirectory(preserve, Root); }
        }
        Inspect(staging, ct); // Preserved files must not invalidate the package.
        File.WriteAllText(Path.Combine(staging, Metadata), JsonSerializer.Serialize(new Manifest(1, RunnerService.NormalizeGitUrl(profile.GitUrl), version, asset, layout, payload)));
        ct.ThrowIfCancellationRequested(); SafeStorage.SwapDirectory(staging, directory);
    }
    private static bool Mutable(string relative) => RuntimePackages.IsMutable(relative) || Path.GetFileName(relative).Equals("game-dir.txt", StringComparison.OrdinalIgnoreCase);
    private static void ValidateExecutable(string file)
    {
        using var input = File.OpenRead(file); using var pe = new PEReader(input);
        if (pe.PEHeaders.CoffHeader.Machine != Machine.Amd64 || pe.PEHeaders.PEHeader?.Magic != PEMagic.PE32Plus) throw new InvalidDataException("The runtime is not a Windows x64 executable. Source archives and Git LFS pointer files are not runnable packages.");
    }
    private static List<string> ScriptReferences(string directory, string script)
    {
        if (new FileInfo(script).Length > 1L << 20) throw new InvalidDataException("Launcher script exceeds its inspection limit.");
        var result = new List<string>();
        foreach (Match match in Regex.Matches(File.ReadAllText(script), "(?i)-File\\s+\"%~dp0([^\"%\\r\\n]+\\.ps1)\""))
        {
            var file = FolderSnapshots.Resolve(Path.GetDirectoryName(script)!, match.Groups[1].Value);
            if (!SafeStorage.IsStrictlyInside(file, directory) || !File.Exists(file) || new FileInfo(file).Length == 0 || new FileInfo(file).Length > 1L << 20) throw new InvalidDataException("The packaged launcher helper is missing, linked or invalid: " + match.Groups[1].Value);
            result.Add(file);
        }
        return result;
    }
    public static (List<string> Roots, List<string> Data) Protection()
    {
        var result = new List<string>(); var data = new List<string>();
        if (!Directory.Exists(Root) || SafeStorage.HasReparsePoint(Root)) return (result, data);
        var count = 0;
        foreach (var entry in Directory.EnumerateDirectories(Root).Take(501))
        {
            if (!RunnerRegistry.ValidId(Path.GetFileName(entry)) || SafeStorage.HasReparsePoint(entry)) continue;
            foreach (var origin in Directory.EnumerateDirectories(entry).Take(65))
            {
                if (++count > 1000) throw new IOException("Too many native runtimes to protect safely.");
                if (!Regex.IsMatch(Path.GetFileName(origin), "^[A-F0-9]{16}$") || SafeStorage.HasReparsePoint(origin)) continue;
                result.Add(origin); // Orphaned/corrupt runtime data is not cleanup debris.
                try
                {
                    var file = Path.Combine(origin, Metadata);
                    if (!File.Exists(file) || SafeStorage.HasReparsePoint(file) || new FileInfo(file).Length > 8L << 20) continue;
                    var manifest = JsonSerializer.Deserialize<Manifest>(File.ReadAllText(file));
                    if (manifest?.Layout == null || string.IsNullOrWhiteSpace(manifest.Layout.RuntimeExe) || !File.Exists(FolderSnapshots.Resolve(origin, manifest.Layout.RuntimeExe))) continue;
                    var relative = PackageHome(manifest.Layout);
                    var home = relative.Length == 0 ? origin : FolderSnapshots.Resolve(origin, relative);
                    foreach (var name in new[] { "data", "cache", "mods" }) data.Add(Path.Combine(home, name));
                }
                catch (Exception ex) when (ex is IOException or InvalidDataException or JsonException or ArgumentException or UnauthorizedAccessException) { }
            }
        }
        return (result, data);
    }
    private static string PackageHome(Layout layout)
    {
        var directory = Path.GetDirectoryName(layout.RuntimeExe) ?? "";
        return Path.GetFileName(directory).Equals("bin", StringComparison.OrdinalIgnoreCase) ? Path.GetDirectoryName(directory) ?? "" : directory;
    }
    private static void ValidateLocation(RunnerProfile profile)
    {
        if (!profile.IsNativeRepository) throw new InvalidDataException("This entry is not a native runtime repository.");
        if (RunnerService.StorageRootProblem is { } problem) throw new InvalidDataException(problem);
        if (SafeStorage.HasReparsePoint(DirectoryFor(profile))) throw new InvalidDataException("Linked runtime installation folders are refused.");
    }
}
