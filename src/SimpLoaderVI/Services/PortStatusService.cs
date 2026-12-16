// SPDX-License-Identifier: GPL-3.0-only
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SimpLoaderVI.Services;

/// <summary>One build of "The race" on portwatch-vi.xyz, as shown in the launcher.</summary>
public sealed record RaceEntry(
    int Rank,
    string Name,
    bool HasRepo,
    string RepoUrl,
    string ScoreText,
    double Score,
    string Reached,
    string FpsText,
    string RenderText,
    string MemoryText,
    string RtText,
    string PlatformText,
    string GpuText,
    string Status,
    string ReportUrl)
{
    /// <summary>"In your runners · Installed" and similar, or "" when the project is not in the library.</summary>
    public string LibraryText { get; init; } = "";
    public bool InLibrary => LibraryText.Length > 0;
    public string AddButtonText { get; init; } = "Add runner";
    public string AddButtonTip { get; init; } = "Add this project to your runners. You check the details before anything is saved.";
}

public sealed record PortStatusReport(string UpdatedAt, RaceEntry? Leader, double Top3Average, IReadOnlyList<RaceEntry> Race);

/// <summary>
/// Reads portwatch-vi.xyz/data/community.json (the site's main bar and race, from PortWatch Lab player tests).
/// Rules, as on the site: status "testing" with a score; at least 10 reports with evidence; builds the site took
/// down for a DMCA notice are not ranked. Ranked by score, then by number of testers.
/// </summary>
public sealed class PortStatusService
{
    public const string SiteUrl = "https://portwatch-vi.xyz/";

    /// <summary>The PortWatch Lab report page of one build; the build's key (e.g. victory-xmem) follows the #report/.</summary>
    public const string ReportUrlPrefix = "https://portwatch-vi.xyz/lab/#report/";

    private static readonly string[] CommunityUrls =
    [
        "https://portwatch-vi.xyz/data/community.json",
        "https://raw.githubusercontent.com/4lwayz/portwatch-vi/main/data/community.json"
    ];

    /// <summary>Repositories the site disabled after a DMCA notice (its tracker note, 1 Dec 2026).</summary>
    private static readonly HashSet<string> RetiredRepos = new(StringComparer.OrdinalIgnoreCase)
    {
        "trustno1-coder/VIctory-NVIDIA",
        "DexNom/VIctory"
    };

