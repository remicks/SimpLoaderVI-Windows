// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

/// <summary>
/// Settings > Copy support info: a short, plain-text summary for a bug report. It has versions and what is installed,
/// and no names, folders, user names or saves: paths are shown with %LOCALAPPDATA% in place of the user's folder.
/// </summary>
public partial class MainWindow
{
    private void CopySupportInfo_Click(object sender, RoutedEventArgs e)
    {
        string text;
        try { text = Redact.Text(SupportInfo()); }   // anything shown for sharing is redacted first
        catch (Exception ex) { text = ProductInfo.Name + " " + LauncherUpdateService.CurrentVersionString + "\nCould not collect everything: " + ex.Message; }
        try
        {
            Clipboard.SetText(text);
            LauncherUpdateStatusText.Text = Localizer.T("Support info copied. Paste it into your bug report.");
        }
        catch (Exception ex) when (ex is COMException or ExternalException)
        {
            LauncherUpdateStatusText.Text = Localizer.T("The clipboard is busy. Try again.");
        }
    }

    private string SupportInfo()
    {
        static string YesNo(bool value) => value ? "yes" : "no";
        var b = new StringBuilder();
        b.AppendLine($"{ProductInfo.Name} {LauncherUpdateService.CurrentVersionString} ({LauncherUpdateService.InstallKind.ToString().ToLowerInvariant()})");
        b.AppendLine($"Windows: {RuntimeInformation.OSDescription} {RuntimeInformation.OSArchitecture}");
        b.AppendLine($".NET: {Environment.Version}");
        b.AppendLine($"Language: {Localizer.Language}");
        b.AppendLine($"Game folder set: {YesNo(!string.IsNullOrWhiteSpace(_config.GameFolder) && Directory.Exists(_config.GameFolder))}");
        b.AppendLine($"Own runners folder: {YesNo(!string.IsNullOrWhiteSpace(_config.CustomRunnersDir))}, own cache folder: {YesNo(!string.IsNullOrWhiteSpace(_config.CustomCacheDir))}");
        b.AppendLine();
        b.AppendLine($"Darner: {(NvidiaInstalled ? "installed" + Tag(_config.NvidiaTag) : "not installed")}");
        b.AppendLine($"FoxHound: {(FoxHoundInstalled ? "installed" + Tag(_config.FoxHoundTag) : "not installed")}");
        b.AppendLine($"ReVIctory: {(ReVIctoryInstalled ? "installed" + Tag(_config.ReVIctoryTag) : "not installed")}");
        b.AppendLine($"Save Garage: {(SaveGarage.InstalledVersion(SaveGarage.Folder) is { } sg ? "installed " + sg : "not installed")}");
        foreach (var p in _launchProfiles)
        {
            if (IsNvidiaProfile(p)) continue;
            var custom = p.IsCustom ? " (custom" + (string.IsNullOrWhiteSpace(p.GitUrl) ? ", no URL" : "") + ")" : "";
            b.AppendLine($"Runner {p.Id}{custom}: {(RunnerInstalled(p) ? "installed" : "not installed")}");
        }
        b.AppendLine();
        b.AppendLine("Logs: " + Anonymous(Path.GetDirectoryName(LaunchService.GameLogPath)!));
        b.AppendLine("Settings: " + Anonymous(Paths.Root));
        return b.ToString().TrimEnd();

        static string Tag(string tag) => string.IsNullOrWhiteSpace(tag) ? "" : " " + tag;
    }

    /// <summary>A path with the user's own folders replaced by %LOCALAPPDATA% or %USERPROFILE%.</summary>
    internal static string Anonymous(string path)
    {
        foreach (var (folder, name) in new[]
                 {
                     (SimpLoaderVI.Services.Paths.LocalData, "%LOCALAPPDATA%"),
                     (Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "%USERPROFILE%")
                 })
        {
            if (folder.Length > 0 && path.StartsWith(folder, StringComparison.OrdinalIgnoreCase))
                return name + path[folder.Length..];
        }
        return Path.IsPathRooted(path) ? "(another folder)" : path;
    }
}
