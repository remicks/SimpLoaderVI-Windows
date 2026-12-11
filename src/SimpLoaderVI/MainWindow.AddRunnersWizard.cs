// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

/// <summary>
/// Add runners: one guided dialog for every way a runner enters the Library. Step 1 chooses what to add, step 2 asks
/// only what that kind needs; finishing adds it to the Library and opens its page. Nothing is downloaded, built or run
/// unless "Install it now" is ticked, which uses the same install as the runner's own page.
/// </summary>
public partial class MainWindow
{
    private sealed record WizardChoice(string Kind, string Glyph, string Title, string Detail, bool Enabled);

    private void AddRunners_Click(object sender, RoutedEventArgs e) => OpenAddRunnersWizard();

    /// <summary>Built-in runners that are built from source and not in the Library yet.</summary>
    private List<RunnerProfile> WizardSourceRunners() =>
        _profiles.Where(p => p.Id != "nvidia" && !p.IsCustom && !p.IsLocalLoader && !InLibrary(RunnerRegistry.Key(p))).ToList();

    private void OpenAddRunnersWizard()
    {
        if (RefuseWhileStorageWorkActive("Adding a runner")) return;
        var win = NewDialog(Localizer.T("Add runners"), 720, 640);
        win.MinWidth = 460; win.MinHeight = 420;
        void Show(IEnumerable<UIElement> body, params Button[] buttons)
        {
            win.Content = DialogLayout(body, buttons);
            if (win.IsLoaded) Localizer.Apply(win);   // later steps are built after the window was translated
        }
        Button Footer(string text, bool primary = false) => new() { Content = text, Style = (Style)FindResource(primary ? "FooterPrimaryButton" : "FooterButton") };
        Button Cancel() { var b = Footer("Cancel"); b.IsCancel = true; b.Click += (_, _) => win.Close(); return b; }

        void ChooseKind()
        {
            var remaining = WizardSourceRunners();
            string Added(string key, string detail) => InLibrary(key) ? Localizer.T("Already in your Library.") : detail;
            var choices = new List<WizardChoice>
            {
                new("darner", "", "Darner", Added(InstalledRunnerLibrary.DarnerKey, "A prebuilt runner: downloads darner.exe. Its page has the game settings, runner setups and Restore previous build."), !InLibrary(InstalledRunnerLibrary.DarnerKey)),
                new("revictory", "", "ReVIctory", Added(InstalledRunnerLibrary.ReVIctoryKey, "A prebuilt runner: downloads ReVIctory's victory.exe. Its page has the launcher and overlay settings."), !InLibrary(InstalledRunnerLibrary.ReVIctoryKey)),
                new("source", "", "A runner built from source", remaining.Count == 0 ? Localizer.T("Every built-in source runner is already in your Library.")
                    : Localizer.T("Built on this PC from its repository: ") + string.Join(", ", remaining.Select(p => p.Name)) + ".", remaining.Count > 0),
                new("repository", "", "A repository", "A runner or CNF / Larp runtime from GitHub, git.larpcity.xyz or git.gtahub.st. Its type is detected for you.", true),
                new("local", "", "A runner already on this PC", "A .exe, .cmd or .bat you already have, such as a configured Larp series-x.cmd. Nothing is copied or installed.", true),
            };
            var list = CardList();
            foreach (var choice in choices) list.Items.Add(Card(choice.Glyph, choice.Title, choice.Detail, choice, choice.Enabled));
            var next = Footer("Next", true); next.IsEnabled = false;
            list.SelectionChanged += (_, _) => next.IsEnabled = list.SelectedItem is ListBoxItem { Tag: WizardChoice { Enabled: true } };
            list.MouseDoubleClick += (_, _) => { if (next.IsEnabled) Go(); };
            next.Click += (_, _) => Go();
            void Go()
            {
                if (list.SelectedItem is not ListBoxItem { Tag: WizardChoice choice }) return;
                switch (choice.Kind)
                {
                    case "darner": Prebuilt(InstalledRunnerLibrary.DarnerKey, "Darner", "Downloads darner.exe. The first install asks which folder to keep it in, and Install asks before it replaces anything."); break;
                    case "revictory": Prebuilt(InstalledRunnerLibrary.ReVIctoryKey, "ReVIctory", "Downloads ReVIctory's victory.exe. Install asks before it replaces anything."); break;
                    case "source": SourceRunner(); break;
                    case "repository": win.Close(); AddRepositoryToLibrary(); break;
                    case "local": LocalRunner(); break;
                }
            }
            Show([Heading("What would you like to add?"), Muted("Runners you add appear in the Library in the sidebar, each with its own page. You can remove them again from that page."), list], next, Cancel());
        }

        void Prebuilt(string key, string name, string detail)
        {
            var install = Check("Install it now", true);
            var back = Footer("Back"); back.Click += (_, _) => ChooseKind();
            var add = Footer("Add to Library", true);
            add.Click += (_, _) =>
            {
                if (!AddToLibrary(key)) return;
                var now = install.IsChecked == true;
                win.Close();
                OpenLibraryEntry(key);
                if (!now) return;
                if (key == InstalledRunnerLibrary.DarnerKey) NvidiaInstallLast_Click(this, new RoutedEventArgs());
                else ReVIctoryInstallLast_Click(this, new RoutedEventArgs());
            };
            Show([Heading(name), Muted(detail), install, Muted("Without it, the runner is added and its page shows Install when you are ready.")], back, add, Cancel());
        }

        void SourceRunner()
        {
            var list = CardList();
            foreach (var profile in WizardSourceRunners())
                list.Items.Add(Card(RunnerIcons.Resolve(_config, RunnerRegistry.Key(profile)).Glyph, profile.Name, profile.Notes ?? "", profile, true, userContent: true));
            var install = Check("Install it now (downloads the source and builds it)", false);
            var back = Footer("Back"); back.Click += (_, _) => ChooseKind();
            var add = Footer("Add to Library", true); add.IsEnabled = false;
            list.SelectionChanged += (_, _) => add.IsEnabled = list.SelectedItem != null;
            add.Click += (_, _) =>
            {
                if (list.SelectedItem is not ListBoxItem { Tag: RunnerProfile profile }) return;
                var key = RunnerRegistry.Key(profile);
                if (!AddToLibrary(key)) return;
                var now = install.IsChecked == true;
                win.Close();
                OpenLibraryEntry(key);
                if (now && ActiveRunnerPage is { } page && page.Key == key) RunnerPageAction(page, "install");
            };
            Show([Heading("A runner built from source"), Muted("These runners are built on this PC with Git, Visual Studio Build Tools and Rust. Install checks those first and asks before installing anything."), list, install], back, add, Cancel());
        }

        void LocalRunner()
        {
            var name = new TextBox { MaxLength = 80, Style = (Style)FindResource("ModernTextBox"), Tag = "UserContent" };
            var file = new TextBox { IsReadOnly = true, Style = (Style)FindResource("ModernTextBox"), Tag = "UserContent" };
            AutomationProperties.SetName(name, "Runner name"); AutomationProperties.SetName(file, "Loader file");
            var console = Check("Show console window (for console programs and scripts)", true);
            var error = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0) }; error.SetResourceReference(TextBlock.ForegroundProperty, "DangerBrush");
            var browse = new Button { Content = "Browse...", Style = (Style)FindResource("SecondaryButton"), Margin = new Thickness(10, 0, 0, 0) };
            browse.Click += (_, _) =>
            {
                var dialog = new OpenFileDialog
                {
                    Title = Localizer.T("Choose a local loader"), CheckFileExists = true, Multiselect = false,
                    Filter = "Supported loaders (*.bat;*.cmd;*.exe)|*.bat;*.cmd;*.exe|Batch files (*.bat;*.cmd)|*.bat;*.cmd|Programs (*.exe)|*.exe"
                };
                if (dialog.ShowDialog(win) != true) return;
                file.Text = dialog.FileName;
                if (name.Text.Trim().Length == 0) name.Text = SuggestedLocalName(dialog.FileName);
            };
            var row = new DockPanel(); DockPanel.SetDock(browse, Dock.Right); row.Children.Add(browse); row.Children.Add(file);
            var back = Footer("Back"); back.Click += (_, _) => ChooseKind();
            var add = Footer("Add to Library", true);
            add.Click += async (_, _) =>
            {
                error.Text = "";
                if (file.Text.Length == 0) { error.Text = Localizer.T("Choose the runner's file first."); return; }
                if (name.Text.Trim().Length == 0) { error.Text = Localizer.T("Give the runner a name."); return; }
                var loader = new LocalLoader { Name = name.Text.Trim(), FilePath = file.Text, ShowConsole = console.IsChecked == true };
                add.IsEnabled = back.IsEnabled = false;
                try { await SaveLocalDefinitionAsync(loader); }
                catch (Exception ex) when (ex is IOException or InvalidOperationException or InvalidDataException or UnauthorizedAccessException or ArgumentException)
                { error.Text = ex.Message; return; }
                finally { add.IsEnabled = back.IsEnabled = true; }
                win.Close();
                OpenLibraryEntry(RunnerRegistry.LoaderKey(loader.Id));
            };
            Show([Heading("A runner already on this PC"), Muted("Choose the program or launch script. A configured .cmd or .bat (for example Larp's series-x.cmd) already knows the game's location. Arguments and the advanced Larp options are on the runner's page afterwards."),
                Label("Loader file"), row, Label("Name"), name, console, error], back, add, Cancel());
        }

        ChooseKind();
        win.ShowDialog();
    }

    /// <summary>Opens Add repository, then the new runner's page. Port Status passes the project's name and address.</summary>
    private void AddRepositoryToLibrary(string? name = null, string? url = null)
    {
        if (RefuseWhileStorageWorkActive("Adding a repository")) return;
        var before = _config.CustomRunnerProfiles.ToHashSet();
        if (!EditRepository(null, name, url)) return;
        if (_config.CustomRunnerProfiles.FirstOrDefault(p => !before.Contains(p)) is { } added) OpenLibraryEntry(RunnerRegistry.Key(added));
    }

    /// <summary>A name for a picked file: its folder's name for generic launch scripts (series-x.cmd), else the file's.</summary>
    public static string SuggestedLocalName(string path)
    {
        var stem = Path.GetFileNameWithoutExtension(path);
        var folder = Path.GetFileName(Path.GetDirectoryName(path) ?? "");
        var generic = stem.StartsWith("series-", StringComparison.OrdinalIgnoreCase) || stem is "launcher" or "launch" or "start" or "run" or "play";
        var result = generic && folder.Length > 0 ? folder + " (" + stem + ")" : stem;
        return result.Length > 80 ? result[..80] : result;
    }

    private ListBox CardList()
    {
        var list = new ListBox { Style = (Style)FindResource("RunnerListStyle"), ItemContainerStyle = (Style)FindResource("RunnerCardStyle"), Margin = new Thickness(0, 6, 0, 8),
            MaxHeight = 380, HorizontalContentAlignment = HorizontalAlignment.Stretch };
        ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Disabled);
        return list;
    }

    private static ListBoxItem Card(string glyph, string title, string detail, object tag, bool enabled, bool userContent = false)
    {
        var icon = new TextBlock { Text = glyph, FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"), FontSize = 18, Margin = new Thickness(0, 2, 12, 0) };
        icon.SetResourceReference(TextBlock.ForegroundProperty, "AccentTextBrush");
        var heading = new TextBlock { Text = title, FontSize = 14, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap };
        heading.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
        var body = new TextBlock { Text = detail, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) };
        body.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
        if (userContent) heading.Tag = body.Tag = "UserContent";
        var text = new StackPanel(); text.Children.Add(heading); text.Children.Add(body);
        var row = new DockPanel { Margin = new Thickness(4) }; DockPanel.SetDock(icon, Dock.Left); row.Children.Add(icon); row.Children.Add(text);
        var item = new ListBoxItem { Content = row, Tag = tag, IsEnabled = enabled, Opacity = enabled ? 1 : 0.55 };
        AutomationProperties.SetName(item, title);
        return item;
    }

    private static TextBlock Heading(string text)
    {
        var block = new TextBlock { Text = text, FontSize = 18, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 6) };
        block.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
        return block;
    }

    private static TextBlock Muted(string text)
    {
        var block = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) };
        block.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
        return block;
    }

    private static TextBlock Label(string text)
    {
        var block = new TextBlock { Text = text, Margin = new Thickness(0, 8, 0, 4) };
        block.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
        return block;
    }

    private static CheckBox Check(string text, bool on)
    {
        var box = new CheckBox { Content = text, IsChecked = on, Margin = new Thickness(0, 8, 0, 4) };
        box.SetResourceReference(Control.ForegroundProperty, "TextBrush");
        return box;
    }
}
