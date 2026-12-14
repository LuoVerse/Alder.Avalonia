using Avalonia;
using System.Collections.Specialized;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

internal sealed class DataGridColumnLayout
{
    private readonly record struct Slot(double X, double Width, TableColumnPin Pin, bool Edge);
    private readonly Slot[] slots;
    private readonly double offset;
    private readonly double startWidth;
    private readonly double endWidth;
    private readonly double viewport;
    private readonly double extent;

    public bool HasPinnedColumns => startWidth + endWidth > 0;

    private DataGridColumnLayout(Slot[] slots, double offset, double startWidth, double endWidth, double viewport, double extent)
    {
        this.slots = slots;
        this.offset = offset;
        this.startWidth = startWidth;
        this.endWidth = endWidth;
        this.viewport = viewport;
        this.extent = extent;
    }

    public static DataGridColumnLayout? Create(IReadOnlyList<TableViewColumn> columns, double viewport, double offset)
    {
        if (viewport <= 0 || !double.IsFinite(viewport) || columns.Count == 0)
            return null;

        double Width(TableViewColumn column) => column.IsVisible ? Math.Max(0, AlderTableColumn.LayoutWidth(column)) : 0;

        var slots = new Slot[columns.Count];
        double starts = 0, ends = 0, extent = 0;
        int lastStart = -1, firstEnd = -1;
        for (int i = 0; i < columns.Count; i++)
        {
            var column = columns[i];
            if (column.IsVisible && !double.IsFinite(AlderTableColumn.LayoutWidth(column))) return null;
            double width = Width(column);
            var pin = width > 0 && column is AlderTableColumn model ? model.Pin : TableColumnPin.None;
            slots[i] = new Slot(0, width, pin, false);
            extent += width;
            if (pin == TableColumnPin.Start)
            {
                starts += width;
                lastStart = i;
            }
            else if (pin == TableColumnPin.End)
            {
                ends += width;
                if (firstEnd < 0) firstEnd = i;
            }
        }

        // Fall back to regular scrolling when the pinned groups cannot leave a usable viewport.
        if (starts + ends > viewport - (extent > starts + ends ? 32 : 0))
        {
            starts = ends = 0;
            for (int i = 0; i < slots.Length; i++)
                slots[i] = slots[i] with { Pin = TableColumnPin.None };
        }

        double start = 0;
        double center = starts;
        double end = viewport - ends;
        for (int i = 0; i < slots.Length; i++)
        {
            var slot = slots[i];
            if (slot.Pin == TableColumnPin.Start)
            {
                slots[i] = slot with { X = start, Edge = i == lastStart };
                start += slot.Width;
            }
            else if (slot.Pin == TableColumnPin.End)
            {
                slots[i] = slot with { X = end, Edge = i == firstEnd };
                end += slot.Width;
            }
            else
            {
                slots[i] = slot with { X = center };
                center += slot.Width;
            }
        }
        return new(slots, offset, starts, ends, viewport, extent);
    }

    public bool IsNearViewport(int index)
    {
        if ((uint)index >= (uint)slots.Length) return true;
        var slot = slots[index];
        const double overscan = 24;
        return slot.Pin != TableColumnPin.None ||
            slot.X + slot.Width > offset + startWidth - overscan &&
            slot.X < offset + viewport - endWidth + overscan;
    }

    public static bool Equals(DataGridColumnLayout? a, DataGridColumnLayout? b) =>
        ReferenceEquals(a, b) || a is not null && b is not null &&
        a.offset == b.offset && a.viewport == b.viewport && a.extent == b.extent &&
        a.startWidth == b.startWidth && a.endWidth == b.endWidth && a.slots.AsSpan().SequenceEqual(b.slots);

