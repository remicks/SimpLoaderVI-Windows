// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Services;

/// <summary>Advisory Windows exit explanations. An exit status identifies a symptom, not its root cause.</summary>
public sealed class LaunchDiagnosis
{
    private int _deviceRemoved;
    private int _deviceHung;
    public void Observe(string line)
    {
        if (line.Length > 8192) return;
        if (line.Contains("DXGI_ERROR_DEVICE_REMOVED", StringComparison.OrdinalIgnoreCase)) Interlocked.Exchange(ref _deviceRemoved, 1);
        if (line.Contains("DXGI_ERROR_DEVICE_HUNG", StringComparison.OrdinalIgnoreCase)) Interlocked.Exchange(ref _deviceHung, 1);
    }
    public string Explain(int code)
    {
        if (code != 0 && Volatile.Read(ref _deviceRemoved) != 0)
            return Describe(code) + " The runner log also reported DXGI_ERROR_DEVICE_REMOVED. Check the graphics driver and runner graphics settings; this is evidence, not a confirmed root cause.";
        if (code != 0 && Volatile.Read(ref _deviceHung) != 0)
            return Describe(code) + " The runner log also reported DXGI_ERROR_DEVICE_HUNG. Review the runner's graphics errors; the root cause is unconfirmed.";
        return Describe(code);
    }

    public static string Describe(int exitCode) => unchecked((uint)exitCode) switch
    {
        0 => "Process finished normally.",
        0x887A0005 => "Graphics device removed (0x887A0005). The graphics device became unavailable. Check the runner log and graphics driver; try the runner's recommended graphics settings. This code alone does not identify the cause.",
        0x887A0006 => "Graphics device hung (0x887A0006). Check the runner log and graphics driver; try the runner's recommended graphics settings. This code alone does not identify the cause.",
        0xE06D7363 => "Unhandled C++ exception (0xE06D7363). Review the preceding runner errors and include them in a problem report; this code does not identify the failing component.",
        0xC0000005 => "Access violation (0xC0000005). The process accessed invalid memory. A runner, mod or driver issue is possible; the exit code alone cannot distinguish them.",
        0xC0000135 => "Missing dependency (0xC0000135). Windows could not load a required component. Check the runner's documented requirements; do not download individual DLLs from unknown sites.",
        _ => $"Process ended with status 0x{unchecked((uint)exitCode):X8} ({exitCode}). No specific explanation is known; review the preceding errors or use Report a problem."
    };
}
