// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

/// <summary>No automatic discovery or migration: only a reviewed relative mapping to an explicitly chosen local root.</summary>
public static class LocalRunnerRelink
{
    public sealed record Review(string Definition, string NewRoot, string OldExe, string NewExe, string OldWorking,
        string NewWorking, string RelativeExe, long Bytes, string Sha256)
    {
        public string Summary => $"Launch path:\n{OldExe}\n→ {NewExe}\n\nWorking folder:\n{OldWorking}\n→ {NewWorking}\n\n" +
            $"Relative launcher: {RelativeExe}\nLauncher SHA-256: {Sha256}\n\n" +
            "Only the saved launch and working paths change. No files, saves, mods, or caches are moved. " +
            "The fingerprint only keeps this preview tied to the file you reviewed; it is not a publisher signature. Approve only if you trust the new executable.";
    }

    private static string LocalPath(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !Path.IsPathFullyQualified(value) || value.StartsWith(@"\\", StringComparison.Ordinal) ||
            value.AsSpan(2).Contains(':') || value[2..].Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries)
                .Any(x => x.Contains('~') || x.EndsWith('.') || x.EndsWith(' ')))
            throw new InvalidDataException("Choose an unaliased, absolute local path.");
        string full = Path.GetFullPath(value);
        string root = Path.GetPathRoot(full)!;
        if (root.Length != 3 || root[1] != ':' || new DriveInfo(root).DriveType is not (DriveType.Fixed or DriveType.Removable) ||
            Path.TrimEndingDirectorySeparator(full).Equals(root.TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Whole drives, mapped drives, and network or device locations are not supported.");
        return Path.TrimEndingDirectorySeparator(full);
    }

    private static void CheckExisting(string path, bool directory)
    {
        for (string? part = path; part is not null; part = Path.GetDirectoryName(part))
        {
            var attrs = File.GetAttributes(part);
            if ((attrs & (FileAttributes.ReparsePoint | FileAttributes.Device)) != 0 ||
                attrs.HasFlag(FileAttributes.Directory) != (directory || part != path))
                throw new InvalidDataException("A launch path or one of its parent folders is linked or invalid.");
        }
    }

    public static Review Preview(LocalLoader saved, string root)
    {
        if (saved.LarpRuntime || saved.Arguments.Count != 0 || !Path.GetExtension(saved.FilePath).Equals(".exe", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Relink supports saved local EXE entries without custom arguments. Edit other loaders manually.");
        string previousExe = LocalPath(saved.FilePath);
        string previousWorking = string.IsNullOrWhiteSpace(saved.WorkingDirectory) ? Path.GetDirectoryName(previousExe)! : LocalPath(saved.WorkingDirectory);
        string relative = Path.GetRelativePath(previousWorking, previousExe);
        if (Path.IsPathFullyQualified(relative) || relative.Split(Path.DirectorySeparatorChar).Any(x => x is ".." or "."))
            throw new InvalidDataException("The saved launcher is outside its working folder. Edit that runner manually.");
        string destination = LocalPath(root);
        if (string.Equals(destination, previousWorking, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Choose the new working folder, not the one already registered.");
        foreach (var system in new[] { Environment.SpecialFolder.Windows, Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86 })
        {
            string folder = Environment.GetFolderPath(system);
            if (folder.Length > 0 && (destination.Equals(folder, StringComparison.OrdinalIgnoreCase) || destination.StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidDataException("The new working folder cannot be in a Windows-managed directory.");
        }
        string executable = LocalPath(Path.Combine(destination, relative));
        CheckExisting(destination, directory: true);
        CheckExisting(executable, directory: false);
        using var input = new FileStream(executable, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (input.Length is < 1 or > (512L << 20)) throw new InvalidDataException("The selected launcher is empty or too large to verify.");
        return new Review(JsonSerializer.Serialize(saved), destination, previousExe, executable, previousWorking, destination, relative, input.Length,
            Convert.ToHexString(SHA256.HashData(input)));
    }

    public sealed class ApplyLease(LocalLoader loader, FileStream source) : IDisposable
    {
        public LocalLoader Loader { get; } = loader;
        public void Dispose() => source.Dispose();
    }

    public static ApplyLease Revalidate(LocalLoader current, Review reviewed)
    {
        if (JsonSerializer.Serialize(current) != reviewed.Definition)
            throw new InvalidDataException("The saved runner changed after preview. Review the new location again.");
        var actual = Preview(current, reviewed.NewRoot);
        if (actual != reviewed) throw new InvalidDataException("The launcher changed after preview. Review the new location again.");
        var source = new FileStream(actual.NewExe, FileMode.Open, FileAccess.Read, FileShare.Read);
        try
        {
            if (source.Length != reviewed.Bytes || Convert.ToHexString(SHA256.HashData(source)) != reviewed.Sha256)
                throw new InvalidDataException("Launcher bytes changed while opening the saved path.");
            CheckExisting(actual.NewExe, directory: false);
            var approved = JsonSerializer.Deserialize<LocalLoader>(reviewed.Definition)!;
            approved.FilePath = actual.NewExe;
            approved.WorkingDirectory = string.IsNullOrWhiteSpace(current.WorkingDirectory) ? "" : actual.NewWorking;
            return new ApplyLease(approved, source);
        }
        catch { source.Dispose(); throw; }
    }
}