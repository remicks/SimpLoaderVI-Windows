// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

/// <summary>Read-only, bounded native diagnostics. No process discovery, repair, recursive search or uploads.</summary>
public static class NativeRunDiagnostics
{
    public sealed record Target(string Home, string Data, string? Game);
    private const int MaxLogBytes = 128 * 1024;
    private static bool Local(string path) => Path.IsPathFullyQualified(path) && path.Length >= 3 && char.IsAsciiLetter(path[0]) && path[1] == ':' && path[2] is '\\' or '/';
    public static Target? Resolve(LocalLoader loader)
    {
        if (!Local(loader.FilePath)) return null;
        var file = SafeStorage.Normalize(loader.FilePath);
        if (SafeStorage.HasReparsePoint(file)) throw new IOException("Native diagnostics refuse linked runtime paths.");
        var folder = Path.GetDirectoryName(file)!;
        if (loader.LarpRuntime && Path.GetFileName(file).Equals("larp.exe", StringComparison.OrdinalIgnoreCase))
        {
            if (!Local(loader.DataDirectory) || !Local(loader.GameExecutable)) return null;
            return new(Path.GetFileName(folder).Equals("bin", StringComparison.OrdinalIgnoreCase) ? Path.GetDirectoryName(folder)! : folder,
                SafeStorage.Normalize(loader.DataDirectory), loader.GameExecutable);
        }
        // Only documented package launch names/layouts; configure.cmd and arbitrary local programs are excluded.
        if (Path.GetExtension(file).ToLowerInvariant() is not (".cmd" or ".bat") ||
            Path.GetFileNameWithoutExtension(file).ToLowerInvariant() is not ("series-s" or "series-x" or "launcher")) return null;
        var runtime = Path.Combine(folder, "bin", "larp.exe");
        if (!File.Exists(runtime)) runtime = Path.Combine(folder, "larp.exe");
        if (!File.Exists(runtime) || SafeStorage.HasReparsePoint(runtime)) return null;
        string? game = null;
        var location = Path.Combine(folder, "game-dir.txt");
        if (!Path.GetFileNameWithoutExtension(file).Equals("launcher", StringComparison.OrdinalIgnoreCase) && File.Exists(location))
        {
            if (SafeStorage.HasReparsePoint(location) || new FileInfo(location).Length > 32768) throw new IOException("The package's saved game location cannot be inspected safely.");
            var path = File.ReadAllText(location).Trim().Trim('"');
            if (Local(path)) game = Path.Combine(path, "game_scarlett_master.exe");
        }
        return new(folder, Path.Combine(folder, "data"), game);
    }
    public static ReadinessItem InspectGame(Target target)
    {
        if (string.IsNullOrWhiteSpace(target.Game)) return new("Native game content", "Unknown", "The package launcher chooses the game. Configure it first; no second game path is required here.");
        if (!Path.GetFileName(target.Game).Equals("game_scarlett_master.exe", StringComparison.OrdinalIgnoreCase))
            return new("Native game content", "Unknown", "This executable does not identify the documented game layout. No content assumptions were made.");
        if (!Local(target.Game)) throw new IOException("Choose a local game path before inspecting native content.");
        var game = SafeStorage.Normalize(target.Game);
        var home = Path.GetDirectoryName(game)!;
        foreach (var path in new[] { game, Path.Combine(home, "appdata0.rpf"), Path.Combine(home, "data", "ttdb", "graphics", "ttdb_graphics.ttpf") })
            if (SafeStorage.HasReparsePoint(path)) throw new IOException("Linked game content cannot be checked safely.");
        if (!File.Exists(game)) return new("Native game content", "Missing", "The configured game executable is missing. Check this package's saved game folder.");
        if (!File.Exists(Path.Combine(home, "appdata0.rpf"))) return new("Native game content", "Missing", "appdata0.rpf is missing beside the game executable. Check for an incomplete copy or a renamed package, such as appdata0 (1).rpf. Restore it from your own complete game copy.");
        if (Directory.Exists(Path.Combine(home, "data", "ttdb")) && !File.Exists(Path.Combine(home, "data", "ttdb", "graphics", "ttdb_graphics.ttpf")))
            return new("Native game content", "Missing", "data/ttdb exists but graphics/ttdb_graphics.ttpf is missing. Check your own complete game copy; runtime reinstall does not supply game content.");
        return new("Native game content", "Ready", "The documented package/texture paths are present. This does not verify game-file contents or compatibility.");
    }
    public static void ValidateGame(Target target)
    {
        var result = InspectGame(target);
        if (result.Status == "Missing") throw new InvalidDataException(result.Detail);
    }
    public static Session Capture(Target target) => new(target);

