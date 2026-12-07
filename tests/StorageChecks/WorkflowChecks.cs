// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class WorkflowChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        var work = Path.Combine(root, "workflow-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(work);
        var path = Path.Combine(work, "history.json"); var history = new OperationHistory(path);
        for (var i = 0; i < 105; i++) history.Append(new(Guid.NewGuid(), "fixture", "Failed", DateTime.UtcNow, i, "Authorization: Bearer private-fixture-token"));
        check(history.Entries.Count == 100 && new OperationHistory(path).Entries.Count == 100, "Operation history must remain bounded on disk and after restart.");
        check(!File.ReadAllText(path).Contains("private-fixture-token"), "Persisted history must redact known credential formats.");
        history.Clear(); check(new OperationHistory(path).Entries.Count == 0, "Clear history must persist without affecting runner files.");
        File.WriteAllText(path, "{\"Format\":99,\"Entries\":[]}");
        var blocked = new OperationHistory(path); blocked.Append(new(Guid.NewGuid(), "fixture", "Cancelled", DateTime.UtcNow, 0, ""));
        check(blocked.Problem != null && File.ReadAllText(path).Contains("99"), "Unknown history format must preserve the original file.");
        var queue = new OperationCoordinator(); var failed = false;
        try { queue.Enqueue("fixture-failure", "fixture", ct => { queue.ReportResult(false, "actual fixture failure"); return Task.CompletedTask; }).GetAwaiter().GetResult(); }
        catch (InvalidOperationException ex) { failed = ex.Message == "actual fixture failure"; }
        check(failed && !queue.HasWork && !queue.OwnsLease, "A provider that reports failure must fail the queued result and release its lease.");
        queue.Enqueue("fixture-success", "fixture", ct => { queue.ReportResult(true); return Task.CompletedTask; }).GetAwaiter().GetResult();
        check(!queue.HasWork, "Reported success must complete normally.");
        var definition = "entry|original-destination"; var runs = 0;
        var recipe = new OperationRetry(() => definition, definition, () => { runs++; return Task.CompletedTask; });
        recipe.RunAsync().GetAwaiter().GetResult();
        definition = "entry|changed-destination"; var refused = false;
        try { recipe.RunAsync().GetAwaiter().GetResult(); } catch (InvalidOperationException) { refused = true; }
        check(refused && runs == 1 && recipe.Problem != null, "Retry must refuse a changed definition before executing its callback.");
        var brokenRecipe = new OperationRetry(() => throw new IOException("removed entry"), "expected", () => Task.CompletedTask);
        check(brokenRecipe.Problem != null, "Retry validation errors must be presented without running work.");
        var missing = Path.Combine(work, "missing.exe");
        var rows = RunnerReadiness.Inspect("fixture", missing, missing, null, false, false, true);
        check(rows.Count(x => x.Status == "Missing") == 2 && rows.Any(x => x.Item == "Editor" && x.Status == "Needs attention"), "Selected-runner readiness must identify missing paths and unsaved drafts.");
        check(!rows.Any(x => x.Item == "Build tools") && !File.Exists(missing), "Prebuilt readiness must not require source tools or create missing files.");
        var exe = Path.Combine(work, "fixture.exe"); File.WriteAllText(exe, "not executed");
        var loader = new LocalLoader { Name = "fixture", FilePath = exe, WorkingDirectory = work };
        var before = Directory.GetFileSystemEntries(work).Length;
        rows = RunnerReadiness.Inspect("fixture", exe, null, loader, false, false, false);
        check(rows.Any(x => x.Item == "Loader configuration" && x.Status == "Ready") && Directory.GetFileSystemEntries(work).Length == before, "Local readiness validates start information without executing or writing anything.");
    }
}
