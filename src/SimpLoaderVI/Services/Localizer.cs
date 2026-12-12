// SPDX-License-Identifier: GPL-3.0-only
using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;

namespace SimpLoaderVI.Services;

/// <summary>
/// Launcher language (English, Russian, Spanish, French, Turkish, Polish, Portuguese, Simplified Chinese or Italian). The interface text is written in English in XAML and in code; this class
/// swaps it for the translation on screen: <see cref="T"/> translates one string, and <see cref="ApplyAll"/> walks every open
/// window and translates the text it finds (it keeps the English original, so switching back restores it). While a translation is
/// on, text that code sets later is translated after the layout pass it causes (and when a window is loaded, shown, restored or
/// activated); nothing runs while the screen doesn't change. Logs and release notes stay in English.
/// </summary>
public static partial class Localizer
{
    public const string English = "en";
    public const string Russian = "ru";
    public const string Spanish = "es";
    public const string Italian = "it";
    public const string French = "fr";
    public const string Turkish = "tr";
    public const string Polish = "pl";
    public const string Portuguese = "pt";
    public const string SimplifiedChinese = "zh-Hans";
    public const string SimplifiedChineseRegion = "zh-CN";

    /// <summary>True while a language other than English is on.</summary>
    public static bool Translating => Language != English;

    public static string Language { get; private set; } = English;

    // ---------------------------------------------------------------- translation

    private static readonly Dictionary<string, string> Exact = new(StringComparer.OrdinalIgnoreCase);
    // Each pattern with its literal start (the text before its first placeholder), so most texts skip most patterns cheaply.
    private static readonly List<(Regex Pattern, string Prefix, string Target)> Patterns = new();
    private static readonly ConcurrentDictionary<string, string> Cache = new();
    private static readonly Regex Placeholder = new(@"\{(n?)(\d)\}", RegexOptions.CultureInvariant);
    private static string _loadedFor = "";

    // The translation table of the language on (Russian, Spanish, French, Turkish, Polish, Portuguese, Simplified Chinese or Italian), read again when the language changes.
    private static void Load()
    {
        if (_loadedFor == Language) return;
        _loadedFor = Language;
        Exact.Clear();
        Patterns.Clear();
        Cache.Clear();
        var data = Language switch
        {
            Spanish => EsData,
            Italian => ItData,
            French => FrData,
            Turkish => TrData,
            Polish => PlData,
            Portuguese => PtData,
            SimplifiedChinese => ZhData,
            _ => RuData
        };
        foreach (var raw in data.Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            if (line.Length == 0 || line[0] == '#') continue;
            var at = line.IndexOf(" ||| ", StringComparison.Ordinal);
            if (at < 0) continue;
            Add(line[..at], line[(at + 5)..]);
        }
        foreach (var (english, translations) in ReviewTranslations) Add(english, translations[ReviewLanguageIndex]);
        foreach (var (english, translations) in LabelTranslations) Add(english, translations[ReviewLanguageIndex]);
    }

    private static void Add(string english, string translation)
    {
        if (!Placeholder.IsMatch(english))
        {
            Exact[english] = translation;
            return;
        }
        var sb = new StringBuilder("^");
        var pos = 0;
        foreach (Match m in Placeholder.Matches(english))
        {
            sb.Append(Regex.Escape(english[pos..m.Index]));
            sb.Append(m.Groups[1].Length > 0 ? $"(?<g{m.Groups[2].Value}>\\d+)" : $"(?<g{m.Groups[2].Value}>.+?)");
            pos = m.Index + m.Length;
        }
        sb.Append(Regex.Escape(english[pos..])).Append('$');
        var prefix = english[..Placeholder.Match(english).Index];
        Patterns.Add((new Regex(sb.ToString(), RegexOptions.Singleline | RegexOptions.CultureInvariant), prefix, translation));
    }

