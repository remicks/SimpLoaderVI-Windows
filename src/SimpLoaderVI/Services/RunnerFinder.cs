// SPDX-License-Identifier: GPL-3.0-only
using System.IO;

namespace SimpLoaderVI.Services;

/// <summary>
/// Looks on this PC's fixed drives for runners the user has already unpacked: VIctory-based runners (victory.exe,
/// vodka.exe), Darner (darner.exe), and Larp packages (series-x.cmd / series-s.cmd, else larp.exe). It only reads
/// folder listings: nothing is opened, run, copied or changed. Links are not followed, and Windows, program and
/// app-data folders are skipped, so the walk stays short and never loops.
/// </summary>
public static class RunnerFinder
{
    public sealed record Found(string Path, string Kind);

    /// <summary>File names that mark a runner, and what each one is.</summary>
    public static readonly IReadOnlyDictionary<string, string> Known = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["victory.exe"] = "VIctory-based runner",
        ["vodka.exe"] = "Vodka runner",
        ["darner.exe"] = "Darner",
        ["series-x.cmd"] = "Larp package (Series X launcher)",
        ["series-s.cmd"] = "Larp package (Series S launcher)",
        ["larp.exe"] = "Larp runtime",
    };

    /// <summary>Folder names never entered: Windows and program folders, recycle bins, app data, and big tool caches.</summary>
    private static readonly HashSet<string> Skipped = new(StringComparer.OrdinalIgnoreCase)
    {
        "Windows", "Program Files", "Program Files (x86)", "ProgramData", "$Recycle.Bin", "System Volume Information", "Recovery",
        "PerfLogs", "$WinREAgent", "AppData", "WindowsApps", "node_modules", ".git", ".cargo", ".rustup", ".nuget", "obj", "deps",
        "incremental", ".fingerprint", "Config.Msi", "MSOCache", "OneDriveTemp"
    };

    public const int DefaultDepth = 6;
    public const int MaxFolders = 150_000;

    /// <summary>Every fixed drive that is ready, for example C:\ and D:\.</summary>
    public static IReadOnlyList<string> FixedDrives()
    {
        var list = new List<string>();
        foreach (var drive in DriveInfo.GetDrives())
        {
            try { if (drive.DriveType == DriveType.Fixed && drive.IsReady) list.Add(drive.RootDirectory.FullName); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
        return list;
    }

    /// <summary>
    /// Walks <paramref name="roots"/> breadth-first, at most <paramref name="depth"/> folders deep and
    /// <see cref="MaxFolders"/> folders in all. <paramref name="exclude"/> says which files are already known (in the
    /// Library) or under folders that belong to this app. Returns the finds, and whether the walk stopped at the limit.
    /// </summary>
    public static (List<Found> Runners, bool Truncated) Scan(IEnumerable<string> roots, Func<string, bool> exclude,
        Action<string>? progress = null, int depth = DefaultDepth, CancellationToken ct = default)
    {
        var found = new List<Found>();
        var queue = new Queue<(string Folder, int Depth)>();
        foreach (var root in roots.Where(Directory.Exists).Distinct(StringComparer.OrdinalIgnoreCase)) queue.Enqueue((root, 0));
        var folders = 0;
        while (queue.Count > 0)
        {
            ct.ThrowIfCancellationRequested();
            var (folder, level) = queue.Dequeue();
            if (++folders > MaxFolders) return (found, true);
            if (folders % 500 == 0) progress?.Invoke(folder);
            var files = new List<string>();
            try
            {
                foreach (var file in Directory.EnumerateFiles(folder))
                    if (Known.ContainsKey(Path.GetFileName(file))) files.Add(file);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException) { continue; }
            // A Larp package's launch scripts are what to run; its larp.exe is only offered when there are none.
            var hasScripts = files.Any(f => Path.GetFileName(f).StartsWith("series-", StringComparison.OrdinalIgnoreCase));
            foreach (var file in files)
            {
                var name = Path.GetFileName(file);
                if (hasScripts && name.Equals("larp.exe", StringComparison.OrdinalIgnoreCase)) continue;
                if (!exclude(file)) found.Add(new Found(file, Known[name]));
            }
            if (level >= depth) continue;
            try
            {
                foreach (var sub in new DirectoryInfo(folder).EnumerateDirectories())
                {
                    if (Skipped.Contains(sub.Name) || sub.Name.StartsWith('.') && sub.Name.Length > 1) continue;
                    var attributes = sub.Attributes;
                    if ((attributes & (FileAttributes.ReparsePoint | FileAttributes.System)) != 0) continue;   // links and system folders
                    queue.Enqueue((sub.FullName, level + 1));
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException) { }
        }
        return (found.OrderBy(f => f.Path, StringComparer.OrdinalIgnoreCase).ToList(), false);
    }

    /// <summary>True when <paramref name="path"/> is <paramref name="folder"/> or inside it.</summary>
    public static bool IsUnder(string path, string folder)
    {
        if (string.IsNullOrWhiteSpace(folder)) return false;
        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(folder)) + Path.DirectorySeparatorChar;
        return Path.GetFullPath(path).StartsWith(root, StringComparison.OrdinalIgnoreCase);
    }
}
