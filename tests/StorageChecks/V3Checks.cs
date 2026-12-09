// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Net;
using System.Net.Http;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class V3Checks
{
    internal static void Run(string root, Action<bool, string> check)
    {
        var originalRoot = RunnerService.CustomRunnersRoot;
        RunnerService.CustomRunnersRoot = Path.Combine(root, "managed");
        try
        {
            var profile = new RunnerProfile { Id = "custom-payload", Name = "Fixture", Exe = @"target\release\victory.exe" };
            var build = Path.GetDirectoryName(RunnerService.BuildExePath(profile))!;
            Directory.CreateDirectory(Path.Combine(build, "assets"));
            File.WriteAllText(Path.Combine(build, "victory.exe"), "old exe");
            File.WriteAllText(Path.Combine(build, "support.dll"), "old DLL");
            File.WriteAllText(Path.Combine(build, "assets", "shader.bin"), "old shader");
            File.WriteAllText(Path.Combine(build, "settings.ini"), "personal settings");
            RuntimePackages.Publish(profile, RunnerService.BuildExePath(profile), "old", null);
            var active = Path.GetDirectoryName(RunnerService.ExePath(profile))!;
            check(active != build && File.ReadAllText(Path.Combine(active, "support.dll")) == "old DLL", "runtime published separately from build checkout with DLLs and assets");
            RuntimePackages.SetPrevious(profile, RuntimePackages.Capture(profile, RunnerService.ExePath(profile), "old"));
            File.WriteAllText(Path.Combine(build, "victory.exe"), "new exe"); File.WriteAllText(Path.Combine(build, "support.dll"), "new DLL");
            File.WriteAllText(Path.Combine(build, "new-runtime.dll"), "new companion");
            File.WriteAllText(Path.Combine(build, "assets", "shader.bin"), "new shader");
            File.WriteAllText(Path.Combine(active, "settings.ini"), "latest preferences");
            File.WriteAllText(Path.Combine(active, "user-note.txt"), "untracked note");
            Directory.CreateDirectory(Path.Combine(active, "saves")); File.WriteAllText(Path.Combine(active, "saves", "progress.dat"), "latest progress");
            RuntimePackages.Publish(profile, RunnerService.BuildExePath(profile), "new", RunnerService.ExePath(profile));
            check(File.ReadAllText(Path.Combine(active, "settings.ini")) == "latest preferences" && File.ReadAllText(Path.Combine(active, "user-note.txt")) == "untracked note", "publish preserves current settings and untracked files");
            var restored = RuntimePackages.Restore(profile, RunnerService.ExePath(profile), "new");
            check(restored == "old" && File.ReadAllText(Path.Combine(active, "support.dll")) == "old DLL" && File.ReadAllText(Path.Combine(active, "assets", "shader.bin")) == "old shader" && !File.Exists(Path.Combine(active, "new-runtime.dll")), "rollback restores whole runtime and removes newer owned companion files");
            check(File.ReadAllText(Path.Combine(active, "saves", "progress.dat")) == "latest progress" && File.ReadAllText(Path.Combine(active, "settings.ini")) == "latest preferences" && File.Exists(Path.Combine(active, "user-note.txt")), "runtime rollback keeps latest saves, settings and untracked files");
            RuntimePackages.Restore(profile, RunnerService.ExePath(profile), "old");
            check(File.ReadAllText(Path.Combine(active, "support.dll")) == "new DLL" && File.Exists(Path.Combine(active, "new-runtime.dll")), "runtime rollback can be undone with complete payload");
            var previous = RuntimePackages.PreviousSnapshot(profile)!;
            File.WriteAllText(Path.Combine(previous, "payload", "support.dll"), "tampered");
            try { RuntimePackages.Restore(profile, RunnerService.ExePath(profile), "new"); throw new Exception("Tampered runtime accepted"); }
            catch (InvalidDataException) { check(File.ReadAllText(Path.Combine(active, "support.dll")) == "new DLL", "tampered rollback leaves current runtime untouched"); }
            using var cancel = new CancellationTokenSource(); cancel.Cancel();
            try { RuntimePackages.Publish(profile, RunnerService.BuildExePath(profile), "cancelled", RunnerService.ExePath(profile), cancel.Token); throw new Exception("Cancelled publish accepted"); }
            catch (OperationCanceledException) { check(RuntimePackages.Read(active)!.Version == "new", "cancelled runtime staging keeps active installation unchanged"); }
            RuntimePackages.SetPrevious(profile, RuntimePackages.Capture(profile, RunnerService.ExePath(profile), "new"));
            var renamed = Path.Combine(build, "renamed.exe"); File.WriteAllText(renamed, "renamed payload");
            RuntimePackages.Publish(profile, renamed, "renamed", RunnerService.ExePath(profile));
            RuntimePackages.Restore(profile, RunnerService.ExePath(profile), "renamed");
            check(Path.GetFileName(RunnerService.ExePath(profile)) == "victory.exe", "runtime rollback restores the recorded entry point even after executable names change");
            check(SafeStorage.ProblemWithRegisteredDataFolder(active) != null, "registered data cannot overlap owned runtime cleanup");
        }
        finally { RunnerService.CustomRunnersRoot = originalRoot; }

        var external = Path.Combine(root, "external-game-folder"); Directory.CreateDirectory(external);
        var externalExe = Path.Combine(external, "runner.exe"); File.WriteAllText(externalExe, "old provider exe");
        File.WriteAllText(Path.Combine(external, "game.exe"), "must survive");
        File.WriteAllText(Path.Combine(external, "settings.ini"), "personal preferences");
        PrebuiltRollback.Keep("fixture-provider", externalExe, "v1", storageRoot: root);
        File.WriteAllText(externalExe, "new provider exe");
        check(PrebuiltRollback.Restore("fixture-provider", externalExe, "v2", storageRoot: root) == "v1" && File.ReadAllText(externalExe) == "old provider exe", "prebuilt rollback restores only the release executable in a shared game folder");
        check(File.ReadAllText(Path.Combine(external, "game.exe")) == "must survive" && File.ReadAllText(Path.Combine(external, "settings.ini")) == "personal preferences", "prebuilt rollback never snapshots or replaces unrelated game files and settings");
        check(PrebuiltRollback.Restore("fixture-provider", externalExe, "v1", storageRoot: root) == "v2" && File.ReadAllText(externalExe) == "new provider exe", "prebuilt rollback preserves the replaced executable for undo");

        PrebuiltRollback.Keep("fixture-provider", externalExe, "v2", storageRoot: root); // Simulate a verified update whose final commit failed.
        check(PrebuiltRollback.Restore("fixture-provider", externalExe, "v2", storageRoot: root) == "v1" && File.ReadAllText(externalExe) == "old provider exe", "failed update backup identical to the current payload does not hide the prior working release");
        var json = JsonSerializer.Serialize(new { tag_name = "v1", assets = new[] { new { name = "Kerosene-v1-victory-darner.zip", browser_download_url = "https://github.com/ACDevkit/Kerosene/releases/download/v1/package.zip", digest = "sha256:" + new string('a', 64) } } });
        check(ModCatalog.ReadKeroseneRelease(json).Sha256 == new string('a', 64), "catalog selects only documented Kerosene package with release digest");
        foreach (var invalid in new[] { json.Replace("sha256:", "sha512:"), json.Replace("github.com/ACDevkit", "evil.example/ACDevkit"), json.Replace("victory-darner.zip", "larp.zip") })
        { try { ModCatalog.ReadKeroseneRelease(invalid); throw new Exception("Invalid catalog package accepted"); } catch (InvalidDataException) { check(true, "missing digest, off-project URL or wrong runner variant rejected"); } }
        var zipFile = Path.Combine(root, "mod-fixture.zip");
        using (var zip = ZipFile.Open(zipFile, ZipArchiveMode.Create))
            foreach (var name in new[] { "mods/ViceHook.dll", "mods/Kerosene.asi", "mods/Kerosene/themes/demo.ini", "install.cmd" }) { using var writer = new StreamWriter(zip.CreateEntry(name).Open()); writer.Write("fixture"); }
        var unpack = Path.Combine(root, "mod-payload"); ModCatalog.ExtractKerosene(zipFile, unpack);
        check(File.Exists(Path.Combine(unpack, "ViceHook.dll")) && !File.Exists(Path.Combine(unpack, "install.cmd")), "catalog extraction copies only approved mods payload; installation scripts are excluded");
        QueueChecks(check).GetAwaiter().GetResult();
        RedirectChecks(check).GetAwaiter().GetResult();
        var retentionSource = Path.Combine(root, "retention-data"); Directory.CreateDirectory(retentionSource); File.WriteAllText(Path.Combine(retentionSource, "save.dat"), "progress");
        var retentionRoot = Path.Combine(root, "retention-backups");
        var oldest = FolderSnapshots.Create(retentionSource, retentionRoot, "protected");
        FolderSnapshots.Create(retentionSource, retentionRoot, "middle");
        var newest = FolderSnapshots.Create(retentionSource, retentionRoot, "newest");
        Directory.CreateDirectory(Path.Combine(retentionRoot, "unknown-user-folder"));
        FolderSnapshots.Prune(retentionRoot, 2, protectedSnapshot: oldest);
        check(FolderSnapshots.List(retentionRoot).Count == 2 && Directory.Exists(oldest) && Directory.Exists(newest) && Directory.Exists(Path.Combine(retentionRoot, "unknown-user-folder")) && File.Exists(Path.Combine(retentionSource, "save.dat")), "retention removes only recognized owned snapshots and keeps newest/protected backups plus unrelated folders");
    }

    private sealed class RedirectTransport(Func<int, Uri> redirect, bool final = false) : HttpMessageHandler
    {
        public int Requests { get; private set; }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests++;
            var response = new HttpResponseMessage(final && Requests > 1 ? HttpStatusCode.OK : HttpStatusCode.Redirect) { Content = new StringContent("fixture") };
            if (response.StatusCode == HttpStatusCode.Redirect) response.Headers.Location = redirect(Requests);
            return Task.FromResult(response);
        }
    }
    private static async Task RedirectChecks(Action<bool, string> check)
    {
        var allowed = new RedirectTransport(_ => new Uri("https://assets.example/package"), true);
        using (var client = new HttpClient(new HttpsRedirectHandler(allowed)))
        using (var response = await client.GetAsync("https://project.example/package"))
            check(response.IsSuccessStatusCode && allowed.Requests == 2, "HTTPS release redirects succeed with bounded transport");
        var downgrade = new RedirectTransport(_ => new Uri("http://assets.example/package"));
        using (var client = new HttpClient(new HttpsRedirectHandler(downgrade)))
        {
            try { using var response = await client.GetAsync("https://project.example/package"); throw new Exception("HTTP downgrade accepted"); }
            catch (HttpRequestException) { check(downgrade.Requests == 1, "HTTP redirect rejected before any insecure request is sent"); }
        }
        var loop = new RedirectTransport(_ => new Uri("https://project.example/loop"));
        using (var client = new HttpClient(new HttpsRedirectHandler(loop)))
        {
            try { using var response = await client.GetAsync("https://project.example/package"); throw new Exception("Redirect loop accepted"); }
            catch (HttpRequestException) { check(loop.Requests == 8, "redirect loops are bounded"); }
        }
    }

    private static async Task QueueChecks(Action<bool, string> check)
    {
        var queue = new OperationCoordinator(); var gate = new TaskCompletionSource(); var order = new List<string>();
        var first = queue.Enqueue("a", "first", async ct => { check(queue.OwnsLease && OperationCoordinator.AmbientToken.CanBeCanceled, "queue callback owns its operation lease and propagates cancellation to metadata"); await gate.Task.WaitAsync(ct); order.Add("a"); });
        check(!queue.OwnsLease && !OperationCoordinator.AmbientToken.CanBeCanceled && queue.HasWork, "queue lease does not leak into caller context");
        var second = queue.Enqueue("b", "second", ct => { order.Add("b"); return Task.CompletedTask; });
        var third = queue.Enqueue("c", "third", ct => { order.Add("c"); return Task.CompletedTask; });
        queue.Move(queue.Pending.Single(x => x.Key == "c"), -1);
        gate.SetResult(); await Task.WhenAll(first, second, third);
        check(order.SequenceEqual(new[] { "a", "c", "b" }), "queue serializes callbacks and honors pending reorder");
        var ready = new TaskCompletionSource();
        var cancelled = queue.Enqueue("cancel", "cancel", async ct => { ready.SetResult(); await Task.Delay(Timeout.Infinite, ct); });
        await ready.Task; queue.CancelActive();
        try { await cancelled; throw new Exception("Cancellation not observed"); } catch (OperationCanceledException) { check(true, "active cancellation reaches actual running operation"); }
        var after = queue.Enqueue("after", "after", ct => Task.CompletedTask); await after;
        check(!queue.HasWork, "queue continues after cancellation and releases exclusivity");
        var block = new TaskCompletionSource();
        var held = queue.Enqueue("held", "held", ct => block.Task);
        var removed = queue.Enqueue("removed", "removed", ct => throw new Exception("Removed operation executed"));
        queue.Remove(queue.Pending.Single(x => x.Key == "removed"));
        try { await removed; throw new Exception("Removed operation not cancelled"); } catch (OperationCanceledException) { check(true, "removing a pending operation prevents it from executing"); }
        block.SetResult(); await held;
        var failed = queue.Enqueue("failure", "failure", ct => throw new InvalidDataException("fixture failure"));
        try { await failed; throw new Exception("Failure swallowed"); } catch (InvalidDataException) { check(true, "operation failure is reported to its caller"); }
        await queue.Enqueue("recovered", "recovered", ct => Task.CompletedTask);
        check(!queue.HasWork, "failure does not strand the queue or an active lease");
    }
}
