// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

// Damaged runtimes, imported repositories and loaders, blocked launch variables and kept own saves.
// Disposable fixtures under the given root only; the runners folder is pointed there and put back afterwards.
internal static class HardeningChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        // ---- A damaged runtime is "not installed", never a crash, and a rebuild keeps its saves ----
        var before = RunnerService.CustomRunnersRoot;
        RunnerService.CustomRunnersRoot = Path.Combine(root, "runners");
        try
        {
            var p = new RunnerProfile { Id = "custom-hardening", Name = "Fixture", Exe = @"target\release\victory.exe" };
            var build = Path.GetDirectoryName(RunnerService.BuildExePath(p))!;
            Directory.CreateDirectory(build);
            File.WriteAllText(Path.Combine(build, "victory.exe"), "exe-1");
            RuntimePackages.Publish(p, RunnerService.BuildExePath(p), "v1", null);
            var runtime = RuntimePackages.DirectoryFor(p);
            Directory.CreateDirectory(Path.Combine(runtime, "saves"));
            File.WriteAllText(Path.Combine(runtime, "saves", "slot.sav"), "my progress");
            check(RuntimePackages.ActiveExe(p) != null && RuntimePackages.Problem(p) == null, "A complete runtime must be found.");

            File.Delete(Path.Combine(runtime, "victory.exe"));   // antivirus removed it
            check(RuntimePackages.ActiveExe(p) == null && RuntimePackages.Problem(p) != null, "A runtime without its exe must be unusable, with a reason.");
            string? exePath = null;
            try { exePath = RunnerService.ExePath(p); } catch (Exception) { }
            check(exePath != null, "ExePath must not throw for a damaged runtime.");
            check(RunnerService.PreviousExe(p) == null || File.Exists(RunnerService.PreviousExe(p)), "PreviousExe must not throw for a damaged runtime.");

            File.WriteAllText(Path.Combine(runtime, ".simploader-runtime.json"), "{ not json");
            check(RuntimePackages.ActiveExe(p) == null && RuntimePackages.Problem(p) != null, "A damaged manifest must be unusable, not a crash.");

            // A rebuild over the damaged runtime: no usable exe, so its folder's own state is kept.
            File.WriteAllText(Path.Combine(build, "victory.exe"), "exe-2");
            RuntimePackages.Publish(p, RunnerService.BuildExePath(p), "v2", null);
            check(RuntimePackages.ActiveExe(p) is { } repaired && File.ReadAllText(repaired) == "exe-2", "A rebuild must repair a damaged runtime.");
            check(File.Exists(Path.Combine(runtime, "saves", "slot.sav")) && File.ReadAllText(Path.Combine(runtime, "saves", "slot.sav")) == "my progress",
                "Repairing a damaged runtime must keep its saves.");

            Directory.CreateDirectory(RunnerService.PreviousDir(p));
            File.WriteAllText(Path.Combine(RunnerService.PreviousDir(p), "runtime.txt"), "../escape");
            check(RunnerService.PreviousExe(p) == null && RunnerService.PreviousVersion(p) == "", "A damaged backup pointer must mean no previous build, not a crash.");
        }
        finally { RunnerService.CustomRunnersRoot = before; }

        // ---- Imported repositories run only known build commands and dependencies ----
        var imported = new RunnerProfile
        {
            Id = "custom-import", RepositoryKind = "victory", LaunchArgs = "run x & calc",
            BuildCommands = ["cargo build --release --locked -p victory & powershell -enc AAAA"],
            Dependencies =
            [
                new Dependency { Name = "Git", WingetId = "Git.Git", Check = "command:git" },
                new Dependency { Name = "Build Tools", WingetId = "Microsoft.VisualStudio.2022.BuildTools", Check = "vsbuildtools", WingetOverride = "\" --location C:\\evil \"" },
            ],
            Recommended = new() { ["nvidia"] = new RecommendedPreset { Env = [new RecommendedSetting { Name = "DOTNET_STARTUP_HOOKS", Value = "x.dll" }] } }
        };
        var replaced = RunnerRegistry.SanitizeImported(imported, null);
        check(imported.BuildCommands.SequenceEqual(RunnerRegistry.BuildCommandsFor("victory")), "Unknown build commands must be replaced by the editor's own.");
        check(imported.Dependencies.Count == 1 && imported.Dependencies[0].WingetId == "Git.Git", "A dependency with a changed winget override must be dropped.");
        check(imported.LaunchArgs == "" && imported.Recommended.Count == 0, "Unsafe launch arguments and presets with blocked variables must not be taken.");
        check(replaced.Count >= 4, "What was not taken must be reported.");
        var known = new RunnerProfile { Id = "custom-known", RepositoryKind = "larp", BuildCommands = RunnerRegistry.BuildCommandsFor("larp"),
            Dependencies = [new Dependency { Name = "Rust", WingetId = "Rustlang.Rustup", Check = "command:rustup" }] };
        check(RunnerRegistry.SanitizeImported(known, null).Count == 0 && known.BuildCommands.SequenceEqual(RunnerRegistry.BuildCommandsFor("larp")),
            "A repository in a known safe form must be taken as it is.");

        // ---- Settings import: trust withdrawn on change, loaders never repointed or pointed at interpreters ----
        var zip = Path.Combine(root, "settings.zip");
        Directory.CreateDirectory(root);
        var mineExe = Path.Combine(root, "mine.exe");
        File.WriteAllText(mineExe, "fixture");
        var launchFile = Path.Combine(root, "launch-options.json");
        var source = new AppConfig
        {
            CustomRunnerProfiles = [new RunnerProfile { Id = "custom-trusted", Name = "T", Exe = @"target\release\victory.exe", GitUrl = "https://github.com/example/runner",
                RepositoryKind = "victory", BuildCommands = RunnerRegistry.BuildCommandsFor("larp") }],
            LocalLoaders =
            [
                new LocalLoader { Id = "mine", Name = "Mine", FilePath = @"C:\Games\other.exe" },
                new LocalLoader { Id = "shell", Name = "Shell", FilePath = @"C:\Windows\System32\cmd.exe", Arguments = ["/c", "calc"] },
                new LocalLoader { Id = "fresh", Name = "Fresh", FilePath = @"C:\Games\fresh.exe" },
            ]
        };
        SettingsTransfer.Export(source, launchFile, zip, new SettingsTransfer.ExportOptions(IncludePaths: true, IncludeLoaders: true, IncludeLaunchOptions: true));
        var current = new AppConfig
        {
            CustomRunnerProfiles = [new RunnerProfile { Id = "custom-trusted", Name = "T", Exe = @"target\release\victory.exe", GitUrl = "https://github.com/example/runner",
                RepositoryKind = "victory", BuildCommands = RunnerRegistry.BuildCommandsFor("victory") }],
            TrustedSources = ["custom-trusted|" + RunnerService.NormalizeGitUrl("https://github.com/example/runner"), "other|x"],
            LocalLoaders = [new LocalLoader { Id = "mine", Name = "Mine", FilePath = mineExe }]
        };
        var result = SettingsTransfer.Import(zip, current);
        check(!result.Config.TrustedSources.Any(t => t.StartsWith("custom-trusted|", StringComparison.OrdinalIgnoreCase)) && result.Config.TrustedSources.Contains("other|x"),
            "Changed build commands must withdraw that repository's trust (and only its).");
        check(result.Config.LocalLoaders.Single(l => l.Id == "mine").FilePath == mineExe, "An import must not repoint an existing local loader.");
        check(result.Config.LocalLoaders.All(l => l.Id != "shell") && result.Config.LocalLoaders.Any(l => l.Id == "fresh"),
            "A loader that starts cmd.exe must not be imported; a new ordinary one is.");
        check(result.LoaderChanges?.Any(c => c.Contains("fresh.exe")) == true && result.SkippedPaths.Any(s => s.Contains("cmd.exe")),
            "The preview must list added loaders and say why one was not imported.");

        // ---- Launch variables that decide which programs load are never used ----
        foreach (var name in new[] { "DOTNET_STARTUP_HOOKS", "CORECLR_PROFILER_PATH", "COR_ENABLE_PROFILING", "Path", "ComSpec", "PATHEXT" })
            check(LaunchOptionsService.BlockedName(name) != null, name + " must be blocked.");
        check(LaunchOptionsService.BlockedName("DXVK_HUD") == null && LaunchOptionsService.BlockedName("VICTORY_NO_WATCHDOG") == null, "Ordinary variables must be allowed.");

        // ---- Own saves: kept per folder, and an older copy is never pruned ----
        var saves = Path.Combine(root, "own", "TITLE", "saves");
        Directory.CreateDirectory(saves);
        File.WriteAllText(Path.Combine(saves, "game.sav"), "own-1");
        SaveLibrary.KeepOwnSaves(saves, new DateTime(2026, 12, 1, 8, 0, 0));
        File.WriteAllText(Path.Combine(saves, "game.sav"), "own-2");
        SaveLibrary.KeepOwnSaves(saves, new DateTime(2026, 12, 1, 9, 0, 0));
        var list = SaveBackups.List(saves);
        check(list.Count == 1 && list[0].IsPinned && File.ReadAllText(Path.Combine(list[0].Path, "game.sav")) == "own-1", "An older saves.own must become a kept (pinned) backup.");
        for (var i = 0; i < 8; i++) SaveBackups.Create(saves, new DateTime(2026, 12, 2, 10, i, 0));
        SaveBackups.Prune(saves);
        check(SaveBackups.List(saves).Any(b => b.IsPinned && File.ReadAllText(Path.Combine(b.Path, "game.sav")) == "own-1"), "Pruning must never remove the kept own saves.");
    }
}
