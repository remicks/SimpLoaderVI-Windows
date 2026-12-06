// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Net;
using System.Net.Http;
using SimpLoaderVI.Services;

internal static class ReleaseReliabilityChecks
{
    private sealed class Handler(Func<HttpRequestMessage, HttpResponseMessage> reply) : HttpMessageHandler
    {
        public int Calls;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        { ct.ThrowIfCancellationRequested(); Calls++; return Task.FromResult(reply(request)); }
    }
    public static async Task Run(string root, Action<bool, string> check)
    {
        check(LaunchDiagnosis.Describe(unchecked((int)0xC0000005)).Contains("Access violation"), "signed Windows status normalized");
        check(LaunchDiagnosis.Describe(7).Contains("No specific explanation"), "unknown exit stays unknown");
        var diagnosis = new LaunchDiagnosis();
        diagnosis.Observe("error: DXGI_ERROR_DEVICE_REMOVED");
        check(diagnosis.Explain(1).Contains("log also reported"), "bounded log evidence explains generic failure");
        check(!diagnosis.Explain(0).Contains("log also reported"), "successful exit does not become crash from earlier warning");
        check(OperationProgress.Parse("Receiving objects: 42% (42/100)")?.Percent == 42, "git reported percent");
        check(OperationProgress.Parse("Building [===> ] 120/340: example")?.Percent == 35, "cargo reported count");
        check(OperationProgress.Parse("shaders 20/40")?.Percent == 50, "shader count");
        check(OperationProgress.Parse("Compiling example v1.2")?.Percent == null, "compiling has no fabricated total");
        check(OperationProgress.Parse("shaders 40/0") == null, "zero total rejected");
        check(OperationProgress.Parse("Receiving objects: 999%") == null, "impossible percent rejected");
        check(OperationProgress.Parse(new string('x', 9000)) == null, "parser input bounded");
        check(!GitRecovery.IsCertificateChainFailure("Authentication failed"), "authentication never triggers certificate retry");
        check(GitRecovery.IsCertificateChainFailure("fatal: SSL certificate problem: unable to get local issuer certificate"), "recognized certificate chain");
        Directory.CreateDirectory(Path.Combine(root, ".git"));
        var lockFile = Path.Combine(root, ".git", "index.lock");
        File.WriteAllText(lockFile, "active fixture lock");
        check(GitRecovery.LockProblem(root)?.Contains("No lock was deleted") == true && File.ReadAllText(lockFile) == "active fixture lock", "active lock diagnosed and preserved");
        var retryCalls = 0;
        var retryArgs = Array.Empty<string>();
        var retryCode = await GitRecovery.RunWithRecoveryAsync(["fetch", "origin"], null, _ => { }, (args, log, _) =>
        {
            retryCalls++;
            retryArgs = args.ToArray();
            log("SSL certificate problem: unable to get local issuer certificate");
            return Task.FromResult(retryCalls == 1 ? 1 : 0);
        });
        check(retryCode == 0 && retryCalls == 2 && retryArgs.Take(2).SequenceEqual(new[] { "-c", "http.sslBackend=schannel" }) && !retryArgs.Any(x => x.Contains("sslVerify")), "one scoped certificate retry keeps TLS verification");
        retryCalls = 0;
        await GitRecovery.RunWithRecoveryAsync(["fetch", "origin"], null, _ => { }, (_, log, _) =>
        { retryCalls++; log("Authentication failed"); return Task.FromResult(1); });
        check(retryCalls == 1, "unrelated failures never retried");
        retryCalls = 0;
        await GitRecovery.RunWithRecoveryAsync(["clone", "https://example.com/repo", root], null, _ => { }, (_, log, _) =>
        { retryCalls++; log("SSL certificate problem: unable to get local issuer certificate"); return Task.FromResult(1); });
        check(retryCalls == 1 && File.Exists(lockFile), "partial clone never reused or deleted for retry");
        retryCalls = 0;
        await GitRecovery.RunWithRecoveryAsync(["fetch", "origin"], root, _ => { }, (_, _, _) =>
        { retryCalls++; return Task.FromResult(0); });
        check(retryCalls == 0 && File.Exists(lockFile), "existing lock prevents Git command without deleting it");
        var output = new List<string>();
        var exit = await ProcessRunner.RunAsync(Environment.ProcessPath!, new[] { "--progress-child" }, null,
            line => { lock (output) output.Add(line); });
        check(exit == 7 && output.Any(x => OperationProgress.Parse(x)?.Percent == 42) && output.All(x => x.Length <= LogRelay.MaxChunkChars), "real fixture process delivers CR progress and bounded long output with exit status");
        var now = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var conditional = false;
        using var handler = new Handler(request =>
        {
            conditional = request.Headers.IfNoneMatch.Any();
            if (conditional) return new(HttpStatusCode.NotModified);
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("fixture") };
            response.Headers.ETag = new("\"fixture-v1\"");
            return response;
        });
        using var client = new HttpClient(handler);
        var cache = new ReleaseCache(client, () => now);
        check(await cache.GetAsync("https://example.com/releases") == "fixture", "metadata read");
        await cache.GetAsync("https://example.com/releases");
        check(handler.Calls == 1, "TTL avoids duplicate request");
        now += TimeSpan.FromMinutes(3);
        check(await cache.GetAsync("https://example.com/releases") == "fixture" && conditional && handler.Calls == 2, "ETag 304 reuses validated body");
        cache.RequestRefresh();
        await cache.GetAsync("https://example.com/releases");
        check(handler.Calls == 3, "manual refresh revalidates fresh metadata");
        using var cancel = new CancellationTokenSource(); cancel.Cancel();
        try { await cache.GetAsync("https://example.com/releases", cancel.Token); throw new Exception("cached cancellation ignored"); }
        catch (OperationCanceledException) { check(true, "cancellation observed even on hit"); }
        using var limitedHandler = new Handler(_ =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
            response.Headers.RetryAfter = new(TimeSpan.FromMinutes(5));
            return response;
        });
        using var limitedClient = new HttpClient(limitedHandler);
        var limited = new ReleaseCache(limitedClient, () => now);
        for (var i = 0; i < 2; i++)
        {
            try { await limited.GetAsync("https://example.com/releases/" + i, refresh: true); throw new Exception("cooldown ignored"); }
            catch (IOException) { }
        }
        check(limitedHandler.Calls == 1, "host cooldown shared across metadata URLs and manual refresh");
        now += TimeSpan.FromMinutes(6);
        try { await limited.GetAsync("https://example.com/releases"); } catch (IOException) { }
        check(limitedHandler.Calls == 2, "requests resume after cooldown");
        using var evictionHandler = new Handler(_ => new(HttpStatusCode.OK) { Content = new StringContent("small") });
        using var evictionClient = new HttpClient(evictionHandler);
        var evicting = new ReleaseCache(evictionClient, () => now);
        for (var i = 0; i < 33; i++) { now += TimeSpan.FromMilliseconds(1); await evicting.GetAsync("https://example.com/" + i); }
        await evicting.GetAsync("https://example.com/0");
        check(evictionHandler.Calls == 34, "cache evicts oldest beyond 32 entries");
        using var budgetHandler = new Handler(_ => new(HttpStatusCode.OK) { Content = new StringContent(new string('x', 3 * 1024 * 1024)) });
        using var budgetClient = new HttpClient(budgetHandler);
        var budget = new ReleaseCache(budgetClient, () => now);
        await budget.GetAsync("https://example.com/large-a"); now += TimeSpan.FromMilliseconds(1);
        await budget.GetAsync("https://example.com/large-b");
        await budget.GetAsync("https://example.com/large-a");
        check(budgetHandler.Calls == 3, "cache evicts by retained text bytes before count limit");
        var fail = false;
        using var offlineHandler = new Handler(_ => fail ? new(HttpStatusCode.ServiceUnavailable) : new(HttpStatusCode.OK) { Content = new StringContent("old") });
        using var offlineClient = new HttpClient(offlineHandler);
        var offline = new ReleaseCache(offlineClient, () => now);
        await offline.GetAsync("https://example.com/releases");
        now += TimeSpan.FromMinutes(3); fail = true;
        try { await offline.GetAsync("https://example.com/releases"); throw new Exception("silently used stale metadata"); }
        catch (HttpRequestException) { check(true, "failed refresh never silently returns stale metadata"); }
        using var extremeHandler = new Handler(_ =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
            response.Headers.TryAddWithoutValidation("Retry-After", "922337203685");
            return response;
        });
        using var extremeClient = new HttpClient(extremeHandler);
        try { await new ReleaseCache(extremeClient, () => now).GetAsync("https://example.com/releases"); throw new Exception("rate limit ignored"); }
        catch (IOException) { check(true, "extreme server retry delay safely bounded"); }
        using var largeHandler = new Handler(_ => new(HttpStatusCode.OK) { Content = new StringContent(new string('x', (int)DownloadService.MaxApiAnswer + 1)) });
        using var largeClient = new HttpClient(largeHandler);
        try { await new ReleaseCache(largeClient).GetAsync("https://example.com/releases"); throw new Exception("oversized metadata accepted"); }
        catch (IOException) { check(true, "oversized metadata rejected before cache"); }
    }
}
