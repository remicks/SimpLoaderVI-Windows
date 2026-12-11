// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Services;

/// <summary>
/// Advisory Windows exit explanations. An exit status identifies a symptom, not its root cause. When the runtime that
/// ran is known ("darner", "victory", "revictory", "larp"), graphics and memory failures get the one setting that
/// runtime offers against them; it is advice only and nothing is changed.
/// </summary>
public sealed class LaunchDiagnosis(string runtime = "other")
{
    private int _deviceRemoved;
    private int _deviceHung;
    private int _outOfMemory;
    public void Observe(string line)
    {
        if (line.Length > 8192) return;
        if (line.Contains("DXGI_ERROR_DEVICE_REMOVED", StringComparison.OrdinalIgnoreCase)) Interlocked.Exchange(ref _deviceRemoved, 1);
        if (line.Contains("DXGI_ERROR_DEVICE_HUNG", StringComparison.OrdinalIgnoreCase)) Interlocked.Exchange(ref _deviceHung, 1);
        if (line.Contains("E_OUTOFMEMORY", StringComparison.OrdinalIgnoreCase) || line.Contains("out of memory", StringComparison.OrdinalIgnoreCase)
            || line.Contains("0x8007000E", StringComparison.OrdinalIgnoreCase) || line.Contains("paging file is too small", StringComparison.OrdinalIgnoreCase))
            Interlocked.Exchange(ref _outOfMemory, 1);
    }
    public string Explain(int code)
    {
        if (code == 0) return Describe(code);
        var status = unchecked((uint)code);
        string text;
        if (Volatile.Read(ref _deviceRemoved) != 0)
            text = Describe(code) + " The runner log also reported DXGI_ERROR_DEVICE_REMOVED. Check the graphics driver and runner graphics settings; this is evidence, not a confirmed root cause.";
        else if (Volatile.Read(ref _deviceHung) != 0)
            text = Describe(code) + " The runner log also reported DXGI_ERROR_DEVICE_HUNG. Review the runner's graphics errors; the root cause is unconfirmed.";
        else if (Volatile.Read(ref _outOfMemory) != 0 && status is not (0xC0000017 or 0x8007000E))
            text = Describe(code) + " The runner log also reported running out of memory.";
        else text = Describe(code);
        var memory = Volatile.Read(ref _outOfMemory) != 0 || status is 0xC0000017 or 0x8007000E;
        var graphics = Volatile.Read(ref _deviceRemoved) != 0 || Volatile.Read(ref _deviceHung) != 0 || status is 0x887A0005 or 0x887A0006;
        if (Advice(runtime, graphics, memory) is { } advice) text += " " + advice;
        return text;
    }

    /// <summary>What the runtime that ran offers against a graphics or memory failure, or null when nothing specific.</summary>
    public static string? Advice(string runtime, bool graphics, bool memory)
    {
        if (!graphics && !memory) return null;
        var seriesS = runtime switch
        {
            "darner" => "On Darner, the Series S console setting (Darner page > Game Settings) uses less graphics memory; Darner also reads DARNER_PIPELINE_WORKERS, and 2 workers use less memory while shaders compile.",
            "victory" => "On VIctory-based runners, the series-s console setting on the runner's page uses less graphics memory than series-x.",
            "revictory" => "On ReVIctory, choose Series S in its Game Settings card; it uses less graphics memory.",
            "larp" => "On Larp, start the series-s launcher (series-s.cmd) of its package instead of series-x; it uses less graphics memory. For LarpCity, Error guide on the runner's page opens its list of known errors and fixes.",
            _ => null,
        };
        var pageFile = memory ? "Windows ran out of memory to give the game: let Windows manage the page file size, on a drive with at least 30 GB free, and close other large programs." : null;
        var parts = new[] { pageFile, seriesS }.Where(x => x != null).ToArray();
        return parts.Length == 0 ? null : string.Join(" ", parts) + " This is advice only; nothing was changed.";
    }

    public static string Describe(int exitCode) => unchecked((uint)exitCode) switch
    {
        0 => "Process finished normally.",
        0x887A0005 => "Graphics device removed (0x887A0005). The graphics device became unavailable. Check the runner log and graphics driver; try the runner's recommended graphics settings. This code alone does not identify the cause.",
        0x887A0006 => "Graphics device hung (0x887A0006). Check the runner log and graphics driver; try the runner's recommended graphics settings. This code alone does not identify the cause.",
        0xE06D7363 => "Unhandled C++ exception (0xE06D7363). Review the preceding runner errors and include them in a problem report; this code does not identify the failing component.",
        0xC0000005 => "Access violation (0xC0000005). The process accessed invalid memory. A runner, mod or driver issue is possible; the exit code alone cannot distinguish them.",
        0xC0000135 => "Missing dependency (0xC0000135). Windows could not load a required component. Check the runner's documented requirements; do not download individual DLLs from unknown sites.",
        0xC0000017 or 0x8007000E => $"Out of memory (0x{unchecked((uint)exitCode):X8}). Windows could not give the process the memory it asked for.",
        _ => $"Process ended with status 0x{unchecked((uint)exitCode):X8} ({exitCode}). No specific explanation is known; review the preceding errors or use Report a problem."
    };
}
