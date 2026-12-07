// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;
using SimpLoaderVI.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class EditorDraftChecks
{
    public static void Run(Action<bool, string> check)
    {
        var text = new TextBox { Text = "original" }; var toggle = new CheckBox { IsThreeState = true, IsChecked = null };
        var combo = new ComboBox { ItemsSource = new[] { "A", "B" }, SelectedIndex = 0 };
        var readOnly = new TextBox { Text = "status", IsReadOnly = true };
        var draft = new EditorDraft(new Control[] { text, toggle, combo, readOnly });
        check(!draft.Dirty, "Loaded values are clean.");
        readOnly.Text = "new status"; check(!draft.Dirty, "Read-only feedback must not mark an editor dirty.");
        text.Text = "pending"; toggle.IsChecked = true; combo.SelectedIndex = 1;
        check(draft.Dirty, "Text, toggle and selection changes must be tracked without saving.");
        check(text.Text == "pending", "A failed save that does not checkpoint must retain the draft.");
        draft.Revert(); check(!draft.Dirty && text.Text == "original" && toggle.IsChecked == null && combo.SelectedIndex == 0, "Revert restores all field types including nullable switches.");
        text.Text = "saved"; draft.Checkpoint(); text.Text = "next"; draft.Revert();
        check(text.Text == "saved" && !draft.Dirty, "Revert returns to the last successful checkpoint.");
        var config = ConfigService.Normalize(new AppConfig { LibrarySearch = new string('a', 500), LibraryKind = 99,
            PageScrollOffsets = new() { ["nan"] = double.NaN, ["negative"] = -1, ["Home"] = 500, ["huge"] = double.MaxValue }, ExpandedSections = null! });
        check(config.LibrarySearch.Length == 200 && config.LibraryKind == 3 && config.ExpandedSections != null, "Invalid imported page preferences must be normalized.");
        check(!config.PageScrollOffsets.ContainsKey("nan") && !config.PageScrollOffsets.ContainsKey("negative") && config.PageScrollOffsets["Home"] == 500 && config.PageScrollOffsets["huge"] == 10000000, "Scroll memory must reject nonfinite/negative offsets and bound oversized values.");
    }
}
