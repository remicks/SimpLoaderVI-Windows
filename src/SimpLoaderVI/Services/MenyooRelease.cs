// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SimpLoaderVI.Services;

public static partial class MenyooRelease
{
    public const string Api = "https://api.github.com/repos/joeplenty/menyoo-dx12/releases/latest";

    [GeneratedRegex(@"\Av(?:0|[1-9][0-9]{0,5})\.(?:0|[1-9][0-9]{0,5})\.(?:0|[1-9][0-9]{0,5})\z", RegexOptions.CultureInvariant)]
    private static partial Regex StableTag();

    public sealed record Trainer(string Tag, string Asset, string Sha256);

    public static Trainer ReadTrainer(string json)
    {
        using var document = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 32 });
        var root = document.RootElement;
        static string Read(JsonElement obj, string key) =>
            obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(key, out var val) && val.ValueKind == JsonValueKind.String
            ? val.GetString() ?? "" : "";
        static bool IsFalse(JsonElement obj, string key) =>
            obj.ValueKind == JsonValueKind.Object && obj.TryGetProperty(key, out var val) && val.ValueKind == JsonValueKind.False;
        var tag = Read(root, "tag_name");
        if (!StableTag().IsMatch(tag) || !IsFalse(root, "draft") || !IsFalse(root, "prerelease") ||
            !root.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array || assets.GetArrayLength() > 100)
            throw new InvalidDataException("No supported stable Trainer release was identified.");
        var name = $"Menyoo-DX12-{tag}-Windows-x64.zip";
        var matches = assets.EnumerateArray().Where(a => Read(a, "name") == name).ToArray();
        if (matches.Length != 1) throw new InvalidDataException("No unique official Trainer package was identified.");
        var asset = matches[0];
        var digest = Read(asset, "digest");
        var url = Read(asset, "browser_download_url");
        if (Read(asset, "state") != "uploaded" ||
            url != $"https://github.com/joeplenty/menyoo-dx12/releases/download/{tag}/{name}" ||
            !digest.StartsWith("sha256:", StringComparison.Ordinal) || digest.Length != 71 || !digest[7..].All(char.IsAsciiHexDigit))
            throw new InvalidDataException("No official Trainer package with a published SHA-256 was identified.");
        return new Trainer(tag, name, digest[7..].ToLowerInvariant());
    }
}
