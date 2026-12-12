// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

/// <summary>
/// Safety around runner installs and updates: the notice before a runner's first install (whose code it is and that
/// nobody here reviews it), the optional checked save backup before an update, and Report a problem, which opens a
/// GitHub issue form with the log after personal details are hidden (nothing is sent until the user submits it there).
/// </summary>
public partial class MainWindow
{
    public const string TrustDarner = "darner";
    public const string TrustWorldSmith = "worldsmith";
    public const string TrustReVIctory = "revictory";

    /// <summary>
    /// Before the first install of <paramref name="name"/>: says where its code comes from and asks whether the user
    /// trusts it. Asked once per runner and source address.
    /// </summary>
    private bool ConfirmTrust(string id, string name, string source)
    {
        var identity = id + "|" + RunnerService.NormalizeGitUrl(source);
        if (_config.TrustedSources.Contains(identity, StringComparer.OrdinalIgnoreCase)) return true;
        var answer = LocBox.Show(this,
            string.Format(Localizer.T("{0} is made by other people, not by SimpLoaderVI. It is downloaded from:\n{1}\n\nNobody here checks its code. Install it only if you trust where it comes from.\n\nInstall {0}?"), name, source),
            Localizer.T("Before the first install"), MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return false;
        _config.TrustedSources.Add(identity);
        SaveShellState();
        return true;
    }

    /// <summary>Where "Delete everything" keeps the copy of a runner's saves: %LOCALAPPDATA%\SimpLoaderVI\deleted-saves.</summary>
    private static string DeletedSavesFolder => Path.Combine(Paths.Root, "deleted-saves");

    /// <summary>
    /// "Delete everything": asks whether to copy the runner's saves out of <paramref name="home"/> first. True: copy, then
    /// delete. False: delete without a copy (also when there are no saves). Null: delete nothing.
    /// </summary>
    private bool? AskKeepSavesBeforeDelete(string runner, string home)
    {
        try { if (SaveBackups.SavesInHome(home).Count == 0) return false; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* unreadable: ask, and the copy reports the problem */ }
        var answer = LocBox.Show(this, string.Format(Localizer.T("Keep a copy of the {0} saves first?\n\nYes: copy them to {1}, then delete.\nNo: I don't need a backup, delete without a copy.\nCancel: delete nothing."),
            runner, DeletedSavesFolder), runner, MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
        return answer switch { MessageBoxResult.Yes => true, MessageBoxResult.No => false, _ => null };
    }

    /// <summary>
    /// Settings > Back up saves before runner updates: copies every save title of <paramref name="label"/> (Darner,
    /// VIctory or ReVIctory) and checks the copy file by file. False (and the update must stop) when that fails.
    /// </summary>
    private bool _backupBusy;
    private async Task<bool> BackupSavesBeforeUpdateAsync(string label, string runnerName, Action<string> log)
    {
        if (!_config.BackupSavesBeforeUpdate) return true;
        if (_backupBusy) return false;
        // Held before the first await: launch, import, deletion and exit all see the reservation.
        _backupBusy = true;
        try
        {
            var made = await Task.Run(() =>
            {
                var count = 0;
                foreach (var title in SaveBackups.FindTitles(AutoSaveDataFolder(label), strict: true))
                {
                    if (SaveBackups.Create(title.SavesPath, DateTime.Now) == null) continue;
                    SaveBackups.Prune(title.SavesPath);
                    count++;
                }
                return count;
            });
            log(made == 0
                ? Localizer.T("[ok] Save backup: there are no saves to back up yet.")
                : string.Format(Localizer.T("[ok] Saves backed up and checked before the update ({0} title(s)). Restore them from the Saves page."), made));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException)
        {
            log("[!!] " + Localizer.T("The saves could not be backed up, so the update was stopped:") + " " + ex.Message);
            LocBox.Show(this, string.Format(Localizer.T("The saves could not be backed up, so {0} was not updated.\n\n{1}"), runnerName, ex.Message),
                ProductInfo.Name, MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
        finally { _backupBusy = false; }
    }

    private void BackupSavesBeforeUpdate_Changed(object sender, RoutedEventArgs e)
    {
        if (_loadingWindowSettings) return;
        _config.BackupSavesBeforeUpdate = BackupSavesBeforeUpdateCheck.IsChecked == true;
        SaveShellState();
    }


    // ---- Report a problem ----

    private const int MaxReportLines = 120;

    /// <summary>The visible Activity tab's text (last lines), or "" when it is empty.</summary>
    private string CurrentActivityText(out string tabName)
    {
        var box = ActivityTabs.SelectedIndex switch { 1 => NvidiaLogBox, 2 => ReVIctoryLogBox, _ => (RichTextBox)LogBox };
        tabName = (ActivityTabs.SelectedItem as TabItem)?.Header as string ?? "Runners";
        var text = new TextRange(box.Document.ContentStart, box.Document.ContentEnd).Text;
        var lines = text.Replace("\r\n", "\n").Split('\n').Where(l => l.Trim().Length > 0).ToList();
        return string.Join("\n", lines.Skip(Math.Max(0, lines.Count - MaxReportLines)));
    }

    /// <summary>The issue text: what the user writes, support info and the log, with personal details hidden.</summary>
    public static string ProblemReportBody(string supportInfo, string tabName, string log, int maxEscapedLength = 6500)
    {
        string Build(string logPart) => Redact.Text(
            "**What happened**\n\n(Describe what you did and what went wrong.)\n\n" +
            "**Support info**\n\n```\n" + supportInfo.Trim() + "\n```\n\n" +
            "**Activity log (" + tabName + ")**\n\n```\n" + (logPart.Length == 0 ? "(empty)" : logPart) + "\n```\n");
        var lines = log.Split('\n').ToList();
        var body = Build(log);
        // GitHub's form takes the text in the address: drop the oldest log lines until it fits.
        while (Uri.EscapeDataString(body).Length > maxEscapedLength && lines.Count > 0)
        {
            lines.RemoveAt(0);
            body = Build("…\n" + string.Join("\n", lines));
        }
        return body;
    }

    public static string ProblemReportUrl(string title, string body) =>
        $"https://github.com/{ProductInfo.UpdateRepository ?? "remicks/SimpLoaderVI-Windows"}/issues/new?title={Uri.EscapeDataString(title)}&body={Uri.EscapeDataString(body)}";

    private void ReportProblem_Click(object sender, RoutedEventArgs e)
    {
        ClearProblemReportHighlight();
        string support;
        try { support = SupportInfo(); }
        catch (Exception ex) { support = ProductInfo.Name + " " + LauncherUpdateService.CurrentVersionString + " (" + ex.Message + ")"; }
        var log = CurrentActivityText(out var tabName);
        var title = Redact.Text($"[{ProductInfo.Name} {LauncherUpdateService.CurrentVersionString}] Problem with {tabName}");
        var body = ProblemReportBody(support, tabName, "");
        body = body[..body.IndexOf("**Activity log", StringComparison.Ordinal)].TrimEnd();

        var preview = new TextBox
        {
            Text = body, IsReadOnly = false, AcceptsReturn = true, MaxLength = 32000, Tag = "UserContent", TextWrapping = TextWrapping.Wrap, FontFamily = new System.Windows.Media.FontFamily("Consolas"),
            FontSize = 11.5, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Height = 300, Padding = new Thickness(8),
            Background = ThemeService.Brush("SurfaceBrush"), Foreground = ThemeService.Brush("TextBrush"), BorderBrush = ThemeService.Brush("BorderBrush")
        };
        preview.SetResourceReference(TextBox.BackgroundProperty, "SurfaceBrush");
        preview.SetResourceReference(TextBox.ForegroundProperty, "TextBrush");
        preview.SetResourceReference(TextBox.BorderBrushProperty, "BorderBrush");
        var open = new Button { Content = "Open GitHub issue", Style = (Style)FindResource("PrimaryActionButton"), Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 10, 0), IsDefault = true };
        var copy = new Button { Content = "Copy", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 10, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog("Report a problem", 680, 560);
        open.Click += (_, _) =>
        {
            var shared = Redact.Text(preview.Text);
            if (Uri.EscapeDataString(shared).Length > 6500)
            { LocBox.Show(win, "This report is too long for a browser address. Use Copy, or shorten the preview.", "Report a problem", MessageBoxButton.OK, MessageBoxImage.Information); return; }
            try { Process.Start(new ProcessStartInfo(ProblemReportUrl(title, shared)) { UseShellExecute = true }); win.Close(); }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
            {
                LocBox.Show(win, Localizer.T("The browser could not be opened. Use Copy and paste the text into a new issue.") + "\n\n" + ex.Message,
                    "Report a problem", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        };
        copy.Click += (_, _) =>
        {
            CopyWithFeedback(copy, preview.Text);
        };
        var include = new Button { Content = "Add recent Activity output", Style = (Style)FindResource("SecondaryButton"), Margin = new Thickness(0, 0, 0, 8) };
        include.Click += (_, _) =>
        {
            var lines = Redact.Text(log).Split('\n').ToList();
            while (lines.Count > 0 && Uri.EscapeDataString(string.Join("\n", lines)).Length > 3000) lines.RemoveAt(0);
            preview.AppendText("\n\n**Recent Activity output**\n\n```\n" + string.Join("\n", lines) + "\n```\n");
            include.IsEnabled = false;
        };
        win.Content = DialogLayout(new UIElement[]
        {
            Txt(Localizer.T("This opens a new issue on GitHub with the text below. Folders, user and computer names, MAC addresses and Steam IDs are hidden. Opening GitHub sends this preview to GitHub. Review it for private details before continuing; you choose whether to submit the issue."), 13, "#CBD5E1"),
            Txt("Edit the preview before sharing. Recent Activity output is excluded unless you add it."),
            include, preview
        }, open, copy, cancel);
        win.ShowDialog();
    }
}