    // Confirmed unavailable on GitHub. Keep their performance reports, but never offer an unreviewed mirror.
    private static readonly HashSet<string> UnavailableRepos = new(StringComparer.OrdinalIgnoreCase)
    {
        "ByBogdy/victory-bogdy", "iceboerg00/larp-amd", "DekompileDisDih/larp-xmem"
    };
    public const string LarpCityRepositoryUrl = "https://git.larpcity.xyz/larpcity/larp";
    private static readonly Regex FeedRepository = new(
        @"\A(?:(?:https://)?(?<host>github\.com|git\.larpcity\.xyz)/)?(?<owner>[A-Za-z0-9_.-]{1,100})/(?<name>[A-Za-z0-9_.-]{1,104})/?\z",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
    private static (string Host, string Path)? RepositoryIdentity(string value)
    {
        if (value.Length > 260) return null;
        var match = FeedRepository.Match(value.Trim());
        if (!match.Success) return null;
        var host = match.Groups["host"].Success ? match.Groups["host"].Value.ToLowerInvariant() : "github.com";
        var owner = match.Groups["owner"].Value;
        var name = match.Groups["name"].Value;
        if (name.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) name = name[..^4];
        if (owner is "." or ".." || name is "" or "." or ".." || name.Length > 100) return null;
        return (host, owner + "/" + name);
    }

    public static bool IsLarpCityRepository(string? url)
    {
        if (url == null || RepositoryIdentity(url) is not { } id) return false;
        return id.Path.Equals("larpcity/larp", StringComparison.OrdinalIgnoreCase) ||
            id.Host == "github.com" && id.Path.Equals("gamingwithhomie/larp", StringComparison.OrdinalIgnoreCase);
    }

    // Local deterministic routing: the page never probes arbitrary hosts on render.
    private static (string Url, string Note) Route(string repo)
    {
        if (IsLarpCityRepository(repo)) return (LarpCityRepositoryUrl, "");
        if (RepositoryIdentity(repo) is not { Host: "github.com" } id || UnavailableRepos.Contains(id.Path) || RetiredRepos.Contains(id.Path))
            return ("", string.IsNullOrWhiteSpace(repo) ? "No repository listed" : "Repository unavailable");
        return ("https://github.com/" + id.Path, "");
    }

    private const int MinEvidence = 10;

    private sealed record Ranked(JsonElement Build, string Name, string Repo, double Score, int Testers, int Evidence,
        string Reached, int Index, string Key);

    public async Task<PortStatusReport> FetchAsync(CancellationToken ct = default)
    {
        string? json = null;
        Exception? lastError = null;
        foreach (var url in CommunityUrls)
        {
            try { json = await DownloadService.GetApiTextAsync(url, ct); break; }
            catch (Exception ex) { lastError = ex; }
        }
        if (json == null) throw lastError ?? new HttpRequestException("Failed to fetch PortWatch VI data.");
        return Parse(json);
    }

    /// <summary>
    /// The race from PortWatch VI's community.json: builds still being tested, with a lab score and at least
    /// <see cref="MinEvidence"/> reports with evidence, minus repositories the site retired; best score first, then most testers.
    /// </summary>
    public static PortStatusReport Parse(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var updated = Str(root, "updated", "");

        var ranked = new List<Ranked>();
        if (root.TryGetProperty("builds", out var builds) && builds.ValueKind == JsonValueKind.Object)
        {
            foreach (var prop in builds.EnumerateObject())
            {
                var b = prop.Value;
                if (!string.Equals(Str(b, "status", ""), "testing", StringComparison.OrdinalIgnoreCase)) continue;
                if (!b.TryGetProperty("lab", out var lab) || lab.ValueKind != JsonValueKind.Object) continue;
                if (!lab.TryGetProperty("score", out var sc) || !sc.TryGetDouble(out var score)) continue;
                var repo = Str(b, "repo", "");
                if (RepositoryIdentity(repo) is { Host: "github.com" } retired && RetiredRepos.Contains(retired.Path)) continue;
                var evidence = Int(b, "withEvidence");
                if (evidence < MinEvidence) continue;
                ranked.Add(new Ranked(b, Str(b, "name", prop.Name), repo, score, Int(b, "testers"), evidence,
                    Str(lab, "reached", "groundwork"), ranked.Count, prop.Name));
            }
        }

        ranked.Sort((a, c) => { var x = c.Score.CompareTo(a.Score); return x != 0 ? x : c.Testers.CompareTo(a.Testers); });

        var race = ranked.Take(10).Select((r, i) => ToEntry(r, i + 1)).ToList();
        var top3 = ranked.Count > 0 ? Math.Round(ranked.Take(3).Average(x => x.Score), 1) : 0;
        var leader = race.FirstOrDefault();
        return new PortStatusReport(updated, leader, top3, race);
    }

    private static RaceEntry ToEntry(Ranked r, int rank)
    {
        var b = r.Build;
        var gta = b.TryGetProperty("gta", out var g) && g.ValueKind == JsonValueKind.Object ? g : default;
        var tracks = b.TryGetProperty("lab", out var lab) && lab.TryGetProperty("tracks", out var t) ? t : default;

        var fps = Num(gta, "fps");
        var fpsRange = b.TryGetProperty("fpsRange", out var fr) && fr.ValueKind == JsonValueKind.Array && fr.GetArrayLength() == 2
            ? $" ({Num(fr[0]):0.#}–{Num(fr[1]):0.#})" : "";
        var fpsText = fps > 0 ? $"{fps:0.#} FPS{fpsRange}" : "-";

        var render = Num(tracks, "render");
        var renderText = render > 0 ? $"{render * 100:0}%" : "-";

        var vram = Num(gta, "vramGb");
        var ram = Num(gta, "ramGb");
        var memText = vram > 0 || ram > 0
            ? $"{(vram > 0 ? $"{vram:0.#} GB VRAM" : "")}{(vram > 0 && ram > 0 ? " · " : "")}{(ram > 0 ? $"{ram:0} GB RAM" : "")}"
            : "-";

        var rt = Str(b, "rt", "");
        var rtText = rt switch { "on" => "RT on", "off" => "RT off", _ => "RT -" };

        var gpus = new List<string>();
        if (b.TryGetProperty("byVendor", out var bv) && bv.ValueKind == JsonValueKind.Object)
            foreach (var v in bv.EnumerateObject())
                gpus.Add(v.Name.Equals("NVIDIA", StringComparison.OrdinalIgnoreCase) ? "Nvidia" :
                         v.Name.Equals("AMD", StringComparison.OrdinalIgnoreCase) ? "AMD" : v.Name);
        var gpuText = gpus.Count == 0 ? "-" : string.Join(" / ", gpus);

        var (url, note) = Route(r.Repo);
        var testers = Int(b, "testers");
        return new RaceEntry(
            rank, r.Name, url.Length > 0, url,
            $"{r.Score:0.0}%", r.Score, ReachedLabel(r.Reached),
            fpsText, renderText, memText, rtText,
            $"{testers} testers · {r.Evidence} with evidence", gpuText, note,
            ReportUrlPrefix + Uri.EscapeDataString(r.Key));
    }

    private static string ReachedLabel(string key) => key switch
    {
        "loads" => "Exe runs",
        "boots" => "First frame",
        "menu" => "Main menu",
        "world" => "In the world",
        "playable" => "Playable",
        "complete" => "Complete",
        _ => "Groundwork"
    };

    private static double Num(JsonElement obj, string prop) =>
        obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(prop, out var el) && el.ValueKind == JsonValueKind.Number && el.TryGetDouble(out var v) ? v : 0.0;

    private static double Num(JsonElement el) => el.ValueKind == JsonValueKind.Number && el.TryGetDouble(out var v) ? v : 0.0;

    private static int Int(JsonElement obj, string prop) =>
        obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(prop, out var el) && el.ValueKind == JsonValueKind.Number && el.TryGetInt32(out var v) ? v : 0;

    private static string Str(JsonElement obj, string prop, string fallback) =>
        obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(prop, out var el) && el.ValueKind == JsonValueKind.String ? el.GetString() ?? fallback : fallback;
}
