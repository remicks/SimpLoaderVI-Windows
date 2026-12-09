// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.RegularExpressions;

namespace SimpLoaderVI.Services;

/// <summary>
/// Hides personal details in text that leaves the PC (support info, a problem report): the user's own folders become
/// %USERPROFILE%, %LOCALAPPDATA% or %APPDATA%, and the Windows user name, the computer name, MAC addresses, Steam IDs
/// and e-mail addresses are replaced with a placeholder. Game and runner output is otherwise kept as it is.
/// </summary>
public static partial class Redact
{
    public const string User = "<user>";
    public const string Computer = "<pc>";

    public static string Text(string text) =>
        Text(text, Environment.UserName, Environment.MachineName,
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            SimpLoaderVI.Services.Paths.LocalData,
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));

    /// <summary>The same with the names and folders given, so checks can use made-up ones.</summary>
    public static string Text(string text, string? userName, string? machineName, string? profile, string? localAppData, string? appData)
    {
        if (string.IsNullOrEmpty(text)) return text ?? "";
        text = Authorization().Replace(text, "$1<redacted>");
        text = SecretValue().Replace(text, "$1<redacted>");
        text = ProviderToken().Replace(text, "<redacted>");
        text = UrlCredentials().Replace(text, "$1<redacted>@");
        text = Webhook().Replace(text, "$1<redacted>");
        text = SignedUrlParameter().Replace(text, "$1<redacted>");
        // Longest folder first: %LOCALAPPDATA% and %APPDATA% are inside the profile folder.
        foreach (var (folder, name) in new[] { (localAppData, "%LOCALAPPDATA%"), (appData, "%APPDATA%"), (profile, "%USERPROFILE%") })
        {
            if (string.IsNullOrWhiteSpace(folder) || folder.Length < 4) continue;
            var trimmed = folder.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            text = ReplaceIgnoreCase(text, trimmed, name);
            text = ReplaceIgnoreCase(text, trimmed.Replace('\\', '/'), name);
        }
        // Any other user's folder too (another account, a path copied from somewhere else).
        text = UsersFolder().Replace(text, m => m.Groups[1].Value + User);
        text = MacAddress().Replace(text, "<mac>");
        text = SteamId().Replace(text, "<steamid>");
        text = Email().Replace(text, "<email>");
        // Whole words only: a short user name such as "dev" must not change words that contain it.
        if (!string.IsNullOrWhiteSpace(userName) && userName.Length >= 3)
            text = Regex.Replace(text, @"(?<![\p{L}\p{N}_])" + Regex.Escape(userName) + @"(?![\p{L}\p{N}_])", User, RegexOptions.IgnoreCase);
        if (!string.IsNullOrWhiteSpace(machineName) && machineName.Length >= 3)
            text = Regex.Replace(text, @"(?<![\p{L}\p{N}_-])" + Regex.Escape(machineName) + @"(?![\p{L}\p{N}_-])", Computer, RegexOptions.IgnoreCase);
        return text;
    }

    private static string ReplaceIgnoreCase(string text, string find, string with) =>
        text.Replace(find, with, StringComparison.OrdinalIgnoreCase);

    [GeneratedRegex(@"([A-Za-z]:[\\/]+Users[\\/]+)(?!Public\b|Default\b|<user>)[^\\/:*?""<>|\r\n]+", RegexOptions.IgnoreCase)]
    private static partial Regex UsersFolder();

    [GeneratedRegex(@"(?<![0-9A-Fa-f:-])(?:[0-9A-Fa-f]{2}[:-]){5}[0-9A-Fa-f]{2}(?![0-9A-Fa-f:-])")]
    private static partial Regex MacAddress();

    [GeneratedRegex(@"(?<!\d)7656119\d{10}(?!\d)")]
    private static partial Regex SteamId();

    [GeneratedRegex(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}")]
    private static partial Regex Email();

    [GeneratedRegex(@"(?im)(\bauthorization\s*:\s*(?:bearer|basic)\s+)\S+")]
    private static partial Regex Authorization();
    // Any NAME=value whose name contains key, token, password or secret (HF_TOKEN, AWS_SECRET_ACCESS_KEY, client_secret...).
    [GeneratedRegex(@"(?i)((?<![A-Za-z0-9])[A-Za-z0-9_.-]*(?:api[_-]?key|access[_-]?key|private[_-]?key|token|password|passwd|pwd|secret)[A-Za-z0-9_.-]*\s*[:=]\s*)(?:""[^""\r\n]*""|'[^'\r\n]*'|[^\s&;,]+)")]
    private static partial Regex SecretValue();
    [GeneratedRegex(@"\b(?:gh[pousr]_[A-Za-z0-9_]{20,}|github_pat_[A-Za-z0-9_]{20,}|sk-[A-Za-z0-9_-]{20,}|hf_[A-Za-z0-9]{30,}|xox[abprs]-[A-Za-z0-9-]{10,}|AKIA[0-9A-Z]{16})\b")]
    private static partial Regex ProviderToken();
    [GeneratedRegex(@"(?i)(https?://)[^\s/@:]+:[^\s/@]+@")]
    private static partial Regex UrlCredentials();
    // A Discord webhook's token part (anyone with it can post to the channel).
    [GeneratedRegex(@"(?i)(https?://(?:[a-z]+\.)?discord(?:app)?\.com/api/webhooks/\d+/)[A-Za-z0-9_-]+")]
    private static partial Regex Webhook();
    // Signed-link parameters (cloud storage, CDN and OAuth links) that work as a password until they expire.
    [GeneratedRegex(@"(?i)([?&](?:sig|signature|x-amz-signature|x-amz-credential|x-amz-security-token|x-goog-signature|x-goog-credential|access_token|code|key)=)[^&\s#""']+")]
    private static partial Regex SignedUrlParameter();
}
