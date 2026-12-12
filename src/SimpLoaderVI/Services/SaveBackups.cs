// SPDX-License-Identifier: GPL-3.0-only
using System.Globalization;
using System.IO;

namespace SimpLoaderVI.Services;

/// <summary>
/// Save titles and save backups. A runner keeps its saves in data\&lt;TITLE_ID&gt;\saves; there can be more than one title
/// folder, so callers list them and let the user choose. Backups are timestamped copies beside the saves folder
/// (saves.bak-yyyyMMdd-HHmmss). The newest <see cref="DefaultKeep"/> are kept; older ones are removed through
/// <see cref="SafeStorage.DeleteGameData"/>. The single saves.old made by earlier versions is listed as the original
/// backup and is never removed automatically.
/// </summary>
public static class SaveBackups
{
    public const string SavesFolderName = "saves";
    public const string BackupPrefix = "saves.bak-";
    /// <summary>A kept (pinned) backup: saves.keep-yyyyMMdd-HHmmss. It is listed like the others and never pruned.</summary>
    public const string PinnedPrefix = "saves.keep-";
    public const string OriginalBackupName = "saves.old";
    public const string StampFormat = "yyyyMMdd-HHmmss";
    public const int DefaultKeep = 5;
    public static int RetentionCount { get; set; } = DefaultKeep;
    public static long RetentionBytes { get; set; }

    /// <summary>One title folder that has a saves folder.</summary>
    public sealed record SaveTitle(string TitleId, string SavesPath, DateTime LastWriteUtc);

    /// <summary>One backup beside a saves folder. <see cref="CreatedLocal"/> comes from the name, or the folder time for saves.old.</summary>
    public sealed record SaveBackup(string Path, string SavesPath, DateTime CreatedLocal, bool IsOriginal, bool IsPinned = false,
        string? ProfileTitle = null, string? ProfileName = null);

    /// <summary>Every data\&lt;TITLE_ID&gt;\saves folder in <paramref name="data"/>, the most recently written first.</summary>
    public static List<SaveTitle> FindTitles(string data, bool strict = false)
    {
        bool Exists(string folder)
        {
            if (!strict) return Directory.Exists(folder);
            try { return File.GetAttributes(folder).HasFlag(FileAttributes.Directory); }
            catch (Exception ex) when (ex is DirectoryNotFoundException or FileNotFoundException) { return false; }
        }
        try
        {
            if (!Exists(data)) return new();
            return Directory.EnumerateDirectories(data)
                .Select(d => (Title: d, Saves: Path.Combine(d, SavesFolderName)))
                .Where(t => Exists(t.Saves))
                .Select(t => new SaveTitle(Path.GetFileName(t.Title), t.Saves, Directory.GetLastWriteTimeUtc(t.Saves)))
                .OrderByDescending(t => t.LastWriteUtc)
                .ToList();
        }
        catch (Exception ex) when (!strict && (ex is IOException or UnauthorizedAccessException)) { return new(); }
    }

    /// <summary>
    /// The title to use: the remembered one if it still exists, else the most recently written one, else null.
    /// </summary>
    public static SaveTitle? ChooseDefault(IReadOnlyList<SaveTitle> titles, string? remembered) =>
        titles.FirstOrDefault(t => string.Equals(t.TitleId, remembered, StringComparison.OrdinalIgnoreCase)) ?? titles.FirstOrDefault();

