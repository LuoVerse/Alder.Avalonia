using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

internal sealed class AlderTableView : TableView
{
    public AlderTableView() => ActualThemeVariantChanged += (_, _) =>
    {
        if (OwnerTable is AlderDataGrid) ResetAutoCellWidths();
    };

    public static readonly StyledProperty<TableVariant> VariantProperty = AlderTable.VariantProperty.AddOwner<AlderTableView>();
    public TableVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }
    public static readonly StyledProperty<bool> ShowColumnHeadersProperty = AlderTable.ShowColumnHeadersProperty.AddOwner<AlderTableView>();
    public bool ShowColumnHeaders { get => GetValue(ShowColumnHeadersProperty); set => SetValue(ShowColumnHeadersProperty, value); }

    internal AlderTable? OwnerTable
    {
        get;
        set
        {
            field = value;
            UpdateRowPanel();
        }
    }

    internal void UpdateRowPanel()
    {
        const string fixedRows = "fixed-rows";
        bool canUseFixedRows = OwnerTable is { HasItemContainers: false } table &&
            double.IsFinite(table.RowHeight) && table is not AlderDataGrid { Virtualized: false };
        // Keep one panel while the content fits. Once it needs virtualization, keep the pool across subsequent pages.
        bool overflows = Scroll is { Viewport.Height: > 0 and var height } && OwnerTable is { } owner &&
            ItemCount * owner.RowHeight > height;
        Classes.Set(fixedRows, canUseFixedRows && (overflows || Classes.Contains(fixedRows)));
    }

    internal void ResetRowMotion(Control row)
    {
        if (OwnerTable is AlderDataGrid grid) grid.StopRowReorderMotion(row);
    }
    internal double MeasuredWidth { get; private set; }
    internal double HorizontalLayoutOffset
    {
        get
        {
            double offset = Scroll?.Offset.X ?? 0;
            // The scroll presenter places the rows as one layout-rounded child.
            // Round that same translation before positioning individual headers or pinned cells.
            return Scroll is ScrollViewer { Presenter: ScrollContentPresenter { Child: { UseLayoutRounding: true } child } }
                ? LayoutHelper.RoundLayoutValue(offset, LayoutHelper.GetLayoutScale(child)) : offset;
        }
    }
    internal AlderDataGridHeadersPresenter? ColumnHeaders { get; set; }
    internal bool UsesContentSizedColumns { get; private set; }
    private readonly Dictionary<TableViewColumn, double> autoCellWidths = [];
    private bool autoWidthRefreshPending;
    private int measuredAutoRows;
    private double autoMeasureScale;

    internal double GetAutoCellWidth(TableViewColumn column) => autoCellWidths.GetValueOrDefault(column);

    internal void ReportAutoCellWidth(TableViewColumn column, double width)
    {
        if (!double.IsFinite(width) || width <= GetAutoCellWidth(column)) return;
        autoCellWidths[column] = width;
        if (autoWidthRefreshPending) return;
        autoWidthRefreshPending = true;
        Dispatcher.UIThread.Post(() =>
        {
            autoWidthRefreshPending = false;
            ColumnHeaders?.InvalidateMeasure();
        }, DispatcherPriority.Render);
    }

    internal void ResetAutoCellWidth(TableViewColumn column)
    {
        if (OwnerTable is AlderDataGrid) ResetAutoCellWidths();
        else if (autoCellWidths.Remove(column)) ColumnHeaders?.InvalidateMeasure();
    }

    internal void OnAutoRowsChanged(bool removed, bool appended)
    {
        if (removed || OwnerTable is AlderDataGrid && !appended)
            ResetAutoCellWidths();
        else if (OwnerTable is AlderDataGrid && Columns.Any(column => column.IsVisible && column.Width.IsAuto))
            ColumnHeaders?.InvalidateMeasure();
    }

    internal void MeasureGridAutoCells()
    {
        if (OwnerTable is not AlderDataGrid grid) return;
        double scale = LayoutHelper.GetLayoutScale(this);
        if (autoMeasureScale != scale)
        {
            autoMeasureScale = scale;
            measuredAutoRows = 0;
            autoCellWidths.Clear();
        }
        int count = ItemCount;
        if (measuredAutoRows >= count) return;

        // Use the native cells and their themes for natural widths, without realizing or scrolling the items panel.
        var row = new TableViewRow { Theme = ItemContainerTheme };
        LogicalChildren.Add(row);
        VisualChildren.Add(row);
        try
        {
            base.PrepareContainerForItemOverride(row, null, measuredAutoRows);
            row.ApplyTemplate();
            if (row.FindDescendantOfType<AlderDataGridCellsPresenter>() is not { } presenter) return;

            var cells = new List<(TableViewCell Cell, TableViewColumn Column, double Limit)>();
            foreach (var cell in presenter.Children.OfType<TableViewCell>())
            {
                if (cell.Column is not { IsVisible: true, Width.IsAuto: true } column) continue;
                double limit = Math.Max(column.MinWidth, column.MaxWidth);
                if (GetAutoCellWidth(column) >= limit) continue;
                AlderDataGridCellsPresenter.ApplyCellClasses(cell, grid, isGrid: true, fixedTableRows: false);
                cells.Add((cell, column, limit));
            }

            for (int index = measuredAutoRows; index < count && cells.Count != 0; index++)
            {
                var item = ItemsView[index];
                row.Content = item is Control ? null : item;
                row.DataContext = item is TableViewRow ownRow ? ownRow.DataContext : item;
                RefreshRow(row, item, index);
                double height = double.IsFinite(row.Height)
                    ? Math.Max(0, row.Height - row.BorderThickness.Top - row.BorderThickness.Bottom)
                    : double.PositiveInfinity;
                var constraint = new Size(double.PositiveInfinity, height);
                for (int i = cells.Count - 1; i >= 0; i--)
                {
                    var (cell, column, limit) = cells[i];
                    // Rebinding invalidates the content, but its parent may still have a valid measure in this pass.
                    LayoutHelper.InvalidateSelfAndChildrenMeasure(cell);
                    cell.Measure(constraint);
                    double width = Math.Min(cell.DesiredSize.Width, limit);
                    if (width > GetAutoCellWidth(column)) autoCellWidths[column] = width;
                    if (width >= limit) cells.RemoveAt(i);
                }
            }
            measuredAutoRows = count;
        }
        finally
        {
            base.ClearContainerForItemOverride(row);
            VisualChildren.Remove(row);
            LogicalChildren.Remove(row);
        }
    }

    internal void InvalidateColumnMeasure()
    {
        foreach (var row in GetRealizedContainers())
            row.GetVisualDescendants().OfType<AlderDataGridCellsPresenter>().FirstOrDefault()?.InvalidateMeasure();
    }

    internal void SetContentSizedColumns(bool enabled)
    {
        if (UsesContentSizedColumns == enabled) return;
        UsesContentSizedColumns = enabled;
        if (!enabled)
            foreach (var column in Columns.OfType<AlderTableColumn>()) column.SetArrangedWidth(null);
        InvalidateColumnMeasure();
    }

    internal Size MeasureContentSizedRow(global::Avalonia.Controls.Controls cells, Size availableSize)
    {
        if (cells.Count != Columns.Count) return default;
        double width = 0, height = 0;
        for (int i = 0; i < cells.Count; i++)
        {
            if (Columns[i] is not AlderTableColumn { IsVisible: true } column) continue;
            double cellWidth = column.ActualWidth;
            cells[i].Measure(availableSize.WithWidth(cellWidth));
            width += cellWidth;
            height = Math.Max(height, cells[i].DesiredSize.Height);
        }
        return new Size(width, height);
    }

    internal Size ArrangeContentSizedRow(global::Avalonia.Controls.Controls cells, Size finalSize, double x = 0)
    {
        if (cells.Count != Columns.Count) return finalSize;
        for (int i = 0; i < cells.Count; i++)
        {
            if (Columns[i] is not AlderTableColumn { IsVisible: true } column) continue;
            cells[i].Arrange(new Rect(x, 0, column.ActualWidth, finalSize.Height));
            x += column.ActualWidth;
        }
        return finalSize;
    }

    internal void ResetAutoCellWidths()
    {
        measuredAutoRows = 0;
        if (autoCellWidths.Count == 0 && OwnerTable is not AlderDataGrid) return;
        autoCellWidths.Clear();
        ColumnHeaders?.InvalidateMeasure();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        MeasuredWidth = availableSize.Width;
        return base.MeasureOverride(availableSize);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        if (e.NameScope.Find<ScrollViewer>("PART_ScrollViewer") is { } scroll)
        {
            scroll.Classes.Set("dataGridScroll", OwnerTable is AlderDataGrid);
            scroll.Classes.Set("without-column-headers", !ShowColumnHeaders);
        }
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        RefreshRow(container, item, index);
    }

    protected override void ClearContainerForItemOverride(Control container)
    {
        ResetRowMotion(container);
        if (OwnerTable is { } table && table is not AlderDataGrid && double.IsFinite(table.RowHeight))
            container.ClearValue(HeightProperty);
        base.ClearContainerForItemOverride(container);
    }

    private void RefreshRow(Control container, object? item, int index)
    {
        if (OwnerTable is not { } table || item is null) return;
        container.IsEnabled = !table.IsRowDisabled(item);
        if (table is AlderDataGrid grid)
        {
            grid.UpdateReorderRow(container, item);
            container.Classes.Set("data-grid-row", true);
        }
        double height = table is AlderDataGrid { Virtualized: false } ? double.NaN : table.RowHeight;
        if (table is AlderDataGrid || double.IsFinite(height)) container.Height = height;
        container.MinHeight = double.IsNaN(height) ? table.MinRowHeight : Math.Min(table.MinRowHeight, height);
        container.Classes.Set("last-row", Variant == TableVariant.Primary && index == ItemCount - 1);
        container.Classes.Set("secondary", Variant == TableVariant.Secondary);
    }

    internal void RefreshRealizedRows(bool clearRowHeight = false)
    {
        foreach (var row in GetRealizedContainers())
        {
            if (clearRowHeight) row.ClearValue(HeightProperty);
            int index = IndexFromContainer(row);
            if (index >= 0 && index < ItemCount) RefreshRow(row, ItemsView[index], index);
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == VariantProperty)
            RefreshRealizedRows();
        if (change.Property == ShowColumnHeadersProperty && Scroll is ScrollViewer scroll)
            scroll.Classes.Set("without-column-headers", !ShowColumnHeaders);
        if (OwnerTable is AlderDataGrid && (change.Property == VariantProperty || change.Property == ItemContainerThemeProperty ||
            change.Property == FontFamilyProperty || change.Property == FontSizeProperty || change.Property == FontWeightProperty ||
            change.Property == FontStyleProperty || change.Property == FontStretchProperty || change.Property == FontFeaturesProperty ||
            change.Property == FlowDirectionProperty || change.Property == UseLayoutRoundingProperty))
            ResetAutoCellWidths();
    }
}

