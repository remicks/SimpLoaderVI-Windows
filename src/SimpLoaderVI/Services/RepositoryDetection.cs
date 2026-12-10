// SPDX-License-Identifier: GPL-3.0-only
using System.Text;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SimpLoaderVI.Services;

public sealed record RepositoryDetectionResult(string Kind, string Detail);

/// <summary>Read-only, bounded manifest inspection. Repository text never supplies executable commands.</summary>
public static class RepositoryDetection
{
    public static RepositoryDetectionResult InspectCargo(string text)
    {
        if (text.Length > 262144) return new("unknown", "The manifest is too large to inspect.");
        // Only package declarations and explicit workspace paths count; repository names/descriptions do not.
        text = Regex.Replace(text, @"(?m)#.*$", "");
        var workspace = Regex.Match(text, @"(?ms)^\s*\[workspace\]\s*$(.*?)(?=^\s*\[|\z)").Groups[1].Value;
        var larp = Regex.IsMatch(workspace, "[\"']apps/larp[\"']", RegexOptions.IgnoreCase) || Package(text, "larp");
        var victory = Regex.IsMatch(workspace, "[\"']apps/victory[\"']", RegexOptions.IgnoreCase) || Package(text, "victory");
        if (larp && victory) return new("unknown", "Both VIctory and Larp packages are present. Choose the intended type.");
        return larp ? new("larp", "CNF / Larp package found in Cargo.toml. Install a complete Windows release package; a source build is optional.")
            : victory ? new("victory", "VIctory package found in Cargo.toml. Review launch options before first launch.")
            : new("unknown", "No unambiguous VIctory or CNF / Larp package was found. Choose a type manually.");
    }
    private static bool Package(string text, string name)
    {
        var section = Regex.Match(text, @"(?ms)^\s*\[package\]\s*$(.*?)(?=^\s*\[|\z)");
        return section.Success && Regex.IsMatch(section.Groups[1].Value, @"(?m)^\s*name\s*=\s*[""']" + name + @"[""']\s*$", RegexOptions.IgnoreCase);
    }
    public static string? ManifestApi(string url)
    {
        if (RunnerService.ProblemWithGitUrl(url) != null || !Uri.TryCreate(url, UriKind.Absolute, out var uri)) return null;
        var parts = uri.AbsolutePath.Trim('/').Split('/');
        if (parts.Length != 2) return null;
        var owner = parts[0]; var repo = parts[1];
        if (repo.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) repo = repo[..^4];
        if (!Regex.IsMatch(owner, @"^[A-Za-z0-9_.-]+$") || !Regex.IsMatch(repo, @"^[A-Za-z0-9_.-]+$")) return null;
        if (!uri.IsDefaultPort) return null;
        var host = uri.Host.ToLowerInvariant();
        var prefix = host == "github.com" ? "https://api.github.com/repos/"
            : NativePackages.GiteaHosts.Contains(host) ? "https://" + host + "/api/v1/repos/" : null;
        return prefix == null ? null : prefix + owner + "/" + repo + "/contents/Cargo.toml";
    }
    public static async Task<RepositoryDetectionResult> DetectAsync(string url, CancellationToken ct)
    {
        var api = ManifestApi(url);
        if (api == null) return new("unknown", "Automatic detection supports GitHub, git.larpcity.xyz and git.gtahub.st repository URLs. Choose a type manually for this host.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct); timeout.CancelAfter(TimeSpan.FromSeconds(15));
        var root = await ReadManifestAsync(api, timeout.Token);
        if (root == null) return new("unknown", "Cargo.toml was not found. Choose a type manually.");
        var result = InspectCargo(root);
        if (result.Kind != "unknown" || result.Detail.StartsWith("Both ", StringComparison.Ordinal)) return result;
        // Wildcard workspaces (apps/*) need the actual app package declarations.
        var prefix = api[..^"Cargo.toml".Length];
        var manifests = await Task.WhenAll(ReadManifestAsync(prefix + "apps/larp/Cargo.toml", timeout.Token),
            ReadManifestAsync(prefix + "apps/victory/Cargo.toml", timeout.Token));
        var kinds = manifests.Where(x => x != null).Select(x => InspectCargo(x!).Kind).Where(x => x != "unknown").Distinct().ToList();
        return kinds.Count == 1 ? new(kinds[0], kinds[0] == "larp"
            ? "CNF / Larp app package detected. Install a complete Windows release package, including its launchers and runtime companions."
            : "VIctory app package detected. Review launch options before first launch.")
            : new("unknown", kinds.Count > 1 ? "Both VIctory and Larp packages are present. Choose the intended type." : result.Detail);
    }
    private static async Task<string?> ReadManifestAsync(string api, CancellationToken ct)
    {
        string response;
        try { response = await DownloadService.GetApiTextAsync(api, ct); }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound) { return null; }
        using var json = JsonDocument.Parse(response);
        if (!json.RootElement.TryGetProperty("encoding", out var encoding) || encoding.GetString() != "base64" ||
            !json.RootElement.TryGetProperty("content", out var content) || content.GetString() is not { } encoded || encoded.Length > 360000)
            return null;
        return Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
    }
}
