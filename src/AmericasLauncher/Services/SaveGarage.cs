// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Save Garage (github.com/NotHGM/save-garage, GPL-3.0), the GTA VI save editor, as an optional tool run beside this app.
/// Nothing of it is copied into this app: its official Windows package is downloaded into
/// %LOCALAPPDATA%\SimpLoaderVI\tools\SaveGarage, checked against its Ed25519-signed SHA256SUMS.txt, and started as a
/// separate program in its desktop mode (a random port and session token, ended when this app ends). Saves go to it
/// as a zip of a runner's title folder and come back as its "title-folder backup" export. Its support for PC builds is
/// experimental: it says so itself.
/// </summary>
public static partial class SaveGarage
{
    public const string Repository = "NotHGM/save-garage";
    public const string ProjectPage = "https://github.com/" + Repository;
    public const string LatestReleaseApi = "https://api.github.com/repos/" + Repository + "/releases/latest";
    public const string ReleaseDownloadPrefix = "https://github.com/" + Repository + "/releases/download/";
    public const string SumsName = "SHA256SUMS.txt";
    public const string SignatureName = "SHA256SUMS.txt.sig";
    public const string PackageFolder = "SaveGarage";

    /// <summary>
    /// The public half of Save Garage's release key (raw Ed25519, 32 bytes), as its README and engine/updater.py publish
    /// it; fingerprint SHA256:869f51ec785be3965a30092c9f9efab9a553096f3d6e95ed585ab691ab325e0a.
    /// </summary>
    public static readonly byte[] ReleaseKey = Convert.FromHexString("6f0bfbc6f95630242a67f5559cdc2254de0cc75f52b385075b21d56e9e8b3f51");

    public const long MaxPackageBytes = 100L * 1024 * 1024;      // Save Garage's own updater uses the same limits
    public const long MaxUnpackedBytes = 400L * 1024 * 1024;
    public const int MaxPackageEntries = 20000;
    public const long MaxUploadBytes = 64L * 1024 * 1024;        // its /api/platform/inspect limit
    public const long MaxExportBytes = 256L * 1024 * 1024;

    public static string ToolsFolder => Path.Combine(Paths.Root, "tools");
    public static string Folder => Path.Combine(ToolsFolder, PackageFolder);

    /// <summary>The Windows package's file name for a version.</summary>
    public static string PackageName(string version) => $"SaveGarage-{version}-windows-x64.zip";

    [GeneratedRegex(@"^\d{1,4}\.\d{1,4}\.\d{1,4}$")]
    private static partial Regex VersionRegex();

    public static bool IsVersion(string? v) => v != null && VersionRegex().IsMatch(v);

    /// <summary>"v1.50.0" or "1.50.0" as "1.50.0"; null when it is not a plain version.</summary>
    public static string? VersionFromTag(string tag)
    {
        var v = tag.StartsWith('v') ? tag[1..] : tag;
        return IsVersion(v) ? v : null;
    }

    public static Version? ParseVersion(string? v) => IsVersion(v) ? Version.Parse(v!) : null;

    // ---------------------------------------------------------------- the signed release list

