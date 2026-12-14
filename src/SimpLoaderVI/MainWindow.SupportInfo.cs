// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private void PreviewSupportInfo_Click(object sender, RoutedEventArgs e) =>
        ShowTextPreview("Redacted diagnostics preview", CollectRedactedSupportInfo(), editable: false);

    private string CollectRedactedSupportInfo()
    {
        try { return Redact.Text(SupportInfo()); }
        catch (Exception) { return ProductInfo.Name + " " + LauncherUpdateService.CurrentVersionString + "\nCould not collect the diagnostic summary."; }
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
        b.AppendLine($"ReVIctory: {(ReVIctoryInstalled ? "installed" + Tag(_config.ReVIctoryTag) : "not installed")}");
        b.AppendLine($"Save Garage: {(SaveGarage.InstalledVersion(SaveGarage.Folder) is { } sg ? "installed " + sg : "not installed")}");
        var customNumber = 0;
        foreach (var p in _launchProfiles)
        {
            if (IsNvidiaProfile(p)) continue;
            var label = p.IsCustom ? "Custom runner " + ++customNumber : "Runner " + p.Id;
            b.AppendLine($"{label}: {(RunnerInstalled(p) ? "installed" : "not installed")}");
        }
        return b.ToString().TrimEnd();

        static string Tag(string tag) => string.IsNullOrWhiteSpace(tag) ? "" : " " + tag;
    }

}