internal sealed class AlderTableSortButton : Button
{
    public static readonly StyledProperty<AlderTableColumn?> ColumnProperty =
        AvaloniaProperty.Register<AlderTableSortButton, AlderTableColumn?>(nameof(Column));
    public static readonly StyledProperty<TableSortDirection?> DirectionProperty =
        AvaloniaProperty.Register<AlderTableSortButton, TableSortDirection?>(nameof(Direction));
    public static readonly StyledProperty<bool> CanSortProperty =
        AvaloniaProperty.Register<AlderTableSortButton, bool>(nameof(CanSort));

    public AlderTableColumn? Column { get => GetValue(ColumnProperty); set => SetValue(ColumnProperty, value); }
    public TableSortDirection? Direction { get => GetValue(DirectionProperty); set => SetValue(DirectionProperty, value); }
    public bool CanSort { get => GetValue(CanSortProperty); set => SetValue(CanSortProperty, value); }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        if (CanSort) base.OnPointerPressed(e);
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        if (CanSort) base.OnPointerReleased(e);
    }

    protected override void OnClick()
    {
        if (CanSort && Column is { } column)
            this.FindAncestorOfType<AlderTable>()?.SortBy(column);
        base.OnClick();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != DirectionProperty) return;
        PseudoClasses.Set(":sorted", Direction.HasValue);
        PseudoClasses.Set(":descending", Direction == TableSortDirection.Descending);
    }
}

