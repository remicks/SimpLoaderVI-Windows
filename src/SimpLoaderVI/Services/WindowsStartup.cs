// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using Microsoft.Win32;

namespace SimpLoaderVI.Services;

/// <summary>
/// Start with Windows: one value under HKCU\...\Run for this Windows account (no administrator rights, no scheduled
/// task). The command is this exe, quoted, with "--startup" and optionally "--tray". The registry is the only record,
/// so the switch always shows what Windows will actually do. Adapted from the user's RMPCS AppStartupPolicy.
/// </summary>
public static class WindowsStartup
{
    public const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    public const string ValueName = "SimpLoaderVI";
    public const string StartupArg = "--startup";
    public const string TrayArg = "--tray";

    /// <summary>The Run command for <paramref name="exe"/>. Refuses anything but a local, fully qualified SimpLoaderVI.exe.</summary>
    public static string Command(string exe, bool inTray)
    {
        if (string.IsNullOrWhiteSpace(exe) || !Path.IsPathFullyQualified(exe) || exe.StartsWith(@"\\", StringComparison.Ordinal)
            || exe.Any(c => c == '"' || char.IsControl(c))
            || !Path.GetFileName(exe).Equals(ProductInfo.Name + ".exe", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Only the local " + ProductInfo.Name + ".exe can start with Windows.");
        return $"\"{exe}\" {StartupArg}" + (inTray ? " " + TrayArg : "");
    }

    /// <summary>Started by Windows at sign-in.</summary>
    public static bool IsStartupLaunch(IEnumerable<string> args) => args.Contains(StartupArg, StringComparer.OrdinalIgnoreCase);

    /// <summary>Open straight into the tray: only for a Windows start that asked for it.</summary>
    public static bool StartInTray(IEnumerable<string> args)
    {
        var list = args.ToList();
        return IsStartupLaunch(list) && list.Contains(TrayArg, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>What the Run value says now: (enabled, in the tray, points at this exe).</summary>
    public static (bool Enabled, bool InTray, bool ThisExe) Read(string? exe = null)
    {
        if (Paths.IsReview) return (false, false, false);
        exe ??= Environment.ProcessPath ?? "";
        using var key = Registry.CurrentUser.OpenSubKey(RunKey);
        if (key?.GetValue(ValueName) is not string command || command.Length == 0) return (false, false, false);
        var args = command.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var thisExe = command.StartsWith("\"" + exe + "\"", StringComparison.OrdinalIgnoreCase);
        return (true, args.Contains(TrayArg, StringComparer.OrdinalIgnoreCase), thisExe);
    }

    /// <summary>Turns starting with Windows on (for this exe) or off.</summary>
    public static void Apply(bool enabled, bool inTray, string? exe = null)
    {
        if (Paths.IsReview) return;
        exe ??= Environment.ProcessPath ?? "";
        using var key = Registry.CurrentUser.CreateSubKey(RunKey, writable: true)
            ?? throw new IOException("The Windows Run key could not be opened.");
        if (enabled) key.SetValue(ValueName, Command(exe, inTray), RegistryValueKind.String);
        else if (key.GetValue(ValueName) != null) key.DeleteValue(ValueName, throwOnMissingValue: false);
    }
}