    /// <summary>The text in the current language (the text itself when it has no translation or the language is English).</summary>
    public static string T(string text)
    {
        if (!Translating || string.IsNullOrEmpty(text)) return text;
        Load();
        // Text with digits ("Downloading… 45%", sizes, counts, times) changes all the time: translated, never cached, so the
        // cache keeps the fixed labels instead of filling up with one-off texts and being wiped.
        if (HasDigit(text)) return Translate(text);
        if (Cache.Count > 4000) Cache.Clear();
        return Cache.GetOrAdd(text, Translate);
    }

    private static bool HasDigit(string text)
    {
        foreach (var c in text) if (char.IsDigit(c)) return true;
        return false;
    }

    /// <summary>For the checks: how many texts are cached.</summary>
    internal static int CachedTexts => Cache.Count;

    /// <summary>Whether the current language has an entry for the text, even one spelled the same as the English.</summary>
    public static bool Has(string text)
    {
        if (!Translating) return true;
        Load();
        var trimmed = text.Trim();
        return Exact.ContainsKey(trimmed) || Patterns.Any(p => p.Pattern.IsMatch(trimmed));
    }

    private static string Translate(string s)
    {
        if (Exact.TryGetValue(s, out var exact)) return MatchCase(s, exact);

        // The same text with spaces around it.
        var trimmed = s.Trim();
        if (trimmed.Length > 0 && trimmed.Length != s.Length)
        {
            var inner = Translate(trimmed);
            if (inner != trimmed)
            {
                var start = s.Length - s.TrimStart().Length;
                return s[..start] + inner + s[(start + trimmed.Length)..];
            }
        }

        foreach (var (pattern, prefix, target) in Patterns)
        {
            if (!s.StartsWith(prefix, StringComparison.Ordinal)) continue;
            var m = pattern.Match(s);
            if (!m.Success) continue;
            return Placeholder.Replace(target, p =>
            {
                var g = m.Groups["g" + p.Groups[2].Value];
                return g.Success ? Translate(g.Value) : p.Value;
            });
        }

        // A text of several lines: each line on its own.
        if (s.Contains('\n'))
        {
            var lines = s.Split('\n');
            var changed = false;
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                var cr = line.EndsWith('\r');
                var core = cr ? line[..^1] : line;
                if (core.Length == 0) continue;
                var t = Translate(core);
                if (t == core) continue;
                lines[i] = cr ? t + "\r" : t;
                changed = true;
            }
            if (changed) return string.Join("\n", lines);
        }
        return s;
    }

    // Text that was all capitals in English (a label shown in capitals) stays in capitals.
    private static string MatchCase(string source, string translation)
    {
        var hasLetter = false;
        foreach (var c in source)
        {
            if (char.IsLower(c)) return translation;
            if (char.IsUpper(c)) hasLetter = true;
        }
        return hasLetter ? translation.ToUpperInvariant() : translation;
    }

    // ---------------------------------------------------------------- the screen

    private sealed class Slot { public string? Original; public string? Shown; }
    private sealed class Entry { public readonly Slot[] Slots = { new(), new(), new(), new(), new(), new() }; }

    private static readonly ConditionalWeakTable<object, Entry> Entries = new();
    private static readonly ConditionalWeakTable<Window, object> WatchedWindows = new();
    private static bool _windowHookRegistered;
    // One walk shortly after the screen changed, however many layout passes there were; stopped while nothing changes.
    private static DispatcherTimer? _refresh;
    private static readonly TimeSpan RefreshDelay = TimeSpan.FromMilliseconds(200);
    // English from the start has nothing to restore: no tree walks and no reverse table built from all eight languages.
    private static bool _everTranslated;

    /// <summary>For the checks: how many window walks ran.</summary>
    internal static int Walks { get; private set; }

    /// <summary>Updates all labels once; later text is translated when a window loads, shows, is restored or activated, or its layout changes.</summary>
    public static void SetLanguage(string language)
    {
        Language = language switch
        {
            Russian => Russian,
            Spanish => Spanish,
            Italian => Italian,
            French => French,
            Turkish => Turkish,
            Polish => Polish,
            Portuguese => Portuguese,
            SimplifiedChinese or SimplifiedChineseRegion => SimplifiedChinese,
            _ => English
        };
        Cache.Clear();
        if (Translating) _everTranslated = true;
        if (Application.Current == null) return;
        if (!_windowHookRegistered)
        {
            EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent, new RoutedEventHandler((sender, e) =>
            {
                if (sender is Window window && ReferenceEquals(e.OriginalSource, window))
                { WatchWindow(window); if (Translating) Apply(window); }
            }));
            _windowHookRegistered = true;
        }
        foreach (Window window in Application.Current.Windows) WatchWindow(window);
        if (!Translating) _refresh?.Stop();
        ApplyAll();
    }

    private static void WatchWindow(Window window)
    {
        if (WatchedWindows.TryGetValue(window, out _)) return;
        WatchedWindows.Add(window, new object());
        window.Activated += (_, _) => { if (Translating) Apply(window); };
        window.StateChanged += (_, _) => { if (Translating && window.IsVisible && window.WindowState != WindowState.Minimized) Apply(window); };
        window.IsVisibleChanged += (_, _) => { if (Translating && window.IsVisible && window.WindowState != WindowState.Minimized) Apply(window); };
        // A layout pass follows any change of text, of a page shown or of a panel opened, in any window: walk once it settles.
        window.LayoutUpdated += OnLayoutUpdated;
        window.Closed += (_, _) => window.LayoutUpdated -= OnLayoutUpdated;
    }

    private static void OnLayoutUpdated(object? sender, EventArgs e)
    {
        if (!Translating || Application.Current == null) return;
        if (_refresh == null)
        {
            _refresh = new DispatcherTimer(DispatcherPriority.Background, Application.Current.Dispatcher) { Interval = RefreshDelay };
            _refresh.Tick += OnRefresh;
        }
        // Already waiting: the walk will see this change too.
        if (!_refresh.IsEnabled) _refresh.Start();
    }

    private static void OnRefresh(object? sender, EventArgs e)
    {
        _refresh?.Stop();
        if (!Translating || Application.Current == null) return;
        foreach (var window in Application.Current.Windows.Cast<Window>().Where(w => w.IsVisible && w.WindowState != WindowState.Minimized).ToArray())
        { WatchWindow(window); Apply(window); }
    }

    public static void ApplyAll()
    {
        if (Application.Current == null) return;
        foreach (var window in Application.Current.Windows.Cast<Window>().ToArray())
            Apply(window);
    }

    /// <summary>Translates (or, in English, restores) the text under <paramref name="root"/>.</summary>
    public static void Apply(DependencyObject root)
    {
        if (!Translating && !_everTranslated) return;
        Walks++;
        try { Walk(root, new HashSet<DependencyObject>()); }
        catch { /* the interface must never break over a translation */ }
    }

    private static void Walk(DependencyObject d, HashSet<DependencyObject> seen)
    {
        if (!seen.Add(d)) return;
        // Log output and user-chosen loader names are data, not interface labels.
        if (d is SimpLoaderVI.Controls.AnsiLogBox || d is FrameworkElement { Tag: "UserContent" }) return;
        // While translating, hidden pages and panels wait until they are shown (the layout pass that shows them starts a walk);
        // this keeps the regular pass to what is on screen. Going back to English still walks everything once.
        // The root itself is always walked: it was asked for (a window not shown yet is not Visible).
        if (Translating && seen.Count > 1 && d is UIElement { Visibility: not Visibility.Visible }) return;
        // One control that cannot be translated must not stop the walk, or every control after it keeps the old language.
        try { Handle(d); }
        catch { /* the interface must never break over a translation */ }
        // Copied first: setting a Run's text changes the inline collection being enumerated, which threw "Collection was
        // modified" and ended the walk there. Switching back to English runs one pass, so later pages kept the old language.
        foreach (var child in LogicalTreeHelper.GetChildren(d).Cast<object>().ToArray())
            if (child is DependencyObject c) Walk(c, seen);
        // A button's menu is not part of the window's tree until it opens.
        if (d is FrameworkElement { ContextMenu: { } menu }) Walk(menu, seen);
        if (d is Visual or System.Windows.Media.Media3D.Visual3D)
        {
            var n = VisualTreeHelper.GetChildrenCount(d);
            for (var i = 0; i < n; i++) Walk(VisualTreeHelper.GetChild(d, i), seen);
        }
    }

    private static void Handle(DependencyObject d)
    {
        // Text set by code or binding is set with SetCurrentValue, so a binding stays in place.
        if (d is TextBlock tb && tb.ReadLocalValue(TextBlock.TextProperty) != DependencyProperty.UnsetValue)
        {
            var t = Next(tb, 0, tb.Text);
            if (t != null) tb.SetCurrentValue(TextBlock.TextProperty, t);
        }
        else if (d is Run run)
        {
            var t = Next(run, 0, run.Text);
            if (t != null) run.SetCurrentValue(Run.TextProperty, t);
        }

        // Drop-down entries are translated too. The closed box keeps a copy of the selected entry, so it is
        // refreshed after a change; otherwise it would keep showing the item's old English text.
        if (d is ComboBox combo)
        {
            var changed = false;
            foreach (var item in combo.Items)
            {
                if (item is not ComboBoxItem ci || ci.Content is not string itemText) continue;
                var itemTranslation = Next(ci, 1, itemText);
                if (itemTranslation == null) continue;
                ci.SetCurrentValue(ContentControl.ContentProperty, itemTranslation);
                changed = true;
            }
            if (changed) RefreshSelectionBox(combo);
        }
        else if (d is ContentControl cc && cc.Content is string content)
        {
            var t = Next(cc, 1, content);
            if (t != null) cc.SetCurrentValue(ContentControl.ContentProperty, t);
        }
        if (d is HeaderedContentControl hc && hc.Header is string header)
        {
            var t = Next(hc, 3, header);
            if (t != null) hc.SetCurrentValue(HeaderedContentControl.HeaderProperty, t);
        }
        if (d is HeaderedItemsControl hi && hi.Header is string itemHeader)   // menu entries
        {
            var t = Next(hi, 3, itemHeader);
            if (t != null) hi.SetCurrentValue(HeaderedItemsControl.HeaderProperty, t);
        }
        if (d is Window w && !string.IsNullOrEmpty(w.Title))
        {
            var t = Next(w, 4, w.Title);
            if (t != null) w.SetCurrentValue(Window.TitleProperty, t);
        }
        if (d is FrameworkElement fe && fe.ToolTip is string tip)
        {
            var t = Next(fe, 2, tip);
            if (t != null) fe.SetCurrentValue(FrameworkElement.ToolTipProperty, t);
        }
        if (d.GetValue(System.Windows.Automation.AutomationProperties.NameProperty) is string name && name.Length > 0)
        {
            var t = Next(d, 5, name);
            if (t != null) d.SetCurrentValue(System.Windows.Automation.AutomationProperties.NameProperty, t);
        }
    }

    private static readonly MethodInfo? UpdateSelectionBoxItem =
        typeof(ComboBox).GetMethod("UpdateSelectionBoxItem", BindingFlags.Instance | BindingFlags.NonPublic);

    /// <summary>Makes the closed box show the translated copy of the selected entry.</summary>
    private static void RefreshSelectionBox(ComboBox combo)
    {
        try
        {
            if (UpdateSelectionBoxItem != null) UpdateSelectionBoxItem.Invoke(combo, null);
            else combo.Items.Refresh();
        }
        catch { /* the interface must never break over a translation */ }
    }

    private static Dictionary<string, string>? _toEnglish;

    // Every translated text of the translation tables, mapped to its English original (exact entries only).
    private static string ToEnglish(string text)
    {
        if (_toEnglish == null)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var englishKeys = new List<string>();
            foreach (var data in new[] { RuData, EsData, FrData, TrData, PlData, PtData, ZhData, ItData })
                foreach (var raw in data.Split('\n'))
                {
                    var line = raw.TrimEnd('\r');
                    if (line.Length == 0 || line[0] == '#') continue;
                    var at = line.IndexOf(" ||| ", StringComparison.Ordinal);
                    if (at < 0) continue;
                    var english = line[..at].Trim();
                    var translated = line[(at + 5)..].Trim();
                    if (english.Length == 0 || translated.Length == 0 || Placeholder.IsMatch(english)) continue;
                    map.TryAdd(translated, english);
                    englishKeys.Add(english);
                }
            foreach (var (english, translations) in ReviewTranslations)
            {
                foreach (var translated in translations) map.TryAdd(translated, english);
                englishKeys.Add(english);
            }
            // A translation that is itself English text ("Saves" in Portuguese) must not turn real English into another label.
            foreach (var english in englishKeys) map.Remove(english);
            _toEnglish = map;
        }
        var core = text.Trim();
        if (core.Length == 0 || !_toEnglish.TryGetValue(core, out var original)) return text;
        var lead = text.Length - text.TrimStart().Length;
        var trail = text.Length - text.TrimEnd().Length;
        return text[..lead] + original + text[(text.Length - trail)..];
    }

    /// <summary>
    /// The text to show for one property, or null when it already shows it. A property is remembered by its English original;
    /// text that code changed since the last pass is a new original.
    /// </summary>
    private static string? Next(object owner, int slot, string? current)
    {
        if (string.IsNullOrEmpty(current)) return null;
        // Back in English: any text still in another language's translation goes back to its English original.
        // This does not depend on what was remembered for the control, so nothing is left in the old language.
        if (!Translating)
        {
            // The remembered English original also restores text with placeholders, which the exact map cannot reverse.
            if (Entries.TryGetValue(owner, out var back) && back.Slots[slot].Original is { } original)
                return original == current ? null : original;
            var english = ToEnglish(current);
            return english == current ? null : english;
        }
        if (!Entries.TryGetValue(owner, out var entry))
        {
            if (!Translating) return null;
            if (T(current) == current) return null;
            entry = Entries.GetOrCreateValue(owner);
        }
        var s = entry.Slots[slot];
        if (s.Shown == null || current != s.Shown) s.Original = current;
        var target = Translating ? T(s.Original!) : s.Original!;
        s.Shown = target;
        return target == current ? null : target;
    }
}

