// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;

namespace SimpLoaderVI.Controls;

/// <summary>Places release notes below Quick Play when two readable columns do not fit.</summary>
public sealed class HomeColumns : Grid
{
    public HomeColumns()
    {
        ColumnDefinitions.Add(new ColumnDefinition());
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16) });
        ColumnDefinitions.Add(new ColumnDefinition());
        RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
    }

    protected override Size MeasureOverride(Size constraint)
    {
        var narrow = constraint.Width < 720;
        var hasNotes = Children.Count > 1 && Children[1].Visibility != Visibility.Collapsed;
        if (Children.Count > 0)
        {
            SetRow(Children[0], 0);
            SetColumn(Children[0], 0);
            SetColumnSpan(Children[0], narrow || !hasNotes ? 3 : 1);
        }
        if (Children.Count > 1)
        {
            SetRow(Children[1], narrow ? 1 : 0);
            SetColumn(Children[1], narrow ? 0 : 2);
            SetColumnSpan(Children[1], narrow ? 3 : 1);
            ((FrameworkElement)Children[1]).Margin = new Thickness(0, narrow && hasNotes ? 16 : 0, 0, 0);
        }
        return base.MeasureOverride(constraint);
    }
}
