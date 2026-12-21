// SPDX-License-Identifier: GPL-3.0-only
using System.Text.Json;
using System.Text.RegularExpressions;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

internal static partial class RunnerInsights
{
    internal const int SessionLimit = 40;
    [GeneratedRegex(@"\A[A-Za-z0-9][A-Za-z0-9._+\-]{0,95}\z")]
    private static partial Regex VersionToken();

    internal static string Version(string? candidate) => candidate != null && VersionToken().IsMatch(candidate) ? candidate : "Unknown";

    internal static List<RunnerSession> Add(IReadOnlyList<RunnerSession>? records, string id, string? version,
        DateTimeOffset start, TimeSpan duration, RunnerSessionOutcome outcome)
    {
        return Sanitize(records).Prepend(new RunnerSession(id, Version(version), start.ToUniversalTime(),
            (int)Math.Clamp(duration.TotalSeconds, 0, 86400 * 7), outcome)).Take(SessionLimit).ToList();
    }

    internal static IEnumerable<RunnerSession> Sanitize(IReadOnlyList<RunnerSession>? records) =>
        (records ?? []).Where(s => s != null && PlayCommand.IsValidId(s.Runner) && Enum.IsDefined(s.Outcome))
            .Select(s => s with { Version = Version(s.Version), Seconds = Math.Clamp(s.Seconds, 0, 86400 * 7) });

    internal static string? ResolveDisplay(string? preference, IEnumerable<string> connected) =>
        preference != null && connected.Contains(preference, StringComparer.OrdinalIgnoreCase) ? preference : null;

    internal sealed record Release(string Version, string Notes, string Metadata);
    internal static string PreviewText(string? installed, string? pinned, Release release)
    {
        var local = Version(installed);
        var fixedVersion = string.IsNullOrWhiteSpace(pinned) ? "Not pinned" : Version(pinned);
        var relation = local != "Unknown" && release.Version != "Unknown"
            ? string.Equals(local, release.Version, StringComparison.Ordinal) ? "Same published identifier." : "Published identifier differs from installed."
            : "Not enough information to compare identifiers.";
        var notes = new string(release.Notes.Where(c => c is '\n' or '\r' or '\t' ||
            !char.IsControl(c) && char.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.Format).ToArray()).Trim();
        return $"Installed: {local}\nPinned: {fixedVersion}\nPublisher: {release.Version}\n{relation}\n\n" +
            (notes.Length == 0 ? "No changelog provided." : notes) + "\n\n" + release.Metadata;
    }

    internal static Release DescribeRelease(string json)
    {
        using var doc = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 24 });
        var row = doc.RootElement;
        if (row.ValueKind != JsonValueKind.Object) throw new JsonException("Expected publisher metadata.");
        if (row.TryGetProperty("commit", out var commit) && commit.ValueKind == JsonValueKind.Object &&
            row.TryGetProperty("sha", out var sha) && sha.ValueKind == JsonValueKind.String)
        {
            var message = commit.TryGetProperty("message", out var msg) && msg.ValueKind == JsonValueKind.String ? msg.GetString() ?? "" : "";
            var verified = commit.TryGetProperty("verification", out var verification) && verification.ValueKind == JsonValueKind.Object &&
                verification.TryGetProperty("verified", out var token) && token.ValueKind == JsonValueKind.True;
            return new(Version(sha.GetString()), message[..Math.Min(message.Length, 6000)],
                (verified ? "GitHub reports a verified signature on this source commit." : "GitHub does not report a verified signature on this source commit.") +
                " A commit signature does not verify any compiled package.");
        }
        var version = row.TryGetProperty("tag_name", out var v) && v.ValueKind == JsonValueKind.String ? Version(v.GetString()) : "Unknown";
        var notes = row.TryGetProperty("body", out var text) && text.ValueKind == JsonValueKind.String ? text.GetString() ?? "" : "";
        var digestCount = 0;
        if (row.TryGetProperty("assets", out var assets) && assets.ValueKind == JsonValueKind.Array)
            foreach (var asset in assets.EnumerateArray().Take(100))
                if (asset.ValueKind == JsonValueKind.Object && asset.TryGetProperty("digest", out var d) && d.ValueKind == JsonValueKind.String &&
                    d.GetString() is { Length: 71 } digest && digest.StartsWith("sha256:", StringComparison.Ordinal) &&
                    digest.AsSpan(7).IndexOfAnyExcept("0123456789abcdefABCDEF") < 0)
                    digestCount++;
        var metadata = digestCount == 0 ? "No SHA-256 asset digest advertised in this view."
            : $"{digestCount} asset(s) advertise a SHA-256 digest. No package was downloaded or verified here.";
        return new(version, notes[..Math.Min(notes.Length, 6000)], metadata + " Publisher signing is not established by this metadata.");
    }
}
