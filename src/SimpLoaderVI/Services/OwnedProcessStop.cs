// SPDX-License-Identifier: GPL-3.0-only
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace SimpLoaderVI.Services;

/// <summary>
/// Stop for a game this app started: first asks the windows of that process tree to close, the way the window's own
/// close button would, so the runtime can save its shader cache and state; then, after a bounded wait, force-stops
/// whatever is left of the same tree. Only descendants of the given process are touched (never other programs with the
/// same name), and a child must have started after its parent, so a reused process id is never mistaken for one.
/// </summary>
public static class OwnedProcessStop
{
    public static readonly TimeSpan DefaultGrace = TimeSpan.FromSeconds(10);

    /// <summary>Asks the tree to close, waits up to <paramref name="grace"/>, then force-stops what is left. Returns true when it closed by itself.</summary>
    public static async Task<bool> StopAsync(Process root, TimeSpan grace, Action<string>? log = null)
    {
        if (HasExited(root)) return true;
        var asked = 0;
        foreach (var process in Tree(root))
            using (process)
            {
                try { if (!process.HasExited && process.MainWindowHandle != IntPtr.Zero && process.CloseMainWindow()) asked++; }
                catch (Exception ex) when (ex is InvalidOperationException or Win32Exception or NotSupportedException) { }
            }
        if (asked > 0)
        {
            log?.Invoke($"Asked the game to close. If it is still running after {grace.TotalSeconds:0} seconds it is force-stopped.");
            using var wait = new CancellationTokenSource(grace);
            try { await root.WaitForExitAsync(wait.Token); } catch (OperationCanceledException) { }
            if (HasExited(root)) return true;
        }
        try
        {
            root.Kill(entireProcessTree: true);
            if (asked > 0) log?.Invoke("The game did not close in time and was force-stopped.");
        }
        catch (Exception ex) when (ex is InvalidOperationException or Win32Exception or NotSupportedException) { }
        return false;
    }

    private static bool HasExited(Process process)
    {
        try { return process.HasExited; }
        catch (Exception ex) when (ex is InvalidOperationException or Win32Exception or NotSupportedException) { return true; }
    }

    /// <summary>The process and its descendants that are still running. The caller disposes them.</summary>
    public static List<Process> Tree(Process root)
    {
        var result = new List<Process>();
        Dictionary<int, List<int>> children;
        try { children = ChildMap(); }
        catch (Win32Exception) { return result; }
        var queue = new Queue<(int Id, DateTime Started)>();
        try { queue.Enqueue((root.Id, root.StartTime)); }
        catch (Exception ex) when (ex is InvalidOperationException or Win32Exception or NotSupportedException) { return result; }
        var seen = new HashSet<int>();
        while (queue.Count > 0 && result.Count < 256)
        {
            var (id, started) = queue.Dequeue();
            if (!seen.Add(id)) continue;
            Process process;
            try { process = Process.GetProcessById(id); if (process.StartTime < started.AddSeconds(-1)) { process.Dispose(); continue; } }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception or NotSupportedException) { continue; }
            result.Add(process);
            DateTime own;
            try { own = process.StartTime; } catch (Exception ex) when (ex is InvalidOperationException or Win32Exception or NotSupportedException) { continue; }
            if (children.TryGetValue(id, out var kids)) foreach (var kid in kids) queue.Enqueue((kid, own));
        }
        return result;
    }

    private static Dictionary<int, List<int>> ChildMap()
    {
        var map = new Dictionary<int, List<int>>();
        var snapshot = CreateToolhelp32Snapshot(0x2 /* TH32CS_SNAPPROCESS */, 0);
        if (snapshot == new IntPtr(-1)) throw new Win32Exception(Marshal.GetLastWin32Error());
        try
        {
            var entry = new ProcessEntry { Size = (uint)Marshal.SizeOf<ProcessEntry>() };
            for (var ok = Process32FirstW(snapshot, ref entry); ok; ok = Process32NextW(snapshot, ref entry))
            {
                var parent = (int)entry.ParentProcessId; var id = (int)entry.ProcessId;
                if (id == 0 || id == parent) continue;
                if (!map.TryGetValue(parent, out var list)) map[parent] = list = [];
                list.Add(id);
            }
        }
        finally { CloseHandle(snapshot); }
        return map;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct ProcessEntry
    {
        public uint Size, Usage, ProcessId;
        public IntPtr DefaultHeapId;
        public uint ModuleId, Threads, ParentProcessId;
        public int BasePriority;
        public uint Flags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string ExeFile;
    }

    [DllImport("kernel32.dll", SetLastError = true), DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern IntPtr CreateToolhelp32Snapshot(uint flags, uint processId);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true), DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern bool Process32FirstW(IntPtr snapshot, ref ProcessEntry entry);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true), DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern bool Process32NextW(IntPtr snapshot, ref ProcessEntry entry);
    [DllImport("kernel32.dll", SetLastError = true), DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern bool CloseHandle(IntPtr handle);
}
