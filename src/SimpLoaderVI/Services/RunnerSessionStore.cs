// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

/// <summary>A bounded local history, outside settings backups and transfers. No arguments, paths or log contents.</summary>
internal sealed class RunnerSessionStore(string root)
{
    private const int MaxBytes = 64 * 1024;
    private readonly string _path = Path.Combine(root, "runner-sessions.json");

    internal IReadOnlyList<RunnerSession> Read()
    {
        try
        {
            var info = new FileInfo(_path);
            if (!info.Exists || info.Length > MaxBytes || (info.Attributes & FileAttributes.ReparsePoint) != 0) return [];
            using var stream = new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
            var bytes = new byte[MaxBytes + 1];
            var count = stream.ReadAtLeast(bytes, bytes.Length, false);
            if (count > MaxBytes) return [];
            var rows = JsonSerializer.Deserialize<List<RunnerSession>>(bytes.AsSpan(0, count), new JsonSerializerOptions { MaxDepth = 8 });
            return RunnerInsights.Sanitize(rows).Take(RunnerInsights.SessionLimit).ToArray();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { return []; }
    }

    internal bool Save(IReadOnlyList<RunnerSession> rows)
    {
        var temporary = _path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            if (File.Exists(_path) && (File.GetAttributes(_path) & FileAttributes.ReparsePoint) != 0) return false;
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                JsonSerializer.Serialize(stream, RunnerInsights.Sanitize(rows).Take(RunnerInsights.SessionLimit).ToArray());
            File.Move(temporary, _path, overwrite: true);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
        finally
        {
            try { File.Delete(temporary); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }

    internal bool Clear()
    {
        try
        {
            var directory = Path.GetDirectoryName(_path)!;
            if (Directory.Exists(directory))
                foreach (var candidate in Directory.EnumerateFiles(directory, "runner-sessions.json.*.tmp"))
                {
                    var name = Path.GetFileName(candidate);
                    const string prefix = "runner-sessions.json.";
                    if (name.Length == prefix.Length + 32 + 4 &&
                        Guid.TryParseExact(name.AsSpan(prefix.Length, 32), "N", out _))
                        File.Delete(candidate);
                }
            File.Delete(_path);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }
}
