// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI.Controls;

/// <summary>One independent runner page. Its editor, checkpoint and scroll state belong to its stable runner key.</summary>
public sealed class RunnerPage : UserControl
{
    public RunnerProfile Profile { get; private set; }
    public string Key { get; }
    public Action<string>? Requested { get; set; }
    public ScrollViewer Scroller { get; } = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
    public Expander SettingsSection { get; private set; } = null!;
    public TextBlock ProtectedBuildStatus { get; } = new() { TextWrapping = TextWrapping.Wrap };
    public Button? ProtectBuildButton { get; private set; }
    public Button? RestoreProtectedButton { get; private set; }
    public Expander DataSection { get; private set; } = null!;
    public Button SaveButton { get; private set; } = null!;
    public Button RevertButton { get; private set; } = null!;
    public Button LaunchButton { get; private set; } = null!;
    public Button StopButton { get; private set; } = null!;
    public Button InstallButton { get; private set; } = null!;
    public Button SourceButton { get; private set; } = null!;
    public TextBlock Status { get; } = Text("");
    public TextBlock Version { get; } = Text("");
    public TextBlock LaunchDetails { get; } = Text("");
    public TextBlock Badge { get; } = Text("No unsaved changes");
    private readonly TextBlock _title = Text("");
    private readonly TextBlock _icon = Text("");
    private readonly TextBlock _location = Text("");
    private readonly TextBlock _saves = Text("");
    private readonly TextBlock _mods = Text("");
    private readonly Dictionary<string, TextBox> _fields = [];
    private readonly StackPanel _localFields = new();
    private readonly StackPanel _nativeFields = new();
    private readonly CheckBox _console = new() { Content = "Show console window" };
    private readonly CheckBox _native = new() { Content = "Set game paths here and start larp.exe directly" };
    private readonly ComboBox _model = new() { ItemsSource = new[] { "series-s", "series-x" }, SelectedIndex = 0 };
    private EditorDraft? _draft;
    private Expander? _advanced;
    private bool _running;
    public string SavedDefinition { get; private set; } = "";
    public bool Dirty => _draft?.Dirty == true;
    public bool IsLocal => Profile.IsLocalLoader;
    public bool HasLocalSettings => IsLocal || Profile.IsNativeRepository;
    public RunnerPage(RunnerProfile profile, string glyph)
    {
        Profile = profile; Key = RunnerRegistry.Key(profile);
        Status.SetResourceReference(StyleProperty, "RunnerOptionalText"); Version.SetResourceReference(StyleProperty, "RunnerOptionalText");
        Status.MaxHeight = 64; Status.TextTrimming = TextTrimming.CharacterEllipsis;
        Status.SetBinding(ToolTipProperty, new System.Windows.Data.Binding("Text") { Source = Status });
        var layout = new Grid(); layout.RowDefinitions.Add(new RowDefinition()); layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var body = new StackPanel(); Scroller.Content = body; layout.Children.Add(Scroller);
        _title.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
        _location.Tag = _saves.Tag = _mods.Tag = "UserContent";
        _title.FontSize = 24; _title.SetResourceReference(TextBlock.FontFamilyProperty, "HeadingFontFamily"); _title.Tag = "UserContent";
        _icon.FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"); _icon.FontSize = 24; _icon.Margin = new Thickness(0, 0, 10, 0); _icon.SetResourceReference(TextBlock.ForegroundProperty, "AccentTextBrush");
        var heading = new Grid { Margin = new Thickness(0, 0, 0, 8) }; heading.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); heading.ColumnDefinitions.Add(new ColumnDefinition()); heading.Children.Add(_icon); Grid.SetColumn(_title, 1); heading.Children.Add(_title); body.Children.Add(heading);
        body.Children.Add(Text(IsLocal ? "Launch your saved local runner with its own settings." : profile.KindLabel));
        var runner = new StackPanel(); runner.Children.Add(Title("1. Runner")); runner.Children.Add(_location);
        var tools = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
        InstallButton = Action(tools, "Install / update", "install"); SourceButton = Action(tools, "Update source", "source");
        if (IsLocal) { InstallButton.Visibility = SourceButton.Visibility = Visibility.Collapsed; }
        else { Action(tools, "Check for runner updates", "updates"); Action(tools, "Preview runner changes", "release-preview"); Action(tools, "Releases page", "release"); }
        if (HasLocalSettings) Action(tools, "Inspect native logs", "native-diagnostics");
        Action(tools, "Check readiness", "readiness"); Action(tools, "Choose icon", "icon"); Action(tools, "Create shortcut", "shortcut");
        Action(tools, "Launch details", "launch-details");
        if (IsLocal) Action(tools, "Relink moved runner", "relink-local");
        if (!HasLocalSettings)
        {
            ProtectBuildButton = Action(tools, "Protect known-good build", "protect-build");
            RestoreProtectedButton = Action(tools, "Restore protected build", "restore-protected");
            ProtectedBuildStatus.SetResourceReference(StyleProperty, "RunnerOptionalText");
        }
        LaunchDetails.Tag = "UserContent";
        LaunchDetails.Visibility = Visibility.Collapsed;
        runner.Children.Add(tools); runner.Children.Add(LaunchDetails);
        if (!HasLocalSettings) runner.Children.Add(ProtectedBuildStatus);
        runner.Children.Add(Version); body.Children.Add(Card(runner));
        var settings = new StackPanel();
        if (HasLocalSettings)
        {
            if (profile.IsNativeRepository)
            {
                var nativeTools = new WrapPanel(); Action(nativeTools, "Choose packaged launcher", "native-launcher"); Action(nativeTools, "Run configure.cmd", "native-configure"); Action(nativeTools, "Open runtime folder", "native-folder"); Action(nativeTools, "Build from source", "native-build"); Action(nativeTools, "Edit repository", "edit-repository"); Action(nativeTools, "Open repository", "repository"); if (NativePackages.IsLarpCity(profile.GitUrl)) Action(nativeTools, "Error guide", "error-guide"); Action(nativeTools, "Remove entry", "remove"); settings.Children.Add(nativeTools);
                settings.Children.Add(Text("Install a FULL Windows release, then choose its launcher. Run configure.cmd once when the package requires it. CMD launchers use their saved game path; direct larp.exe uses the advanced fields."));
            }
            AddField(_localFields, "Name", "name"); AddField(_localFields, "Loader file", "file", "browse-file");
            AddField(_localFields, "Working folder (optional)", "working", "browse-working"); _localFields.Children.Add(Text("Leave blank to use the loader's folder."));
            AddField(_localFields, "Arguments (one per line)", "arguments"); _fields["arguments"].AcceptsReturn = true; _fields["arguments"].MinHeight = 76; _fields["arguments"].MaxHeight = 160; _fields["arguments"].VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            _localFields.Children.Add(Text("Plain values, one per line. Configured Larp scripts already know their game path; no extra game path is required here."));
            _console.SetResourceReference(Control.ForegroundProperty, "TextBrush"); _localFields.Children.Add(_console);
            var advanced = new StackPanel(); advanced.Children.Add(Text("larp.exe is the actual program in the runtime package. This optional mode bypasses your launch script and uses the paths below. Leave it off for a configured .cmd or .bat launcher."));
            _native.SetResourceReference(Control.ForegroundProperty, "TextBrush"); advanced.Children.Add(_native);
            AddField(_nativeFields, "Game executable", "game", "browse-game"); AddField(_nativeFields, "Persistent data folder", "data", "browse-data"); AddField(_nativeFields, "Separate cache folder", "cache", "browse-cache");
            _nativeFields.Children.Add(Text("Console model")); _model.SetResourceReference(StyleProperty, "ModernComboBox"); _nativeFields.Children.Add(_model); AddField(_nativeFields, "Frame rate (1–240)", "fps");
            advanced.Children.Add(_nativeFields); var expander = Expand("Advanced: direct Larp launch", advanced, false); _advanced = expander; _localFields.Children.Add(expander);
            _native.Checked += (_, _) => UpdateNativeMode(); _native.Unchecked += (_, _) => UpdateNativeMode(); _fields["file"].TextChanged += (_, _) => UpdateNativeMode();
            if (profile.IsNativeRepository) _fields["name"].IsReadOnly = true;
            settings.Children.Add(_localFields);
        }
        else
        {
            settings.Children.Add(Text("Use this runner's launch options to review game paths, arguments and recommended settings."));
            var options = new WrapPanel(); Action(options, "Launch options", "options"); if (!string.IsNullOrWhiteSpace(profile.GitUrl)) Action(options, "Open repository", "repository"); if (profile.IsCustom) { Action(options, "Edit repository", "edit-repository"); Action(options, "Remove entry", "remove"); } else Action(options, "Remove from Library", "library-remove"); settings.Children.Add(options);
        }
        SettingsSection = Expand("2. " + (HasLocalSettings ? "Runner settings" : "Game settings"), settings, true); body.Children.Add(Card(SettingsSection));
        var paths = new StackPanel(); paths.Children.Add(Text("These folders belong to this runner. Existing files stay in place."));
        paths.Children.Add(Text("Saves folder")); paths.Children.Add(_saves); var saveTools = new WrapPanel(); Action(saveTools, "Choose saves folder", "choose-saves"); Action(saveTools, "View saves", "saves"); paths.Children.Add(saveTools);
        paths.Children.Add(Text("Mods folder")); paths.Children.Add(_mods); var modTools = new WrapPanel(); Action(modTools, "Choose mods folder", "choose-mods"); Action(modTools, "View mods", "mods"); paths.Children.Add(modTools);
        DataSection = Expand("3. Saves and mods", paths, false); body.Children.Add(Card(DataSection));
        if (IsLocal) { var remove = new WrapPanel(); Action(remove, "Remove entry", "remove"); body.Children.Add(remove); }
        var footer = new StackPanel(); footer.Children.Add(Badge); var buttons = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right };
        RevertButton = Action(buttons, "Revert", "revert", true); SaveButton = Action(buttons, "Save settings", "save", true, true);
        StopButton = Action(buttons, "Stop", "stop", true); LaunchButton = Action(buttons, "Launch game", "launch", true, true);
        if (!HasLocalSettings) SaveButton.Visibility = RevertButton.Visibility = Badge.Visibility = Visibility.Collapsed;
        footer.Children.Add(buttons); footer.Children.Add(Status); var bar = Card(footer); bar.Margin = new Thickness(0, 8, 0, 0); Grid.SetRow(bar, 1); layout.Children.Add(bar); Content = layout;
        RevertButton.Click += (_, _) => _draft?.Revert();
        InputBindings.Add(new KeyBinding(new PageCommand(() => { if (HasLocalSettings && SaveButton.IsEnabled) Requested?.Invoke("save"); }), new KeyGesture(System.Windows.Input.Key.S, ModifierKeys.Control)));
        if (profile.LocalLoader is { } local) LoadLocal(local);
        else if (profile.IsNativeRepository) LoadLocal(NativePackages.DefaultLoader(profile));
        RefreshIdentity(profile, glyph); UpdateDirty(); SetRunning(false, false);
    }
    public void RefreshIdentity(RunnerProfile profile, string glyph)
    {
        if (profile.LocalLoader is { } current && _draft != null && !Dirty && SavedDefinition != System.Text.Json.JsonSerializer.Serialize(current)) LoadLocal(current);
        if (profile.IsNativeRepository && _draft != null && !Dirty)
        {
            var native = NativePackages.DefaultLoader(profile);
            if (SavedDefinition != System.Text.Json.JsonSerializer.Serialize(native)) LoadLocal(native);
        }
        Profile = profile; _title.Text = profile.Name; _icon.Text = glyph;
        _location.Text = profile.LocalLoader is { } loader ? loader.FilePath : "Installed runner: " + profile.Name;
    }
    public void SetFolders(string saves, string mods) { _saves.Text = string.IsNullOrEmpty(saves) ? "Not selected" : saves; _mods.Text = string.IsNullOrEmpty(mods) ? "Not selected" : mods; }
    public void SetRunning(bool running, bool ownsProcess, bool validating = false)
    {
        _running = running; _localFields.IsEnabled = !running; SettingsSection.IsEnabled = !running;
        if (Profile.IsNativeRepository) InstallButton.IsEnabled = SourceButton.IsEnabled = !running; SaveButton.IsEnabled = !running; LaunchButton.IsEnabled = !running;
        StopButton.IsEnabled = ownsProcess; RevertButton.IsEnabled = !running && Dirty;
        StopButton.Content = Localizer.T(validating ? "Cancel check" : "Stop");
    }
    public void LoadLocal(LocalLoader local)
    {
        _fields["name"].Text = local.Name; _fields["file"].Text = local.FilePath; _fields["working"].Text = local.WorkingDirectory;
        _fields["arguments"].Text = string.Join(Environment.NewLine, local.Arguments); _console.IsChecked = local.ShowConsole;
        _fields["game"].Text = local.GameExecutable; _fields["data"].Text = local.DataDirectory; _fields["cache"].Text = local.CacheDirectory; _fields["fps"].Text = local.FrameRate.ToString();
        _model.SelectedIndex = local.ConsoleModel == "series-x" ? 1 : 0; _native.IsChecked = local.LarpRuntime; UpdateNativeMode();
        if (_draft == null) { _draft = new EditorDraft(EditorDraft.Tree(_localFields).OfType<Control>()); _draft.Changed += UpdateDirty; }
        SavedDefinition = System.Text.Json.JsonSerializer.Serialize(local);
        _draft.Checkpoint();
    }
    public LocalLoader ReadLocal() => new()
    {
        Id = Profile.LocalLoader?.Id ?? NativePackages.LoaderId(Profile), Name = _fields["name"].Text.Trim(), FilePath = _fields["file"].Text.Trim(), WorkingDirectory = _fields["working"].Text.Trim(),
        Arguments = _fields["arguments"].Text.Replace("\r\n", "\n").Split('\n').Where(x => x.Length > 0).ToList(), ShowConsole = _console.IsChecked == true,
        LarpRuntime = _native.IsChecked == true, GameExecutable = _fields["game"].Text.Trim(), DataDirectory = _fields["data"].Text.Trim(), CacheDirectory = _fields["cache"].Text.Trim(),
        FrameRate = int.TryParse(_fields["fps"].Text, out var fps) ? fps : 0, ConsoleModel = _model.SelectedIndex == 1 ? "series-x" : "series-s"
    };
    public void SetPath(string field, string path)
    {
        if (field == "file" && (string.IsNullOrWhiteSpace(_fields["working"].Text) || string.Equals(_fields["working"].Text, Path.GetDirectoryName(_fields["file"].Text), StringComparison.OrdinalIgnoreCase))) _fields["working"].Text = "";
        _fields[field].Text = path;
    }
    public void SetNativeFile(string path)
    {
        SetPath("file", path);
        _native.IsChecked = Path.GetFileName(path).Equals("larp.exe", StringComparison.OrdinalIgnoreCase);
        if (_native.IsChecked == true && _advanced != null) _advanced.IsExpanded = true;
    }
    private void UpdateNativeMode()
    {
        if (!_fields.TryGetValue("file", out var file)) return;
        var script = Path.GetExtension(file.Text).Equals(".cmd", StringComparison.OrdinalIgnoreCase) || Path.GetExtension(file.Text).Equals(".bat", StringComparison.OrdinalIgnoreCase);
        if (script) _native.IsChecked = false; _native.IsEnabled = !script; _nativeFields.Visibility = _native.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
    }
    private void UpdateDirty() { Badge.Text = Localizer.T(Dirty ? "Unsaved changes" : "No unsaved changes"); Badge.SetResourceReference(TextBlock.ForegroundProperty, Dirty ? "WarningBrush" : "MutedBrush"); RevertButton.IsEnabled = !_running && Dirty; if (HasLocalSettings) LaunchButton.Content = Localizer.T(Dirty ? "Save and launch" : "Launch game"); }
    private void AddField(Panel panel, string label, string key, string? browse = null)
    {
        panel.Children.Add(Text(label)); var row = new DockPanel { Margin = new Thickness(0, 4, 0, 10) };
        if (browse != null) { var tools = new WrapPanel(); Action(tools, "Browse…", browse); DockPanel.SetDock(tools, Dock.Right); row.Children.Add(tools); }
        var input = new TextBox { Tag = "UserContent", MinWidth = 0 }; input.SetResourceReference(StyleProperty, "ModernTextBox"); AutomationProperties.SetName(input, label); _fields.Add(key, input); row.Children.Add(input); panel.Children.Add(row);
    }
    private Button Action(Panel parent, string label, string action, bool footer = false, bool primary = false)
    {
        var button = new Button { Content = label, Margin = new Thickness(0, 0, 8, 8) }; button.SetResourceReference(StyleProperty, footer ? primary ? "FooterPrimaryButton" : "FooterButton" : "SecondaryButton");
        button.Click += (_, _) => Requested?.Invoke(action); parent.Children.Add(button); return button;
    }
    private static TextBlock Text(string value) { var text = new TextBlock { Text = value, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 6) }; text.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush"); return text; }
    private static TextBlock Title(string value) { var text = Text(value); text.FontSize = 14; text.FontWeight = FontWeights.Bold; text.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush"); return text; }
    private static Expander Expand(string name, UIElement content, bool expanded) { var e = new Expander { Header = Title(name), Content = content, IsExpanded = expanded }; e.SetResourceReference(StyleProperty, "CardExpanderStyle"); return e; }
    private static Border Card(UIElement content) { var b = new Border { Child = content, Padding = new Thickness(18, 14, 18, 14), CornerRadius = new CornerRadius(12), BorderThickness = new Thickness(1), Margin = new Thickness(0, 10, 0, 0) }; b.SetResourceReference(Border.BackgroundProperty, "SurfaceBrush"); b.SetResourceReference(Border.BorderBrushProperty, "SubtleBorderBrush"); return b; }
    private sealed class PageCommand(Action run) : ICommand { public bool CanExecute(object? p) => true; public void Execute(object? p) => run(); public event EventHandler? CanExecuteChanged { add { } remove { } } }
}
