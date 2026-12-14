// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Security.Cryptography;
using System.Text;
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
    internal const int QueueCapacity = 32;
    private static readonly TimeSpan RequestLifetime = TimeSpan.FromMinutes(1);

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9:._\-]{0,119}\z")]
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

    private static string QueuePath(string root, string? scope)
    {
        using var process = System.Diagnostics.Process.GetCurrentProcess();
        var discriminator = process.SessionId.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":" + (scope ?? "");
        return Path.Combine(root, "play-requests-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(discriminator)))[..16]);
    }

    // Cross-process lock scopes the bounded spool to one user's launcher instance and prevents lost updates.
    private static T WithQueue<T>(string root, string? scope, T failure, Func<string, T> run)
    {
        try
        {
            var folder = QueuePath(root, scope);
            var identity = Path.GetFullPath(folder).ToUpperInvariant();
            using var gate = new Mutex(false, @"Local\SimpLoaderVI.Play." + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(identity))));
            bool owned;
            try { owned = gate.WaitOne(TimeSpan.FromMilliseconds(500)); }
            catch (AbandonedMutexException) { owned = true; }
            if (!owned) return failure;
            try
            {
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                if ((File.GetAttributes(folder) & FileAttributes.ReparsePoint) != 0) return failure;
                return run(folder);
            }
            finally { gate.ReleaseMutex(); }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return failure; }
    }

    private static FileInfo[] Requests(string folder) => new DirectoryInfo(folder).EnumerateFiles("*.request")
        .OrderBy(file => file.LastWriteTimeUtc).ThenBy(file => file.Name, StringComparer.Ordinal).Take(QueueCapacity).ToArray();

    private static bool Fresh(FileInfo file, DateTime now) =>
        (file.Attributes & FileAttributes.ReparsePoint) == 0 && file.Length <= 120 &&
        now - file.LastWriteTimeUtc >= TimeSpan.FromSeconds(-5) && now - file.LastWriteTimeUtc <= RequestLifetime;

    /// <summary>Durably enqueue a request without replacing another. The receipt identifies only this request.</summary>
    internal static string? Enqueue(string root, string id, string? scope = null)
    {
        if (!IsValidId(id)) return null;
        return WithQueue<string?>(root, scope, null, folder =>
        {
            var now = DateTime.UtcNow;
            var retained = 0;
            foreach (var file in Requests(folder))
            {
                if (Fresh(file, now)) retained++;
                else file.Delete();
            }
            if (retained >= QueueCapacity) return null;
            var ticket = Guid.NewGuid().ToString("N");
            var final = Path.Combine(folder, ticket + ".request");
            var temporary = Path.Combine(folder, ticket + ".tmp");
            try
            {
                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    stream.Write(Encoding.ASCII.GetBytes(id));
                    stream.Flush(flushToDisk: true);
                }
                File.Move(temporary, final);
                return ticket;
            }
            finally { try { File.Delete(temporary); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { } }
        });
    }

    /// <summary>True only when the pending request was withdrawn. Missing may mean it was already received.</summary>
    internal static bool Withdraw(string root, string ticket, string? scope) =>
        Guid.TryParseExact(ticket, "N", out _) && WithQueue(root, scope, false, folder =>
        {
            var path = Path.Combine(folder, ticket + ".request");
            if (!File.Exists(path)) return false;
            File.Delete(path);
            return true;
        });

    /// <summary>Drain coalesced signals; each accepted request is delivered once, never after expiry.</summary>
    internal static IReadOnlyList<string> Drain(string root, string? scope = null, DateTime? at = null) =>
        WithQueue<IReadOnlyList<string>>(root, scope, Array.Empty<string>(), folder =>
        {
            var ids = new List<string>();
            Span<byte> data = stackalloc byte[121];
            foreach (var file in Requests(folder))
            {
                try
                {
                    string? id = null;
                    if (Fresh(file, at ?? DateTime.UtcNow))
                    {
                        using var stream = File.OpenRead(file.FullName);
                        var count = stream.ReadAtLeast(data, data.Length, false);
                        if (count <= 120) id = Encoding.ASCII.GetString(data[..count]);
                    }
                    file.Delete();
                    if (IsValidId(id)) ids.Add(id!);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
            return ids;
        });
}