internal sealed class AlderTableResizeThumb : Thumb
{
    private const double DefaultGridResizeMinimum = 48;
    private ResizeDrag? drag;
    private sealed record ResizeDrag(TableViewColumnHeader Header, TableViewColumn Column, TableView Table,
        double PointerX, double Width, bool FromStart)
    {
        public bool HasMoved { get; set; }
    }

    public AlderTableResizeThumb() =>
        this[!AutomationProperties.NameProperty] = new DynamicResourceExtension("AlderText.TableResizeColumn");

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Classes.Set("gridResizer", this.FindAncestorOfType<AlderDataGrid>() is not null);
        if (this.FindAncestorOfType<TableViewColumnHeader>() is { Column: { TableView: { } table } column } header)
            header.ZIndex = table.Columns.Count - table.Columns.IndexOf(column);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed ||
            this.FindAncestorOfType<TableViewColumnHeader>() is not
                { Column: { CanUserEffectivelyResize: true, TableView: { } table } column } header ||
            !double.IsFinite(column.ActualWidth)) return;

        drag = new(header, column, table, e.GetPosition(table).X, column.ActualWidth,
            header.Classes.Contains("grid-resize-from-start"));
        header.Classes.Set("column-resizing", true);
        PseudoClasses.Set(":resizing", true);
        e.Pointer.Capture(this);
        base.OnPointerPressed(e);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        if (drag is not { } active || !ReferenceEquals(e.Pointer.Captured, this))
        {
            base.OnPointerMoved(e);
            return;
        }
        ResizeAt(active, e.GetPosition(active.Table).X);
        e.Handled = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        if (drag is { } active && ReferenceEquals(e.Pointer.Captured, this) &&
            e.InitialPressMouseButton == MouseButton.Left)
            ResizeAt(active, e.GetPosition(active.Table).X);
        base.OnPointerReleased(e);
        EndResize();
        if (ReferenceEquals(e.Pointer.Captured, this)) e.Pointer.Capture(null);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        EndResize();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        EndResize();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key is not (Key.Left or Key.Right) ||
            this.FindAncestorOfType<TableViewColumnHeader>() is not { Column: { } column } header) return;

        bool grow = (e.Key == Key.Right) == (FlowDirection == FlowDirection.LeftToRight);
        if (header.Classes.Contains("grid-resize-from-start")) grow = !grow;
        e.Handled = ResizeTo(header, column, column.ActualWidth + (grow ? 8 : -8));
    }

    private static void ResizeAt(ResizeDrag drag, double pointerX)
    {
        if (!ReferenceEquals(drag.Header.Column, drag.Column)) return;
        double delta = pointerX - drag.PointerX;
        if (delta == 0 && !drag.HasMoved) return;
        drag.HasMoved = true;
        ResizeTo(drag.Header, drag.Column, drag.Width + (drag.FromStart ? -delta : delta));
    }

    private static bool ResizeTo(TableViewColumnHeader header, TableViewColumn column, double width)
    {
        if (!column.CanUserEffectivelyResize || !double.IsFinite(width)) return false;
        double minimum = column.MinWidth;
        double maximum = Math.Max(minimum, column.MaxWidth);
        if (header.Classes.Contains("data-grid-header"))
            minimum = Math.Max(minimum, Math.Min(DefaultGridResizeMinimum, maximum));

        double resized = Math.Clamp(width, minimum, maximum);
        // Several input events may arrive before the layout pass updates ActualWidth.
        var requested = column.Width;
        double previous = requested.IsAbsolute ? requested.Value : column.ActualWidth;
        if (Math.Abs(resized - previous) >= .01)
            column.SetCurrentValue(TableViewColumn.WidthProperty, new GridLength(resized));
        return true;
    }

    private void EndResize()
    {
        drag?.Header.Classes.Set("column-resizing", false);
        PseudoClasses.Set(":resizing", false);
        drag = null;
    }
}

