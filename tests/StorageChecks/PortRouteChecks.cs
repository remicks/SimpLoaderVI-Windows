// SPDX-License-Identifier: GPL-3.0-only
using System.Text.Json;
using SimpLoaderVI.Services;

internal static class PortRouteChecks
{
    internal static void Run(Action<bool, string> check)
    {
        RaceEntry? Row(string? repository)
        {
            var row = new { name = "Fixture", repo = repository, status = "testing", testers = 12, withEvidence = 12, lab = new { score = 70, reached = "boots" } };
            return PortStatusService.Parse(JsonSerializer.Serialize(new { builds = new Dictionary<string, object> { ["fixture"] = row } })).Race.SingleOrDefault();
        }

        foreach (var closed in new[] { "ByBogdy/victory-bogdy", "iceboerg00/larp-amd", "https://github.com/DekompileDisDih/larp-xmem.git" })
            check(Row(closed) is { HasRepo: false, RepoUrl: "", Status: "Repository unavailable", Rank: 1 } entry &&
                entry.ReportUrl == PortStatusService.ReportUrlPrefix + "fixture", "Unavailable downloads keep the ranked evidence and report: " + closed);

        foreach (var larp in new[] { "larpcity/larp", "https://github.com/gamingwithhomie/larp.git", "git.larpcity.xyz/larpcity/larp", "https://git.larpcity.xyz/larpcity/larp/" })
            check(Row(larp) is { HasRepo: true, RepoUrl: PortStatusService.LarpCityRepositoryUrl, Status: "" } &&
                PortStatusService.IsLarpCityRepository(larp), "Only reviewed LarpCity forms resolve to the publisher forge.");

        foreach (var open in new[] { "owner-name/build_x86", "github.com/owner-name/build_x86", "https://github.com/owner-name/build_x86.git/" })
            check(Row(open) is { HasRepo: true, RepoUrl: "https://github.com/owner-name/build_x86", Status: "" }, "Ordinary GitHub runner remains available.");

        foreach (var unreviewed in new[] { "https://git.gtahub.st/ByBogdy/victory-bogdy", "https://git.larpcity.xyz/other/larp",
            "https://git.larpcity.xyz/gamingwithhomie/larp", "https://evil.test/larpcity/larp", "https://github.com:444/larpcity/larp",
            "http://github.com/larpcity/larp", "https://github.com/owner/../larpcity/larp",
            "https://github.com/larpcity/%6carp", "https://github.com/larpcity/larp?external=true", "https://username@github.com/larpcity/larp",
            "https://github.com/larpcity/larp#readme" })
            check(Row(unreviewed) is { HasRepo: false, RepoUrl: "", Status: "Repository unavailable" } &&
                !PortStatusService.IsLarpCityRepository(unreviewed), "Unreviewed hosts, namespaces and malformed URLs have no action.");

        check(Row(null) is { HasRepo: false, RepoUrl: "", Status: "No repository listed" }, "A report without a repository remains readable.");
        check(Row("https://github.com/DexNom/VIctory.git") == null, "Previously retired tracker entries remain excluded.");
    }
}
