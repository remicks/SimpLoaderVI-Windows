// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Services;

internal static class GraphicsCapabilityChecks
{
    public static async Task Run(string root, Action<bool, string> check)
    {
        Directory.CreateDirectory(root);
        check(GraphicsCapabilities.IsProbeInvocation([GraphicsCapabilities.ProbeSwitch]), "exact helper invocation recognized");
        check(!GraphicsCapabilities.IsProbeInvocation([]) && !GraphicsCapabilities.IsProbeInvocation(["--startup", "--tray"]) && !GraphicsCapabilities.IsProbeInvocation([GraphicsCapabilities.ProbeSwitch, "--startup"]), "normal and mixed arguments retain normal app startup protections");
        var capable = new GraphicsAdapterInfo(0, "Fixture GPU", 0x1002, 16UL << 30, true, 0x66, true, false, "fixture");
        check(GraphicsCapabilities.ReVIctoryBaseline(capable, false) == "Supported", "known reference baseline supported without upload heaps");
        check(GraphicsCapabilities.ReVIctoryBaseline(capable with { MeshShaders = false }, false) == "Unsupported", "missing required mesh support");
        check(GraphicsCapabilities.ReVIctoryBaseline(capable with { MeshShaders = null }, false) == "Unknown", "unavailable mesh query remains unknown");
        check(GraphicsCapabilities.ReVIctoryBaseline(capable with { ShaderModel = 0x65 }, true) == "Unknown", "Windows 10 system runtime does not falsely reject Agility hardware");
        check(GraphicsCapabilities.ReVIctoryBaseline(capable with { ShaderModel = 0x65 }, false) == "Unsupported", "known low shader model under queried runtime");
        check(GraphicsCapabilities.ReVIctoryBaseline(capable with { Direct3D12 = null }, false) == "Unknown", "failed device query is not unsupported");
        check(GraphicsCapabilities.ShaderLabel(0x6A) == "6.10 or higher", "highest understood shader enum described honestly");
        var result = new GraphicsProbeResult([capable, capable with { Index = 1, Name = "Second GPU", MeshShaders = false }], "fixture");
        var roundTrip = GraphicsCapabilities.ParseReply(JsonSerializer.Serialize(result));
        check(roundTrip.Adapters.Count == 2 && roundTrip.Adapters[0].DedicatedVideoBytes == 16UL << 30, "bounded probe reply round trip");
        var rows = ReadinessService.GraphicsRows(result, 1, false);
        check(rows.Any(x => x.Item.Contains("Second GPU")) && !rows.Any(x => x.Item.Contains("Fixture GPU")), "adapter filtering uses identity rather than vendor guessing");
        check(ReadinessService.GraphicsRows(result, legacyWindowsRuntime: true).Any(x => x.Item == "Windows runtime caveat"), "legacy runtime caveat included");
        foreach (var invalid in new[]
        {
            JsonSerializer.Serialize(result with { Adapters = [capable, capable] }),
            JsonSerializer.Serialize(result with { Adapters = [capable with { Name = "bad\nname" }] }),
            JsonSerializer.Serialize(result with { Adapters = [capable with { ShaderModel = int.MaxValue }] }),
            JsonSerializer.Serialize(result with { Adapters = Enumerable.Range(0, 17).Select(i => capable with { Index = i }).ToList() }),
            "{\"Adapters\":null,\"Note\":\"bad\"}", new string('x', GraphicsCapabilities.MaxReplyChars + 1)
        })
        {
            try { GraphicsCapabilities.ParseReply(invalid); throw new Exception("invalid graphics reply accepted"); }
            catch (Exception ex) when (ex is IOException or InvalidDataException or JsonException) { check(true, "invalid graphics reply refused"); }
        }
        var exe = Environment.ProcessPath!;
        var success = await GraphicsCapabilities.InspectProcessAsync(exe, ["--graphics-valid-child"], TimeSpan.FromSeconds(8), CancellationToken.None);
        check(success.Adapters.Count == 1 && success.Adapters[0].Name == "Fixture GPU", "real helper response read without a shell");
        var malformed = await GraphicsCapabilities.InspectProcessAsync(exe, ["--graphics-malformed-child"], TimeSpan.FromSeconds(8), CancellationToken.None);
        check(malformed.Adapters.Count == 0 && malformed.Note.Contains("invalid"), "malformed helper response degrades to Unknown");
        var pidFile = Path.Combine(root, "timeout.pid");
        var timer = Stopwatch.StartNew();
        var timedOut = await GraphicsCapabilities.InspectProcessAsync(exe, ["--graphics-hang-child", pidFile], TimeSpan.FromSeconds(2), CancellationToken.None);
        check(timedOut.Adapters.Count == 0 && timedOut.Note.Contains("timed out") && timer.Elapsed < TimeSpan.FromSeconds(6), "wedged helper bounded by timeout");
        if (File.Exists(pidFile))
        {
            var alive = false;
            try { using var child = Process.GetProcessById(int.Parse(File.ReadAllText(pidFile))); alive = !child.HasExited; } catch (ArgumentException) { }
            check(!alive, "timed-out owned helper stopped");
        }
        using var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));
        try { await GraphicsCapabilities.InspectProcessAsync(exe, ["--graphics-hang-child", Path.Combine(root, "cancel.pid")], TimeSpan.FromSeconds(8), cancel.Token); throw new Exception("probe cancellation swallowed"); }
        catch (OperationCanceledException) { check(true, "user cancellation propagated"); }
        // Real hardware is queried only through the production isolated helper; no games, settings or registry writes.
        var real = await GraphicsCapabilities.InspectAsync(CancellationToken.None);
        check(real.Adapters.Count <= GraphicsCapabilities.MaxAdapters && real.Note.Length > 0, "real isolated system probe returns bounded result or explicit Unknown");
        Console.WriteLine($"Graphics hardware probe: {real.Adapters.Count} hardware adapter(s); {real.Note}");
        foreach (var adapter in real.Adapters)
            Console.WriteLine($"Graphics adapter: {adapter.Name}; D3D12={GraphicsCapabilities.Support(adapter.Direct3D12)}; SM={GraphicsCapabilities.ShaderLabel(adapter.ShaderModel)}; mesh={GraphicsCapabilities.Support(adapter.MeshShaders)}; upload={GraphicsCapabilities.Support(adapter.GpuUploadHeaps)}");
    }
}
