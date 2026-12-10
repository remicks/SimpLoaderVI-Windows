// SPDX-License-Identifier: GPL-3.0-only
using System.Text.RegularExpressions;

namespace SimpLoaderVI.Services;

/// <summary>
/// Orders release tags such as v1.2.0, 1.3.0-beta.2 or v2026.12.09.4, so an installed build that is newer than the
/// latest stable release (a preview, or a build picked from Other versions) is not offered as an "update".
/// Tags that cannot be ordered reliably compare as unknown, never as newer.
/// </summary>
public static partial class ReleaseVersions
{
    [GeneratedRegex(@"^(?<prefix>[^\d]*?)(?<numbers>\d+(?:\.\d+){0,5})(?:[-+_](?<pre>[0-9A-Za-z.\-]{1,40}))?$")]
    private static partial Regex Tag();

    private static bool TryParse(string? tag, out string prefix, out long[] numbers, out string pre)
    {
        prefix = pre = ""; numbers = [];
        var match = Tag().Match((tag ?? "").Trim());
        if (!match.Success || match.Length > 80) return false;
        prefix = match.Groups["prefix"].Value.ToLowerInvariant();
        if (prefix is not ("" or "v") && !prefix.EndsWith('-') && !prefix.EndsWith('_')) return false;
        var parts = match.Groups["numbers"].Value.Split('.');
        numbers = new long[parts.Length];
        for (var i = 0; i < parts.Length; i++) if (parts[i].Length > 18 || !long.TryParse(parts[i], out numbers[i])) return false;
        pre = match.Groups["pre"].Value.ToLowerInvariant();
        return true;
    }

    /// <summary>&gt;0 when <paramref name="a"/> is newer than <paramref name="b"/>, &lt;0 when older, 0 when the same,
    /// null when the two cannot be ordered (different naming schemes, or text that is not a version).</summary>
    public static int? Compare(string? a, string? b)
    {
        if (!TryParse(a, out var prefixA, out var x, out var preA) || !TryParse(b, out var prefixB, out var y, out var preB)) return null;
        if (prefixA.TrimStart('v') != prefixB.TrimStart('v')) return null;
        for (var i = 0; i < Math.Max(x.Length, y.Length); i++)
        {
            var left = i < x.Length ? x[i] : 0; var right = i < y.Length ? y[i] : 0;
            if (left != right) return left > right ? 1 : -1;
        }
        if (preA == preB) return 0;
        if (preA.Length == 0) return 1;    // 1.2.0 is newer than 1.2.0-beta
        if (preB.Length == 0) return -1;
        return Math.Sign(string.CompareOrdinal(preA, preB));
    }

    /// <summary>True when <paramref name="latest"/> should be offered over <paramref name="installed"/>: not when they are the
    /// same, and not when the installed one is newer. Unclear pairs count as an update, as a manual check always showed them.</summary>
    public static bool IsUpdate(string? installed, string? latest)
    {
        if (string.IsNullOrWhiteSpace(installed) || string.IsNullOrWhiteSpace(latest)) return false;
        if (string.Equals(installed.Trim(), latest.Trim(), StringComparison.OrdinalIgnoreCase)) return false;
        return Compare(latest, installed) is not <= 0;
    }

    /// <summary>The newest of <paramref name="tags"/> (given newest-first, as release lists are); unclear pairs keep list order.</summary>
    public static string? Newest(IEnumerable<string> tags)
    {
        string? best = null;
        foreach (var tag in tags)
            if (best == null || Compare(tag, best) > 0) best = tag;
        return best;
    }
}
