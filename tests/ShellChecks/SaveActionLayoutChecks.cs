// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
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
        // Strip code-behind events only. Production controls/styles/bindings are retained; no real MainWindow starts.
        var eventNames = new HashSet<string>(new[] { typeof(UIElement), typeof(FrameworkElement), typeof(Window), typeof(Button), typeof(Expander), typeof(ScrollViewer), typeof(System.Windows.Controls.Primitives.Selector), typeof(System.Windows.Controls.Primitives.ToggleButton), typeof(System.Windows.Controls.Primitives.TextBoxBase), typeof(System.Windows.Documents.Hyperlink), typeof(System.Windows.Controls.Primitives.Thumb) }.SelectMany(type => type.GetEvents()).Select(e => e.Name));
        foreach (var a in source.DescendantsAndSelf().Attributes().Where(a => eventNames.Contains(a.Name.LocalName)).ToArray()) a.Remove();
        foreach (var a in source.DescendantsAndSelf().Attributes("Source").Where(a => a.Value.StartsWith("/assets/"))) a.Value = "/SimpLoaderVI;component" + a.Value;
        foreach (var e in source.Descendants().Where(e => e.Name.NamespaceName == "clr-namespace:SimpLoaderVI.Controls").ToArray()) e.Name = XName.Get(e.Name.LocalName, "clr-namespace:SimpLoaderVI.Controls;assembly=SimpLoaderVI");
        var cases = new[] {
            (View: "NvidiaView", Buttons: new[] { "NvSaveSettingsButtonRevertButton", "NvSaveSettingsButton", "NvidiaStopButton", "NvidiaFramegenButton" }),
            (View: "FoxHoundView", Buttons: new[] { "FoxSaveButtonRevertButton", "FoxSaveButton", "FoxHoundOpenButton" }),
            (View: "ReVIctoryView", Buttons: new[] { "ReviSaveSettingsButtonRevertButton", "ReviSaveSettingsButton", "ReVIctoryStopButton", "ReVIctoryPlayArgsButton", "ReVIctoryPlayButton" }),
            (View: "LaunchView", Buttons: new[] { "SaveLocalLoaderButtonRevertButton", "SaveLocalLoaderButton", "LaunchLocalLoaderButton" }),
            (View: "SettingsView", Buttons: new[] { "SaveAppearanceButtonRevertButton", "SaveAppearanceButton", "SavePresetButton" }),
            (View: "HomeView", Buttons: new[] { "SaveGameProfileButton" }),
            (View: "SaveView", Buttons: Array.Empty<string>()), (View: "ModsView", Buttons: Array.Empty<string>()),
            (View: "RunnersView", Buttons: Array.Empty<string>()), (View: "PortStatusView", Buttons: Array.Empty<string>()) };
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
            ((ColumnDefinition)root.FindName("ActivityColumn")).Width = new GridLength(drawer ? 380 : 0);
            ((UIElement)root.FindName("ActivityPanel")).Visibility = drawer ? Visibility.Visible : Visibility.Collapsed;
            System.Windows.Documents.TextElement.SetForeground(root, ThemeService.Brush("TextBrush")); root.SetResourceReference(Control.FontFamilyProperty, "UiFontFamily");
            foreach (var name in new[] { "NvSettingsExpander", "FoxSettingsExpander", "ReviSettingsExpander", "RunnerSettingsExpander" }) if (root.FindName(name) is Expander expander) expander.IsExpanded = true;
            if (scenario.View == "LaunchView") { ((UIElement)root.FindName("LocalRunnerDetails")).Visibility = Visibility.Visible; ((UIElement)root.FindName("SourceRunnerDetails")).Visibility = Visibility.Collapsed; }
            var navName = scenario.View switch { "NvidiaView" => "NvidiaNavButton", "FoxHoundView" => "FoxHoundNavButton", "ReVIctoryView" => "ReVIctoryNavButton", "LaunchView" => "LaunchNavButton", "SettingsView" => "SettingsNavButton", "SaveView" => "SaveNavButton", "ModsView" => "ModsNavButton", "RunnersView" => "RunnersNavButton", "PortStatusView" => "PortStatusNavButton", _ => "HomeNavButton" };
            ((RadioButton)root.FindName(navName)).IsChecked = true;
            ((TabControl)root.FindName("ActivityTabs")).SelectedIndex = scenario.View switch { "NvidiaView" => 1, "ReVIctoryView" => 2, _ => 0 };
            void Layout()
            {
                root.Measure(new Size(size.Width, size.Height)); root.Arrange(new Rect(0, 0, size.Width, size.Height)); root.UpdateLayout();
                // The isolated harness strips SizeChanged; apply the production layout helper explicitly.
                if (scenario.View == "LaunchView") { SimpLoaderVI.MainWindow.ArrangeRunnerLibrary((Grid)root.FindName("RunnerLibraryBody"), (ScrollViewer)root.FindName("RunnerLibraryDetailsScroll")); root.UpdateLayout(); }
            }
            Layout();
            var page = (FrameworkElement)root.FindName(scenario.View);
            var viewBounds = page.TransformToAncestor(root).TransformBounds(new Rect(page.RenderSize));
            if (scenario.View == "HomeView")
            {
                var main = (FrameworkElement)root.FindName("HomeMainColumn");
                var notes = (FrameworkElement)root.FindName("ReleaseNotesColumn");
                check(viewBounds.Width >= 720 || (Grid.GetRow(notes) == 1 && main.ActualWidth >= viewBounds.Width - 25), "Narrow Home must stack release notes below full-width Quick Play.");
            }
            void Render(string suffix)
            {
                var bitmap = new RenderTargetBitmap(size.Width, size.Height, 96, 96, PixelFormats.Pbgra32); bitmap.Render(root);
                var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
                using var file = File.Create(Path.Combine(output, $"{scenario.View}-{mode}-{size.Width}{(drawer ? "-activity" : "")}{suffix}.png")); encoder.Save(file);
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
            if (scenario.View == "FoxHoundView" || scenario.View == "NvidiaView" || scenario.View == "SaveView")
            {
                foreach (var name in scenario.View switch { "FoxHoundView" => new[] { "FoxGameExeBox", "FoxStreamlineBox" }, "NvidiaView" => new[] { "UpscaleBox" }, _ => new[] { "SaveDefaultBox", "SaveCopyTargetBox", "SaveDefaultLoadButton", "SaveCopyButton" } })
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
        var modActions = new[] { "Save current set", "Save Clean set", "Preview and apply", "Undo last change", "Remove set", "Close" }
            .Select(label => new Button { Content = label, Style = (Style)sample.FindResource("FooterButton") }).ToArray();
        var modLayout = (FrameworkElement)typeof(SimpLoaderVI.MainWindow).GetMethod("DialogLayout", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [new UIElement[] { new Border { Height = 1800 } }, modActions])!;
        modLayout.Measure(new Size(420, 320)); modLayout.Arrange(new Rect(0, 0, 420, 320)); modLayout.UpdateLayout();
        foreach (var action in modActions)
        {
            var bounds = action.TransformToAncestor(modLayout).TransformBounds(new Rect(action.RenderSize));
            check(bounds.Left >= 0 && bounds.Right <= 420 && bounds.Top >= 0 && bounds.Bottom <= 320 && bounds.Height >= 44, "Six-action mod dialog must retain visible footer actions at minimum size.");
        }
        ThemeService.Apply(new AppConfig());
    }
    private static IEnumerable<DependencyObject> Descendants(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++) { var child = VisualTreeHelper.GetChild(parent, i); yield return child; foreach (var nested in Descendants(child)) yield return nested; }
    }
}
