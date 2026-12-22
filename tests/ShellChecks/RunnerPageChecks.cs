// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Markup;
using System.Xml.Linq;
using SimpLoaderVI;
using SimpLoaderVI.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class RunnerPageChecks
{
    public static void Run(Action<bool, string> check)
    {
        var localS = new LocalLoader { Id = "fixture-s", Name = "CNF - Series S", FilePath = @"C:\fixture\series-s.cmd" };
        var localX = new LocalLoader { Id = "fixture-x", Name = "CNF - Series X", FilePath = @"C:\fixture\series-x.cmd" };
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, "src/SimpLoaderVI/MainWindow.xaml"))) directory = directory.Parent;
        XNamespace p = "http://schemas.microsoft.com/winfx/2006/xaml/presentation", ns = "http://schemas.microsoft.com/winfx/2006/xaml";
        var resources = XDocument.Load(Path.Combine(directory!.FullName, "src/SimpLoaderVI/MainWindow.xaml")).Root!.Element(p + "Window.Resources")!;
        ResourceDictionary WindowResources() => (ResourceDictionary)XamlReader.Parse(new XElement(p + "ResourceDictionary", new XAttribute(XNamespace.Xmlns + "x", ns.NamespaceName), resources.Nodes()).ToString());
        RunnerProfile Profile(LocalLoader loader) => new() { Id = "local-" + loader.Id, Name = loader.Name, LocalLoader = loader };
        var s = new RunnerPage(Profile(localS), RunnerIcons.Choices[0].Glyph);
        var x = new RunnerPage(Profile(localX), RunnerIcons.Choices[1].Glyph);
        s.SetPath("arguments", "first value\nsecond value");
        s.SetPath("name", "My S runner");
        check(s.Dirty && !x.Dirty && x.ReadLocal().Name == localX.Name, "Runner pages must have independent drafts.");
        check(s.ReadLocal().Arguments.SequenceEqual(new[] { "first value", "second value" }), "Arguments must preserve spaces and line boundaries.");
        s.RefreshIdentity(Profile(localS), RunnerIcons.Choices[2].Glyph);
        check(s.Dirty && s.ReadLocal().Name == "My S runner", "Navigation or an icon change must not discard a runner draft.");
        s.RevertButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        check(!s.Dirty && s.ReadLocal().FilePath == localS.FilePath && s.ReadLocal().Name == localS.Name, "Revert must restore only this page's checkpoint.");
        s.SetPath("name", "S only"); s.SetRunning(true, false);
        check(!s.SaveButton.IsEnabled && !s.LaunchButton.IsEnabled && !s.StopButton.IsEnabled, "An unrelated active runner must lock launch/save without enabling Stop.");
        x.SetRunning(true, true); check(x.StopButton.IsEnabled, "Only the process owner should offer Stop.");
        x.SetRunning(true, true, validating: true); check(x.StopButton.IsEnabled && Equals(x.StopButton.Content, "Cancel check") && !x.SaveButton.IsEnabled, "Pending validation must expose Cancel check without allowing a second save/launch.");
        x.SetRunning(false, false); check(!x.StopButton.IsEnabled && Equals(x.StopButton.Content, "Stop"), "Validation completion must clear the cancel action.");
        s.SetRunning(false, false); check(s.RevertButton.IsEnabled, "End of a run must restore dirty-page controls.");
        s.LoadLocal(localS);
        var updated = new LocalLoader { Id = localS.Id, Name = "Updated elsewhere", FilePath = localS.FilePath };
        s.RefreshIdentity(Profile(updated), RunnerIcons.Choices[0].Glyph);
        check(!s.Dirty && s.ReadLocal().Name == updated.Name, "A clean page should reload settings saved in another editor.");
        s.SetPath("name", "Unsaved S draft");
        s.RefreshIdentity(Profile(localS), RunnerIcons.Choices[0].Glyph);
        check(s.Dirty && s.ReadLocal().Name == "Unsaved S draft" && s.SavedDefinition == System.Text.Json.JsonSerializer.Serialize(updated), "Refreshing another editor must retain both the dirty draft and its conflict baseline.");
        s.LoadLocal(localS);
        var source = new RunnerPage(new RunnerProfile { Id = "fixture-source", Name = "VIctory - SandBar" }, RunnerIcons.Choices[0].Glyph);
        var native = new RunnerPage(new RunnerProfile { Id = "custom-native-page", Name = "Native Larp", GitUrl = "https://github.com/example/larp", RepositoryKind = "larp", NativeLaunch = new LocalLoader { Name = "Native Larp", FilePath = @"C:\fixture\Larp\series-x.cmd", DataDirectory = @"C:\fixture\data", CacheDirectory = @"C:\fixture\cache" } }, RunnerIcons.Choices[0].Glyph);
        check(native.HasLocalSettings && native.SaveButton.Visibility == Visibility.Visible && native.InstallButton.Visibility == Visibility.Collapsed, "A retained native runner has editable launch settings without installation actions.");
        native.SetPath("arguments", "example"); check(native.Dirty, "Native launch settings must have their own independent draft.");
        check(source.SaveButton.Visibility == Visibility.Collapsed && source.InstallButton.Visibility == Visibility.Collapsed, "Retained source-runner pages expose neither acquisition nor an unrelated loader editor.");
        foreach (var mode in new[] { "Dark", "Light" })
        {
            ThemeService.Apply(new AppConfig { ThemeMode = mode });
            foreach (var width in new[] { 340, 850 })
            foreach (var page in new[] { s, x, source, native })
            {
                var root = new Border { Child = page, Background = ThemeService.Brush("WindowBrush"), Resources = WindowResources() };
                if (width == 340) page.Status.Text = string.Join(" ", Enumerable.Repeat("A long runner error must not hide Save or Launch.", 100));
                void Layout() { root.Measure(new Size(width, 540)); root.Arrange(new Rect(0, 0, width, 540)); root.UpdateLayout(); }
                Layout();
                foreach (var expander in EditorDraft.Tree(page).OfType<Expander>())
                {
                    check(expander.Header is TextBlock header && Equals(header.Foreground, ThemeService.Brush("TextBrush")), "Runner section headers must carry the theme foreground through the header toggle.");
                }
                check(!Visuals(page).OfType<ListBox>().Any(), "Dedicated runner pages must not contain the Add runners selector.");
                var buttons = page.HasLocalSettings ? new[] { page.SaveButton, page.RevertButton, page.StopButton, page.LaunchButton } : new[] { page.StopButton, page.LaunchButton };
                var before = buttons.Select(b => b.TransformToAncestor(root).TransformBounds(new Rect(b.RenderSize))).ToArray();
                page.Scroller.ScrollToEnd(); Layout();
                for (var i = 0; i < buttons.Length; i++)
                {
                    var bounds = buttons[i].TransformToAncestor(root).TransformBounds(new Rect(buttons[i].RenderSize));
                    check(bounds.Left >= 0 && bounds.Right <= width && bounds.Top >= 0 && bounds.Bottom <= 540 && bounds.Height >= 44, "Runner footer actions must remain visible at minimum width.");
                    check(bounds == before[i], "Runner footer must not move while settings scroll.");
                }
                if (page == s) Render(root, width, 540, $"runner-page-{mode}-{width}.png");
                if (page == native) Render(root, width, 540, $"native-runner-page-{mode}-{width}.png");
                page.Status.Text = "";
                root.Child = null;
            }
            var choices = new WrapPanel();
            foreach (var choice in RunnerIcons.Choices) choices.Children.Add(MainWindow.CreateRunnerIconChoice(choice, "desktop", (Style)Application.Current.FindResource("RunnerIconChoice")));
            var picker = new Border { Background = ThemeService.Brush("WindowBrush"), Child = choices };
            picker.Measure(new Size(460, 300)); picker.Arrange(new Rect(0, 0, 460, 300)); picker.UpdateLayout();
            foreach (var button in choices.Children.OfType<RadioButton>())
            foreach (var text in Visuals(button).OfType<TextBlock>())
            {
                string Hex(Brush brush) => ((SolidColorBrush)brush).Color.ToString()[3..].Insert(0, "#");
                var background = button.IsChecked == true ? ThemeService.Brush("SelectionBrush") : button.Background;
                check(ThemeCatalog.Contrast(Hex(text.Foreground), Hex(background)) >= 4.5, "Icon picker label and glyph contrast must be readable: " + mode);
            }
            Render(picker, 460, 300, $"icon-picker-{mode}.png");
            foreach (var style in new[] { (Style)Application.Current.FindResource(typeof(CheckBox)), (Style)Application.Current.FindResource("SettingSwitch") })
            {
                var label = new TextBlock { Text = "Start Larp directly with the game paths below", TextWrapping = TextWrapping.Wrap };
                var box = new CheckBox { Content = label, Style = style, Width = 260 };
                box.Measure(new Size(260, 160)); box.Arrange(new Rect(0, 0, 260, 160)); box.UpdateLayout();
                check(Visuals(box).Contains(label), "Checkbox must present its TextBlock content instead of its type name.");
                check(Equals(label.Foreground, ThemeService.Brush("TextBrush")), "Checkbox visual labels must inherit the themed foreground.");
                check(!Visuals(box).OfType<TextBlock>().Any(t => t.Text.Contains("System.Windows.Controls.TextBlock")), "Checkbox must never stringify a visual label.");
            }
        }
        ThemeService.Apply(new AppConfig());
    }
    private static IEnumerable<DependencyObject> Visuals(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++) { var child = VisualTreeHelper.GetChild(parent, i); yield return child; foreach (var nested in Visuals(child)) yield return nested; }
    }
    private static void Render(FrameworkElement root, int width, int height, string filename)
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "runner-page-review"); Directory.CreateDirectory(directory);
        var image = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32); image.Render(root);
        var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(image)); using var file = File.Create(Path.Combine(directory, filename)); encoder.Save(file);
    }
}
