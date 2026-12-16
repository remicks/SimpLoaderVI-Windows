// SPDX-License-Identifier: GPL-3.0-only
using System.Text.Json;

namespace SimpLoaderVI.Services;

internal sealed record RunnerBinaryOffer(string Tag, string Url, string Name, long? Bytes, bool? Preview, string? Sha256)
{
    internal static RunnerBinaryOffer? Read(JsonElement release, string exactName, bool allowUniqueAlternateDarner = false)
    {
        static string String(JsonElement item, string key) =>
            item.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "";
        if (release.TryGetProperty("draft", out var draft) && draft.ValueKind == JsonValueKind.True) return null;
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return null;
        var tag = String(release, "tag_name");
        if (tag.Length == 0) return null;
        bool? preview = release.TryGetProperty("prerelease", out var pre) && pre.ValueKind is JsonValueKind.True or JsonValueKind.False ? pre.GetBoolean() : null;
        var candidates = assets.EnumerateArray().Where(asset => String(asset, "name").Equals(exactName, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (candidates.Length == 0 && allowUniqueAlternateDarner)
            candidates = assets.EnumerateArray().Where(asset =>
            {
                var name = String(asset, "name");
                return name.StartsWith("darner", StringComparison.OrdinalIgnoreCase) && name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase);
            }).ToArray();
        if (candidates.Length != 1) return null;
        var item = candidates[0];
        var url = String(item, "browser_download_url");
        if (url.Length == 0) return null;
        var digest = String(item, "digest");
        var sha = digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase) && DownloadService.IsSha256(digest[7..]) ? digest[7..].ToLowerInvariant() : null;
        var bytes = item.TryGetProperty("size", out var size) && size.ValueKind == JsonValueKind.Number && size.TryGetInt64(out var raw) && raw > 0 ? raw : (long?)null;
        return new(tag, url, String(item, "name"), bytes, preview, sha);
    }
}