internal sealed class AlderTableCheck : AlderCheckBox
{
    internal AlderTable? Table { get; init; }
    internal object? Row { get; init; }
    internal bool SelectAll { get; init; }

    protected override Type StyleKeyOverride => typeof(AlderCheckBox);

    public AlderTableCheck()
    {
        MinHeight = 20;
        Padding = new Thickness(0);
        HorizontalAlignment = HorizontalAlignment.Center;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (Table is not null) Table.RowsChanged += Refresh;
        Variant = SelectAll ? CheckBoxVariant.Primary : CheckBoxVariant.Secondary;
        this[!AutomationProperties.NameProperty] = new DynamicResourceExtension(
            SelectAll ? "AlderText.TableSelectAll" : "AlderText.TableSelectRow");
        Refresh(null, EventArgs.Empty);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (Table is not null) Table.RowsChanged -= Refresh;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnClick()
    {
        base.OnClick();
        Table?.ToggleSelection(Row, SelectAll);
        Refresh(null, EventArgs.Empty);
    }

    private void Refresh(object? sender, EventArgs e)
    {
        IsChecked = SelectAll ? Table?.GetSelectAllState() : Row is not null && Table?.IsRowSelected(Row) == true;
        IsEnabled = SelectAll ? Table?.HasSelectableRows == true : Row is not null && Table?.IsRowDisabled(Row) == false;
    }
}

internal sealed class AlderTableExpander : Button
{
    public static readonly StyledProperty<object?> RowProperty =
        AvaloniaProperty.Register<AlderTableExpander, object?>(nameof(Row));
    public static readonly StyledProperty<TableViewColumn?> ColumnProperty =
        AvaloniaProperty.Register<AlderTableExpander, TableViewColumn?>(nameof(Column));