    public bool Arrange(global::Avalonia.Controls.Controls children, double height, bool header)
    {
        if (children.Count != slots.Length) return false;
        for (int i = 0; i < children.Count; i++)
        {
            var slot = slots[i];
            var child = children[i];
            if (slot.Width <= 0)
            {
                if (child.IsVisible) child.Arrange(new Rect(0, 0, 0, height));
                Reset(child);
                continue;
            }

            // Suppressed cells retain their column but resume arrangement and clipping only when shown.
            if (!header && !child.IsVisible) continue;

            bool pinned = slot.Pin != TableColumnPin.None;
            double x = pinned ? slot.X : slot.X - offset;
            // Row coordinates include the scroll offset because the body is already translated.
            child.Arrange(new Rect(header ? x : x + offset, 0, slot.Width, height));
            int z = pinned ? children.Count * 2 - i : header ? children.Count - i : 0;
            child.ZIndex = z;
            bool startEdge = slot.Pin == TableColumnPin.Start && slot.Edge && offset > .5;
            bool endEdge = slot.Pin == TableColumnPin.End && slot.Edge && offset + viewport < extent - .5;
            child.Classes.Set("grid-pin-start-edge", startEdge);
            child.Classes.Set("grid-pin-end-edge", endEdge);
            if (header)
                child.Classes.Set("grid-resize-from-start", slot.Pin == TableColumnPin.End);
            if (pinned)
                child.ClearValue(Visual.ClipProperty);
            else
            {
                var clip = new Rect(startWidth - x, 0, Math.Max(0, viewport - startWidth - endWidth), height);
                if (child.Clip is not RectangleGeometry geometry || geometry.Rect != clip)
                    child.Clip = new RectangleGeometry(clip);
            }
        }
        return true;
    }

    private static void Reset(Control cell)
    {
        if (cell.Clip is not null) cell.ClearValue(Visual.ClipProperty);
        cell.Classes.Set("grid-pin-start-edge", false);
        cell.Classes.Set("grid-pin-end-edge", false);
        if (cell is TableViewColumnHeader) cell.Classes.Set("grid-resize-from-start", false);
    }

    public static void Reset(global::Avalonia.Controls.Controls children, bool headers)
    {
        for (int i = 0; i < children.Count; i++)
        {
            Reset(children[i]);
            children[i].ZIndex = headers ? children.Count - i : 0;
        }
    }
}

internal sealed class AlderDataGridHeadersPresenter : TableViewColumnHeadersPresenter
{
    private AlderDataGrid? grid;
    private AlderTableView? table;
    private Grid? widthAllocator;
    private double[] headerWidths = [];
    private double resolvedWidth = double.NaN;
    private bool hasStarColumns;