/// <summary>
/// A themed message box (<see cref="ThemedMessageBox"/>) with the text and title in the launcher language. A Yes/No question with a warning icon (deletes, resets,
/// replacing saves) starts on No, so pressing Enter never confirms it by accident.
/// </summary>
public static class LocBox
{
    public static MessageBoxResult Show(string text, string caption, MessageBoxButton button, MessageBoxImage icon) =>
        ThemedMessageBox.Show(null, Localizer.T(text), Localizer.T(caption), button, icon, SafeDefault(button, icon));

    public static MessageBoxResult Show(Window owner, string text, string caption, MessageBoxButton button, MessageBoxImage icon) =>
        ThemedMessageBox.Show(owner, Localizer.T(text), Localizer.T(caption), button, icon, SafeDefault(button, icon));

    /// <summary>No for a warning Yes/No question, otherwise the usual first button.</summary>
    public static MessageBoxResult SafeDefault(MessageBoxButton button, MessageBoxImage icon) =>
        icon == MessageBoxImage.Warning && button == MessageBoxButton.YesNo ? MessageBoxResult.No
        : icon == MessageBoxImage.Warning && button == MessageBoxButton.YesNoCancel ? MessageBoxResult.Cancel
        : MessageBoxResult.None;

    public static MessageBoxResult Show(Window owner, string text, string caption, MessageBoxButton button, MessageBoxImage icon,
        MessageBoxResult defaultResult) =>
        ThemedMessageBox.Show(owner, Localizer.T(text), Localizer.T(caption), button, icon, defaultResult);
}
