// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

/// <summary>
/// Add runners > Folders: every runner's program, data, mods and saves folders in one list, with Open and Copy path.
/// Read-only: nothing is created, moved or deleted, and a missing folder is only reported.
/// </summary>
public partial class MainWindow
{
    public sealed record FolderEntry(string Group, string Label, string Path);

    /// <summary>"" when the folder exists, else why it cannot be opened ("Not set" or "Folder not found").</summary>
    public static string FolderState(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "Not set";
        try { return Directory.Exists(path) ? "" : "Folder not found"; }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException) { return "Folder not found"; }
    }

    private static string FolderOf(string? exe)
    {
        try { return string.IsNullOrWhiteSpace(exe) ? "" : System.IO.Path.GetDirectoryName(exe) ?? ""; }
        catch (ArgumentException) { return ""; }
    }

    private List<FolderEntry> CollectFolders()
    {
        var list = new List<FolderEntry>();
        void Add(string group, string label, Func<string?> path)
        {
            string value;
            try { value = path() ?? ""; }
            catch (Exception ex) when (ex is ArgumentException or IOException or InvalidOperationException or InvalidDataException or UnauthorizedAccessException) { value = ""; }
            list.Add(new(group, label, value));
        }
        Add("Darner", "Program", () => _config.NvidiaFolder);
        Add("Darner", "Home (saves, settings, cache)", DarnerHome);
        Add("Darner", "Mods", () => ModsFolderFor(WorldSmithKeyDarner));
        Add("FoxHound", "Program", () => FoxHoundRoot);
        Add("ReVIctory", "Program", () => _config.ReVIctoryFolder);
        Add("ReVIctory", "Home (saves, settings)", ReVIctoryHome);
        Add("ReVIctory", "Mods", () => ModsFolderFor(WorldSmithKeyReVIctory));
        Add("Victory-based runners", "Home (saves, settings)", VictoryBasedHome);
        Add("Victory-based runners", "Mods", () => ModsFolderFor(WorldSmithKeyVictory));
        foreach (var p in RunnerRegistry.LibraryProfiles(_profiles, _config.LocalLoaders))
        {
            var key = RunnerRegistry.Key(p);
            if (p.LocalLoader is { } local)
            {
                Add(p.Name, "Program", () => FolderOf(local.FilePath));
                if (!string.IsNullOrWhiteSpace(local.WorkingDirectory)) Add(p.Name, "Working folder", () => local.WorkingDirectory);
            }
            else if (IsLeila(p)) Add(p.Name, "Program", () => _config.LeilaFolder);
            else if (p.IsNativeRepository) Add(p.Name, "Runtime", () => NativePackages.DirectoryFor(p));
            else
            {
                Add(p.Name, "Program", () => FolderOf(RunnerService.ExePath(p)));
                Add(p.Name, "Source", () => RunnerService.SourceDir(p));
            }
            if (_config.RunnerDataLocations.ContainsKey(key))
            {
                Add(p.Name, "Saves", () => RegisteredFolder(key, true));
                Add(p.Name, "Mods", () => RegisteredFolder(key, false));
            }
        }
        Add(ProductInfo.Name, "Launcher data (backups, kept saves, tools)", () => Paths.Root);
        return list;
    }

    private void FoldersOverview_Click(object sender, RoutedEventArgs e)
    {
        var win = NewDialog("Runner folders", 820, 640);
        var body = new StackPanel();
        var intro = new TextBlock { Text = "Where each runner keeps its program and data. Nothing here is changed: Open shows the folder in Explorer.", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 10) };
        intro.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
        body.Children.Add(intro);
        foreach (var group in CollectFolders().GroupBy(f => f.Group))
        {
            var header = new TextBlock { Text = group.Key, FontSize = 15, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 12, 0, 4), Tag = "UserContent" };
            header.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
            body.Children.Add(header);
            foreach (var entry in group)
            {
                var state = FolderState(entry.Path);
                var row = new Grid { Margin = new Thickness(0, 2, 0, 2) };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(190) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var label = new TextBlock { Text = entry.Label, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
                label.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
                var where = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                if (entry.Path.Length > 0)
                    where.Children.Add(new TextBlock { Text = entry.Path, TextWrapping = TextWrapping.Wrap, Tag = "UserContent", ToolTip = entry.Path });
                if (state.Length > 0)
                {
                    var note = new TextBlock { Text = state, FontSize = 11.5 };
                    note.SetResourceReference(TextBlock.ForegroundProperty, entry.Path.Length > 0 ? "DangerBrush" : "MutedBrush");
                    where.Children.Add(note);
                }
                var buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
                var open = new Button { Content = "Open", Style = (Style)FindResource("SecondaryButton"), IsEnabled = state.Length == 0, Margin = new Thickness(0, 0, 6, 0) };
                var copy = new Button { Content = "Copy path", Style = (Style)FindResource("SecondaryButton"), IsEnabled = entry.Path.Length > 0 };
                System.Windows.Automation.AutomationProperties.SetName(open, Localizer.T("Open") + " " + entry.Group + " " + Localizer.T(entry.Label));
                System.Windows.Automation.AutomationProperties.SetName(copy, Localizer.T("Copy path") + " " + entry.Group + " " + Localizer.T(entry.Label));
                var path = entry.Path;
                open.Click += (_, _) => { if (Directory.Exists(path)) OpenFolder(path); };
                copy.Click += (_, _) => { try { Clipboard.SetText(path); } catch (System.Runtime.InteropServices.ExternalException) { } };
                buttons.Children.Add(open); buttons.Children.Add(copy);
                Grid.SetColumn(where, 1); Grid.SetColumn(buttons, 2);
                row.Children.Add(label); row.Children.Add(where); row.Children.Add(buttons);
                body.Children.Add(row);
            }
        }
        var close = new Button { Content = "Close", Style = (Style)FindResource("PrimaryActionButton"), IsCancel = true };
        close.Click += (_, _) => win.Close();
        win.Content = DialogLayout([body], close);
        win.ShowDialog();
    }
}
