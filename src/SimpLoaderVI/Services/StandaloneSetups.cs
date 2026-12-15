// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

/// <summary>Versioned settings adapters only. Never copies saves/mods, downloads code or starts a runner.</summary>
public static class StandaloneSetups
{
    public sealed record Backup(string File, string Target, byte[]? Before, string BeforeHash, string AfterHash);
    public sealed record Journal(int Format, string Runner, List<Backup> Files, bool Committed);
    private const int MaxFile = 1048576;
    private static readonly UTF8Encoding Utf8 = new(false, true);
    public static string[] Fields(string runner) => runner switch
    {
        "darner" => new[] { "DARNER_MENU_DLSS", "DARNER_MENU_FRAMEGEN", "DARNER_MENU_FG_TYPE", "DARNER_MFG_UNLOCKER", "DARNER_MENU_FPS", "DARNER_REFLEX", "DARNER_FPS_LINE", "DARNER_PANEL", "DARNER_FULLSCREEN", "DARNER_MOUSE_CAPTURE", "DARNER_MNK", "DARNER_MENU_CONSOLE", "DARNER_DLSS_PRESET", "DARNER_TEXTURE_QUALITY", "DARNER_MENU_S_RES", "DARNER_MENU_S_OUT", "DARNER_MENU_RES", "DARNER_ASPECT" }.Concat(NvOtherSettings.All.Select(x => x.Key)).Distinct().Select(k => "darner-settings.txt/" + k).ToArray(),
        "revictory" => ReVIctorySettings.All.Select(x => x.File + "/" + x.Key).Distinct().ToArray(),
        _ => throw new InvalidDataException("Unsupported standalone runner.")
    };
    public static void Validate(StandaloneSetup setup)
    {
        if (setup.Format != 1 || setup.Values == null || setup.Values.Count > 500) throw new InvalidDataException("Unsupported setup format or setting count.");
        var allowed = Fields(setup.Runner).ToHashSet(StringComparer.Ordinal);
        long bytes = 0;
        foreach (var value in setup.Values)
        {
            if (!allowed.Contains(value.Key) || value.Value is { Length: > 32767 } || value.Value?.IndexOfAny(['\r', '\n', '\0']) >= 0) throw new InvalidDataException("The setup contains an unsupported key or value.");
            try { bytes += value.Value == null ? 0 : Utf8.GetByteCount(value.Value); }
            catch (EncoderFallbackException ex) { throw new InvalidDataException("Invalid setup text.", ex); }
        }
        if (bytes > 524288) throw new InvalidDataException("Setup settings exceed their size limit.");
    }
    private static void CheckTargets(string runner, IReadOnlyDictionary<string, string> paths)
    {
        var files = Fields(runner).Select(k => k.Split('/')[0]).Distinct().ToHashSet();
        if (!files.SetEquals(paths.Keys)) throw new InvalidDataException("Settings targets do not match this adapter.");
        foreach (var path in paths.Values)
        {
            if (!Path.IsPathFullyQualified(path) || Directory.Exists(path) || SafeStorage.HasReparsePoint(path)) throw new IOException("Invalid or linked settings path refused.");
            var parent = Path.GetDirectoryName(Path.GetFullPath(path))!;
            if (!new[] { ".txt", ".ini" }.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase)) throw new IOException("Only text/INI settings files are supported.");
            if (!Directory.Exists(parent) || SafeStorage.ProblemWithRegisteredDataFolder(parent) != null) throw new IOException("Choose a dedicated, existing settings folder outside protected locations.");
        }
    }
    private static byte[]? Read(string path)
    {
        if (SafeStorage.HasReparsePoint(path) || Directory.Exists(path)) throw new IOException("Linked or invalid settings file refused.");
        if (!File.Exists(path)) return null;
        using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (file.Length > MaxFile) throw new IOException("Settings file exceeds 1 MiB.");
        using var buffer = new MemoryStream(); file.CopyTo(buffer); if (buffer.Length > MaxFile) throw new IOException("Settings file grew beyond its limit.");
        return buffer.ToArray();
    }
    private static string Text(byte[]? bytes)
    {
        try { var text = bytes == null ? "" : Utf8.GetString(bytes).TrimStart('\uFEFF'); if (text.Contains('\0')) throw new InvalidDataException("Binary settings files are not supported."); return text; }
        catch (DecoderFallbackException ex) { throw new InvalidDataException("Only UTF-8 settings files are supported; original kept.", ex); }
    }
    private static string? Value(string text, string key)
    {
        string? value = null;
        foreach (var line in text.Replace("\r\n", "\n").Split('\n')) { var eq = line.IndexOf('='); if (eq > 0 && line[..eq].Trim() == key) value = line[(eq + 1)..]; }
        return value;
    }
    public static StandaloneSetup Capture(string runner, IReadOnlyDictionary<string, string> paths)
    {
        CheckTargets(runner, paths);
        var source = paths.ToDictionary(x => x.Key, x => Text(Read(x.Value)));
        var setup = new StandaloneSetup { Runner = runner };
        foreach (var field in Fields(runner)) { var parts = field.Split('/'); setup.Values[field] = Value(source[parts[0]], parts[1]); }
        Validate(setup); return setup;
    }
    public static List<string> Preview(StandaloneSetup setup, IReadOnlyDictionary<string, string> paths) =>
        Preview(setup, paths, out _);

    public static List<string> Preview(StandaloneSetup setup, IReadOnlyDictionary<string, string> paths, out Dictionary<string, string> fingerprints)
    {
        Validate(setup); CheckTargets(setup.Runner, paths);
        var files = paths.ToDictionary(x => x.Key, x => Read(x.Value));
        fingerprints = files.ToDictionary(x => x.Key, x => Hash(x.Value));
        var text = files.ToDictionary(x => x.Key, x => Text(x.Value));
        var current = setup.Values.Keys.ToDictionary(key => key, key =>
        {
            var parts = key.Split('/');
            return Value(text[parts[0]], parts[1]);
        });
        return setup.Values.Where(x => current[x.Key] != x.Value).Select(x => x.Key + ": " + (current[x.Key] ?? "(runner default)") + " → " + (x.Value ?? "(runner default)")).ToList();
    }
    private static byte[] Rewrite(byte[]? original, Dictionary<string, string?> wanted)
    {
        var text = Text(original); var newline = text.Contains("\r\n") ? "\r\n" : "\n";
        var lines = text.Replace("\r\n", "\n").Split('\n').ToList(); if (lines.Count > 0 && lines[^1] == "") lines.RemoveAt(lines.Count - 1);
        var seen = new HashSet<string>(); var result = new List<string>();
        foreach (var line in lines)
        {
            var eq = line.IndexOf('='); var key = eq > 0 ? line[..eq].Trim() : "";
            if (!wanted.TryGetValue(key, out var value)) { result.Add(line); continue; }
            seen.Add(key); if (value != null) result.Add(key + "=" + value);
        }
        foreach (var value in wanted) if (!seen.Contains(value.Key) && value.Value != null) result.Add(value.Key + "=" + value.Value);
        var rewritten = Utf8.GetBytes(string.Join(newline, result) + (result.Count == 0 ? "" : newline));
        return original is [0xEF, 0xBB, 0xBF, ..] ? new byte[] { 0xEF, 0xBB, 0xBF }.Concat(rewritten).ToArray() : rewritten;
    }
    private static string Hash(byte[]? bytes) => bytes == null ? "missing" : Convert.ToHexString(SHA256.HashData(bytes));
    private static string JournalPath(string root) => Path.Combine(root, "settings-undo.json");
    private static void WriteJournal(string root, Journal journal)
    {
        if (SafeStorage.HasReparsePoint(root) || SafeStorage.HasReparsePoint(JournalPath(root))) throw new IOException("Linked recovery path refused.");
        Directory.CreateDirectory(root); SettingsTransaction.AtomicWrite(JournalPath(root), JsonSerializer.SerializeToUtf8Bytes(journal));
    }
    private static Journal? ReadJournal(string runner, IReadOnlyDictionary<string, string> paths, string root)
    {
        var path = JournalPath(root); if (!File.Exists(path)) return null;
        if (SafeStorage.HasReparsePoint(root) || SafeStorage.HasReparsePoint(path) || new FileInfo(path).Length > 4 * MaxFile) throw new IOException("Invalid recovery journal.");
        var journal = JsonSerializer.Deserialize<Journal>(File.ReadAllText(path)) ?? throw new InvalidDataException("Invalid recovery data.");
        if (journal.Format != 1 || journal.Runner != runner || journal.Files == null || journal.Files.Count > paths.Count || journal.Files.Select(x => x?.File).Distinct().Count() != journal.Files.Count ||
            journal.Files.Any(x => x == null || x.File == null || x.Target == null || !paths.TryGetValue(x.File, out var target) || !string.Equals(Path.GetFullPath(target), x.Target, StringComparison.OrdinalIgnoreCase) || x.Before?.Length > MaxFile || x.BeforeHash != Hash(x.Before) || !DownloadService.IsSha256(x.AfterHash)))
            throw new InvalidDataException("Unsupported or mismatched recovery data. Original kept.");
        return journal;
    }
    public static bool HasUndo(string runner, IReadOnlyDictionary<string, string> paths, string root) => ReadJournal(runner, paths, root) != null;
    /// <summary>Ordinary saves use a separate recovery root, preserving named-setup Undo records.</summary>
    public static int Save(StandaloneSetup setup, IReadOnlyDictionary<string, string> paths, string root, Action<int>? beforeWrite = null)
    {
        Validate(setup); CheckTargets(setup.Runner, paths);
        RecoverPendingSave(setup.Runner, paths, root);
        return Apply(setup, paths, root, beforeWrite);
    }
    public static void RecoverPendingSave(string runner, IReadOnlyDictionary<string, string> paths, string root)
    {
        if (ReadJournal(runner, paths, root) is { Committed: false }) Undo(runner, paths, root);
    }
    public static int Apply(StandaloneSetup setup, IReadOnlyDictionary<string, string> paths, string root, Action<int>? beforeWrite = null, IReadOnlyDictionary<string, string>? expected = null)
    {
        Validate(setup); CheckTargets(setup.Runner, paths);
        root = SafeStorage.Normalize(root);
        if (paths.Values.Any(p => root.StartsWith(Path.GetDirectoryName(Path.GetFullPath(p))! + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) || string.Equals(root, Path.GetDirectoryName(Path.GetFullPath(p)), StringComparison.OrdinalIgnoreCase))) throw new IOException("Recovery data must be outside runner settings folders.");
        if (ReadJournal(setup.Runner, paths, root) is { Committed: false }) throw new IOException("Recover the interrupted setup change before applying another setup.");
        var changes = new List<(Backup Backup, byte[] After)>();
        foreach (var file in paths)
        {
            var wanted = setup.Values.Where(x => x.Key.StartsWith(file.Key + "/", StringComparison.Ordinal)).ToDictionary(x => x.Key[(file.Key.Length + 1)..], x => x.Value);
            if (wanted.Count == 0 && expected == null) continue;
            var before = Read(file.Value);
            if (expected != null && (!expected.TryGetValue(file.Key, out var fingerprint) || fingerprint != Hash(before)))
                throw new IOException("Runner settings changed after preview. Review again before applying.");
            if (wanted.Count == 0) continue;
            var text = Text(before);
            wanted = wanted.Where(x => Value(text, x.Key) != x.Value).ToDictionary(x => x.Key, x => x.Value);
            if (wanted.Count == 0) continue;
            var after = Rewrite(before, wanted);
            if (before == null && after.Length == 0 || before != null && before.SequenceEqual(after)) continue;
            if (after.Length > MaxFile) throw new IOException("Resulting settings file exceeds 1 MiB; originals were kept.");
            changes.Add((new(file.Key, Path.GetFullPath(file.Value), before, Hash(before), Hash(after)), after));
        }
        if (changes.Count == 0) return 0;
        var journal = new Journal(1, setup.Runner, changes.Select(x => x.Backup).ToList(), false); WriteJournal(root, journal);
        try
        {
            for (var i = 0; i < changes.Count; i++)
            {
                beforeWrite?.Invoke(i); CheckTargets(setup.Runner, paths);
                var change = changes[i]; if (Hash(Read(change.Backup.Target)) != Hash(change.Backup.Before)) throw new IOException("Settings changed outside the launcher. Review again.");
                SettingsTransaction.AtomicWrite(change.Backup.Target, change.After);
            }
            WriteJournal(root, journal with { Committed = true }); return changes.Count;
        }
        catch (Exception original)
        {
            try { Undo(setup.Runner, paths, root); }
            catch (Exception recovery) { throw new IOException("Settings change interrupted. Recovery data was kept; resolve the conflict and use Undo. " + recovery.Message, original); }
            throw;
        }
    }
    public static void KeepCurrent(string runner, IReadOnlyDictionary<string, string> paths, string root)
    {
        CheckTargets(runner, paths);
        if (ReadJournal(runner, paths, root) == null) throw new IOException("No recovery record is available.");
        if (Directory.EnumerateFiles(root, "settings-undo-retained-*.json").Take(5).Count() >= 5) throw new IOException("Five recovery records are already retained. Open the backup folder to review them before retaining another.");
        File.Move(JournalPath(root), Path.Combine(root, "settings-undo-retained-" + Guid.NewGuid().ToString("N") + ".json"));
    }
    public static void Undo(string runner, IReadOnlyDictionary<string, string> paths, string root)
    {
        CheckTargets(runner, paths); var journal = ReadJournal(runner, paths, root) ?? throw new IOException("No settings change is available to undo.");
        foreach (var file in journal.Files) { var hash = Hash(Read(file.Target)); if (hash != file.AfterHash && hash != Hash(file.Before)) throw new IOException("Settings changed after this setup was applied. Recovery will not overwrite those edits."); }
        foreach (var file in journal.Files)
        {
            CheckTargets(runner, paths); var hash = Hash(Read(file.Target)); if (hash == Hash(file.Before)) continue;
            if (hash != file.AfterHash) throw new IOException("Settings changed during recovery; original recovery record kept.");
            if (file.Before == null) SafeStorage.DeleteGameData(file.Target, [Path.GetDirectoryName(file.Target)!]); else SettingsTransaction.AtomicWrite(file.Target, file.Before);
        }
        File.Delete(JournalPath(root));
    }
}
