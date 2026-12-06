// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

/// <summary>
/// The Activity panel's size and place: its left edge can be dragged to make it wider or narrower, and it can be moved
/// into a window of its own (the log tabs move with it, so nothing is lost) and docked back by closing that window.
/// </summary>
public partial class MainWindow
{
    private const double MinActivityWidth = 280;
    private const double MaxActivityWidth = 1000;
    private Window? _activityWindow;
    private Grid? _activityWindowGrid;
    private bool _closingActivityWindow;

    private bool ActivityDetached => _activityWindow != null;

    /// <summary>The docked panel's width, kept between the limits and leaving room for the page.</summary>
    private double ActivityPanelWidth
    {
        get
        {
            var room = ActualWidth > 0 ? ActualWidth - (_config.SidebarCollapsed ? 76 : 224) - 420 : MaxActivityWidth;
            var width = double.IsFinite(_config.ActivityWidth) ? _config.ActivityWidth : ActivityWidth;
            return Math.Max(MinActivityWidth, Math.Min(Math.Min(MaxActivityWidth, Math.Max(MinActivityWidth, room)), width));
        }
    }

    private void ActivityResize_DragDelta(object sender, DragDeltaEventArgs e)
    {
        // The edge is on the left: dragging left (a negative change) makes the panel wider.
        _config.ActivityWidth = Math.Max(MinActivityWidth, Math.Min(MaxActivityWidth, ActivityPanelWidth - e.HorizontalChange));
        UpdateShellLayout();
    }

    private void ActivityResize_DragCompleted(object sender, DragCompletedEventArgs e)
    {
        _config.ActivityWidth = ActivityPanelWidth;
        SaveShellState();
    }

    private void DetachActivity_Click(object sender, RoutedEventArgs e)
    {
        DetachActivity();
        SaveShellState();
    }

    /// <summary>Moves the log tabs into their own window. Closing that window puts them back in the panel.</summary>
    private void DetachActivity()
    {
        if (_activityWindow != null) { _activityWindow.Activate(); return; }
        var grownBy = _activityGrownBy;
        ActivityDock.Children.Remove(ActivityTabs);
        ActivityDock.Children.Remove(OperationPhase);

        var report = new Button { Content = "Report a problem", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(10, 6, 10, 6), Margin = new Thickness(0, 0, 6, 0) };
        report.Click += ReportProblem_Click;
        var dock = new Button { Content = "Dock", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(10, 6, 10, 6), ToolTip = "Put the Activity panel back in the main window" };
        var title = new TextBlock { Text = "Activity", FontSize = 20, VerticalAlignment = VerticalAlignment.Center };
        title.SetResourceReference(TextBlock.FontFamilyProperty, "HeadingFontFamily");
        title.SetResourceReference(TextBlock.FontWeightProperty, "HeadingFontWeight");
        title.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
        var buttons = new StackPanel { Orientation = Orientation.Horizontal };
        buttons.Children.Add(report);
        buttons.Children.Add(dock);
        var header = new DockPanel { Margin = new Thickness(0, 0, 0, 12) };
        DockPanel.SetDock(buttons, Dock.Right);
        header.Children.Add(buttons);
        header.Children.Add(title);

        var grid = new Grid { Margin = new Thickness(14) };
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.Children.Add(header);
        Grid.SetRow(OperationPhase, 1);
        Grid.SetRow(ActivityTabs, 2);
        grid.Children.Add(OperationPhase);
        grid.Children.Add(ActivityTabs);

        var win = new Window
        {
            Title = ProductInfo.Name + " – " + Localizer.T("Activity"),
            Owner = this, ShowInTaskbar = true, Content = grid, Icon = Icon,
            Width = Math.Max(360, _config.ActivityWindowWidth), Height = Math.Max(300, _config.ActivityWindowHeight),
            MinWidth = 360, MinHeight = 300
        };
        win.SetResourceReference(BackgroundProperty, "SurfaceBrush");
        win.SetResourceReference(ForegroundProperty, "TextBrush");
        if (_config.ActivityWindowLeft is { } left && _config.ActivityWindowTop is { } top
            && IsOnScreen(new Rect(left, top, win.Width, win.Height)))
        {
            win.WindowStartupLocation = WindowStartupLocation.Manual;
            win.Left = left;
            win.Top = top;
        }
        else win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        dock.Click += (_, _) => win.Close();
        win.Closing += (_, _) => RememberActivityWindow(win);
        win.Closed += (_, _) => DockActivity();
        win.Loaded += (_, _) => Localizer.Apply(win);

        _activityWindow = win;
        _activityWindowGrid = grid;
        _config.ActivityDetached = true;
        _config.ActivityVisible = true;
        // The docked panel is not needed now: give its room back to the page.
        if (grownBy > 0) ShrinkAfterActivity();
        UpdateShellLayout();
        win.Show();
    }

    private void RememberActivityWindow(Window win)
    {
        if (win.WindowState != WindowState.Normal) return;
        _config.ActivityWindowLeft = win.Left;
        _config.ActivityWindowTop = win.Top;
        _config.ActivityWindowWidth = win.ActualWidth;
        _config.ActivityWindowHeight = win.ActualHeight;
    }

    /// <summary>Puts the log tabs back in the panel (the window was closed). Not while the launcher itself closes.</summary>
    private void DockActivity()
    {
        if (_activityWindow == null) return;
        _activityWindowGrid?.Children.Remove(ActivityTabs);
        _activityWindowGrid?.Children.Remove(OperationPhase);
        Grid.SetRow(OperationPhase, 1);
        Grid.SetRow(ActivityTabs, 2);
        ActivityDock.Children.Add(OperationPhase);
        ActivityDock.Children.Add(ActivityTabs);
        _activityWindow = null;
        _activityWindowGrid = null;
        if (_closingActivityWindow) return;
        _config.ActivityDetached = false;
        _config.ActivityVisible = false;
        SetActivityVisible(true);
        SaveShellState();
    }

    /// <summary>Closes the separate Activity window with the launcher, keeping "detached" for the next start.</summary>
    private void CloseActivityWindowForExit()
    {
        if (_activityWindow is not { } win) return;
        _closingActivityWindow = true;
        RememberActivityWindow(win);
        win.Close();
    }

    /// <summary>Report a problem stands out after a job failed, until it is used.</summary>
    private void HighlightProblemReport()
    {
        if (ReportProblemButton == null) return;
        ReportProblemButton.SetResourceReference(ForegroundProperty, "WarningBrush");
        ReportProblemButton.SetResourceReference(BorderBrushProperty, "WarningBrush");
    }

    private void ClearProblemReportHighlight()
    {
        ReportProblemButton.ClearValue(ForegroundProperty);
        ReportProblemButton.ClearValue(BorderBrushProperty);
    }
}
