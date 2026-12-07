// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

// Problem reports with personal details hidden, checked save backups, the kept previous build, build leftovers and
// launch presets. Everything runs on disposable fixtures under the given root; the runners folder is pointed there
// for the checks and put back afterwards.
internal static class SafetyFeatureChecks
{
    public static void Run(string root, Action<bool, string> check, Action<Action, Type, string> throws)
    {
        // ---- Hiding personal details ----
        const string profile = @"C:\Users\fixtureperson";
        var redacted = Redact.Text(
            @"Log C:\Users\fixtureperson\AppData\Local\SimpLoaderVI\x.log, D:\Users\someoneelse\saves, C:\Users\Public\ok "
            + "mac 0A-1B-2C-3D-4E-5F steam 76561198012345678 mail fixture.person@example.com by fixtureperson on FIXTURE-PC; fixturepersons stays",
            "fixtureperson", "FIXTURE-PC", profile, profile + @"\AppData\Local", profile + @"\AppData\Roaming");
        check(redacted.Contains(@"%LOCALAPPDATA%\SimpLoaderVI\x.log"), "The local app data folder must become %LOCALAPPDATA%.");
        check(redacted.Contains(@"D:\Users\<user>\saves") && redacted.Contains(@"C:\Users\Public\ok"), "Other users' folders must be hidden, Public kept.");
        check(redacted.Contains("<mac>") && redacted.Contains("<steamid>") && redacted.Contains("<email>"), "MAC addresses, Steam IDs and emails must be hidden.");
        check(redacted.Contains("by <user> on <pc>") && redacted.Contains("fixturepersons stays"), "The user and computer names must be hidden as whole words only.");
        check(!redacted.Contains("fixtureperson\\") && !redacted.Contains("FIXTURE-PC"), "No personal name may be left in a path.");
        check(Redact.Text("dev build", "dev", "pc", null, null, null) == "<user> build" && Redact.Text("devices", "dev", "pc", null, null, null) == "devices",
            "A short user name must only match a whole word.");

        // ---- Problem report: fits in the address, keeps the newest lines ----
        var log = string.Join("\n", Enumerable.Range(1, 400).Select(i => $"line {i:D3} " + new string('x', 60)));
        var body = MainWindow.ProblemReportBody("SimpLoaderVI 9.9.9", "Runners", log, maxEscapedLength: 4000);
        check(Uri.EscapeDataString(body).Length <= 4000, "The report must fit the address length.");
        check(body.Contains("line 400") && !body.Contains("line 001") && body.Contains("…"), "The report must drop the oldest lines first and say so.");
        var url = MainWindow.ProblemReportUrl("A title", "Body & more");
        check(url.StartsWith("https://github.com/", StringComparison.Ordinal) && url.Contains("/issues/new?title=A%20title&body=Body%20%26%20more"), "The issue link must carry the escaped title and text.");

        // ---- Checked save backups ----
        var saves = Path.Combine(root, "safety-saves", "saves");
        Directory.CreateDirectory(Path.Combine(saves, "slot"));
        File.WriteAllText(Path.Combine(saves, "slot", "a.sav"), "one");
        File.WriteAllText(Path.Combine(saves, "b.sav"), "two");
        var backup = SaveBackups.CreateVerified(saves, new DateTime(2026, 12, 5, 10, 0, 0));
        check(backup != null && SaveBackups.DifferenceBetween(saves, backup) == null, "A checked backup must match the saves.");
        File.WriteAllText(Path.Combine(backup!, "b.sav"), "changed");
        check(SaveBackups.DifferenceBetween(saves, backup!)?.Contains("b.sav") == true, "A changed file must be found.");
        File.Delete(Path.Combine(backup!, "slot", "a.sav"));
        check(SaveBackups.DifferenceBetween(saves, backup!) != null, "A missing file must be found.");
        var emptySaves = Path.Combine(root, "safety-empty", "saves");
        Directory.CreateDirectory(emptySaves);
        check(SaveBackups.CreateVerified(emptySaves, DateTime.Now) == null, "Empty saves need no backup.");

        // ---- Previous build and build leftovers (runners folder pointed at the fixture) ----
        var before = RunnerService.CustomRunnersRoot;
        RunnerService.CustomRunnersRoot = Path.Combine(root, "safety-runners");
        try
        {
            var p = new RunnerProfile { Id = "fixture-runner", Exe = @"target\release\fixture.exe" };
            var exe = RunnerService.ExePath(p);
            Directory.CreateDirectory(Path.GetDirectoryName(exe)!);
            check(RunnerService.PreviousExe(p) == null, "A runner starts with no previous build.");
            RunnerService.KeepPreviousBuild(p, "v1");   // nothing built yet: nothing kept
            check(RunnerService.PreviousExe(p) == null, "Without a build nothing is kept.");

            File.WriteAllText(exe, "build-1");
            RunnerService.KeepPreviousBuild(p, "v1");
            File.WriteAllText(exe, "build-2");
            check(RunnerService.PreviousExe(p) is { } kept && File.ReadAllText(kept) == "build-1" && RunnerService.PreviousVersion(p) == "v1",
                "The build before an update must be kept with its version.");
            check(!Directory.EnumerateFiles(RunnerService.PreviousDir(p), "*.tmp").Any(), "No temporary copy may be left.");

            var restored = RunnerService.RestorePreviousBuild(p, "v2");
            check(restored == "v1" && File.ReadAllText(RunnerService.ExePath(p)) == "build-1", "Restore must put the previous build in use.");
            check(File.ReadAllText(RunnerService.PreviousExe(p)!) == "build-2" && RunnerService.PreviousVersion(p) == "v2", "Restore must keep the replaced build, so it can be undone.");
            check(RunnerService.RestorePreviousBuild(p, "v1") == "v2" && File.ReadAllText(RunnerService.ExePath(p)) == "build-2", "Restoring again must swap back.");
            check(!Directory.EnumerateFiles(Path.GetDirectoryName(exe)!, "*.restore").Any() && !Directory.EnumerateFiles(RunnerService.PreviousDir(p), "*.restore").Any(),
                "No restore copy may be left.");

            var outside = Path.Combine(root, "safety-outside");
            Directory.CreateDirectory(outside);
            File.WriteAllText(Path.Combine(outside, "keep.txt"), "keep");
            RunnerService.DeletePreviousBuild(p);
            check(RunnerService.PreviousExe(p) == null && Directory.Exists(RunnerService.PreviousRoot) && File.Exists(Path.Combine(outside, "keep.txt")),
                "Deleting the previous build must remove only that runner's folder.");
            throws(() => RunnerService.RestorePreviousBuild(p, "v2"), typeof(FileNotFoundException), "Restore without a previous build must fail.");

            var release = Path.GetDirectoryName(exe)!;
            foreach (var dir in new[] { Path.Combine(release, "deps"), Path.Combine(release, "incremental"), Path.Combine(release, "..", "debug", "deps") })
            {
                Directory.CreateDirectory(dir);
                File.WriteAllText(Path.Combine(dir, "obj.o"), new string('o', 100));
            }
            File.WriteAllText(Path.Combine(release, "keep.dll"), "dll");
            check(RunnerService.BuildLeftovers(p).Count == 3 && RunnerService.BuildLeftoversSize(p) == 300, "The build leftovers and their size must be found.");
            RunnerService.CleanBuildLeftovers(RunnerService.SourceDir(p), RunnerService.SourcesRoot);
            check(RunnerService.BuildLeftovers(p).Count == 0 && File.Exists(exe) && File.Exists(Path.Combine(release, "keep.dll")),
                "Cleaning must remove the leftovers and keep the exe and the files beside it.");
            Directory.CreateDirectory(Path.Combine(release, "deps"));
            throws(() => RunnerService.CleanBuildLeftovers(RunnerService.SourceDir(p), outside), typeof(Exception), "Cleaning must refuse folders outside the given container.");
            check(Directory.Exists(Path.Combine(release, "deps")), "A refused clean must leave the folder.");
        }
        finally
        {
            RunnerService.CustomRunnersRoot = before;
        }

        // ---- Launch presets: saved, read back, and bad entries skipped ----
        var file = Path.Combine(root, "safety-launch", "launch-options.json");
        var store = LaunchOptionsStore.Load(file);
        var options = new RunnerLaunchOptions { ExtraArgs = "--fast" };
        options.Env["A"] = "1";
        options.Presets.Add(new LaunchPreset { Name = "  Quick  ", ExtraArgs = "--quick", Env = new() { ["B"] = "2" } });
        options.Presets.Add(new LaunchPreset { Name = "Safe", ExtraArgs = "" });
        store.Set("runner", options);
        check(store.Save(file) == null, "Launch options with presets must save.");
        var read = LaunchOptionsStore.Load(file).Get("runner");
        check(read != null && read.ExtraArgs == "--fast" && read.Env["A"] == "1", "The options must read back.");
        check(read!.Presets.Select(x => x.Name).SequenceEqual(new[] { "Quick", "Safe" }) && read.Presets[0].Env["B"] == "2" && read.Presets[0].ExtraArgs == "--quick",
            "The presets must read back in order, names trimmed.");

        var presetsOnly = new RunnerLaunchOptions();
        presetsOnly.Presets.Add(new LaunchPreset { Name = "Only" });
        check(!presetsOnly.IsEmpty && presetsOnly.HasNoActiveOptions, "Presets alone are kept but change nothing at launch.");

        File.WriteAllText(file, """
            { "runners": { "r": { "env": {}, "extraArgs": "", "presets": [
              { "name": "Good", "env": {}, "extraArgs": "--x" },
              { "name": "", "env": {}, "extraArgs": "--empty-name" },
              { "name": "good", "env": {}, "extraArgs": "--duplicate" },
              { "name": "This name is far too long to be a launch preset name at all", "env": {}, "extraArgs": "" }
            ] } } }
            """);
        var lenient = LaunchOptionsStore.Load(file).Get("r");
        check(lenient?.Presets.Count == 1 && lenient.Presets[0].ExtraArgs == "--x", "Empty, repeated and too long preset names must be skipped.");
    }
}
