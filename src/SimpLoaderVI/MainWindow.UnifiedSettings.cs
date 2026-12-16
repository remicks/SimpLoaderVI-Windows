// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;
using Microsoft.Win32;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private void InitializeAppearancePreview()
    {
        foreach (var combo in new[] { AppearanceModeBox, AppearanceAccentBox, AppearanceFontBox, AppearanceHeadingFontBox, AppearanceBackgroundBox })
            combo.SelectionChanged += (_, _) => RefreshAppearancePreview();
        AppearanceHexBox.TextChanged += (_, _) => RefreshAppearancePreview();
        foreach (var combo in new[] { AppearanceModeBox, AppearanceAccentBox, AppearanceFontBox, AppearanceHeadingFontBox, AppearanceBackgroundBox })
            combo.SelectionChanged += (_, _) => _appearanceDraftRevision.Changed();
        AppearanceHexBox.TextChanged += (_, _) => _appearanceDraftRevision.Changed();
        SystemParameters.StaticPropertyChanged += RefreshPreviewForSystem;
        Closed += (_, _) => SystemParameters.StaticPropertyChanged -= RefreshPreviewForSystem;
        RefreshAppearancePreview();
    }

    private void RefreshPreviewForSystem(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SystemParameters.HighContrast))
            _ = Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(RefreshAppearancePreview));
    }

    private void RefreshAppearancePreview()
    {
        static SolidColorBrush ColorBrush(string hex) => new((Color)ColorConverter.ConvertFromString(hex));
        var preset = AppearanceAccentBox.SelectedItem as string ?? ThemeCatalog.DefaultPreset;
        var hex = ThemeCatalog.ValidHex(AppearanceHexBox.Text) ? ThemeCatalog.NormalizeHex(AppearanceHexBox.Text) : null;
        var surfaceName = preset is "Pink & Blue" or "Custom" ? "Graphite" : preset;
        var dark = ThemeService.ResolveDark(AppearanceModeBox.SelectedItem as string ?? "Dark");
        var surface = ThemeCatalog.Surfaces(surfaceName, dark);
        var accent = ThemeCatalog.EffectiveAccent(preset, hex);
        var highContrast = SystemParameters.HighContrast;
        AppearancePreviewSample.Background = highContrast ? SystemColors.WindowBrush : ColorBrush(surface.Window);
        var (photo, scrim) = ThemeService.BackgroundLayers(AppearanceBackgroundBox.SelectedItem as string, preset, surface, dark, highContrast);
        AppearancePreviewPhoto.Background = photo;
        AppearancePreviewScrim.Background = scrim;
        AppearancePreviewHeading.Foreground = AppearancePreviewBody.Foreground = highContrast ? SystemColors.WindowTextBrush : ColorBrush(surface.Text);
        AppearancePreviewAccent.Background = highContrast ? SystemColors.HighlightBrush : ColorBrush(accent);
        AppearancePreviewAction.Foreground = highContrast ? SystemColors.HighlightTextBrush : ColorBrush(ThemeCatalog.OnAccent(accent));
        var ui = ThemeService.InterfaceFont(AppearanceFontBox.SelectedItem as string);
        AppearancePreviewBody.FontFamily = AppearancePreviewAction.FontFamily = ui;
        AppearancePreviewHeading.FontFamily = ThemeService.BundledHeadingFamily(ThemeCatalog.NormalizeHeadingFont(AppearanceHeadingFontBox.SelectedItem as string), ui) ?? ui;
        AppearancePreviewStatus.Text = highContrast
            ? Localizer.T("Windows high contrast colors take priority.")
            : preset == "Custom" && hex is null
                ? Localizer.T("Enter a color in #RRGGBB format. The preview shows a fallback until then.")
                : Localizer.T("Preview shows colors, fonts, and background. Select Save appearance to keep them.");
    }

    private void ResetAppearanceDraft_Click(object sender, RoutedEventArgs e)
    {
        _appearanceDraftRevision.Changed();
        var defaults = new AppConfig();
        AppearanceModeBox.SelectedItem = defaults.ThemeMode;
        AppearanceAccentBox.SelectedItem = defaults.AccentName;
        AppearanceHexBox.Text = defaults.CustomAccent;
        AppearanceFontBox.SelectedItem = defaults.UiFont;
        AppearanceHeadingFontBox.SelectedItem = defaults.HeadingFont;
        AppearanceBackgroundBox.SelectedItem = defaults.Background;
        SetPaletteStatus("Defaults are previewed. Select Save appearance to keep them.");
    }

    private const string FamilyPaletteFilter = "Family palette (*.palette.json)|*.palette.json";
    private bool _paletteBusy;
    private readonly AppearanceDraftVersion _appearanceDraftRevision = new();

    private async void ImportFamilyPalette_Click(object sender, RoutedEventArgs e)
    {
        if (_paletteBusy) return;
        var dialog = new OpenFileDialog { Filter = FamilyPaletteFilter, CheckFileExists = true, Multiselect = false };
        if (dialog.ShowDialog(this) != true) return;
        _paletteBusy = true;
        var revision = _appearanceDraftRevision.Current;
        try
        {
            await using var input = new FileStream(dialog.FileName, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);
            var accent = await FamilyPalette.ReadAsync(input);
            if (!_appearanceDraftRevision.Matches(revision))
            {
                SetPaletteStatus("Appearance changed while the file was loading. Import again to use that palette.");
                return;
            }
            AppearanceAccentBox.SelectedItem = "Custom";
            AppearanceHexBox.Text = accent;
            SetPaletteStatus("Accent imported into the preview. Select Save appearance to keep it.");
        }
        catch (InvalidDataException ex) { SetPaletteStatus(ex.Message); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            SetPaletteStatus("Could not read the palette. Select an accessible palette file.");
        }
        finally { _paletteBusy = false; }
    }

    private void ExportFamilyPalette_Click(object sender, RoutedEventArgs e)
    {
        if (_paletteBusy) return;
        var preset = AppearanceAccentBox.SelectedItem as string ?? ThemeCatalog.DefaultPreset;
        if (preset == "Custom" && !ThemeCatalog.ValidHex(AppearanceHexBox.Text))
        {
            SetPaletteStatus("Enter a color in #RRGGBB format.");
            AppearanceHexBox.Focus();
            return;
        }
        var accent = ThemeCatalog.EffectiveAccent(preset, AppearanceHexBox.Text);
        var dialog = new SaveFileDialog { Filter = FamilyPaletteFilter, DefaultExt = ".palette.json",
            AddExtension = true, OverwritePrompt = true, FileName = "SimpLoaderVI.palette.json" };
        if (dialog.ShowDialog(this) != true) return;
        var temporary = "";
        try
        {
            var destination = dialog.FileName.EndsWith(".palette.json", StringComparison.OrdinalIgnoreCase)
                ? dialog.FileName : throw new InvalidDataException("Choose a file name ending in .palette.json.");
            var candidate = Path.Combine(Path.GetDirectoryName(destination)!, ".palette-" + Guid.NewGuid().ToString("N") + ".tmp");
            using (var output = new FileStream(candidate, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                temporary = candidate;
                output.Write(FamilyPalette.Encode(accent));
                output.Flush(flushToDisk: true);
            }
            File.Move(temporary, destination, overwrite: true);
            temporary = "";
            SetPaletteStatus("Palette exported. It contains only the previewed accent color.");
        }
        catch (InvalidDataException ex) { SetPaletteStatus(ex.Message); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            SetPaletteStatus("Could not save the palette. Choose a writable folder.");
        }
        finally
        {
            if (temporary.Length != 0)
                try { File.Delete(temporary); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    private void SetPaletteStatus(string message)
    {
        PaletteTransferStatus.Text = Localizer.T(message);
        RaiseLiveStatus(PaletteTransferStatus);
    }

    private static void RaiseLiveStatus(TextBlock text)
    {
        if (text.IsVisible && AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged))
            UIElementAutomationPeer.CreatePeerForElement(text)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
    }

    private void HelpSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || string.IsNullOrWhiteSpace(HelpSearchBox.Text)) return;
        var first = HelpTopicsPanel.Children.OfType<Border>()
            .FirstOrDefault(b => Equals(b.Tag, "HelpTopic") && b.Visibility == Visibility.Visible)?.Child as Expander;
        if (first == null) return;
        e.Handled = true;
        FocusHelpOrSettingsExpander(first);
        first.BringIntoView();
    }

    private static void FocusHelpOrSettingsExpander(Expander expander)
    {
        expander.ApplyTemplate();
        if (expander.Template.FindName("HeaderToggle", expander) is System.Windows.Controls.Primitives.ToggleButton header)
            header.Focus();
        else
            expander.Focus();
    }

    private void HelpSettingsLink_Click(object sender, RoutedEventArgs e)
    {
        SettingsNavButton.IsChecked = true;
        if (SettingsView.Visibility == Visibility.Visible)
            _ = Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
            {
                if (!SettingsView.IsVisible) return;
                SettingsJump_Click(sender, e);
                if (ReferenceEquals(sender, HelpAppUpdatesButton) && CheckLauncherUpdateButton.IsEnabled)
                    CheckLauncherUpdate_Click(sender, e);
            }));
    }

    private void SimpReleaseNotes_Click(object sender, RoutedEventArgs e) =>
        OpenSite("https://github.com/remicks/SimpLoaderVI-Windows/releases");

    private string? _latestLauncherVersionSeen;

    private void RefreshLauncherVersionDetails(string? latest = null)
    {
        if (!string.IsNullOrWhiteSpace(latest)) _latestLauncherVersionSeen = latest;
        var version = string.Format(Localizer.T("Installed: {0} ({1})"), LauncherUpdateService.CurrentVersionString,
            Localizer.T(LauncherUpdateService.InstallKind == UpdateInstallKind.Portable ? "Portable" : "Installer"));
        HelpVersionDetails.Text = version;
        var last = _config.LastLauncherUpdateCheck == DateTime.MinValue
            ? Localizer.T("Not checked yet") : _config.LastLauncherUpdateCheck.ToLocalTime().ToString("g");
        LauncherVersionDetails.Text = version + "\n" +
            string.Format(Localizer.T("Latest known: {0}"), _latestLauncherVersionSeen ?? Localizer.T("Unknown")) + "\n" +
            string.Format(Localizer.T("Last successful check: {0}"), last);
    }
}

/// <summary>UI-thread generation gate for work that completes after appearance edits.</summary>
internal sealed class AppearanceDraftVersion
{
    internal long Current { get; private set; }
    internal void Changed() => Current++;
    internal bool Matches(long snapshot) => snapshot == Current;
}
