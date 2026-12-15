// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private Dictionary<string, string> SetupPaths(string runner) => runner switch
    {
        "darner" => new() { ["darner-settings.txt"] = NvSettingsPath() },
        "revictory" => new() { [ReVIctorySettings.LauncherFile] = ReVIctorySettingsPath(ReVIctorySettings.LauncherFile), [ReVIctorySettings.OverlayFile] = ReVIctorySettingsPath(ReVIctorySettings.OverlayFile) },
        _ => throw new InvalidDataException("Unsupported standalone runner.")
    };
    private static string SetupRoot(string runner) => Path.Combine(Paths.Root, "setup-recovery", runner);
    private void RefreshSetupEditor(string runner)
    {
        if (runner == "darner") { _nvDirty = false; EditorCheckpoint(runner); LoadNvidiaSettings(); }
        else { _reviSetDirty = false; EditorCheckpoint(runner); LoadReVIctorySettings(); }
    }
    private bool ConfirmSetupDraft(string runner) => !EditorDirty(runner) || LocBox.Show(this,
        Localizer.T("Discard unsaved changes?") + "\n\n" + runner, "Runner setups", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;
    private async Task<bool> ApplyStandaloneProfileAsync(GameSetup profile)
    {
        if (profile.Standalone is not { } setup || RefuseWhileStorageWorkActive("Applying a runner setup")) return false;
        try
        {
            StandaloneSetups.Validate(setup);
            if (setup.Runner == "revictory" && !RecoverReviSettingsSave()) return false;
            var paths = SetupPaths(setup.Runner);
            var (changes, fingerprints) = await Task.Run(() =>
            {
                var diff = StandaloneSetups.Preview(setup, paths, out var expected);
                return (diff, expected);
            });
            if (changes.Count == 0) { GameLibraryStatus.Text = "This setup matches the saved runner settings."; return false; }
            if (ShowTextPreview("Runner setups", profile.Name + "\n\n" + string.Join("\n", paths.Select(x => x.Key + ": " + x.Value)) + "\n\n" + string.Join("\n", changes) +
                "\n\nOnly the listed runner settings change. Unknown settings, saves and mods are kept. The runner is not launched. Missing keys restore the runner's default behavior. Undo keeps the previous file contents locally.", false, "Apply settings") == null) return false;
            if (RefuseWhileStorageWorkActive("Applying a runner setup") || !ConfirmSetupDraft(setup.Runner)) return false;
            if (RefuseWhileStorageWorkActive("Applying a runner setup")) return false;
            // Recheck the active file mapping after the preview, including an inherited Darner override.
            if (paths.Any(x => !string.Equals(SetupPaths(setup.Runner)[x.Key], x.Value, StringComparison.OrdinalIgnoreCase))) throw new IOException("Settings targets changed. Review this setup again.");
            _storageBusy = true;
            try { await Task.Run(() => StandaloneSetups.Apply(setup, paths, SetupRoot(setup.Runner), expected: fingerprints)); }
            finally { _storageBusy = false; }
            RefreshSetupEditor(setup.Runner);
            GameLibraryStatus.Text = "Runner setup applied. Start the runner manually to use it; saves and mods were kept.";
            return true;
        }
        catch (Exception ex) { GameLibraryStatus.Text = "Could not apply setup: " + ex.Message; LocBox.Show(this, ex.Message, "Runner setups", MessageBoxButton.OK, MessageBoxImage.Warning); return false; }
    }
    private void StandaloneSetups_Click(object sender, RoutedEventArgs e)
    {
        var runner = (sender as FrameworkElement)?.Tag as string ?? "";
        if (runner is not ("darner" or "revictory")) return;
        RefreshGameLibrary(); var win = NewDialog("Runner setups", 740, 520); win.MinWidth = 420; win.MinHeight = 340;
        var list = new ListBox { MinHeight = 100, MaxHeight = 220, Tag = "UserContent" };
        var status = Txt("Capture this runner's saved settings under a name. These setups also appear under Home > Game profiles. Apply always previews changes and never launches a runner. Save or Revert pending settings before capturing.");
        var save = new Button { Content = "Save current setup", Style = (Style)FindResource("FooterPrimaryButton") };
        var apply = new Button { Content = "Preview and apply", Style = (Style)FindResource("FooterButton") };
        var undo = new Button { Content = "Undo last change", Style = (Style)FindResource("FooterButton") };
        var keep = new Button { Content = "Keep current settings", Style = (Style)FindResource("FooterButton") };
        var remove = new Button { Content = "Remove setup", Style = (Style)FindResource("FooterDangerButton") };
        var close = new Button { Content = "Close", IsCancel = true, Style = (Style)FindResource("FooterButton") };
        var working = false;
        void Refresh() => list.ItemsSource = _gameLibrary!.Data.Profiles.Where(p => p.Standalone?.Runner == runner).ToArray();
        void Busy(bool value) { working = value; save.IsEnabled = apply.IsEnabled = undo.IsEnabled = keep.IsEnabled = remove.IsEnabled = list.IsEnabled = close.IsEnabled = !value; }
        save.Click += async (_, _) =>
        {
            if (working || RefuseWhileStorageWorkActive("Saving a runner setup")) return;
            if (EditorDirty(runner)) { status.Text = "Save or Revert this runner's pending settings first."; return; }
            Busy(true);
            try
            {
                var paths = SetupPaths(runner);
                if (runner == "revictory" && !RecoverReviSettingsSave()) return;
                var primary = paths[runner == "darner" ? "darner-settings.txt" : ReVIctorySettings.LauncherFile];
                if (!File.Exists(primary)) throw new IOException("Run the runner once to create its settings file before capturing a setup.");
                StandaloneSetup snapshot;
                _storageBusy = true;
                try { snapshot = await Task.Run(() => StandaloneSetups.Capture(runner, paths)); }
                finally { _storageBusy = false; }
                var name = AskText("Runner setups", "Name", runner + " setup"); if (name == null) return;
                var next = _gameLibrary!.Copy(); var old = next.Profiles.FirstOrDefault(p => p.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
                if (old != null && LocBox.Show(win, "Replace this named profile? Game files, saves and mods are kept.", "Runner setups", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
                var profile = new GameSetup { Name = name.Trim(), RunnerId = "standalone:" + runner, Standalone = snapshot };
                if (old != null) { profile.Id = old.Id; next.Profiles.Remove(old); }
                next.Profiles.Add(profile); PersistGameLibrary(next); Refresh(); list.SelectedItem = _gameLibrary.Data.Profiles.First(p => p.Id == profile.Id); GameProfilesBox.SelectedItem = list.SelectedItem; status.Text = "Runner setup saved. No runner settings were changed.";
            }
            catch (Exception ex) { status.Text = ex.Message; }
            finally { Busy(false); }
        };
        apply.Click += async (_, _) =>
        {
            if (working || list.SelectedItem is not GameSetup profile) return;
            Busy(true); try { if (await ApplyStandaloneProfileAsync(profile)) status.Text = "Runner setup applied. Launch manually when ready."; } finally { Busy(false); }
        };
        undo.Click += async (_, _) =>
        {
            if (working || RefuseWhileStorageWorkActive("Restoring runner settings") || !ConfirmSetupDraft(runner)) return;
            if (RefuseWhileStorageWorkActive("Restoring runner settings")) return;
            try
            {
                var paths = SetupPaths(runner);
                if (runner == "revictory" && !RecoverReviSettingsSave()) return;
                if (!StandaloneSetups.HasUndo(runner, paths, SetupRoot(runner))) { status.Text = "No setup change is available to undo."; return; }
                if (LocBox.Show(win, "Restore the settings from before the last setup change? Later external edits will not be overwritten.", "Runner setups", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
                if (RefuseWhileStorageWorkActive("Restoring runner settings")) return;
                if (paths.Any(x => !string.Equals(SetupPaths(runner)[x.Key], x.Value, StringComparison.OrdinalIgnoreCase))) throw new IOException("Settings targets changed. Review this setup again.");
                Busy(true); _storageBusy = true;
                try { await Task.Run(() => StandaloneSetups.Undo(runner, paths, SetupRoot(runner))); }
                finally { _storageBusy = false; }
                RefreshSetupEditor(runner); status.Text = "Previous settings restored. No runner was launched.";
            }
            catch (Exception ex) { status.Text = ex.Message; }
            finally { Busy(false); }
        };
        remove.Click += (_, _) =>
        {
            if (list.SelectedItem is not GameSetup profile) return;
            if (LocBox.Show(win, "Remove this saved setup? Runner settings and game files are kept.", "Runner setups", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            try { var next = _gameLibrary!.Copy(); next.Profiles.RemoveAll(p => p.Id == profile.Id); PersistGameLibrary(next); Refresh(); status.Text = "Saved setup removed. Runner files were kept."; }
            catch (Exception ex) { status.Text = ex.Message; }
        };
        keep.Click += (_, _) =>
        {
            if (working || RefuseWhileStorageWorkActive("Keeping runner settings")) return;
            if (LocBox.Show(win, "Keep the current settings files and archive the last recovery record? No runner files are changed. You can then apply a new setup.", "Runner setups", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            if (RefuseWhileStorageWorkActive("Keeping runner settings")) return;
            try { StandaloneSetups.KeepCurrent(runner, SetupPaths(runner), SetupRoot(runner)); status.Text = "Current files kept. Recovery record archived locally."; }
            catch (Exception ex) { status.Text = ex.Message; }
        };
        var backups = new Button { Content = "Open backup folder", Style = (Style)FindResource("FooterButton"), HorizontalAlignment = HorizontalAlignment.Left };
        backups.Click += (_, _) =>
        {
            try
            {
                var root = SetupRoot(runner); if (!Directory.Exists(root)) { status.Text = "No runner setup backup yet."; return; }
                if (SafeStorage.HasReparsePoint(root)) throw new IOException("Linked backup folder refused.");
                var start = new System.Diagnostics.ProcessStartInfo(ProcessRunner.RequireTool("explorer.exe")) { UseShellExecute = true }; start.ArgumentList.Add(root);
                using var process = System.Diagnostics.Process.Start(start);
            }
            catch (Exception ex) { status.Text = ex.Message; }
        };
        close.Click += (_, _) => win.Close(); win.Closing += (_, args) => { if (working) args.Cancel = true; };
        win.Content = DialogLayout([list, status, backups], save, apply, undo, keep, remove, close); Refresh(); win.ShowDialog();
    }
}
