// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using SimpLoaderVI.Services;
using Forms = System.Windows.Forms;

namespace SimpLoaderVI;

/// <summary>
/// Settings > Launch from the tray menu: the tray icon's right-click menu gets "Launch &lt;runner&gt;" for the runner
/// chosen there. It starts the runner the way its own Play / Launch button does; one that is not installed yet opens its
/// page instead.
/// </summary>
public partial class MainWindow
{
    public const string TrayReVIctory = "tool:revictory";

    private Forms.ToolStripMenuItem? _trayLaunchItem;

    /// <summary>
    /// Every runner a favorite or game profile can name: every runner profile (Darner first), then ReVIctory. Ids are a
    /// profile's id or "tool:revictory".
    /// </summary>
    private List<(string Id, string Name)> LaunchTargets()
    {
        var list = (_profiles ?? []).OrderBy(p => IsNvidiaProfile(p) ? 0 : 1)
            .Select(p => (p.Id, IsNvidiaProfile(p) ? "Darner" : p.Name)).ToList();
        list.Add((TrayReVIctory, "ReVIctory"));
        return list;
    }

    /// <summary>
    /// What the tray can launch: the runners in the Library, in its order, including repositories and local runners added
    /// on this PC ("loader:&lt;id&gt;"). A runner saved here earlier stays offered while it still exists, even if it has left
    /// the Library, so the choice never disappears unseen. The settings page and the tray menu are set up before the
    /// runners are loaded, so until then the list is empty (it is filled again whenever the Library changes).
    /// </summary>
    private List<(string Id, string Name)> TrayLaunchChoices()
    {
        if (_profiles == null) return [];
        var list = InstalledRunnerLibrary.Build(_config, _profiles).Select(entry => (Id: TrayId(entry), entry.Name)).ToList();
        if (_config.TrayRunnerId.Length > 0 && list.All(c => c.Id != _config.TrayRunnerId)
            && LaunchTargets().FirstOrDefault(c => c.Id == _config.TrayRunnerId) is { Id.Length: > 0 } saved)
            list.Add(saved);
        return list;
    }

    public static string TrayId(InstalledRunnerEntry entry) => entry.Key switch
    {
        InstalledRunnerLibrary.DarnerKey => "nvidia",
        InstalledRunnerLibrary.ReVIctoryKey => TrayReVIctory,
        _ when entry.Key.StartsWith("loader:", StringComparison.Ordinal) => entry.Key,
        _ => entry.Profile?.Id ?? entry.Key
    };

    private (string Id, string Name)? TrayLaunchChoice =>
        _config.TrayRunnerId.Length == 0 ? null
        : TrayLaunchChoices().Where(c => c.Id == _config.TrayRunnerId).Select(c => ((string, string)?)c).FirstOrDefault();

    private void FillTrayLaunchBox()
    {
        var rows = new List<ChoiceRow> { new(Localizer.T("Off"), "") };
        rows.AddRange(TrayLaunchChoices().Select(c => new ChoiceRow(c.Name, c.Id)));
        // Filling the box is not a choice: the saved runner stays saved even while it is not in the list yet.
        var loading = _loadingWindowSettings;
        _loadingWindowSettings = true;
        try
        {
            TrayLaunchBox.ItemsSource = rows;
            TrayLaunchBox.SelectedItem = rows.FirstOrDefault(r => (string)r.Value == (TrayLaunchChoice?.Id ?? "")) ?? rows[0];
        }
        finally { _loadingWindowSettings = loading; }
    }

    private void TrayLaunchBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (_loadingWindowSettings || TrayLaunchBox.SelectedItem is not ChoiceRow { Value: string id } || id == _config.TrayRunnerId) return;
        _config.TrayRunnerId = id;
        SaveShellState();
        UpdateTrayLaunchItem();
        WindowSettingsStatus.Text = id.Length == 0
            ? Localizer.T("The tray menu launches nothing.")
            : string.Format(Localizer.T("Right-click the tray icon and choose Launch {0}."), ((ChoiceRow)TrayLaunchBox.SelectedItem).Text);
    }

    /// <summary>Shows "Launch &lt;name&gt;" in the tray menu when a runner is chosen, in the current language.</summary>
    private void UpdateTrayLaunchItem()
    {
        if (_trayLaunchItem == null) return;
        var choice = TrayLaunchChoice;
        _trayLaunchItem.Visible = choice != null;
        _trayLaunchItem.Text = choice is { } c ? string.Format(Localizer.T("Launch {0}"), c.Name) : "";
    }

    /// <summary>Starts the chosen runner like its own button does. Not installed: its page opens so it can be installed.</summary>
    private void TrayLaunch() => LaunchTarget(_config.TrayRunnerId);

    private void LaunchTarget(string id)
    {
        if (RefuseWhileStorageWorkActive("Launch")) return;
        if (id.StartsWith("loader:", StringComparison.Ordinal))
        {
            // A local runner: its page holds its settings and starts it, as its own Launch game button does.
            OpenLibraryEntry(id);
            if (ActiveRunnerPage is { } localPage && localPage.Key == id) RunnerPageAction(localPage, "launch");
            else RestoreFromTray();
            return;
        }
        if (id == TrayReVIctory)
        {
            if (!ReVIctoryInstalled) { RestoreFromTray(); ReVIctoryNavButton.IsChecked = true; return; }
            ReVIctoryPlay_Click(this, new RoutedEventArgs());
            return;
        }
        if (_profiles.FirstOrDefault(p => p.Id == id) is not { } profile) return;
        // Never stops a running game (Launch_Click would treat a second click as Stop) and waits for storage work.
        if (RefuseWhileStorageWorkActive("Launch")) return;
        if (IsNvidiaProfile(profile))
        {
            NvidiaNavButton.IsChecked = true;
            if (!NvidiaInstalled) { RestoreFromTray(); return; }
            NvidiaFramegen_Click(this, new RoutedEventArgs());
            return;
        }
        FocusRunner(profile);
        if (!RunnerInstalled(profile))
        {
            RestoreFromTray();
            Log(string.Format(Localizer.T("{0} is not installed yet: install it here, then the tray menu can launch it."), profile.Name));
            return;
        }
        // A CNF / Larp repository starts through its page (its launcher and settings), like its Launch game button.
        if (ActiveRunnerPage is { } page && page.Key == RunnerRegistry.Key(profile)) RunnerPageAction(page, "launch");
        else Launch_Click(this, new RoutedEventArgs());
    }
}
