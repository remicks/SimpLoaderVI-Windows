// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;

namespace SimpLoaderVI.Services;

public static class MenyooUpdaterFolder
{
    public const string UpdaterName = "Update-Menyoo.cmd";

    public static string Validate(string file)
    {
        if (string.IsNullOrWhiteSpace(file) || !Path.IsPathFullyQualified(file) ||
            file.StartsWith(@"\\", StringComparison.Ordinal) ||
            !string.Equals(Path.GetFileName(file), UpdaterName, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Choose the exact Update-Menyoo.cmd file on a local drive.");

        // Avoid Win32 alias spellings (including common 8.3 aliases) when evaluating protected paths.
        if (file[2..].Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries).Any(segment =>
            segment.Contains('~') || segment.EndsWith('.') || segment.EndsWith(' ')))
            throw new InvalidDataException("Choose a normal, unaliased folder path.");
        var full = Path.GetFullPath(file);
        var root = Path.GetPathRoot(full)!;
        var folder = Path.GetDirectoryName(full);
        if (root.Length != 3 || !char.IsAsciiLetter(root[0]) || root[1] != ':' ||
            new DriveInfo(root).DriveType is not (DriveType.Fixed or DriveType.Removable) ||
            string.IsNullOrWhiteSpace(folder) || string.Equals(folder, root, StringComparison.OrdinalIgnoreCase) ||
            full.AsSpan(2).Contains(':'))
            throw new InvalidDataException("Choose the exact updater file from a normal local package folder.");

        // No UNC, mapped drives, shell namespaces, links, shadow paths, or Windows-managed directories.
        foreach (var kind in new[] { Environment.SpecialFolder.Windows, Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86 })
        {
            var system = Environment.GetFolderPath(kind);
            if (!string.IsNullOrEmpty(system) && (folder.Equals(system, StringComparison.OrdinalIgnoreCase) ||
                folder.StartsWith(system.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidDataException("Choose a package folder outside Windows or Program Files.");
        }

        // GetAttributes on every component also rejects anything missing or inaccessible.
        var attributes = File.GetAttributes(full);
        if ((attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint | FileAttributes.Device)) != 0)
            throw new InvalidDataException("The selected updater must be a regular local file, not a folder or link.");
        for (string? current = folder; current is not null; current = Path.GetDirectoryName(current))
        {
            var info = File.GetAttributes(current);
            if ((info & FileAttributes.Directory) == 0 || (info & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("The updater folder or one of its parents is linked.");
        }
        return folder;
    }

    public static ProcessStartInfo PrepareExplorer(string selectedFile)
    {
        var folder = Validate(selectedFile);
        var explorer = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe");
        if (!Path.IsPathFullyQualified(explorer) || !File.Exists(explorer))
            throw new FileNotFoundException("Windows File Explorer is unavailable.");
        return new ProcessStartInfo(explorer) { UseShellExecute = false, ArgumentList = { folder } };
    }
}