    private bool HasAutoColumns => table?.Columns.Any(column => column.IsVisible && column.Width.IsAuto) == true;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        table = this.FindAncestorOfType<AlderTableView>();
        if (table is not null) table.ColumnHeaders = this;
        grid = this.FindAncestorOfType<AlderDataGrid>();
        grid?.SetHeaders(this);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        grid?.SetHeaders(null);
        grid = null;
        if (table?.ColumnHeaders == this) table.ColumnHeaders = null;
        table = null;
        base.OnDetachedFromVisualTree(e);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        bool hasVisibleHeader = false;
        for (int i = Children.Count - 1; i >= 0; i--)
        {
            var header = Children[i];
            header.Classes.Set("last-visible-header", header.IsVisible && !hasVisibleHeader);
            hasVisibleHeader |= header.IsVisible;
            if (grid is not null)
                header.Classes.Set("data-grid-header", true);
        }
        bool auto = HasAutoColumns;
        table?.SetContentSizedColumns(auto);
        var measured = auto ? MeasureAutoHeaders(availableSize) : base.MeasureOverride(availableSize);
        return grid is not null ? measured.WithHeight(Math.Max(grid.HeadingHeight, measured.Height)) : measured;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        bool auto = HasAutoColumns;
        var arranged = auto ? finalSize : base.ArrangeOverride(finalSize);
        if (auto && hasStarColumns && !resolvedWidth.Equals(finalSize.Width))
            ResolveAutoWidths(finalSize.Width);
        if (grid?.ArrangeHeaders(finalSize.Width, finalSize.Height) is { HasPinnedColumns: true } layout)
            layout.Arrange(Children, finalSize.Height, header: true);
        else
        {
            if (auto)
            {
                table!.ArrangeContentSizedRow(Children, finalSize, -table.HorizontalLayoutOffset);
            }
            if (grid is not null) DataGridColumnLayout.Reset(Children, headers: true);
        }
        return arranged;
    }

    private Size MeasureAutoHeaders(Size availableSize)
    {
        if (headerWidths.Length != Children.Count) headerWidths = new double[Children.Count];
        for (int i = 0; i < Children.Count; i++)
        {
            headerWidths[i] = 0;
            if (table?.ShowColumnHeaders != true ||
                Children[i] is not TableViewColumnHeader { Column: { IsVisible: true, Width.IsAuto: true } } header)
                continue;
            header.Measure(availableSize.WithWidth(double.PositiveInfinity));
            headerWidths[i] = header.DesiredSize.Width;
        }
        table?.MeasureGridAutoCells(headerWidths);
        ResolveAutoWidths(availableSize.Width);

        return table!.MeasureContentSizedRow(Children, availableSize);
    }

    private void ResolveAutoWidths(double availableWidth)
    {
        if (table is not { } view) return;
        var columns = view.Columns;
        resolvedWidth = availableWidth;
        hasStarColumns = columns.Any(column => column.IsVisible && column.Width.IsStar);
        double scale = LayoutHelper.GetLayoutScale(this);
        bool changed = false;
        if (!hasStarColumns)
        {
            for (int i = 0; i < columns.Count; i++)
                if (columns[i] is AlderTableColumn column)
                    changed |= column.SetArrangedWidth(ResolveNonStarWidth(column, i, scale));
            InvalidateRowsIfWidthsChanged(view, changed);
            return;
        }

        // Use Grid's constrained star allocation after accounting for fixed and content-sized columns.
        widthAllocator ??= new Grid { UseLayoutRounding = false };
        var definitions = widthAllocator.ColumnDefinitions;
        if (definitions.Count != columns.Count)
        {
            definitions.Clear();
            for (int i = 0; i < columns.Count; i++) definitions.Add(new ColumnDefinition());
        }

        double fixedWidth = 0;
        for (int i = 0; i < columns.Count; i++)
        {
            var column = columns[i];
            var definition = definitions[i];
            double max = Math.Max(column.MinWidth, column.MaxWidth);
            bool star = column.IsVisible && column.Width.IsStar;
            definition.MinWidth = star ? column.MinWidth : 0;
            definition.MaxWidth = star ? max : double.PositiveInfinity;
            if (star)
            {
                definition.Width = column.Width;
                continue;
            }
            double width = ResolveNonStarWidth(column, i, scale);
            definition.Width = new GridLength(width);
            fixedWidth += width;
        }
        double budget = double.IsFinite(availableWidth) ? availableWidth : fixedWidth + 1000;
        var size = new Size(budget, 0);
        widthAllocator.Measure(size);
        widthAllocator.Arrange(new Rect(size));
        double starEdge = 0, previousEdge = 0;
        for (int i = 0; i < columns.Count; i++)
        {
            var column = columns[i];
            double width = definitions[i].ActualWidth;
            if (column.IsVisible && column.Width.IsStar && UseLayoutRounding)
            {
                starEdge += width;
                double roundedEdge = LayoutHelper.RoundLayoutValue(starEdge, scale);
                width = roundedEdge - previousEdge;
                previousEdge = roundedEdge;
            }
            if (column is AlderTableColumn definition)
                changed |= definition.SetArrangedWidth(width);
        }
        InvalidateRowsIfWidthsChanged(view, changed);
    }

    private double ResolveNonStarWidth(TableViewColumn column, int index, double scale)
    {
        if (!column.IsVisible) return 0;
        double max = Math.Max(column.MinWidth, column.MaxWidth);
        double desired = column.Width.IsAuto
            ? Math.Max(index < headerWidths.Length ? headerWidths[index] : 0, table!.GetAutoCellWidth(column))
            : column.Width.Value;
        double width = Math.Clamp(desired, column.MinWidth, max);
        if (!UseLayoutRounding) return width;
        return column.Width.IsAuto && width < max
            ? Math.Min(Math.Ceiling(width * scale) / scale, max)
            : LayoutHelper.RoundLayoutValue(width, scale);
    }

    private void InvalidateRowsIfWidthsChanged(AlderTableView view, bool changed)
    {
        if (!changed) return;
        grid?.OnAutoColumnWidthsChanged();
        view.InvalidateColumnMeasure();
    }
}

internal sealed class AlderDataGridCellsPresenter : TableViewCellsPresenter
{
    private AlderDataGrid? grid;
    private AlderTableView? table;
    private readonly Dictionary<TableViewCell, IDisposable> suppressedCells = [];

    public AlderDataGridCellsPresenter() => Children.CollectionChanged += (_, change) =>
    {
        if (change.Action == NotifyCollectionChangedAction.Reset)
            RestoreCells();
        else if (change.OldItems is { } previous && change.Action is not NotifyCollectionChangedAction.Move)
            foreach (var cell in previous.OfType<TableViewCell>())
                if (suppressedCells.Remove(cell, out var suppression)) suppression.Dispose();
    };

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        table = this.FindAncestorOfType<AlderTableView>();
        grid = table?.OwnerTable as AlderDataGrid;
        if (table?.OwnerTable is { } owner) owner.RowsChanged += OnRowsChanged;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (table?.OwnerTable is { } owner) owner.RowsChanged -= OnRowsChanged;
        RestoreCells();
        table = null;
        grid = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void OnRowsChanged(object? sender, EventArgs e)
    {
        foreach (var cell in Children.OfType<TableViewCell>())
            cell.Classes.Set("tree-cell", table?.OwnerTable?.IsTreeColumn(cell.Column) == true);
    }

