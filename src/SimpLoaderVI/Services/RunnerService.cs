// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

public enum UpdateStatus { NotInstalled, UpToDate, UpdateAvailable, Unknown }

/// <summary>Installs requirements, downloads the runner's source with git and builds it.</summary>
public sealed class RunnerService
{
    private readonly DependencyService _dependencies = new();

    public static string CustomRunnersRoot { get; set; } = "";
    public static string CustomCacheRoot { get; set; } = "";
    public static string? StorageRootProblem => string.IsNullOrWhiteSpace(CustomRunnersRoot) ? null : SafeStorage.ProblemWithCustomFolder(CustomRunnersRoot);

    public static string EffectiveRunnersRoot =>
        !string.IsNullOrWhiteSpace(CustomRunnersRoot) ? CustomRunnersRoot : Paths.Root;

    /// <summary>The folder that holds every runner's source folder. Only its children are ever deleted.</summary>
    public static string SourcesRoot => Path.Combine(EffectiveRunnersRoot, "sources");
    public static string SourceDir(RunnerProfile p) => RunnerRegistry.ValidId(p.Id) ? Path.Combine(SourcesRoot, p.Id) : throw new InvalidOperationException("Invalid runner identity.");
    /// <summary>
    /// The runner's built exe. A Custom Runner that builds Darner makes darner.exe instead of victory.exe: when
    /// victory.exe is not there but darner.exe is, beside it in the same folder, that one is used.
    /// </summary>
    public static string ExePath(RunnerProfile p) => p.IsNativeRepository ? NativePackages.ActiveExe(p) ?? BuildExePath(p) : RuntimePackages.ActiveExe(p) ?? BuildExePath(p);

    public static string BuildExePath(RunnerProfile p)
    {
        var path = Path.Combine(SourceDir(p), p.Exe);
        if (p.IsCustom && !File.Exists(path) && AlternateExePath(p) is { } alternate && File.Exists(alternate)) return alternate;
        return path;
    }

    /// <summary>darner.exe beside a Custom Runner's victory.exe, or null for any other runner or exe name.</summary>
    public static string? AlternateExePath(RunnerProfile p) =>
        p.IsCustom && string.Equals(Path.GetFileName(p.Exe), "victory.exe", StringComparison.OrdinalIgnoreCase)
            ? Path.Combine(SourceDir(p), Path.GetDirectoryName(p.Exe) ?? "", "darner.exe")
            : null;

    /// <summary>
    /// The folder the pipeline cache lives in: the chosen custom folder, or %LOCALAPPDATA%\victory. The cache itself is
    /// always a child of it, so clearing the cache can never delete the chosen folder or anything else in it.
    /// </summary>
    public static string PipelineCacheContainer =>
        !string.IsNullOrWhiteSpace(CustomCacheRoot)
            ? CustomCacheRoot
            : Path.Combine(SimpLoaderVI.Services.Paths.LocalData, "victory");

    public static string PipelineCacheDir =>
        Path.Combine(PipelineCacheContainer, string.IsNullOrWhiteSpace(CustomCacheRoot) ? "cache" : SafeStorage.OwnedCacheFolderName);

