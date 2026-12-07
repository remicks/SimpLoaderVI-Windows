// SPDX-License-Identifier: GPL-3.0-only
using System.IO;

namespace SimpLoaderVI.Services;

/// <summary>Explicit registered-save replacement, with a verified recoverable snapshot before any swap.</summary>
public static class RegisteredSaveInstall
{
    public static void ValidateDistinctDestinations(IEnumerable<string> destinations)
    {
        var folders = destinations.Select(SafeStorage.Normalize).ToArray();
        for (var i = 0; i < folders.Length; i++)
            for (var j = 0; j < i; j++)
                if (SafeStorage.IsSameOrInside(folders[i], folders[j]) || SafeStorage.IsSameOrInside(folders[j], folders[i]))
                    throw new InvalidOperationException("Selected saves destinations overlap. Choose only one destination for each folder tree.");
    }

    public static string Install(string saves, string zip, string backupRoot)
    {
        if (SafeStorage.ProblemWithRegisteredDataFolder(saves) is { } problem) throw new InvalidOperationException(problem);
        if (!Directory.Exists(saves)) throw new DirectoryNotFoundException("The registered saves folder is missing. Choose its current location in Runner library.");
        if (SafeStorage.HasReparsePoint(zip)) throw new InvalidOperationException("Linked save archives are not supported.");
        // Validate the archive before copying saves; an invalid archive must never replace current data.
        var staging = SafeStorage.StageSavesFromZip(zip, saves);
        try
        {
            var backup = FolderSnapshots.Create(saves, backupRoot, "Before loading a kept or Auto Save archive");
            if (SafeStorage.ProblemWithRegisteredDataFolder(saves) is { } changed) throw new InvalidOperationException(changed);
            SafeStorage.SwapDirectory(staging, saves);
            return backup;
        }
        finally { if (Directory.Exists(staging)) SafeStorage.DeleteOwnedDirectory(staging, Path.GetDirectoryName(saves)!); }
    }
}
