// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

public sealed record ReadinessItem(string Item, string Status, string Detail);

/// <summary>Read-only, cancellable local checks. Never installs, fetches remote code or changes settings.</summary>
public static class ReadinessService
{
    public static async Task<List<ReadinessItem>> InspectAsync(AppConfig config, IEnumerable<RunnerProfile> profiles, bool active, CancellationToken ct)
    {
        var rows = new List<ReadinessItem>();
        rows.Add(new("Current work", active ? "Busy" : "Ready", active ? "Wait for the current game or storage operation to finish." : "No game or storage operation is active."));
        rows.Add(new("Game folder", Directory.Exists(config.GameFolder) ? "Ready" : "Missing", config.GameFolder));
        rows.Add(new("Game executable", File.Exists(config.GameExe) ? "Ready" : "Missing", config.GameExe));
        var tools = new Dictionary<string, bool>();
        foreach (var tool in new[] { "git", "rustup", "cargo" })
        {
            ct.ThrowIfCancellationRequested();
            tools[tool] = await DependencyService.IsCommandAvailableAsync(tool, ct);
            rows.Add(new(tool, tools[tool] ? "Ready" : "Missing", "Needed only for runners built from source."));
        }
        rows.Add(new("Windows SDK", DependencyService.HasWindowsSdk() ? "Ready" : "Missing", "Needed only for native source builds."));
        foreach (var p in profiles)
        {
            ct.ThrowIfCancellationRequested();
            var path = p.Id == "nvidia" ? (string.IsNullOrWhiteSpace(config.NvidiaFolder) ? "" : Path.Combine(config.NvidiaFolder, "darner.exe"))
                : p.Id == "leila" ? (string.IsNullOrWhiteSpace(config.LeilaFolder) ? "" : Path.Combine(config.LeilaFolder, "leila.exe")) : RunnerService.ExePath(p);
            rows.Add(new(p.Name, File.Exists(path) ? "Ready" : "Missing", path));
            if (!tools["git"] || !RunnerService.HasSource(p)) continue;
            if (GitRecovery.LockProblem(RunnerService.SourceDir(p)) is { } lockProblem)
            { rows.Add(new(p.Name + " source", "Needs attention", lockProblem)); continue; }
            var changes = new List<string>();
            var code = await ProcessRunner.RunAsync("git", ["status", "--porcelain", "--untracked-files=normal"], RunnerService.SourceDir(p),
                s => { lock (changes) changes.Add(s); }, ct, new Dictionary<string, string?> { ["GIT_OPTIONAL_LOCKS"] = "0" });
            rows.Add(new(p.Name + " source", code != 0 ? "Unknown" : changes.Count == 0 ? "Ready" : "Local edits", code != 0 ? "Could not inspect the local source." : changes.Count == 0 ? "No local edits detected." : "Commit or move edits before updating this source."));
        }
        rows.Add(new("Remote updates", "Unknown", "This local readiness check does not contact release servers. Use each runner's Check for updates action."));
        return rows;
    }
}