    public static long GetDirectorySize(string path)
    {
        if (!Directory.Exists(path)) return 0;
        long total = 0;
        // Junctions and symbolic links are not followed: a link to another drive (or back up the tree) is not counted.
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true,
            AttributesToSkip = FileAttributes.ReparsePoint
        };
        try
        {
            foreach (var file in new DirectoryInfo(path).EnumerateFiles("*", options))
            {
                try { total += file.Length; } catch { /* ignore locked/inaccessible files */ }
            }
        }
        catch { /* ignore */ }
        return total;
    }

    public static string FormatBytes(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double size = bytes;
        var idx = 0;
        while (size >= 1024 && idx < units.Length - 1)
        {
            size /= 1024;
            idx++;
        }
        return $"{size:0.##} {units[idx]}";
    }


    public bool IsInstalled(RunnerProfile p) => p.IsNativeRepository ? NativePackages.ActiveExe(p) != null : File.Exists(ExePath(p));

    /// <summary>Short git revision of the installed source, or "" if unknown.</summary>
    public async Task<string> GetInstalledVersionAsync(RunnerProfile p, CancellationToken ct = default)
    {
        if (p.IsNativeRepository) return NativePackages.Read(p)?.Version ?? "";
        try { if (RuntimePackages.Read(RuntimePackages.DirectoryFor(p)) is { } runtime) return runtime.Version; }
        catch (Exception ex) when (ex is IOException or InvalidDataException or JsonException or ArgumentException or UnauthorizedAccessException) { return ""; }
        var dir = SourceDir(p);
        if (!Directory.Exists(Path.Combine(dir, ".git"))) return "";
        try { return await GetHeadAsync(dir, ct); }
        catch { return ""; }
    }

    /// <summary>
    /// Why <paramref name="url"/> cannot be used as a runner's git URL, or null when it can. Only plain https
    /// repository addresses are accepted: no other scheme, no user name or password, no query, and nothing git
    /// could read as an option.
    /// </summary>
    public static string? ProblemWithBranch(string? branch)
    {
        if (string.IsNullOrEmpty(branch)) return null;
        if (branch.Length > 100 || branch != branch.Trim()) return "A branch name is at most 100 characters, without spaces around it.";
        if (branch.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-' or '/')))
            return "A branch name may use only letters, digits, '.', '_', '-' and '/'.";
        if (branch[0] is '-' or '/' or '.' || branch.EndsWith('/') || branch.EndsWith('.') || branch.EndsWith(".lock", StringComparison.OrdinalIgnoreCase)
            || branch.Contains("..", StringComparison.Ordinal) || branch.Contains("//", StringComparison.Ordinal) || branch.Contains("/.", StringComparison.Ordinal)
            || branch.Equals("HEAD", StringComparison.Ordinal))
            return "That is not a valid branch name.";
        return null;
    }

    /// <summary>The branch a profile downloads, or null for the repository's default branch.</summary>
    public static string? BranchOf(RunnerProfile p) => string.IsNullOrWhiteSpace(p.Branch) || ProblemWithBranch(p.Branch) != null ? null : p.Branch;

    public static string? ProblemWithGitUrl(string? url)
    {
        url = (url ?? "").Trim();
        if (url.Length == 0) return "No URL is set.";
        if (url.StartsWith('-')) return "The URL cannot start with '-'.";
        if (url.Any(c => char.IsWhiteSpace(c) || char.IsControl(c) || c is '"' or '\'' or '`' or '<' or '>' or '|' or '^' or '%' or '\\'))
            return "The URL contains spaces, quotes or other characters a repository address does not have.";
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            return "Use an https:// address, for example https://github.com/owner/repository.";
        if (uri.UserInfo.Length > 0) return "Remove the user name or password from the URL.";
        if (uri.Query.Length > 0 || uri.Fragment.Length > 0) return "Remove the ?query or #part from the URL.";
        if (uri.HostNameType != UriHostNameType.Dns || !uri.Host.Contains('.')) return "The URL needs a web host name, such as github.com.";
        if (uri.AbsolutePath.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries).Length < 2)
            return "The URL needs the owner and the repository, for example https://github.com/owner/repository.";
        return null;
    }

    /// <summary>The address git would use, compared without case, a trailing '/' or ".git".</summary>
    public static string NormalizeGitUrl(string? url)
    {
        url = (url ?? "").Trim().TrimEnd('/');
        if (url.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) url = url[..^4];
        return url.TrimEnd('/').ToLowerInvariant();
    }

    // ls-remote results for a short while: the startup health check, the update badge and the Nvidia page ask for
    // the same repositories within seconds of each other.
    private static readonly Dictionary<string, (string Head, DateTime At)> RemoteHeads = new();
    private static readonly TimeSpan RemoteHeadLifetime = TimeSpan.FromSeconds(60);

    /// <summary>
    /// The commit the remote default branch points at. Returns null when the repository could not be reached
    /// (offline, missing, bad URL) and "" when it answered without a usable commit.
    /// </summary>
    private static async Task<string?> GetRemoteHeadAsync(string gitUrl, string? branch, CancellationToken ct)
    {
        if (ProblemWithGitUrl(gitUrl) != null || ProblemWithBranch(branch) != null) return null;
        var key = NormalizeGitUrl(gitUrl) + (string.IsNullOrEmpty(branch) ? "" : "#" + branch);
        Task<string?> pending;
        lock (RemoteHeads)
        {
            if (RemoteHeads.TryGetValue(key, out var hit) && DateTime.UtcNow - hit.At < RemoteHeadLifetime) return hit.Head;
            // Checks that start together (startup health check, update badge) share one ls-remote instead of each
            // starting git. The shared call has its own time limit; each caller still stops waiting on its own token.
            if (!RemoteHeadsInFlight.TryGetValue(key, out pending!))
            {
                pending = AskRemoteHeadAsync(gitUrl.Trim(), branch, key);
                RemoteHeadsInFlight[key] = pending;
            }
        }
        return await pending.WaitAsync(ct);
    }

    private static readonly Dictionary<string, Task<string?>> RemoteHeadsInFlight = new();

    private static async Task<string?> AskRemoteHeadAsync(string gitUrl, string? branch, string key)
    {
        try
        {
            using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            return await AskRemoteHeadCoreAsync(gitUrl, branch, key, limit.Token);
        }
        catch (OperationCanceledException) { return null; }
        finally { lock (RemoteHeads) RemoteHeadsInFlight.Remove(key); }
    }

    private static async Task<string?> AskRemoteHeadCoreAsync(string gitUrl, string? branch, string key, CancellationToken ct)
    {
        await Task.Yield();   // the caller registers this task before any of it runs
        var lines = new List<string>();
        var code = await GitRecovery.RunAsync(
            ["ls-remote", "--", gitUrl, string.IsNullOrEmpty(branch) ? "HEAD" : "refs/heads/" + branch], null,
            s => { lock (lines) lines.Add(s); }, ct);
        if (code != 0)
        {
            string said;
            lock (lines) said = string.Join("\n", lines);
            var problem = RemoteProblemText(gitUrl, said);
            lock (RemoteHeads)
            {
                if (RemoteProblems.Count >= 256 && !RemoteProblems.ContainsKey(key)) RemoteProblems.Remove(RemoteProblems.Keys.First());
                RemoteProblems[key] = problem;
            }
            return null;
        }

        string remote;
        lock (lines)
        {
            remote = lines.Select(l => l.Trim())
                .FirstOrDefault(l => l.Length >= 40 && l[..40].All(Uri.IsHexDigit))?[..40] ?? "";
        }
        lock (RemoteHeads)
        {
            if (RemoteHeads.Count >= 256 && !RemoteHeads.ContainsKey(key)) RemoteHeads.Remove(RemoteHeads.MinBy(x => x.Value.At).Key);
            RemoteHeads[key] = (remote, DateTime.UtcNow);
            RemoteProblems.Remove(key);
        }
        return remote;
    }

    /// <summary>True when a runner follows its newest tagged version instead of the latest commit.</summary>
    public static bool UsesTags(RunnerProfile p) => string.Equals(p.Channel, RunnerProfile.TagsChannel, StringComparison.Ordinal);

    private static readonly Dictionary<string, ((string Tag, string Commit)? Latest, DateTime At)> RemoteTags = new();

    /// <summary>
    /// The newest version tag of a repository and the commit it points at, or null when it can't be read or has no
    /// usable tag. Release candidates and other pre-releases are only chosen when there is no plain version.
    /// </summary>
    public static async Task<(string Tag, string Commit)?> GetLatestTagAsync(string gitUrl, CancellationToken ct)
    {
        if (ProblemWithGitUrl(gitUrl) != null) return null;
        var key = NormalizeGitUrl(gitUrl);
        lock (RemoteTags)
            if (RemoteTags.TryGetValue(key, out var hit) && DateTime.UtcNow - hit.At < RemoteHeadLifetime) return hit.Latest;
        var lines = new List<string>();
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
        limit.CancelAfter(TimeSpan.FromSeconds(60));
        var code = await GitRecovery.RunAsync(["ls-remote", "--tags", "--", gitUrl.Trim()], null, s => { lock (lines) lines.Add(s); }, limit.Token);
        if (code != 0)
        {
            string said;
            lock (lines) said = string.Join("\n", lines);
            lock (RemoteHeads) RemoteProblems[key] = RemoteProblemText(gitUrl, said);
            return null;
        }
        List<string> copy;
        lock (lines) copy = lines.ToList();
        var latest = LatestTag(copy);
        lock (RemoteTags) RemoteTags[key] = (latest, DateTime.UtcNow);
        return latest;
    }

    /// <summary>Picks the newest version tag from ls-remote --tags output (annotated tags use their ^{} commit).</summary>
    public static (string Tag, string Commit)? LatestTag(IEnumerable<string> lsRemote)
    {
        var commits = new Dictionary<string, string>(StringComparer.Ordinal);
        var peeled = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var raw in lsRemote)
        {
            var parts = raw.Trim().Split('\t');
            if (parts.Length != 2 || parts[0].Length != 40 || !parts[0].All(Uri.IsHexDigit) || !parts[1].StartsWith("refs/tags/", StringComparison.Ordinal)) continue;
            var name = parts[1]["refs/tags/".Length..];
            if (name.EndsWith("^{}", StringComparison.Ordinal)) peeled[name[..^3]] = parts[0];
            else commits[name] = parts[0];
        }
        var usable = commits.Keys.Where(t => ProblemWithTag(t) == null && VersionParts(t).Count > 0).ToList();
        if (usable.Count == 0) return null;
        var stable = usable.Where(t => !IsPreRelease(t)).ToList();
        var pick = (stable.Count > 0 ? stable : usable).OrderByDescending(t => t, Comparer<string>.Create(CompareVersions)).First();
        return (pick, peeled.GetValueOrDefault(pick) ?? commits[pick]);
    }

    /// <summary>Why a tag name can't be used, or null. The same characters as a branch name, plus '+'.</summary>
    public static string? ProblemWithTag(string tag) =>
        string.IsNullOrEmpty(tag) || tag.Length > 100 || tag[0] is '-' or '.' or '/' || tag.Contains("..", StringComparison.Ordinal) || tag.EndsWith(".lock", StringComparison.OrdinalIgnoreCase)
        || tag.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-' or '/' or '+'))
            ? "That is not a usable tag name." : null;

    private static bool IsPreRelease(string tag)
    {
        var t = tag.ToLowerInvariant();
        return new[] { "rc", "alpha", "beta", "pre", "preview", "nightly", "dev", "test" }.Any(w => System.Text.RegularExpressions.Regex.IsMatch(t, @"(^|[^a-z])" + w + @"([^a-z]|$)"));
    }

    private static List<int> VersionParts(string tag) =>
        System.Text.RegularExpressions.Regex.Matches(tag, @"\d+").Select(m => int.TryParse(m.Value, out var n) ? n : int.MaxValue).ToList();

    private static int CompareVersions(string a, string b)
    {
        var x = VersionParts(a); var y = VersionParts(b);
        for (var i = 0; i < Math.Max(x.Count, y.Count); i++)
        {
            var c = (i < x.Count ? x[i] : -1).CompareTo(i < y.Count ? y[i] : -1);
            if (c != 0) return c;
        }
        return string.CompareOrdinal(a, b);
    }

    /// <summary>What the remote side of an update check compares with: the newest tag's commit, or the branch's head.</summary>
    private static async Task<string?> RemoteTargetAsync(RunnerProfile p, CancellationToken ct) =>
        UsesTags(p) ? (await GetLatestTagAsync(p.GitUrl, ct))?.Commit ?? null : await GetRemoteHeadAsync(p.GitUrl, BranchOf(p), ct);

    // Why the last ls-remote of a repository failed. Kept so Readiness can say so without asking the server again.
    private static readonly Dictionary<string, string> RemoteProblems = new();

    /// <summary>A plain explanation of a failed ls-remote from what git printed.</summary>
    public static string RemoteProblemText(string gitUrl, string gitOutput)
    {
        var host = Uri.TryCreate(gitUrl.Trim(), UriKind.Absolute, out var uri) ? uri.Host : "the server";
        if (gitOutput.Contains("not found", StringComparison.OrdinalIgnoreCase) || gitOutput.Contains("terminal prompts disabled", StringComparison.OrdinalIgnoreCase)
            || gitOutput.Contains("could not read Username", StringComparison.OrdinalIgnoreCase) || gitOutput.Contains("Authentication failed", StringComparison.OrdinalIgnoreCase))
            return $"{gitUrl.Trim()} was not found. The repository may have been renamed, moved, made private or removed: check the project page and use Edit repository to update the address.";
        if (gitOutput.Contains("Could not resolve host", StringComparison.OrdinalIgnoreCase) || gitOutput.Contains("Failed to connect", StringComparison.OrdinalIgnoreCase)
            || gitOutput.Contains("timed out", StringComparison.OrdinalIgnoreCase) || gitOutput.Contains("unable to access", StringComparison.OrdinalIgnoreCase))
            return $"Could not connect to {host}. The site may be blocked on your network or temporarily down.";
        if (gitOutput.Contains("Remote branch", StringComparison.OrdinalIgnoreCase) || gitOutput.Contains("couldn't find remote ref", StringComparison.OrdinalIgnoreCase))
            return "The chosen branch does not exist in this repository any more. Use Edit repository to choose another branch.";
        return $"git could not read {gitUrl.Trim()}.";
    }

    /// <summary>Why the last remote check of this runner failed, or null when it worked or was never made. Never contacts the server.</summary>
    public static string? RemoteProblem(RunnerProfile p)
    {
        var key = NormalizeGitUrl(p.GitUrl) + (!UsesTags(p) && BranchOf(p) is { } b ? "#" + b : "");
        lock (RemoteHeads) return RemoteProblems.GetValueOrDefault(key);
    }

    /// <summary>Forgets the cached remote commits, so the next check asks the server again (after an update).</summary>
    public static void ForgetRemoteHeads()
    {
        lock (RemoteHeads) { RemoteHeads.Clear(); RemoteProblems.Clear(); }
        lock (RemoteTags) RemoteTags.Clear();
    }

    /// <summary>Compares the installed revision with the remote default branch (needs internet).</summary>
    public async Task<UpdateStatus> CheckForUpdateAsync(RunnerProfile p, CancellationToken ct = default, bool sourceOnly = false)
    {
        if (p.IsNativeRepository && !sourceOnly) return await NativeStatusAsync(p, ct);
        // sourceOnly: runners without a built exe (Nvidia page) count as installed when the git clone exists.
        if (sourceOnly ? !HasSource(p) : !IsInstalled(p)) return UpdateStatus.NotInstalled;
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(20));

            var local = await GetHeadAsync(SourceDir(p), cts.Token, full: true);
            if (local == "") return UpdateStatus.Unknown;

            var remote = await RemoteTargetAsync(p, cts.Token);
            if (string.IsNullOrEmpty(remote)) return UpdateStatus.Unknown;

            return string.Equals(local, remote, StringComparison.OrdinalIgnoreCase)
                ? UpdateStatus.UpToDate
                : UpdateStatus.UpdateAvailable;
        }
        catch
        {
            return UpdateStatus.Unknown;   // offline, git missing, timeout ...
        }
    }

    /// <summary>A native runtime's update state from its release list (cached, read-only), in the channel it was installed from.</summary>
    private async Task<UpdateStatus> NativeStatusAsync(RunnerProfile p, CancellationToken ct)
    {
        if (!IsInstalled(p)) return UpdateStatus.NotInstalled;
        try
        {
            if (NativePackages.Read(p) is not { } manifest) return UpdateStatus.Unknown;
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(20));
            return NativePackages.StatusFor(manifest, await NativePackages.ReleasesAsync(p, cts.Token));
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested) { return UpdateStatus.Unknown; }
    }

    public async Task<RunnerHealthState> CheckHealthAsync(RunnerProfile p, CancellationToken ct = default)
    {
        try
        {
            if (p.IsNativeRepository)
                return await NativeStatusAsync(p, ct) switch
                {
                    UpdateStatus.NotInstalled => RunnerHealthState.NotInstalled,
                    UpdateStatus.UpdateAvailable => RunnerHealthState.UpdateAvailable,
                    UpdateStatus.UpToDate => RunnerHealthState.UpToDate,
                    _ => RunnerHealthState.Unknown,
                };
            if (!IsInstalled(p)) return RunnerHealthState.NotInstalled;
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(15));

            var remote = await RemoteTargetAsync(p, cts.Token);
            if (remote == null)
                return RunnerHealthState.Unknown;

            if (!IsInstalled(p))
                return RunnerHealthState.NotInstalled;

            var local = await GetHeadAsync(SourceDir(p), cts.Token, full: true);
            if (local != "" && remote != "" && !string.Equals(local, remote, StringComparison.OrdinalIgnoreCase))
                return RunnerHealthState.UpdateAvailable;

            return RunnerHealthState.UpToDate;
        }
        catch
        {
            return RunnerHealthState.Unknown;
        }
    }

    public static bool HasSource(RunnerProfile p) => Directory.Exists(Path.Combine(SourceDir(p), ".git"));

    /// <summary>
    /// True when a source folder without .git may be removed before cloning: only when it is empty (what a failed
    /// clone leaves). A folder with files in it, such as a build copied there by hand, is never deleted
    /// (upstream issue 245).
    /// </summary>
    public static bool MayReplaceSourceFolder(string dir) =>
        !Directory.Exists(dir) || !Directory.EnumerateFileSystemEntries(dir).Any();

    // ---- Previous build (one step back) ----

    /// <summary>The folder that holds every runner's previous build. Only its children are ever deleted.</summary>
    public static string PreviousRoot => Path.Combine(EffectiveRunnersRoot, "previous");
    public static string PreviousDir(RunnerProfile p) => Path.Combine(PreviousRoot, p.Id);
    private const string PreviousVersionFile = "version.txt";

    /// <summary>The kept exe of the build before the current one, or null.</summary>
    public static string? PreviousExe(RunnerProfile p)
    {
        if (p.IsNativeRepository) return null; // EXE-only history is not a complete native runtime.
        try
        {
            if (RuntimePackages.PreviousSnapshot(p) is { } snapshot) {
                var entry = FolderSnapshots.List(RuntimePackages.History(p)).FirstOrDefault(x => x.Path == snapshot)?.Metadata.EntryPoint ?? Path.GetFileName(ExePath(p));
                var payload = FolderSnapshots.Resolve(Path.Combine(snapshot, "payload"), entry); return File.Exists(payload) ? payload : null;
            }
            var path = Path.Combine(PreviousDir(p), Path.GetFileName(ExePath(p)));
            return File.Exists(path) ? path : null;
        }
        // A damaged backup pointer means there is no usable previous build, not a crash.
        catch (Exception ex) when (ex is IOException or InvalidDataException or JsonException or ArgumentException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>The source version the previous build was made from ("" when unknown).</summary>
    public static string PreviousVersion(RunnerProfile p)
    {
        try { if (RuntimePackages.PreviousSnapshot(p) is { } snapshot) return FolderSnapshots.List(RuntimePackages.History(p)).FirstOrDefault(x => x.Path == snapshot)?.Metadata.Description ?? ""; return File.ReadAllText(Path.Combine(PreviousDir(p), PreviousVersionFile)).Trim(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or JsonException or ArgumentException) { return ""; }
    }

    /// <summary>
    /// Swaps the current build and the previous one, so a restore can be undone the same way. Both copies are made
    /// beside their targets first; nothing is replaced unless both copies worked. Returns the version now in use.
    /// </summary>
    public static string RestorePreviousBuild(RunnerProfile p, string currentVersion)
    {
        if (p.IsNativeRepository) throw new InvalidDataException("Choose a complete native release in Install runtime / Update. An EXE-only rollback can mismatch its DLLs and shaders.");
        var exe = ExePath(p);
        if (RuntimePackages.PreviousSnapshot(p) != null) return RuntimePackages.Restore(p, exe, currentVersion);
        var previous = PreviousExe(p) ?? throw new FileNotFoundException("There is no previous build of " + p.Name + ".");
        var previousVersion = PreviousVersion(p);
        var id = Guid.NewGuid().ToString("N")[..8];
        var newExe = exe + "." + id + ".restore";
        var newPrevious = previous + "." + id + ".restore";
        try
        {
            File.Copy(previous, newExe);
            if (File.Exists(exe)) File.Copy(exe, newPrevious);
            File.Move(newExe, exe, overwrite: true);
            if (File.Exists(newPrevious))
            {
                File.Move(newPrevious, previous, overwrite: true);
                File.WriteAllText(Path.Combine(PreviousDir(p), PreviousVersionFile), currentVersion ?? "");
            }
            return previousVersion;
        }
        finally
        {
            foreach (var leftover in new[] { newExe, newPrevious })
                try { if (File.Exists(leftover)) File.Delete(leftover); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }

    /// <summary>Removes the kept previous build (inside <see cref="PreviousRoot"/> only, never through a link).</summary>
    public static void DeletePreviousBuild(RunnerProfile p)
    {
        var dir = PreviousDir(p);
        if (Directory.Exists(dir)) SafeStorage.DeleteOwnedDirectory(dir, PreviousRoot);
    }

    // ---- Build leftovers ----

    /// <summary>
    /// Cargo's intermediate build files in a runner's source folder: target\debug and, in target\release, deps, build,
    /// incremental and .fingerprint. The built exe and anything beside it in target\release stay, so the runner still
    /// starts; the next build just takes longer.
    /// </summary>
    public static List<string> BuildLeftovers(RunnerProfile p) => BuildLeftovers(SourceDir(p));

    public static List<string> BuildLeftovers(string sourceDir)
    {
        var target = Path.Combine(sourceDir, "target");
        var candidates = new List<string> { Path.Combine(target, "debug") };
        candidates.AddRange(new[] { "deps", "build", "incremental", ".fingerprint" }.Select(n => Path.Combine(target, "release", n)));
        return candidates.Where(Directory.Exists).ToList();
    }

    public static long BuildLeftoversSize(RunnerProfile p) => BuildLeftovers(p).Sum(GetDirectorySize);

    /// <summary>Deletes the build leftovers, each only inside <paramref name="container"/> (the sources folder) and never through a link.</summary>
    public static void CleanBuildLeftovers(string sourceDir, string container)
    {
        foreach (var dir in BuildLeftovers(sourceDir)) SafeStorage.DeleteOwnedDirectory(dir, container);
    }

    /// <summary>Short git revision of the downloaded source, or "" if there is none.</summary>
    public async Task<string> GetSourceVersionAsync(RunnerProfile p, CancellationToken ct = default)
    {
        if (!HasSource(p)) return "";
        try { return await GetHeadAsync(SourceDir(p), ct); }
        catch { return ""; }
    }

    /// <summary>
    /// Downloads or updates the runner's source with git only. Nothing from the runner is built or run,
    /// so the new code can be reviewed before <see cref="BuildAsync"/> is clicked.
    /// Returns true when the source is there and current.
    /// </summary>
    public async Task<bool> UpdateSourceAsync(
        RunnerProfile p, Action<string> log, bool reviewStep = true, CancellationToken ct = default)
    {
        if (StorageRootProblem is { } storageProblem) throw new InvalidOperationException("Choose a safe runner storage folder in Settings: " + storageProblem);
        // Preserve the complete legacy output before git changes files beside its executable.
        if (!p.IsNativeRepository && !Directory.Exists(RuntimePackages.DirectoryFor(p)) && File.Exists(BuildExePath(p)))
        {
            var version = await GetInstalledVersionAsync(p, ct);
            await Task.Run(() => RuntimePackages.Publish(p, BuildExePath(p), version, BuildExePath(p), ct), ct);
        }
        // With Review Before Build off this is only the first half of Install / Update: say nothing about reviewing.
        var notBuilt = reviewStep ? " Nothing was built." : "";
        // Only git is needed here; the build tools are installed by BuildAsync.
        log($"=== {p.Name}: checking git ===");
        foreach (var dependency in p.Dependencies.Where(d =>
                     string.Equals(d.Check, "command:git", StringComparison.OrdinalIgnoreCase)))
        {
            if (!await _dependencies.EnsureAsync(dependency, log, ct)) return false;
        }

        if (ProblemWithGitUrl(p.GitUrl) is { } urlProblem)
        {
            log($"[!!] {p.Name}: the git URL '{p.GitUrl}' cannot be used. {urlProblem}");
            return false;
        }

        var dir = SourceDir(p);
        var before = "";
        if (HasSource(p))
        {
            if (GitRecovery.LockProblem(dir) is { } lockProblem) { log("[!!] " + lockProblem); return false; }
            var changes = new List<string>();
            var status = await ProcessRunner.RunAsync("git", ["status", "--porcelain", "--untracked-files=normal"], dir,
                s => { lock (changes) changes.Add(s); }, ct);
            if (status != 0 || changes.Count > 0)
            {
                log($"[!!] Source update stopped: {dir} has local changes or could not be checked. Commit or move your edits first; nothing was reset.");
                return false;
            }
            // The URL was changed (a Custom Runner pointed at another repository): the old clone is not updated
            // from the wrong place. It is removed and the new repository is downloaded below.
            var origin = (await ProcessRunner.RunAndCaptureAsync("git", ["remote", "get-url", "origin"], dir, ct)).Trim();
            if (origin.Length > 0 && NormalizeGitUrl(origin) != NormalizeGitUrl(p.GitUrl))
            {
                log($"[!!] Source update stopped: {dir} came from {origin}, not {p.GitUrl}. Move that source folder aside before downloading another repository. Your files were kept.");
                return false;
            }
            // The version channel was changed: a tagged download is detached, a commit download is on a branch.
            var onBranch = (await ProcessRunner.RunAndCaptureAsync("git", ["rev-parse", "--abbrev-ref", "HEAD"], dir, ct)).Trim();
            if (UsesTags(p) && onBranch.Length > 0 && onBranch != "HEAD")
            {
                log($"[!!] Source update stopped: {dir} follows branch {onBranch}, but this runner now follows tagged versions. Move that source folder aside to download the newest tagged version. Your files were kept.");
                return false;
            }
            if (!UsesTags(p) && onBranch == "HEAD")
            {
                log($"[!!] Source update stopped: {dir} holds a tagged version, but this runner now follows the latest commit. Move that source folder aside to download it. Your files were kept.");
                return false;
            }
            // The branch was changed: the download is of another branch, so it is not merged into this one.
            if (!UsesTags(p) && BranchOf(p) is { } wanted)
            {
                var current = (await ProcessRunner.RunAndCaptureAsync("git", ["rev-parse", "--abbrev-ref", "HEAD"], dir, ct)).Trim();
                if (current.Length > 0 && !string.Equals(current, wanted, StringComparison.Ordinal))
                {
                    log($"[!!] Source update stopped: {dir} is on branch {current}, not {wanted}. Move that source folder aside to download {wanted}. Your files were kept.");
                    return false;
                }
            }
        }
        (string Tag, string Commit)? latestTag = null;
        if (UsesTags(p))
        {
            latestTag = await GetLatestTagAsync(p.GitUrl, ct);
            if (latestTag == null)
            {
                log("[!!] No version tag could be read from " + p.GitUrl.Trim() + ". " + (RemoteProblem(p) ?? "The repository has no tags that look like versions; use Edit repository to follow the latest commit instead."));
                return false;
            }
            log($"Newest tagged version: {latestTag.Value.Tag}");
        }
        if (HasSource(p) && latestTag is { } tagged)
        {
            before = await GetHeadAsync(dir, ct, full: true);
            log(reviewStep ? "=== Updating source (download only, nothing is built) ===" : "=== Updating source ===");
            if (await GitRecovery.RunAsync(["fetch", "--progress", "--depth", "1", "origin", "+refs/tags/" + tagged.Tag + ":refs/tags/" + tagged.Tag], dir, log, ct) != 0)
            {
                log("[!!] git fetch failed.");
                return false;
            }
            if (await GitRecovery.RunAsync(["-c", "advice.detachedHead=false", "checkout", "--detach", "refs/tags/" + tagged.Tag], dir, log, ct) != 0)
            {
                log("[!!] The tagged version could not be checked out. Your files were kept.");
                return false;
            }
        }
        else if (HasSource(p))
        {
            before = await GetHeadAsync(dir, ct, full: true);
            log(reviewStep ? "=== Updating source (download only, nothing is built) ===" : "=== Updating source ===");
            // A fast-forward preserves local commits; rebased/diverged sources require an explicit user decision.
            if (await GitRecovery.RunAsync(["fetch", "--progress", "--prune", "origin"], dir, log, ct) != 0)
            {
                log("[!!] git fetch failed.");
                return false;
            }
            // Determine the upstream tracking branch (e.g. origin/main or origin/master)
            var trackResult = await ProcessRunner.RunAndCaptureAsync("git", ["rev-parse", "--abbrev-ref", "--symbolic-full-name", "@{u}"], dir, ct);
            var upstream = trackResult.Trim();
            // Only a remote-tracking branch name is used; anything else falls back to the remote's default branch.
            if (!upstream.StartsWith("origin/", StringComparison.Ordinal) || upstream.Any(c => char.IsWhiteSpace(c)))
                upstream = "origin/HEAD";
            if (await GitRecovery.RunAsync(["merge", "--ff-only", "--", upstream], dir, log, ct) != 0)
            {
                log("[!!] Source could not be fast-forwarded. Your local work was kept; resolve the source branches before trying again.");
                return false;
            }
        }
        else
        {
            log(reviewStep ? "=== Downloading source (nothing is built) ===" : "=== Downloading source ===");
            if (!MayReplaceSourceFolder(dir))
            {
                log($"[!!] {dir} has files in it but is not a git download, so nothing was changed. " +
                    "Move those files somewhere else (or delete the folder yourself), then click Update Source again.");
                return false;
            }
            try
            {
                // An empty leftover from a failed clone: removed only inside the sources folder, never through a link.
                if (Directory.Exists(dir)) SafeStorage.DeleteOwnedDirectory(dir, SourcesRoot);
            }
            catch (Exception ex)
            {
                log($"[!!] The unfinished download in {dir} could not be removed: {ex.Message}");
                return false;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(dir)!);
            var branchArgs = latestTag is { } tag ? new[] { "--branch", tag.Tag } : BranchOf(p) is { } branch ? new[] { "--branch", branch } : [];
            if (await GitRecovery.RunAsync(["clone", "--progress", "--depth", "1", .. branchArgs, "--", p.GitUrl.Trim(), dir], null, log, ct) != 0)
            {
                log("[!!] git clone failed.");
                log("If it says the repository was not found, the runner may have been deleted or the URL is wrong " +
                    "(for a Custom Runner, check the GitHub URL in Settings). The launcher never asks for a GitHub login.");
                return false;
            }
        }

        ForgetRemoteHeads();
        var after = await GetHeadAsync(dir, ct, full: true);
        var shortAfter = after.Length > 7 ? after[..7] : after;
        if (before == "")
        {
            log($"[ok] Source downloaded ({shortAfter}).{notBuilt}");
        }
        else if (string.Equals(before, after, StringComparison.OrdinalIgnoreCase))
        {
            log($"[ok] Source is already up to date ({shortAfter}). Nothing new was downloaded.");
            return true;
        }
        else
        {
            var shortBefore = before.Length > 7 ? before[..7] : before;
            log($"[ok] Source updated {shortBefore} -> {shortAfter}.{notBuilt} New commits:");
            var commits = await ProcessRunner.RunAndCaptureAsync(
                "git", ["log", "--oneline", "--no-decorate", "-n", "30", $"{before}..{after}", "--"], dir, ct);
            foreach (var line in commits.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                log("    " + line.TrimEnd());
            var stat = await ProcessRunner.RunAndCaptureAsync("git", ["diff", "--shortstat", before, after, "--"], dir, ct);
            if (!string.IsNullOrWhiteSpace(stat)) log("   " + stat.Trim());
        }

        if (reviewStep) log($"Review the source in {dir}, then click 'Build'.");
        return true;
    }

    /// <summary>
    /// "Install / Update" (Review Before Build off): downloads or updates the source, then builds it.
    /// Returns true when the runner is built and ready to launch.
    /// </summary>
    public async Task<bool> InstallOrUpdateAsync(
        RunnerProfile p, AppConfig config, Action<string> log, CancellationToken ct = default) =>
        !config.PinnedRunnerVersions.ContainsKey(p.Id) && await UpdateSourceAsync(p, log, reviewStep: false, ct) && await BuildAsync(p, config, log, ct);

    /// <summary>
    /// Builds the source that is already on disk. The runner's source is not updated here
    /// (use <see cref="UpdateSourceAsync"/>), so only code that could be reviewed beforehand is built.
    /// Returns true when the runner is built and ready to launch.
    /// </summary>
    /// <summary>
    /// Asked when a Custom Runner's build finished without its exe but wrote exactly one other program in that folder:
    /// returns true when the user chose it and the runner's executable was saved. Null: only the log suggests it.
    /// </summary>
    public Func<RunnerProfile, string, Task<bool>>? ConfirmBuiltExe { get; set; }

    /// <summary>
    /// Programs (relative to the source folder) in the folder of a runner's exe: those written since
    /// <paramref name="sinceUtc"/>, or the only one there when none is new. Not through links. Read-only.
    /// </summary>
    public static List<string> BuiltExeCandidates(RunnerProfile p, DateTime sinceUtc)
    {
        var relative = Path.GetDirectoryName(p.Exe) ?? "";
        var dir = Path.Combine(SourceDir(p), relative);
        try
        {
            if (!Directory.Exists(dir) || SafeStorage.HasReparsePoint(dir)) return [];
            var all = Directory.EnumerateFiles(dir, "*.exe", SearchOption.TopDirectoryOnly).Take(200)
                .Where(f => (File.GetAttributes(f) & FileAttributes.ReparsePoint) == 0)
                .Select(f => (Path: Path.Combine(relative, Path.GetFileName(f)), Written: File.GetLastWriteTimeUtc(f)))
                .Where(x => RunnerRegistry.ExecutableProblem(x.Path) == null).ToList();
            var fresh = all.Where(x => x.Written >= sinceUtc.AddSeconds(-2)).ToList();
            return (fresh.Count > 0 ? fresh : all.Count == 1 ? all : []).Select(x => x.Path).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).Take(10).ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return []; }
    }

    public async Task<bool> BuildAsync(
        RunnerProfile p, AppConfig config, Action<string> log, CancellationToken ct = default)
    {
        if (StorageRootProblem is { } storageProblem) throw new InvalidOperationException("Choose a safe runner storage folder in Settings: " + storageProblem);
        if (config.PinnedRunnerVersions.ContainsKey(p.Id)) { log("This runner is pinned. Unpin it before building or updating."); return false; }
        if (!HasSource(p))
        {
            log($"[!!] {p.Name} has no source yet. Click 'Update Source' first.");
            return false;
        }

        var runtimeBroken = !p.IsNativeRepository && RuntimePackages.Problem(p) != null;
        if (!p.IsNativeRepository && RuntimePackages.Problem(p) is { } runtimeProblem)
            log($"[!!] The installed {p.Name} cannot be used ({runtimeProblem}). It is built again; its saves and settings are kept.");
        if (!p.IsNativeRepository && !Directory.Exists(RuntimePackages.DirectoryFor(p)) && File.Exists(BuildExePath(p)))
            await Task.Run(() => RuntimePackages.Publish(p, BuildExePath(p), config.InstalledVersions.GetValueOrDefault(p.Id, "unknown"), BuildExePath(p), ct), ct);
        // 1) Requirements (git, build tools, rust ...)
        log($"=== {p.Name}: checking requirements ===");
        foreach (var dependency in p.Dependencies)
        {
            if (!await _dependencies.EnsureAsync(dependency, log, ct)) return false;
        }
        // Rust needs the MSVC linker AND the Windows SDK libraries; Build Tools installed by hand often lack the SDK.
        if (p.Dependencies.Any(d => d.Check == "vsbuildtools") && !await DependencyService.EnsureWindowsSdkAsync(log, ct))
            return false;

        var dir = SourceDir(p);
        var after = await GetHeadAsync(dir, ct);
        // Windows 10: a runner built before the launcher added the Agility SDK exports is built
        // again, though its source did not change (AgilityService).
        var missingWindows10Support = AgilityService.Needed && IsInstalled(p) && !AgilityService.HasExports(ExePath(p));
        if (IsInstalled(p) && !missingWindows10Support && !runtimeBroken &&
            config.InstalledVersions.TryGetValue(p.Id, out var built) &&
            string.Equals(built, after, StringComparison.OrdinalIgnoreCase))
        {
            log($"Already built from this source ({after}).");
            // (A failed download is said in the log; the launch tries again.)
            await AgilityService.EnsureRuntimeAsync(ExePath(p), log, ct);
            return true;
        }
        if (missingWindows10Support)
            log("Windows 10: this runner was built without the D3D12 Agility SDK; building it again.");
        string? previousSnapshot = null;
        // Keep the active payload safe; publish the previous-version pointer only when the new runtime succeeds.
        if (!p.IsNativeRepository && IsInstalled(p) && !missingWindows10Support && !runtimeBroken)
        {
            try
            {
                previousSnapshot = RuntimePackages.Capture(p, ExePath(p), config.InstalledVersions.TryGetValue(p.Id, out var current) ? current : "", ct);
                log("[ok] The current build was kept; Restore previous build can go back to it.");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                log("[!!] Build stopped because the current runtime could not be backed up: " + ex.Message);
                return false;
            }
        }

        // 2) Build
        var buildStarted = DateTime.UtcNow;
        log($"=== Building {after} from the local source (this can take several minutes) ===");
        var buildEnv = await AgilityService.BuildEnvironmentAsync(log, dir, ct);
        var vcvars = await DependencyService.FindVcvars64Async(ct) ?? FindVcvars64();
        // No vcvars64.bat (a Visual Studio layout that lacks it): LIB and INCLUDE are set from the MSVC and Windows SDK folders.
        var manualEnv = vcvars == null ? DependencyService.FindMsvcEnvironment() : null;
        if (vcvars == null && manualEnv == null)
            log("[!!] vcvars64.bat was not found and the MSVC / Windows SDK folders could not be used: the build may fail to find link.exe or msvcrt.lib.");
        else if (manualEnv != null)
            log("[..] vcvars64.bat was not found: using the MSVC and Windows SDK folders directly.");
        if (ProcessRunner.QuotedPathEntries() is var quoted and > 0)
            log($"[..] {quoted} PATH entries have stray quote marks (an installer wrote them wrong). They break vcvars64.bat, so the quotes are left out for this build. Windows' own PATH is not changed.");
        // A new name for each build: two builds (or another user's leftover file) never share the script.
        var buildScript = Path.Combine(Path.GetTempPath(), $"SimpLoaderVI-build-{Guid.NewGuid():N}.cmd");
        var cmd = Path.Combine(Environment.SystemDirectory, "cmd.exe");
        try
        {
            foreach (var command in p.BuildCommands)
            {
                log($"> {command}");
                // Run through a script file instead of one long "cmd /c" line: no quoting surprises with "(x86)" paths,
                // vcvars' own noise ("The system cannot find the file specified.") is hidden, and a missing LIB is reported.
                var lines = new List<string> { "@echo off", "chcp 65001 >NUL", "set \"NoDefaultCurrentDirectoryInExePath=1\"" };
                if (vcvars != null)
                {
                    lines.Add("set \"VSCMD_SKIP_SENDTELEMETRY=1\"");
                    lines.Add($"call \"{vcvars}\" >NUL 2>&1");
                    lines.Add("if not defined LIB echo [!!] vcvars did not set LIB: the Windows SDK or C++ tools are not installed correctly.");
                }
                if (manualEnv is { } env)
                {
                    lines.Add($"set \"LIB={env.Lib};%LIB%\"");
                    lines.Add($"set \"INCLUDE={env.Include};%INCLUDE%\"");
                }
                // The build commands use "rustup" and "cargo +toolchain", which only rustup's proxies understand. Put
                // rustup's bin folder first so another cargo on PATH (Chocolatey, MSYS2, a standalone Rust) is not used.
                lines.Add("set \"AL_CARGO_BIN=%USERPROFILE%\\.cargo\\bin\"");
                lines.Add("if defined CARGO_HOME set \"AL_CARGO_BIN=%CARGO_HOME%\\bin\"");
                lines.Add("if exist \"%AL_CARGO_BIN%\\rustup.exe\" set \"PATH=%AL_CARGO_BIN%;%PATH%\"");
                // vcvars64.bat can leave ERRORLEVEL non-zero, and a command such as "set" doesn't reset it, so the build
                // would be reported as failed. "ver" sets it back to 0 first.
                lines.Add("ver >NUL");
                lines.Add(command);
                lines.Add("exit /b %ERRORLEVEL%");
                await File.WriteAllLinesAsync(buildScript, lines, new System.Text.UTF8Encoding(false), ct);

                var duplicateSymbols = false;
                void BuildLog(string line)
                {
                    if (line.Contains("LNK2005", StringComparison.Ordinal) || line.Contains("LNK1169", StringComparison.Ordinal))
                        duplicateSymbols = true;
                    log(line);
                }

                var code = await ProcessRunner.RunAsync(cmd, $"/d /c \"\"{buildScript}\"\"", dir, BuildLog, ct, buildEnv);
                if (code != 0 && duplicateSymbols && buildEnv != null)
                {
                    // The runner already defines the Agility SDK symbols (its source was not recognised): link without
                    // the launcher's exports object and use the runner's own runtime version.
                    log("[!!] Duplicate D3D12SDKVersion / D3D12SDKPath symbols: the runner exports them itself. Building again without the launcher's exports.");
                    buildEnv = null;
                    code = await ProcessRunner.RunAsync(cmd, $"/d /c \"\"{buildScript}\"\"", dir, log, ct, null);
                }
                if (code != 0)
                {
                    // A link failure with the launcher's object that was not a duplicate symbol: the object is made
                    // again next time, in case the cached one is damaged.
                    if (buildEnv != null && !duplicateSymbols) AgilityService.ForgetExportsObject();
                    log($"[!!] Command failed with exit code {code}.");
                    if (code == 1181 || !DependencyService.HasWindowsSdk())
                        log("[!!] LNK1181 means the linker cannot find a system library. Install \"Windows 11 SDK\" (or Windows 10 SDK) " +
                            "with the Visual Studio Installer (Modify on Build Tools), then run Install / Update (or Build) again.");
                    return false;
                }
            }
        }
        finally
        {
            try { File.Delete(buildScript); } catch { /* removed with the temp folder later */ }
        }

        if (!File.Exists(BuildExePath(p)))
        {
            log(AlternateExePath(p) == null
                ? $"[!!] Build finished, but '{p.Exe}' was not found."
                : $"[!!] Build finished, but neither '{p.Exe}' nor darner.exe beside it was found.");
            var found = p.IsCustom ? BuiltExeCandidates(p, buildStarted) : [];
            if (found.Count > 1)
                log("[..] The build wrote these programs instead: " + string.Join(", ", found) + ". Use Edit repository to set the runner executable, then build again.");
            if (found.Count != 1) return false;
            log($"[..] The build wrote {found[0]} instead.");
            if (ConfirmBuiltExe == null || !await ConfirmBuiltExe(p, found[0]) || !File.Exists(BuildExePath(p)))
            {
                log($"Use Edit repository to set the runner executable to {found[0]}, then build again.");
                return false;
            }
            log($"[ok] Runner executable set to {found[0]}.");
        }

        if (AgilityService.Needed)
        {
            if (AgilityService.HasExports(BuildExePath(p)))
                await AgilityService.EnsureRuntimeAsync(BuildExePath(p), log, ct);
            else
                log("[!!] Windows 10: the built runner has no D3D12 Agility SDK exports; it may fail with " +
                    "\"the device supports SM 0x65 only\" (not a Rust/cargo runner?).");
        }

        if (p.IsNativeRepository) await Task.Run(() => NativePackages.PublishBuild(p, BuildExePath(p), after, ct), ct);
        else
        {
            // The current runtime's folder is where its saves and settings live. With a damaged runtime there is no
            // usable exe, so Publish keeps the state of the runtime folder itself.
            var current = RuntimePackages.ActiveExe(p)
                          ?? (Directory.Exists(RuntimePackages.DirectoryFor(p)) ? null : File.Exists(ExePath(p)) ? ExePath(p) : null);
            await Task.Run(() => RuntimePackages.Publish(p, BuildExePath(p), after, current, ct), ct);
        }
        if (previousSnapshot != null) RuntimePackages.SetPrevious(p, previousSnapshot);
        config.InstalledVersions[p.Id] = after;
        log($"[ok] {p.Name} is ready ({after}).");
        return true;
    }

    private static async Task<string> GetHeadAsync(string dir, CancellationToken ct, bool full = false)
    {
        var lines = new List<string>();
        var code = await ProcessRunner.RunAsync(
            "git", full ? new[] { "rev-parse", "HEAD" } : new[] { "rev-parse", "--short", "HEAD" }, dir, s => { lock (lines) lines.Add(s); }, ct);

        lock (lines) return code == 0 ? (lines.FirstOrDefault()?.Trim() ?? "") : "";
    }

    private static string? FindVcvars64()
    {
        var pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        var pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        string[] roots = [pf86, pf];
        string[] years = ["2022", "2019", "18"];
        string[] editions = ["BuildTools", "Community", "Professional", "Enterprise"];

        foreach (var root in roots)
        {
            if (string.IsNullOrEmpty(root)) continue;
            foreach (var year in years)
            {
                foreach (var ed in editions)
                {
                    var candidate = Path.Combine(root, "Microsoft Visual Studio", year, ed, "VC", "Auxiliary", "Build", "vcvars64.bat");
                    if (File.Exists(candidate)) return candidate;
                }
            }
        }
        return null;
    }
}
