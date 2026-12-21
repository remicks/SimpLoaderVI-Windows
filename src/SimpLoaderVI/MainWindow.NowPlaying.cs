// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.Windows;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private readonly NowPlayingTracker _nowPlaying = new();

    private void SetNowPlaying(object owner, string name, string key, string folder, Process? direct = null)
    {
        _nowPlaying.Start(owner, name, key, folder, direct == null ? null : () => StillRunning(direct));
        RefreshNowPlaying();
    }

    private void ClearNowPlaying(object owner)
    {
        _nowPlaying.Finish(owner);
        RefreshNowPlaying();
    }

    private static bool StillRunning(Process process)
    {
        try { return !process.HasExited; }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException) { return false; }
    }

    private void RefreshNowPlaying()
    {
        if (NowPlayingCard == null) return;
        var row = _nowPlaying.Current;
        NowPlayingCard.Visibility = row == null ? Visibility.Collapsed : Visibility.Visible;
        NowPlayingText.Text = row?.Name ?? "";
        // Resolve the folder only when clicked, not on routine UI updates.
        NowPlayingFolder.IsEnabled = !string.IsNullOrWhiteSpace(row?.Folder);
        NowPlayingSettings.IsEnabled = row != null;
        NowPlayingSaves.IsEnabled = row != null && RunnerHomes.Contains(row.Key, StringComparer.Ordinal);
    }

    private void NowPlayingFolder_Click(object sender, RoutedEventArgs e)
    {
        if (_nowPlaying.Current is not { } row) { RefreshNowPlaying(); return; }
        if (FolderState(row.Folder).Length == 0) OpenFolder(row.Folder);
        else LocBox.Show(this, "This runner’s folder is no longer available.", "Runner folder", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void NowPlayingSettings_Click(object sender, RoutedEventArgs e)
    {
        if (_nowPlaying.Current is not { } row) { RefreshNowPlaying(); return; }
        if (row.Key == AutoSaveDarner) { NvidiaNavButton.IsChecked = true; return; }
        if (row.Key == AutoSaveReVIctory) { ReVIctoryNavButton.IsChecked = true; return; }
        if (RunnerRegistry.LibraryProfiles(_profiles, _config.LocalLoaders)
            .FirstOrDefault(p => RunnerRegistry.Key(p) == row.Key) is { } profile && OpenInstalledRunnerPage(profile)) return;
        LocBox.Show(this, "Open this runner from Library to see its settings.", "Runner settings", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void NowPlayingSaves_Click(object sender, RoutedEventArgs e)
    {
        if (_nowPlaying.Current is not { } row) { RefreshNowPlaying(); return; }
        if (!RunnerHomes.Contains(row.Key, StringComparer.Ordinal)) return;
        // Navigate only: existing Saves guards still own all backup/restore operations.
        _saveRunner = row.Key;
        SaveNavButton.IsChecked = true;
    }
}
