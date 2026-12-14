// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

// 4.1.0: git's empty config file, PATH quote cleaning, the game exe check, the settings backup, --play requests and
// release checksum files. Everything works in a disposable folder; nothing is downloaded or started.
internal static class Version41Checks
{
    public static void Run(string root, Action<bool, string> check)
    {
        Directory.CreateDirectory(root);

        // Git reads an empty file in place of the user's config, emptied again when something wrote to it.
        var gitFolder = Path.Combine(root, "git");
        var empty = ProcessRunner.EmptyGitConfigFile(gitFolder);
        check(empty == Path.Combine(gitFolder, "empty.gitconfig") && File.Exists(empty) && new FileInfo(empty).Length == 0, "Git gets a real empty config file.");
        File.WriteAllText(empty, "[credential]\n\thelper = manager\n");
        check(ProcessRunner.EmptyGitConfigFile(gitFolder) == empty && new FileInfo(empty).Length == 0, "A setting written into it is cleared before the next git run.");
        var blocker = Path.Combine(root, "not-a-folder");
        File.WriteAllText(blocker, "x");
        check(ProcessRunner.EmptyGitConfigFile(blocker) == "NUL", "When the file can't be made, NUL is used as before.");

        // PATH quotes.
        const string quoted = "C:\\Windows;\";C:\\Program Files\\NVIDIA Corporation\\NVIDIA NvDLISR\";;C:\\Tools";
        check(ProcessRunner.QuotedPathEntries(quoted) == 2, "Quoted PATH entries are counted.");
        check(ProcessRunner.CleanPathValue(quoted) == "C:\\Windows;C:\\Program Files\\NVIDIA Corporation\\NVIDIA NvDLISR;C:\\Tools", "Quotes and the entries left empty are taken out of PATH.");
        var env = new Dictionary<string, string?> { ["Path"] = quoted };
        ProcessRunner.CleanPath(env);
        check(env.Count == 1 && env["Path"]!.IndexOf('"') < 0, "CleanPath cleans PATH whatever its letter case.");
        var fine = new Dictionary<string, string?> { ["PATH"] = "C:\\A;;C:\\B" };
        ProcessRunner.CleanPath(fine);
        check(fine["PATH"] == "C:\\A;;C:\\B", "A PATH without quotes is left exactly as it was.");

        // The game exe: 32-bit programs and runners are refused, the 64-bit game and unreadable headers pass.
        var game = Path.Combine(root, "game");
        Directory.CreateDirectory(game);
        var x64 = Path.Combine(game, GameExe.KnownName); File.WriteAllBytes(x64, Image(0x20B));
        var x86 = Path.Combine(game, "setup.exe"); File.WriteAllBytes(x86, Image(0x10B));
        var cut = Path.Combine(game, "cut.exe"); File.WriteAllBytes(cut, Image(0x10B)[..0x44]);
        var darner = Path.Combine(game, "darner.exe"); File.WriteAllBytes(darner, Image(0x20B));
        check(GameExe.Problem(x64) == null, "The 64-bit game exe is accepted.");
        check(GameExe.Problem(x86) == GameExe.NotThe64BitGame, "A 32-bit program is refused with its own message.");
        check(GameExe.Problem(cut) == null, "An unreadable header is let through, never guessed.");
        check(GameExe.Problem(darner) == GameExe.RunnerAsGame && GameExe.Problem(Path.Combine(game, "Victory.EXE")) == GameExe.RunnerAsGame, "A runner chosen as the game is refused.");

        // Settings: the file a save replaces is kept, and used when the settings file is damaged.
        var settings = Path.Combine(root, "settings", "settings.json");
        var service = new ConfigService(settings);
        service.Load();
        check(service.Save(new AppConfig { GameFolder = @"D:\First" }), "First save succeeds.");
        check(!File.Exists(service.BackupFile), "A first save has nothing to keep.");
        check(service.Save(new AppConfig { GameFolder = @"D:\Second" }), "Second save succeeds.");
        check(File.Exists(service.BackupFile) && File.ReadAllText(service.BackupFile).Contains("First", StringComparison.Ordinal), "The replaced settings are kept as the backup.");
        File.WriteAllText(settings, "{ broken");
        var restoredService = new ConfigService(settings);
        var restored = restoredService.Load();
        check(restored.GameFolder == @"D:\First" && restoredService.LoadProblem?.Contains("restored", StringComparison.Ordinal) == true,
            "A damaged settings file falls back to the backup, and says so.");
        check(restoredService.Save(new AppConfig { GameFolder = @"D:\Third" }) && File.ReadAllText(restoredService.BackupFile).Contains("First", StringComparison.Ordinal),
            "The damaged file never becomes the backup.");
        check(restoredService.Save(new AppConfig { GameFolder = @"D:\Fourth" }) && File.ReadAllText(restoredService.BackupFile).Contains("Third", StringComparison.Ordinal),
            "After a good save the backup moves on again.");
        File.Delete(restoredService.BackupFile);
        File.WriteAllText(settings, "{ broken");
        check(new ConfigService(settings).Load().GameFolder == new AppConfig().GameFolder, "Without a backup, a damaged file still gives the defaults.");

        // Missing and null primary files are not first-run settings when a valid backup exists.
        var recoveryPath = Path.Combine(root, "settings-recovery", "config.json");
        var seed = new ConfigService(recoveryPath);
        seed.Load();
        check(seed.Save(new AppConfig { GameFolder = @"D:\Kept" }) && seed.Save(new AppConfig { GameFolder = @"D:\MoreRecent" }),
            "Prepare a current settings file and a previous version.");
        var backupContents = File.ReadAllText(seed.BackupFile);
        File.Delete(recoveryPath);
        var missing = new ConfigService(recoveryPath);
        var missingSettings = missing.Load();
        check(missingSettings.GameFolder == @"D:\Kept" && missing.LoadProblem?.Contains("missing", StringComparison.Ordinal) == true,
            "A missing primary settings file recovers the backup and explains the fallback.");
        check(missing.Save(missingSettings) && File.Exists(recoveryPath) && File.ReadAllText(seed.BackupFile) == backupContents,
            "Saving after missing-file recovery recreates the primary without replacing the backup.");
        File.WriteAllText(recoveryPath, "null");
        var nullPrimary = new ConfigService(recoveryPath);
        var recovered = nullPrimary.Load();
        check(recovered.GameFolder == @"D:\Kept" && nullPrimary.LoadProblem?.Contains("restored", StringComparison.Ordinal) == true
            && Directory.GetFiles(Path.GetDirectoryName(recoveryPath)!, "config.json.damaged-*").Length == 1,
            "A null primary is treated as damaged and preserved; recover the valid backup, not defaults.");
        check(nullPrimary.Save(recovered) && File.ReadAllText(seed.BackupFile) == backupContents,
            "Saving after null-file recovery does not rotate the bad file into the backup.");
        File.WriteAllText(recoveryPath, "null");
        check(nullPrimary.Save(new AppConfig { GameFolder = @"D:\New" }) && File.ReadAllText(seed.BackupFile) == backupContents,
            "A primary damaged after the app loaded it must not replace the last valid backup either.");
        File.Delete(recoveryPath);
        File.WriteAllText(seed.BackupFile, "null");
        var invalidBackup = new ConfigService(recoveryPath);
        check(invalidBackup.Load().GameFolder == new AppConfig().GameFolder && invalidBackup.LoadProblem == null,
            "A null backup is not reported as recovered settings.");

        // --play.
        check(PlayCommand.Requested(["--play", "nvidia"]) == "nvidia" && PlayCommand.Requested(["/PLAY", "loader:3f2a"]) == "loader:3f2a"
            && PlayCommand.Requested(["--play"]) == null && PlayCommand.Requested(["--startup"]) == null, "--play reads the runner id that follows it.");
        foreach (var bad in new[] { @"..\x", @"C:\Games\victory.exe", "a b", "-x", "", new string('a', 121), "tool:re\"victory" })
            check(!PlayCommand.IsValidId(bad) && PlayCommand.Requested(["--play", bad]) == null, "A path or odd text is never a runner id: " + bad);
        check(PlayCommand.Arguments("tool:revictory") == "--play \"tool:revictory\"", "A shortcut passes the id as one quoted argument.");
        var requests = Path.Combine(root, "requests");
        check(PlayCommand.Leave(requests, "nvidia") && PlayCommand.Take(requests) == "nvidia" && PlayCommand.Take(requests) == null, "A request is taken once.");
        PlayCommand.Leave(requests, "nvidia");
        check(PlayCommand.Take(requests, DateTime.UtcNow.AddMinutes(5)) == null && PlayCommand.Take(requests) == null, "A stale request is dropped, not played later.");
        File.WriteAllText(Path.Combine(requests, "play-request.txt"), @"C:\evil.exe");
        check(PlayCommand.Take(requests) == null, "A request that isn't a runner id is dropped.");

        // Release checksum files when GitHub gives no digest.
        const string page = "https://github.com/example/larp/releases/download/";
        static string A(string name, string url, long size, string? digest = null) =>
            $$"""{"name":"{{name}}","browser_download_url":"{{url}}","size":{{size}}{{(digest == null ? "" : $",\"digest\":\"{digest}\"")}}}""";
        var hash = new string('a', 64);
        var json = "[" + string.Join(",",
            $$"""{"tag_name":"v3","draft":false,"prerelease":false,"assets":[{{A("larp-v3-windows-FULL.zip", page + "v3/larp-v3-windows-FULL.zip", 10, "sha256:" + hash)}}]}""",
            $$"""{"tag_name":"v2","draft":false,"prerelease":false,"assets":[{{A("SHA256SUMS.txt", page + "v2/SHA256SUMS.txt", 100)}},{{A("larp-v2-windows-FULL.zip", page + "v2/larp-v2-windows-FULL.zip", 10)}}]}""",
            $$"""{"tag_name":"v1","draft":false,"prerelease":false,"assets":[{{A("larp-v1-windows-FULL.zip.sha256", page + "v1/larp-v1-windows-FULL.zip.sha256", 90)}},{{A("larp-v1-windows-FULL.zip", page + "v1/larp-v1-windows-FULL.zip", 10)}}]}""",
            $$"""{"tag_name":"v0","draft":false,"prerelease":false,"assets":[{{A("larp-v0-windows-FULL.zip", page + "v0/larp-v0-windows-FULL.zip", 10)}}]}""",
            $$"""{"tag_name":"vX","draft":false,"prerelease":false,"assets":[{{A("SHA256SUMS.txt", "https://evil.example/example/larp/releases/download/vX/SHA256SUMS.txt", 100)}},{{A("larp-vX-windows-FULL.zip", page + "vX/larp-vX-windows-FULL.zip", 10)}}]}""") + "]";
        check(NativePackages.ParseAssets(json, "example/larp").Select(a => a.Tag).SequenceEqual(["v3"]), "Packages with a GitHub digest are verified by it, as before.");
        var undigested = NativePackages.ParseUndigestedGitHubReleases(json, "example/larp");
        check(undigested.Select(r => r.Tag).SequenceEqual(["v2", "v1"]), "Without a digest, a package is offered only when its release publishes a checksum file on the same repository.");
        check(undigested[0].SumsUrl.EndsWith("/v2/SHA256SUMS.txt", StringComparison.Ordinal) && undigested[1].SumsUrl == ""
            && undigested[1].Sidecars?.GetValueOrDefault("larp-v1-windows-FULL.zip")?.EndsWith(".zip.sha256", StringComparison.Ordinal) == true,
            "The checksum list and the per-file .sha256 are both found.");
        check(NativePackages.ParseSidecar(hash + "  larp-v1-windows-FULL.zip\n") == hash.ToUpperInvariant() && NativePackages.ParseSidecar("not a hash") == null
            && NativePackages.ParseSidecar("") == null, "A .sha256 file gives its hash, or nothing.");
    }

    /// <summary>Just enough of a PE image for its header: DOS stub, "PE", COFF header, optional header magic.</summary>
    private static byte[] Image(ushort magic)
    {
        var optional = magic == 0x20B ? 240 : 224;
        var bytes = new byte[0x40 + 24 + optional];
        bytes[0] = (byte)'M'; bytes[1] = (byte)'Z';
        BitConverter.GetBytes(0x40).CopyTo(bytes, 0x3C);
        "PE"u8.CopyTo(bytes.AsSpan(0x40));
        BitConverter.GetBytes((ushort)(magic == 0x20B ? 0x8664 : 0x14C)).CopyTo(bytes, 0x44);
        BitConverter.GetBytes((ushort)optional).CopyTo(bytes, 0x54);
        BitConverter.GetBytes(magic).CopyTo(bytes, 0x58);
        return bytes;
    }
}