    public object? Row { get => GetValue(RowProperty); set => SetValue(RowProperty, value); }
    public TableViewColumn? Column { get => GetValue(ColumnProperty); set => SetValue(ColumnProperty, value); }
    private AlderTable? owner;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        owner = this.FindAncestorOfType<AlderTable>();
        if (owner is not null) owner.RowsChanged += Refresh;
        Refresh(null, EventArgs.Empty);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (owner is not null) owner.RowsChanged -= Refresh;
        owner = null;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ColumnProperty || change.Property == RowProperty)
            Refresh(null, EventArgs.Empty);
    }

    protected override void OnClick()
    {
        if (Row is not null) owner?.ToggleExpanded(Row);
        base.OnClick();
    }

    private void Refresh(object? sender, EventArgs e)
    {
        var state = Row is { } item && owner is not null ? owner.GetTreeState(item, Column) : default;
        IsVisible = state.HasChildren || state.Depth > 0;
        IsHitTestVisible = Focusable = state.HasChildren;
        Width = state.HasChildren ? 32 : 0;
        Margin = new Thickness(state.Depth * 16, 0, state.HasChildren ? 4 : 0, 0);
        if (state.HasChildren && (PseudoClasses.Contains(":expanded") != state.IsExpanded || AutomationProperties.GetName(this) is null))
            this[!AutomationProperties.NameProperty] = new DynamicResourceExtension(
                state.IsExpanded ? "AlderText.TableCollapseRow" : "AlderText.TableExpandRow");
        PseudoClasses.Set(":expanded", state.IsExpanded);
        PseudoClasses.Set(":branch", state.HasChildren);
    }
}
