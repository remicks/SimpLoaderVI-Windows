// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text;
using System.Text.Json;

namespace SimpLoaderVI.Services;

public sealed record OperationResult(Guid Id, string Name, string State, DateTime StartedUtc, double Seconds, string Detail)
{
    public override string ToString() => $"{StartedUtc.ToLocalTime():g} | {Name} | {State} | {Seconds:0.#}s";
}
/// <summary>Bounded local metadata only. Arguments, environment values and retry callbacks are never persisted.</summary>
public sealed class OperationHistory
{
    private sealed record Document(int Format, List<OperationResult> Entries);
    public const int Limit = 100;
    public List<OperationResult> Entries { get; private set; } = [];
    /// <summary>Why the file could not be read; history then stays in memory and the file is never overwritten.</summary>
    public string? Problem { get; private set; }
    /// <summary>Why the last write failed. Unlike <see cref="Problem"/> it does not stop later writes (a busy or locked file is retried).</summary>
    public string? LastSaveError { get; private set; }
    private readonly string _path;
    public OperationHistory(string path)
    {
        _path = Path.GetFullPath(path);
        try
        {
            if (!File.Exists(_path)) return;
            if (SafeStorage.HasReparsePoint(_path) || new FileInfo(_path).Length > 262144) throw new InvalidDataException("Invalid or linked operation history. Original file kept.");
            Entries = Parse(File.ReadAllText(_path));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException) { Problem = ex.Message; }
    }
    public static List<OperationResult> Parse(string json)
    {
        if (json.Length > 262144) throw new InvalidDataException("Operation history exceeds its limit.");
        var document = JsonSerializer.Deserialize<Document>(json) ?? throw new InvalidDataException("Empty history.");
        if (document.Format != 1 || document.Entries == null || document.Entries.Count > Limit || document.Entries.Select(x => x?.Id).Distinct().Count() != document.Entries.Count ||
            document.Entries.Any(x => x == null || x.Id == Guid.Empty || x.Name == null || x.Name.Length > 160 || x.Detail == null || x.Detail.Length > 1000 || x.State is not ("Succeeded" or "Failed" or "Cancelled" or "Not applied") || !double.IsFinite(x.Seconds) || x.Seconds < 0 || x.Seconds > 31536000))
            throw new InvalidDataException("Unsupported or invalid history. Original file kept.");
        return document.Entries;
    }
    public void Append(OperationResult entry)
    {
        string Clean(string text, int limit) { var safe = Redact.Text(text).Replace('\r', ' ').Replace('\n', ' '); return safe[..Math.Min(limit, safe.Length)]; }
        entry = entry with { Name = Clean(entry.Name, 160), Detail = Clean(entry.Detail, 1000), Seconds = Math.Clamp(entry.Seconds, 0, 31536000) };
        Entries.Insert(0, entry); if (Entries.Count > Limit) Entries.RemoveRange(Limit, Entries.Count - Limit);
        Persist();
    }
    public void Clear() { Entries.Clear(); Persist(); }
    private void Persist()
    {
        if (Problem != null) return;
        try
        {
            var root = Path.GetDirectoryName(_path)!;
            using var lease = SettingsTransaction.TryEnter(root);
            if (lease == null) throw new IOException("Settings are busy; operation history is kept in memory for this session.");
            if (SafeStorage.HasReparsePoint(root) || SafeStorage.HasReparsePoint(_path)) throw new IOException("Linked history refused.");
            var json = JsonSerializer.Serialize(new Document(1, Entries)); _ = Parse(json);
            Directory.CreateDirectory(root); SettingsTransaction.AtomicWrite(_path, Encoding.UTF8.GetBytes(json));
            LastSaveError = null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException) { LastSaveError = ex.Message; }
    }
}

/// <summary>Session-only retry recipe; rechecks its original definition immediately before invoking work.</summary>
public sealed class OperationRetry(Func<string> definition, string expected, Func<Task> run)
{
    public string? Problem
    {
        get
        {
            try { return definition() == expected ? null : "The entry or destination changed. Start a new operation from its page after review."; }
            catch (Exception ex) { return "Could not validate retry: " + ex.Message; }
        }
    }
    public Task RunAsync()
    {
        if (Problem is { } problem) throw new InvalidOperationException(problem);
        return run();
    }
}
