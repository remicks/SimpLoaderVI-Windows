// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

// Legacy World Smith settings and local storage helper are retained. No remote
// release check, project navigation or managed installer remains.
public partial class MainWindow
{
    public const string KnownWorldSmith = "worldsmith";
    private const string WorldSmithFile = "worldsmith.dll";

    // Existing AppConfig.WorldSmithInstalled keys are not migrated or erased.
    private const string WorldSmithKeyDarner = "Darner";
    private const string WorldSmithKeyVictory = "VIctory";
    private const string WorldSmithKeyReVIctory = "ReVIctory";

    /// <summary>Puts <paramref name="newDll"/> in place of mods\worldsmith.dll: copied beside it first, then swapped in one step.</summary>
    public static void ReplaceWorldSmithDll(string mods, string newDll, IReadOnlyList<string>? homes = null)
    {
        if (SafeStorage.ProblemWithModFolder(mods) is { } overlap) throw new InvalidOperationException(overlap);
        Directory.CreateDirectory(mods);
        var target = Path.Combine(mods, WorldSmithFile);
        if (SafeStorage.ProblemWithGameDataDelete(target, homes) is { } problem) throw new InvalidOperationException(problem);
        var staged = target + ".new-" + Guid.NewGuid().ToString("N")[..8];
        try
        {
            File.Copy(newDll, staged, overwrite: false);
            File.Move(staged, target, overwrite: true);
        }
        finally
        {
            try { if (File.Exists(staged)) File.Delete(staged); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }

}
