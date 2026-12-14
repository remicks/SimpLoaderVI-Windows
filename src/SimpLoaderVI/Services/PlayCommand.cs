// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.RegularExpressions;

namespace SimpLoaderVI.Services;

/// <summary>
/// <c>SimpLoaderVI.exe --play &lt;runner&gt;</c>: start a Library runner the way its Launch button does, for a desktop
/// shortcut or a non-Steam game entry in Steam. The runner is named by its Library id (nvidia, tool:revictory, a source
/// runner's id, or loader:&lt;id&gt;), never by a path, and only a runner in the Library is started. When SimpLoaderVI is
/// already running, the new copy leaves the request in a small file and signals the running copy, which takes it.
/// </summary>
public static partial class PlayCommand
{
    public const string Switch = "--play";
    private const string RequestName = "play-request.txt";
    private static readonly TimeSpan RequestLifetime = TimeSpan.FromMinutes(1);

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9:._\-]{0,119}$")]
    private static partial Regex IdPattern();

    public static bool IsValidId(string? id) => id != null && IdPattern().IsMatch(id);

    /// <summary>The runner id after --play, or null when there is none or it isn't a valid id.</summary>
    public static string? Requested(IReadOnlyList<string> args)
    {
        for (var i = 0; i < args.Count - 1; i++)
            if (string.Equals(args[i], Switch, StringComparison.OrdinalIgnoreCase) || string.Equals(args[i], "/play", StringComparison.OrdinalIgnoreCase))
                return IsValidId(args[i + 1].Trim()) ? args[i + 1].Trim() : null;
        return null;
    }

    /// <summary>The shortcut arguments for a runner id.</summary>
    public static string Arguments(string id) =>
        IsValidId(id) ? Switch + " \"" + id + "\"" : throw new ArgumentException("Not a runner id: " + id, nameof(id));

    /// <summary>Second copy: leaves the request for the running copy. False when it couldn't be written.</summary>
    public static bool Leave(string root, string id)
    {
        if (!IsValidId(id)) return false;
        var file = Path.Combine(root, RequestName);
        var temporary = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(root);
            File.WriteAllText(temporary, id);
            File.Move(temporary, file, overwrite: true);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }

    /// <summary>Running copy: takes a fresh request (and removes it), or null.</summary>
    public static string? Take(string root, DateTime? now = null)
    {
        var file = Path.Combine(root, RequestName);
        try
        {
            var info = new FileInfo(file);
            if (!info.Exists) return null;
            if ((info.Attributes & FileAttributes.ReparsePoint) != 0 || info.Length > 256) { info.Delete(); return null; }
            var fresh = (now ?? DateTime.UtcNow) - info.LastWriteTimeUtc is var age && age >= TimeSpan.FromSeconds(-5) && age <= RequestLifetime;
            var id = File.ReadAllText(file).Trim();
            File.Delete(file);
            return fresh && IsValidId(id) ? id : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }
}
