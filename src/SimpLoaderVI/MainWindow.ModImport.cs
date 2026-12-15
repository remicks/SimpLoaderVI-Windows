// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Services;
using Microsoft.Win32;

namespace SimpLoaderVI;

/// <summary>
/// Mods page: adding your own mods. "Add mods..." / "Add folder..." on each mods folder card, or drop files and folders
/// onto the card. Each item is copied (never moved) into the runner's mods folder through a staging folder; links are
/// not followed, the mods folder must be inside a known game home, and existing items are replaced only when the user
/// agrees.
/// </summary>
public partial class MainWindow
{
    private const int ModImportMaxFiles = 20_000;
    private const long ModImportMaxBytes = 4L * 1024 * 1024 * 1024;

    private bool _modsImportBusy;

    public sealed record ModImportResult(List<string> Added, List<string> Skipped, List<string> Errors);

    /// <summary>
    /// The names among <paramref name="sources"/> that already exist in <paramref name="mods"/> (asked about before
    /// <see cref="ImportMods"/> replaces them).
    /// </summary>
    public static List<string> ModImportConflicts(string mods, IEnumerable<string> sources) =>
        sources.Select(s => Path.GetFileName(Path.TrimEndingDirectorySeparator(s)))
            .Where(name => name.Length > 0 && (File.Exists(Path.Combine(mods, name)) || Directory.Exists(Path.Combine(mods, name))))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>
    /// Copies each file or folder in <paramref name="sources"/> into <paramref name="mods"/> under its own name. A source
    /// that is a link, the mods folder itself, inside it or one of its parents is refused; links inside a folder are
    /// skipped. Each item is copied into a staging folder first, then the old item (when <paramref name="replaceExisting"/>)
    /// is deleted through <see cref="SafeStorage.DeleteGameData"/> and the copy moved in, so a failed copy changes nothing.
    /// </summary>
    public static ModImportResult ImportMods(string mods, IEnumerable<string> sources, bool replaceExisting, IReadOnlyList<string>? homes = null, bool keepDisabled = false)
    {
        var result = new ModImportResult(new(), new(), new());
        if ((SafeStorage.ProblemWithModFolder(mods) ?? SafeStorage.ProblemWithGameDataDelete(mods, homes)) is { } problem)
        {
            result.Errors.Add(Localizer.T("this mods folder cannot be used:") + " " + problem);
            return result;
        }
        // A linked mods folder would leave the staging folder behind (it cannot be removed through the link) and it
        // would then show up as a mod; mod sets refuse it the same way.
        if (SafeStorage.HasReparsePoint(mods))
        {
            result.Errors.Add(Localizer.T("this mods folder cannot be used:") + " " + Localizer.T("Linked or invalid mod folder refused."));
            return result;
        }
        Directory.CreateDirectory(mods);
        var modsFull = SafeStorage.Normalize(mods);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var raw in sources)
        {
            string source, name;
            try
            {
                source = SafeStorage.Normalize(raw);
                name = Path.GetFileName(source);
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                result.Errors.Add(raw + ": " + Localizer.T("invalid path."));
                continue;
            }
            try
            {
                if (name.Length == 0 || !seen.Add(name)) { result.Skipped.Add(raw); continue; }
                var isDir = Directory.Exists(source);
                if (!isDir && !File.Exists(source)) throw new IOException(Localizer.T("not found."));
                if ((File.GetAttributes(source) & FileAttributes.ReparsePoint) != 0) throw new IOException(Localizer.T("links and shortcuts to folders are not copied."));
                if (SafeStorage.IsSameOrInside(source, modsFull) || SafeStorage.IsSameOrInside(modsFull, source)) throw new IOException(Localizer.T("it is already in the mods folder (or contains it)."));

                var target = Path.Combine(modsFull, name);
                var exists = File.Exists(target) || Directory.Exists(target);
                var disabled = Path.Combine(modsFull + ".disabled", name);
                if (exists && !replaceExisting || keepDisabled && (SafeStorage.HasReparsePoint(disabled) || File.Exists(disabled) || Directory.Exists(disabled)))
                { result.Skipped.Add(name); continue; }

                var staging = Path.Combine(modsFull, ".import-" + Guid.NewGuid().ToString("N")[..8]);
                Directory.CreateDirectory(staging);
                try
                {
                    var staged = Path.Combine(staging, name);
                    if (isDir)
                    {
                        long bytes = 0;
                        var files = 0;
                        CopyTreeNoFollow(source, staged, ref bytes, ref files);
                    }
                    else
                    {
                        if (new FileInfo(source).Length > ModImportMaxBytes) throw new IOException(Localizer.T("it is larger than 4 GB."));
                        File.Copy(source, staged, overwrite: false);
                    }
                    // The old item is moved aside (not deleted) first, so a locked file leaves the old mod in place;
                    // it is deleted with the staging folder only once the new copy is in.
                    var aside = Path.Combine(staging, ".replaced-" + name);
                    if (exists)
                    {
                        if (Directory.Exists(target)) Directory.Move(target, aside); else File.Move(target, aside);
                    }
                    try
                    {
                        if (isDir) Directory.Move(staged, target);
                        else File.Move(staged, target);
                    }
                    catch (Exception) when (exists)
                    {
                        if (Directory.Exists(aside)) Directory.Move(aside, target); else if (File.Exists(aside)) File.Move(aside, target);
                        throw;
                    }
                    result.Added.Add(name);
                }
                finally
                {
                    try { SafeStorage.DeleteGameData(staging, homes); }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException) { }
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                result.Errors.Add((name.Length > 0 ? name : raw) + ": " + ex.Message);
            }
        }
        return result;
    }

    /// <summary>Copies a folder tree; links (files or folders) inside it are skipped, never followed. Enforces the limits.</summary>
    private static void CopyTreeNoFollow(string from, string to, ref long bytes, ref int files)
    {
        Directory.CreateDirectory(to);
        foreach (var entry in new DirectoryInfo(from).EnumerateFileSystemInfos())
        {
            if ((entry.Attributes & FileAttributes.ReparsePoint) != 0) continue;
            var dest = Path.Combine(to, entry.Name);
            if (entry is DirectoryInfo dir) CopyTreeNoFollow(dir.FullName, dest, ref bytes, ref files);
            else if (entry is FileInfo file)
            {
                if (++files > ModImportMaxFiles) throw new IOException(Localizer.T("the folder has more than 20,000 files."));
                bytes += file.Length;
                if (bytes > ModImportMaxBytes) throw new IOException(Localizer.T("the folder is larger than 4 GB."));
                file.CopyTo(dest, overwrite: false);
            }
        }
    }

    /// <summary>A runner's mods folder; <paramref name="runner"/> is a <see cref="WorldSmithKeyDarner"/>-style key.</summary>
    private string ModsFolderFor(string runner) => IsRegisteredRunner(runner) ? RegisteredFolder(runner, false) : Path.Combine(runner switch
    {
        WorldSmithKeyDarner => DarnerHome(),
        WorldSmithKeyReVIctory => ReVIctoryHome(),
        _ => VictoryBasedHome()
    }, "mods");

    private void ModsAddFiles_Click(object sender, RoutedEventArgs e) => PickModFiles(_modsRunner);
    private void ModsAddFolder_Click(object sender, RoutedEventArgs e) => PickModFolders(_modsRunner);

    private async void ModsAddZip_Click(object sender, RoutedEventArgs e)
    {
        if (_modsImportBusy || RefuseWhileStorageWorkActive("Adding mods")) return;
        var runner = _modsRunner;
        var dialog = new OpenFileDialog { Title = Localizer.T("Add ZIP..."), Filter = "ZIP (*.zip)|*.zip", CheckFileExists = true };
        if (dialog.ShowDialog(this) != true || _modsImportBusy || RefuseWhileStorageWorkActive("Adding mods")) return;
        var temp = Path.GetTempPath();
        var stage = Path.Combine(temp, "SimpLoaderVI-loose-mod-" + Guid.NewGuid().ToString("N"));
        try
        {
            string[] files;
            _modsImportBusy = true;
            try { files = await Task.Run(() => LooseModZip.Extract(dialog.FileName, stage)); }
            finally { _modsImportBusy = false; }
            await ImportModsFromUiAsync(runner, files, keepExisting: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            ModsImportResultText.Text = Localizer.T("Not added:") + " " + ex.Message;
        }
        finally
        {
            try { if (Directory.Exists(stage)) SafeStorage.DeleteOwnedDirectory(stage, temp); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            { Log("[Mods] Temporary ZIP staging could not be cleared: " + ex.Message); }
        }
    }

    private void PickModFiles(string runner)
    {
        var dlg = new OpenFileDialog
        {
            Title = Localizer.T("Choose mod files to add"),
            Filter = Localizer.T("Mods") + " (*.dll)|*.dll|" + Localizer.T("All files") + " (*.*)|*.*",
            Multiselect = true
        };
        if (dlg.ShowDialog(this) == true && dlg.FileNames.Length > 0) _ = ImportModsFromUiAsync(runner, dlg.FileNames);
    }

    private void PickModFolders(string runner)
    {
        var dlg = new OpenFolderDialog { Title = Localizer.T("Choose mod folders to add"), Multiselect = true };
        if (dlg.ShowDialog(this) == true && dlg.FolderNames.Length > 0) _ = ImportModsFromUiAsync(runner, dlg.FolderNames);
    }

    private static bool IsFileDrop(DragEventArgs e) => e.Data.GetDataPresent(DataFormats.FileDrop);

    private void ModsCard_PreviewDragOver(object sender, DragEventArgs e)
    {
        e.Effects = IsFileDrop(e) && !_modsImportBusy ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private void ModsCard_PreviewDragEnter(object sender, DragEventArgs e)
    {
        if (sender is Border card && IsFileDrop(e)) card.SetResourceReference(Border.BorderBrushProperty, "AccentBrush");
        ModsCard_PreviewDragOver(sender, e);
    }

    private void ModsCard_PreviewDragLeave(object sender, DragEventArgs e)
    {
        if (sender is Border card) card.SetResourceReference(Border.BorderBrushProperty, "SubtleBorderBrush");
    }

    private void ModsCard_PreviewDrop(object sender, DragEventArgs e)
    {
        ModsCard_PreviewDragLeave(sender, e);
        e.Handled = true;
        if (!IsFileDrop(e) || e.Data.GetData(DataFormats.FileDrop) is not string[] paths || paths.Length == 0) return;
        _ = ImportModsFromUiAsync(_modsRunner, paths);
    }

    /// <summary>Checks the folder, asks before replacing, copies off the window's thread, then shows what happened.</summary>
    private async Task ImportModsFromUiAsync(string runnerKey, IReadOnlyList<string> paths, bool keepExisting = false)
    {
        if (_modsImportBusy) return;
        var mods = ModsFolderFor(runnerKey);
        var runner = WorldSmithRunnerName(runnerKey);
        if (SafeStorage.ProblemWithGameDataDelete(mods, RegisteredModsHomes(runnerKey)) is { } problem)
        {
            LocBox.Show(Localizer.T("Mods cannot be added to this folder:") + " " + problem, "Mods", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (RefuseWhileStorageWorkActive("Adding mods")) return;
        var homes = RegisteredModsHomes(runnerKey);
        var existing = keepExisting ? ModImportConflicts(mods, paths).Concat(ModImportConflicts(mods + ".disabled", paths)).ToArray() : [];
        var names = paths.Take(keepExisting ? paths.Count : 12).Select(path =>
        {
            var name = Path.GetFileName(path);
            return existing.Contains(name, StringComparer.OrdinalIgnoreCase) ? name + " (" + Localizer.T("Kept as they were:").TrimEnd(':') + ")" : name;
        }).ToArray();
        var preview = Localizer.T("Add mods to:") + " " + runner + "\n" + mods + "\n\n" + string.Join("\n", names) +
            (paths.Count > names.Length ? "\n…" : "") + "\n\n" + Localizer.T("Copies local files only. Originals are not moved and nothing is launched.");
        preview += "\n\n" + Localizer.T("Third-party mods can contain harmful code. SimpLoaderVI does not verify that imported files are safe. Continue only if you trust the source.");
        if (keepExisting) preview += "\n" + Localizer.T("Existing files are kept. The ZIP layout is checked, not the safety of its contents. Mods may run the next time you start the runner.");
        if (ShowTextPreview("Add mods...", preview, false, "Add mods...", cancelDefault: true, allowCopy: false) == null) return;
        if (_modsImportBusy || RefuseWhileStorageWorkActive("Adding mods") || !ImportTargetUnchanged()) return;

        bool ImportTargetUnchanged()
        {
            if (string.Equals(ModsFolderFor(runnerKey), mods, StringComparison.OrdinalIgnoreCase) &&
                (homes ?? []).SequenceEqual(RegisteredModsHomes(runnerKey) ?? [], StringComparer.OrdinalIgnoreCase)) return true;
            LocBox.Show(this, "The mods folder changed. Review the destination and try again.", "Mods", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
        var replace = false;
        var conflicts = ModImportConflicts(mods, paths);
        if (!keepExisting && conflicts.Count > 0)
        {
            var answer = LocBox.Show(Localizer.T("These are already in the mods folder:") + "\n" + string.Join("\n", conflicts.Take(12)) +
                (conflicts.Count > 12 ? "\n..." : "") + "\n\n" + Localizer.T("Replace them? No keeps the old ones and adds the rest."),
                "Mods", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
            if (answer == MessageBoxResult.Cancel) return;
            replace = answer == MessageBoxResult.Yes;
        }

        if (_modsImportBusy || RefuseWhileStorageWorkActive("Adding mods") || !ImportTargetUnchanged()) return;
        _modsImportBusy = true;
        ModsImportResultText.Text = Localizer.T("Adding mods");
        ModImportResult result;
        try { result = await Task.Run(() => ImportMods(mods, paths, replace, homes, keepDisabled: keepExisting)); }
        finally { _modsImportBusy = false; }

        RefreshModsPage();
        var lines = new List<string>();
        if (result.Added.Count > 0) lines.Add(string.Format(Localizer.T("Added to {0}:"), runner) + " " + string.Join(", ", result.Added));
        if (result.Skipped.Count > 0) lines.Add(Localizer.T("Kept as they were:") + " " + string.Join(", ", result.Skipped));
        if (result.Errors.Count > 0) lines.Add(Localizer.T("Not added:") + "\n" + string.Join("\n", result.Errors));
        ModsImportResultText.Text = string.Join("\n", lines);
        Log("[Mods] " + string.Join(" | ", lines));
        if (result.Errors.Count > 0)
            LocBox.Show(string.Join("\n\n", lines), "Mods", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
