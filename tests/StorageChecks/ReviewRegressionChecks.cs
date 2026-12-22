// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Threading.Channels;
using SimpLoaderVI;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class ReviewRegressionChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        Directory.CreateDirectory(root);
        const string secret = "fixture-sensitive-value";
        var redacted = Redact.Text("Authorization: Bearer " + secret + "\nAPI_KEY=" + secret + "\nhttps://example.org/?token=" + secret);
        check(!redacted.Contains(secret), "Reports must remove bearer, API-key and query-token values.");
        var file = Path.Combine(root, "config.json");
        var config = new ConfigService(file);
        check(config.Save(new AppConfig { UiFont = "Tahoma" }), "Initial config write must succeed.");
        using (var locked = new FileStream(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            check(!config.Save(new AppConfig()), "A locked config must return failure.");
            var readOnly = new ConfigService(file); readOnly.Load();
            check(!readOnly.Save(new AppConfig()) && readOnly.LastSaveError != null, "A blocked save must report failure.");
        }
        check(File.ReadAllText(file).Contains("Tahoma"), "Failed writes must keep existing settings.");
        var settings = new AppConfig(); settings.TrustedSources.Add("darner|https://example.org/source");
        var zip = Path.Combine(root, "settings.zip");
        SettingsTransfer.Export(settings, Path.Combine(root, "absent"), zip);
        check(SettingsTransfer.Import(zip, new AppConfig()).Config.TrustedSources.Count == 0, "Trust approvals must never transfer.");

        var app = Path.Combine(root, "portable");
        var backup = Path.Combine(app, PortableUpdate.BackupFolderName);
        var extracted = Path.Combine(root, "new");
        Directory.CreateDirectory(backup); Directory.CreateDirectory(extracted);
        File.WriteAllText(Path.Combine(backup, "update-journal.json"), "{truncated");
        File.WriteAllText(Path.Combine(backup, "preserve.dll"), "old");
        File.WriteAllText(Path.Combine(extracted, "SimpLoaderVI.exe"), "new");
        check(PortableUpdate.IsInterrupted(PortableUpdate.ReadJournal(app)), "Malformed recovery must block another update.");
        try { PortableUpdate.Apply(extracted, app, "1.0.0", "2.0.0"); throw new Exception("Malformed recovery was overwritten."); }
        catch (InvalidOperationException) { check(File.ReadAllText(Path.Combine(backup, "preserve.dll")) == "old", "Recovery material must stay."); }

        // A write-ahead intent with no completed move must leave the current file intact during recovery.
        var intent = Path.Combine(root, "intent"); var intentBackup = Path.Combine(intent, PortableUpdate.BackupFolderName);
        Directory.CreateDirectory(intentBackup);
        File.WriteAllText(Path.Combine(intent, "SimpLoaderVI.exe"), "original");
        File.WriteAllText(Path.Combine(intentBackup, "update-journal.json"), """
            {"FromVersion":"1.0.0","ToVersion":"2.0.0","Completed":false,"Replaced":["SimpLoaderVI.exe"],"Added":[]}
            """);
        PortableUpdate.RestorePrevious(intent);
        check(File.ReadAllText(Path.Combine(intent, "SimpLoaderVI.exe")) == "original", "Unexecuted journal intent must preserve original file.");

        var sizes = new List<int>();
        LogRelay.PumpAsync(new StringReader(new string('x', 300000)), s => sizes.Add(s.Length)).GetAwaiter().GetResult();
        check(sizes.Sum() == 300000 && sizes.Max() <= LogRelay.MaxChunkChars, "Newline-free output must be pumped in bounded chunks without loss.");
        var channel = Channel.CreateUnbounded<string>();
        var log = Path.Combine(root, "bounded.log");
        for (var i = 0; i < 100; i++) channel.Writer.TryWrite(new string('x', 80));
        channel.Writer.Complete();
        LogRelay.WriteLogAsync(channel.Reader, log, 1000).GetAwaiter().GetResult();
        var logs = Directory.GetFiles(root, "bounded*.log");
        check(logs.Length == 3 && logs.All(p => new FileInfo(p).Length <= 1000), "Active and earlier logs must all respect the byte budget.");
        var childLog = Path.Combine(root, "relay-child.log");
        var childCode = Task.Run(() => LogRelay.RunAsync([LogRelay.Switch, Environment.ProcessPath!, "--relay-child \"hello with spaces & literal\"", childLog, root], childLog)).GetAwaiter().GetResult();
        check(childCode == 7 && File.ReadAllText(childLog).Contains("relay:hello with spaces & literal"), "Relay must preserve native argument values, drain logs and return the child exit code.");

        var previous = RunnerService.CustomRunnersRoot;
        RunnerService.CustomRunnersRoot = Path.Combine(root, "runners");
        try
        {
            var profile = new RunnerProfile { Id = "fixture", GitUrl = "https://example.org/owner/repo" };
            var source = RunnerService.SourceDir(profile); Directory.CreateDirectory(source);
            ProcessRunner.RunAsync("git", ["init"], source, _ => { }).GetAwaiter().GetResult();
            var edited = Path.Combine(source, "my-work.txt"); File.WriteAllText(edited, "preserve");
            var messages = new List<string>();
            var updated = new RunnerService().UpdateSourceAsync(profile, messages.Add).GetAwaiter().GetResult();
            check(!updated && File.ReadAllText(edited) == "preserve" && messages.Any(m => m.Contains(DownloadService.ImportOnlyMessage)), "Import-only blocks source acquisition and preserves existing files.");
        }
        finally { RunnerService.CustomRunnersRoot = previous; }
    }
}
