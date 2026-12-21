// SPDX-License-Identifier: GPL-3.0-only
using SimpLoaderVI.Services;

var checks = 0;
void Check(bool condition, string what)
{
    if (!condition) throw new InvalidOperationException(what);
    ++checks;
}

var release = RunnerInsights.DescribeRelease("""
    {"tag_name":"v2.0","body":"Fix rain\u202E\n<iframe>inert</iframe>","assets":[]}
    """);
var compared = RunnerInsights.PreviewText("v1.0", "v1.0", release);
Check(compared.Contains("Installed: v1.0"), "installed version");
Check(compared.Contains("Pinned: v1.0"), "pinned version");
Check(compared.Contains("Publisher: v2.0"), "publisher version");
Check(compared.Contains("identifier differs"), "no semantic newer inference");
Check(compared.Contains("<iframe>inert</iframe>") && !compared.Contains('\u202E'), "plain notes and no bidi control");
Check(RunnerInsights.PreviewText("v2.0", null, release).Contains("Same published identifier"), "exact match");
Check(RunnerInsights.PreviewText(null, null, release).Contains("Not enough information"), "unknown is not compared");
var longNotes = System.Text.Json.JsonSerializer.Serialize(new { tag_name = "v2.1", body = new string('a', 12000) });
Check(RunnerInsights.DescribeRelease(longNotes).Notes.Length == 6000, "bounded notes");
Check(RunnerInsights.PreviewText(null, null, RunnerInsights.DescribeRelease("{}")).Contains("No changelog provided"), "empty metadata");

var tracker = new NowPlayingTracker();
var old = new object();
var newer = new object();
var live = true;
Check(tracker.Current == null, "no host process scan on startup");
tracker.Start(old, "Source", "runner:source", "source", () => live);
Check(tracker.Current?.Key == "runner:source", "owned source tracked");
live = false;
Check(tracker.Current == null, "exited process cannot be acted on");
tracker.Start(newer, "Local", "loader:local", "local");
tracker.Finish(old);
Check(tracker.Current?.Key == "loader:local", "stale stop cannot clear newer session");
tracker.Finish(newer);
Check(tracker.Current == null, "owned finish clears panel");
Console.WriteLine($"Passed {checks} runner preview checks.");

namespace SimpLoaderVI.Services
{
    // Not exercised: RunnerInsights historical-session filtering references this unrelated launcher entry point.
    internal static class PlayCommand
    {
        internal static bool IsValidId(string key) => throw new NotSupportedException(key);
    }
}
