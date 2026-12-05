using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

internal sealed class AlderFixedTableRowsPanel : VirtualizingPanel
{
    private sealed record Row(Control Container, object? Item);

    private readonly SortedDictionary<int, Row> rows = [];
    private Rect viewport;
    private IScrollAnchorProvider? anchors;
    private Size measureConstraint;
    private double rowHeight;

    public AlderFixedTableRowsPanel() => EffectiveViewportChanged += (_, change) =>
    {
        var next = change.EffectiveViewport;
        if (viewport.Y.Equals(next.Y) && viewport.Height.Equals(next.Height)) return;
        viewport = next;
        InvalidateMeasure();
    };

    protected override Size MeasureOverride(Size availableSize)
    {
        if (ItemsControl is not AlderTableView { OwnerTable: { } table } || ItemContainerGenerator is not { } generator)
            return default;

        // Fixed rows can move between indices without reattaching their styled visual trees.
        double height = table.RowHeight;
        if (UseLayoutRounding)
        {
            double scale = LayoutHelper.GetLayoutScale(this);
            height = Math.Max(1 / scale, LayoutHelper.RoundLayoutValue(height, scale));
        }
        rowHeight = height;
        measureConstraint = new Size(availableSize.Width, height);
        int count = Items.Count;
        double top = double.IsFinite(viewport.Y) ? Math.Max(0, viewport.Y) : 0;
        double bottom = double.IsFinite(viewport.Bottom) ? Math.Max(top, viewport.Bottom) : top;
        int start = (int)Math.Min(Math.Floor(top / height), Math.Max(0, count - 1));
        int end = (int)Math.Min(Math.Max(start + 1, Math.Ceiling(bottom / height)), count);
        var recycled = new Stack<(int Index, Row Row)>();
        var navigationRow = KeyboardNavigation.GetTabOnceActiveElement(ItemsControl);
        foreach (var (index, row) in rows.ToArray())
        {
            if (index >= start && index < end ||
                index < count && (row.Container.IsKeyboardFocusWithin || row.Container == navigationRow)) continue;
            rows.Remove(index);
            anchors?.UnregisterAnchorCandidate(row.Container);
            recycled.Push((index, row));
        }

        double width = 0;
        for (int index = start; index < end; index++)
        {
            var container = GetOrRealize(index, recycled);
            container.Measure(measureConstraint);
            width = Math.Max(width, container.DesiredSize.Width);
        }
        foreach (var (_, row) in recycled)
        {
            generator.ClearItemContainer(row.Container);
            RemoveInternalChild(row.Container);
        }
        return new Size(width, count * height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        foreach (var (index, row) in rows)
        {
            var rect = new Rect(0, index * rowHeight, finalSize.Width, rowHeight);
            row.Container.Arrange(rect);
            if (row.Container.IsVisible && viewport.Intersects(rect)) anchors?.RegisterAnchorCandidate(row.Container);
        }
        return finalSize;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        anchors = this.FindAncestorOfType<IScrollAnchorProvider>();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        foreach (var row in rows.Values) anchors?.UnregisterAnchorCandidate(row.Container);
        anchors = null;
        viewport = default;
        base.OnDetachedFromVisualTree(e);
    }

    private Control GetOrRealize(int index, Stack<(int Index, Row Row)> recycled)
    {
        if (rows.TryGetValue(index, out var existing)) return existing.Container;
        var generator = ItemContainerGenerator!;
        object? item = Items[index];
        bool reusing = recycled.TryPop(out var previous);
        Control container;
        if (reusing)
        {
            container = previous.Row!.Container;
            (ItemsControl as AlderTableView)?.ResetRowMotion(container);
        }
        else
        {
            generator.NeedsContainer(item, index, out object? key);
            container = generator.CreateContainer(item, index, key);
        }
        rows.Add(index, new Row(container, item));
        // Update native selection for the new index before preparing the container with its new data.
        if (reusing) generator.ItemContainerIndexChanged(container, previous.Index, index);
        generator.PrepareItemContainer(container, item, index);
        if (!reusing) AddInternalChild(container);
        generator.ItemContainerPrepared(container, item, index);
        return container;
    }

    protected override void OnItemsChanged(IReadOnlyList<object?> items, NotifyCollectionChangedEventArgs change)
    {
        if (ItemContainerGenerator is not { } generator) return;
        if (change.Action == NotifyCollectionChangedAction.Add && change.NewStartingIndex == items.Count - change.NewItems!.Count)
        {
            InvalidateMeasure();
            return;
        }

        var previousRows = rows.ToArray();
        rows.Clear();
        foreach (var (index, row) in previousRows)
        {
            int next = IndexAfterChange(index, change);
            if (next >= 0 && next < items.Count && ReferenceEquals(row.Item, items[next]))
            {
                rows.Add(next, row);
                if (index != next) generator.ItemContainerIndexChanged(row.Container, index, next);
            }
            else
            {
                anchors?.UnregisterAnchorCandidate(row.Container);
                generator.ClearItemContainer(row.Container);
                RemoveInternalChild(row.Container);
            }
        }
        InvalidateMeasure();
    }

    private static int IndexAfterChange(int index, NotifyCollectionChangedEventArgs change)
    {
        int oldStart = change.OldStartingIndex, newStart = change.NewStartingIndex;
        int oldCount = change.OldItems?.Count ?? 0, newCount = change.NewItems?.Count ?? 0;
        if (change.Action is NotifyCollectionChangedAction.Remove or NotifyCollectionChangedAction.Replace or NotifyCollectionChangedAction.Move &&
            index >= oldStart)
        {
            if (index < oldStart + oldCount)
                return change.Action == NotifyCollectionChangedAction.Move ? newStart + index - oldStart : -1;
            index -= oldCount;
        }
        if (change.Action is NotifyCollectionChangedAction.Add or NotifyCollectionChangedAction.Replace or NotifyCollectionChangedAction.Move &&
            index >= newStart)
            index += newCount;
        return index;
    }

    protected override void OnItemsControlChanged(ItemsControl? oldValue) => rows.Clear();

    protected override IEnumerable<Control> GetRealizedContainers() => rows.Values.Select(row => row.Container);
    protected override Control? ContainerFromIndex(int index) => rows.GetValueOrDefault(index)?.Container;
    protected override int IndexFromContainer(Control container)
    {
        foreach (var (index, row) in rows)
            if (row.Container == container) return index;
        return -1;
    }

    protected override Control? ScrollIntoView(int index)
    {
        if (index < 0 || index >= Items.Count || rowHeight <= 0 || !IsEffectivelyVisible) return null;
        var container = GetOrRealize(index, new Stack<(int, Row)>());
        container.Measure(measureConstraint);
        double top = index * rowHeight;
        container.Arrange(new Rect(0, top, Math.Max(Bounds.Width, container.DesiredSize.Width), rowHeight));
        if (ItemsControl is AlderTableView { Scroll: ScrollViewer scroll })
        {
            double y = scroll.Offset.Y;
            double target = Math.Clamp(y, Math.Min(top, top + rowHeight - scroll.Viewport.Height), top);
            if (y != target) scroll.SetCurrentValue(ScrollViewer.OffsetProperty, scroll.Offset.WithY(target));
        }
        InvalidateMeasure();
        return container;
    }

    protected override IInputElement? GetControl(NavigationDirection direction, IInputElement? from, bool wrap)
    {
        int index = from is Control control ? IndexFromContainer(control) : -1;
        int next = direction switch
        {
            NavigationDirection.First => 0,
            NavigationDirection.Last => Items.Count - 1,
            NavigationDirection.Next or NavigationDirection.Down when index >= 0 => index + 1,
            NavigationDirection.Previous or NavigationDirection.Up when index >= 0 => index - 1,
            _ => int.MinValue
        };
        if (next == int.MinValue || Items.Count == 0) return null;
        if (wrap) next = next < 0 ? Items.Count - 1 : next >= Items.Count ? 0 : next;
        return ScrollIntoView(next);
    }
}
