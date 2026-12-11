// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SimpLoaderVI.Services;

/// <summary>
/// A message box drawn with the app's theme instead of the plain Windows one. It keeps MessageBox's behaviour: the
/// same buttons and results, the default button Enter presses (a warning Yes/No starts on No), Escape and the close
/// button answer Cancel, No or OK, and Ctrl+C copies the message. When the app's styles aren't loaded yet (a crash
/// at startup) or the dialog can't be shown, the Windows message box is used instead.
/// </summary>
public static class ThemedMessageBox
{
    public static MessageBoxResult Show(Window? owner, string text, string caption, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult)
    {
        var app = Application.Current;
        if (app == null) return Native(owner, text, caption, button, icon, defaultResult);
        if (!app.Dispatcher.CheckAccess()) return app.Dispatcher.Invoke(() => Show(owner, text, caption, button, icon, defaultResult));
        if (app.TryFindResource("FooterButton") is not Style footer || app.TryFindResource("FooterPrimaryButton") is not Style primary)
            return Native(owner, text, caption, button, icon, defaultResult);
        owner ??= app.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? app.MainWindow;
        if (owner is { IsVisible: false } || owner is { IsLoaded: false }) owner = null;   // hidden to the tray, or not shown yet

        var answers = Answers(button);
        var chosen = defaultResult != MessageBoxResult.None && answers.Contains(defaultResult) ? defaultResult : answers[0];
        var escape = answers.Contains(MessageBoxResult.Cancel) ? MessageBoxResult.Cancel
            : answers.Contains(MessageBoxResult.No) ? MessageBoxResult.No : MessageBoxResult.OK;
        var result = escape;

        var win = new Window
        {
            Title = caption, Width = 480, MinWidth = 320, MaxWidth = Math.Max(360, SystemParameters.WorkArea.Width - 80),
            SizeToContent = SizeToContent.Height, MaxHeight = Math.Max(240, SystemParameters.WorkArea.Height - 80),
            ResizeMode = ResizeMode.NoResize, ShowInTaskbar = owner == null, Topmost = owner == null,
            WindowStartupLocation = owner == null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner
        };
        if (owner != null) { win.Owner = owner; win.Icon = owner.Icon; }
        win.SetResourceReference(Window.BackgroundProperty, "SurfaceBrush");
        win.SetResourceReference(Window.ForegroundProperty, "TextBrush");
        win.SetResourceReference(Window.FontFamilyProperty, "UiFontFamily");

        var grid = new Grid { Margin = new Thickness(22, 20, 22, 18) };
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var row = new DockPanel();
        if (Glyph(icon) is { } glyph)
        {
            var mark = new TextBlock { Text = glyph.Text, FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"), FontSize = 26, Margin = new Thickness(0, 0, 16, 0), VerticalAlignment = VerticalAlignment.Top };
            mark.SetResourceReference(TextBlock.ForegroundProperty, glyph.Brush);
            AutomationProperties.SetName(mark, icon.ToString());
            DockPanel.SetDock(mark, Dock.Left); row.Children.Add(mark);
        }
        var message = new TextBox
        {
            Text = text, IsReadOnly = true, TextWrapping = TextWrapping.Wrap, BorderThickness = new Thickness(0), Background = Brushes.Transparent,
            FontSize = 13.5, Padding = new Thickness(0), IsTabStop = false, Cursor = Cursors.Arrow, Focusable = true
        };
        message.SetResourceReference(TextBox.ForegroundProperty, "TextBrush");
        message.SetResourceReference(TextBox.SelectionBrushProperty, "SelectionBrush");
        AutomationProperties.SetName(message, caption);
        row.Children.Add(new ScrollViewer { Content = message, MaxHeight = Math.Max(160, SystemParameters.WorkArea.Height - 260), VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled });
        grid.Children.Add(row);

        var bar = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 18, 0, 0) };
        Button? focus = null;
        foreach (var answer in answers)
        {
            var b = new Button { Content = Localizer.T(Label(answer)), Style = answer == chosen ? primary : footer, MinWidth = 88, Margin = new Thickness(8, 0, 0, 0) };
            b.IsDefault = answer == chosen;
            b.IsCancel = answer == escape;
            var value = answer;
            b.Click += (_, _) => { result = value; win.Close(); };
            if (answer == chosen) focus = b;
            bar.Children.Add(b);
        }
        Grid.SetRow(bar, 1);
        grid.Children.Add(bar);
        win.Content = grid;
        win.Loaded += (_, _) => focus?.Focus();
        win.KeyDown += (_, e) =>
        {
            if (e.Key == Key.C && Keyboard.Modifiers == ModifierKeys.Control && message.SelectionLength == 0)
            {
                try { Clipboard.SetText(caption + Environment.NewLine + Environment.NewLine + text); } catch (System.Runtime.InteropServices.ExternalException) { }
                e.Handled = true;
            }
        };
        try
        {
            win.ShowDialog();
            return result;
        }
        catch (InvalidOperationException)
        {
            return Native(owner, text, caption, button, icon, defaultResult);   // shutting down, or the dispatcher is suspended
        }
    }

    private static MessageBoxResult Native(Window? owner, string text, string caption, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult) =>
        owner != null ? MessageBox.Show(owner, text, caption, button, icon, defaultResult) : MessageBox.Show(text, caption, button, icon, defaultResult);

    /// <summary>The answers a button set offers, in the order they're shown.</summary>
    public static MessageBoxResult[] Answers(MessageBoxButton button) => button switch
    {
        MessageBoxButton.OKCancel => [MessageBoxResult.OK, MessageBoxResult.Cancel],
        MessageBoxButton.YesNo => [MessageBoxResult.Yes, MessageBoxResult.No],
        MessageBoxButton.YesNoCancel => [MessageBoxResult.Yes, MessageBoxResult.No, MessageBoxResult.Cancel],
        _ => [MessageBoxResult.OK],
    };

    private static string Label(MessageBoxResult answer) => answer switch
    {
        MessageBoxResult.Yes => "Yes", MessageBoxResult.No => "No", MessageBoxResult.Cancel => "Cancel", _ => "OK",
    };

    private static (string Text, string Brush)? Glyph(MessageBoxImage icon) => icon switch
    {
        MessageBoxImage.Error => ("", "DangerBrush"),
        MessageBoxImage.Warning => ("", "WarningBrush"),
        MessageBoxImage.Question => ("", "AccentTextBrush"),
        MessageBoxImage.Information => ("", "AccentTextBrush"),
        _ => null,
    };
}
