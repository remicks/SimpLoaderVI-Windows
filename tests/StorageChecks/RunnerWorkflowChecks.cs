// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using SimpLoaderVI;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

// 3.3.3: custom runner branches, clearer network errors, version ordering and native update badges, the install
// gate, the Folders overview, runtime-aware crash advice and graceful stop. Disposable fixtures only; the one process
// started here is this check's own ping, stopped through the same code as Stop.
internal static class RunnerWorkflowChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        Directory.CreateDirectory(root);
        Branches(check);
        NetworkErrors(check);
        Versions(check);
        NativeBadges(check);
        Paths(root, check);
        Advice(check);
        Stop(check);
    }

    private static void Branches(Action<bool, string> check)
    {
        foreach (var good in new[] { null, "", "main", "engine/v1", "release-2.0", "feature/new_ui.v2" })
            check(RunnerService.ProblemWithBranch(good) == null, "A normal branch name is accepted: " + good);
        foreach (var bad in new[] { "-x", "--upload-pack=x", "a..b", "a b", " main", "x.lock", "/x", "x/", "HEAD", "a//b", "a/.b", ".hidden", "x~1", "x^", "x:y", "x@{1}", "x\\y", new string('a', 101) })
            check(RunnerService.ProblemWithBranch(bad) != null, "An unsafe or invalid branch name is refused: " + bad);
        check(RunnerService.BranchOf(new RunnerProfile { Branch = "engine/v1" }) == "engine/v1" && RunnerService.BranchOf(new RunnerProfile { Branch = "  " }) == null
            && RunnerService.BranchOf(new RunnerProfile { Branch = "-bad" }) == null, "Only a valid branch is used; anything else means the default branch.");
    }

    private static void NetworkErrors(Action<bool, string> check)
    {
        var api = new Uri("https://api.github.com/repos/larpcity/larp/releases?per_page=30");
        var missing = DownloadService.Failure(api, HttpStatusCode.NotFound);
        check(missing.StatusCode == HttpStatusCode.NotFound && missing.Message.Contains("larpcity/larp") && missing.Message.Contains("renamed, moved or removed"),
            "A missing release page names the repository and says it may have moved: " + missing.Message);
        check(DownloadService.Place(new Uri("https://git.gtahub.st/api/v1/repos/WorldSmith/WorldSmithTrainerVI/releases/latest")) == "The repository WorldSmith/WorldSmithTrainerVI",
            "Gitea API addresses are named by their repository too.");
        check(DownloadService.Place(new Uri("https://example.com/file.zip")) == "That page", "Other addresses are not given a repository name.");
        check(DownloadService.Failure(api, HttpStatusCode.ServiceUnavailable).Message.Contains("problem on its side"), "A server error says the problem is on the site's side.");
        check(DownloadService.Failure(api, HttpStatusCode.Unauthorized).Message.Contains("never signs in"), "A login request says the project may be private.");
        var unreachable = DownloadService.Unreachable(api, new HttpRequestException("socket"));
        check(unreachable.StatusCode == null && unreachable.Message.StartsWith("Could not connect to api.github.com", StringComparison.Ordinal), "A connection failure names the site that could not be reached.");

        const string url = "https://github.com/someone/gone";
        check(RunnerService.RemoteProblemText(url, "remote: Repository not found.\nfatal: repository 'https://github.com/someone/gone/' not found").Contains("renamed, moved, made private or removed"),
            "A missing source repository says it may have moved and how to fix the address.");
        check(RunnerService.RemoteProblemText(url, "fatal: unable to access: Could not resolve host: github.com").StartsWith("Could not connect to github.com", StringComparison.Ordinal),
            "A source repository that cannot be reached says so.");
        check(RunnerService.RemoteProblemText(url, "fatal: couldn't find remote ref refs/heads/engine/v1").Contains("branch"), "A missing branch is named as the problem.");
        check(RunnerService.RemoteProblem(new RunnerProfile { Id = "custom-check", GitUrl = url }) == null, "Readiness reports no remote problem for a runner that was never checked.");
        var rows = RunnerReadiness.Inspect("Fixture", "C:\\missing\\victory.exe", null, null, false, true, false, default, "the repository was not found.");
        check(rows.Any(r => r.Item == "Remote updates" && r.Status == "Needs attention" && r.Detail.Contains("not found")), "Readiness shows why the last update check failed.");
    }

    private static void Versions(Action<bool, string> check)
    {
        check(ReleaseVersions.Compare("v1.2.0", "1.1.9") > 0 && ReleaseVersions.Compare("1.1.9", "v1.2.0") < 0, "Higher versions are newer, with or without a v.");
        check(ReleaseVersions.Compare("v1.2.0", "v1.2.0-beta.2") > 0 && ReleaseVersions.Compare("v1.2.0-beta.2", "v1.2.0-beta.1") > 0, "A release is newer than its previews.");
        check(ReleaseVersions.Compare("v2026.12.09.4", "v2026.12.09") > 0 && ReleaseVersions.Compare("v1.2", "v1.2.0") == 0, "Date versions and missing parts compare sensibly.");
        check(ReleaseVersions.Compare("v1.3.0", "nightly") == null && ReleaseVersions.Compare("darner-1.2", "v1.3") == null, "Tags in different schemes cannot be ordered.");
        check(!ReleaseVersions.IsUpdate("v1.4.0-preview", "v1.3.0") && !ReleaseVersions.IsUpdate("v1.3.0", "V1.3.0"), "An installed build newer than the latest, or the same, is not an update.");
        check(ReleaseVersions.IsUpdate("v1.2.0", "v1.3.0") && ReleaseVersions.IsUpdate("build-a", "build-b"), "A newer or merely different latest release is offered.");
        check(!ReleaseVersions.IsUpdate("", "v1.0") && !ReleaseVersions.IsUpdate(null, "v1.0"), "Nothing installed is not an update.");
        check(ReleaseVersions.Newest(["v1.2.0", "v1.3.0", "v1.1"]) == "v1.3.0" && ReleaseVersions.Newest(["b", "a"]) == "b", "The newest tag is found; unclear lists keep their order.");
    }

    private static void NativeBadges(Action<bool, string> check)
    {
        check(NativePackages.Channel("larp-v1.3.0-windows-FULL.zip") == "default" && NativePackages.Channel("larp-v1.1.0-windows-nvidia-FULL.zip") == "default"
            && NativePackages.Channel("larp-amd-v0.4.zip") == "amd", "Packages are grouped by GPU, whatever else their names say.");
        // 3.3.4: LarpCity names its Intel Arc packages "arc"; they must not be counted with the NVIDIA ones.
        check(NativePackages.Channel("larp-v1.3.1-arc-rc.4-windows-arc-FULL.zip") == "intel" && NativePackages.Channel("larp-v1.3.1-amd-rc.4-windows-amd-FULL.zip") == "amd"
            && NativePackages.Channel("larp-v1.3.1-windows-FULL.zip") == "default" && NativePackages.Channel("search-v1-FULL.zip") == "default",
            "Arc packages form their own channel, matched as a whole word only.");
        var builtIn = ConfigService.BuiltInProfiles();
        check(builtIn.Count > 0 && builtIn.All(r => !string.IsNullOrWhiteSpace(r.Id)) && builtIn.Select(r => r.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() == builtIn.Count,
            "The runner list built into the app is readable, so the app starts without Data\\runners.json.");
        var mods = NvOtherSettings.All.SingleOrDefault(s => s.Key == "DARNER_MODS");
        check(mods is not null && mods.Group == "Tools" && mods.Values.Any(v => v.Value == "1") && mods.Values.Any(v => v.Value == "") && mods.Hint.Contains("trust"),
            "Darner offers Load mods (DARNER_MODS), off by default, with a trust warning.");
        NativePackages.Asset A(string tag, string name, bool preview = false) => new(tag, preview, name, "https://github.com/o/r/releases/download/" + tag + "/" + name, 1, new string('a', 64));
        NativePackages.Manifest M(string version, string asset) => new(1, "https://github.com/o/r", version, asset, new NativePackages.Layout("larp.exe", [], []), []);
        var list = new List<NativePackages.Asset>
        {
            A("v1.4.0-preview", "larp-v1.4.0-preview-windows-FULL.zip", true), A("v1.3.0", "larp-v1.3.0-windows-FULL.zip"),
            A("v1.5.0-amd", "larp-amd-v1.5.0.zip"), A("v1.2.0", "larp-v1.2.0-windows-nvidia-FULL.zip"),
        };
        check(NativePackages.StatusFor(M("v1.2.0", "larp-v1.2.0-windows-nvidia-FULL.zip"), list) == UpdateStatus.UpdateAvailable, "A newer stable package in the same channel is an update.");
        check(NativePackages.StatusFor(M("v1.3.0", "larp-v1.3.0-windows-FULL.zip"), list) == UpdateStatus.UpToDate, "Previews and other GPUs' packages are not offered to a stable install.");
        check(NativePackages.StatusFor(M("v1.4.0-preview", "larp-v1.4.0-preview-windows-FULL.zip"), list) == UpdateStatus.UpToDate, "A preview newer than the latest stable is up to date.");
        check(NativePackages.StatusFor(M("v9.9.9", "larp-v9.9.9-windows-FULL.zip"), list) == UpdateStatus.UpToDate, "A build newer than every release is up to date, not downgraded.");
        check(NativePackages.StatusFor(M("custom", "larp-custom-windows-FULL.zip"), list) == UpdateStatus.Unknown, "Tags that cannot be ordered give Unknown, not a false update.");
        check(NativePackages.StatusFor(M("v1.0", "larp-intel.zip"), list) == UpdateStatus.Unknown, "A channel with no packages gives Unknown.");
    }

    private static void Paths(string root, Action<bool, string> check)
    {
        var folder = Path.Combine(root, "game"); Directory.CreateDirectory(folder);
        var exe = Path.Combine(folder, "game.exe"); File.WriteAllText(exe, "fixture");
        check(MainWindow.MissingGamePaths(folder, exe).Count == 0, "Set game paths need no prompt before an install.");
        check(MainWindow.MissingGamePaths("", "").SequenceEqual(["game folder", "game exe"]), "Unset game paths are both named.");
        check(MainWindow.MissingGamePaths(Path.Combine(root, "gone"), exe).SequenceEqual(["game folder"]), "A game folder that no longer exists counts as missing.");
        check(MainWindow.FolderState(folder) == "" && MainWindow.FolderState("") == "Not set" && MainWindow.FolderState(Path.Combine(root, "gone")) == "Folder not found"
            && MainWindow.FolderState("C:\\bad\0path") == "Folder not found", "The Folders overview tells existing, unset and missing folders apart.");
    }

    private static void Advice(Action<bool, string> check)
    {
        var removed = unchecked((int)0x887A0005);
        check(new LaunchDiagnosis("darner").Explain(removed).Contains("DARNER_PIPELINE_WORKERS"), "Darner's graphics failures mention its own memory settings.");
        check(new LaunchDiagnosis("larp").Explain(removed).Contains("series-s.cmd") && new LaunchDiagnosis("revictory").Explain(removed).Contains("ReVIctory"),
            "Larp and ReVIctory get their own advice.");
        check(!new LaunchDiagnosis("other").Explain(removed).Contains("Series S", StringComparison.OrdinalIgnoreCase), "Unknown programs get no runtime-specific advice.");
        var memory = new LaunchDiagnosis("victory"); memory.Observe("D3D12: CreateCommittedResource failed: E_OUTOFMEMORY");
        var text = memory.Explain(1);
        check(text.Contains("page file") && text.Contains("series-s") && text.Contains("nothing was changed"), "An out-of-memory run gets page-file and console advice: " + text);
        check(new LaunchDiagnosis("darner").Explain(0) == "Process finished normally.", "A normal exit gets no advice.");
        check(LaunchDiagnosis.Describe(unchecked((int)0xC0000017)).StartsWith("Out of memory", StringComparison.Ordinal), "The out-of-memory exit status is named.");
    }

    private static void Stop(Action<bool, string> check)
    {
        using (var self = Process.GetCurrentProcess())
        {
            var tree = OwnedProcessStop.Tree(self);
            check(tree.Any(p => p.Id == self.Id), "A process tree starts with the process itself.");
            foreach (var p in tree) p.Dispose();
        }
        var psi = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "ping.exe")) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true };
        foreach (var a in new[] { "-n", "60", "127.0.0.1" }) psi.ArgumentList.Add(a);
        using var process = Process.Start(psi)!;
        var watch = Stopwatch.StartNew();
        var closed = OwnedProcessStop.StopAsync(process, TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();
        process.WaitForExit(10000);
        check(!closed && process.HasExited && watch.Elapsed < TimeSpan.FromSeconds(10), "A windowless program is force-stopped at once, without waiting for a window to close.");
        check(OwnedProcessStop.StopAsync(process, TimeSpan.FromSeconds(1)).GetAwaiter().GetResult(), "Stopping a program that already ended does nothing.");
    }
}
