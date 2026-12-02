using System.Collections.Specialized;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Selection;
using Avalonia.Data;
using Avalonia.Threading;

namespace Alder.Avalonia.Controls;

public abstract partial class AlderPicker
{
    /// <summary>Identifies the command that requests the next page of suggestions.</summary>
    public static readonly StyledProperty<ICommand?> LoadMoreCommandProperty =
        AvaloniaProperty.Register<AlderPicker, ICommand?>(nameof(LoadMoreCommand));
    /// <summary>Requests more candidates when the open list approaches the end. CanExecute indicates availability.</summary>
    public ICommand? LoadMoreCommand { get => GetValue(LoadMoreCommandProperty); set => SetValue(LoadMoreCommandProperty, value); }

    /// <summary>Identifies the stable candidate key selector.</summary>
    public static readonly StyledProperty<Func<object, object>?> ItemKeySelectorProperty =
        AvaloniaProperty.Register<AlderPicker, Func<object, object>?>(nameof(ItemKeySelector));
    /// <summary>In multiple-selection mode, identifies a candidate across replacements of ItemsSource.</summary>
    public Func<object, object>? ItemKeySelector { get => GetValue(ItemKeySelectorProperty); set => SetValue(ItemKeySelectorProperty, value); }

    /// <summary>Identifies the complete ordered selection across all search pages.</summary>
    public static readonly StyledProperty<IReadOnlyList<object>?> SelectedKeysProperty =
        AvaloniaProperty.Register<AlderPicker, IReadOnlyList<object>?>(nameof(SelectedKeys), defaultBindingMode: BindingMode.TwoWay);
    /// <summary>Bind unique keys when using ItemKeySelector. SelectedItems represents the available subset.</summary>
    public IReadOnlyList<object>? SelectedKeys { get => GetValue(SelectedKeysProperty); set => SetValue(SelectedKeysProperty, value); }

    /// <summary>Identifies whether ItemsSource is already filtered for Text.</summary>
    public static readonly StyledProperty<bool> IsExternallyFilteredProperty =
        AvaloniaProperty.Register<AlderPicker, bool>(nameof(IsExternallyFiltered));
    /// <summary>Displays the supplied results without applying a second local text filter.</summary>
    public bool IsExternallyFiltered { get => GetValue(IsExternallyFilteredProperty); set => SetValue(IsExternallyFilteredProperty, value); }

    private bool UsesSelectionKeys => IsMultiple && ItemKeySelector is not null;
    private bool syncingKeys;
    private bool keySyncQueued;
    private int firstChangedIndex;
    private Dictionary<object, string>? keyCaptions;

    private string KeyCaption(object key) => keyCaptions?.GetValueOrDefault(key) ?? key.ToString() ?? string.Empty;

    private void QueueKeySync(NotifyCollectionChangedEventArgs? change = null)
    {
        int start = change is { Action: NotifyCollectionChangedAction.Add, NewStartingIndex: >= 0 } ? change.NewStartingIndex : 0;
        if (keySyncQueued)
        {
            firstChangedIndex = Math.Min(firstChangedIndex, start);
            return;
        }
        firstChangedIndex = start;
        keySyncQueued = true;
        // Let the native selection model finish shifting its indexes for this batch of changes.
        Dispatcher.UIThread.Post(() =>
        {
            keySyncQueued = false;
            if (UsesSelectionKeys) SyncSelectionKeys(firstChangedIndex);
        }, DispatcherPriority.Loaded);
    }

    private void SyncSelectionKeys(int start = 0)
    {
        if (syncingKeys) return;
        var keys = (SelectedKeys ?? []).ToHashSet();
        keyCaptions ??= [];
        foreach (var obsolete in keyCaptions.Keys.Where(k => !keys.Contains(k)).ToArray()) keyCaptions.Remove(obsolete);
        syncingKeys = true;
        try
        {
            using (Selection.BatchUpdate())
            {
                for (int i = start; i < ItemsView.Count; i++)
                {
                    if (ItemsView[i] is not { } item) continue;
                    var key = ItemKeySelector!(item);
                    if (keys.Contains(key))
                    {
                        keyCaptions[key] = GetText(item);
                        if (!Selection.IsSelected(i)) Selection.Select(i);
                    }
                    else if (Selection.IsSelected(i)) Selection.Deselect(i);
                }
            }
        }
        finally { syncingKeys = false; }
        UpdateSelection(syncText: false);
        if (IsDropDownOpen && list is not null)
            foreach (var container in list.GetRealizedContainers())
                if (container is ListBoxItem { Content: PickerRow { IsOption: true } row })
                    row.IsCommitted = Selection.IsSelected(row.SourceIndex);
    }
}
