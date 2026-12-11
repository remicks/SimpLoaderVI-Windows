// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class InstalledLibraryChecks
{
    public static void Run(Action<bool, string> check)
    {
        check(RepositoryDetection.InspectCargo("[workspace]\nmembers = [\"apps/larp\"]\n[workspace.dependencies]\n").Kind == "larp", "Larp workspace must be detected from its package path.");
        check(RepositoryDetection.InspectCargo("[package]\nname = \"victory\"\nversion = \"1.0\"\n").Kind == "victory", "Standalone VIctory package must be detected.");
        check(RepositoryDetection.InspectCargo("[package]\nname = 'larp'\n").Kind == "larp", "Quoted Larp package must be detected.");
        check(RepositoryDetection.InspectCargo("[workspace]\nmembers = [\"apps/larp\", \"apps/victory\"]").Kind == "unknown", "Mixed packages must require explicit selection.");
        check(RepositoryDetection.InspectCargo("# members = [\"apps/larp\"]\n[package]\nname = 'unrelated'\n").Kind == "unknown", "Comments and unrelated packages must not classify a repository.");
        check(RepositoryDetection.InspectCargo("[package]\nname = 'unrelated'\ndescription = 'apps/larp'\n").Kind == "unknown", "Description text must not classify a repository.");
        check(RepositoryDetection.InspectCargo(new string('x', 262145)).Kind == "unknown", "Oversized manifests must be rejected.");
        check(RepositoryDetection.ManifestApi("https://github.com/example/project.git") == "https://api.github.com/repos/example/project/contents/Cargo.toml", "Detection must use the selected repository's fixed manifest API.");
        check(RepositoryDetection.ManifestApi("http://github.com/example/project") == null && RepositoryDetection.ManifestApi("https://example.invalid/project/repo") == null && RepositoryDetection.ManifestApi("https://github.com/a/b/tree/main") == null, "Unsafe and unsupported detection URLs must remain manual.");
        try
        {
            new LaunchService().Launch(new RunnerProfile { Id = "custom-native", RepositoryKind = "larp" }, "missing", "missing", _ => { }).GetAwaiter().GetResult();
            check(false, "A native repository must never enter the generic launch path.");
        }
        catch (InvalidOperationException) { check(true, "Native repository launch guard."); }
        var rootForRuntime = Path.Combine(Path.GetTempPath(), "SimpLoaderVI-runtime-evidence-" + Guid.NewGuid().ToString("N"));
        var previousRoot = RunnerService.CustomRunnersRoot;
        RunnerService.CustomRunnersRoot = rootForRuntime;
        var damaged = new RunnerProfile { Id = "fixture-damaged", Name = "Damaged runtime", Exe = @"target\release\victory.exe" };
        var runtimeFolder = RuntimePackages.DirectoryFor(damaged); Directory.CreateDirectory(runtimeFolder);
        var manifest = Path.Combine(runtimeFolder, ".simploader-runtime.json");
        try
        {
            foreach (var content in new[] { "{broken", "{\"Schema\":1,\"Exe\":null,\"Version\":\"test\",\"Files\":[]}", "{\"Schema\":1,\"Exe\":\"victory.exe\",\"Version\":\"test\",\"Files\":[]}" })
            {
                File.WriteAllText(manifest, content);
                check(!InstalledRunnerLibrary.Available(() => new RunnerService().IsInstalled(damaged)), "Damaged/incomplete runtime metadata must not crash installation detection.");
            }
            var healthy = new RunnerProfile { Id = "fixture-healthy", Name = "Healthy fixture" };
            var migrated = InstalledRunnerLibrary.Migrate(new[] { damaged, healthy }, p => p == healthy || new RunnerService().IsInstalled(p), false, false);
            check(migrated.SequenceEqual(new[] { "runner:fixture-healthy" }), "Migration must keep installed runners and survive one damaged runtime.");
        }
        finally
        {
            RunnerService.CustomRunnersRoot = previousRoot;
            File.Delete(manifest); Directory.Delete(runtimeFolder); Directory.Delete(Path.GetDirectoryName(runtimeFolder)!); Directory.Delete(rootForRuntime);
        }
        var config = new AppConfig { LibraryRunners = [] };
        var source = new RunnerProfile { Id = "sandbar", Name = "SandBar" };
        var custom = new RunnerProfile { Id = "custom-test", Name = "My runner", GitUrl = "https://github.com/example/runner" };
        var profiles = new[] { new RunnerProfile { Id = "nvidia", Name = "Darner" }, source, custom };
        List<InstalledRunnerEntry> Build() => InstalledRunnerLibrary.Build(config, profiles);
        check(InstalledRunnerLibrary.Build(config, profiles.Take(2)).Count == 0, "A new installation must start with an empty Library.");
        check(InstalledRunnerLibrary.Migrate(profiles.Take(2), p => p == source, true, true).SequenceEqual(new[] { "runner:nvidia", "tool:revictory", "runner:sandbar" }),
            "Updating from an older version must keep every installed built-in runner in the Library.");
        check(InstalledRunnerLibrary.Migrate(profiles.Take(2), _ => false, false, false).Count == 0, "Nothing installed must migrate to an empty Library.");
        config.LibraryRunners.Add("tool:revictory"); config.LibraryRunners.Add("runner:nvidia");
        check(InstalledRunnerLibrary.Build(config, profiles.Take(2)).Select(x => x.Name).SequenceEqual(new[] { "Darner", "ReVIctory" }), "Added built-in runners must appear, installed or not, in a fixed order.");
        check(InstalledRunnerLibrary.KeyOf(profiles[0]) == "runner:nvidia" && InstalledRunnerLibrary.KeyOf(source) == "runner:sandbar", "Darner's catalog entry must share Darner's Library key.");
        config.LibraryRunners.Add("runner:sandbar");
        var loader = new LocalLoader { Id = "batch", Name = "Local CMD", FilePath = "missing-fixture.cmd" };
        config.LocalLoaders.Add(loader);
        check(Build().Select(x => x.Key).SequenceEqual(new[] { "runner:nvidia", "tool:revictory", "runner:sandbar", "runner:custom-test", "loader:batch" }),
            "Built-in, custom and local runners must share the Library; a local runner whose file is missing stays so it can be fixed.");
        config.RunnerIcons["loader:batch"] = "star";
        var restored = ConfigService.Normalize(JsonSerializer.Deserialize<AppConfig>(JsonSerializer.Serialize(config))!);
        check(RunnerIcons.Resolve(restored, "loader:batch").Id == "star", "A saved icon must survive settings reload.");
        check(restored.LibraryRunners?.SequenceEqual(config.LibraryRunners) == true, "The Library must survive settings reload.");
        check(JsonSerializer.Deserialize<AppConfig>("{}")!.LibraryRunners == null, "Settings from an older version must be recognised for migration.");
        check(Build().Last().IconId == "star", "The Library must project the saved icon.");
        config.RunnerIcons["runner:sandbar"] = "file:///invalid.ico";
        check(RunnerIcons.Resolve(config, "runner:sandbar").Id == "gamepad", "Unknown/imported icon identifiers must fall back safely.");
        check(!ConfigService.Normalize(config).RunnerIcons.ContainsKey("runner:sandbar"), "Normalization must drop unsupported icon values.");
        check(RunnerIcons.Choices.Select(x => x.Id).Distinct().Count() == RunnerIcons.Choices.Count, "Icon IDs must be unique.");
        config.LibraryRunners.Remove("runner:nvidia"); config.LibraryRunners.Remove("runner:sandbar");
        check(Build().Select(x => x.Key).SequenceEqual(new[] { "tool:revictory", "runner:custom-test", "loader:batch" }), "Removing a built-in runner from the Library must hide only that entry.");
        check(config.LocalLoaders.Single() == loader, "Refreshing the Library must preserve registrations.");
        check(SimpLoaderVI.MainWindow.SuggestedLocalName(@"C:\Games\LarpCity\series-x.cmd") == "LarpCity (series-x)" && SimpLoaderVI.MainWindow.SuggestedLocalName(@"C:\x\darner.exe") == "darner",
            "Add runners must suggest a readable name for a picked file.");
        // Settings > Launch from the tray menu lists the Library, local runners included, with the ids LaunchTarget starts.
        config.LibraryRunners.Add("runner:nvidia"); config.LibraryRunners.Add("runner:sandbar");
        check(Build().Select(SimpLoaderVI.MainWindow.TrayId).SequenceEqual(new[] { "nvidia", "tool:revictory", "sandbar", "custom-test", "loader:batch" }),
            "The tray launch choice must offer every Library runner, including repositories and local runners added on this PC.");
        // Preferences imported from another copy must not erase this copy's icon choices.
        var root = Path.Combine(Path.GetTempPath(), "SimpLoaderVI-icons-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        var zip = Path.Combine(root, "preferences.zip");
        try
        {
            SettingsTransfer.Export(new AppConfig { RunnerIcons = new() { ["runner:nvidia"] = "bolt" } }, Path.Combine(root, "missing.json"), zip, new());
            var result = SettingsTransfer.Import(zip, config);
            check(result.Config.RunnerIcons.GetValueOrDefault("loader:batch") == "star" && result.Config.RunnerIcons.GetValueOrDefault("runner:nvidia") == "bolt", "Icon import must merge stable IDs without deleting unrelated choices.");
        }
        finally { if (File.Exists(zip)) File.Delete(zip); Directory.Delete(root); }
    }
}
