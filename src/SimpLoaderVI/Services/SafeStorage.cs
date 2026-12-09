// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.IO.Compression;

namespace SimpLoaderVI.Services;

/// <summary>
/// Ownership-checked deletion and transactional save replacement. Every destructive storage operation in the app goes
/// through here, so the rules live in one place:
/// <list type="bullet">
/// <item>A folder is deleted only when it sits strictly inside a known container, is not a drive/protected location,
/// and neither it nor any folder between it and the container is a junction or symbolic link.</item>
/// <item>Recursive deletion never follows links: a link inside the tree is removed, its target is left alone.</item>
/// <item>Saves are replaced by staging, verifying, then swapping, keeping the previous folder until the swap succeeds.</item>
/// </list>
/// </summary>
public static class SafeStorage
{
    /// <summary>Child folder created inside a user-chosen cache location. Only this child is ever cleared.</summary>
    public const string OwnedCacheFolderName = "SimpLoaderVI-cache";

    private static string[] _registeredDataFolders = [];
    private static string[] _registeredSaveFolders = [];
    private static string[] _managedRuntimeFolders = [];
    private static string[] _managedRuntimeDataFolders = [];
    public static void ProtectManagedRuntimeFolders(IEnumerable<string> folders, IEnumerable<string> dataFolders)
    {
        var roots = folders.Select(Normalize).Where(x => IsStrictlyInside(x, NativePackages.Root) && !HasReparsePoint(x)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        var data = dataFolders.Select(Normalize).Where(x => roots.Any(root => IsStrictlyInside(x, root)) && !HasReparsePoint(x)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        Interlocked.Exchange(ref _managedRuntimeFolders, roots); Interlocked.Exchange(ref _managedRuntimeDataFolders, data);
    }
    private static bool ManagedRuntimeData(string path) => Volatile.Read(ref _managedRuntimeDataFolders).Any(root => IsSameOrInside(path, root));
    public static void ProtectRegisteredDataFolders(IEnumerable<string> folders, IEnumerable<string>? saves = null)
    {
        var roots = new List<string>();
        foreach (var folder in folders.Where(x => !string.IsNullOrWhiteSpace(x)))
            try { if (Path.IsPathFullyQualified(folder)) roots.Add(Normalize(folder)); } catch (ArgumentException) { }
        Interlocked.Exchange(ref _registeredDataFolders, roots.Distinct(StringComparer.OrdinalIgnoreCase).ToArray());
        var saveRoots = new List<string>();
        foreach (var save in saves ?? [])
            try { if (!string.IsNullOrWhiteSpace(save) && Path.IsPathFullyQualified(save)) saveRoots.Add(Normalize(save)); }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException) { }
        Interlocked.Exchange(ref _registeredSaveFolders, saveRoots.Distinct(StringComparer.OrdinalIgnoreCase).ToArray());
    }

    /// <summary>Mod operations include the derived sibling mods.disabled; neither may overlap any registered saves.</summary>
    public static string? ProblemWithModFolder(string mods, IEnumerable<string>? saves = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(mods)) return "Choose a dedicated mods folder first.";
            var root = Normalize(mods);
            foreach (var save in saves ?? Volatile.Read(ref _registeredSaveFolders))
            {
                if (string.IsNullOrWhiteSpace(save)) continue;
                foreach (var folder in new[] { root, root + ".disabled" })
                    if (IsSameOrInside(save, folder) || IsSameOrInside(folder, save))
                        return "This mods folder or its disabled-mod folder overlaps registered saves. Choose separate folders in Add runners.";
            }
            return null;
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException) { return "Invalid mods or saves folder."; }
    }
    public static string? ProblemWithRunnerDataLocations(IEnumerable<SimpLoaderVI.Models.RunnerDataPaths> locations)
    {
        var paths = locations.Where(x => x != null).ToArray();
        var saves = paths.Select(x => x.Saves).Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
        foreach (var mods in paths.Select(x => x.Mods).Where(x => !string.IsNullOrWhiteSpace(x)))
            if (ProblemWithModFolder(mods, saves) is { } problem) return problem;
        return null;
    }

    /// <summary>Explicit runner data locations allow real saves/mods, but never whole user/system/owned-cleanup trees.</summary>
    public static string? ProblemWithRegisteredDataFolder(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path)) return "Choose a full, dedicated data folder.";
        string full;
        try { full = Normalize(path); } catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException) { return "Invalid data folder path."; }
        if (full.StartsWith(@"\\?\") || full.StartsWith(@"\\.\") || IsDriveOrShareRoot(full)) return "A drive, share or device root cannot be a data folder.";
        if (ProtectedFolders().Any(p => IsSameOrInside(p, full)) || SystemTrees().Any(p => IsSameOrInside(full, p))) return "Choose a dedicated folder outside Windows and protected user folders.";
        foreach (var runtime in Volatile.Read(ref _managedRuntimeFolders))
            if ((IsSameOrInside(full, runtime) || IsSameOrInside(runtime, full)) && !ManagedRuntimeData(full)) return "Choose the native runtime's data/mods subfolder, not its executable installation folder.";
        foreach (var owned in new[] { Paths.Root, RunnerService.SourcesRoot, RunnerService.PipelineCacheDir, RuntimePackages.Root, RunnerService.PreviousRoot })
            if ((IsSameOrInside(full, owned) || IsSameOrInside(owned, full)) && !ManagedRuntimeData(full)) return "Data folders must not overlap launcher settings, source or cache cleanup locations.";
        if (HasReparsePoint(full)) return "Linked data folders are not supported.";
        return null;
    }


    // Extraction limits for downloaded save archives.
    public const int MaxSaveEntries = 20_000;
    public const long MaxSaveBytes = 4L * 1024 * 1024 * 1024;   // 4 GB uncompressed
    public const double MaxCompressionRatio = 200;               // per entry, against zip bombs

    private static readonly StringComparison PathCompare = StringComparison.OrdinalIgnoreCase;

    private static string LocalAppData => SimpLoaderVI.Services.Paths.LocalData;

    /// <summary>
    /// The game/runner homes whose saves and mods must survive any cleanup. A home moved with DARNER_HOME or VICTORY_HOME
    /// (as the runners themselves read them) is included, so backups and mod actions work there too; such a folder must
    /// pass the same checks as a registered data folder (not a drive root, Windows or a protected user folder).
    /// </summary>
    public static IReadOnlyList<string> GameHomes
    {
        get
        {
            var homes = new List<string>
            {
                Path.Combine(LocalAppData, "darner"),
                Path.Combine(LocalAppData, "victory"),
                Path.Combine(LocalAppData, "revictory"),
                Path.Combine(LocalAppData, "xcl")
            };
            if (!SimpLoaderVI.Services.Paths.IsReview)
                foreach (var name in new[] { "DARNER_HOME", "VICTORY_HOME" })
                    if (Environment.GetEnvironmentVariable(name) is { Length: > 0 } home && ProblemWithRegisteredDataFolder(home) == null
                        && !homes.Any(h => string.Equals(Normalize(h), Normalize(home), PathCompare)))
                        homes.Add(Normalize(home));
            return homes;
        }
    }

    public static string Normalize(string path) =>
        Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));

    /// <summary>True when <paramref name="child"/> is strictly inside <paramref name="parent"/> (not equal to it).</summary>
    public static bool IsStrictlyInside(string child, string parent)
    {
        var c = Normalize(child);
        var p = Normalize(parent) + Path.DirectorySeparatorChar;
        return c.StartsWith(p, PathCompare) && c.Length > p.Length;
    }

    public static bool IsSameOrInside(string child, string parent) =>
        string.Equals(Normalize(child), Normalize(parent), PathCompare) || IsStrictlyInside(child, parent);

    private static bool IsDriveOrShareRoot(string full)
    {
        var root = Path.GetPathRoot(full);
        return string.IsNullOrEmpty(root) || string.Equals(Path.TrimEndingDirectorySeparator(root), full, PathCompare);
    }

    private static IEnumerable<string> ProtectedFolders()
    {
        Environment.SpecialFolder[] special =
        [
            Environment.SpecialFolder.Windows, Environment.SpecialFolder.System, Environment.SpecialFolder.SystemX86,
            Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86, Environment.SpecialFolder.CommonApplicationData,
            Environment.SpecialFolder.UserProfile, Environment.SpecialFolder.ApplicationData, Environment.SpecialFolder.LocalApplicationData,
            Environment.SpecialFolder.Desktop, Environment.SpecialFolder.MyDocuments, Environment.SpecialFolder.MyPictures,
            Environment.SpecialFolder.MyMusic, Environment.SpecialFolder.MyVideos
        ];
        foreach (var f in special)
        {
            var path = Environment.GetFolderPath(f);
            if (!string.IsNullOrWhiteSpace(path)) yield return path;
        }
        var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (!string.IsNullOrWhiteSpace(profile))
        {
            yield return Path.Combine(profile, "Downloads");
            var users = Path.GetDirectoryName(profile);
            if (!string.IsNullOrWhiteSpace(users)) yield return users;
        }
    }

    /// <summary>System folders whose contents must never be cleared, even below them.</summary>
    private static IEnumerable<string> SystemTrees()
    {
        foreach (var f in new[] { Environment.SpecialFolder.Windows, Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86 })
        {
            var path = Environment.GetFolderPath(f);
            if (!string.IsNullOrWhiteSpace(path)) yield return path;
        }
    }

    /// <summary>True when the path, or any existing folder above it, is a junction/symbolic link.</summary>
    public static bool HasReparsePoint(string path)
    {
        var current = Normalize(path);
        while (!string.IsNullOrEmpty(current))
        {
            try
            {
                if (Directory.Exists(current) || File.Exists(current))
                {
                    if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0) return true;
                }
            }
            catch (IOException) { return true; }               // cannot verify: treat as unsafe
            catch (UnauthorizedAccessException) { return true; }
            var parent = Path.GetDirectoryName(current);
            if (parent == null || string.Equals(parent, current, PathCompare)) break;
            current = parent;
        }
        return false;
    }

    /// <summary>
    /// Why a user-picked folder cannot be used as a custom cache or runners location, or null when it is acceptable.
    /// The app only ever deletes owned children of such a folder, but this keeps obviously dangerous choices out.
    /// </summary>
    public static string? ProblemWithCustomFolder(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "No folder was chosen.";
        if (!Path.IsPathFullyQualified(path)) return "Choose a full folder path.";
        string full;
        try { full = Normalize(path); }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException) { return "The folder path is not valid."; }
        if (full.StartsWith(@"\\?\", PathCompare) || full.StartsWith(@"\\.\", PathCompare)) return "Device paths are not supported.";
        if (IsDriveOrShareRoot(full)) return "A whole drive cannot be used. Choose or create a folder on it.";
        foreach (var p in ProtectedFolders())
        {
            // Equal to a protected folder, or a parent of one (e.g. C:\Users).
            if (IsSameOrInside(p, full)) return "That is a Windows or user folder (" + p + "). Choose or create a dedicated folder.";
        }
        foreach (var tree in SystemTrees())
            if (IsSameOrInside(full, tree)) return "Folders inside " + tree + " cannot be used.";
        foreach (var home in GameHomes)
        {
            if (IsSameOrInside(home, full)) return "That folder contains game data (" + home + "). Choose a dedicated folder.";
            if (IsSameOrInside(full, Path.Combine(home, "data")) || IsSameOrInside(full, Path.Combine(home, "mods")))
                return "That folder holds game saves or mods. Choose a dedicated folder.";
        }
        foreach (var data in Volatile.Read(ref _registeredDataFolders))
            if ((IsSameOrInside(full, data) || IsSameOrInside(data, full)) && !ManagedRuntimeData(data)) return "Storage must not overlap a registered runner's persistent data folder.";
        if (Volatile.Read(ref _managedRuntimeFolders).Any(root => IsSameOrInside(full, root))) return "Source/cache storage cannot be placed inside an installed native runtime.";
        if (IsSameOrInside(full, Paths.Root)) return "Choose a folder outside SimpLoaderVI's settings folder.";
        if (HasReparsePoint(full)) return "That folder is (or is inside) a link or junction. Choose a normal folder.";
        return null;
    }

    /// <summary>
    /// Why <paramref name="target"/> may not be deleted as an owned folder inside <paramref name="container"/>, or null.
    /// </summary>
    public static string? ProblemWithOwnedDelete(string target, string container)
    {
        string t, c;
        try { t = Normalize(target); c = Normalize(container); }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException) { return "Invalid path."; }
        if (!IsStrictlyInside(t, c)) return "It is not inside " + c + ".";
        if (IsDriveOrShareRoot(t)) return "It is a drive root.";
        foreach (var p in ProtectedFolders())
            if (IsSameOrInside(p, t)) return "It is (or contains) a Windows or user folder.";
        foreach (var tree in SystemTrees())
            if (IsSameOrInside(t, tree)) return "It is inside " + tree + ".";
        foreach (var home in GameHomes)
        {
            if (IsSameOrInside(home, t)) return "It contains game data.";
            if (IsSameOrInside(t, Path.Combine(home, "data")) || IsSameOrInside(t, Path.Combine(home, "mods"))) return "It holds game saves or mods.";
        }
        foreach (var data in Volatile.Read(ref _registeredDataFolders))
            if (IsSameOrInside(data, t) || IsSameOrInside(t, data)) return "It contains registered runner saves or mods.";
        foreach (var runtime in Volatile.Read(ref _managedRuntimeFolders))
            if (IsSameOrInside(runtime, t) || IsSameOrInside(t, runtime)) return "It contains an installed native runtime and its persistent data.";
        if (HasReparsePoint(t)) return "It is, or is inside, a link or junction.";
        return null;
    }

    /// <summary>
    /// Deletes an app-owned folder after checking <see cref="ProblemWithOwnedDelete"/>. Missing folders are fine.
    /// Links inside the tree are removed without touching what they point to.
    /// </summary>
    public static void DeleteOwnedDirectory(string target, string container)
    {
        if (!Directory.Exists(target) && !File.Exists(target)) return;
        var problem = ProblemWithOwnedDelete(target, container);
        if (problem != null) throw new InvalidOperationException("Refusing to delete " + target + ": " + problem);
        DeleteTreeNoFollow(Normalize(target));
    }

    /// <summary>
    /// Why game data (a runner's home, its mods, or one mod) may not be deleted, or null. Only for deletes the user asked
    /// for and confirmed: the target must be one of <see cref="GameHomes"/> or inside one, and no link may be on its path.
    /// <paramref name="homes"/> replaces <see cref="GameHomes"/> for checks that use disposable fixture folders.
    /// </summary>
    public static string? ProblemWithGameDataDelete(string target, IReadOnlyList<string>? homes = null)
    {
        homes ??= GameHomes;
        string t;
        try { t = Normalize(target); }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException) { return "Invalid path."; }
        if (!homes.Any(home => IsSameOrInside(t, home)))
            return "It is not inside a known game folder (" + string.Join(", ", homes) + ").";
        // A link may itself be removed (only the link goes, never what it points to), but not anything reached through one.
        if (Path.GetDirectoryName(t) is { } parent && HasReparsePoint(parent)) return "It is inside a link or junction.";
        return null;
    }

    /// <summary>
    /// Deletes game data the user confirmed (see <see cref="ProblemWithGameDataDelete"/>): a file, or a folder tree without
    /// following links. Missing targets are fine.
    /// </summary>
    public static void DeleteGameData(string target, IReadOnlyList<string>? homes = null)
    {
        if (!Directory.Exists(target) && !File.Exists(target)) return;
        var problem = ProblemWithGameDataDelete(target, homes);
        if (problem != null) throw new InvalidOperationException("Refusing to delete " + target + ": " + problem);
        var full = Normalize(target);
        if (File.Exists(full))
        {
            if ((File.GetAttributes(full) & FileAttributes.ReparsePoint) == 0) File.SetAttributes(full, FileAttributes.Normal);
            File.Delete(full);   // a file link: removes the link only
        }
        else DeleteTreeNoFollow(full);
    }

    /// <summary>Deletes a folder tree without following junctions or symbolic links.</summary>
    public static void DeleteTreeNoFollow(string path)
    {
        var info = new DirectoryInfo(path);
        if (!info.Exists) return;
        if ((info.Attributes & FileAttributes.ReparsePoint) != 0)
        {
            info.Delete(recursive: false);   // removes the link only
            return;
        }
        foreach (var entry in info.EnumerateFileSystemInfos())
        {
            if (entry is DirectoryInfo dir)
            {
                if ((dir.Attributes & FileAttributes.ReparsePoint) != 0) dir.Delete(recursive: false);
                else DeleteTreeNoFollow(dir.FullName);
            }
            else
            {
                if ((entry.Attributes & (FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System)) != 0)
                    entry.Attributes = FileAttributes.Normal;
                entry.Delete();
            }
        }
        if ((info.Attributes & FileAttributes.ReadOnly) != 0) info.Attributes &= ~FileAttributes.ReadOnly;
        info.Delete(recursive: false);
    }

    /// <summary>
    /// The one zip unpacker. Each entry's name (with / separators) goes through <paramref name="map"/>, which returns the
    /// path to unpack it to inside <paramref name="destination"/>, null to leave it out, or throws to refuse the archive.
    /// Refused: more than <paramref name="maxEntries"/> entries, more than <paramref name="maxBytes"/> unpacked, links,
    /// names that leave the destination, zip-bomb compression ratios, and files that do not unpack to their stated size.
    /// Returns the number of files unpacked. The caller removes the destination when this throws.
    /// </summary>
    public static int ExtractZip(string zipPath, string destination, int maxEntries, long maxBytes, Func<string, string?> map, bool overwrite = false)
    {
        Directory.CreateDirectory(destination);
        var root = Path.GetFullPath(destination).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        using var zip = ZipFile.OpenRead(zipPath);
        if (zip.Entries.Count > maxEntries) throw new InvalidDataException(Localizer.T("The zip has too many entries."));
        long total = 0;
        var files = 0;
        foreach (var entry in zip.Entries)
        {
            var name = entry.FullName.Replace('\\', '/');
            var relative = map(name);
            if (string.IsNullOrEmpty(relative)) continue;
            // Unix links are kept in the upper bits of the external attributes (S_IFLNK); a zip made on Windows has none.
            if (((entry.ExternalAttributes >> 16) & 0xF000) == 0xA000)
                throw new InvalidDataException(Localizer.T("The zip holds a link:") + " " + entry.FullName);
            if (relative.StartsWith('/') || relative.Split('/').Any(p => p is ".." || p.Contains(':')))
                throw new InvalidDataException(Localizer.T("Unsafe path in the zip:") + " " + entry.FullName);
            var target = Path.GetFullPath(Path.Combine(root, relative.Replace('/', Path.DirectorySeparatorChar)));
            if (!target.StartsWith(root, PathCompare))
                throw new InvalidDataException(Localizer.T("Unsafe path in the zip:") + " " + entry.FullName);
            if (relative.EndsWith('/'))
            {
                Directory.CreateDirectory(target);
                continue;
            }
            total += entry.Length;
            if (total > maxBytes) throw new InvalidDataException(Localizer.T("The zip is too large once unpacked."));
            if (entry.CompressedLength > 0 && entry.Length > 1024 * 1024 && entry.Length / (double)entry.CompressedLength > MaxCompressionRatio)
                throw new InvalidDataException(Localizer.T("The zip has a suspicious compression ratio:") + " " + entry.FullName);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            entry.ExtractToFile(target, overwrite);
            if (new FileInfo(target).Length != entry.Length)
                throw new InvalidDataException(Localizer.T("A file did not unpack completely:") + " " + entry.FullName);
            files++;
        }
        return files;
    }

    private static string UniqueSibling(string path, string tag) =>
        Normalize(path) + "." + tag + "-" + Guid.NewGuid().ToString("N")[..8];

    /// <summary>
    /// Extracts the "saves/" folder of a save archive into a new staging folder beside <paramref name="saves"/>.
    /// Throws if the archive has no save files, escapes the staging folder, or exceeds the extraction limits.
    /// Returns the staging folder; the caller swaps it in with <see cref="SwapDirectory"/>.
    /// </summary>
    public static string StageSavesFromZip(string zipPath, string saves)
    {
        var staging = UniqueSibling(saves, "new");
        Directory.CreateDirectory(staging);
        try
        {
            // Only the "saves/" folder is taken (some zips were made on Windows and use backslashes: the unpacker evens them out).
            var files = ExtractZip(zipPath, staging, MaxSaveEntries, MaxSaveBytes,
                name => name.StartsWith("saves/", PathCompare) ? name["saves/".Length..] : null, overwrite: true);
            if (files == 0)
                throw new InvalidDataException("The archive has no files in a \"saves\" folder, so nothing was installed and your current saves were kept.");
            return staging;
        }
        catch
        {
            TryDelete(staging);
            throw;
        }
    }

    /// <summary>
    /// Puts <paramref name="replacement"/> in place of <paramref name="current"/> with rollback. The previous
    /// <paramref name="current"/> is renamed aside and only deleted once the replacement is in place; if the swap
    /// fails, the original is moved back. When <paramref name="keepPreviousAt"/> is given, the previous folder is
    /// moved there instead of being deleted. A missing <paramref name="current"/> is fine.
    /// </summary>
    public static void SwapDirectory(string replacement, string current, string? keepPreviousAt = null)
    {
        replacement = Normalize(replacement);
        current = Normalize(current);
        if (!Directory.Exists(replacement)) throw new DirectoryNotFoundException("The replacement folder is missing: " + replacement);
        if (HasReparsePoint(current) || HasReparsePoint(replacement))
            throw new InvalidOperationException("Refusing to replace a linked folder: " + current);
        if (keepPreviousAt != null && Directory.Exists(keepPreviousAt))
            throw new IOException("The backup location already exists: " + keepPreviousAt);

        string? aside = null;
        if (Directory.Exists(current))
        {
            aside = UniqueSibling(current, "old");
            Directory.Move(current, aside);
        }
        try
        {
            Directory.Move(replacement, current);
        }
        catch
        {
            if (aside != null && !Directory.Exists(current))
            {
                try { Directory.Move(aside, current); } catch { /* reported below: the original stays at 'aside' */ }
            }
            if (aside != null && Directory.Exists(aside))
                throw new IOException("Could not swap in the new folder. Your previous files are safe at: " + aside);
            throw;
        }
        if (aside == null) return;
        if (keepPreviousAt != null)
        {
            try { Directory.Move(aside, keepPreviousAt); }
            catch (Exception ex) { throw new IOException("The new folder is in place, but the previous one could not be kept as " + keepPreviousAt + ". It is at: " + aside, ex); }
        }
        else
        {
            // The new folder is in place: removing the old one is cleanup, so a failure here is not fatal.
            TryDelete(aside);
        }
    }

    /// <summary>Copies a folder tree into a new folder beside it, under a temporary name first so a half copy never looks finished.</summary>
    public static void CopyTreeTo(string source, string destination)
    {
        if (HasReparsePoint(source) || HasReparsePoint(destination)) throw new IOException("Refusing to copy through a linked folder.");
        if (Directory.Exists(destination)) throw new IOException("The destination already exists: " + destination);
        var temp = UniqueSibling(destination, "tmp");
        try
        {
            Directory.CreateDirectory(temp);
            var src = Normalize(source);
            foreach (var dir in Directory.EnumerateDirectories(src, "*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint, IgnoreInaccessible = false }))
                Directory.CreateDirectory(Path.Combine(temp, Path.GetRelativePath(src, dir)));
            foreach (var file in Directory.EnumerateFiles(src, "*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint, IgnoreInaccessible = false }))
                File.Copy(file, Path.Combine(temp, Path.GetRelativePath(src, file)), overwrite: false);
            Directory.Move(temp, destination);
        }
        catch
        {
            TryDelete(temp);
            throw;
        }
    }

    private static void TryDelete(string path)
    {
        try { DeleteTreeNoFollow(path); } catch { /* best effort cleanup of our own temporary folder */ }
    }
}
