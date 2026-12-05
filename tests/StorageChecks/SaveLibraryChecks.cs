using System.IO;
using AmericasLauncher.Services;

// Installed saves, own saves, ReVIctory save profiles and key=value settings files, on disposable fixtures under the
// given root only.
internal static class SaveLibraryChecks
{
    public static void Run(string root, Action<bool, string> check, Action<Action, Type, string> throws)
    {
        // ---- Profile names (ReVIctory's rules) ----
        check(SaveLibrary.ProfileNameFor("%100 Story") == "100 Story", "Characters ReVIctory refuses must be dropped from a profile name.");
        check(SaveLibrary.ProfileNameFor("Chapter 1 - Missions 1-19") == "Chapter 1 - Missions 1-1", "A profile name must be cut to 24 characters.");
        check(SaveLibrary.ProfileNameFor("Modded Starter - Maxed Everything!!!!").Length <= SaveLibrary.MaxProfileName, "A long name must fit.");
        check(SaveLibrary.ProfileNameFor("Default") == "Installed save" && SaveLibrary.ProfileNameFor("!!!") == "Installed save"
            && SaveLibrary.ProfileNameFor("con") == "Installed save", "Reserved or empty names must fall back.");
        check(SaveLibrary.IsValidProfileName("Chapter 3 - Start") && !SaveLibrary.IsValidProfileName("a.b") && !SaveLibrary.IsValidProfileName(" x")
            && !SaveLibrary.IsValidProfileName("..") && !SaveLibrary.IsValidProfileName(@"x\y"), "Profile names must be letters, digits, spaces, - and _ only.");
        var title = Path.Combine(root, "revi-home", "data", "7952987A");
        check(SaveLibrary.ProfileSaves(title, "") == Path.Combine(title, "saves") && SaveLibrary.ProfileSaves(title, "..\\x") == Path.Combine(title, "saves")
            && SaveLibrary.ProfileSaves(title, "Run 2") == Path.Combine(title, "save-profiles", "Run 2"), "Profile folders must stay inside the title folder.");

        // ---- Kept saves ----
        var library = Path.Combine(root, "library");
        Directory.CreateDirectory(root);
        var zip = Path.Combine(root, "dl.zip");
        File.WriteAllText(zip, "zip-bytes");
        SaveLibrary.Keep(zip, "%50 Story", library);
        SaveLibrary.Keep(zip, "a/b", library);
        check(SaveLibrary.List(library).SequenceEqual(new[] { "%50 Story", "a_b" }), "Kept saves must be listed by name.");
        check(SaveLibrary.ZipFor("a/b", library) == Path.Combine(library, "a_b.zip") && Path.GetDirectoryName(SaveLibrary.ZipFor("..\\..\\x", library)) == library,
            "A kept save's file must stay in the library folder.");
        check(!Directory.EnumerateFiles(library, "*.tmp").Any(), "Keeping a save must not leave temporary files.");
        check(SaveLibrary.List(Path.Combine(root, "no-library")).Count == 0, "A missing library must list nothing.");

        // ---- Own saves ----
        var saves = Path.Combine(root, "own-home", "data", "T", "saves");
        check(!SaveLibrary.KeepOwnSaves(Path.Combine(root, "own-home", "missing")), "No saves: nothing is kept.");
        Write(Path.Combine(saves, "slot", "game.sav"), "mine-1");
        check(SaveLibrary.KeepOwnSaves(saves) && File.ReadAllText(Path.Combine(SaveLibrary.OwnSavesFor(saves), "slot", "game.sav")) == "mine-1", "Own saves must be copied to saves.own.");
        Write(Path.Combine(saves, "slot", "game.sav"), "mine-2");
        SaveLibrary.KeepOwnSaves(saves, new DateTime(2026, 12, 5, 9, 0, 0));
        var kept = SaveBackups.List(saves);
        check(File.ReadAllText(Path.Combine(SaveLibrary.OwnSavesFor(saves), "slot", "game.sav")) == "mine-2"
            && Directory.EnumerateDirectories(Path.GetDirectoryName(saves)!).Count() == 3, "A newer copy must replace saves.own and leave no temporary folders.");
        check(kept.Count == 1 && File.ReadAllText(Path.Combine(kept[0].Path, "slot", "game.sav")) == "mine-1",
            "The older saves.own must become a backup, never be deleted.");
        SaveBackups.Restore(SaveLibrary.OwnSavesFor(saves), saves, new DateTime(2026, 12, 5, 10, 0, 0));
        check(File.ReadAllText(Path.Combine(saves, "slot", "game.sav")) == "mine-2" && Directory.Exists(SaveLibrary.OwnSavesFor(saves)),
            "Own saves must come back from saves.own, which stays.");

        // ---- ReVIctory profiles ----
        Write(Path.Combine(title, "saves", "g.sav"), "default");
        Write(Path.Combine(title, "save-profiles", "Run 2", "g.sav"), "run2");
        Directory.CreateDirectory(Path.Combine(title, "save-profiles", "Run 2.new-1234"));
        check(SaveLibrary.Profiles(title).SequenceEqual(new[] { "Run 2" }), "Only folders ReVIctory accepts are profiles.");
        var backup = SaveLibrary.BackupProfile(title, "Run 2", DateTimeOffset.FromUnixTimeMilliseconds(1796424673330));
        check(backup == Path.Combine(title, "saves-backup", "Run 2", "1796424673330") && File.ReadAllText(Path.Combine(backup!, "g.sav")) == "run2",
            "A profile must be backed up the way ReVIctory does.");
        var second = SaveLibrary.BackupProfile(title, "Run 2", DateTimeOffset.FromUnixTimeMilliseconds(1796424673330));
        check(second != null && second != backup, "A second backup in the same millisecond must get its own folder.");
        check(SaveLibrary.BackupProfile(title, "Empty", DateTimeOffset.Now) == null, "A profile without files is not backed up.");

        // ---- key=value settings files (launcher.txt, overlay.txt) ----
        var lines = new[] { "exe=D:\\Game\\game.exe", "dlss=0", "# note", "save_profile=" };
        var updated = AmericasLauncher.MainWindow.SetKeyValues(lines, new[] { ("dlss", "1", "0"), ("save_profile", "Run 2", ""), ("borderless", "0", "0"), ("extra", "A=1\nB=2", "") });
        check(updated.SequenceEqual(new[] { "exe=D:\\Game\\game.exe", "dlss=1", "# note", "save_profile=Run 2", "extra=A=1 B=2" }),
            "Settings must change in place, add only non-default missing keys, keep other lines and never split a value over lines.");
        var file = Path.Combine(root, "launcher.txt");
        File.WriteAllLines(file, updated);
        var read = AmericasLauncher.MainWindow.ReadKeyValueFile(file);
        check(read["save_profile"] == "Run 2" && read["extra"] == "A=1 B=2" && !read.ContainsKey("# note"), "The settings file must read back.");
        check(AmericasLauncher.MainWindow.ReadKeyValueFile(Path.Combine(root, "missing.txt")).Count == 0, "A missing settings file must read as empty.");
    }

    private static void Write(string path, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }
}
