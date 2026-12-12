using System.IO;
using SimpLoaderVI.Services;

// Save titles and rotating save backups (SaveBackups), on disposable fixtures under the given root only.
internal static class SaveBackupChecks
{
    public static void Run(string root, Action<bool, string> check, Action<Action, Type, string> throws)
    {
        var home = Path.Combine(root, "backup-home");
        var data = Path.Combine(home, "data");
        var homes = new[] { home };
        var savesA = Path.Combine(data, "TITLE_A", "saves");
        var savesB = Path.Combine(data, "TITLE_B", "saves");
        Write(Path.Combine(savesA, "slot1", "game.sav"), "A-original");
        Write(Path.Combine(savesB, "game.sav"), "B-original");
        Directory.CreateDirectory(Path.Combine(data, "NO_SAVES_HERE"));
        Directory.SetLastWriteTimeUtc(savesA, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Directory.SetLastWriteTimeUtc(savesB, new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc));

        // ---- Title selection ----
        var titles = SaveBackups.FindTitles(data);
        check(titles.Select(t => t.TitleId).SequenceEqual(new[] { "TITLE_B", "TITLE_A" }), "Titles must be listed newest first, and only those with a saves folder.");
        check(SaveBackups.ChooseDefault(titles, null)?.TitleId == "TITLE_B", "Without a choice the newest title must be used.");
        check(SaveBackups.ChooseDefault(titles, "title_a")?.TitleId == "TITLE_A", "The remembered title must be used (case does not matter).");
        check(SaveBackups.ChooseDefault(titles, "GONE")?.TitleId == "TITLE_B", "A remembered title that is gone must fall back to the newest.");
        check(SaveBackups.FindTitles(Path.Combine(root, "missing")).Count == 0 && SaveBackups.ChooseDefault(new List<SaveBackups.SaveTitle>(), "x") == null,
            "A missing data folder must list no titles.");

        // ---- Backup names ----
        check(SaveBackups.TryParseStamp("saves.bak-20261205-002109", out var stamp) && stamp == new DateTime(2026, 12, 5, 0, 21, 9), "A backup name must give its time.");
        check(SaveBackups.TryParseStamp("saves.bak-20261205-002109-3", out _), "A numbered backup name must be recognised.");
        check(!SaveBackups.TryParseStamp("saves.bak-20261205-002109.tmp-1a2b3c4d", out _) && !SaveBackups.TryParseStamp("saves.bak-nope", out _) &&
              !SaveBackups.TryParseStamp("saves.old-1a2b3c4d", out _) && !SaveBackups.TryParseStamp("saves.bak-20261205-002109-", out _),
            "Temporary and unrelated folders must not count as backups.");

        // ---- Create ----
        var empty = Path.Combine(data, "TITLE_EMPTY", "saves");
        Directory.CreateDirectory(Path.Combine(empty, "only-folders"));
        check(SaveBackups.Create(empty, DateTime.Now) == null && SaveBackups.List(empty).Count == 0, "An empty saves folder must not be backed up.");

        var t0 = new DateTime(2026, 12, 1, 10, 0, 0);
        var first = SaveBackups.Create(savesA, t0)!;
        var same = SaveBackups.Create(savesA, t0)!;
        check(Path.GetFileName(first) == "saves.bak-20261201-100000" && Path.GetFileName(same) == "saves.bak-20261201-100000-2",
            "Backups made in the same second must get separate names.");
        check(File.ReadAllText(Path.Combine(first, "slot1", "game.sav")) == "A-original", "A backup must hold a full copy of the saves.");
        check(!Directory.EnumerateDirectories(Path.GetDirectoryName(savesA)!).Any(d => d.Contains(".tmp-")), "Creating a backup must not leave temporary folders.");

        // ---- Rotation ----
        var original = Path.Combine(Path.GetDirectoryName(savesA)!, SaveBackups.OriginalBackupName);
        SafeStorage.CopyTreeTo(savesA, original);
        Directory.SetLastWriteTime(original, new DateTime(2020, 1, 1));
        for (var i = 1; i <= 6; i++) SaveBackups.Create(savesA, t0.AddHours(i));
        check(SaveBackups.List(savesA).Count == 9, "All backups, including saves.old, must be listed before pruning.");
        var errors = SaveBackups.Prune(savesA, 5, homes: homes);
        var left = SaveBackups.List(savesA);
        check(errors.Count == 0 && left.Count(b => !b.IsOriginal) == 5 && left.Any(b => b.IsOriginal),
            "Pruning must keep the newest five timestamped backups and the original saves.old.");
        check(left.Where(b => !b.IsOriginal).Min(b => b.CreatedLocal) == t0.AddHours(2), "Pruning must remove the oldest backups first.");
        check(left.First().CreatedLocal == t0.AddHours(6) && left.Last().IsOriginal, "Backups must be listed newest first.");
        var oldest = left.Where(b => !b.IsOriginal).Last().Path;
        SaveBackups.Create(savesA, t0.AddHours(7));
        SaveBackups.Prune(savesA, 5, keepAlso: oldest, homes: homes);
        check(Directory.Exists(oldest) && SaveBackups.List(savesA).Count(b => !b.IsOriginal) == 6,
            "Pruning must keep the backup that was just restored, on top of the newest five, even when it is the oldest.");
        var refused = SaveBackups.Prune(savesA, 0, homes: new[] { Path.Combine(root, "elsewhere") });
        check(refused.Count == 6 && SaveBackups.List(savesA).Count == 7, "Pruning outside the game homes must be refused and reported, not thrown.");

        // ---- Restore ----
        Write(Path.Combine(savesA, "slot1", "game.sav"), "A-changed");
        Write(Path.Combine(savesA, "extra.sav"), "only-in-current");
        var before = SaveBackups.List(savesA).Count;
        var snapshot = SaveBackups.Restore(oldest, savesA, t0.AddDays(1));
        check(File.ReadAllText(Path.Combine(savesA, "slot1", "game.sav")) == "A-original" && !File.Exists(Path.Combine(savesA, "extra.sav")),
            "Restore must put the backup's saves in place, replacing the current folder completely.");
        check(Directory.Exists(oldest) && File.ReadAllText(Path.Combine(oldest, "slot1", "game.sav")) == "A-original", "Restore must keep the backup it used.");
        check(snapshot != null && File.ReadAllText(Path.Combine(snapshot, "slot1", "game.sav")) == "A-changed" && File.Exists(Path.Combine(snapshot, "extra.sav")),
            "Restore must back up the current saves first.");
        check(SaveBackups.List(savesA).Count == before + 1, "Restore must add exactly one backup.");
        check(!Directory.EnumerateDirectories(Path.GetDirectoryName(savesA)!).Any(d => d.Contains(".restore-") || d.Contains(".old-") || d.Contains(".tmp-")),
            "Restore must not leave staging folders.");

        throws(() => SaveBackups.Restore(SaveBackups.List(savesA)[0].Path, savesB, DateTime.Now), typeof(InvalidOperationException),
            "A backup of another title must not be restored into this one.");
        check(File.ReadAllText(Path.Combine(savesB, "game.sav")) == "B-original", "A refused restore must leave the saves as they were.");
        var hollow = Path.Combine(Path.GetDirectoryName(savesB)!, "saves.bak-20260101-000000");
        Directory.CreateDirectory(Path.Combine(hollow, "empty"));
        throws(() => SaveBackups.Restore(hollow, savesB, DateTime.Now), typeof(InvalidDataException), "An empty backup must not be restored.");
        check(File.ReadAllText(Path.Combine(savesB, "game.sav")) == "B-original" && SaveBackups.List(savesB).Count == 1,
            "A refused restore must not change the saves or make a backup.");
        throws(() => SaveBackups.Restore(Path.Combine(Path.GetDirectoryName(savesB)!, "saves.bak-missing"), savesB, DateTime.Now), typeof(DirectoryNotFoundException),
            "A missing backup must be reported.");

        // A title whose saves folder is gone can still be restored into (the folder is created by the swap).
        var gone = Path.Combine(data, "TITLE_A", "saves");
        SafeStorage.DeleteGameData(gone, homes);
        check(SaveBackups.Restore(oldest, gone, DateTime.Now) == null && File.ReadAllText(Path.Combine(gone, "slot1", "game.sav")) == "A-original",
            "Restore into a missing saves folder must work and make no snapshot.");

        // Saves a swap moved aside before it was interrupted are offered as a backup; an empty leftover is not.
        var swapTitle = Path.Combine(data, "TITLE_SWAP");
        Write(Path.Combine(swapTitle, "saves.old-1a2b3c4d", "game.sav"), "moved aside");
        Directory.CreateDirectory(Path.Combine(swapTitle, "saves.old-00ff00ff"));
        Directory.CreateDirectory(Path.Combine(swapTitle, "saves.own.old-1a2b3c4d", "x"));
        Write(Path.Combine(swapTitle, "saves.own.old-1a2b3c4d", "x", "g"), "x");
        var swapSaves = Path.Combine(swapTitle, "saves");
        var recovered = SaveBackups.List(swapSaves);
        check(recovered.Count == 1 && Path.GetFileName(recovered[0].Path) == "saves.old-1a2b3c4d" && !recovered[0].IsOriginal
              && !SaveBackups.IsInterruptedSwap("saves.old-1a2b3c4") && !SaveBackups.IsInterruptedSwap("saves.old-1a2b3c4z"),
            "Saves left aside by an interrupted swap must be listed as a backup.");
        check(SaveBackups.Restore(recovered[0].Path, swapSaves, DateTime.Now) == null && File.ReadAllText(Path.Combine(swapSaves, "game.sav")) == "moved aside",
            "Saves left aside by an interrupted swap must be restorable.");

        // ---- Kept (pinned) backups ----
        var savesK = Path.Combine(data, "TITLE_K", "saves");
        Write(Path.Combine(savesK, "game.sav"), "K");
        var p0 = new DateTime(2026, 12, 3, 9, 0, 0);
        for (var i = 0; i < 3; i++) SaveBackups.Create(savesK, p0.AddHours(i));
        var toKeep = SaveBackups.List(savesK).Last(b => !b.IsOriginal);
        var keptPath = SaveBackups.SetPinned(toKeep, true);
        check(Path.GetFileName(keptPath) == "saves.keep-20261203-090000" && !Directory.Exists(toKeep.Path), "Keeping a backup must rename it to saves.keep-.");
        var kept = SaveBackups.List(savesK).SingleOrDefault(b => b.IsPinned);
        check(kept != null && kept.CreatedLocal == p0, "A kept backup must still be listed, with its time.");
        check(SaveBackups.Prune(savesK, 0, homes: homes).Count == 0 && SaveBackups.List(savesK).Count == 1 && Directory.Exists(keptPath),
            "Pruning must never remove a kept backup.");
        var unkept = SaveBackups.SetPinned(kept!, false);
        check(Path.GetFileName(unkept) == "saves.bak-20261203-090000" && !SaveBackups.List(savesK).Single().IsPinned, "Stop keeping must give the normal name back.");
        SaveBackups.Prune(savesK, 0, homes: homes);
        check(SaveBackups.List(savesK).Count == 0, "A backup that is no longer kept must be pruned like the others.");
        var originalA = SaveBackups.List(savesA).FirstOrDefault(b => b.IsOriginal);
        if (originalA != null)
            throws(() => SaveBackups.SetPinned(originalA, true), typeof(InvalidOperationException), "The original backup must not be renamed.");

        // ---- Delete everything: the saves are copied out of the home folder first ----
        var deletedSaves = Path.Combine(root, "deleted-saves");
        Write(Path.Combine(home, "save-profiles", "Main", "profile.sav"), "profile");
        Write(Path.Combine(home, "cache", "big.bin"), "not a save");
        var keep = SaveBackups.SavesInHome(home);
        check(keep.Any(f => f.EndsWith(Path.Combine("TITLE_B", "saves"), StringComparison.OrdinalIgnoreCase))
              && keep.Any(f => f.EndsWith("save-profiles", StringComparison.OrdinalIgnoreCase))
              && !keep.Select(f => Path.GetRelativePath(home, f)).Any(f => f.StartsWith("cache", StringComparison.OrdinalIgnoreCase) || f.Contains("NO_SAVES_HERE", StringComparison.OrdinalIgnoreCase)),
            "The saves found before Delete everything must be the title saves and save profiles, nothing else.");
        var copied = SaveBackups.CopyBeforeDelete(home, deletedSaves, "darner", new DateTime(2026, 12, 12, 9, 30, 0));
        check(copied != null && Path.GetFileName(copied) == "darner-saves-20261212-093000"
              && File.ReadAllText(Path.Combine(copied, "data", "TITLE_B", "saves", "game.sav")) == File.ReadAllText(Path.Combine(savesB, "game.sav"))
              && File.Exists(Path.Combine(copied, "save-profiles", "Main", "profile.sav"))
              && !Directory.Exists(Path.Combine(copied, "cache")),
            "Delete everything must copy the saves, in the home folder's layout, and leave out the rest.");
        var second = SaveBackups.CopyBeforeDelete(home, deletedSaves, "darner", new DateTime(2026, 12, 12, 9, 30, 0));
        check(second != null && second != copied && Directory.Exists(copied!), "A second copy in the same second must not replace the first.");
        throws(() => SaveBackups.CopyBeforeDelete(home, Path.Combine(home, "copies"), "darner", DateTime.Now), typeof(InvalidOperationException),
            "The copy of the saves must not go into the folder that is deleted.");
        var emptyHome = Path.Combine(root, "empty-home");
        Directory.CreateDirectory(Path.Combine(emptyHome, "data", "T", "saves"));
        check(SaveBackups.CopyBeforeDelete(emptyHome, deletedSaves, "darner", DateTime.Now) == null && SaveBackups.SavesInHome(Path.Combine(root, "gone")).Count == 0,
            "With no saves there must be nothing to copy.");
        SafeStorage.DeleteTreeNoFollow(emptyHome);
        SafeStorage.DeleteTreeNoFollow(deletedSaves);

        SafeStorage.DeleteGameData(home, homes);
        check(!Directory.Exists(home), "The backup fixture must be cleaned up.");
    }

    private static void Write(string path, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }
}
