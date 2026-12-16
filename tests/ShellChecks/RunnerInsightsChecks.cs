// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class RunnerInsightsChecks
{
    internal static void Run(Action<bool, string> check)
    {
        FrameTimeChecks.Run(check);
        check(!new AppConfig().RecordRunnerSessions, "Session collection is off by default.");
        check(SettingsTransfer.MachineOnly.Contains(nameof(AppConfig.RecordRunnerSessions)) &&
            SettingsTransfer.MachineOnly.Contains(nameof(AppConfig.RunnerDisplayPreferences)), "Sessions and display preferences are not transferred.");
        var rows = new List<RunnerSession>();
        var start = new DateTimeOffset(2026, 12, 1, 1, 0, 0, TimeSpan.FromHours(-6));
        for (var i = 0; i <= RunnerInsights.SessionLimit; i++)
            rows = RunnerInsights.Add(rows, "fixture", "v1." + i, start, TimeSpan.FromSeconds(i), RunnerSessionOutcome.Exited);
        check(rows.Count == RunnerInsights.SessionLimit && rows[0].Version == "v1.40" && rows[^1].Version == "v1.1", "Keep bounded newest-first history.");
        check(rows[0].StartedUtc.Offset == TimeSpan.Zero && rows[0].Seconds == 40, "Track UTC and elapsed time.");
        check(RunnerInsights.Version(@"C:\private\user") == "Unknown", "Do not retain paths as build versions.");
        check(RunnerInsights.ResolveDisplay("old-monitor", ["new-monitor"]) == null &&
            RunnerInsights.ResolveDisplay("new-monitor", ["new-monitor"]) == "new-monitor", "Disconnected monitor falls back, not remapped.");
        check(DisplayReadiness.StructureSizes() == (72, 64, 420, 32, 36), "Interop layout matches Windows display configuration ABI.");
        var root = Path.Combine(Path.GetTempPath(), "SimpLoaderVI-insights-" + Guid.NewGuid().ToString("N"));
        var store = new RunnerSessionStore(root);
        try
        {
            check(store.Read().Count == 0 && store.Save(rows), "Local history starts empty and can be saved.");
            check(store.Read().SequenceEqual(rows), "Bounded history survives reload.");
            File.WriteAllText(Path.Combine(root, "runner-sessions.json." + Guid.NewGuid().ToString("N") + ".tmp"), "interrupted fixture");
            check(store.Clear() && store.Read().Count == 0 && !Directory.EnumerateFiles(root).Any(), "Clear leaves no history backup.");
        }
        finally
        {
            if (Directory.Exists(root)) { foreach (var file in Directory.EnumerateFiles(root)) File.Delete(file); Directory.Delete(root); }
        }
        var active = new DisplayReadiness.Display("fixture", "Test panel", true, true);
        check(DisplayReadiness.DescribeColor(active).Contains("does not prove HDR", StringComparison.Ordinal), "Windows Advanced Color is not proof of runner HDR.");
        check(DisplayReadiness.DescribeColor(active with { HdrSupported = true, HdrActive = true }).Contains("runner’s HDR capability and output are not verified"),
            "Active Windows HDR is not proof of runner HDR.");
        check(DisplayReadiness.DescribeColor(null).Contains("unknown", StringComparison.OrdinalIgnoreCase), "Unknown probes do not claim a capability.");
        var release = RunnerInsights.DescribeRelease("""{"tag_name":"v2","body":"Changelog","assets":[]}""");
        check(release.Version == "v2" && release.Notes == "Changelog" && release.Metadata.Contains("not established"), "Version, notes and package trust remain distinct.");
        release = RunnerInsights.DescribeRelease("{\"tag_name\":\"v3\",\"assets\":[{\"digest\":\"sha256:" + new string('a', 64) + "\"}]}");
        check(release.Metadata.Contains("1 asset") && release.Metadata.Contains("No package was downloaded or verified"), "An advertised hash is not a verified signature.");
        var commit = RunnerInsights.DescribeRelease("""{"sha":"abcdef","commit":{"message":"Source change","verification":{"verified":true}}}""");
        check(commit.Version == "abcdef" && commit.Notes == "Source change" && commit.Metadata.Contains("does not verify any compiled package"), "Commit verification and package signing are separate.");
        var longNote = RunnerInsights.DescribeRelease("{\"tag_name\":\"v4\",\"body\":\"" + new string('x', 6800) + "\"}");
        check(longNote.Notes.Length == 6000, "Bound changelog size.");
    }
}
