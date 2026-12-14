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
        var gameProblem = File.Exists(config.GameExe) ? GameExe.Problem(config.GameExe) : null;
        rows.Add(new("Game executable", !File.Exists(config.GameExe) ? "Missing" : gameProblem != null ? "Needs attention" : "Ready",
            gameProblem != null ? gameProblem + " " + config.GameExe : config.GameExe));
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
                : RunnerService.ExePath(p);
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
    public static List<ReadinessItem> GraphicsRows(GraphicsProbeResult result, int? adapterIndex = null, bool? legacyWindowsRuntime = null)
    {
        var rows = new List<ReadinessItem>
        {
            new("Windows", "Information", Environment.OSVersion.VersionString),
            new("Graphics probe", result.Adapters.Count == 0 ? "Unknown" : "Information", result.Note),
            new("Adapter selection", "Information", "These are detected physical adapters. The AMD/NVIDIA runner setting selects recommended settings, not a physical adapter. This report does not change which GPU a runner uses."),
            new("Compatibility scope", "Information", "Supported means the queried features meet the documented reference baseline, not that a game is guaranteed to run. Unknown means detection or requirements are incomplete. All results are advisory; launching remains available.")
        };
        var legacy = legacyWindowsRuntime ?? Environment.OSVersion.Version.Build < 22000;
        foreach (var adapter in result.Adapters.Where(a => adapterIndex == null || a.Index == adapterIndex))
        {
            var title = $"Adapter {adapter.Index + 1}: {adapter.Name}";
            rows.Add(new(title, "Information", $"Dedicated VRAM capacity: {adapter.DedicatedVideoBytes / 1073741824.0:0.##} GiB (not free VRAM). {adapter.Note}"));
            rows.Add(new(title + " / Direct3D 12", GraphicsCapabilities.Support(adapter.Direct3D12), "Windows system runtime device creation."));
            rows.Add(new(title + " / Shader Model", adapter.ShaderModel == null ? "Unknown" : "Information", GraphicsCapabilities.ShaderLabel(adapter.ShaderModel)));
            rows.Add(new(title + " / Mesh shaders", GraphicsCapabilities.Support(adapter.MeshShaders), "Reported by the graphics driver through the system D3D12 runtime."));
            rows.Add(new(title + " / GPU upload heaps", GraphicsCapabilities.Support(adapter.GpuUploadHeaps), "Informational optimization capability. Its absence alone does not mean a runner cannot launch."));
            rows.Add(new(title + " / ReVIctory reference baseline", GraphicsCapabilities.ReVIctoryBaseline(adapter, legacy),
                "Documented baseline: Direct3D 12, Shader Model 6.6 and mesh shaders. This reference is not a version-specific assessment of the installed binary. Source: https://github.com/ReTerryDavis/ReVIctory#requirements (reviewed 2026-12-06)."));
        }
        if (legacy) rows.Add(new("Windows runtime caveat", "Information", "Windows 10 system runtime queries can under-report Shader Model support. A compatible runner's bundled Agility SDK may expose newer features. Check that runner's runtime requirements before replacing hardware."));
        rows.Add(new("Other runner requirements", "Unknown", "Darner, ReVIctory and custom runner builds are not assigned guessed requirements. Consult the documentation for your exact runner version. No driver downloads or graphics configuration changes were performed."));
        return rows;
    }

}
