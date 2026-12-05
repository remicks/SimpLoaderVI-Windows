// SPDX-License-Identifier: GPL-3.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>
/// Installed saves and default saves. Every save installed through Auto Save is kept as its zip in
/// %LOCALAPPDATA%\SimpLoaderVI\saves, so it can be loaded again without a download. Darner and the Victory-based
/// runners have one saves folder, so loading a save puts it there (the user's own saves are kept beside it as
/// saves.own and can be brought back). ReVIctory has save profiles of its own (data\TITLE\save-profiles\NAME, the one
/// in use named by save_profile= in launcher.txt), so a save becomes a profile and the default is just that line.
/// </summary>
public static class SaveLibrary
{
    public const string OwnSavesName = "saves.own";
    public const string ProfilesFolder = "save-profiles";
    public const string ProfileBackupsFolder = "saves-backup";
    public const int MaxProfileName = 24;

    public static string Folder => Path.Combine(Paths.Root, "saves");

    /// <summary>The kept zip of an installed save (its name with characters a file name cannot hold replaced).</summary>
    public static string ZipFor(string name, string? folder = null)
    {
        var safe = string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)).Trim().TrimEnd('.');
        if (safe.Length == 0) safe = "save";
        return Path.Combine(folder ?? Folder, safe + ".zip");
    }

    /// <summary>The names of the kept saves, sorted.</summary>
    public static List<string> List(string? folder = null)
    {
        folder ??= Folder;
        try
        {
            if (!Directory.Exists(folder)) return new();
            return Directory.EnumerateFiles(folder, "*.zip").Select(Path.GetFileNameWithoutExtension).OfType<string>()
                .Order(StringComparer.OrdinalIgnoreCase).ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return new(); }
    }

    /// <summary>Keeps a copy of a downloaded save zip (written beside it first, then moved into place).</summary>
    public static void Keep(string zipPath, string name, string? folder = null)
    {
        var target = ZipFor(name, folder);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        var temp = target + "." + Guid.NewGuid().ToString("N")[..8] + ".tmp";
        try
        {
            File.Copy(zipPath, temp);
            File.Move(temp, target, overwrite: true);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    /// <summary>saves.own beside a saves folder: the user's own saves, kept while an installed save is loaded.</summary>
    public static string OwnSavesFor(string saves) =>
        Path.Combine(Path.GetDirectoryName(SafeStorage.Normalize(saves))!, OwnSavesName);

    /// <summary>
    /// Copies the saves folder to saves.own (replacing an older saves.own only once the new copy is complete). An older
    /// saves.own with files is never thrown away: it becomes a saves.bak-&lt;time&gt; backup.
    /// False when the saves folder has no files, so there was nothing to keep.
    /// </summary>
    public static bool KeepOwnSaves(string saves, DateTime? nowLocal = null)
    {
        if (SafeStorage.HasReparsePoint(saves)) throw new InvalidOperationException("Refusing to copy a linked folder: " + saves);
        if (!SaveBackups.HasFiles(saves)) return false;
        var own = OwnSavesFor(saves);
        var fresh = own + ".new-" + Guid.NewGuid().ToString("N")[..8];
        try
        {
            SafeStorage.CopyTreeTo(saves, fresh);
            SafeStorage.SwapDirectory(fresh, own,
                SaveBackups.HasFiles(own) ? SaveBackups.NewBackupPath(saves, nowLocal ?? DateTime.Now) : null);
        }
        finally
        {
            if (Directory.Exists(fresh)) SafeStorage.DeleteTreeNoFollow(fresh);
        }
        return true;
    }

    // ---- ReVIctory save profiles (crates/victory-hle/src/profiles.rs) ----

    private static readonly string[] ReservedNames =
    {
        "CON", "PRN", "AUX", "NUL", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
        "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9", "Default", "Player"
    };

    /// <summary>A name ReVIctory accepts for a profile: 1 to 24 letters, digits, spaces, - or _, not a reserved one.</summary>
    public static bool IsValidProfileName(string name) =>
        name.Length is > 0 and <= MaxProfileName && name == name.Trim()
        && name.All(c => char.IsAsciiLetterOrDigit(c) || c is ' ' or '-' or '_')
        && !ReservedNames.Contains(name, StringComparer.OrdinalIgnoreCase);

    /// <summary>The profile name for a save: its allowed characters, at most 24, else "Installed save".</summary>
    public static string ProfileNameFor(string saveName)
    {
        var kept = new string(saveName.Select(c => char.IsAsciiLetterOrDigit(c) || c is ' ' or '-' or '_' ? c : ' ').ToArray());
        var name = string.Join(' ', kept.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        if (name.Length > MaxProfileName) name = name[..MaxProfileName].TrimEnd(' ', '-', '_');
        return IsValidProfileName(name) ? name : "Installed save";
    }

    /// <summary>The saves folder of a profile in a title folder ("" or an invalid name: the title's own saves).</summary>
    public static string ProfileSaves(string titleFolder, string profile) =>
        IsValidProfileName(profile) ? Path.Combine(titleFolder, ProfilesFolder, profile) : Path.Combine(titleFolder, SaveBackups.SavesFolderName);

    /// <summary>The profiles of a title folder that ReVIctory lists (valid names only), sorted.</summary>
    public static List<string> Profiles(string titleFolder)
    {
        try
        {
            var root = Path.Combine(titleFolder, ProfilesFolder);
            if (!Directory.Exists(root)) return new();
            return Directory.EnumerateDirectories(root).Select(Path.GetFileName).OfType<string>()
                .Where(IsValidProfileName).Order(StringComparer.OrdinalIgnoreCase).ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return new(); }
    }

    /// <summary>
    /// Copies a profile's saves to data\TITLE\saves-backup\PROFILE\&lt;unix ms&gt;, the way ReVIctory backs up before a run.
    /// Null when the profile has no files.
    /// </summary>
    public static string? BackupProfile(string titleFolder, string profile, DateTimeOffset now)
    {
        var saves = ProfileSaves(titleFolder, profile);
        if (!SaveBackups.HasFiles(saves)) return null;
        var root = Path.Combine(titleFolder, ProfileBackupsFolder, IsValidProfileName(profile) ? profile : "Default");
        Directory.CreateDirectory(root);
        var target = Path.Combine(root, now.ToUnixTimeMilliseconds().ToString("D13", System.Globalization.CultureInfo.InvariantCulture));
        for (var n = 1; Directory.Exists(target); n++)
            target = Path.Combine(root, (now.ToUnixTimeMilliseconds() + n).ToString("D13", System.Globalization.CultureInfo.InvariantCulture));
        SafeStorage.CopyTreeTo(saves, target);
        return target;
    }
}
