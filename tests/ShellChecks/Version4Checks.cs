// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

/// <summary>Checks for 4.0.0: the Auto Save index, finding runners, tagged versions, LarpCity links and themed message boxes.</summary>
internal static class Version4Checks
{
    public static void Run(Action<bool, string> check)
    {
        // Auto Save reads a plain list of zip names; a literal % in a name is escaped, and paths or other files are skipped.
        var saves = SimpLoaderVI.MainWindow.ParseAutoSaveIndex("[\"%100 Story.zip\", \"Chapter 1.zip\", \"../evil.zip\", \"sub/x.zip\", \"notes.txt\", 5]");
        check(saves.Count == 2 && saves[0].Name == "%100 Story" && saves[0].Url.EndsWith("/saves/%25100%20Story.zip", StringComparison.Ordinal) && saves[1].Name == "Chapter 1",
            "The Auto Save index must keep only plain .zip names and escape them.");
        try { SimpLoaderVI.MainWindow.ParseAutoSaveIndex("{\"a\":1}"); check(false, "An Auto Save index that isn't a list must be refused."); }
        catch (InvalidDataException) { check(true, ""); }

        // Finding runners: only reads names, skips app data and links, honours exclusions and depth.
        var root = Path.Combine(Path.GetTempPath(), "SimpLoaderVI-finder-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(root, "Runners", "VIctory-bogdy", "target", "release"));
            File.WriteAllText(Path.Combine(root, "Runners", "VIctory-bogdy", "target", "release", "victory.exe"), "");
            Directory.CreateDirectory(Path.Combine(root, "LarpCity"));
            File.WriteAllText(Path.Combine(root, "LarpCity", "series-x.cmd"), "");
            File.WriteAllText(Path.Combine(root, "LarpCity", "larp.exe"), "");
            Directory.CreateDirectory(Path.Combine(root, "AppData", "x"));
            File.WriteAllText(Path.Combine(root, "AppData", "x", "victory.exe"), "");
            Directory.CreateDirectory(Path.Combine(root, "Known"));
            File.WriteAllText(Path.Combine(root, "Known", "darner.exe"), "");
            Directory.CreateDirectory(Path.Combine(root, "a", "b", "c", "d", "e", "f", "g"));
            File.WriteAllText(Path.Combine(root, "a", "b", "c", "d", "e", "f", "g", "vodka.exe"), "");
            var (found, truncated) = RunnerFinder.Scan([root], f => RunnerFinder.IsUnder(f, Path.Combine(root, "Known")));
            var names = found.Select(f => Path.GetRelativePath(root, f.Path)).ToList();
            check(!truncated && names.Count == 2 && names.Contains(Path.Combine("Runners", "VIctory-bogdy", "target", "release", "victory.exe")) && names.Contains(Path.Combine("LarpCity", "series-x.cmd")),
                "Finding runners must list victory.exe and a Larp launch script, and skip larp.exe beside scripts, AppData, excluded folders and folders too deep: " + string.Join(", ", names));
            check(SimpLoaderVI.MainWindow.SuggestedLocalName(Path.Combine(root, "Runners", "VIctory-bogdy", "target", "release", "victory.exe")) == "VIctory-bogdy (victory)",
                "A found victory.exe must be named after its project folder, not its build folder.");
        }
        finally { try { Directory.Delete(root, recursive: true); } catch (IOException) { } }
        check(RunnerFinder.FixedDrives().Count > 0 && RunnerFinder.FixedDrives().All(d => Path.IsPathRooted(d)), "Every fixed drive must be offered for the search.");

        // Newest tagged version: annotated tags use their commit, pre-releases lose to versions, odd names are ignored.
        var a = new string('a', 40); var b = new string('b', 40); var c = new string('c', 40); var d = new string('d', 40);
        var latest = RunnerService.LatestTag([$"{a}\trefs/tags/v1.9.0", $"{b}\trefs/tags/v1.10.0", $"{c}\trefs/tags/v1.10.0^{{}}", $"{d}\trefs/tags/v2.0.0-rc1", $"{d}\trefs/tags/-bad1.0", "junk"]);
        check(latest is { Tag: "v1.10.0" } l && l.Commit == c, "The newest tag must be v1.10.0 at its annotated commit, ahead of v1.9.0 and the release candidate.");
        check(RunnerService.LatestTag([$"{d}\trefs/tags/v2.0.0-rc1"]) is { Tag: "v2.0.0-rc1" }, "A pre-release is used when there is nothing else.");
        check(RunnerService.LatestTag([$"{d}\trefs/tags/stable"]) == null, "Tags without a version number must not be chosen.");
        check(RunnerService.UsesTags(new RunnerProfile { Channel = RunnerProfile.TagsChannel }) && !RunnerService.UsesTags(new RunnerProfile()), "Only the tags channel follows tagged versions.");

        // LarpCity's error guide is only offered for LarpCity.
        check(NativePackages.IsLarpCity("https://git.larpcity.xyz/larpcity/larp") && NativePackages.IsLarpCity("https://github.com/gamingwithhomie/larp.git")
            && !NativePackages.IsLarpCity("https://github.com/example/larp") && !NativePackages.IsLarpCity("https://larpcity.xyz.evil.example/x"),
            "Only LarpCity repositories must offer its error guide.");
        check(NativePackages.LarpCityErrorGuide.StartsWith("https://", StringComparison.Ordinal), "The error guide must be an https page.");

        // Themed message boxes keep MessageBox's buttons.
        check(ThemedMessageBox.Answers(MessageBoxButton.YesNo).SequenceEqual([MessageBoxResult.Yes, MessageBoxResult.No])
            && ThemedMessageBox.Answers(MessageBoxButton.YesNoCancel).Length == 3 && ThemedMessageBox.Answers(MessageBoxButton.OK).SequenceEqual([MessageBoxResult.OK]),
            "Themed message boxes must offer the same buttons as MessageBox.");
    }
}
