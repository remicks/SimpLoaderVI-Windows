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
        var damaged = new RunnerProfile { Id = "custom-damaged", Name = "Damaged runtime", Exe = @"target\release\victory.exe" };
        var runtimeFolder = RuntimePackages.DirectoryFor(damaged); Directory.CreateDirectory(runtimeFolder);
        var manifest = Path.Combine(runtimeFolder, ".simploader-runtime.json");
        try
        {
            foreach (var content in new[] { "{broken", "{\"Schema\":1,\"Exe\":null,\"Version\":\"test\",\"Files\":[]}", "{\"Schema\":1,\"Exe\":\"victory.exe\",\"Version\":\"test\",\"Files\":[]}" })
            {
                File.WriteAllText(manifest, content);
                check(!InstalledRunnerLibrary.Available(() => new RunnerService().IsInstalled(damaged)), "Damaged/incomplete runtime metadata must not crash installation detection.");
            }
            var healthy = new RunnerProfile { Id = "custom-healthy", Name = "Healthy fixture" };
            var projected = InstalledRunnerLibrary.Build(new AppConfig(), new[] { damaged, healthy }, p => p == healthy || new RunnerService().IsInstalled(p), false, false, false, _ => false);
            check(projected.Count == 1 && projected.Single().Profile == healthy, "One damaged runtime must not hide or break unrelated installed entries.");
        }
        finally
        {
            RunnerService.CustomRunnersRoot = previousRoot;
            File.Delete(manifest); Directory.Delete(runtimeFolder); Directory.Delete(Path.GetDirectoryName(runtimeFolder)!); Directory.Delete(rootForRuntime);
        }
        var config = new AppConfig();
        var source = new RunnerProfile { Id = "sandbar", Name = "SandBar" };
        var custom = new RunnerProfile { Id = "custom-test", Name = "My runner" };
        var profiles = new[] { new RunnerProfile { Id = "nvidia", Name = "Darner" }, source, custom };
        var installed = new HashSet<string>();
        var files = new HashSet<string>();
        List<InstalledRunnerEntry> Build(bool darner = false, bool fox = false, bool revi = false) =>
            InstalledRunnerLibrary.Build(config, profiles, p => installed.Contains(p.Id), darner, fox, revi, files.Contains);
        check(Build().Count == 0, "First run must have an empty installed Library.");
        check(Build(true, true, true).Select(x => x.Name).SequenceEqual(new[] { "Darner", "FoxHound", "ReVIctory" }), "Standalone installation evidence must determine the visible entries.");
        installed.Add(source.Id); installed.Add(custom.Id);
        var loader = new LocalLoader { Id = "batch", Name = "Local CMD", FilePath = "fixture.cmd" };
        config.LocalLoaders.Add(loader);
        check(Build().Count == 2, "Missing local loader must not appear installed.");
        files.Add(loader.FilePath);
        check(Build().Select(x => x.Key).SequenceEqual(new[] { "runner:sandbar", "runner:custom-test", "loader:batch" }), "Source, custom and local registrations must share the installed Library.");
        config.RunnerIcons["loader:batch"] = "star";
        var restored = ConfigService.Normalize(JsonSerializer.Deserialize<AppConfig>(JsonSerializer.Serialize(config))!);
        check(RunnerIcons.Resolve(restored, "loader:batch").Id == "star", "A saved icon must survive settings reload.");
        check(Build().Last().IconId == "star", "Installed Library must project the saved icon.");
        config.RunnerIcons["runner:sandbar"] = "file:///invalid.ico";
        check(RunnerIcons.Resolve(config, "runner:sandbar").Id == "gamepad", "Unknown/imported icon identifiers must fall back safely.");
        check(!ConfigService.Normalize(config).RunnerIcons.ContainsKey("runner:sandbar"), "Normalization must drop unsupported icon values.");
        check(RunnerIcons.Choices.Select(x => x.Id).Distinct().Count() == RunnerIcons.Choices.Count, "Icon IDs must be unique.");
        installed.Remove(custom.Id); files.Clear();
        check(Build().Single().Key == "runner:sandbar", "Removal and missing executables must be reflected without discarding registrations.");
        check(config.LocalLoaders.Single() == loader, "Refreshing Library must preserve unavailable registrations.");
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
