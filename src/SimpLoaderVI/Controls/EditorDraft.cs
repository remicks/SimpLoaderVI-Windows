// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace SimpLoaderVI.Controls;

/// <summary>In-memory editor checkpoint. Never writes files or invokes Save/launch.</summary>
public sealed class EditorDraft
{
    private readonly Control[] _fields;
    private Dictionary<Control, object?> _baseline = new();
    private bool _restoring;
    public event Action? Changed;
    public bool Dirty => _fields.Any(c => !_baseline.TryGetValue(c, out var saved) || !Equals(Value(c), saved));
    public EditorDraft(IEnumerable<Control> fields)
    {
        _fields = fields.Distinct().Where(c => c is TextBox { IsReadOnly: false } or ComboBox or CheckBox).ToArray();
        Checkpoint();
        foreach (var field in _fields)
        {
            if (field is TextBox text) text.TextChanged += (_, _) => Notify();
            if (field is ComboBox combo) combo.SelectionChanged += (_, _) => Notify();
            if (field is CheckBox box) { box.Checked += (_, _) => Notify(); box.Unchecked += (_, _) => Notify(); box.Indeterminate += (_, _) => Notify(); }
        }
    }
    private void Notify() { if (!_restoring) Changed?.Invoke(); }
    private static object? Value(Control c) => c switch { TextBox text => text.Text, ComboBox combo => combo.SelectedIndex, CheckBox box => box.IsChecked, _ => null };
    public void Checkpoint() { _baseline = _fields.ToDictionary(c => c, Value); Changed?.Invoke(); }
    public void Revert()
    {
        _restoring = true;
        try
        {
            foreach (var c in _fields)
            {
                var property = c switch { TextBox => TextBox.TextProperty, ComboBox => Selector.SelectedIndexProperty, _ => ToggleButton.IsCheckedProperty };
                c.SetCurrentValue(property, _baseline[c]);
            }
        }
        finally { _restoring = false; Changed?.Invoke(); }
    }
    public static IEnumerable<DependencyObject> Tree(DependencyObject parent)
    {
        yield return parent;
        foreach (var child in LogicalTreeHelper.GetChildren(parent).OfType<DependencyObject>())
            foreach (var nested in Tree(child)) yield return nested;
    }
}
