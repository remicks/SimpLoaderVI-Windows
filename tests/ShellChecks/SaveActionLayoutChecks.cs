// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml.Linq;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class SaveActionLayoutChecks
{
    public static void Run(Action<bool, string> check)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "src/SimpLoaderVI/MainWindow.xaml"))) dir = dir.Parent;
        if (dir == null) throw new IOException("Production XAML not found.");
        var output = Path.Combine(dir.FullName, "build/save-action-review"); Directory.CreateDirectory(output);
        XNamespace p = "http://schemas.microsoft.com/winfx/2006/xaml/presentation", x = "http://schemas.microsoft.com/winfx/2006/xaml";
        var source = XDocument.Load(Path.Combine(dir.FullName, "src/SimpLoaderVI/MainWindow.xaml")).Root!;
        foreach (var name in new[] { "NvidiaView", "ReVIctoryView" })
        {
            var page = source.Descendants().Single(e => (string?)e.Attribute(x + "Name") == name);
            check(!page.Descendants(p + "Button").Any(b => (string?)b.Attribute("Content") == "Choose icon"),
                name + " must not duplicate the Library sidebar's Choose icon command.");
        }
        var libraryRouting = File.ReadAllText(Path.Combine(dir.FullName, "src/SimpLoaderVI/MainWindow.InstalledLibrary.cs"));
        check(libraryRouting.Contains("(NvidiaNavButton, InstalledRunnerLibrary.DarnerKey)") &&
              libraryRouting.Contains("(ReVIctoryNavButton, InstalledRunnerLibrary.ReVIctoryKey)") &&
              libraryRouting.Contains("button.ContextMenu ??= IconMenu(key,") &&
              libraryRouting.Contains("ChooseRunnerIcon(key, name)"),
            "Both built-in sidebar context menus must still route Choose icon to the stored runner key.");
        // Strip code-behind events only. Production controls/styles/bindings are retained; no real MainWindow starts.
        var eventNames = new HashSet<string>(new[] { typeof(UIElement), typeof(FrameworkElement), typeof(Window), typeof(Button), typeof(Expander), typeof(ScrollViewer), typeof(System.Windows.Controls.Primitives.Selector), typeof(System.Windows.Controls.Primitives.ToggleButton), typeof(System.Windows.Controls.Primitives.TextBoxBase), typeof(System.Windows.Documents.Hyperlink), typeof(System.Windows.Controls.Primitives.Thumb) }.SelectMany(type => type.GetEvents()).Select(e => e.Name));
        foreach (var a in source.DescendantsAndSelf().Attributes().Where(a => eventNames.Contains(a.Name.LocalName)).ToArray()) a.Remove();
        foreach (var a in source.DescendantsAndSelf().Attributes("Source").Where(a => a.Value.StartsWith("/assets/"))) a.Value = "/SimpLoaderVI;component" + a.Value;
        foreach (var e in source.Descendants().Where(e => e.Name.NamespaceName == "clr-namespace:SimpLoaderVI.Controls").ToArray()) e.Name = XName.Get(e.Name.LocalName, "clr-namespace:SimpLoaderVI.Controls;assembly=SimpLoaderVI");
        var cases = new[] {
            (View: "InstalledRunnerView", Buttons: new[] { "FixtureRunnerSave", "FixtureRunnerRevert", "FixtureRunnerStop", "FixtureRunnerLaunch" }),
            (View: "NvidiaView", Buttons: new[] { "NvSaveSettingsButtonRevertButton", "NvSaveSettingsButton", "NvidiaStopButton", "NvidiaFramegenButton" }),
            (View: "ReVIctoryView", Buttons: new[] { "ReviSaveSettingsButtonRevertButton", "ReviSaveSettingsButton", "ReVIctoryStopButton", "ReVIctoryPlayArgsButton", "ReVIctoryPlayButton" }),
            (View: "LaunchView", Buttons: new[] { "SaveLocalLoaderButtonRevertButton", "SaveLocalLoaderButton", "LaunchLocalLoaderButton" }),
            (View: "SettingsView", Buttons: new[] { "SaveAppearanceButtonRevertButton", "SaveAppearanceButton" }),
            (View: "HomeView", Buttons: new[] { "SaveGameProfileButton" }),
            (View: "SaveView", Buttons: Array.Empty<string>()), (View: "ModsView", Buttons: Array.Empty<string>()),
            (View: "HelpView", Buttons: Array.Empty<string>()), (View: "PortStatusView", Buttons: Array.Empty<string>()) };
        FrameworkElement? sample = null;
        foreach (var mode in new[] { "Dark", "Light" })
        foreach (var size in new[] { (Width: 1024, Height: 620), (Width: 1360, Height: 860) })
        foreach (var drawer in new[] { false, true })
        foreach (var scenario in cases)
        {
            ThemeService.Apply(new AppConfig { ThemeMode = mode });
            var grid = new XElement(source.Element(p + "Grid")!);
            foreach (var view in grid.Descendants().Where(e => ((string?)e.Attribute(x + "Name"))?.EndsWith("View") == true)) view.SetAttributeValue("Visibility", (string?)view.Attribute(x + "Name") == scenario.View ? "Visible" : "Collapsed");
            var border = new XElement(p + "Border", new XAttribute(XNamespace.Xmlns + "x", x.NamespaceName), new XAttribute(XNamespace.Xmlns + "controls", "clr-namespace:SimpLoaderVI.Controls;assembly=SimpLoaderVI"), new XAttribute("Background", "{DynamicResource WindowBrush}"), new XElement(p + "Border.Resources", source.Element(p + "Window.Resources")!.Nodes()), grid);
            var root = (FrameworkElement)XamlReader.Parse(border.ToString());
            sample = root;
            if (scenario.View == "InstalledRunnerView")
            {
                var loader = new LocalLoader { Id = "fixture-series-x", Name = "CNF - Series X", FilePath = @"C:\fixture\series-x.cmd" };
                var dedicated = new SimpLoaderVI.Controls.RunnerPage(new RunnerProfile { Id = "local-" + loader.Id, Name = loader.Name, LocalLoader = loader }, RunnerIcons.Choices[1].Glyph);
                ((Grid)root.FindName("InstalledRunnerView")).Children.Add(dedicated);
                root.RegisterName("FixtureRunnerSave", dedicated.SaveButton); root.RegisterName("FixtureRunnerRevert", dedicated.RevertButton);
                root.RegisterName("FixtureRunnerStop", dedicated.StopButton); root.RegisterName("FixtureRunnerLaunch", dedicated.LaunchButton);
            }
            ((ColumnDefinition)root.FindName("ActivityColumn")).Width = new GridLength(drawer ? 380 : 0);
            ((UIElement)root.FindName("ActivityPanel")).Visibility = drawer ? Visibility.Visible : Visibility.Collapsed;
            System.Windows.Documents.TextElement.SetForeground(root, ThemeService.Brush("TextBrush")); root.SetResourceReference(Control.FontFamilyProperty, "UiFontFamily");
            foreach (var name in new[] { "NvSettingsExpander", "ReviSettingsExpander", "RunnerSettingsExpander" }) if (root.FindName(name) is Expander expander) expander.IsExpanded = true;
            var installedNav = (StackPanel)root.FindName("InstalledRunnerNavigation");
            var fixtureEntry = new InstalledRunnerEntry("loader:fixture", "My local runner with a long display name", "star", RunnerIcons.Choices.First(x => x.Id == "star").Glyph);
            var fixtureNav = SimpLoaderVI.MainWindow.CreateInstalledRunnerButton(fixtureEntry, (Style)root.FindResource("NavRadioStyle"));
            installedNav.Children.Add(fixtureNav);
            ((UIElement)root.FindName("LibraryAddNavButton")).Visibility = Visibility.Collapsed;
            if (scenario.View == "LaunchView")
            {
                var choices = new[] { new RunnerProfile { Id = "fixture-source", Name = "VIctory fixture" }, new RunnerProfile { Id = "fixture-local", Name = "Configured Larp script" } };
                ((ListBox)root.FindName("RunnerBox")).ItemsSource = choices;
                ((ListBox)root.FindName("RunnerBox")).SelectedItem = choices[0];
            }
            if (scenario.View == "LaunchView") { ((UIElement)root.FindName("LocalRunnerDetails")).Visibility = Visibility.Visible; ((UIElement)root.FindName("SourceRunnerDetails")).Visibility = Visibility.Collapsed; }
            var navName = scenario.View switch { "NvidiaView" => "NvidiaNavButton", "ReVIctoryView" => "ReVIctoryNavButton", "LaunchView" => "HomeNavButton", "SettingsView" => "SettingsNavButton", "SaveView" => "SaveNavButton", "ModsView" => "ModsNavButton", "HelpView" => "HelpNavButton", "PortStatusView" => "PortStatusNavButton", _ => "HomeNavButton" };
            ((RadioButton)root.FindName(navName)).IsChecked = true;
            if (scenario.View == "InstalledRunnerView") fixtureNav.IsChecked = true;
            ((TabControl)root.FindName("ActivityTabs")).SelectedIndex = scenario.View switch { "NvidiaView" => 1, "ReVIctoryView" => 2, _ => 0 };
            void Layout()
            {
                root.Measure(new Size(size.Width, size.Height)); root.Arrange(new Rect(0, 0, size.Width, size.Height)); root.UpdateLayout();
                // The isolated harness strips SizeChanged; apply the production layout helper explicitly.
                if (scenario.View == "LaunchView") { SimpLoaderVI.MainWindow.ArrangeRunnerLibrary((Grid)root.FindName("RunnerLibraryBody"), (ScrollViewer)root.FindName("RunnerLibraryDetailsScroll")); root.UpdateLayout(); }
            }
            Layout();
            check(fixtureNav.ActualWidth > 30 && fixtureNav.ActualHeight > 20, "Installed runner navigation must render in the production sidebar.");
            check(System.Windows.Automation.AutomationProperties.GetName(fixtureNav) == fixtureEntry.Name, "Truncated runner names must remain available to screen readers.");
            var sidebar = (StackPanel)root.FindName("SidebarNavigation");
            check(root.FindName("LaunchNavButton") == null, "Add runners is a wizard opened from Home, not a sidebar page.");
            check(root.FindName("RunnersNavButton") == null && root.FindName("FavoritesBox") == null, "Sources and Home favorites are gone; runner pages link their repositories.");
            check(sidebar.Children.IndexOf((UIElement)root.FindName("HelpNavButton")) == sidebar.Children.IndexOf((UIElement)root.FindName("PortStatusNavButton")) + 1, "Help must sit directly under Port status.");
            check(sidebar.Children.IndexOf((UIElement)root.FindName("LibraryAddNavButton")) == sidebar.Children.IndexOf(installedNav) + 1, "The empty Library's Add runner entry must sit where the runners appear.");
            check(root.FindName("HomeAddRunnersButton") is Button { Content: "Add runners" }, "Home must offer Add runners.");
            if (scenario.View == "LaunchView") check(((ScrollViewer)root.FindName("RunnerLibraryDetailsScroll")).ActualHeight >= 160, "Add runners editor must retain usable space beside Activity.");
            foreach (var brandName in new[] { "SidebarRepositoryButton", "TitleRepositoryButton" })
            {
                var brand = (Button)root.FindName(brandName);
                check(brand.Focusable && brand.Cursor == System.Windows.Input.Cursors.Hand && !string.IsNullOrWhiteSpace(System.Windows.Automation.AutomationProperties.GetName(brand)), "Repository branding must be keyboard accessible and identifiable.");
                var brandBounds = brand.TransformToAncestor(root).TransformBounds(new Rect(brand.RenderSize));
                check(brandBounds.Width > 20 && brandBounds.Height > 10 && brandBounds.Left >= 0 && brandBounds.Right <= size.Width, "Clickable branding must fit the window.");
            }
            if (scenario.View == "ModsView")
            {
                var mod = ModCatalog.Entries.Single(x => x.Id == (drawer ? "vice-mods" : "mfg-unlocker"));
                ((ComboBox)root.FindName("ModCatalogBox")).ItemsSource = ModCatalog.Entries;
                ((ComboBox)root.FindName("ModCatalogBox")).SelectedItem = mod;
                ((TextBlock)root.FindName("ModCatalogDescription")).Text = mod.Description;
                ((TextBlock)root.FindName("ModCatalogCompatibility")).Text = mod.Compatibility;
                ((TextBlock)root.FindName("ModCatalogRequirements")).Text = mod.Requirements;
                var project = (Button)root.FindName("CatalogProjectButton");
                var downloads = (Button)root.FindName("CatalogDownloadsButton");
                var worldSmith = (FrameworkElement)root.FindName("CatalogWorldSmithPanel");
                var install = (Button)root.FindName("CatalogInstallButton");
                var safety = (TextBlock)root.FindName("ModCatalogSafetyText");
                SimpLoaderVI.MainWindow.ApplyCatalogActions(null, project, downloads, worldSmith, install, safety);
                check(new FrameworkElement[] { project, downloads, worldSmith, install, safety }.All(el => el.Visibility == Visibility.Collapsed),
                    "Empty results hide every result action and the unrelated safety note.");
                SimpLoaderVI.MainWindow.ApplyCatalogActions(mod, project, downloads, worldSmith, install, safety);
                var menyooCheck = (Button)root.FindName("CatalogMenyooCheckButton");
                var menyooStatus = (TextBlock)root.FindName("CatalogMenyooStatus");
                var openMenyoo = (Button)root.FindName("CatalogMenyooFolderButton");
                var folderStatus = (TextBlock)root.FindName("CatalogMenyooFolderStatus");
                var menyoo = ModCatalog.Entries.Single(x => x.Id == "menyoo");
                check(menyooCheck.Focusable, "The Menyoo publisher check is keyboard accessible.");
                SimpLoaderVI.MainWindow.ApplyMenyooAction(menyoo, menyooCheck, menyooStatus, true, "Fixture only", openMenyoo, folderStatus, "Folder only");
                check(menyooCheck.Visibility == Visibility.Visible && !menyooCheck.IsEnabled && menyooStatus.Text == "Fixture only", "Menyoo check disables repeat requests while busy.");
                check(openMenyoo.Focusable && openMenyoo.Visibility == Visibility.Visible && folderStatus.Text == "Folder only", "Menyoo folder action is accessible and clearly separate from release status.");
                SimpLoaderVI.MainWindow.ApplyMenyooAction(mod, menyooCheck, menyooStatus, false, "Fixture only", openMenyoo, folderStatus, "Folder only");
                check(openMenyoo.Visibility == Visibility.Collapsed && folderStatus.Text.Length == 0, "Other mods never show Menyoo folder state.");
                check(menyooCheck.Visibility == Visibility.Collapsed && menyooStatus.Visibility == Visibility.Collapsed && menyooStatus.Text == "", "Another selected mod never displays a returning Menyoo result.");
                check(drawer ? project.Visibility == Visibility.Collapsed && downloads.Visibility == Visibility.Collapsed && safety.Visibility == Visibility.Collapsed
                    : project.Visibility == Visibility.Visible && downloads.Visibility == Visibility.Visible && safety.Visibility == Visibility.Visible,
                    "The production action renderer keeps retired entries inert and warns before active publisher links.");
                Layout();
            }
            if (scenario.View == "PortStatusView")
            {
                var ranked = PortStatusService.Parse("""
                    {"builds":{"blocked":{"status":"testing","repo":"ByBogdy/victory-bogdy","withEvidence":10,"lab":{"score":81}},
                    "moved":{"status":"testing","repo":"git.larpcity.xyz/larpcity/larp","withEvidence":10,"lab":{"score":80}}}}
                    """).Race;
                var list = (ItemsControl)root.FindName("PortRaceList"); list.ItemsSource = ranked; Layout();
                var actions = Descendants(list).OfType<Button>().ToArray();
                var add = actions.Where(button => button.Tag is RaceEntry).ToArray();
                var reports = actions.Where(button => button.Tag is string address && address.StartsWith(PortStatusService.ReportUrlPrefix)).ToArray();
                var repos = actions.Where(button => Equals(button.Content, "Open repository")).ToArray();
                check(add.Length == 2 && !add[0].IsEnabled && add[1].IsEnabled &&
                      reports.Length == 2 && reports.All(button => button.IsEnabled) &&
                      repos.Length == 2 && !repos[0].IsEnabled && repos[1].IsEnabled &&
                      Equals(repos[1].Tag, PortStatusService.LarpCityRepositoryUrl),
                    "Rendered Port Status rows keep reports clickable and enable repository actions only for the reviewed destination.");
            }
            var page = (FrameworkElement)root.FindName(scenario.View);
            var viewBounds = page.TransformToAncestor(root).TransformBounds(new Rect(page.RenderSize));
            if (scenario.View == "SettingsView")
            {
                var preview = (Button)root.FindName("UsePresetButton");
                var undo = (Button)root.FindName("UndoPresetButton");
                check(preview.Content?.ToString() == "Preview preset" && preview.Focusable && undo.Content?.ToString() == "Undo preset" && !undo.IsEnabled,
                    "The actual WPF settings surface has a keyboard-focusable Preview and initially disabled Undo.");
            }
            if (scenario.View == "ModsView")
            {
                var selected = (ModCatalog.Mod)((ComboBox)root.FindName("ModCatalogBox")).SelectedItem;
                var modsSelector = (ComboBox)root.FindName("ModsRunnerBox");
                var modsHeader = (Border)root.FindName("ModsTargetHeader");
                var modsScroll = (ScrollViewer)root.FindName("ModsViewScroller");
                var targets = new[] { (Name: "Darner", Key: "darner"), (Name: "Same long custom runner name " + new string('W', 150), Key: "loader:one"),
                    (Name: "Same long custom runner name " + new string('W', 150), Key: "loader:two") };
                check(SimpLoaderVI.MainWindow.SetRunnerChoices(modsSelector, [], "missing") == null && !modsSelector.IsEnabled &&
                      SimpLoaderVI.MainWindow.PickedRunner(modsSelector) == null, "An empty target list does not silently pick a mods folder.");
                check(SimpLoaderVI.MainWindow.SetRunnerChoices(modsSelector, targets, "removed") == "darner" &&
                      SimpLoaderVI.MainWindow.PickedRunner(modsSelector) == "darner", "The fallback key exactly matches the displayed target.");
                check(SimpLoaderVI.MainWindow.SetRunnerChoices(modsSelector, targets, "loader:two") == "loader:two" && modsSelector.SelectedIndex == 2,
                    "Targets with the same displayed name must retain their distinct runner keys.");
                modsSelector.SelectedIndex = 1;
                check(SimpLoaderVI.MainWindow.PickedRunner(modsSelector) == "loader:one" && modsSelector.Focusable &&
                      modsSelector.IsTabStop && modsSelector.IsEnabled, "The pinned selector remains keyboard reachable and reports the actively selected runner.");
                Layout();
                var scrollStart = modsScroll.VerticalOffset;
                var location = modsHeader.TransformToAncestor(root).TransformBounds(new Rect(modsHeader.RenderSize));
                var selectorBounds = modsSelector.TransformToAncestor(root).TransformBounds(new Rect(modsSelector.RenderSize));
                check(modsSelector.ActualHeight <= 44 && selectorBounds.Width > 30 && selectorBounds.Left >= viewBounds.Left && selectorBounds.Right <= viewBounds.Right + 1 &&
                      location.Bottom <= modsScroll.TranslatePoint(new Point(), root).Y + 1,
                    "The pinned target fits without overlapping the scroll area or open Activity drawer, even with a long runner name.");
                modsScroll.ScrollToEnd(); Layout();
                check(modsScroll.VerticalOffset > scrollStart &&
                      modsHeader.TransformToAncestor(root).TransformBounds(new Rect(modsHeader.RenderSize)) == location &&
                      SimpLoaderVI.MainWindow.PickedRunner(modsSelector) == "loader:one",
                    "Scrolling the Mods body must not move the active runner selector or change its key.");
                modsScroll.ScrollToTop(); Layout();
                var search = (TextBox)root.FindName("ModCatalogSearchBox");
                var filter = (ComboBox)root.FindName("ModCatalogFilterBox");
                var reset = (Button)root.FindName("ModCatalogResetButton");
                check(search.Focusable && search.Visibility == Visibility.Visible && search.ActualWidth > 30 && filter.Items.Count == 4, "The actual WPF Mods screen has a keyboard-accessible search and four filters.");
                check(reset.Focusable && !reset.IsEnabled, "Reset is keyboard reachable and disabled until there is a filter to clear.");
                var zip = (Button)root.FindName("ModsAddZipButton");
                var manualWarning = (TextBlock)root.FindName("ModImportSafetyText");
                var catalogWarning = (TextBlock)root.FindName("ModCatalogSafetyText");
                check(zip.Focusable && manualWarning.Text.Contains("harmful code") && catalogWarning.Text.Contains("checksum"),
                    "The actual WPF Mods screen exposes ZIP import and distinct import and publisher safety warnings.");
                var restore = (Button)root.FindName("CatalogRestoreButton");
                var modsFolder = (Border)root.FindName("ModsCard");
                check(modsFolder.IsAncestorOf(restore), "Folder backup restore is not a retired or empty catalog action.");
                foreach (var culture in new[] { Localizer.Portuguese, Localizer.Russian })
                {
                    Localizer.SetLanguage(culture);
                    foreach (var item in filter.Items.Cast<ComboBoxItem>())
                    {
                        var original = (string)item.Content;
                        item.Content = Localizer.T(original);
                    }
                    zip.Content = Localizer.T("Add ZIP...");
                    reset.Content = Localizer.T("Reset");
                    Layout();
                    foreach (var control in new Control[] { search, filter, reset, zip, restore })
                    {
                        var bounds = control.TransformToAncestor(root).TransformBounds(new Rect(control.RenderSize));
                        check(control.ActualWidth > 20 && bounds.Left >= viewBounds.Left && bounds.Right <= viewBounds.Right + 1,
                            "Localized Mods controls must stay within the page beside Activity.");
                    }
                    Localizer.SetLanguage(Localizer.English);
                    for (var i = 0; i < 4; i++) ((ComboBoxItem)filter.Items[i]).Content = new[] { "All mods", "In-app install", "Publisher instructions", "Retired" }[i];
                    zip.Content = "Add ZIP...";
                    reset.Content = "Reset";
                    Layout();
                }
                var project = (Button)root.FindName("CatalogProjectButton");
                var downloads = (Button)root.FindName("CatalogDownloadsButton");
                check(project.Focusable && downloads.Focusable && (selected.Id != "vice-mods" || selected.Project.Length == 0 && selected.Downloads.Length == 0),
                    "The actual WPF catalog has link controls and the retired listing exposes no link targets.");
            }
            if (scenario.View is "HomeView" or "NvidiaView" or "ReVIctoryView")
            {
                var name = scenario.View == "HomeView" ? "QuickPlayLaunchDetailsText" :
                    scenario.View == "NvidiaView" ? "DarnerLaunchDetailsText" : "ReviLaunchDetailsText";
                var optional = (TextBlock)root.FindName(name);
                check(optional.Visibility == Visibility.Collapsed && optional.TextWrapping == TextWrapping.Wrap,
                    "Launch details are optional and designed to wrap in the production runner page.");
            }
            if (scenario.View == "HomeView")
            {
                var main = (FrameworkElement)root.FindName("HomeMainColumn");
                var notes = (FrameworkElement)root.FindName("ReleaseNotesColumn");
                check(viewBounds.Width >= 720 || (Grid.GetRow(notes) == 1 && main.ActualWidth >= viewBounds.Width - 25), "Narrow Home must stack release notes below full-width Quick Play.");
            }
            if (scenario.View == "ModsView")
                foreach (var name in new[] { "ModCatalogDescription", "ModCatalogCompatibility", "ModCatalogRequirements" })
                {
                    var field = (TextBlock)root.FindName(name);
                    var bounds = field.TransformToAncestor(root).TransformBounds(new Rect(field.RenderSize));
                    check(field.TextWrapping == TextWrapping.Wrap && bounds.Width > 20 && bounds.Right <= viewBounds.Right + 1, "External mod guidance must wrap within the page beside Activity: " + name);
                }
            void Render(string suffix)
            {
                var density = size.Width == 1024 ? 1.5 : 1;
                var bitmap = new RenderTargetBitmap((int)(size.Width * density), (int)(size.Height * density), 96 * density, 96 * density, PixelFormats.Pbgra32); bitmap.Render(root);
                var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
                using var file = File.Create(Path.Combine(output, $"{scenario.View}-{mode}-{size.Width}{(drawer ? "-activity" : "")}{suffix}.png")); encoder.Save(file);
            }
            if (scenario.View == "LaunchView")
            {
                var list = (ListBox)root.FindName("RunnerBox");
                var compact = (ComboBox)root.FindName("RunnerCompactBox");
                check(ReferenceEquals(compact.SelectedItem, list.SelectedItem), "Compact and full runner selectors must agree.");
                compact.SelectedItem = list.Items[1]; Layout();
                check(ReferenceEquals(compact.SelectedItem, list.SelectedItem), "Selecting a compact runner must update the existing selection binding.");
                var direct = (CheckBox)root.FindName("LocalLarpBox");
                var fields = (FrameworkElement)root.FindName("LocalLarpDirectFields");
                var hint = (FrameworkElement)root.FindName("LocalScriptHint");
                direct.IsChecked = true;
                SimpLoaderVI.MainWindow.ApplyLocalRuntimeMode(@"C:\fixture\start.cmd", direct, fields, hint);
                check(direct.IsChecked == false && !direct.IsEnabled && fields.Visibility == Visibility.Collapsed && hint.Visibility == Visibility.Visible, "Configured scripts must hide duplicate game/data fields and disable direct mode.");
                direct.IsChecked = true;
                SimpLoaderVI.MainWindow.ApplyLocalRuntimeMode(@"C:\fixture\larp.exe", direct, fields, hint);
                check(direct.IsEnabled && fields.Visibility == Visibility.Visible && hint.Visibility == Visibility.Collapsed, "Direct program launch must reveal its own explicit configuration fields.");
                ((Expander)root.FindName("LocalLarpExpander")).IsExpanded = true;
                Layout(); Render("-direct-larp");
                direct.IsChecked = false;
                SimpLoaderVI.MainWindow.ApplyLocalRuntimeMode(@"C:\fixture\start.cmd", direct, fields, hint);
                Layout();
            }
            Render("-top");
            var before = new Dictionary<string, Rect>();
            foreach (var name in scenario.Buttons)
            {
                var button = (Button)root.FindName(name);
                check(Math.Abs(button.ActualHeight - 44) < 1, name + " action height must stay consistent.");
                var node = (DependencyObject)button; var scrollingAncestor = false;
                while ((node = VisualTreeHelper.GetParent(node)) != null) if (node is ScrollViewer) scrollingAncestor = true;
                check(!scrollingAncestor, name + " must not scroll with its editor.");
                var bounds = button.TransformToAncestor(root).TransformBounds(new Rect(button.RenderSize)); before[name] = bounds;
                check(bounds.Width > 20 && bounds.Height > 20 && bounds.Left >= 0 && bounds.Top >= 0 && bounds.Right <= viewBounds.Right + 1 && bounds.Bottom <= size.Height + 1, name + " must fit the visible viewport at " + size);
            }
            if (scenario.View == "NvidiaView" || scenario.View == "SaveView")
            {
                foreach (var name in scenario.View switch { "NvidiaView" => new[] { "UpscaleBox" }, _ => new[] { "SaveDefaultBox", "SaveCopyTargetBox", "SaveDefaultLoadButton", "SaveCopyButton" } })
                {
                    var field = (FrameworkElement)root.FindName(name);
                    var bounds = field.TransformToAncestor(root).TransformBounds(new Rect(field.RenderSize));
                    check(bounds.Width > 20 && bounds.Left >= viewBounds.Left && bounds.Right <= viewBounds.Right + 1, name + " must fit beside Activity at " + size);
                }
            }
            foreach (var scroll in Descendants(root).OfType<ScrollViewer>()) scroll.ScrollToEnd(); Layout();
            foreach (var name in scenario.Buttons)
            {
                var button = (Button)root.FindName(name); var bounds = button.TransformToAncestor(root).TransformBounds(new Rect(button.RenderSize));
                check(Math.Abs(bounds.Top - before[name].Top) < 1 && Math.Abs(bounds.Left - before[name].Left) < 1, name + " moved after scrolling to the end.");
            }
            if (scenario.View == "NvidiaView")
            {
                var body = (UIElement)root.FindName("NvSettingsBody"); body.IsEnabled = false; Layout();
                check(!((Button)root.FindName("NvSaveSettingsButton")).IsEnabled, "Pinned Darner save must retain the settings lock."); body.IsEnabled = true;
            }
            Render("");
        }
        var save = new Button { Content = "Save settings", Style = (Style)sample!.FindResource("PrimaryActionButton") }; var cancel = new Button { Content = "Cancel", Style = (Style)sample.FindResource("SecondaryButton") };
        var layout = (FrameworkElement)typeof(SimpLoaderVI.MainWindow).GetMethod("DialogLayout", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [new UIElement[] { new Border { Height = 1800 } }, new[] { save, cancel }])!;
        layout.Measure(new Size(420, 260)); layout.Arrange(new Rect(0, 0, 420, 260)); layout.UpdateLayout();
        var rect = save.TransformToAncestor(layout).TransformBounds(new Rect(save.RenderSize));
        check(rect.Top >= 0 && rect.Bottom <= 260 && rect.Height > 20, "Dialog Save must remain visible with an oversized body.");
        var modActions = new[] { "Save current set", "Save clean set", "Preview and apply", "Undo last change", "Remove set", "Close" }
            .Select(label => new Button { Content = label, Style = (Style)sample.FindResource("FooterButton") }).ToArray();
        var modLayout = (FrameworkElement)typeof(SimpLoaderVI.MainWindow).GetMethod("DialogLayout", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [new UIElement[] { new Border { Height = 1800 } }, modActions])!;
        modLayout.Measure(new Size(420, 320)); modLayout.Arrange(new Rect(0, 0, 420, 320)); modLayout.UpdateLayout();
        foreach (var action in modActions)
        {
            var bounds = action.TransformToAncestor(modLayout).TransformBounds(new Rect(action.RenderSize));
            check(bounds.Left >= 0 && bounds.Right <= 420 && bounds.Top >= 0 && bounds.Bottom <= 320 && bounds.Height >= 44, "Six-action mod dialog must retain visible footer actions at minimum size.");
        }
        // Add runners: the card list fills the dialog and scrolls, so the last choice is never cut off.
        var card = typeof(SimpLoaderVI.MainWindow).GetMethod("Card", BindingFlags.Static | BindingFlags.NonPublic)!;
        var cards = new ListBox { Style = (Style)sample.FindResource("RunnerListStyle"), ItemContainerStyle = (Style)sample.FindResource("RunnerCardStyle"), HorizontalContentAlignment = HorizontalAlignment.Stretch };
        ScrollViewer.SetHorizontalScrollBarVisibility(cards, ScrollBarVisibility.Disabled);
        foreach (var n in Enumerable.Range(1, 6))
            cards.Items.Add(card.Invoke(null, ["\uE7FC", $"Choice {n}", "A longer description of this choice that wraps onto a second line in a narrow dialog.", n, n > 2, false]));
        var next = new Button { Content = "Next", Style = (Style)sample.FindResource("FooterPrimaryButton"), IsEnabled = false };
        var wizard = (FrameworkElement)typeof(SimpLoaderVI.MainWindow).GetMethod("DialogLayout", BindingFlags.Static | BindingFlags.NonPublic)!
            .Invoke(null, [new UIElement[] { new TextBlock { Text = "What would you like to add?", FontSize = 18 }, cards }, new[] { next, new Button { Content = "Cancel", Style = (Style)sample.FindResource("FooterButton") } }])!;
        var frame = new Border { Child = wizard, Width = 690, Height = 560 }; frame.SetResourceReference(Border.BackgroundProperty, "WindowBrush"); frame.SetResourceReference(TextElement.ForegroundProperty, "TextBrush");
        frame.Measure(new Size(690, 560)); frame.Arrange(new Rect(0, 0, 690, 560)); frame.UpdateLayout();
        var cardScroll = Descendants(cards).OfType<ScrollViewer>().FirstOrDefault();
        check(cardScroll != null && cardScroll.ScrollableHeight > 0, "Add runners card list must scroll when its choices don't fit.");
        var listBounds = cards.TransformToAncestor(frame).TransformBounds(new Rect(cards.RenderSize));
        var nextBounds = next.TransformToAncestor(frame).TransformBounds(new Rect(next.RenderSize));
        check(listBounds.Bottom <= nextBounds.Top && listBounds.Height > 300, "Add runners card list must fill the dialog above its buttons.");
        check(next.Effect == null, "A disabled main button must drop its glow.");
        var wizardImage = new RenderTargetBitmap(690, 560, 96, 96, PixelFormats.Pbgra32); wizardImage.Render(frame);
        var wizardPng = new PngBitmapEncoder(); wizardPng.Frames.Add(BitmapFrame.Create(wizardImage));
        using (var file = File.Create(Path.Combine(output, "AddRunnersWizard.png"))) wizardPng.Save(file);
        ThemeService.Apply(new AppConfig());
    }
    private static IEnumerable<DependencyObject> Descendants(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++) { var child = VisualTreeHelper.GetChild(parent, i); yield return child; foreach (var nested in Descendants(child)) yield return nested; }
    }
}
