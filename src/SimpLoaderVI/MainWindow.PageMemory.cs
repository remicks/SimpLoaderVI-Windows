// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using SimpLoaderVI.Controls;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private bool _restoringPages;
    private DispatcherTimer? _pageSaveTimer;
    private void RememberPageChange()
    {
        if (_restoringPages || _pageSaveTimer == null) return;
        _pageSaveTimer.Stop(); _pageSaveTimer.Start();
    }
    private void InitializePageMemory()
    {
        _restoringPages = true;
        var selectedKey = _config.LibrarySelectedKey;
        try
        {
            RunnerLibrarySearch.Text = _config.LibrarySearch;
            RunnerLibraryKindBox.SelectedIndex = _config.LibraryKind;
            var selected = (RunnerBox.ItemsSource as IEnumerable<SimpLoaderVI.Models.RunnerProfile>)?.FirstOrDefault(p => RunnerRegistry.Key(p) == selectedKey);
            if (selected != null) RunnerBox.SelectedItem = selected;
            foreach (var expander in EditorDraft.Tree(RootGrid).OfType<Expander>().Where(x => !string.IsNullOrEmpty(x.Name)))
            {
                if (_config.ExpandedSections.TryGetValue(expander.Name, out var expanded)) expander.IsExpanded = expanded;
                void Changed(object? sender, RoutedEventArgs args)
                {
                    if (!ReferenceEquals(args.OriginalSource, expander) || _restoringPages) return;
                    _config.ExpandedSections[expander.Name] = expander.IsExpanded; RememberPageChange();
                }
                expander.Expanded += Changed; expander.Collapsed += Changed;
            }
            foreach (var name in new[] { "HomeViewScroller", "SettingsViewScroller", "NvidiaPageScroller", "FoxPageScroller", "ReviPageScroller", "SaveView", "ModsViewScroller", "RunnerLibraryDetailsScroll" })
            {
                if (FindName(name) is not ScrollViewer scroll) continue;
                var storageKey = name == "ModsViewScroller" ? "ModsView" : name;
                void Restore() => Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
                {
                    if (!scroll.IsVisible || !_config.PageScrollOffsets.TryGetValue(storageKey, out var offset)) return;
                    _restoringPages = true;
                    try { scroll.ScrollToVerticalOffset(offset); scroll.UpdateLayout(); }
                    finally { _restoringPages = false; }
                }));
                scroll.IsVisibleChanged += (_, _) => { if (scroll.IsVisible) Restore(); };
                scroll.ScrollChanged += (_, args) =>
                {
                    if (_restoringPages || !ReferenceEquals(args.OriginalSource, scroll) || !scroll.IsVisible || scroll.ScrollableHeight <= 0 || args.VerticalChange == 0 || args.ExtentHeightChange != 0 || args.ViewportHeightChange != 0) return;
                    _config.PageScrollOffsets[storageKey] = scroll.VerticalOffset; RememberPageChange();
                };
                if (scroll.IsVisible) Restore();
            }
        }
        finally { _restoringPages = false; }
        _pageSaveTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _pageSaveTimer.Tick += (_, _) => { _pageSaveTimer.Stop(); if (_configService.CanSave) _configService.SaveInBackground(_config); };
        RunnerLibrarySearch.TextChanged += (_, _) => { _config.LibrarySearch = RunnerLibrarySearch.Text[..Math.Min(200, RunnerLibrarySearch.Text.Length)]; RememberPageChange(); };
        RunnerLibraryKindBox.SelectionChanged += (_, _) => { _config.LibraryKind = RunnerLibraryKindBox.SelectedIndex; RememberPageChange(); };
        RunnerBox.SelectionChanged += (_, _) => { if (RunnerBox.SelectedItem is SimpLoaderVI.Models.RunnerProfile p) { _config.LibrarySelectedKey = RunnerRegistry.Key(p); RememberPageChange(); } };
        Closed += (_, _) => _pageSaveTimer.Stop();
    }
}
