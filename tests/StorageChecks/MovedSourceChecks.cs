// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI;
using SimpLoaderVI.Services;

// Sources that moved (World Smith to git.gtahub.st, Larp renamed on GitHub), Git config isolation and picker start folders.
// Parsing and path logic only: nothing is downloaded and no game data is touched.
internal static class MovedSourceChecks
{
    private static bool GitConfigIsEmpty(string? file) =>
        file == "NUL" || file != null && file.EndsWith("empty.gitconfig", StringComparison.Ordinal) && new FileInfo(file).Length == 0;

    public static void Run(string root, Action<bool, string> check)
    {
        const string good = "https://git.gtahub.st/WorldSmith/WorldSmithTrainerVI/releases/download/v2026.12.09.4/worldsmith.dll";
        check(MainWindow.IsWorldSmithDownload(good), "A World Smith release file on git.gtahub.st is accepted.");
        foreach (var bad in new[]
        {
            "https://github.com/worldsmithh/WorldSmithTrainerVI/releases/download/v1/worldsmith.dll",
            "http://git.gtahub.st/WorldSmith/WorldSmithTrainerVI/releases/download/v1/worldsmith.dll",
            "https://git.gtahub.st:8443/WorldSmith/WorldSmithTrainerVI/releases/download/v1/worldsmith.dll",
            "https://user@git.gtahub.st/WorldSmith/WorldSmithTrainerVI/releases/download/v1/worldsmith.dll",
            good + "?x=1", good + "#x",
            "https://git.gtahub.st/Other/WorldSmithTrainerVI/releases/download/v1/worldsmith.dll",
            "https://git.gtahub.st/WorldSmith/WorldSmithTrainerVI/releases/download/../../../Other/x/worldsmith.dll",
            "https://git.gtahub.st.evil.example/WorldSmith/WorldSmithTrainerVI/releases/download/v1/worldsmith.dll",
            "", "not a url",
        })
            check(!MainWindow.IsWorldSmithDownload(bad), "A World Smith download from anywhere else is refused: " + bad);
        check(MainWindow.WorldSmithPage.StartsWith("https://git.gtahub.st/WorldSmith/", StringComparison.Ordinal), "The World Smith page points at its new home.");
        check(ModCatalog.Entries.First(i => i.Id == "worldsmith").Project.StartsWith("https://git.gtahub.st/", StringComparison.Ordinal), "The mod catalog links World Smith's new home.");

        check(NativePackages.CanonicalRepository("""{"full_name":"larpcity/larp"}""", "gamingwithhomie/larp") == "larpcity/larp", "A renamed repository is followed to its new name.");
        check(NativePackages.CanonicalRepository("""{"full_name":"a/b/c"}""", "x/y") == "x/y", "An invalid new name is ignored.");
        check(NativePackages.CanonicalRepository("""{"full_name":"../../evil"}""", "x/y") == "x/y", "A path-like new name is ignored.");
        check(NativePackages.CanonicalRepository("""{"message":"Not Found"}""", "x/y") == "x/y", "An answer with no name keeps the registered one.");
        check(NativePackages.CanonicalRepository("not json", "x/y") == "x/y" && NativePackages.CanonicalRepository("[]", "x/y") == "x/y", "A broken answer keeps the registered one.");
        var sha = new string('a', 64);
        var releases = $$$"""[{"draft":false,"prerelease":false,"tag_name":"v1.3.0","assets":[{"name":"larp-v1.3.0-windows-FULL.zip","browser_download_url":"https://github.com/larpcity/larp/releases/download/v1.3.0/larp-v1.3.0-windows-FULL.zip","size":1000,"digest":"sha256:{{{sha}}}"}]}]""";
        check(NativePackages.ParseAssets(releases, "larpcity/larp").Count == 1, "Release files under the new repository name are accepted.");
        check(NativePackages.ParseAssets(releases, "gamingwithhomie/larp").Count == 0, "Under the old name they are skipped, which is why the new name is looked up first.");

        var env = new Dictionary<string, string?>();
        ProcessRunner.NoGitPrompts(env);
        check(env.GetValueOrDefault("GIT_CONFIG_NOSYSTEM") == "1" && GitConfigIsEmpty(env.GetValueOrDefault("GIT_CONFIG_GLOBAL")) && env.GetValueOrDefault("GIT_TERMINAL_PROMPT") == "0",
            "Git runs read neither the system nor the user config, so no credential helper can open a sign-in window.");

        var folder = Path.Combine(root, "picker", "existing");
        Directory.CreateDirectory(folder);
        check(MainWindow.PickerStart(folder) == folder, "A picker opens in the folder already chosen.");
        check(MainWindow.PickerStart(Path.Combine(folder, "gone", "deeper")) == folder, "When that folder is gone it opens in the nearest one that exists.");
        check(MainWindow.PickerStart("") == null && MainWindow.PickerStart(null) == null && MainWindow.PickerStart(@"relative\path") == null && MainWindow.PickerStart("C:\0bad") == null,
            "Empty, relative or invalid paths leave the start folder to Windows.");
    }
}
