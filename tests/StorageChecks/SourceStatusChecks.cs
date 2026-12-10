// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

// 3.4.0: runtime packages from Gitea sites (LarpCity) checked against each release's SHA256SUMS.txt, Port Status cards
// that know the library, and the exe a build produced. Parsing and disposable fixtures only: nothing is downloaded.
internal static class SourceStatusChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        Sources(check);
        Gitea(check);
        Sums(check);
        PortCards(check);
        BuiltExe(root, check);
    }

    private static void Sources(Action<bool, string> check)
    {
        var larp = NativePackages.SourceOf("https://git.larpcity.xyz/larpcity/larp");
        check(larp is { IsGitHub: false, Host: "git.larpcity.xyz", Repository: "larpcity/larp" } && larp.Api == "https://git.larpcity.xyz/api/v1/repos/larpcity/larp",
            "A LarpCity repository is read through its Gitea API.");
        check(NativePackages.SourceOf("https://github.com/o/r.git") is { IsGitHub: true, Repository: "o/r" } && NativePackages.SourceOf("https://GIT.gtahub.st/a/b") is { Host: "git.gtahub.st" },
            "GitHub and the other allowed Gitea site are recognised.");
        foreach (var bad in new[] { "https://git.larpcity.xyz.evil.example/larpcity/larp", "https://git.larpcity.xyz:8443/larpcity/larp", "http://git.larpcity.xyz/larpcity/larp",
            "https://user@git.larpcity.xyz/larpcity/larp", "https://git.larpcity.xyz/larpcity", "https://git.larpcity.xyz/a/b/c", "https://gitlab.com/o/r", "" })
            check(NativePackages.SourceOf(bad) == null, "Release lookup refuses other hosts, ports and shapes: " + bad);
        check(RepositoryDetection.ManifestApi("https://git.larpcity.xyz/larpcity/larp") == "https://git.larpcity.xyz/api/v1/repos/larpcity/larp/contents/Cargo.toml"
            && RepositoryDetection.ManifestApi("https://git.larpcity.xyz:444/larpcity/larp") == null, "Type detection reads LarpCity's Cargo.toml from its own site only.");
        check(NativePackages.KnownHomes.TryGetValue("larpcity/larp", out var home) && NativePackages.SourceOf(home) is { IsGitHub: false },
            "The GitHub name LarpCity left points to a page the app can install from.");
    }

    private static void Gitea(Action<bool, string> check)
    {
        var source = NativePackages.SourceOf("https://git.larpcity.xyz/larpcity/larp")!;
        const string page = "https://git.larpcity.xyz/larpcity/larp/releases/download/";
        static string A(string name, string url, long size) => $$"""{"name":"{{name}}","browser_download_url":"{{url}}","size":{{size}}}""";
        var json = "[" + string.Join(",",
            $$"""{"tag_name":"v1.3.1-arc-rc.4","draft":false,"prerelease":true,"assets":[{{A("SHA256SUMS.txt", page + "v1.3.1-arc-rc.4/SHA256SUMS.txt", 315)}},{{A("larp-v1.3.1-arc-rc.4-windows-arc-FULL.zip", page + "v1.3.1-arc-rc.4/larp-v1.3.1-arc-rc.4-windows-arc-FULL.zip", 135174557)}},{{A("larp-v1.3.1-arc-rc.4-windows-arc-UPDATE.zip", page + "v1.3.1-arc-rc.4/u.zip", 10)}}]}""",
            $$"""{"tag_name":"v1.3.1-linux-rc.4","draft":false,"prerelease":true,"assets":[{{A("SHA256SUMS.txt", page + "v1.3.1-linux-rc.4/SHA256SUMS.txt", 300)}},{{A("larp-v1.3.1-linux-rc.4-linux-FULL.zip", page + "v1.3.1-linux-rc.4/l.zip", 10)}}]}""",
            $$"""{"tag_name":"v1.3.0","draft":false,"prerelease":false,"assets":[{{A("larp-v1.3.0-windows-FULL.zip", page + "v1.3.0/larp-v1.3.0-windows-FULL.zip", 10)}}]}""",
            $$"""{"tag_name":"v1.2.9","draft":true,"prerelease":false,"assets":[{{A("SHA256SUMS.txt", page + "v1.2.9/SHA256SUMS.txt", 300)}},{{A("larp-v1.2.9-windows-FULL.zip", page + "v1.2.9/a.zip", 10)}}]}""",
            $$"""{"tag_name":"v1.2.8","draft":false,"prerelease":false,"assets":[{{A("SHA256SUMS.txt", page + "v1.2.8/SHA256SUMS.txt", 300)}},{{A("larp-v1.2.8-windows-FULL.zip", "https://evil.example/larpcity/larp/releases/download/v1.2.8/a.zip", 10)}},{{A("larp-v1.2.8-amd-FULL.zip", "https://git.larpcity.xyz/other/larp/releases/download/v1.2.8/a.zip", 10)}}]}""",
            $$"""{"tag_name":"v1.2.7","draft":false,"prerelease":false,"assets":[{{A("SHA256SUMS.txt", page + "v1.2.7/SHA256SUMS.txt", 999999)}},{{A("larp-v1.2.7-windows-FULL.zip", page + "v1.2.7/a.zip", 10)}}]}""") + "]";
        var releases = NativePackages.ParseGiteaReleases(json, source);
        check(releases.Count == 1 && releases[0] is { Tag: "v1.3.1-arc-rc.4", Preview: true } && releases[0].Packages.Count == 1 && releases[0].Packages[0].Name.EndsWith("-arc-FULL.zip", StringComparison.Ordinal)
            && releases[0].SumsUrl.EndsWith("/v1.3.1-arc-rc.4/SHA256SUMS.txt", StringComparison.Ordinal),
            "Only complete Windows packages from releases with a checksum list on the project's own site are offered (no UPDATE, Linux, draft, foreign-host or oversized-list entries).");
        check(NativePackages.ParseGiteaReleases("""{"message":"not found"}""", source).Count == 0, "A Gitea error answer gives no packages.");
        var threw = false;
        try { NativePackages.ParseGiteaReleases("[]", NativePackages.SourceOf("https://github.com/o/r")!); } catch (InvalidDataException) { threw = true; }
        check(threw, "GitHub sources are not parsed as Gitea.");
        check(NativePackages.IsPackageName("larp-v1.3.1-windows-FULL.zip") && !NativePackages.IsPackageName("larp-v1.3.1-windows-UPDATE.zip") && !NativePackages.IsPackageName("larp-linux-FULL.zip")
            && !NativePackages.IsPackageName("SHA256SUMS.txt"), "Package names are filtered the same way for every host.");
    }

    private static void Sums(Action<bool, string> check)
    {
        var hash = new string('a', 64); var other = new string('B', 64);
        var sums = NativePackages.ParseSums($"{hash}  larp-v1.3.1-windows-FULL.zip\r\n{other} *larp-amd-FULL.zip\n{hash}  larp.exe (inside both zips)\nnot a line\n{hash}  ../evil.zip\n{hash}  dir/evil.zip\n" +
            $"{hash}  twice.zip\n{other}  twice.zip\n{hash[..63]}  short.zip\n");
        check(sums.GetValueOrDefault("larp-v1.3.1-windows-FULL.zip") == hash.ToUpperInvariant() && sums.GetValueOrDefault("larp-amd-FULL.zip") == other,
            "SHA256SUMS.txt lines in both sha256sum formats are read, hashes in upper case.");
        check(!sums.ContainsKey("../evil.zip") && !sums.ContainsKey("dir/evil.zip") && !sums.ContainsKey("twice.zip") && !sums.ContainsKey("short.zip"),
            "Paths, conflicting entries and malformed hashes in a checksum list are ignored.");
    }

    private static void PortCards(Action<bool, string> check)
    {
        var entry = new RaceEntry(1, "Larp", true, "https://github.com/o/r", "90%", 90, "", "", "", "", "", "", "", "testing", "");
        check(!entry.InLibrary && entry.AddButtonText == "Add runner", "A Port Status card starts as not in the library.");
        var marked = entry with { LibraryText = "In your runners · Installed", AddButtonText = "Open runner" };
        check(marked.InLibrary && marked.Name == "Larp" && marked.RepoUrl == entry.RepoUrl, "Marking a card keeps the race data.");
    }

    private static void BuiltExe(string root, Action<bool, string> check)
    {
        var before = RunnerService.CustomRunnersRoot;
        RunnerService.CustomRunnersRoot = Path.Combine(root, "runners");
        try
        {
            var profile = new RunnerProfile { Id = "custom1", Name = "Fork", GitUrl = "https://github.com/o/fork", Exe = @"target\release\victory.exe" };
            var output = Path.Combine(RunnerService.SourceDir(profile), "target", "release");
            check(RunnerService.BuiltExeCandidates(profile, DateTime.UtcNow).Count == 0, "No output folder gives no suggestion.");
            Directory.CreateDirectory(output);
            var old = Path.Combine(output, "old.exe");
            File.WriteAllText(old, "x"); File.SetLastWriteTimeUtc(old, DateTime.UtcNow.AddDays(-2));
            check(RunnerService.BuiltExeCandidates(profile, DateTime.UtcNow.AddMinutes(-1)).SequenceEqual([@"target\release\old.exe"]), "The only program in the folder is suggested even if older.");
            var since = DateTime.UtcNow.AddMinutes(-1);
            File.WriteAllText(Path.Combine(output, "vodka.exe"), "x");
            File.WriteAllText(Path.Combine(output, "notes.txt"), "x");
            Directory.CreateDirectory(Path.Combine(output, "deps")); File.WriteAllText(Path.Combine(output, "deps", "vodka-123.exe"), "x");
            check(RunnerService.BuiltExeCandidates(profile, since).SequenceEqual([@"target\release\vodka.exe"]), "The program the build wrote is suggested, not older ones or subfolders.");
            File.WriteAllText(Path.Combine(output, "helper.exe"), "x");
            check(RunnerService.BuiltExeCandidates(profile, since).Count == 2, "Several new programs are all listed, so none is guessed.");
        }
        finally { RunnerService.CustomRunnersRoot = before; }
    }
}
