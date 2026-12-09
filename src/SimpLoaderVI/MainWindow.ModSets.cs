// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private void ModSets_Click(object sender, RoutedEventArgs e)
    {
        var key = _modsRunner; var mods = ModsFolderFor(key);
        if (mods.Length == 0) { ModCatalogStatus.Text = "Register a mods folder for this entry first."; return; }
        var homes = RegisteredModsHomes(key); var root = Path.Combine(ModsBackupRoot(mods), "sets");
        var win = NewDialog("Mod sets", 760, 570); win.MinWidth = 420; win.MinHeight = 360; var working = false; CancellationTokenSource? cancellation = null;
        var list = new ListBox { MinHeight = 110, MaxHeight = 230, Tag = "UserContent" };
        var status = Txt("Save the current enabled/disabled selection under a name, or save a Clean set that disables every current mod. Newly added mods stay unchanged. This manages enablement only, not load order or compatibility.");
        var capture = new Button { Content = "Save current set", Style = (Style)FindResource("FooterPrimaryButton") };
        var clean = new Button { Content = "Save clean set", Style = (Style)FindResource("FooterButton") };
        var apply = new Button { Content = "Preview and apply", Style = (Style)FindResource("FooterButton") };
        var undo = new Button { Content = "Undo last change", Style = (Style)FindResource("FooterButton") };
        var remove = new Button { Content = "Remove set", Style = (Style)FindResource("FooterDangerButton") };
        var close = new Button { Content = "Close", IsCancel = true, Style = (Style)FindResource("FooterButton") };
        void Refresh() { list.ItemsSource = _config.NamedModSets.Where(s => s != null && s.RunnerKey == key).ToArray(); }
        void Guard()
        {
            if (!RunnerHomes.Contains(key) || !string.Equals(ModsFolderFor(key), mods, StringComparison.OrdinalIgnoreCase)) throw new IOException("This entry or its mods folder changed. Reopen Mod sets.");
        }
        async Task Capture(bool allOff)
        {
            if (working || RefuseWhileStorageWorkActive("Saving a mod set")) return;
            try
            {
                Guard(); working = _modsImportBusy = true; cancellation = new CancellationTokenSource();
                capture.IsEnabled = clean.IsEnabled = apply.IsEnabled = undo.IsEnabled = remove.IsEnabled = list.IsEnabled = false;
                close.Content = Localizer.T("Cancel");
                var states = await Task.Run(() => ModSets.Scan(mods, homes)); cancellation.Token.ThrowIfCancellationRequested();
                var name = AskText("Mod sets", "Name", allOff ? "Clean" : "My mod set"); if (name == null) return;
                if (allOff) foreach (var item in states.Keys.ToArray()) states[item] = false;
                var set = new NamedModSet { Name = name.Trim(), RunnerKey = key, States = states }; ModSets.Validate(set);
                var previous = _config.NamedModSets;
                var old = previous.FirstOrDefault(x => x != null && x.RunnerKey == key && string.Equals(x.Name, set.Name, StringComparison.OrdinalIgnoreCase));
                if (old != null && LocBox.Show(win, "Replace this named mod set? No mod files are changed.", "Mod sets", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
                if (old == null && previous.Count >= 100) throw new IOException("The mod set library is full (100 sets).");
                if (old != null) set.Id = old.Id;
                _config.NamedModSets = previous.Where(x => x?.Id != set.Id).Append(set).ToList();
                if (!_configService.Save(_config)) { _config.NamedModSets = previous; throw new IOException(_configService.LastSaveError); }
                Refresh(); list.SelectedItem = set; status.Text = "Mod set saved. No mod files were changed.";
            }
            catch (Exception ex) { status.Text = ex.Message; }
            finally
            {
                if (working) { working = _modsImportBusy = false; capture.IsEnabled = clean.IsEnabled = apply.IsEnabled = undo.IsEnabled = remove.IsEnabled = list.IsEnabled = true; close.Content = Localizer.T("Close"); cancellation?.Dispose(); cancellation = null; }
            }
        }
        async Task Change(bool restore)
        {
            if (working || RefuseWhileStorageWorkActive("Changing mod sets")) return;
            try
            {
                Guard();
                var chosen = list.SelectedItem as NamedModSet;
                if (restore)
                {
                    if (!ModSets.HasUndo(mods, root)) { status.Text = "No mod-set change is available to undo."; return; }
                    if (LocBox.Show(win, "Undo the last mod-set change? Newly added mods stay unchanged. Recovery never overwrites a conflicting item.", "Mod sets", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
                }
                else
                {
                    if (chosen is not NamedModSet set) { status.Text = "Choose a mod set first."; return; }
                    var changes = ModSets.Preview(set, await Task.Run(() => ModSets.Scan(mods, homes)));
                    if (ShowTextPreview("Mod sets", string.Join("\n", changes) + "\n\nVerified backups are made before moving mods. No files are deleted or downloaded. Stop the game before applying.", false, "Apply") == null) return;
                }
                if (RefuseWhileStorageWorkActive("Changing mod sets")) return;
                Guard(); working = _modsImportBusy = true; capture.IsEnabled = clean.IsEnabled = apply.IsEnabled = undo.IsEnabled = remove.IsEnabled = list.IsEnabled = false;
                cancellation = new CancellationTokenSource(); close.Content = Localizer.T("Cancel"); status.Text = "Checking backups and applying mod states...";
                var setToApply = chosen;
                var keep = _config.BackupKeepCount; var budget = _config.BackupBudgetMiB * 1048576L;
                if (restore) await Task.Run(() => ModSets.Undo(mods, root, homes));
                else await Task.Run(() => ModSets.Apply(mods, setToApply!, root, homes, cancellation.Token, keep, budget, warning: message => Dispatcher.Invoke(() => Log("[Mods] " + message))));
                status.Text = restore ? "Previous mod states restored. Newly added mods were kept." : "Mod set applied. Undo last change is available.";
            }
            catch (OperationCanceledException) { status.Text = "Cancelled. Any started moves were rolled back; recovery information is kept if needed."; }
            catch (Exception ex) { status.Text = ex.Message; }
            finally
            {
                if (working) { working = _modsImportBusy = false; capture.IsEnabled = clean.IsEnabled = apply.IsEnabled = undo.IsEnabled = remove.IsEnabled = list.IsEnabled = true; close.Content = Localizer.T("Close"); cancellation?.Dispose(); cancellation = null; RefreshModsPage(); }
            }
        }
        capture.Click += async (_, _) => await Capture(false); clean.Click += async (_, _) => await Capture(true);
        apply.Click += async (_, _) => await Change(false); undo.Click += async (_, _) => await Change(true);
        remove.Click += (_, _) =>
        {
            if (list.SelectedItem is not NamedModSet item) return;
            if (LocBox.Show(win, "Remove this named set? Mod files stay on disk.", "Mod sets", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            var previous = _config.NamedModSets; _config.NamedModSets = previous.Where(x => x != item).ToList();
            if (!_configService.Save(_config)) { _config.NamedModSets = previous; status.Text = _configService.LastSaveError; } else { Refresh(); status.Text = "Set removed. Mod files were kept."; }
        };
        close.Click += (_, _) => { if (working) cancellation?.Cancel(); else win.Close(); };
        win.Closing += (_, args) => { if (working) { cancellation?.Cancel(); args.Cancel = true; } };
        var backups = new Button { Content = "Open backup folder", Style = (Style)FindResource("FooterButton"), HorizontalAlignment = HorizontalAlignment.Left };
        backups.Click += (_, _) =>
        {
            try
            {
                if (!Directory.Exists(root)) { status.Text = "No mod-set backups yet."; return; }
                if (SafeStorage.HasReparsePoint(root)) throw new IOException("Linked backup folder refused.");
                var start = new System.Diagnostics.ProcessStartInfo(ProcessRunner.RequireTool("explorer.exe")) { UseShellExecute = true }; start.ArgumentList.Add(root);
                using var process = System.Diagnostics.Process.Start(start);
            }
            catch (Exception ex) { status.Text = ex.Message; }
        };
        win.Content = DialogLayout([list, status, backups], capture, clean, apply, undo, remove, close); Refresh(); win.ShowDialog();
    }
}
