// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

/// <summary>Selected-target checks only. Never starts a process, creates a folder or contacts a release server.</summary>
public static class RunnerReadiness
{
    public static List<ReadinessItem> InspectNative(RunnerProfile profile, LocalLoader loader, bool busy, bool pendingEdits, CancellationToken ct)
    {
        var rows = Inspect(profile.Name, loader.FilePath, null, loader, busy, false, pendingEdits, ct);
        try { NativePackages.ValidateLaunch(profile, loader, ct); rows.Add(new("Complete runtime / setup", "Ready", "Runtime companions, packaged launcher and its saved game setup passed inspection. No script or game was started.")); }
        catch (Exception ex) when (ex is ArgumentException or IOException or InvalidDataException or UnauthorizedAccessException or InvalidOperationException or BadImageFormatException) { rows.Add(new("Complete runtime / setup", "Needs attention", ex.Message)); }
        return rows;
    }
    public static List<ReadinessItem> Inspect(string name, string executable, string? game, LocalLoader? local, bool busy, bool source, bool pendingEdits, CancellationToken ct = default, string? remoteProblem = null)
    {
        ct.ThrowIfCancellationRequested();
        var rows = new List<ReadinessItem> { new(name, "Information", "Checks apply only to this selected runner. Hardware compatibility remains advisory."),
            new("Current work", busy ? "Busy" : "Ready", busy ? "Wait for the current game or file operation." : "No tracked game or file operation is active."),
            new("Editor", pendingEdits ? "Needs attention" : "Ready", pendingEdits ? "Unsaved changes are open. Save or Revert before relying on saved settings." : "No pending changes in this editor.") };
        if (local != null)
        {
            try { _ = LocalLoaderService.CreateStartInfo(local, ct); rows.Add(new("Loader configuration", "Ready", "Paths, working folder and arguments passed launch validation. No process was started.")); }
            catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException or InvalidOperationException) { rows.Add(new("Loader configuration", "Needs attention", ex.Message)); }
            try { if (NativeRunDiagnostics.Resolve(local) is { } target) rows.Add(NativeRunDiagnostics.InspectGame(target)); }
            catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException or InvalidOperationException) { rows.Add(new("Native game content", "Needs attention", ex.Message)); }
            return rows;
        }
        rows.Add(new("Runner executable", File.Exists(executable) ? "Ready" : "Missing", executable));
        if (!string.IsNullOrWhiteSpace(executable) && SafeStorage.HasReparsePoint(executable)) rows.Add(new("Runner path", "Needs attention", "This path contains a link. Review its destination before using it."));
        if (game != null) rows.Add(new("Game executable", File.Exists(game) ? "Ready" : "Missing", game));
        if (source) rows.Add(new("Build tools", "Information", "Only needed for source updates/builds. Use Home > Check readiness for the installed tool report; missing build tools do not prevent launching an existing executable."));
        rows.Add(remoteProblem != null
            ? new("Remote updates", "Needs attention", "The last update check failed: " + remoteProblem)
            : new("Remote updates", "Unknown", "No release server was contacted. Use this runner's Check for updates action."));
        return rows;
    }
}