    private void RestoreCells()
    {
        foreach (var suppression in suppressedCells.Values) suppression.Dispose();
        suppressedCells.Clear();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var layout = grid?.GetColumnLayout();
        UpdateCellVisibility(layout);
        bool fixedTableRows = grid is null && table?.OwnerTable is { } owner && double.IsFinite(owner.RowHeight);
        foreach (var cell in Children.OfType<TableViewCell>())
        {
            ApplyCellClasses(cell, table?.OwnerTable, grid is not null, fixedTableRows);
            if (table is not null && cell.Column is AlderTableColumn { IsVisible: true, Width.IsAuto: true } column &&
                (grid is null || column.ActualWidth < column.MaxWidth))
            {
                cell.Measure(availableSize.WithWidth(double.PositiveInfinity));
                table.ReportAutoCellWidth(column, cell.DesiredSize.Width);
            }
        }
        return table is { UsesContentSizedColumns: true }
            ? table.MeasureContentSizedRow(Children, availableSize)
            : base.MeasureOverride(availableSize);
    }

    internal static void ApplyCellClasses(TableViewCell cell, AlderTable? owner, bool isGrid, bool fixedTableRows)
    {
        bool ordinaryCell = cell.Column is AlderTableColumn column &&
            !column.Classes.Contains("selection") && !column.Classes.Contains("reorder-handle");
        cell.Classes.Set("tree-cell", owner?.IsTreeColumn(cell.Column) == true);
        cell.Classes.Set("data-grid-cell", isGrid && ordinaryCell);
        cell.Classes.Set("fixed-table-cell", fixedTableRows && ordinaryCell);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var layout = grid?.GetColumnLayout();
        UpdateCellVisibility(layout);
        // The header has already measured the shared widths. Arrange pinned cells at their final
        // positions directly so scrolling doesn't arrange each realized cell at both positions.
        if (layout is { HasPinnedColumns: true } && layout.Arrange(Children, finalSize.Height, header: false))
            return finalSize;
        var arranged = table is { UsesContentSizedColumns: true }
            ? table.ArrangeContentSizedRow(Children, finalSize)
            : base.ArrangeOverride(finalSize);
        if (grid is not null) DataGridColumnLayout.Reset(Children, headers: false);
        return arranged;
    }

    private void UpdateCellVisibility(DataGridColumnLayout? layout)
    {
        // Native TableView uses cell indexes for editing and automation. Keep
        // those shells and defer the offscreen templates when row height is fixed.
        bool fixedHeight = table?.OwnerTable is { } owner && double.IsFinite(owner.RowHeight);
        var scroll = table?.Scroll as ScrollViewer;
        double width = scroll?.Viewport.Width is > 0 and var viewport ? viewport : table?.MeasuredWidth ?? 0;
        double offset = scroll?.Offset.X ?? 0;
        bool canDefer = fixedHeight && (grid is null ? double.IsFinite(width) && width > 0 : grid.Virtualized && layout is not null);
        if (!canDefer)
        {
            if (suppressedCells.Count != 0) RestoreCells();
            return;
        }
        double x = 0;
        for (int i = 0; i < Children.Count; i++)
        {
            if (Children[i] is not TableViewCell cell) continue;
            double columnWidth = cell.Column is { IsVisible: true } column ? AlderTableColumn.LayoutWidth(column) : 0;
            bool outside = layout is not null ? !layout.IsNearViewport(i) : x + columnWidth < offset - 24 || x > offset + width + 24;
            x += columnWidth;
            bool suppress = outside && cell.Column?.Width.IsAuto != true && !cell.IsKeyboardFocusWithin;
            if (suppress)
            {
                if (!suppressedCells.ContainsKey(cell) &&
                    cell.SetValue(IsVisibleProperty, false, BindingPriority.Animation) is { } value)
                    suppressedCells.Add(cell, value);
            }
            else if (suppressedCells.Remove(cell, out var previous)) previous.Dispose();
        }
    }
}