    public sealed class Session
    {
        private sealed record Stamp(string Path, bool Existed, long Bytes, DateTime Created, byte[] Prefix, byte[] Tail, bool Available);
        private readonly List<Stamp> _files = [];
        internal Session(Target target)
        {
            foreach (var path in new[] { Path.Combine(target.Home, "logs", "play.log"), Path.Combine(target.Data, "7952987A", "crashes.log") }.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                try
                {
                    RefuseLinks(path);
                    if (!File.Exists(path)) { _files.Add(new(path, false, 0, default, [], [], true)); continue; }
                    using var stream = Open(path);
                    var length = stream.Length; var prefix = Sample(stream, 0, (int)Math.Min(128, length));
                    var tail = Sample(stream, Math.Max(0, length - 128), (int)Math.Min(128, length));
                    _files.Add(new(path, true, length, File.GetCreationTimeUtc(path), prefix, tail, true));
                }
                catch (Exception ex) when (Expected(ex)) { _files.Add(new(path, false, 0, default, [], [], false)); }
            }
        }
        public string Finish(CancellationToken ct = default)
        {
            var findings = new HashSet<string>(StringComparer.Ordinal); var incomplete = false; var dumps = false;
            foreach (var before in _files)
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    if (!before.Available) { incomplete = true; continue; }
                    RefuseLinks(before.Path);
                    if (!File.Exists(before.Path)) { if (before.Existed) incomplete = true; continue; }
                    using var stream = Open(before.Path); var length = stream.Length;
                    if (before.Existed && (File.GetCreationTimeUtc(before.Path) != before.Created || length < before.Bytes ||
                        !Sample(stream, 0, before.Prefix.Length).SequenceEqual(before.Prefix) ||
                        !Sample(stream, Math.Max(0, before.Bytes - before.Tail.Length), before.Tail.Length).SequenceEqual(before.Tail)))
                    { incomplete = true; continue; } // Replaced/truncated logs cannot establish session-only evidence.
                    var offset = before.Existed ? before.Bytes : 0;
                    if (length == offset) continue;
                    var start = Math.Max(offset, length - MaxLogBytes);
                    var header = Sample(stream, 0, (int)Math.Min(3, length));
                    var encoding = header.Length >= 2 && header[0] == 255 && header[1] == 254 ? Encoding.Unicode
                        : header.Length >= 2 && header[0] == 254 && header[1] == 255 ? Encoding.BigEndianUnicode : Encoding.UTF8;
                    if (encoding != Encoding.UTF8 && start % 2 != 0) start++;
                    var newlineBytes = encoding.GetBytes("\n");
                    var skipPartial = start > offset || before.Tail.Length > 0 && !before.Tail.AsSpan().EndsWith(newlineBytes);
                    var bytes = Sample(stream, start, (int)Math.Min(MaxLogBytes, length - start));
                    var text = encoding.GetString(bytes);
                    if (skipPartial) { var newline = text.IndexOf('\n'); text = newline < 0 ? "" : text[(newline + 1)..]; }
                    if (start > offset) incomplete = true;
                    var lines = text.Split('\n'); if (lines.Length > 2000) incomplete = true;
                    foreach (var line in lines.Take(2000))
                    {
                        ct.ThrowIfCancellationRequested();
                        if (line.Length <= 8192)
                        {
                            if (Regex.IsMatch(line, @"(?:thread\s+dump|stack\s+(?:trace|dump)|^\s*(?:frame\b|#\d+))", RegexOptions.IgnoreCase)) dumps = true;
                            Classify(line, findings);
                        }
                        else incomplete = true;
                    }
                }
                catch (Exception ex) when (Expected(ex)) { incomplete = true; }
            }
            var detail = findings.Count == 0 ? "No new recognized native failure evidence was found. This does not confirm that a detached game started or remained running."
                : "New native log evidence: " + string.Join(" ", findings.OrderByDescending(x => x.Contains("relay wait timeout") || x.Contains("device reset")).Take(4)) + " These are advisory clues, not a confirmed root cause.";
            if (dumps) detail += " A thread or stack dump shows where execution was sampled, not what caused the failure.";
            if (incomplete) detail += " Some log evidence was unavailable, replaced, shortened or beyond the inspection limit; it was not treated as a complete session.";
            return detail;
        }
    }
    private static FileStream Open(string path) => new(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
    private static void RefuseLinks(string path) { if (!Local(path) || SafeStorage.HasReparsePoint(path)) throw new IOException("Linked native logs are not inspected."); }
    private static bool Expected(Exception ex) => ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException or System.Security.SecurityException;
    private static byte[] Sample(FileStream stream, long offset, int count)
    {
        stream.Position = offset; var bytes = new byte[count]; stream.ReadExactly(bytes); return bytes;
    }
    private static void Classify(string line, HashSet<string> found)
    {
        bool Has(string value) => line.Contains(value, StringComparison.OrdinalIgnoreCase);
        if (Has("E_OUTOFMEMORY") || Has("out of memory") || Has("not enough memory resources")) found.Add("The runtime reported memory pressure; review RAM/page-file and GPU memory use before changing settings.");
        if (Has("amdxc64.dll") && (Has("unhandled exception") || Has("faulting module")))
            found.Add("The log names AMD's shader compiler in a failure. Check the AMD driver and this runner's AMD release requirements; no driver or cache changes were made.");
        if (Has("WaterTarget: no host copy")) found.Add("The runtime could not keep its water render target. Review the selected graphics adapter and memory budget.");
        if (Has("host device: unsupported GPU")) found.Add("The runtime reported an unsupported GPU. Review its documented graphics requirements; bypass switches are not applied.");
        if (Has("host GPU failure: card wait for the relay exceeded LARP_CARD_WAIT_BOUND_S"))
            found.Add("The runner reported a host GPU relay wait timeout. This is not evidence of a graphics-device reset.");
        if (Has("DXGI_ERROR_DEVICE_RESET") || Regex.IsMatch(line, @"\b0x887A0007\b", RegexOptions.IgnoreCase))
            found.Add("The log reports a DXGI graphics-device reset (0x887A0007). This does not identify why the device reset.");
        if (Has("DXGI_ERROR_DEVICE_REMOVED") || Has("DXGI_ERROR_DEVICE_HUNG")) found.Add("The log reports a lost or hung graphics device. Review the preceding runtime/driver evidence.");
        // These offsets are documented for this specific title image, not arbitrary DLLs/builds.
        var match = Regex.Match(line, @"larp-image-b99f876b74d4a77f\.dll\+0x0*([0-9a-f]{1,16})\b", RegexOptions.IgnoreCase);
        if (!match.Success || !Has("unhandled exception")) return;
        var advice = match.Groups[1].Value.ToLowerInvariant() switch
        {
            "3e42541" => "The documented title crash points to missing texture-database data. Check ttdb_graphics.ttpf in your own game copy.",
            "247af2d" => "The documented title crash points to an unsupported output size. Review resolution and runner-version compatibility.",
            "2219650" => "The documented title crash points to Series S with an unsupported native-size upscaler setting. Review console/upscaler options.",
            "2237178" or "2237320" => "The documented title crash points to game packages that could not be opened. Check appdata0.rpf and the configured game folder.",
            "1ce6e13" or "29defb1" => "The documented title crash points to damaged game-package data. Verify your own complete game copy.",
            "4dcbc9d" => "The documented title crash points to audio initialization. Review the active playback device and runner release notes.",
            "2215c35" or "23cf683" => "The documented title crash points to the watchdog timeout. First-run shader work or slow storage may be involved; compiled cache files were left intact.",
            _ => null
        };
        if (advice != null) found.Add(advice);
    }
}