    /// <summary>The backups beside <paramref name="saves"/>, newest first (the original saves.old sorts by its folder time).</summary>
    public static List<SaveBackup> List(string saves)
    {
        var parent = Path.GetDirectoryName(SafeStorage.Normalize(saves));
        var list = new List<SaveBackup>();
        if (parent == null || !Directory.Exists(parent)) return list;
        try
        {
            foreach (var dir in Directory.EnumerateDirectories(parent))
            {
                var name = Path.GetFileName(dir);
                if (string.Equals(name, OriginalBackupName, StringComparison.OrdinalIgnoreCase))
                    list.Add(new SaveBackup(dir, saves, Directory.GetLastWriteTime(dir), IsOriginal: true));
                else if (TryParseStamp(name, out var created))
                    list.Add(new SaveBackup(dir, saves, created, IsOriginal: false));
                else if (name.StartsWith(PinnedPrefix, StringComparison.OrdinalIgnoreCase)
                         && TryParseStamp(BackupPrefix + name[PinnedPrefix.Length..], out var kept))
                    list.Add(new SaveBackup(dir, saves, kept, IsOriginal: false, IsPinned: true));
                else if (IsInterruptedSwap(name) && HasFiles(dir))
                    list.Add(new SaveBackup(dir, saves, Directory.GetLastWriteTime(dir), IsOriginal: false));
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* an unreadable folder lists no backups */ }
        return list.OrderByDescending(b => b.CreatedLocal).ThenBy(b => b.Path, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>
    /// Keeps a timestamped backup for good (saves.bak-X becomes saves.keep-X) or lets it be pruned again. Only the folder
    /// name changes; its files are not touched. Returns the backup's new path.
    /// </summary>
    public static string SetPinned(SaveBackup backup, bool pinned)
    {
        if (backup.IsOriginal) throw new InvalidOperationException("The original saves.old backup is always kept.");
        var path = SafeStorage.Normalize(backup.Path);
        var name = System.IO.Path.GetFileName(path);
        if (backup.IsPinned == pinned) return path;
        var newName = pinned
            ? (name.StartsWith(BackupPrefix, StringComparison.OrdinalIgnoreCase) ? PinnedPrefix + name[BackupPrefix.Length..] : null)
            : (name.StartsWith(PinnedPrefix, StringComparison.OrdinalIgnoreCase) ? BackupPrefix + name[PinnedPrefix.Length..] : null);
        if (newName == null) throw new InvalidOperationException("Only timestamped backups can be kept: " + name);
        if (SafeStorage.HasReparsePoint(path)) throw new InvalidOperationException("Refusing to rename a linked folder: " + path);
        var target = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(path)!, newName);
        if (Directory.Exists(target) || File.Exists(target)) throw new IOException("A backup with that name already exists: " + target);
        Directory.Move(path, target);
        return target;
    }

    /// <summary>Reads the time from a backup folder name: saves.bak-yyyyMMdd-HHmmss, optionally followed by -N.</summary>
    public static bool TryParseStamp(string name, out DateTime created)
    {
        created = default;
        if (!name.StartsWith(BackupPrefix, StringComparison.OrdinalIgnoreCase)) return false;
        var rest = name[BackupPrefix.Length..];
        if (rest.Length < StampFormat.Length) return false;
        var tail = rest[StampFormat.Length..];
        if (tail.Length > 0 && !(tail[0] == '-' && tail.Length > 1 && tail[1..].All(char.IsAsciiDigit))) return false;
        return DateTime.TryParseExact(rest[..StampFormat.Length], StampFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out created);
    }

    /// <summary>True when the folder holds at least one file (links are not followed).</summary>
    public static bool HasFiles(string folder)
    {
        try
        {
            return Directory.Exists(folder) && Directory.EnumerateFiles(folder, "*",
                new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint, IgnoreInaccessible = false }).Any();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }

    /// <summary>
    /// The save folders in a runner's home folder that "Delete everything" would remove: each data\&lt;TITLE_ID&gt;\saves
    /// and kept saves.keep-* backup, and save-profiles, when they hold files. Linked folders are left out (deleting the home
    /// folder does not follow them).
    /// </summary>
    public static List<string> SavesInHome(string home)
    {
        var found = new List<string>();
        if (!Directory.Exists(home) || SafeStorage.HasReparsePoint(home)) return found;
        bool Keep(string folder) => !SafeStorage.HasReparsePoint(folder) && HasFiles(folder);
        var data = Path.Combine(home, "data");
        if (Directory.Exists(data) && !SafeStorage.HasReparsePoint(data))
            foreach (var title in Directory.EnumerateDirectories(data).Where(t => !SafeStorage.HasReparsePoint(t)))
                foreach (var folder in Directory.EnumerateDirectories(title))
                {
                    var name = Path.GetFileName(folder);
                    if ((name.Equals(SavesFolderName, StringComparison.OrdinalIgnoreCase) || name.StartsWith(PinnedPrefix, StringComparison.OrdinalIgnoreCase)) && Keep(folder))
                        found.Add(folder);
                }
        var profiles = Path.Combine(home, "save-profiles");
        if (Keep(profiles)) found.Add(profiles);
        return found;
    }

    /// <summary>
    /// Before "Delete everything" removes a runner's home folder: copies <see cref="SavesInHome"/> into a new
    /// &lt;label&gt;-saves-&lt;time&gt; folder in <paramref name="destinationRoot"/> (same layout as in the home folder), checks
    /// every copy file by file and returns the new folder, or null when there are no saves. Throws when a copy fails or does
    /// not match; the caller must then delete nothing.
    /// </summary>
    public static string? CopyBeforeDelete(string home, string destinationRoot, string label, DateTime nowLocal)
    {
        var sources = SavesInHome(home);
        if (sources.Count == 0) return null;
        var root = SafeStorage.Normalize(destinationRoot);
        var homeFull = SafeStorage.Normalize(home);
        if (root.StartsWith(Path.TrimEndingDirectorySeparator(homeFull) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) || root.Equals(homeFull, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The copy of the saves must not go into the folder that is deleted.");
        Directory.CreateDirectory(root);
        if (SafeStorage.HasReparsePoint(root)) throw new InvalidOperationException("Refusing to copy saves into a linked folder: " + root);
        var baseName = label + "-saves-" + nowLocal.ToString(StampFormat, CultureInfo.InvariantCulture);
        var target = Path.Combine(root, baseName);
        for (var n = 2; Directory.Exists(target) || File.Exists(target); n++)
            target = Path.Combine(root, baseName + "-" + n.ToString(CultureInfo.InvariantCulture));
        foreach (var source in sources)
        {
            var copy = Path.Combine(target, Path.GetRelativePath(homeFull, SafeStorage.Normalize(source)));
            Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
            SafeStorage.CopyTreeTo(source, copy);
            if (DifferenceBetween(source, copy) is { } difference)
                throw new InvalidDataException("The copy of the saves does not match the saves: " + difference);
        }
        return target;
    }

    /// <summary>File count and total size of a folder (links are not followed). Unreadable parts are left out.</summary>
    public static (int Files, long Bytes) Measure(string folder)
    {
        var files = 0;
        long bytes = 0;
        try
        {
            foreach (var f in new DirectoryInfo(folder).EnumerateFiles("*",
                         new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint, IgnoreInaccessible = true }))
            {
                files++;
                bytes += f.Length;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* counted what could be read */ }
        return (files, bytes);
    }

    /// <summary>
    /// Copies <paramref name="saves"/> to a new saves.bak-&lt;time&gt; folder beside it and returns its path, or null when the
    /// saves folder has no files (nothing worth keeping). The copy is made under a temporary name first.
    /// </summary>
    public static string? Create(string saves, DateTime nowLocal)
    {
        if (SafeStorage.HasReparsePoint(saves)) throw new InvalidOperationException("Refusing to back up a linked folder: " + saves);
        if (!Directory.Exists(saves)) return null;
        if (!Directory.EnumerateFiles(saves, "*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint, IgnoreInaccessible = false }).Any()) return null;
        var target = NewBackupPath(saves, nowLocal);
        SafeStorage.CopyTreeTo(saves, target);
        if (DifferenceBetween(saves, target) is { } difference)
            throw new InvalidDataException("The save backup does not match the saves: " + difference);
        return target;
    }

    /// <summary>The first difference between two folders (a missing, extra or changed file), or null when they match.</summary>
    public static string? DifferenceBetween(string a, string b)
    {
        static Dictionary<string, string> Hashes(string root)
        {
            var options = new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint, IgnoreInaccessible = false };
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var file in Directory.EnumerateFiles(root, "*", options))
            {
                using var stream = File.OpenRead(file);
                map[Path.GetRelativePath(root, file)] = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream));
            }
            return map;
        }
        var left = Hashes(a);
        var right = Hashes(b);
        foreach (var (name, hash) in left)
        {
            if (!right.TryGetValue(name, out var other)) return name + " is missing";
            if (other != hash) return name + " is different";
        }
        return right.Keys.FirstOrDefault(k => !left.ContainsKey(k)) is { } extra ? extra + " is extra" : null;
    }

    /// <summary>A free saves.bak-&lt;time&gt; path beside <paramref name="saves"/> (nothing is created).</summary>
    public static string NewBackupPath(string saves, DateTime nowLocal) => NewStampedPath(saves, nowLocal, BackupPrefix);

    /// <summary>A saves.keep-&lt;time&gt; path: listed and restorable like a backup, but never removed automatically.</summary>
    public static string NewKeptPath(string saves, DateTime nowLocal) => NewStampedPath(saves, nowLocal, PinnedPrefix);

    private static string NewStampedPath(string saves, DateTime nowLocal, string prefix)
    {
        var parent = Path.GetDirectoryName(SafeStorage.Normalize(saves))!;
        var baseName = prefix + nowLocal.ToString(StampFormat, CultureInfo.InvariantCulture);
        var target = Path.Combine(parent, baseName);
        for (var n = 2; Directory.Exists(target) || File.Exists(target); n++)
            target = Path.Combine(parent, baseName + "-" + n.ToString(CultureInfo.InvariantCulture));
        return target;
    }

    /// <summary>
    /// True for saves.old-xxxxxxxx: the saves a swap had moved aside when it was interrupted (power loss, the app
    /// being ended). They are listed as backups so they can be restored instead of sitting there unseen.
    /// </summary>
    public static bool IsInterruptedSwap(string name) =>
        name.Length == OriginalBackupName.Length + 9 && name.StartsWith(OriginalBackupName + "-", StringComparison.OrdinalIgnoreCase)
        && name[(OriginalBackupName.Length + 1)..].All(char.IsAsciiHexDigit);

    /// <summary>
    /// Removes timestamped backups beyond the newest <paramref name="keep"/>. The original saves.old and
    /// <paramref name="keepAlso"/> are never removed. Returns the folders that could not be removed, with the reason.
    /// <paramref name="homes"/> replaces the real game homes for checks that use disposable fixture folders.
    /// </summary>
    public static List<string> Prune(string saves, int? keep = null, string? keepAlso = null, IReadOnlyList<string>? homes = null)
    {
        var errors = new List<string>();
        var backups = List(saves).Where(b => !b.IsOriginal && !b.IsPinned && !IsInterruptedSwap(Path.GetFileName(b.Path))
            && (keepAlso == null || !string.Equals(SafeStorage.Normalize(b.Path), SafeStorage.Normalize(keepAlso), StringComparison.OrdinalIgnoreCase))).ToList();
        var count = backups.Count;
        var sizes = backups.ToDictionary(b => b.Path, b => Measure(b.Path).Bytes);
        var total = sizes.Values.Sum();
        foreach (var b in backups.AsEnumerable().Reverse())
        {
            if (count <= Math.Max(0, keep ?? RetentionCount) && (keep != null || RetentionBytes <= 0 || total <= RetentionBytes)) break;
            if (keep == null && b == backups.FirstOrDefault()) continue;
            if (keepAlso != null && string.Equals(SafeStorage.Normalize(b.Path), SafeStorage.Normalize(keepAlso), StringComparison.OrdinalIgnoreCase)) continue;
            try { SafeStorage.DeleteGameData(b.Path, homes); count--; total -= sizes[b.Path]; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                errors.Add(Path.GetFileName(b.Path) + ": " + ex.Message);
            }
        }
        return errors;
    }

    public static List<string> DescribeChanges(string backup, string current, CancellationToken ct, int maximum = 200)
    {
        Dictionary<string, string> Files(string root)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (!Directory.Exists(root)) return result;
            if (SafeStorage.HasReparsePoint(root)) throw new IOException("Linked save folder refused.");
            foreach (var file in Directory.EnumerateFiles(root, "*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint, IgnoreInaccessible = false }))
            { ct.ThrowIfCancellationRequested(); result[Path.GetRelativePath(root, file)] = file; }
            return result;
        }
        var old = Files(backup); var now = Files(current); var changes = new List<string>();
        foreach (var name in old.Keys.Union(now.Keys, StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase))
        {
            ct.ThrowIfCancellationRequested();
            if (!old.ContainsKey(name)) changes.Add("Only in current saves: " + name);
            else if (!now.ContainsKey(name)) changes.Add("Only in backup: " + name);
            else
            {
                using var a = File.OpenRead(old[name]); using var b = File.OpenRead(now[name]);
                if (a.Length != b.Length || !System.Security.Cryptography.SHA256.HashData(a).SequenceEqual(System.Security.Cryptography.SHA256.HashData(b)))
                    changes.Add("Changed: " + name);
            }
            if (changes.Count >= maximum) { changes.Add("More changes may exist; preview limit reached."); break; }
        }
        if (changes.Count == 0) changes.Add("The files match.");
        return changes;
    }

    /// <summary>
    /// Puts a copy of <paramref name="backup"/> in place of <paramref name="saves"/>; the backup itself stays. The current
    /// saves are backed up first (when they have files), so a restore can be undone too. Returns that new backup, or null.
    /// The copy is staged beside the saves folder and swapped in with <see cref="SafeStorage.SwapDirectory"/>, so a failed
    /// copy leaves the current saves as they were.
    /// </summary>
    public static string? Restore(string backup, string saves, DateTime nowLocal)
    {
        backup = SafeStorage.Normalize(backup);
        saves = SafeStorage.Normalize(saves);
        if (!Directory.Exists(backup)) throw new DirectoryNotFoundException("The backup folder is missing: " + backup);
        if (!string.Equals(Path.GetDirectoryName(backup), Path.GetDirectoryName(saves), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The backup does not belong to this saves folder: " + backup);
        if (SafeStorage.HasReparsePoint(backup)) throw new InvalidOperationException("Refusing to restore from a linked folder: " + backup);
        if (!HasFiles(backup)) throw new InvalidDataException("The backup has no files, so nothing was restored and your current saves were kept.");

        var snapshot = Directory.Exists(saves) ? Create(saves, nowLocal) : null;
        var staging = saves + ".restore-" + Guid.NewGuid().ToString("N")[..8];
        try
        {
            SafeStorage.CopyTreeTo(backup, staging);
            SafeStorage.SwapDirectory(staging, saves);
        }
        finally
        {
            if (Directory.Exists(staging)) SafeStorage.DeleteTreeNoFollow(staging);
        }
        return snapshot;
    }
}
