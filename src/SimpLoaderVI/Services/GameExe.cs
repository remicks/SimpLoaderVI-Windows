// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Reflection.PortableExecutable;

namespace SimpLoaderVI.Services;

/// <summary>
/// Checks that a file chosen as the game exe can be the game. It reads only the file's name and PE header and never
/// runs it. The game is a 64-bit program and every runner refuses anything else, so a 32-bit installer or tool, or a
/// runner chosen by mistake, is caught here instead of when a runner fails to start.
/// </summary>
public static class GameExe
{
    public const string KnownName = "game_scarlett_master.exe";

    public const string NotThe64BitGame =
        "That .exe is a 32-bit program, not the game. Choose game_scarlett_master.exe inside the game folder.";

    public const string RunnerAsGame =
        "That .exe is a runner or a launcher, not the game. Choose the game's own .exe (usually game_scarlett_master.exe).";

    /// <summary>Programs that start the game; none of them is the game.</summary>
    private static readonly HashSet<string> RunnerNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "darner.exe", "victory.exe", "vodka.exe", "larp.exe", "minixs.exe", "foxhound.exe", "SimpLoaderVI.exe", "SimpLoaderVI-Setup.exe",
    };

    /// <summary>Why <paramref name="exe"/> can't be the game, or null. An unreadable header is let through.</summary>
    public static string? Problem(string? exe)
    {
        if (string.IsNullOrWhiteSpace(exe)) return null;
        var name = Path.GetFileName(exe);
        if (RunnerNames.Contains(name) || name.StartsWith("darner", StringComparison.OrdinalIgnoreCase)) return RunnerAsGame;
        return Is32Bit(exe) ? NotThe64BitGame : null;
    }

    /// <summary>True only when the header clearly says PE32 (32-bit).</summary>
    public static bool Is32Bit(string exe)
    {
        try
        {
            using var file = new FileStream(exe, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var pe = new PEReader(file);   // headers only, however large the game is
            return pe.PEHeaders.PEHeader is { Magic: PEMagic.PE32 };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or BadImageFormatException or ArgumentException or NotSupportedException)
        {
            return false;
        }
    }
}
