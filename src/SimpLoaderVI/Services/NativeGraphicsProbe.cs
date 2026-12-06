// SPDX-License-Identifier: GPL-3.0-only
using System.Runtime.InteropServices;

namespace SimpLoaderVI.Services;

/// <summary>Windows SDK ABI declarations, implemented independently. Called only by the isolated helper.</summary>
public static class NativeGraphicsProbe
{
    private static readonly Guid FactoryId = new("770AAE78-F26F-4DBA-A829-253C83D1B387");
    private static readonly Guid DeviceId = new("189819F1-1DB6-4B57-BE54-1821339B85F7");
    [DllImport("dxgi.dll", ExactSpelling = true), DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int CreateDXGIFactory1(in Guid iid, out IntPtr factory);
    [DllImport("d3d12.dll", ExactSpelling = true), DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int D3D12CreateDevice(IntPtr adapter, uint minimumFeatureLevel, in Guid iid, out IntPtr device);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int EnumAdapters(IntPtr self, uint index, out IntPtr adapter);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int GetDescription(IntPtr self, out AdapterDescription description);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int CheckFeature(IntPtr self, uint feature, IntPtr data, uint size);
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct AdapterDescription
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description;
        public uint VendorId, DeviceId, SubsystemId, Revision;
        public UIntPtr DedicatedVideoMemory, DedicatedSystemMemory, SharedSystemMemory;
        public uint LuidLow; public int LuidHigh; public uint Flags;
    }
    private static T Method<T>(IntPtr instance, int slot) where T : Delegate =>
        Marshal.GetDelegateForFunctionPointer<T>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(instance), slot * IntPtr.Size));

    public static GraphicsProbeResult Inspect()
    {
        if (!OperatingSystem.IsWindows()) return GraphicsCapabilities.Unknown("Windows graphics queries are unavailable.");
        var factory = IntPtr.Zero;
        try
        {
            var hr = CreateDXGIFactory1(FactoryId, out factory);
            if (hr < 0 || factory == IntPtr.Zero) return GraphicsCapabilities.Unknown($"DXGI enumeration unavailable (0x{hr:X8}).");
            var adapters = new List<GraphicsAdapterInfo>();
            var enumerate = Method<EnumAdapters>(factory, 12); // IDXGIFactory1::EnumAdapters1
            var note = "Uses the Windows system D3D12 runtime. A runner's bundled Agility SDK can expose different capabilities. Software adapters are excluded.";
            for (uint index = 0; index < GraphicsCapabilities.MaxAdapters; index++)
            {
                IntPtr adapter = IntPtr.Zero;
                try
                {
                    hr = enumerate(factory, index, out adapter);
                    if (hr == unchecked((int)0x887A0002)) break; // DXGI_ERROR_NOT_FOUND
                    if (hr < 0 || adapter == IntPtr.Zero) { note += $" Enumeration stopped (0x{hr:X8})."; break; }
                    hr = Method<GetDescription>(adapter, 10)(adapter, out var description); // IDXGIAdapter1::GetDesc1
                    if (hr < 0) { note += $" Adapter {index} could not be described (0x{hr:X8})."; continue; }
                    if ((description.Flags & 2) != 0) continue; // DXGI_ADAPTER_FLAG_SOFTWARE
                    adapters.Add(InspectAdapter(adapter, (int)index, description));
                    if (index == GraphicsCapabilities.MaxAdapters - 1) note += " Adapter enumeration limit reached.";
                }
                finally { if (adapter != IntPtr.Zero) Marshal.Release(adapter); }
            }
            if (adapters.Count == 0) note += " No hardware adapter could be queried. A remote session or unavailable driver may affect detection.";
            return new(adapters, note);
        }
        catch (Exception ex) when (ex is COMException or DllNotFoundException or EntryPointNotFoundException or MarshalDirectiveException)
        { return GraphicsCapabilities.Unknown("Windows graphics queries could not complete. Check the installed graphics driver."); }
        finally { if (factory != IntPtr.Zero) Marshal.Release(factory); }
    }

    private static GraphicsAdapterInfo InspectAdapter(IntPtr adapter, int index, AdapterDescription description)
    {
        IntPtr device = IntPtr.Zero;
        try
        {
            var hr = D3D12CreateDevice(adapter, 0xB000, DeviceId, out device); // D3D_FEATURE_LEVEL_11_0
            if (hr < 0 || device == IntPtr.Zero)
                return new(index, description.Description.Trim(), description.VendorId, description.DedicatedVideoMemory.ToUInt64(),
                    hr == unchecked((int)0x887A0004) ? false : null, null, null, null, $"D3D12 device unavailable (0x{hr:X8}).");
            var check = Method<CheckFeature>(device, 13); // ID3D12Device::CheckFeatureSupport
            int? shader = null;
            // Unknown shader enums return E_INVALIDARG on older runtimes. Fall back without mistaking that for unsupported hardware.
            for (var candidate = 0x6A; candidate >= 0x60; candidate--)
            {
                var result = Query(check, device, 7, 4, candidate);
                if (result == null) continue;
                shader = result[0]; break;
            }
            var mesh = Query(check, device, 32, 8); // OPTIONS7: mesh tier, sampler feedback tier
            var upload = Query(check, device, 45, 8); // OPTIONS16: dynamic depth bias, GPU upload heaps
            return new(index, description.Description.Trim(), description.VendorId, description.DedicatedVideoMemory.ToUInt64(),
                true, shader, mesh == null ? null : mesh[0] != 0, upload == null ? null : upload[1] != 0,
                "Queried the system runtime; unsupported query versions are reported as Unknown. Dedicated VRAM is adapter capacity, not free memory.");
        }
        finally { if (device != IntPtr.Zero) Marshal.Release(device); }
    }
    private static int[]? Query(CheckFeature check, IntPtr device, uint feature, int size, int initial = 0)
    {
        var data = Marshal.AllocHGlobal(size);
        try
        {
            for (var offset = 0; offset < size; offset += 4) Marshal.WriteInt32(data, offset, 0);
            Marshal.WriteInt32(data, initial);
            if (check(device, feature, data, (uint)size) < 0) return null;
            return Enumerable.Range(0, size / 4).Select(i => Marshal.ReadInt32(data, i * 4)).ToArray();
        }
        finally { Marshal.FreeHGlobal(data); }
    }
}
