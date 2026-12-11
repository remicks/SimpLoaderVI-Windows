// SPDX-License-Identifier: GPL-3.0-only
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;

namespace SimpLoaderVI.Services;

/// <summary>
/// Controller navigation through XInput (Xbox and compatible controllers). It only acts while one of this app's
/// windows is the active window, so a game in front never receives anything from it, and it only moves keyboard
/// focus and presses the focused control, the same as the keyboard would.
/// D-pad or left stick: move between controls. A: press. B: back (closes a dialog, or a drop-down).
/// LB / RB: previous / next page in the sidebar. Start: Quick Play.
/// </summary>
public sealed class GamepadNavigator : IDisposable
{
    [StructLayout(LayoutKind.Sequential)]
    private struct XInputGamepad { public ushort Buttons; public byte LeftTrigger, RightTrigger; public short ThumbLX, ThumbLY, ThumbRX, ThumbRY; }
    [StructLayout(LayoutKind.Sequential)]
    private struct XInputState { public uint PacketNumber; public XInputGamepad Gamepad; }

    [DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")] private static extern uint GetState14(uint index, out XInputState state);
    [DllImport("xinput9_1_0.dll", EntryPoint = "XInputGetState")] private static extern uint GetState910(uint index, out XInputState state);

    [Flags]
    public enum Pad : ushort
    {
        None = 0, Up = 0x0001, Down = 0x0002, Left = 0x0004, Right = 0x0008, Start = 0x0010, Back = 0x0020,
        LeftShoulder = 0x0100, RightShoulder = 0x0200, A = 0x1000, B = 0x2000, X = 0x4000, Y = 0x8000
    }

    private const short StickDeadZone = 16000;
    private static readonly TimeSpan RepeatDelay = TimeSpan.FromMilliseconds(420), RepeatEvery = TimeSpan.FromMilliseconds(130);

    private readonly DispatcherTimer _timer;
    private readonly Func<IEnumerable<ToggleButton>> _pages;
    private readonly Action _quickPlay;
    private Pad _held;
    private DateTime _nextRepeat;
    private int _api;   // 0 untried, 1 xinput1_4, 2 xinput9_1_0, -1 none
    private int _idleTicks;

    public GamepadNavigator(Dispatcher dispatcher, Func<IEnumerable<ToggleButton>> pages, Action quickPlay)
    {
        _pages = pages; _quickPlay = quickPlay;
        _timer = new DispatcherTimer(DispatcherPriority.Input, dispatcher) { Interval = TimeSpan.FromMilliseconds(50) };
        _timer.Tick += (_, _) => Poll();
    }

    public bool Enabled
    {
        get => _timer.IsEnabled;
        set { if (value && _api >= 0) _timer.Start(); else _timer.Stop(); _held = Pad.None; }
    }

    public void Dispose() => _timer.Stop();

    /// <summary>The buttons of the first connected controller, with the left stick read as the D-pad; null when none.</summary>
    private Pad? Read()
    {
        for (uint i = 0; i < 4; i++)
        {
            uint code;
            XInputState state;
            try
            {
                if (_api == 0) { try { code = GetState14(i, out state); _api = 1; } catch (DllNotFoundException) { code = GetState910(i, out state); _api = 2; } }
                else code = _api == 1 ? GetState14(i, out state) : GetState910(i, out state);
            }
            catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException) { _api = -1; _timer.Stop(); return null; }
            if (code != 0) continue;   // not connected
            var pad = (Pad)state.Gamepad.Buttons;
            if (state.Gamepad.ThumbLY > StickDeadZone) pad |= Pad.Up;
            if (state.Gamepad.ThumbLY < -StickDeadZone) pad |= Pad.Down;
            if (state.Gamepad.ThumbLX < -StickDeadZone) pad |= Pad.Left;
            if (state.Gamepad.ThumbLX > StickDeadZone) pad |= Pad.Right;
            return pad;
        }
        return null;
    }

    private void Poll()
    {
        // Nothing connected: look again only every second, so an idle PC isn't polled 20 times a second.
        if (_idleTicks > 0) { _idleTicks--; return; }
        var read = Read();
        if (read is not { } pad) { _held = Pad.None; _idleTicks = 19; return; }
        var window = Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
        if (window == null) { _held = pad; return; }   // another program is in front: ignore everything
        var pressed = pad & ~_held;
        var now = DateTime.UtcNow;
        const Pad moves = Pad.Up | Pad.Down | Pad.Left | Pad.Right;
        if ((pressed & moves) != 0) _nextRepeat = now + RepeatDelay;
        else if ((pad & moves) != 0 && (pad & moves) == (_held & moves) && now >= _nextRepeat) { pressed |= pad & moves; _nextRepeat = now + RepeatEvery; }
        _held = pad;
        if (pressed == Pad.None) return;
        Handle(window, pressed);
    }

