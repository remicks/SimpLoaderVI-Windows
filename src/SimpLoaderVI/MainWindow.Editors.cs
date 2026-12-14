// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using SimpLoaderVI.Controls;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private sealed record Editor(string Name, FrameworkElement Page, EditorDraft Draft, Button Save, Button Revert, TextBlock Badge);
    private readonly Dictionary<string, Editor> _editors = new();
    private bool EditorDirty(string key) => _editors.TryGetValue(key, out var editor) && editor.Draft.Dirty;
    private void EditorCheckpoint(string key, bool saved = false)
    {
        if (!_editors.TryGetValue(key, out var editor)) return;
        editor.Draft.Checkpoint();
        if (saved)
        {
            editor.Badge.Text = Localizer.T("Saved.");
            if (key == "appearance") RaiseLiveStatus(editor.Badge);
        }
    }
    private void InitializeEditors()
    {
        void Add(string key, string name, FrameworkElement page, DependencyObject body, Button save, Panel footer, IEnumerable<Control>? fields = null)
        {
            var badge = (TextBlock)FindName(save.Name + "DraftStatus");
            var revert = (Button)FindName(save.Name + "RevertButton");
            var draft = new EditorDraft(fields ?? EditorDraft.Tree(body).OfType<Control>());
            var editor = new Editor(name, page, draft, save, revert, badge); _editors.Add(key, editor);
            void Update()
            {
                badge.Text = Localizer.T(key == "appearance"
                    ? draft.Dirty ? "Unsaved appearance changes" : "No unsaved appearance changes"
                    : draft.Dirty ? "Unsaved changes" : "No unsaved changes");
                badge.SetResourceReference(TextBlock.ForegroundProperty, draft.Dirty ? "WarningBrush" : "MutedBrush");
                revert.IsEnabled = draft.Dirty;
                if (key == "appearance")
                {
                    save.IsEnabled = draft.Dirty;
                    if (draft.Dirty) ThemeSettingsStatus.Text = "";
                    RaiseLiveStatus(badge);
                }
            }
            draft.Changed += Update;
            revert.Click += (_, _) =>
            {
                if (key == "local") { LoadLocalLoaderEditor(_editingLocalLoader == null ? null : _config.LocalLoaders.FirstOrDefault(x => x.Id == _editingLocalLoader.Id)); return; }
                var nv = _nvLoading; var revi = _reviSetLoading; _nvLoading = _reviSetLoading = true;
                try { draft.Revert(); }
                finally { _nvLoading = nv; _reviSetLoading = revi; }
                if (key == "appearance") { _appearanceDraftRevision.Changed(); PaletteTransferStatus.Text = ""; ThemeSettingsStatus.Text = ""; }
                if (key == "darner") { _nvDirty = false; NvUpdatePictureRows(); UpdateUpscaleInfo(); }
                if (key == "revictory") { _reviSetDirty = false; UpdateReviOutputLabels(); }
            };
            Update();
        }
        Add("darner", "Darner", NvidiaView, NvSettingsBody, NvSaveSettingsButton, (Panel)NvidiaSaveActionBar.Child);
        Add("revictory", "ReVIctory", ReVIctoryView, ReviSettingsBody, ReviSaveSettingsButton, (Panel)ReviSaveActionBar.Child);
        Add("local", "Local loader", LocalRunnerDetails, LocalRunnerDetails, SaveLocalLoaderButton, (Panel)LocalSaveActionBar.Child);
        Add("appearance", "Appearance", SettingsView, SettingsView, SaveAppearanceButton, (Panel)SettingsSaveActionBar.Child,
            new Control[] { AppearanceModeBox, AppearanceAccentBox, AppearanceHexBox, AppearanceFontBox, AppearanceHeadingFontBox, AppearanceBackgroundBox });
        InputBindings.Add(new KeyBinding(new ShellCommand(() =>
        {
            if (ActiveRunnerPage is { HasLocalSettings: true, IsVisible: true } page) { if (page.SaveButton.IsEnabled) page.SaveButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); return; }
            var editor = _editors.Values.FirstOrDefault(x => x.Page.IsVisible);
            if (editor?.Save.IsEnabled == true) editor.Save.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }), new KeyGesture(Key.S, ModifierKeys.Control)));
    }
    private bool CanDiscardEditorChanges()
    {
        if (!CanDiscardRunnerPageDrafts()) return false;
        var names = _editors.Where(x => x.Key != "local" && x.Value.Draft.Dirty).Select(x => x.Value.Name).ToArray();
        if (names.Length == 0) return true;
        return LocBox.Show(this, Localizer.T("Discard unsaved changes?") + "\n\n" + string.Join(", ", names), ProductInfo.Name,
            MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;
    }
}
