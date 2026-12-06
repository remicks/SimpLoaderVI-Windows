// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;

namespace SimpLoaderVI.Services;

public sealed record GraphicsAdapterInfo(int Index, string Name, uint VendorId, ulong DedicatedVideoBytes,
    bool? Direct3D12, int? ShaderModel, bool? MeshShaders, bool? GpuUploadHeaps, string Note);
public sealed record GraphicsProbeResult(List<GraphicsAdapterInfo> Adapters, string Note);

/// <summary>Read-only, on-demand diagnostics. Driver calls run only in a disposable helper process.</summary>
public static class GraphicsCapabilities
{
    public const string ProbeSwitch = "--graphics-capabilities-probe";
    public static bool IsProbeInvocation(IReadOnlyList<string> args) => args.Count == 1 && args[0] == ProbeSwitch;
    public const int MaxAdapters = 16;
    public const int MaxReplyChars = 32768;
    public static readonly TimeSpan ProbeTimeout = TimeSpan.FromSeconds(12);
    public static GraphicsProbeResult Unknown(string reason) => new([], reason);

    public static Task<GraphicsProbeResult> InspectAsync(CancellationToken ct) =>
        InspectProcessAsync(Path.ChangeExtension(typeof(GraphicsCapabilities).Assembly.Location, ".exe"), [], ProbeTimeout, ct);

    /// <summary>Separate entry point also permits owned disposable helper fixtures; never invokes a shell.</summary>
    public static async Task<GraphicsProbeResult> InspectProcessAsync(string executable, IEnumerable<string> prefixArguments,
        TimeSpan timeout, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(ct);
        stop.CancelAfter(timeout);
        using var process = new Process { StartInfo = new ProcessStartInfo(executable)
        {
            UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true,
            WorkingDirectory = AppContext.BaseDirectory
        } };
        foreach (var arg in prefixArguments) process.StartInfo.ArgumentList.Add(arg);
        process.StartInfo.ArgumentList.Add(ProbeSwitch);
        Task<string>? stdout = null, stderr = null;
        try
        {
            if (!process.Start()) return Unknown("Graphics probe could not start. No launch settings were changed.");
            // A wedged driver or excessive helper output cannot leave an owned probe running indefinitely.
            using var registration = stop.Token.Register(() => { try { if (!process.HasExited) process.Kill(); } catch { } });
            stdout = ReadReplyAsync(process.StandardOutput, stop.Token);
            stderr = ReadReplyAsync(process.StandardError, stop.Token);
            await process.WaitForExitAsync(stop.Token).ConfigureAwait(false);
            await Task.WhenAll(stdout, stderr).ConfigureAwait(false);
            ct.ThrowIfCancellationRequested();
            if (process.ExitCode != 0) return Unknown("Graphics probe failed. Driver capabilities are unknown; launching remains available.");
            return ParseReply(await stdout.ConfigureAwait(false));
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        { return Unknown("Graphics probe timed out. Driver capabilities are unknown; launching remains available."); }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex) when (ex is IOException or InvalidDataException or System.ComponentModel.Win32Exception or InvalidOperationException or JsonException)
        { return Unknown("Graphics probe was unavailable or returned an invalid response. Launching remains available."); }
        finally
        {
            stop.Cancel();
            try
            {
                if (!process.HasExited) process.Kill();
                await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(1)).ConfigureAwait(false);
            }
            catch { /* Never let a broken helper prevent readiness from returning. */ }
            if (stdout != null && stderr != null)
            {
                try { await Task.WhenAll(stdout, stderr).WaitAsync(TimeSpan.FromSeconds(1)).ConfigureAwait(false); }
                catch { /* Observe pipe cancellation/failure without changing the diagnostic result. */ }
            }
        }
    }

    private static async Task<string> ReadReplyAsync(StreamReader reader, CancellationToken ct)
    {
        var text = new StringBuilder();
        var buffer = new char[1024];
        int count;
        while ((count = await reader.ReadAsync(buffer.AsMemory(), ct).ConfigureAwait(false)) > 0)
        {
            if (text.Length + count > MaxReplyChars) throw new IOException("Graphics probe output exceeded its limit.");
            text.Append(buffer, 0, count);
        }
        return text.ToString();
    }

    public static GraphicsProbeResult ParseReply(string json)
    {
        if (json.Length > MaxReplyChars) throw new InvalidDataException("Graphics probe reply is too large.");
        var result = JsonSerializer.Deserialize<GraphicsProbeResult>(json, new JsonSerializerOptions { MaxDepth = 8 });
        if (result?.Adapters == null || result.Adapters.Count > MaxAdapters || result.Note == null || result.Note.Length > 1024)
            throw new InvalidDataException("Invalid graphics probe reply.");
        var seen = new HashSet<int>();
        foreach (var adapter in result.Adapters)
            if (adapter == null || adapter.Index < 0 || adapter.Index >= MaxAdapters || !seen.Add(adapter.Index) ||
                string.IsNullOrWhiteSpace(adapter.Name) || adapter.Name.Length > 128 || adapter.Name.Any(char.IsControl) ||
                adapter.Note == null || adapter.Note.Length > 1024 || adapter.ShaderModel is { } model && model is not (0x51 or >= 0x60 and <= 0x6A))
                throw new InvalidDataException("Invalid graphics adapter data.");
        return result;
    }

    public static string Support(bool? value) => value switch { true => "Supported", false => "Unsupported", null => "Unknown" };
    public static string ShaderLabel(int? value) => value == null ? "Unknown" : $"{value.Value >> 4}.{value.Value & 15}" + (value == 0x6A ? " or higher" : "");

    /// <summary>Reference assessment, not a promise about an arbitrary installed runner build.</summary>
    public static string ReVIctoryBaseline(GraphicsAdapterInfo adapter, bool legacyWindowsRuntime)
    {
        if (adapter.Direct3D12 == false || adapter.MeshShaders == false) return "Unsupported";
        if (adapter.ShaderModel is < 0x66)
            return legacyWindowsRuntime ? "Unknown" : "Unsupported";
        return adapter.Direct3D12 == true && adapter.MeshShaders == true && adapter.ShaderModel >= 0x66 ? "Supported" : "Unknown";
    }
}
