// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI.Services;

internal static class OptReliabilityChecks
{
    internal static void Run(Action<bool, string> check)
    {
        var draft = new SimpLoaderVI.AppearanceDraftVersion();
        var beforeImport = draft.Current;
        check(draft.Matches(beforeImport), "An unchanged appearance draft accepts the import result.");
        draft.Changed();
        check(!draft.Matches(beforeImport), "Editing or saving the draft invalidates a pending import.");
        check(draft.Matches(draft.Current), "A subsequent import can capture the new generation.");

        // Only disposable queue files and synthetic lookup callbacks; no Window, runner or network.
        var root = Path.Combine(Path.GetTempPath(), "SimpLoaderVI-opt-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var accepted = Enumerable.Range(0, 8).AsParallel().WithDegreeOfParallelism(2)
                .Select(i => PlayCommand.Enqueue(root, "fixture:" + i, "fixture")).ToArray();
            check(accepted.All(ticket => ticket != null) && accepted.Distinct().Count() == 8, "Concurrent requests have distinct receipts.");
            check(PlayCommand.Drain(root, "different-scope").Count == 0, "Other instances cannot consume this spool.");
            var ids = PlayCommand.Drain(root, "fixture");
            check(ids.Count == 8 && ids.Distinct().Count() == 8 && PlayCommand.Drain(root, "fixture").Count == 0,
                "A single wake drains all accepted events once.");
            for (var i = 0; i < PlayCommand.QueueCapacity; i++)
                check(PlayCommand.Enqueue(root, "bounded:" + i) != null, "An available mailbox slot accepts a request.");
            check(PlayCommand.Enqueue(root, "over-capacity") == null && PlayCommand.Drain(root).Count == PlayCommand.QueueCapacity,
                "A full mailbox rejects without replacing any request.");
            var withdrawn = PlayCommand.Enqueue(root, "cancel");
            check(withdrawn != null && PlayCommand.Withdraw(root, withdrawn, null) && PlayCommand.Drain(root).Count == 0,
                "Only the matching receipt withdraws its pending request.");
            check(PlayCommand.Enqueue(root, "expiry") != null &&
                PlayCommand.Drain(root, at: DateTime.UtcNow.AddMinutes(2)).Count == 0 && PlayCommand.Drain(root).Count == 0,
                "No expired request reaches the launcher.");
            var occupied = Path.Combine(root, "file-not-folder");
            File.WriteAllText(occupied, "fixture");
            check(PlayCommand.Enqueue(occupied, "failure") == null, "A write failure cannot return an acceptance receipt.");
        }
        finally
        {
            // Files-only fixture cleanup; these queues are not production app data.
            foreach (var folder in Directory.EnumerateDirectories(root))
            {
                foreach (var file in Directory.EnumerateFiles(folder)) File.Delete(file);
                Directory.Delete(folder);
            }
            foreach (var file in Directory.EnumerateFiles(root)) File.Delete(file);
            Directory.Delete(root);
        }

        static async Task<List<NativePackages.Asset>> Stalled(CancellationToken token)
        {
            await Task.Delay(Timeout.Infinite, token);
            return [];
        }
        var messages = new List<string>();
        var assets = NativePackages.OptionalLegacyAssetsAsync(Stalled, CancellationToken.None, messages.Add, TimeSpan.FromMilliseconds(20))
            .GetAwaiter().GetResult();
        check(assets.Count == 0 && messages.Count == 1, "An optional timeout returns an empty legacy list, not a failure for existing results.");
        using var caller = new CancellationTokenSource();
        var pending = NativePackages.OptionalLegacyAssetsAsync(Stalled, caller.Token, messages.Add, TimeSpan.FromSeconds(20));
        caller.Cancel();
        try { pending.GetAwaiter().GetResult(); }
        catch (OperationCanceledException) { check(messages.Count == 1, "Caller cancellation still propagates."); return; }
        check(false, "Caller cancellation did not propagate.");
    }
}