    /// <summary>What one press does in <paramref name="window"/>. Public so it can be checked without a controller.</summary>
    public void Handle(Window window, Pad pressed)
    {
        if (pressed.HasFlag(Pad.Up)) Move(window, FocusNavigationDirection.Up, FocusNavigationDirection.Previous);
        else if (pressed.HasFlag(Pad.Down)) Move(window, FocusNavigationDirection.Down, FocusNavigationDirection.Next);
        else if (pressed.HasFlag(Pad.Left)) Move(window, FocusNavigationDirection.Left, FocusNavigationDirection.Previous);
        else if (pressed.HasFlag(Pad.Right)) Move(window, FocusNavigationDirection.Right, FocusNavigationDirection.Next);
        if (pressed.HasFlag(Pad.A)) Press(Keyboard.FocusedElement as DependencyObject);
        if (pressed.HasFlag(Pad.B)) Back(window);
        var main = ReferenceEquals(window, Application.Current?.MainWindow);
        if (main && pressed.HasFlag(Pad.LeftShoulder)) Page(-1);
        if (main && pressed.HasFlag(Pad.RightShoulder)) Page(1);
        if (main && pressed.HasFlag(Pad.Start)) _quickPlay();
    }

    private static void Move(Window window, FocusNavigationDirection direction, FocusNavigationDirection fallback)
    {
        if (Keyboard.FocusedElement is not UIElement focused || !IsInside(window, focused))
        {
            window.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
            return;
        }
        var before = Keyboard.FocusedElement;
        if (!focused.MoveFocus(new TraversalRequest(direction)) || ReferenceEquals(before, Keyboard.FocusedElement))
            focused.MoveFocus(new TraversalRequest(fallback));
        if (Keyboard.FocusedElement is FrameworkElement now) now.BringIntoView();
    }

    private static bool IsInside(Window window, DependencyObject element) => ReferenceEquals(Window.GetWindow(element), window);

    /// <summary>Presses the focused control the way its automation pattern says: invoke, toggle, open or select.</summary>
    public static void Press(DependencyObject? focused)
    {
        if (focused is not UIElement element || !element.IsEnabled) return;
        if (element is ComboBox combo) { combo.IsDropDownOpen = !combo.IsDropDownOpen; return; }
        var peer = UIElementAutomationPeer.CreatePeerForElement(element);
        if (peer == null) return;
        if (peer.GetPattern(PatternInterface.Invoke) is IInvokeProvider invoke) invoke.Invoke();
        else if (peer.GetPattern(PatternInterface.Toggle) is IToggleProvider toggle) toggle.Toggle();
        else if (peer.GetPattern(PatternInterface.SelectionItem) is ISelectionItemProvider item) item.Select();
        else if (peer.GetPattern(PatternInterface.ExpandCollapse) is IExpandCollapseProvider expand)
        {
            if (expand.ExpandCollapseState == System.Windows.Automation.ExpandCollapseState.Collapsed) expand.Expand(); else expand.Collapse();
        }
    }

    private static void Back(Window window)
    {
        if (Keyboard.FocusedElement is DependencyObject focused)
            for (var at = focused; at != null; at = System.Windows.Media.VisualTreeHelper.GetParent(at) ?? LogicalTreeHelper.GetParent(at))
                if (at is ComboBox { IsDropDownOpen: true } open) { open.IsDropDownOpen = false; open.Focus(); return; }
        if (ReferenceEquals(window, Application.Current?.MainWindow)) return;
        // A dialog: its Cancel button answers, else it simply closes.
        if (FindCancel(window) is { } cancel) Press(cancel); else window.Close();
    }

    private static Button? FindCancel(DependencyObject root)
    {
        var count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
            if (child is Button { IsCancel: true, IsEnabled: true, IsVisible: true } button) return button;
            if (FindCancel(child) is { } found) return found;
        }
        return null;
    }

    private void Page(int step)
    {
        var pages = _pages().Where(p => p.IsVisible && p.IsEnabled).ToList();
        if (pages.Count == 0) return;
        var at = pages.FindIndex(p => p.IsChecked == true);
        var next = pages[((at < 0 ? 0 : at + step) % pages.Count + pages.Count) % pages.Count];
        next.IsChecked = true;
        next.Focus();
    }
}