    /// <summary>
    /// Checks SHA256SUMS.txt against its signature by <see cref="ReleaseKey"/> and returns file name to SHA-256 (lower-case
    /// hex). Like Save Garage's own updater it also requires every listed name to carry <paramref name="version"/>, so a
    /// signed list of an older release cannot be passed off as a newer one. Throws when anything is off.
    /// </summary>
    public static Dictionary<string, string> VerifiedSums(byte[] sums, byte[] signature, string version, byte[]? key = null)
    {
        if (!IsVersion(version)) throw new InvalidDataException("Not a release version: " + version);
        if (signature.Length != 64 || !Ed25519.Verify(key ?? ReleaseKey, sums, signature))
            throw new InvalidDataException("The release list's signature does not match Save Garage's release key.");
        var list = new Dictionary<string, string>(StringComparer.Ordinal);
        string text;
        try { text = new UTF8Encoding(false, true).GetString(sums); }
        catch (DecoderFallbackException) { throw new InvalidDataException("The release list is not text."); }
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            if (line.Length == 0) continue;
            var m = Regex.Match(line, @"^([0-9a-fA-F]{64}) [ *]([A-Za-z0-9._-]{1,120})$");
            if (!m.Success) throw new InvalidDataException("The release list has a line it does not expect.");
            var name = m.Groups[2].Value;
            if (!name.Contains(version, StringComparison.Ordinal)) throw new InvalidDataException("The release list names a file of another version: " + name);
            if (!list.TryAdd(name, m.Groups[1].Value.ToLowerInvariant())) throw new InvalidDataException("The release list names a file twice: " + name);
        }
        if (list.Count == 0) throw new InvalidDataException("The release list is empty.");
        return list;
    }

    // ---------------------------------------------------------------- the installed copy

    public static string PythonExe(string folder) => Path.Combine(folder, "app", "python", "python.exe");
    public static string MainScript(string folder) => Path.Combine(folder, "app", "engine", "main.py");
    private static string BuildJson(string folder) => Path.Combine(folder, "app", "build.json");

    /// <summary>The version of the copy in <paramref name="folder"/> (its app\build.json), or null when there is none or it is incomplete.</summary>
    public static string? InstalledVersion(string folder)
    {
        try
        {
            if (!File.Exists(PythonExe(folder)) || !File.Exists(MainScript(folder))) return null;
            var info = new FileInfo(BuildJson(folder));
            if (!info.Exists || info.Length > 64 * 1024) return null;
            using var doc = JsonDocument.Parse(File.ReadAllText(info.FullName));
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return null;
            if (!doc.RootElement.TryGetProperty("flavour", out var f) || f.ValueKind != JsonValueKind.String || f.GetString() != "windows") return null;
            if (!doc.RootElement.TryGetProperty("version", out var v) || v.ValueKind != JsonValueKind.String) return null;
            return IsVersion(v.GetString()) ? v.GetString() : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { return null; }
    }

    /// <summary>
    /// Unpacks the Windows package into a new folder beside <paramref name="folder"/> and returns it; the caller swaps it in
    /// with <see cref="SafeStorage.SwapDirectory"/>. Only the package's own SaveGarage\ folder is taken. Links, absolute
    /// or escaping names, device names and oversized archives are refused, and the result must be the expected version
    /// with its Python and engine in place.
    /// </summary>
    public static string StagePackage(string zipPath, string folder, string version)
    {
        var parent = Path.GetDirectoryName(SafeStorage.Normalize(folder))!;
        Directory.CreateDirectory(parent);
        var staging = SafeStorage.Normalize(folder) + ".new-" + Guid.NewGuid().ToString("N")[..8];
        Directory.CreateDirectory(staging);
        try
        {
            var root = staging + Path.DirectorySeparatorChar;
            using var zip = ZipFile.OpenRead(zipPath);
            if (zip.Entries.Count > MaxPackageEntries) throw new InvalidDataException("The package has too many files.");
            long total = 0;
            const string prefix = PackageFolder + "/";
            foreach (var entry in zip.Entries)
            {
                var name = entry.FullName.Replace('\\', '/');
                if (!name.StartsWith(prefix, StringComparison.Ordinal)) throw new InvalidDataException("The package has a file outside its SaveGarage folder: " + entry.FullName);
                var relative = name[prefix.Length..];
                if (relative.Length == 0) continue;
                if (relative.Split('/').Any(p => p is "." or ".." || p.Contains(':') || IsDeviceName(p)) || relative.StartsWith('/'))
                    throw new InvalidDataException("Unsafe name in the package: " + entry.FullName);
                // Unix links are kept in the upper bits of the external attributes (S_IFLNK); a zip from Windows has none.
                if (((entry.ExternalAttributes >> 16) & 0xF000) == 0xA000) throw new InvalidDataException("The package holds a link: " + entry.FullName);
                var target = Path.GetFullPath(Path.Combine(staging, relative.Replace('/', Path.DirectorySeparatorChar)));
                if (!target.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Unsafe name in the package: " + entry.FullName);
                if (name.EndsWith('/'))
                {
                    Directory.CreateDirectory(target);
                    continue;
                }
                total += entry.Length;
                if (total > MaxUnpackedBytes) throw new InvalidDataException("The package is too large once unpacked.");
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                entry.ExtractToFile(target, overwrite: false);
                if (new FileInfo(target).Length != entry.Length) throw new InvalidDataException("A file did not unpack completely: " + entry.FullName);
            }
            var found = InstalledVersion(staging);
            if (found == null) throw new InvalidDataException("The package is not Save Garage for Windows (its Python, engine or build.json is missing).");
            if (found != version) throw new InvalidDataException($"The package says it is version {found}, not {version}.");
            return staging;
        }
        catch
        {
            try { SafeStorage.DeleteTreeNoFollow(staging); } catch { /* our own new folder: best effort */ }
            throw;
        }
    }

    private static bool IsDeviceName(string part)
    {
        var stem = part.Split('.')[0].TrimEnd(' ');
        return Regex.IsMatch(stem, @"^(CON|PRN|AUX|NUL|COM[0-9]|LPT[0-9])$", RegexOptions.IgnoreCase);
    }

    // ---------------------------------------------------------------- starting it

    /// <summary>A session token: 48 of A-Z a-z 0-9 - _ (Save Garage takes 32 to 128).</summary>
    public static string NewToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(36)).Replace('+', '-').Replace('/', '_');

    /// <summary>A port on 127.0.0.1 that is free now.</summary>
    public static int FreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        try { return ((IPEndPoint)listener.LocalEndpoint).Port; }
        finally { listener.Stop(); }
    }

    /// <summary>
    /// How Save Garage is started: its own Python with its engine, arguments as data, in desktop mode on 127.0.0.1 only,
    /// with no browser of its own, a session token, and its standard input as a lifeline (it ends when this app does).
    /// </summary>
    public static ProcessStartInfo StartInfo(string folder, int port, string token)
    {
        var info = new ProcessStartInfo(PythonExe(folder))
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = Path.Combine(folder, "app"),
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        info.ArgumentList.Add(MainScript(folder));
        info.ArgumentList.Add("--no-browser");
        // Settings that would open it to other computers or other Pythons are not passed on from this app's environment.
        foreach (var name in new[] { "SAVEGARAGE_HOST", "SAVEGARAGE_ALLOW", "SAVEGARAGE_SHELL", "SAVEGARAGE_DEV_WORKER_KEY", "PYTHONHOME", "PYTHONPATH", "PYTHONSTARTUP" })
            info.Environment.Remove(name);
        info.Environment["SAVEGARAGE_DESKTOP"] = "1";
        info.Environment["SAVEGARAGE_NO_BROWSER"] = "1";
        info.Environment["SAVEGARAGE_PORT"] = port.ToString(System.Globalization.CultureInfo.InvariantCulture);
        info.Environment["SAVEGARAGE_TOKEN"] = token;
        info.Environment["SAVEGARAGE_LIFELINE"] = "stdin";
        info.Environment["PYTHONIOENCODING"] = "utf-8";
        return info;
    }

    // ---------------------------------------------------------------- saves to and from it

    /// <summary>
    /// Zips a runner's saves the way Save Garage takes a title-folder backup: <paramref name="titleId"/>/saves/… and, when
    /// there is one, <paramref name="titleId"/>/storage/…. Links are skipped. Throws when there are no save files or the
    /// zip would pass <paramref name="maxBytes"/>.
    /// </summary>
    public static void BuildUploadZip(string titleId, string saves, string? storage, string zipPath, long maxBytes = MaxUploadBytes)
    {
        if (!Regex.IsMatch(titleId, @"^[A-Za-z0-9_-]{1,32}$")) throw new InvalidDataException("Unexpected title folder name: " + titleId);
        if (SafeStorage.HasReparsePoint(saves)) throw new InvalidOperationException("Refusing to read a linked folder: " + saves);
        var files = 0;
        try
        {
            using (var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
            {
                files += AddTree(zip, saves, titleId + "/saves/");
                if (files == 0) throw new InvalidDataException("There are no save files to open.");
                if (storage != null && Directory.Exists(storage) && !SafeStorage.HasReparsePoint(storage)) AddTree(zip, storage, titleId + "/storage/");
            }
            if (new FileInfo(zipPath).Length > maxBytes) throw new InvalidDataException("These saves are too large for Save Garage to open.");
        }
        catch
        {
            try { File.Delete(zipPath); } catch { /* our own temporary file */ }
            throw;
        }
    }

    private static int AddTree(ZipArchive zip, string folder, string prefix)
    {
        if (!Directory.Exists(folder)) return 0;
        var root = SafeStorage.Normalize(folder);
        var n = 0;
        foreach (var file in Directory.EnumerateFiles(root, "*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint }))
        {
            var name = prefix + Path.GetRelativePath(root, file).Replace('\\', '/');
            zip.CreateEntryFromFile(file, name, CompressionLevel.Fastest);
            n++;
        }
        return n;
    }

    /// <summary>
    /// Takes the saves/ folder out of a Save Garage export (a title-folder backup: TITLE/saves/… beside storage/ and the
    /// settings) into a zip whose root is saves/, which <see cref="SafeStorage.StageSavesFromZip"/> then installs with its
    /// own checks. At most one folder may wrap saves/. With <paramref name="mergeOnto"/> (for an export of one slot's
    /// folder only) every file of that saves folder is kept too, and the export's files go over it. Throws when there is
    /// no saves/ folder.
    /// </summary>
    public static void SavesFromExport(string exportZip, string outZip, string? mergeOnto = null)
    {
        using var source = ZipFile.OpenRead(exportZip);
        if (source.Entries.Count > MaxPackageEntries) throw new InvalidDataException("The edited save has too many files.");
        string? wrapper = null;
        foreach (var entry in source.Entries)
        {
            var parts = entry.FullName.Replace('\\', '/').Split('/');
            if (parts.Length >= 3 && parts[1] == "saves" && parts[0].Length > 0) { wrapper = parts[0] + "/saves/"; break; }
            if (parts.Length >= 2 && parts[0] == "saves") { wrapper = "saves/"; break; }
        }
        if (wrapper == null) throw new InvalidDataException("The edited save has no saves folder, so nothing was installed.");
        long total = 0;
        var files = 0;
        try
        {
            using var target = ZipFile.Open(outZip, ZipArchiveMode.Create);
            if (mergeOnto != null)
            {
                if (SafeStorage.HasReparsePoint(mergeOnto)) throw new InvalidOperationException("Refusing to read a linked folder: " + mergeOnto);
                var exported = new HashSet<string>(source.Entries.Select(e => e.FullName.Replace('\\', '/'))
                    .Where(n => n.StartsWith(wrapper, StringComparison.Ordinal)).Select(n => n[wrapper.Length..]), StringComparer.OrdinalIgnoreCase);
                var root = SafeStorage.Normalize(mergeOnto);
                if (Directory.Exists(root))
                    foreach (var file in Directory.EnumerateFiles(root, "*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint }))
                    {
                        var relative = Path.GetRelativePath(root, file).Replace('\\', '/');
                        if (exported.Contains(relative)) continue;
                        total += new FileInfo(file).Length;
                        if (total > MaxExportBytes) throw new InvalidDataException("The edited save is too large.");
                        target.CreateEntryFromFile(file, "saves/" + relative, CompressionLevel.Fastest);
                    }
            }
            foreach (var entry in source.Entries)
            {
                var name = entry.FullName.Replace('\\', '/');
                if (!name.StartsWith(wrapper, StringComparison.Ordinal) || name.EndsWith('/')) continue;
                total += entry.Length;
                if (total > MaxExportBytes) throw new InvalidDataException("The edited save is too large.");
                var copy = target.CreateEntry("saves/" + name[wrapper.Length..], CompressionLevel.Fastest);
                copy.LastWriteTime = entry.LastWriteTime;
                using var from = entry.Open();
                using var to = copy.Open();
                from.CopyTo(to);
                files++;
            }
            if (files == 0) throw new InvalidDataException("The edited save's saves folder is empty, so nothing was installed.");
        }
        catch
        {
            try { File.Delete(outZip); } catch { /* our own temporary file */ }
            throw;
        }
    }

    /// <summary>A short summary of every file in a saves folder (names, sizes, write times), to tell whether it changed.</summary>
    public static string Fingerprint(string folder)
    {
        if (!Directory.Exists(folder)) return "";
        var root = SafeStorage.Normalize(folder);
        var sb = new StringBuilder();
        foreach (var file in Directory.EnumerateFiles(root, "*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint })
                     .Order(StringComparer.OrdinalIgnoreCase))
        {
            var info = new FileInfo(file);
            sb.Append(Path.GetRelativePath(root, file)).Append('|').Append(info.Length).Append('|').Append(info.LastWriteTimeUtc.Ticks).Append('\n');
        }
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString())));
    }

    /// <summary>A new ReVIctory profile name for an edited save: "Save Garage", then "Save Garage 2" and on, one not used yet.</summary>
    public static string NewProfileName(string titleFolder)
    {
        var used = SaveLibrary.Profiles(titleFolder);
        for (var n = 1; n < 1000; n++)
        {
            var name = n == 1 ? "Save Garage" : "Save Garage " + n;
            if (!used.Contains(name, StringComparer.OrdinalIgnoreCase) && !Directory.Exists(SaveLibrary.ProfileSaves(titleFolder, name))) return name;
        }
        throw new InvalidOperationException("Too many Save Garage profiles. Remove some in ReVIctory first.");
    }

    // ---------------------------------------------------------------- its answers

    /// <summary>One story save Save Garage found in an upload.</summary>
    public sealed record FoundSave(int Id, string Slot, string Title, double? Percent, bool Autosave, bool Supported, string? Why);

    /// <summary>What /api/platform/inspect answered: the upload's id, where it may come from and its saves.</summary>
    public sealed record Inspection(string Id, string Platform, List<string> Platforms, bool Supported, string? Why, List<FoundSave> Saves);

    public static Inspection ParseInspection(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var r = doc.RootElement;
        if (r.ValueKind != JsonValueKind.Object) throw new InvalidDataException("Save Garage gave an answer it should not.");
        var id = Str(r, "id");
        if (!Regex.IsMatch(id, "^[0-9a-f]{24}$")) throw new InvalidDataException("Save Garage gave an upload id it should not.");
        var platforms = r.TryGetProperty("platforms", out var ps) && ps.ValueKind == JsonValueKind.Array
            ? ps.EnumerateArray().Where(p => p.ValueKind == JsonValueKind.String).Select(p => p.GetString()!).ToList() : new List<string>();
        var saves = new List<FoundSave>();
        if (r.TryGetProperty("saves", out var arr) && arr.ValueKind == JsonValueKind.Array)
            foreach (var s in arr.EnumerateArray())
            {
                if (s.ValueKind != JsonValueKind.Object || !s.TryGetProperty("id", out var sid) || sid.ValueKind != JsonValueKind.Number || !sid.TryGetInt32(out var n)) continue;
                double? percent = s.TryGetProperty("percent", out var p) && p.ValueKind == JsonValueKind.Number ? p.GetDouble() : null;
                saves.Add(new FoundSave(n, Str(s, "slot"), Str(s, "title"), percent, Bool(s, "autosave"), Bool(s, "supported"), NullableStr(s, "why")));
            }
        return new Inspection(id, Str(r, "platform"), platforms, Bool(r, "supported"), NullableStr(r, "why"), saves);
    }

    /// <summary>The platform to tell Save Garage a runner's save comes from: VIctory when it may be one (all these runners keep its format).</summary>
    public static string PlatformFor(Inspection inspection) =>
        inspection.Platforms.Contains("victory") ? "victory" : inspection.Platform.Length > 0 ? inspection.Platform : "victory";

    /// <summary>The error code of a refusal ({"error": "busy", …}), or "".</summary>
    public static string ErrorCode(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            return doc.RootElement.ValueKind == JsonValueKind.Object ? Str(doc.RootElement, "error") : "";
        }
        catch (JsonException) { return ""; }
    }

    /// <summary>The error code and detail of a refusal ({"error": …, "detail": …}), or the text itself.</summary>
    public static string ErrorText(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.ValueKind == JsonValueKind.Object)
            {
                var code = Str(doc.RootElement, "error");
                var detail = Str(doc.RootElement, "detail");
                if (code.Length > 0) return detail.Length > 0 ? $"{detail} ({code})" : code;
            }
        }
        catch (JsonException) { }
        body = body.Trim();
        return body.Length > 300 ? body[..300] : body;
    }

    private static string Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static string? NullableStr(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static bool Bool(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;
}
