// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Threading;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    /// <summary>True when this copy was started by --play: the self-update waits for the next normal start.</summary>
    private bool _startedToPlay;

    /// <summary>Starts a Library runner for --play, once the window and runners are ready.</summary>
    public void PlayFromCommand(string id)
    {
        _startedToPlay = true;
        Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, () =>
        {
            Log("Started with " + PlayCommand.Switch + " " + id + ".");
            if (TrayLaunchChoices().All(c => c.Id != id))
            {
                RestoreFromTray();
                Log("[!] " + string.Format(Localizer.T("The shortcut names a runner that isn't in your Library: {0}. Add it with Add runners, or make a new shortcut on its page."), id));
                return;
            }
            LaunchTarget(id);
        });
    }

    /// <summary>Another copy was started: play what it asked for, or just come to the front.</summary>
    internal void HandleOtherInstance(string scope, bool allowFileHandoff, bool showIfEmpty = true)
    {
        var requests = allowFileHandoff ? PlayCommand.Drain(Paths.Root, scope) : Array.Empty<string>();
        foreach (var id in requests) PlayFromCommand(id);
        if (requests.Count == 0 && showIfEmpty) RestoreFromTray();
    }

    /// <summary>A desktop shortcut that starts this runner through SimpLoaderVI (also good for a non-Steam game in Steam).</summary>
    private void CreatePlayShortcut(string id, string name)
    {
        if (!PlayCommand.IsValidId(id)) return;
        var exe = Environment.ProcessPath;
        if (string.IsNullOrEmpty(exe) || !File.Exists(exe)) return;
        var safeName = string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '-' : c)).Trim();
        if (safeName.Length == 0) safeName = "Runner";
        var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        var path = Path.Combine(desktop, safeName + " - " + ProductInfo.Name + ".lnk");
        if (File.Exists(path) && LocBox.Show(this, string.Format(Localizer.T("A shortcut named {0} is already on the desktop. Replace it?"), Path.GetFileName(path)),
                "Create shortcut", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        try
        {
            Shortcut.Create(path, exe, Path.GetDirectoryName(exe)!, string.Format(Localizer.T("Start {0} with SimpLoaderVI"), name), PlayCommand.Arguments(id));
            Log(string.Format(Localizer.T("Shortcut created: {0}"), path));
            LocBox.Show(string.Format(Localizer.T("A shortcut to {0} is on your desktop. Opening it starts the runner through SimpLoaderVI.\n\nTo play from Steam, add it there as a non-Steam game: Games > Add a Non-Steam Game to My Library, then Browse to the shortcut."), name),
                "Create shortcut", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Runtime.InteropServices.COMException or ArgumentException)
        {
            LocBox.Show(Localizer.T("The shortcut could not be created: ") + ex.Message, "Create shortcut", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void DarnerShortcut_Click(object sender, RoutedEventArgs e) => CreatePlayShortcut("nvidia", "Darner");
    private void ReVIctoryShortcut_Click(object sender, RoutedEventArgs e) => CreatePlayShortcut(TrayReVIctory, "ReVIctory");
}
