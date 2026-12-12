// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

/// <summary>
/// Darner and World Smith releases come from hosts that publish no checksums. Before a file is installed for the first
/// time, the user sees where it came from and its SHA-256 and decides whether to install it (the answer is remembered for
/// that SHA-256). The first download of each release is also remembered by its SHA-256; a later download of the same
/// release must be the same file, or it is not installed.
/// </summary>
public partial class MainWindow
{
    public const string KnownDarner = "darner";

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

    /// <summary>
    /// Asks before a file from a host without checksums is installed (and so before it first runs): shows the host and the
    /// file's SHA-256. A SHA-256 the user agreed to before isn't asked about again. False when the user said No.
    /// </summary>
    private async Task<bool> ConfirmUnverifiedDownloadAsync(string kind, string file, string url, string tag, string path)
    {
        var sha = await DownloadService.Sha256FileAsync(path);
        var id = kind + "|" + sha;
        if (_config.ConfirmedDownloads.Contains(id, StringComparer.OrdinalIgnoreCase)) return true;
        var host = Uri.TryCreate(url, UriKind.Absolute, out var uri) ? uri.Host : url;
        var question = string.Format(Localizer.T(
            "{0} ({1}) was downloaded from {2}. That site publishes no checksums, so SimpLoaderVI can't check that this is the file its authors released.\n\nSHA-256:\n{3}\n\nIt runs with your Windows account's rights. If the project or other players post a SHA-256, compare it first.\n\nInstall this file?"),
            file, tag.Length > 0 ? tag : Localizer.T("unknown release"), host, sha);
        if (LocBox.Show(this, question, Localizer.T("Check the download"), MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return false;
        _config.ConfirmedDownloads.Add(id);
        _configService.SaveInBackground(_config);
        return true;
    }

    /// <summary>The message for a release whose file changed since it was first downloaded.</summary>
    private static InvalidDataException ChangedReleaseError(string what, string tag) => new(string.Format(Localizer.T(
        "{0} of release {1} is not the same file as when it was downloaded before, so it was not installed. The release may have been replaced: check its releases page."), what, tag));
}

/// <summary>The user chose not to install a download after seeing where it came from; nothing was changed.</summary>
public sealed class DownloadDeclinedException(string message) : OperationCanceledException(message) { }
