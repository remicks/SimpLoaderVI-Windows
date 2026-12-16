// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private readonly Dictionary<string, string> _reviewedLaunch = new(StringComparer.Ordinal);
    private string? _quickPlayReviewedKey;

    private bool AcceptReviewedLaunch(string key, Func<LaunchReview> next, Action<string> tell)
    {
        if (!_reviewedLaunch.ContainsKey(key)) return true;
        try { if (LaunchReview.Accept(_reviewedLaunch, key, next())) return true; }
        catch (Exception ex) when (ex is IOException or ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        { _reviewedLaunch.Remove(key); }
        if (key == "darner") DarnerLaunchDetailsText.Visibility = Visibility.Collapsed;
        if (key.StartsWith("revictory", StringComparison.Ordinal)) ReviLaunchDetailsText.Visibility = Visibility.Collapsed;
        if (key.StartsWith("source:", StringComparison.Ordinal) || key.StartsWith("local:", StringComparison.Ordinal))
        {
            if (ActiveRunnerPage is { } page) page.LaunchDetails.Visibility = Visibility.Collapsed;
        }
        QuickPlayLaunchDetailsText.Visibility = Visibility.Collapsed;
        tell(Localizer.T("Launch details changed. Review them again, or press Play again to use the current settings."));
        return false;
    }

    private void DisplayLaunchReview(TextBlock control, string key, LaunchReview review)
    {
        _reviewedLaunch[key] = review.Revision;
        control.Text = review.Text;
        control.Visibility = Visibility.Visible;
    }

    private LaunchReview DarnerLaunchReview(bool preload) => LaunchReview.Create("Darner", NvidiaExe,
        Path.GetDirectoryName(NvidiaExe) ?? "", Localizer.T("Darner uses its own saved game settings.") +
        (preload ? "\n" + Localizer.T("Shader preload: on for this launch only.") : ""), new { preload, _config.NvidiaTag, Settings = LaunchReview.FileStamp(NvSettingsPath()) });

    private LaunchReview ReviLaunchReview(string exe, bool arguments, string gameExe) => LaunchReview.Create("ReVIctory", exe,
        Path.GetDirectoryName(exe) ?? "", arguments
            ? (gameExe.Length == 0 ? Localizer.T("Select the game executable in Settings first.") : Localizer.T("Game executable:") + " " + gameExe)
            : Localizer.T("Launcher mode: uses ReVIctory’s own saved settings."), new { arguments, gameExe, _config.ReVIctoryTag,
                LauncherSettings = LaunchReview.FileStamp(ReVIctorySettingsPath(ReVIctorySettings.LauncherFile)),
                OverlaySettings = LaunchReview.FileStamp(ReVIctorySettingsPath(ReVIctorySettings.OverlayFile)) });

    private LaunchReview SourceLaunchReview(RunnerProfile profile)
    {
        var target = LaunchService.SourceTarget(profile);
        var options = _launchStore.Get(profile.Id);
        var preset = _config.UseRecommended && SelectedGpu != "off" ? profile.PresetFor(SelectedGpu) : null;
        var recommended = preset != null;
        var console = !profile.SupportsConsole || SelectedConsoleMode == "off" ? Localizer.T("No console override.") :
            Localizer.T("Console mode:") + " " + (SelectedConsoleMode == "s" ? "Series S" : "Series X");
        var details = Localizer.T("Game executable:") + " " + _config.GameExe + "\n" + console + "\n" +
            Localizer.T(recommended ? "Recommended overrides:" : "No recommended overrides.") +
            (recommended ? " " + SelectedGpu : "") + "\n" +
            Localizer.T(options is { HasNoActiveOptions: false } ? "Custom launch overrides are configured (values hidden)." : "No custom launch overrides.");
        return LaunchReview.Create(profile.Name, target.Exe, target.WorkFolder, details,
            new { profile.Id, profile.LaunchArgs, _config.GameFolder, _config.GameExe, SelectedGpu, SelectedConsoleMode, Preset = preset, EnvironmentOverrides = options?.Env, ExtraArguments = options?.ExtraArgs });
    }

    private async Task<LaunchReview> LocalLaunchReviewAsync(RunnerProfile profile, LocalLoader loader)
    {
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        return await Task.Run(() =>
        {
            if (profile.IsNativeRepository) NativePackages.ValidateLaunch(profile, loader, limit.Token);
            ValidateLocalRuntimeData(loader);
            var start = LocalLoaderService.CreateStartInfo(loader, limit.Token);
            return LaunchReview.Local(loader, start, profile.Name);
        }, limit.Token);
    }

    private async Task UpdateRunnerLaunchDetailsAsync(RunnerPage page)
    {
        var pane = page.LaunchDetails;
        if (pane.Visibility == Visibility.Visible) { pane.Visibility = Visibility.Collapsed; return; }
        pane.Visibility = Visibility.Visible;
        pane.Text = Localizer.T("Checking launch details…");
        try
        {
            if (page.HasLocalSettings)
            {
                var loader = page.ReadLocal();
                var review = await LocalLaunchReviewAsync(page.Profile, loader);
                if (pane.Visibility == Visibility.Visible) DisplayLaunchReview(pane, "local:" + loader.Id, review);
            }
            else DisplayLaunchReview(pane, "source:" + page.Profile.Id, SourceLaunchReview(page.Profile));
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or InvalidOperationException or UnauthorizedAccessException or OperationCanceledException)
        { pane.Text = Localizer.T("Launch details unavailable.") + " " + ex.Message; }
    }

    private async void QuickPlayLaunchDetails_Click(object sender, RoutedEventArgs e)
    {
        var pane = QuickPlayLaunchDetailsText;
        if (pane.Visibility == Visibility.Visible) { pane.Visibility = Visibility.Collapsed; return; }
        pane.Visibility = Visibility.Visible;
        pane.Text = Localizer.T("Checking launch details…");
        if (OneClickProfile is not { } profile) { pane.Text = Localizer.T("Choose a Quick Play runner first."); return; }
        _quickPlayReviewedKey = profile.Id;
        try
        {
            if (!(IsNvidiaProfile(profile) ? NvidiaInstalled : RunnerInstalled(profile)))
            { pane.Text = Localizer.T("This runner is not installed. Play checks for a build instead of launching it."); return; }
            if (IsNvidiaProfile(profile)) DisplayLaunchReview(pane, "darner", DarnerLaunchReview(NvPreloadCheck.IsChecked == true));
            else if (profile.IsNativeRepository)
            {
                var loader = _runnerPages.TryGetValue(RunnerRegistry.Key(profile), out var page) ? page.ReadLocal() : NativePackages.DefaultLoader(profile);
                var review = await LocalLaunchReviewAsync(profile, loader);
                if (pane.Visibility == Visibility.Visible && OneClickProfile?.Id == profile.Id) DisplayLaunchReview(pane, "local:" + loader.Id, review);
            }
            else DisplayLaunchReview(pane, "source:" + profile.Id, SourceLaunchReview(profile));
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or InvalidOperationException or UnauthorizedAccessException or OperationCanceledException)
        { pane.Text = Localizer.T("Launch details unavailable.") + " " + ex.Message; }
    }

    private void DarnerLaunchDetails_Click(object sender, RoutedEventArgs e)
    {
        if (DarnerLaunchDetailsText.Visibility == Visibility.Visible) { DarnerLaunchDetailsText.Visibility = Visibility.Collapsed; return; }
        DisplayLaunchReview(DarnerLaunchDetailsText, "darner", DarnerLaunchReview(NvPreloadCheck.IsChecked == true));
    }

    private void ReviLaunchDetails_Click(object sender, RoutedEventArgs e)
    {
        if (ReviLaunchDetailsText.Visibility == Visibility.Visible) { ReviLaunchDetailsText.Visibility = Visibility.Collapsed; return; }
        var plain = ReviLaunchReview(ReVIctoryExe, false, "");
        var game = ReVIctoryGameExeForArgs();
        var arguments = ReviLaunchReview(ReVIctoryExe, true, game);
        DisplayLaunchReview(ReviLaunchDetailsText, "revictory", plain);
        _reviewedLaunch["revictory:args"] = arguments.Revision;
        ReviLaunchDetailsText.Text += "\n" + Localizer.T("Launch With Arguments:") + " " +
            (game.Length == 0 ? Localizer.T("Select the game executable in Settings first.") : game);
    }
}
