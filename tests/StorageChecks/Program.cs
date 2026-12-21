using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using SimpLoaderVI.Services;

// Ownership-checked cleanup and transactional save replacement, exercised only on disposable fixtures under %TEMP%.
// Nothing here touches real saves, mods, caches or runner folders.
internal static class Program
{
    private static int _checks;

    private static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
        _checks++;
    }

    private static void Throws<T>(Action action, string message) where T : Exception
    {
        try { action(); }
        catch (T) { _checks++; return; }
        throw new Exception(message);
    }

    private static void WriteZip(string path, params (string Name, string Text)[] entries)
    {
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        foreach (var (name, text) in entries)
        {
            var entry = zip.CreateEntry(name);
            if (name.EndsWith('/')) continue;
            using var writer = new StreamWriter(entry.Open());
            writer.Write(text);
        }
    }

    private static void MakeSaves(string saves)
    {
        Directory.CreateDirectory(Path.Combine(saves, "slot1"));
        File.WriteAllText(Path.Combine(saves, "slot1", "game.sav"), "original");
        File.WriteAllText(Path.Combine(saves, "profile.dat"), "original-profile");
    }

    private static bool OriginalSavesIntact(string saves) =>
        File.Exists(Path.Combine(saves, "slot1", "game.sav")) &&
        File.ReadAllText(Path.Combine(saves, "slot1", "game.sav")) == "original" &&
        File.ReadAllText(Path.Combine(saves, "profile.dat")) == "original-profile";

    private static bool NoLeftovers(string parent) =>
        !Directory.EnumerateDirectories(parent).Any(d => Path.GetFileName(d).StartsWith("saves.", StringComparison.OrdinalIgnoreCase));

    private static bool MakeJunction(string link, string target)
    {
        using var p = Process.Start(new ProcessStartInfo("cmd.exe") { ArgumentList = { "/d", "/c", "mklink", "/J", link, target }, UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true })!;
        p.WaitForExit();
        return p.ExitCode == 0 && Directory.Exists(link);
    }

    public static int Main(string[] args)
    {
        if (args.FirstOrDefault() == "--graphics-valid-child")
        { Console.Write(System.Text.Json.JsonSerializer.Serialize(new GraphicsProbeResult([new(0, "Fixture GPU", 0x1002, 16UL << 30, true, 0x66, true, false, "fixture")], "fixture"))); return 0; }
        if (args.FirstOrDefault() == "--graphics-malformed-child") { Console.Write("not JSON"); return 0; }
        if (args.FirstOrDefault() == "--graphics-hang-child")
        { File.WriteAllText(args[1], Environment.ProcessId.ToString()); Thread.Sleep(30000); return 0; }
        if (args.FirstOrDefault() == "--progress-child")
        { Console.Write("Receiving objects: 42% (42/100)\r"); Console.Write(new string('x', 20000)); Console.WriteLine(); return 7; }
        if (args.FirstOrDefault() == "--relay-child") { Console.WriteLine("relay:" + args[1]); return 7; }
        var root = Path.Combine(Path.GetTempPath(), "SimpLoaderVI-StorageChecks-" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(root);
        try
        {
            if (args.FirstOrDefault() == "--reviewed-presets")
            {
                StandaloneSetupChecks.Run(root, Check);
                ReviewedPresetChecks.Run(root, Check);
                Console.WriteLine($"Passed {_checks} reviewed-preset and native diagnostic checks.");
                return 0;
            }
            ReviewedPresetChecks.Run(root, Check);
            EditionThemeChecks.Run(root, Check);
            LooseModZipChecks.Run(root, Check);
            RunnerDataProtectionChecks.Run(Path.Combine(root, "data-protection"), Check);
            RunnerRegistryChecks.Run(Path.Combine(root, "runner-registry"), Check);
            RegisteredSaveInstallChecks.Run(Path.Combine(root, "registered-save-installs"), Check);
            StandaloneSetupChecks.Run(root, Check);
            ModSetChecks.Run(root, Check);
            WorkflowChecks.Run(root, Check);
            V3Checks.Run(root, Check);
            ReviewRegressionChecks.Run(Path.Combine(root, "review-regressions"), Check);
            GameLibraryChecks.Run(Path.Combine(root, "game-library"), Check);
            DiagnosticsBackupChecks.Run(Path.Combine(root, "diagnostics-backups"), Check);
            // ---- Save replacement ----
            var title = Path.Combine(root, "data", "TITLE");
            var saves = Path.Combine(title, "saves");

            // 1) An archive without a saves/ folder must not erase the current saves (the original P0 data-loss case).
            MakeSaves(saves);
            var empty = Path.Combine(root, "empty.zip");
            WriteZip(empty, ("readme.txt", "no saves here"), ("other/file.bin", "x"));
            Throws<InvalidDataException>(() => StageAndSwap(empty, saves), "An archive with no save files must be refused.");
            Check(OriginalSavesIntact(saves), "Current saves were changed by an archive with no save files.");
            Check(NoLeftovers(title), "Staging folders were left behind after a refused archive.");

            // 2) Only directory entries under saves/ (no files) is still empty.
            var dirsOnly = Path.Combine(root, "dirs-only.zip");
            WriteZip(dirsOnly, ("saves/", ""), ("saves/slot1/", ""));
            Throws<InvalidDataException>(() => StageAndSwap(dirsOnly, saves), "An archive with only folders must be refused.");
            Check(OriginalSavesIntact(saves), "Current saves were changed by a folders-only archive.");

            // 3) Path traversal is refused and changes nothing.
            var escape = Path.Combine(root, "escape.zip");
            WriteZip(escape, ("saves/ok.sav", "fine"), ("saves/../../escaped.txt", "bad"));
            Throws<InvalidDataException>(() => StageAndSwap(escape, saves), "An escaping archive entry must be refused.");
            Check(OriginalSavesIntact(saves), "Current saves were changed by an escaping archive.");
            Check(!File.Exists(Path.Combine(root, "data", "escaped.txt")) && !File.Exists(Path.Combine(title, "escaped.txt")), "An escaping entry was written.");
            Check(NoLeftovers(title), "Staging folders were left behind after an escaping archive.");

            // 4) A valid archive replaces the saves completely, including backslash-separated names.
            var good = Path.Combine(root, "good.zip");
            WriteZip(good, ("saves/slot2/new.sav", "new-save"), ("saves\\settings.ini", "new-settings"), ("unrelated.txt", "skip"));
            StageAndSwap(good, saves);
            Check(File.ReadAllText(Path.Combine(saves, "slot2", "new.sav")) == "new-save", "New save file missing after install.");
            Check(File.ReadAllText(Path.Combine(saves, "settings.ini")) == "new-settings", "Backslash entry was not installed.");
            Check(!File.Exists(Path.Combine(saves, "profile.dat")), "Old save files should be replaced, not merged.");
            Check(NoLeftovers(title), "Previous saves folder was left beside the new one.");

            // 5) Swap rollback: if the new folder cannot be moved in, the original goes back in place.
            Directory.Delete(saves, true);
            MakeSaves(saves);
            var replacement = Path.Combine(title, "replacement");
            Directory.CreateDirectory(replacement);
            File.WriteAllText(Path.Combine(replacement, "new.sav"), "new");
            using (new FileStream(Path.Combine(replacement, "new.sav"), FileMode.Open, FileAccess.Read, FileShare.None))
            {
                try { SafeStorage.SwapDirectory(replacement, saves); throw new Exception("A locked replacement folder should not be swapped in."); }
                catch (IOException) { _checks++; }
                catch (UnauthorizedAccessException) { _checks++; }
            }
            Check(OriginalSavesIntact(saves), "Original saves were not restored after a failed swap.");
            Directory.Delete(replacement, true);
            Check(NoLeftovers(title), "A failed swap left the original aside instead of restoring it.");

            // 6) Restore (Re-Save) swaps a backup in and removes the replaced saves only afterwards.
            var backup = Path.Combine(title, "saves.old");
            SafeStorage.CopyTreeTo(saves, backup);
            Check(File.ReadAllText(Path.Combine(backup, "slot1", "game.sav")) == "original", "Backup copy is incomplete.");
            Throws<IOException>(() => SafeStorage.CopyTreeTo(saves, backup), "Copying over an existing backup must be refused.");
            File.WriteAllText(Path.Combine(saves, "slot1", "game.sav"), "changed");
            SafeStorage.SwapDirectory(backup, saves);
            Check(OriginalSavesIntact(saves) && !Directory.Exists(backup), "Restore did not bring the backup back.");
            Check(NoLeftovers(title), "Restore left folders behind.");

            // ---- Ownership-checked deletion ----
            var container = Path.Combine(root, "owned");
            var cache = Path.Combine(container, SafeStorage.OwnedCacheFolderName);
            Directory.CreateDirectory(Path.Combine(cache, "nested"));
            File.WriteAllText(Path.Combine(cache, "nested", "a.bin"), "x");
            File.SetAttributes(Path.Combine(cache, "nested", "a.bin"), FileAttributes.ReadOnly);
            var keep = Path.Combine(container, "user-file.txt");
            File.WriteAllText(keep, "keep me");

            Check(SafeStorage.ProblemWithOwnedDelete(container, container) != null, "A container must never delete itself.");
            Check(SafeStorage.ProblemWithOwnedDelete(root, container) != null, "A folder outside its container must be refused.");
            Check(SafeStorage.ProblemWithOwnedDelete(Path.GetPathRoot(root)!, root) != null, "A drive root must be refused.");
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            Check(SafeStorage.ProblemWithOwnedDelete(Path.Combine(localAppData, "victory"), localAppData) != null, "A whole game home must be refused.");
            Check(SafeStorage.ProblemWithOwnedDelete(Path.Combine(localAppData, "darner", "data"), Path.Combine(localAppData, "darner")) != null, "Game data must be refused.");
            Check(SafeStorage.ProblemWithOwnedDelete(Path.Combine(localAppData, "victory", "mods"), Path.Combine(localAppData, "victory")) != null, "Mods must be refused.");
            Check(SafeStorage.ProblemWithOwnedDelete(Path.Combine(localAppData, "darner", "cache"), Path.Combine(localAppData, "darner")) == null, "A game home's cache should be clearable.");
            Check(SafeStorage.ProblemWithOwnedDelete(Path.Combine(localAppData, "Microsoft"), localAppData) == null, "Sanity: ordinary children are allowed by the rule itself.");
            Throws<InvalidOperationException>(() => SafeStorage.DeleteOwnedDirectory(container, root + "-other"), "Deleting outside the container must throw.");

            SafeStorage.DeleteOwnedDirectory(cache, container);
            Check(!Directory.Exists(cache), "Owned cache was not deleted.");
            Check(File.ReadAllText(keep) == "keep me", "Deleting the owned cache touched the user's other files.");

            // Links are removed, never followed.
            var outside = Path.Combine(root, "outside");
            Directory.CreateDirectory(outside);
            File.WriteAllText(Path.Combine(outside, "precious.txt"), "precious");
            var linked = Path.Combine(container, "linked-tree");
            Directory.CreateDirectory(linked);
            if (MakeJunction(Path.Combine(linked, "jump"), outside))
            {
                SafeStorage.DeleteOwnedDirectory(linked, container);
                Check(!Directory.Exists(linked), "Tree containing a junction was not deleted.");
                Check(File.ReadAllText(Path.Combine(outside, "precious.txt")) == "precious", "Deletion followed a junction and removed its target's files.");

                var linkTarget = Path.Combine(container, "linked-cache");
                Check(MakeJunction(linkTarget, outside), "Could not create test junction.");
                Check(SafeStorage.ProblemWithOwnedDelete(linkTarget, container) != null, "A target that is itself a junction must be refused.");
                Check(SafeStorage.ProblemWithOwnedDelete(Path.Combine(linkTarget, "sub"), container) != null, "A target inside a junction must be refused.");
                Check(SafeStorage.ProblemWithCustomFolder(linkTarget) != null, "A junction must not be accepted as a custom folder.");
                Directory.Delete(linkTarget);   // removes the link only
                Check(File.Exists(Path.Combine(outside, "precious.txt")), "Removing the test junction removed its target.");
            }
            else Console.WriteLine("NOTE: junction checks skipped (mklink /J unavailable).");

            // ---- Custom folder validation ----
            Check(SafeStorage.ProblemWithCustomFolder(Path.GetPathRoot(root)) != null, "A drive root must not be a custom folder.");
            Check(SafeStorage.ProblemWithCustomFolder(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)) != null, "The user profile must not be a custom folder.");
            Check(SafeStorage.ProblemWithCustomFolder(Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile))) != null, "C:\\Users must not be a custom folder.");
            Check(SafeStorage.ProblemWithCustomFolder(localAppData) != null, "%LOCALAPPDATA% must not be a custom folder.");
            Check(SafeStorage.ProblemWithCustomFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp")) != null, "Folders inside Windows must be refused.");
            Check(SafeStorage.ProblemWithCustomFolder(Path.Combine(localAppData, "darner")) != null, "A game home must not be a custom folder.");
            Check(SafeStorage.ProblemWithCustomFolder(Path.Combine(localAppData, "victory", "data", "X")) != null, "Game data must not be a custom folder.");
            Check(SafeStorage.ProblemWithCustomFolder(Paths.Root) != null, "SimpLoaderVI's settings folder must not be a custom folder.");
            Check(SafeStorage.ProblemWithCustomFolder("relative\\folder") != null, "Relative paths must be refused.");
            Check(SafeStorage.ProblemWithCustomFolder(container) == null, "An ordinary dedicated folder should be accepted.");

            // ---- Cache location ----
            var before = RunnerService.CustomCacheRoot;
            try
            {
                RunnerService.CustomCacheRoot = container;
                Check(string.Equals(RunnerService.PipelineCacheDir, Path.Combine(container, SafeStorage.OwnedCacheFolderName), StringComparison.OrdinalIgnoreCase),
                    "A custom cache must live in an app-owned child folder.");
                Check(SafeStorage.IsStrictlyInside(RunnerService.PipelineCacheDir, RunnerService.PipelineCacheContainer), "Cache must be inside its container.");
                RunnerService.CustomCacheRoot = "";
                Check(SafeStorage.IsStrictlyInside(RunnerService.PipelineCacheDir, RunnerService.PipelineCacheContainer), "Default cache must be inside its container.");
                Check(SafeStorage.IsStrictlyInside(RunnerService.SourcesRoot, RunnerService.EffectiveRunnersRoot), "Runner sources must be inside the runners root.");
            }
            finally { RunnerService.CustomCacheRoot = before; }

            // ---- Update Source keeps a source folder that is not a git download (upstream issue 245) ----
            var handBuild = Path.Combine(root, "source-hand-build");
            Check(RunnerService.MayReplaceSourceFolder(handBuild), "A missing source folder may be cloned into.");
            Directory.CreateDirectory(handBuild);
            Check(RunnerService.MayReplaceSourceFolder(handBuild), "An empty leftover of a failed clone may be replaced.");
            File.WriteAllText(Path.Combine(handBuild, "victory.exe"), "hand-placed build");
            Check(!RunnerService.MayReplaceSourceFolder(handBuild) && File.Exists(Path.Combine(handBuild, "victory.exe")),
                "A source folder with files but no .git must never be deleted by Update Source.");
            Directory.CreateDirectory(Path.Combine(root, "source-only-folders", "sub"));
            Check(!RunnerService.MayReplaceSourceFolder(Path.Combine(root, "source-only-folders")), "A folder holding only folders is not empty either.");

            // ---- Settings file recovery (a fixture file, never the real config.json) ----
            var configDir = Path.Combine(root, "config");
            Directory.CreateDirectory(configDir);
            var configFile = Path.Combine(configDir, "config.json");
            File.WriteAllText(configFile, "{ \"ThemeMode\": \"Light\", \"LocalLoaders\": [");
            var configs = new ConfigService(configFile);
            var loaded = configs.Load();
            var aside = Directory.GetFiles(configDir, "config.json.damaged-*");
            Check(configs.LoadProblem != null && loaded.ThemeMode == "Dark", "A damaged settings file must give the defaults and a notice.");
            Check(aside.Length == 1 && File.ReadAllText(aside[0]).Contains("\"Light\""), "A damaged settings file must be kept aside unchanged.");
            File.WriteAllText(configFile, "{ \"ThemeMode\": null, \"LocalLoaders\": [ null, { \"Name\": \"x\", \"Arguments\": null, \"FilePath\": null } ], \"RunnerGpu\": null, \"InstalledVersions\": { \"a\": null, \"b\": \"1\" } }");
            loaded = configs.Load();
            Check(configs.LoadProblem == null && loaded.ThemeMode == "Dark" && loaded.RunnerGpu != null, "Null values must get their defaults.");
            Check(loaded.LocalLoaders.Count == 1 && loaded.LocalLoaders[0].Arguments != null && loaded.LocalLoaders[0].FilePath == "" && loaded.LocalLoaders[0].Id.Length > 0,
                "Null loader entries and fields must be dropped or defaulted.");
            Check(loaded.InstalledVersions.Count == 1 && loaded.InstalledVersions["b"] == "1", "Null map values must be dropped.");
            loaded.ThemeMode = "Light";
            configs.Save(loaded);
            Check(new ConfigService(configFile).Load().ThemeMode == "Light" && Directory.GetFiles(configDir, "*.tmp").Length == 0, "Settings did not round trip or left a temporary file.");

            // Make the old task stay alive after it has declared itself idle. A new enqueue
            // here used to see an incomplete Task and lose its only chance to start a worker.
            using (var idle = new ManualResetEventSlim())
            using (var releaseOldTask = new ManualResetEventSlim())
            using (var oldTaskDone = new ManualResetEventSlim())
            {
                int idleCount = 0;
                var queueFile = Path.Combine(configDir, "queued-race.json");
                var queued = new ConfigService(queueFile, () =>
                {
                    if (Interlocked.Increment(ref idleCount) != 1) return;
                    idle.Set();
                    try { releaseOldTask.Wait(TimeSpan.FromSeconds(10)); }
                    finally { oldTaskDone.Set(); }
                });
                queued.SaveInBackground(new() { ThemeMode = "Light" });
                try
                {
                    Check(idle.Wait(TimeSpan.FromSeconds(5)), "The first writer never reached its idle boundary.");
                    queued.SaveInBackground(new() { ThemeMode = "Dark" });
                    Check(queued.Flush(TimeSpan.FromSeconds(5)), "A concurrent enqueue at idle did not flush its generation.");
                    Check(new ConfigService(queueFile).Load().ThemeMode == "Dark",
                        "Flush reported success while the last queued settings were stranded.");
                }
                finally
                {
                    releaseOldTask.Set();
                    if (idle.IsSet) oldTaskDone.Wait(TimeSpan.FromSeconds(5));
                }
            }
            var blockedQueuePath = Path.Combine(configDir, "queue-blocked");
            Directory.CreateDirectory(blockedQueuePath);
            var blockedQueue = new ConfigService(blockedQueuePath);
            blockedQueue.SaveInBackground(new() { ThemeMode = "Light" });
            Check(!blockedQueue.Flush(TimeSpan.FromSeconds(5)), "A failed queued write must not report a durable flush.");

            // User-confirmed game data deletes (Clear all mods, Delete everything about darner): a fixture game home only.
            var gameHome = Path.Combine(root, "fake-darner");
            var homes = new[] { gameHome };
            var fixtureMods = Path.Combine(gameHome, "mods");
            Directory.CreateDirectory(Path.Combine(fixtureMods, "othermod"));
            File.WriteAllText(Path.Combine(fixtureMods, "othermod", "a.dll"), "x");
            File.WriteAllText(Path.Combine(fixtureMods, "keep.dll"), "keep");
            var outsideHome = Path.Combine(root, "not-a-game-home");
            Directory.CreateDirectory(outsideHome);
            Check(SafeStorage.ProblemWithGameDataDelete(outsideHome, homes) != null, "A folder outside the game homes must not be deletable as game data.");
            Check(SafeStorage.ProblemWithGameDataDelete(root, homes) != null, "The folder above a game home must not be deletable as game data.");
            Check(SafeStorage.ProblemWithGameDataDelete(Path.Combine(gameHome, "..", "not-a-game-home"), homes) != null, "A path that climbs out of the game home must be refused.");
            Throws<InvalidOperationException>(() => SafeStorage.DeleteGameData(outsideHome, homes), "Deleting outside the game homes must throw.");
            Check(Directory.Exists(outsideHome), "A refused game data delete must leave the folder alone.");
            Check(SafeStorage.ProblemWithGameDataDelete(Path.Combine(root, "x"), null) != null, "The default game homes must not include a temp fixture.");
            if (MakeJunction(Path.Combine(fixtureMods, "linked"), outsideHome))
            {
                File.WriteAllText(Path.Combine(outsideHome, "precious.txt"), "precious");
                Check(SafeStorage.ProblemWithGameDataDelete(Path.Combine(fixtureMods, "linked", "precious.txt"), homes) != null, "A path through a junction must be refused.");
                SafeStorage.DeleteGameData(Path.Combine(fixtureMods, "linked"), homes);
                Check(!Directory.Exists(Path.Combine(fixtureMods, "linked")) && File.Exists(Path.Combine(outsideHome, "precious.txt")),
                    "Deleting a junction in a mods folder must remove only the link, not its target.");
            }


            // Mods on and off: moved between mods and mods.disabled beside it, never over another item, never outside a game home.
            var toggleMods = Path.Combine(gameHome, "toggle-mods");
            Directory.CreateDirectory(Path.Combine(toggleMods, "FolderMod"));
            File.WriteAllText(Path.Combine(toggleMods, "FolderMod", "inner.dll"), "inner");
            File.WriteAllText(Path.Combine(toggleMods, "a.dll"), "a");
            var disabled = SimpLoaderVI.MainWindow.DisabledModsFolder(toggleMods);
            Check(disabled == SafeStorage.Normalize(toggleMods) + ".disabled", "Turned-off mods must be kept beside the mods folder, not inside it.");
            SimpLoaderVI.MainWindow.SetModEnabled(toggleMods, "a.dll", false, homes);
            SimpLoaderVI.MainWindow.SetModEnabled(toggleMods, "FolderMod", false, homes);
            Check(!File.Exists(Path.Combine(toggleMods, "a.dll")) && File.ReadAllText(Path.Combine(disabled, "a.dll")) == "a"
                  && File.ReadAllText(Path.Combine(disabled, "FolderMod", "inner.dll")) == "inner", "Turning a mod off must move it, whole, to mods.disabled.");
            var listed = SimpLoaderVI.MainWindow.ListMods(toggleMods);
            Check(listed.Count == 2 && listed.All(m => !m.Enabled) && listed.Single(m => m.Name == "FolderMod").IsFolder, "Turned-off mods must be listed as off.");
            SimpLoaderVI.MainWindow.SetModEnabled(toggleMods, "a.dll", true, homes);
            Check(File.ReadAllText(Path.Combine(toggleMods, "a.dll")) == "a" && SimpLoaderVI.MainWindow.ListMods(toggleMods).Count(m => m.Enabled) == 1,
                "Turning a mod on must move it back.");
            File.WriteAllText(Path.Combine(disabled, "a.dll"), "other copy");
            Throws<IOException>(() => SimpLoaderVI.MainWindow.SetModEnabled(toggleMods, "a.dll", false, homes), "A mod must not be moved over one of the same name.");
            Check(File.ReadAllText(Path.Combine(toggleMods, "a.dll")) == "a" && File.ReadAllText(Path.Combine(disabled, "a.dll")) == "other copy", "A refused move must change nothing.");
            Throws<InvalidOperationException>(() => SimpLoaderVI.MainWindow.SetModEnabled(toggleMods, "..\\keep.dll", false, homes), "A name with a path must be refused.");
            Throws<FileNotFoundException>(() => SimpLoaderVI.MainWindow.SetModEnabled(toggleMods, "missing.dll", false, homes), "A missing mod must be reported.");
            var outsideMods = Path.Combine(root, "outside-mods");
            Directory.CreateDirectory(outsideMods);
            File.WriteAllText(Path.Combine(outsideMods, "x.dll"), "x");
            Throws<InvalidOperationException>(() => SimpLoaderVI.MainWindow.SetModEnabled(outsideMods, "x.dll", false, homes), "Mods outside a game home must not be moved.");
            Check(File.Exists(Path.Combine(outsideMods, "x.dll")) && !Directory.Exists(SimpLoaderVI.MainWindow.DisabledModsFolder(outsideMods)), "A refused folder must stay as it was.");

            // Copying saves between runners: the target is replaced by a full copy, the source stays, links are not followed.
            var copyFrom = Path.Combine(gameHome, "data", "TITLE_FROM", "saves");
            var copyTo = Path.Combine(gameHome, "other-runner", "data", "TITLE_TO", "saves");
            Directory.CreateDirectory(Path.Combine(copyFrom, "slot1"));
            File.WriteAllText(Path.Combine(copyFrom, "slot1", "game.sav"), "progress");
            Directory.CreateDirectory(copyTo);
            File.WriteAllText(Path.Combine(copyTo, "old.sav"), "old");
            SaveLibrary.CopySaves(copyFrom, copyTo);
            Check(File.ReadAllText(Path.Combine(copyTo, "slot1", "game.sav")) == "progress" && !File.Exists(Path.Combine(copyTo, "old.sav"))
                  && File.ReadAllText(Path.Combine(copyFrom, "slot1", "game.sav")) == "progress", "Copying saves must replace the target with the source and keep the source.");
            Check(!Directory.EnumerateDirectories(Path.GetDirectoryName(copyTo)!).Any(p => p.Contains(".copy-") || p.Contains(".old-") || p.Contains(".tmp-")),
                "Copying saves must leave no staging folders.");
            var newTarget = Path.Combine(gameHome, "third", "data", "T", "saves");
            SaveLibrary.CopySaves(copyFrom, newTarget);
            Check(File.ReadAllText(Path.Combine(newTarget, "slot1", "game.sav")) == "progress", "Saves must also be copied into a runner that has none yet.");
            Throws<InvalidOperationException>(() => SaveLibrary.CopySaves(copyFrom, copyFrom), "Saves must not be copied onto themselves.");
            Throws<InvalidOperationException>(() => SaveLibrary.CopySaves(copyFrom, Path.Combine(copyFrom, "slot1")), "Saves must not be copied into themselves.");
            var emptySaves = Path.Combine(gameHome, "empty-runner", "saves");
            Directory.CreateDirectory(emptySaves);
            Throws<InvalidDataException>(() => SaveLibrary.CopySaves(emptySaves, copyTo), "An empty saves folder must not be copied over real saves.");
            Check(File.ReadAllText(Path.Combine(copyTo, "slot1", "game.sav")) == "progress", "A refused copy must leave the target alone.");

            // World Smith: the new dll replaces the old one in one step, with no temporary copy left.
            var wsNew = Path.Combine(root, "worldsmith-new.dll");
            File.WriteAllText(wsNew, "ws-new");
            File.WriteAllText(Path.Combine(fixtureMods, "worldsmith.dll"), "ws-old");
            SimpLoaderVI.MainWindow.ReplaceWorldSmithDll(fixtureMods, wsNew, homes);
            Check(File.ReadAllText(Path.Combine(fixtureMods, "worldsmith.dll")) == "ws-new" && File.Exists(wsNew)
                  && !Directory.EnumerateFiles(fixtureMods, "worldsmith.dll.new-*").Any(), "World Smith must be replaced in place with no leftover copy.");
            Throws<InvalidOperationException>(() => SimpLoaderVI.MainWindow.ReplaceWorldSmithDll(Path.Combine(root, "not-a-game", "mods"), wsNew, homes),
                "World Smith must not be replaced outside a game home.");

            // The shared unzip: limits, zip bombs, links and names that leave the folder are refused.
            var unzipOut = Path.Combine(root, "unzip-out");
            var plainZip = Path.Combine(root, "plain.zip");
            WriteZip(plainZip, ("a/b.txt", "ab"), ("skip.txt", "x"), ("a/", ""));
            Check(SafeStorage.ExtractZip(plainZip, unzipOut, 10, 1000, n => n == "skip.txt" ? null : n) == 1
                  && File.ReadAllText(Path.Combine(unzipOut, "a", "b.txt")) == "ab" && !File.Exists(Path.Combine(unzipOut, "skip.txt")),
                "The unzip must take only the entries it is given and count the files.");
            Throws<InvalidDataException>(() => SafeStorage.ExtractZip(plainZip, Path.Combine(root, "unzip-2"), 2, 1000, n => n), "Too many entries must be refused.");
            Throws<InvalidDataException>(() => SafeStorage.ExtractZip(plainZip, Path.Combine(root, "unzip-3"), 10, 1, n => n), "Too many bytes must be refused.");
            Throws<InvalidDataException>(() => SafeStorage.ExtractZip(plainZip, Path.Combine(root, "unzip-4"), 10, 1000, n => "../" + n), "A name leaving the folder must be refused.");
            Check(!File.Exists(Path.Combine(root, "b.txt")) && !Directory.Exists(Path.Combine(root, "a")), "A refused name must write nothing outside.");
            var bombZip = Path.Combine(root, "bomb.zip");
            using (var z = ZipFile.Open(bombZip, ZipArchiveMode.Create))
            using (var s = z.CreateEntry("zeros.bin", CompressionLevel.Optimal).Open())
                s.Write(new byte[8 * 1024 * 1024]);
            Throws<InvalidDataException>(() => SafeStorage.ExtractZip(bombZip, Path.Combine(root, "unzip-5"), 10, 1L << 30, n => n), "A zip bomb must be refused.");
            var linkZip = Path.Combine(root, "link.zip");
            using (var z = ZipFile.Open(linkZip, ZipArchiveMode.Create))
            {
                var e = z.CreateEntry("link");
                e.ExternalAttributes = unchecked((int)(0xA1FFu << 16));
                using var s = e.Open();
                s.Write("target"u8);
            }
            Throws<InvalidDataException>(() => SafeStorage.ExtractZip(linkZip, Path.Combine(root, "unzip-6"), 10, 1000, n => n), "A link in a zip must be refused.");

            // Game logs: the last runs are kept as game.1.log and game.2.log; a log in use is left alone.
            var logs = Path.Combine(root, "logs");
            Directory.CreateDirectory(logs);
            var gameLog = Path.Combine(logs, "game.log");
            for (var run = 1; run <= 4; run++)
            {
                Check(SimpLoaderVI.Services.LaunchService.RotateLogs(gameLog, 2), "Log rotation must succeed when the log is free.");
                File.WriteAllText(gameLog, "run" + run);
            }
            Check(File.ReadAllText(gameLog) == "run4" && File.ReadAllText(Path.Combine(logs, "game.1.log")) == "run3"
                  && File.ReadAllText(Path.Combine(logs, "game.2.log")) == "run2" && !File.Exists(Path.Combine(logs, "game.3.log")),
                "Only the last runs must be kept, newest as game.1.log.");
            using (new FileStream(gameLog, FileMode.Open, FileAccess.Read, FileShare.Read))
                Check(!SimpLoaderVI.Services.LaunchService.RotateLogs(gameLog, 2) && File.ReadAllText(Path.Combine(logs, "game.1.log")) == "run3",
                    "A log in use must not be rotated.");

            // Remembered downloads: SHA-256 of a file, and the key per release.
            var abc = Path.Combine(root, "abc.txt");
            File.WriteAllText(abc, "abc");
            var abcSha = DownloadService.Sha256FileAsync(abc).GetAwaiter().GetResult();
            Check(abcSha == "BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD" && DownloadService.IsSha256(abcSha)
                  && !DownloadService.IsSha256("abc") && !DownloadService.IsSha256(null) && !DownloadService.IsSha256(new string('g', 64)),
                "A file's SHA-256 must be right, and only 64 hex characters count as one.");
            Check(SimpLoaderVI.MainWindow.KnownDownloadKey(SimpLoaderVI.MainWindow.KnownDarner, "v1.2") == "darner|v1.2"
                  && SimpLoaderVI.MainWindow.KnownDownloadKey(SimpLoaderVI.MainWindow.KnownWorldSmith, "v1.2") != "darner|v1.2",
                "Each tool and release must have its own remembered download.");

            // Own mods (Add mods... / drag and drop): copies files and folders in, originals stay, links are not followed,
            // an existing mod is replaced only when asked, nothing outside a game home is written.
            var importSrc = Path.Combine(outsideHome, "downloads");
            Directory.CreateDirectory(Path.Combine(importSrc, "coolmod", "assets"));
            File.WriteAllText(Path.Combine(importSrc, "coolmod", "assets", "tex.bin"), "tex");
            File.WriteAllText(Path.Combine(importSrc, "my.dll"), "mine");
            File.WriteAllText(Path.Combine(importSrc, "keep.dll"), "replacement");
            var conflicts = SimpLoaderVI.MainWindow.ModImportConflicts(fixtureMods, new[] { Path.Combine(importSrc, "my.dll"), Path.Combine(importSrc, "keep.dll") });
            Check(conflicts.Count == 1 && conflicts[0] == "keep.dll", "Only names already in the mods folder are conflicts.");
            var imported = SimpLoaderVI.MainWindow.ImportMods(fixtureMods,
                new[] { Path.Combine(importSrc, "my.dll"), Path.Combine(importSrc, "coolmod"), Path.Combine(importSrc, "keep.dll") }, replaceExisting: false, homes);
            Check(imported.Errors.Count == 0 && imported.Added.Count == 2 && imported.Skipped.SequenceEqual(new[] { "keep.dll" }), "Import must add new mods and skip existing ones when not replacing.");
            Check(File.ReadAllText(Path.Combine(fixtureMods, "my.dll")) == "mine" && File.ReadAllText(Path.Combine(fixtureMods, "coolmod", "assets", "tex.bin")) == "tex"
                  && File.ReadAllText(Path.Combine(fixtureMods, "keep.dll")) == "keep", "Import must copy files and folders and keep the existing mod.");
            Check(File.Exists(Path.Combine(importSrc, "my.dll")) && File.Exists(Path.Combine(importSrc, "coolmod", "assets", "tex.bin")), "Import must copy, not move, the originals.");
            imported = SimpLoaderVI.MainWindow.ImportMods(fixtureMods, new[] { Path.Combine(importSrc, "keep.dll") }, replaceExisting: true, homes);
            Check(imported.Added.Count == 1 && File.ReadAllText(Path.Combine(fixtureMods, "keep.dll")) == "replacement", "Import must replace an existing mod when asked.");
            imported = SimpLoaderVI.MainWindow.ImportMods(fixtureMods, new[] { Path.Combine(fixtureMods, "my.dll"), gameHome }, replaceExisting: true, homes);
            Check(imported.Added.Count == 0 && imported.Errors.Count == 2 && File.Exists(Path.Combine(fixtureMods, "my.dll")), "Import must refuse the mods folder's own items and its parents.");
            imported = SimpLoaderVI.MainWindow.ImportMods(Path.Combine(outsideHome, "mods"), new[] { Path.Combine(importSrc, "my.dll") }, replaceExisting: true, homes);
            Check(imported.Added.Count == 0 && imported.Errors.Count == 1 && !Directory.Exists(Path.Combine(outsideHome, "mods")), "Import must refuse a mods folder outside the game homes.");
            imported = SimpLoaderVI.MainWindow.ImportMods(fixtureMods, new[] { Path.Combine(importSrc, "missing.dll") }, replaceExisting: true, homes);
            Check(imported.Errors.Count == 1, "Import must report a missing source.");
            if (MakeJunction(Path.Combine(importSrc, "coolmod", "escape"), outsideHome) && MakeJunction(Path.Combine(importSrc, "linkedmod"), outsideHome))
            {
                imported = SimpLoaderVI.MainWindow.ImportMods(fixtureMods, new[] { Path.Combine(importSrc, "coolmod"), Path.Combine(importSrc, "linkedmod") }, replaceExisting: true, homes);
                Check(imported.Added.SequenceEqual(new[] { "coolmod" }) && imported.Errors.Count == 1 && !Directory.Exists(Path.Combine(fixtureMods, "linkedmod")),
                    "Import must refuse a linked folder.");
                Check(!Directory.Exists(Path.Combine(fixtureMods, "coolmod", "escape")) && File.Exists(Path.Combine(fixtureMods, "coolmod", "assets", "tex.bin")),
                    "Import must skip links inside a mod folder.");
                SafeStorage.DeleteGameData(Path.Combine(importSrc, "coolmod", "escape"), new[] { outsideHome });
                SafeStorage.DeleteGameData(Path.Combine(importSrc, "linkedmod"), new[] { outsideHome });
            }
            Check(!Directory.EnumerateDirectories(fixtureMods, ".import-*").Any(), "Import must not leave staging folders.");

            // Clear all mods / Delete everything: each entry, then the whole home, through the game data rules.
            foreach (var entry in Directory.EnumerateFileSystemEntries(fixtureMods).ToList()) SafeStorage.DeleteGameData(entry, homes);
            Check(Directory.Exists(fixtureMods) && !Directory.EnumerateFileSystemEntries(fixtureMods).Any(), "Clear all mods must empty the folder and keep it.");
            SafeStorage.DeleteGameData(gameHome, homes);
            Check(!Directory.Exists(gameHome) && Directory.Exists(outsideHome), "Deleting the game home must remove only it.");

            // ---- Save titles and rotating backups ----
            SaveBackupChecks.Run(root, Check, (action, type, message) =>
            {
                try { action(); }
                catch (Exception ex) when (type.IsInstanceOfType(ex)) { _checks++; return; }
                throw new Exception(message);
            });

            // ---- Installed saves, own saves, ReVIctory profiles, settings files ----
            SaveLibraryChecks.Run(Path.Combine(root, "library-checks"), Check, (action, type, message) =>
            {
                try { action(); }
                catch (Exception ex) when (type.IsInstanceOfType(ex)) { _checks++; return; }
                throw new Exception(message);
            });

            // ---- Save Garage: package, removal and save hand-off ----
            SaveGarageChecks.Run(Path.Combine(root, "savegarage"), Check, (action, type, message) =>
            {
                try { action(); }
                catch (Exception ex) when (type.IsInstanceOfType(ex)) { _checks++; return; }
                throw new Exception(message);
            });

            // ---- Launcher updater (offline parts) ----
            SettingsTransferChecks.Run(Path.Combine(root, "settings-transfer"), Check, (action, type, message) =>
            {
                try { action(); }
                catch (Exception ex) when (type.IsInstanceOfType(ex)) { _checks++; return; }
                throw new Exception(message);
            });

            // ---- Problem reports, checked backups, previous build, build leftovers, launch presets ----
            GraphicsCapabilityChecks.Run(Path.Combine(root, "graphics"), Check).GetAwaiter().GetResult();
            ReleaseReliabilityChecks.Run(Path.Combine(root, "reliability"), Check).GetAwaiter().GetResult();
            HardeningChecks.Run(Path.Combine(root, "hardening"), Check);
            MediumFixChecks.Run(Path.Combine(root, "medium"), Check);
            ServiceCoverageChecks.Run(Path.Combine(root, "services"), Check);
            LighterWorkChecks.Run(Path.Combine(root, "lighter"), Check);
            MovedSourceChecks.Run(Path.Combine(root, "moved"), Check);
            Version41Checks.Run(Path.Combine(root, "4.1.0"), Check);
            RunnerWorkflowChecks.Run(Path.Combine(root, "workflow"), Check);
            SourceStatusChecks.Run(Path.Combine(root, "sources and status"), Check);

            SafetyFeatureChecks.Run(Path.Combine(root, "safety"), Check, (action, type, message) =>
            {
                try { action(); }
                catch (Exception ex) when (type.IsInstanceOfType(ex)) { _checks++; return; }
                throw new Exception(message);
            });

            InstallerChecks.Run(Path.Combine(root, "installer"), Check);

            UpdateChecks.Run(Path.Combine(root, "updater"), Check, (action, type, message) =>
            {
                try { action(); }
                catch (Exception ex) when (type.IsInstanceOfType(ex)) { _checks++; return; }
                throw new Exception(message);
            });

            Console.WriteLine($"PASS: {_checks} storage checks (save import/restore transactions, ownership-checked deletion, link safety, folder validation, settings recovery, game data deletes, own-mod import, save titles and rotating backups, installed saves and save profiles, updater packages and portable swap, SimpLoaderVI Setup install/takeover/uninstall, problem reports, checked backups, previous builds, build leftovers, launch presets).");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("FAIL: " + ex.Message);
            return 1;
        }
        finally
        {
            try { SafeStorage.DeleteTreeNoFollow(root); } catch { /* temp fixture */ }
        }
    }

    /// <summary>The same steps as the app's ReplaceSavesFolder.</summary>
    private static void StageAndSwap(string zip, string saves)
    {
        var staging = SafeStorage.StageSavesFromZip(zip, saves);
        try { SafeStorage.SwapDirectory(staging, saves); }
        finally { if (Directory.Exists(staging)) SafeStorage.DeleteTreeNoFollow(staging); }
    }
}
