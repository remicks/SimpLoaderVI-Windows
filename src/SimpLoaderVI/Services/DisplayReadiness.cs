// SPDX-License-Identifier: GPL-3.0-only
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace SimpLoaderVI.Services;

/// <summary>Read-only Windows display configuration; never sets display, HDR or launcher flags.</summary>
internal static class DisplayReadiness
{
    internal sealed record Display(string Id, string Name, bool? AdvancedColorSupported, bool? AdvancedColorEnabled, bool? HdrSupported = null, bool? HdrActive = null)
    { public override string ToString() => Name; }
    private const uint ActivePaths = 2;
    private const int TargetDeviceName = 2;
    private const int AdvancedColorInfo = 9;
    // Windows SDK 10.0.26100 wingdi.h: this query distinguishes HDR from WCG.
    private const int AdvancedColorInfo2 = 15;

    internal static Display[] Inspect(bool readColor)
    {
        if (!OperatingSystem.IsWindows()) return [];
        try
        {
            if (GetDisplayConfigBufferSizes(ActivePaths, out var pathCount, out var modeCount) != 0 ||
                pathCount > 64 || modeCount > 256) return [];
            var paths = new PathInfo[pathCount];
            var modes = new ModeInfo[modeCount];
            if (QueryDisplayConfig(ActivePaths, ref pathCount, paths, ref modeCount, modes, IntPtr.Zero) != 0) return [];
            var result = new List<Display>();
            foreach (var path in paths.Take((int)pathCount))
            {
                if (path.Target.Available == 0) continue;
                // Use the target's device path (hashed locally), never the recycled DISPLAY1 source index.
                var target = new TargetName { Header = new Header(TargetDeviceName, Marshal.SizeOf<TargetName>(), path.Target.Adapter, path.Target.Id) };
                if (GetTarget(ref target) != 0 || string.IsNullOrWhiteSpace(target.DevicePath)) continue;
                var id = Convert.ToHexString(SHA256.HashData(Encoding.Unicode.GetBytes(target.DevicePath.ToUpperInvariant())));
                var name = string.IsNullOrWhiteSpace(target.Friendly) ? "Monitor" : target.Friendly;
                var newer = new ColorInfo2 { Header = new Header(AdvancedColorInfo2, Marshal.SizeOf<ColorInfo2>(), path.Target.Adapter, path.Target.Id) };
                if (readColor && GetColor2(ref newer) == 0)
                {
                    result.Add(new(id, name, (newer.Flags & 1) != 0, (newer.Flags & 2) != 0,
                        (newer.Flags & (1u << 4)) != 0, newer.Mode == 2));
                    continue;
                }
                var info = new ColorInfo { Header = new Header(AdvancedColorInfo, Marshal.SizeOf<ColorInfo>(), path.Target.Adapter, path.Target.Id) };
                var success = readColor && GetColor(ref info) == 0;
                result.Add(new(id, name, success ? (info.Flags & 1) != 0 : null, success ? (info.Flags & 2) != 0 : null));
            }
            // Repeated/ambiguous target identities do not establish a safe selection.
            return result.GroupBy(d => d.Id, StringComparer.Ordinal).Where(g => g.Count() == 1)
                .Select(g => g.First()).ToArray();
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException or MarshalDirectiveException) { return []; }
    }

    internal static string DescribeColor(Display? display) => display switch
    {
        { HdrActive: true } => "Windows reports HDR active on this display. The runner’s HDR capability and output are not verified.",
        { HdrSupported: true } => "Windows reports HDR supported but not currently active. The runner’s HDR capability is not verified.",
        { HdrSupported: false } => "Windows does not report HDR support for this output.",
        _ => DescribeAdvancedColor(display)
    };

    private static string DescribeAdvancedColor(Display? display) => display?.AdvancedColorSupported switch
    {
        false => "Windows does not report Advanced Color support for this output. Runner HDR readiness is not established.",
        true when display.AdvancedColorEnabled == true => "Windows reports Advanced Color enabled. This does not prove HDR output or support in this runner.",
        true => "Windows reports Advanced Color support, but it is not enabled. Runner HDR readiness is not established.",
        _ => "Windows display capability is unknown. Runner HDR readiness is not established."
    };

    [StructLayout(LayoutKind.Sequential)] private readonly record struct Luid(uint Low, int High);
    [StructLayout(LayoutKind.Sequential)] private readonly record struct Header(int Type, int Size, Luid Adapter, uint Id);
    [StructLayout(LayoutKind.Sequential)] private struct Source { public Luid Adapter; public uint Id, Mode, Status; }
    [StructLayout(LayoutKind.Sequential)] private struct Target { public Luid Adapter; public uint Id, Mode, Technology, Rotation, Scaling, Numerator, Denominator, ScanLine, Available, Status; }
    [StructLayout(LayoutKind.Sequential)] private struct PathInfo { public Source Source; public Target Target; public uint Flags; }
    [StructLayout(LayoutKind.Explicit, Size = 64)] private struct ModeInfo { }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] private struct TargetName
    {
        public Header Header;
        public uint Flags, Technology;
        public ushort ManufacturerId, ProductId;
        public uint Connector;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string? Friendly;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string? DevicePath;
    }

    internal static (int Path, int Mode, int Target, int Color, int Color2) StructureSizes() =>
        (Marshal.SizeOf<PathInfo>(), Marshal.SizeOf<ModeInfo>(), Marshal.SizeOf<TargetName>(), Marshal.SizeOf<ColorInfo>(), Marshal.SizeOf<ColorInfo2>());
    [StructLayout(LayoutKind.Sequential)] private struct ColorInfo { public Header Header; public uint Flags, Encoding, BitsPerChannel; }

    [StructLayout(LayoutKind.Sequential)] private struct ColorInfo2 { public Header Header; public uint Flags, Encoding, BitsPerChannel, Mode; }

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern int GetDisplayConfigBufferSizes(uint flags, out uint paths, out uint modes);
    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern int QueryDisplayConfig(uint flags, ref uint pathCount, [Out] PathInfo[] paths,
        ref uint modeCount, [Out] ModeInfo[] modes, IntPtr topology);
    [DllImport("user32.dll", EntryPoint = "DisplayConfigGetDeviceInfo", ExactSpelling = true)]
    private static extern int GetTarget(ref TargetName value);
    [DllImport("user32.dll", EntryPoint = "DisplayConfigGetDeviceInfo", ExactSpelling = true)]
    private static extern int GetColor(ref ColorInfo value);
    [DllImport("user32.dll", EntryPoint = "DisplayConfigGetDeviceInfo", ExactSpelling = true)]
    private static extern int GetColor2(ref ColorInfo2 value);
}
