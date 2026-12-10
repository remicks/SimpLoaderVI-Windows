// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

/// <summary>Named enablement states. Moves preserve files; verified backups and a durable journal precede any move.</summary>
public static class ModSets
{
    public sealed record Journal(int Format, string Folder, Dictionary<string, bool> Before, bool Committed);
    public const int MaxItems = 500;
    private static string JournalFile(string root) => Path.Combine(root, "mod-set-undo.json");
    private static void CheckNames(IEnumerable<string> names)
    {
        var list = names.ToArray();
        if (list.Length > MaxItems || list.Distinct(StringComparer.OrdinalIgnoreCase).Count() != list.Length || list.Any(n => string.IsNullOrWhiteSpace(n) || n.Length > 255 || n is "." or ".." || n.EndsWith('.') || n.EndsWith(' ') || n.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || n != Path.GetFileName(n)))
            throw new InvalidDataException("Invalid, duplicate or excessive mod names. No mods were changed.");
    }
    public static void Validate(NamedModSet set)
    {
        if (!Guid.TryParseExact(set.Id, "N", out _) || string.IsNullOrWhiteSpace(set.Name) || set.Name.Length > 80 || set.Name.Any(char.IsControl) || string.IsNullOrWhiteSpace(set.RunnerKey) || set.RunnerKey.Length > 200 || set.States == null)
            throw new InvalidDataException("Invalid mod set.");
        CheckNames(set.States.Keys);
    }
    private static string CheckRoot(string mods, IReadOnlyList<string>? homes)
    {
        if (SafeStorage.ProblemWithModFolder(mods) is { } overlap) throw new InvalidOperationException(overlap);
        mods = SafeStorage.Normalize(mods);
        foreach (var path in new[] { mods, mods + ".disabled" })
        {
            if (SafeStorage.ProblemWithGameDataDelete(path, homes) is { } problem) throw new InvalidOperationException(problem);
            if (SafeStorage.HasReparsePoint(path) || File.Exists(path)) throw new IOException("Linked or invalid mod folder refused.");
        }
        return mods;
    }
    public static Dictionary<string, bool> Scan(string mods, IReadOnlyList<string>? homes = null)
    {
        mods = CheckRoot(mods, homes);
        var result = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        foreach (var enabled in new[] { true, false })
        {
            var folder = enabled ? mods : mods + ".disabled";
            if (!Directory.Exists(folder)) continue;
            foreach (var path in Directory.EnumerateFileSystemEntries(folder).Take(MaxItems + 1))
            {
                var name = Path.GetFileName(path);
                if (SafeStorage.HasReparsePoint(path)) throw new IOException("Linked mod items cannot be captured in a set.");
                if (!result.TryAdd(name, enabled)) throw new IOException("The same mod exists in both enabled and disabled folders: " + name);
            }
        }
        CheckNames(result.Keys); return result;
    }
    public static List<string> Preview(NamedModSet set, Dictionary<string, bool> current)
    {
        Validate(set); CheckNames(current.Keys);
        var wanted = new Dictionary<string, bool>(set.States, StringComparer.OrdinalIgnoreCase);
        var missing = wanted.Keys.Where(n => !current.ContainsKey(n)).ToArray();
        if (missing.Length > 0) throw new IOException("This set refers to missing mods. Recreate it after reviewing: " + string.Join(", ", missing));
        return wanted.Where(x => current[x.Key] != x.Value).Select(x => (x.Value ? "Enable: " : "Disable: ") + x.Key)
            .Concat(current.Keys.Where(n => !wanted.ContainsKey(n)).Select(n => "Keep newly added mod unchanged: " + n)).ToList();
    }
    private static Journal? ReadJournal(string mods, string root)
    {
        var path = JournalFile(root); if (!File.Exists(path)) return null;
        if (SafeStorage.HasReparsePoint(root) || SafeStorage.HasReparsePoint(path) || new FileInfo(path).Length > 262144) throw new IOException("Invalid or linked mod recovery journal.");
        var entry = JsonSerializer.Deserialize<Journal>(File.ReadAllText(path)) ?? throw new InvalidDataException("Invalid mod recovery journal.");
        if (entry.Format != 1 || !string.Equals(entry.Folder, mods, StringComparison.OrdinalIgnoreCase) || entry.Before == null) throw new InvalidDataException("Unknown or mismatched mod recovery journal. Original kept.");
        CheckNames(entry.Before.Keys); return entry;
    }
    public static bool HasUndo(string mods, string root) => ReadJournal(SafeStorage.Normalize(mods), root) != null;
    private static void WriteJournal(string root, Journal entry)
    {
        if (SafeStorage.HasReparsePoint(root) || SafeStorage.HasReparsePoint(JournalFile(root))) throw new IOException("Linked recovery path refused.");
        Directory.CreateDirectory(root); SettingsTransaction.AtomicWrite(JournalFile(root), JsonSerializer.SerializeToUtf8Bytes(entry));
    }
    private static void Move(string mods, string name, bool enabled, IReadOnlyList<string>? homes)
    {
        CheckRoot(mods, homes);
        if (SafeStorage.HasReparsePoint(Path.Combine(enabled ? mods + ".disabled" : mods, name))) throw new IOException("Linked mod refused.");
        SimpLoaderVI.MainWindow.SetModEnabled(mods, name, enabled, homes);
    }
    public static int Apply(string mods, NamedModSet set, string root, IReadOnlyList<string>? homes = null, CancellationToken ct = default,
        int keep = 5, long budget = 0, Action<int>? beforeMove = null, Action<string>? warning = null)
    {
        mods = CheckRoot(mods, homes); root = SafeStorage.Normalize(root); Validate(set);
        if (new[] { mods, mods + ".disabled" }.Any(source => string.Equals(root, source, StringComparison.OrdinalIgnoreCase) || root.StartsWith(source + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)))
            throw new IOException("Recovery data must be outside the mod folders.");
        if (ReadJournal(mods, root) is { Committed: false }) throw new IOException("An interrupted change needs Undo/recovery before applying another set.");
        var before = Scan(mods, homes); _ = Preview(set, before);
        var changes = set.States.Where(x => before[x.Key] != x.Value).ToArray();
        if (changes.Length == 0) return 0;
        // Only the mods this set moves are backed up: the others stay where they are. Moving between the two sibling
        // folders is a rename, and the journal below is what Undo uses; the copies are the safety net behind it.
        var disabling = changes.Where(x => !x.Value).Select(x => x.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var enabling = changes.Where(x => x.Value).Select(x => x.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        string? onBackup = null, offBackup = null;
        if (disabling.Count > 0)
            onBackup = FolderSnapshots.Create(mods, Path.Combine(root, "enabled"), $"Before mod set {set.Name} ({disabling.Count} mod(s) it disables)", ct, OnlyItems(disabling));
        if (enabling.Count > 0)
            offBackup = FolderSnapshots.Create(mods + ".disabled", Path.Combine(root, "disabled"), $"Before mod set {set.Name} ({enabling.Count} mod(s) it enables)", ct, OnlyItems(enabling));
        ct.ThrowIfCancellationRequested();
        var current = Scan(mods, homes);
        if (current.Count != before.Count || before.Any(x => !current.TryGetValue(x.Key, out var value) || value != x.Value)) throw new IOException("Mods changed while the backup was being made. Review again.");
        var journal = new Journal(1, mods, changes.ToDictionary(x => x.Key, x => before[x.Key], StringComparer.OrdinalIgnoreCase), false); WriteJournal(root, journal);
        try
        {
            for (var i = 0; i < changes.Length; i++) { ct.ThrowIfCancellationRequested(); beforeMove?.Invoke(i); Move(mods, changes[i].Key, changes[i].Value, homes); }
            WriteJournal(root, journal with { Committed = true });
        }
        catch (Exception original)
        {
            try { Undo(mods, root, homes); }
            catch (Exception recovery) { throw new IOException("Mod set interrupted; recovery information and verified backups were kept. Use Undo last change after resolving the problem. " + recovery.Message, original); }
            throw;
        }
        // Retention failures cannot turn a committed file move into a failed operation.
        try
        {
            foreach (var issue in FolderSnapshots.Prune(Path.Combine(root, "enabled"), keep, budget, onBackup).Concat(FolderSnapshots.Prune(Path.Combine(root, "disabled"), keep, budget, offBackup))) warning?.Invoke(issue);
        }
        catch (Exception ex) { warning?.Invoke("Backup retention needs attention: " + ex.Message); }
        return changes.Length;
    }
    /// <summary>A snapshot filter that keeps only the named top-level items (and everything inside them).</summary>
    internal static Func<string, bool> OnlyItems(IReadOnlySet<string> names) => relative =>
    {
        var cut = relative.IndexOfAny([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar]);
        return !names.Contains(cut < 0 ? relative : relative[..cut]);
    };

    public static void Undo(string mods, string root, IReadOnlyList<string>? homes = null)
    {
        mods = CheckRoot(mods, homes); var journal = ReadJournal(mods, root) ?? throw new IOException("No mod-set change is available to undo.");
        var current = Scan(mods, homes); CheckNames(journal.Before.Keys);
        if (journal.Before.Keys.Any(n => !current.ContainsKey(n))) throw new IOException("A mod from the recovery record is missing. Original recovery information and backups were kept.");
        foreach (var state in journal.Before) if (current[state.Key] != state.Value) Move(mods, state.Key, state.Value, homes);
        if (SafeStorage.HasReparsePoint(JournalFile(root))) throw new IOException("Linked journal refused.");
        File.Delete(JournalFile(root));
    }
}
