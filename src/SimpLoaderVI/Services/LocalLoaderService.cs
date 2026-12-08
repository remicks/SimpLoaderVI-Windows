// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Reflection.PortableExecutable;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

public static class LocalLoaderService
{
    public static ProcessStartInfo CreateStartInfo(LocalLoader loader, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(loader.Name))
            throw new ArgumentException("Give the loader a name.");
        var path = LocalPath(loader.FilePath);
        var extension = Path.GetExtension(path);
        var script = extension.Equals(".bat", StringComparison.OrdinalIgnoreCase) ||
                     extension.Equals(".cmd", StringComparison.OrdinalIgnoreCase);
        if (!script && !extension.Equals(".exe", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Choose a .bat, .cmd, or .exe file.");
        if (!File.Exists(path)) throw new FileNotFoundException("Loader file not found. Browse to its new location.", path);
        var directory = string.IsNullOrWhiteSpace(loader.WorkingDirectory)
            ? Path.GetDirectoryName(path)! : LocalPath(loader.WorkingDirectory);
        if (!Directory.Exists(directory)) throw new DirectoryNotFoundException("Working folder not found: " + directory);

        var start = new ProcessStartInfo
        {
            FileName = path,
            WorkingDirectory = directory,
            UseShellExecute = false,
            CreateNoWindow = !loader.ShowConsole
        };
        if (loader.LarpRuntime)
        {
            if (script || !Path.GetFileName(path).Equals("larp.exe", StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Choose the native larp.exe runtime, not a configure or launch script.");
            var game = LocalPath(loader.GameExecutable);
            if (!File.Exists(game) || !Path.GetExtension(game).Equals(".exe", StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Choose the game's .exe file.");
            if (loader.ConsoleModel is not ("series-s" or "series-x") || loader.FrameRate is < 1 or > 240) throw new ArgumentException("Choose Series S or Series X and a frame rate from 1 to 240.");
            var data = LocalPath(loader.DataDirectory); var cache = LocalPath(loader.CacheDirectory);
            ValidateRuntimeFolder(data, path); ValidateRuntimeFolder(cache, path);
            if (IsInside(data, cache) || IsInside(cache, data)) throw new ArgumentException("Data and cache folders must be separate.");
            if (loader.Arguments.Count != 0) throw new ArgumentException("Native Larp launch uses the fields below. Clear extra arguments before enabling it.");
            var runtime = InspectLarpRuntime(path, ct);
            foreach (var key in start.Environment.Keys.Where(k => k.StartsWith("LARP_", StringComparison.OrdinalIgnoreCase)).ToArray()) start.Environment.Remove(key);
            start.Environment["LARP_DATA_DIR"] = data; start.Environment["LARP_CACHE_DIR"] = cache;
            start.Environment["LARP_FRAME_RATE"] = loader.FrameRate.ToString(System.Globalization.CultureInfo.InvariantCulture);
            start.Environment["LARP_SHADER_REPLACE"] = runtime.Shaders;
            if (runtime.Dlss != null) start.Environment["LARP_DLSS_PATH"] = runtime.Dlss;
            if (runtime.Fsr != null) start.Environment["LARP_FSR_PATH"] = runtime.Fsr;
            foreach (var value in new[] { "run", game, "--execute", "--console", loader.ConsoleModel }) start.ArgumentList.Add(value);
            return start;
        }
        if (script)
        {
            // Use the system interpreter, with AutoRun and delayed expansion disabled.
            // Values enter the command through environment expansion, not concatenated paths.
            start.FileName = Path.Combine(Environment.SystemDirectory, "cmd.exe");
            start.Environment["AL_LOCAL_LOADER"] = path;
            var references = new List<string>();
            for (var i = 0; i < loader.Arguments.Count; i++)
            {
                var argument = loader.Arguments[i];
                // cmd and the batch file both parse arguments. Reject shell syntax rather than
                // pretend that Windows executable argument escaping also protects batch files.
                if (argument.IndexOfAny(['"', '%', '!', '^', '&', '|', '<', '>', '\r', '\n', '\0']) >= 0)
                    throw new ArgumentException("Batch arguments cannot contain quotes, %, !, ^, &, |, <, or >. Enter plain values, one per line; spaces are supported.");
                var key = "AL_LOCAL_ARG_" + i;
                start.Environment[key] = argument;
                references.Add("\"%" + key + "%\"");
            }
            start.Arguments = "/d /v:off /s /c \"\"%AL_LOCAL_LOADER%\"" +
                              (references.Count == 0 ? "" : " " + string.Join(" ", references)) + "\"";
        }
        else
        {
            foreach (var argument in loader.Arguments)
            {
                if (argument.Contains('\0')) throw new ArgumentException("Arguments cannot contain a null character.");
                start.ArgumentList.Add(argument);
            }
        }
        return start;
    }

    public sealed record LarpLayout(string Shaders, string? Dlss, string? Fsr);

    /// <summary>Reads only known package locations. Never runs setup scripts or changes the runtime/cache.</summary>
    public static LarpLayout InspectLarpRuntime(string executable, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var bin = Path.GetDirectoryName(LocalPath(executable))!;
        RefuseLinkedPath(executable);
        var shaders = Path.Combine(bin, "shader-replace");
        RefuseLinkedPath(shaders);
        if (!Directory.Exists(shaders)) throw new IOException("The Larp runtime is incomplete: shader-replace is missing beside larp.exe. Choose larp.exe from the full runtime package.");
        var pending = new Stack<(string Folder, int Depth)>(); pending.Push((shaders, 0));
        var count = 0; var compiled = false;
        while (pending.TryPop(out var next))
            foreach (var entry in Directory.EnumerateFileSystemEntries(next.Folder))
            {
                ct.ThrowIfCancellationRequested();
                if (++count > 20000) throw new IOException("The replacement shader folder has too many entries to check.");
                RefuseLinkedPath(entry);
                if (Directory.Exists(entry))
                {
                    if (next.Depth >= 8) throw new IOException("The replacement shader folder is nested too deeply.");
                    pending.Push((entry, next.Depth + 1));
                }
                else if (Path.GetExtension(entry).Equals(".dxil", StringComparison.OrdinalIgnoreCase) && new FileInfo(entry).Length > 0) compiled = true;
            }
        if (!compiled) throw new IOException("No compiled replacement shaders (.dxil) were found. Use the full runtime package; a lone larp.exe is not sufficient.");
        var sdl = Path.Combine(bin, "SDL3.dll"); RefuseLinkedPath(sdl);
        if (RequiresSdl3(executable) && (!File.Exists(sdl) || new FileInfo(sdl).Length == 0)) throw new IOException("The Larp runtime is incomplete: this build imports SDL3.dll, but it is missing or empty beside larp.exe.");
        string? OptionalFolder(string name)
        {
            var folder = Path.Combine(bin, name); RefuseLinkedPath(folder);
            return Directory.Exists(folder) ? folder : null;
        }
        return new(shaders, OptionalFolder("dlss"), OptionalFolder("fsr"));
    }
    /// <summary>Some Larp forks link SDL statically. Do not demand a DLL their PE does not import.</summary>
    public static bool RequiresSdl3(string executable)
    {
        try
        {
            using var stream = File.OpenRead(executable); using var pe = new PEReader(stream);
            var table = pe.PEHeaders.PEHeader?.ImportTableDirectory ?? throw new BadImageFormatException();
            if (table.RelativeVirtualAddress == 0) return false;
            var block = pe.GetSectionData(table.RelativeVirtualAddress);
            var reader = block.GetReader(0, Math.Min(block.Length, Math.Min(table.Size, 20 * 512)));
            while (reader.RemainingBytes >= 20)
            {
                var thunk = reader.ReadUInt32(); var time = reader.ReadUInt32(); var forward = reader.ReadUInt32(); var name = reader.ReadUInt32(); var address = reader.ReadUInt32();
                if ((thunk | time | forward | name | address) == 0) return false;
                var module = pe.GetSectionData(checked((int)name)); var bytes = module.GetContent(0, Math.Min(512, module.Length)).ToArray();
                var end = Array.IndexOf(bytes, (byte)0); if (end < 0) throw new BadImageFormatException();
                if (System.Text.Encoding.ASCII.GetString(bytes, 0, end).Equals("SDL3.dll", StringComparison.OrdinalIgnoreCase)) return true;
            }
            return true; // Truncated/unrecognized imports cannot waive the dependency check.
        }
        catch (Exception ex) when (ex is IOException or BadImageFormatException or ArgumentException or OverflowException) { return true; }
    }

    private static void RefuseLinkedPath(string path)
    {
        for (var current = path; !string.IsNullOrEmpty(current); current = Path.GetDirectoryName(current))
            if ((File.Exists(current) || Directory.Exists(current)) && File.GetAttributes(current).HasFlag(FileAttributes.ReparsePoint))
                throw new IOException("Linked Larp runtime files or folders are not supported.");
    }

    private static bool IsInside(string child, string parent) => child.TrimEnd('\\').Equals(parent.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase) || child.StartsWith(parent.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase);
    private static void ValidateRuntimeFolder(string directory, string runtime)
    {
        if (directory.TrimEnd('\\').Equals(Path.GetPathRoot(directory)?.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase) || IsInside(directory, Path.GetDirectoryName(runtime)!)) throw new ArgumentException("Keep Larp data/cache in dedicated folders outside the runtime installation.");
        foreach (var special in new[] { Environment.SpecialFolder.Windows, Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86, Environment.SpecialFolder.System })
        { var system = Environment.GetFolderPath(special); if (system.Length > 0 && IsInside(directory, system)) throw new ArgumentException("Runtime data cannot be stored in a system folder."); }
        foreach (var special in new[] { Environment.SpecialFolder.UserProfile, Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolder.ApplicationData, Environment.SpecialFolder.MyDocuments, Environment.SpecialFolder.Desktop })
        { var user = Environment.GetFolderPath(special); if (user.Length > 0 && IsInside(user, directory)) throw new ArgumentException("Choose a dedicated data folder, not an entire user folder."); }
        for (var current = directory; !string.IsNullOrEmpty(current); current = Path.GetDirectoryName(current))
            if ((Directory.Exists(current) || File.Exists(current)) && (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0) throw new ArgumentException("Linked runtime data folders are not supported.");
    }
    private static string LocalPath(string value)
    {
        // Do not accept network paths, device paths, or drive-relative paths. "//server/share" is a network path
        // too, so the check is made on the expanded path as well as on what was typed.
        if (string.IsNullOrWhiteSpace(value) || IsNetworkOrDevice(value) || !Path.IsPathFullyQualified(value))
            throw new ArgumentException("Choose an absolute local file or folder path.");
        var full = Path.GetFullPath(value);
        if (IsNetworkOrDevice(full) || full.Length < 3 || full[1] != ':' || !char.IsAsciiLetter(full[0]))
            throw new ArgumentException("Choose an absolute local file or folder path.");
        return full;
    }

    private static bool IsNetworkOrDevice(string path)
    {
        var p = path.TrimStart();
        return p.Length >= 2 && (p[0] == '\\' || p[0] == '/') && (p[1] == '\\' || p[1] == '/');
    }
}
