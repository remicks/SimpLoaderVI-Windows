// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

/// <summary>
/// Darner and FoxHound releases come from a host that publishes no checksums. The first download of each release is
/// remembered by its SHA-256; a later download of the same release must be the same file, or it is not installed.
/// </summary>
public partial class MainWindow
{
    public const string KnownDarner = "darner";
    public const string KnownFoxHound = "foxhound";

    /// <summary>The remembered SHA-256 of a release's download, or null when it was never downloaded (or has no tag).</summary>
    private string? KnownDownloadSha(string kind, string tag) =>
        tag.Length > 0 && _config.KnownDownloads.TryGetValue(KnownDownloadKey(kind, tag), out var sha) && DownloadService.IsSha256(sha) ? sha : null;

    public static string KnownDownloadKey(string kind, string tag) => kind + "|" + tag;

    /// <summary>Hashes the downloaded file and remembers it for its release the first time. Returns the hash.</summary>
    private async Task<string> RememberDownloadAsync(string kind, string tag, string file)
    {
        var sha = await DownloadService.Sha256FileAsync(file);
        if (tag.Length > 0 && KnownDownloadSha(kind, tag) == null)
        {
            _config.KnownDownloads[KnownDownloadKey(kind, tag)] = sha;
            _configService.SaveInBackground(_config);
        }
        return sha;
    }

    /// <summary>The message for a release whose file changed since it was first downloaded.</summary>
    private static InvalidDataException ChangedReleaseError(string what, string tag) => new(string.Format(Localizer.T(
        "{0} of release {1} is not the same file as when it was downloaded before, so it was not installed. The release may have been replaced: check its releases page."), what, tag));
}
