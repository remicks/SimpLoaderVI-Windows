// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

/// <summary>Recoverable settings import: both original files remain available until both replacements are committed.</summary>
public static class SettingsTransaction
{
    private const string WorkName = "settings-import-pending";
    private const string Owner = "SimpLoaderVI settings import v1";
    private sealed class Journal
    {
        public int Format { get; set; }
        public bool Committed { get; set; }
        public List<string> Files { get; set; } = [];
        public List<string> OriginallyPresent { get; set; } = [];
    }
    private static readonly string[] Allowed = ["config.json", "launch-options.json", "game-library.json"];
    public static bool HasPending(string root) => Directory.Exists(Path.Combine(root, WorkName));

    private sealed class Lease(Mutex mutex) : IDisposable
    {
        public void Dispose() { mutex.ReleaseMutex(); mutex.Dispose(); }
    }
    public static IDisposable? TryEnter(string root)
    {
        var key = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Path.GetFullPath(root).ToUpperInvariant())))[..24];
        Mutex mutex;
        try { mutex = new Mutex(false, @"Local\SimpLoaderVI.Settings." + key); }
        catch (UnauthorizedAccessException) { return null; }
        try { if (mutex.WaitOne(0)) return new Lease(mutex); }
        catch (AbandonedMutexException) { return new Lease(mutex); }
        mutex.Dispose(); return null;
    }

    public static void AtomicWrite(string path, byte[] bytes, bool overwrite = true)
    {
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            { stream.Write(bytes); stream.Flush(true); }
            File.Move(temp, path, overwrite);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }

    /// <summary>Returns a problem instead of overwriting unreadable recovery state.</summary>
    public static string? Recover(string root)
    {
        using var lease = TryEnter(root);
        if (lease == null) return "Settings are being changed by another window. Restart after it finishes.";
        var work = Path.Combine(root, WorkName);
        if (!Directory.Exists(work)) return null;
        try
        {
            if (SafeStorage.HasReparsePoint(work)) throw new IOException("The import recovery folder is linked.");
            if (!Directory.EnumerateFileSystemEntries(work).Any()) { SafeStorage.DeleteOwnedDirectory(work, root); return null; }
            if (!File.Exists(Path.Combine(work, "owner.txt")) || File.ReadAllText(Path.Combine(work, "owner.txt")) != Owner)
                throw new IOException("The recovery folder is not marked as this app's import staging. Its files were kept.");
            var journalFile = Path.Combine(work, "journal.json");
            // No journal means preparation never reached a destructive step; originals have not changed.
            if (!File.Exists(journalFile)) { SafeStorage.DeleteOwnedDirectory(work, root); return null; }
            var journal = JsonSerializer.Deserialize<Journal>(File.ReadAllText(journalFile)) ?? throw new IOException("The import journal is empty.");
            if (journal.Format != 1 || journal.Files == null || journal.OriginallyPresent == null || (journal.Files.Count < 1 || journal.Files.Count > Allowed.Length)
                || !journal.Files.Contains("config.json") || journal.Files.Distinct().Count() != journal.Files.Count || journal.Files.Any(n => !Allowed.Contains(n))
                || journal.OriginallyPresent.Any(n => !journal.Files.Contains(n))) throw new IOException("The import journal is invalid.");
            if (!journal.Committed)
            {
                foreach (var name in journal.Files)
                {
                    var target = Path.Combine(root, name);
                    if (SafeStorage.HasReparsePoint(target)) throw new IOException("A settings file is linked.");
                    if (journal.OriginallyPresent.Contains(name)) AtomicWrite(target, File.ReadAllBytes(Path.Combine(work, name + ".before")));
                    else if (File.Exists(target)) File.Delete(target);
                }
            }
            SafeStorage.DeleteOwnedDirectory(work, root);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException)
        { return "Settings import recovery could not finish. Keep " + work + ". " + ex.Message; }
    }

    public static void Commit(string root, AppConfig config, string? launchJson, string? libraryJson = null)
    {
        using var lease = TryEnter(root);
        if (lease == null) throw new IOException("Settings are being changed by another window.");
        Directory.CreateDirectory(root);
        if (SafeStorage.HasReparsePoint(root)) throw new IOException("Linked settings folder refused.");
        if (Recover(root) is { } recovery) throw new IOException(recovery);
        var work = Path.Combine(root, WorkName);
        Directory.CreateDirectory(work);
        AtomicWrite(Path.Combine(work, "owner.txt"), System.Text.Encoding.UTF8.GetBytes(Owner));
        var journal = new Journal { Format = 1, Files = ["config.json", .. launchJson == null ? Array.Empty<string>() : new[] { "launch-options.json" }, .. libraryJson == null ? Array.Empty<string>() : new[] { "game-library.json" }] };
        var marked = false;
        try
        {
            foreach (var name in journal.Files)
            {
                var target = Path.Combine(root, name);
                if (SafeStorage.HasReparsePoint(target)) throw new IOException("Linked settings file refused.");
                if (File.Exists(target))
                {
                    AtomicWrite(Path.Combine(work, name + ".before"), File.ReadAllBytes(target));
                    journal.OriginallyPresent.Add(name);
                }
                var bytes = name == "config.json" ? JsonSerializer.SerializeToUtf8Bytes(config, new JsonSerializerOptions { WriteIndented = true })
                    : System.Text.Encoding.UTF8.GetBytes(name == "launch-options.json" ? launchJson! : libraryJson!);
                using (JsonDocument.Parse(bytes)) { }
                AtomicWrite(Path.Combine(work, name + ".after"), bytes);
            }
            var journalFile = Path.Combine(work, "journal.json");
            AtomicWrite(journalFile, JsonSerializer.SerializeToUtf8Bytes(journal)); marked = true;
            foreach (var name in journal.Files) AtomicWrite(Path.Combine(root, name), File.ReadAllBytes(Path.Combine(work, name + ".after")));
            journal.Committed = true;
            AtomicWrite(journalFile, JsonSerializer.SerializeToUtf8Bytes(journal));
        }
        catch
        {
            if (marked && Recover(root) is { } problem) throw new IOException(problem);
            if (!marked) { try { SafeStorage.DeleteOwnedDirectory(work, root); } catch (IOException) { } }
            throw;
        }
        // A failed cleanup is harmless: startup sees Committed and only removes staging.
        _ = Recover(root);
    }
}
