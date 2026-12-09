// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.RegularExpressions;

namespace SimpLoaderVI.Services;

/// <summary>
/// Removes the app's own temporary downloads and work folders that an interrupted operation (a crash, a power cut, the
/// app being ended) left behind. Only names this app creates are matched, only items older than <see cref="MinimumAge"/>
/// are touched (so work in progress is never removed), and links are never followed.
/// </summary>
public static class Leftovers
{
    public static readonly TimeSpan MinimumAge = TimeSpan.FromHours(12);

    // Temp-folder items: SimpLoaderVI-<kind>-<32 hex>[.zip|.dll|.cmd]. Updates clean their own work folders.
    private static readonly Regex TempName = new(
        "^" + Regex.Escape(ProductInfo.Name) + "-(save|foxhound|native|savegarage|worldsmith|build)-[0-9a-f]{32}(\\.zip|\\.dll|\\.cmd)?$",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    private static readonly Regex Hex32 = new("^[0-9a-f]{32}$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
    private static readonly Regex PreviewName = new("^settings-preview-[0-9a-f]{32}$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    /// <summary>Starts the cleanup on a background thread. Never throws.</summary>
    public static void CleanInBackground() => _ = Task.Run(() =>
    {
        try { Clean(Path.GetTempPath(), Paths.Root, DateTime.UtcNow); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException) { /* tried again next start */ }
    });

    /// <summary>Removes old leftovers from <paramref name="temp"/> and <paramref name="appRoot"/>; returns how many were removed.</summary>
    public static int Clean(string temp, string appRoot, DateTime nowUtc)
    {
        var removed = 0;
        if (Directory.Exists(temp))
            foreach (var path in Directory.EnumerateFileSystemEntries(temp, ProductInfo.Name + "-*"))
                if (TempName.IsMatch(Path.GetFileName(path)) && TryRemove(path, temp, nowUtc)) removed++;

        if (Directory.Exists(appRoot) && !SafeStorage.HasReparsePoint(appRoot))
        {
            foreach (var dir in Directory.EnumerateDirectories(appRoot, "settings-preview-*"))
                if (PreviewName.IsMatch(Path.GetFileName(dir)) && TryRemove(dir, appRoot, nowUtc)) removed++;
            var downloads = Path.Combine(appRoot, "mod-downloads");
            if (Directory.Exists(downloads) && !SafeStorage.HasReparsePoint(downloads))
                foreach (var dir in Directory.EnumerateDirectories(downloads))
                    if (Hex32.IsMatch(Path.GetFileName(dir)) && TryRemove(dir, downloads, nowUtc)) removed++;
        }
        return removed;
    }

    private static bool TryRemove(string path, string container, DateTime nowUtc)
    {
        try
        {
            var info = Directory.Exists(path) ? (FileSystemInfo)new DirectoryInfo(path) : new FileInfo(path);
            if (!info.Exists || nowUtc - info.LastWriteTimeUtc < MinimumAge) return false;
            if (info.Attributes.HasFlag(FileAttributes.ReparsePoint)) return false;
            if (info is DirectoryInfo) SafeStorage.DeleteOwnedDirectory(path, container);
            else File.Delete(path);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException) { return false; }
    }
}
