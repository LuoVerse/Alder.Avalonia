using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Styling;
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

    internal void UpdateRowPanel(double availableHeight = double.PositiveInfinity)
    {
        const string fixedRows = "fixed-rows";
        bool canUseFixedRows = OwnerTable is { HasItemContainers: false } table &&
            double.IsFinite(table.RowHeight) && table is not AlderDataGrid { Virtualized: false };
        // Keep one panel while the content fits. Once it needs virtualization, keep the pool across subsequent pages.
        double height = Scroll is { Viewport.Height: > 0 and var viewport } ? viewport : availableHeight;
        bool overflows = height > 0 && OwnerTable is { } owner && ItemCount * owner.RowHeight > height;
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
    private readonly HashSet<TableViewColumn> headerLimitedColumns = [];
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

    internal void MeasureGridAutoCells(double[] headerWidths)
    {
        if (OwnerTable is not AlderDataGrid grid) return;
        double scale = LayoutHelper.GetLayoutScale(this);
        bool scaling = autoMeasureScale > 0 && autoMeasureScale != scale;
        if (autoMeasureScale != scale)
        {
            autoMeasureScale = scale;
            measuredAutoRows = 0;
            autoCellWidths.Clear();
        }
        int count = ItemCount;
        if (measuredAutoRows >= count && headerLimitedColumns.Count == 0) return;

        // Resolve bounded columns before creating a temporary row or applying any cell themes.
        bool needsRow = false, hasTemplate = false, checkEnds = false;
        for (int i = 0; i < Columns.Count; i++)
        {
            var column = Columns[i];
            if (!column.IsVisible || !column.Width.IsAuto) continue;
            double limit = column.MaxWidth;
            if (column.MinWidth >= limit || i < headerWidths.Length && headerWidths[i] >= limit)
            {
                headerLimitedColumns.Add(column);
                continue;
            }
            // A shorter or hidden header can expose an offscreen maximum that was skipped.
            if (headerLimitedColumns.Remove(column)) measuredAutoRows = 0;
            if (GetAutoCellWidth(column) >= limit) continue;
            if (column.CellTemplate is not null && column is AlderTableColumn
                { AutoWidthTemplate: null, AutoWidthKeySelector: null })
            {
                if (scaling && double.IsFinite(limit) && AlderTableColumn.LayoutWidth(column) >= limit &&
                    grid.Virtualized && !grid.HasItemContainers && double.IsFinite(grid.RowHeight) &&
                    RealizedCellReachesLimit(column, i, limit))
                {
                    autoCellWidths[column] = limit;
                    continue;
                }
                hasTemplate = true;
                checkEnds |= double.IsFinite(limit);
            }
            needsRow = true;
        }
        if (!needsRow)
        {
            measuredAutoRows = count;
            return;
        }
        if (measuredAutoRows >= count) return;

        // Use the native cells and their themes for natural widths, without realizing or scrolling the items panel.
        var row = new TableViewRow { Theme = ItemContainerTheme };
        LogicalChildren.Add(row);
        VisualChildren.Add(row);
        try
        {
            base.PrepareContainerForItemOverride(row, null, measuredAutoRows);
            row.ApplyTemplate();
            if (hasTemplate && count - measuredAutoRows > 64) ProbeThemeMisses.Install(row);
            if (row.FindDescendantOfType<AlderDataGridCellsPresenter>() is not { } presenter) return;

            var cells = new List<AutoCell>();
            foreach (var cell in presenter.Children.OfType<TableViewCell>())
            {
                if (cell.Column is { IsVisible: true, Width.IsAuto: true } column)
                {
                    double limit = column.MaxWidth;
                    if (!headerLimitedColumns.Contains(column) && GetAutoCellWidth(column) < limit)
                    {
                        AlderDataGridCellsPresenter.ApplyCellClasses(cell, grid, isGrid: true, fixedTableRows: false);
                        cells.Add(new AutoCell(cell, column, limit));
                        continue;
                    }
                }
                // The temporary row alone rebinds on every iteration. Keep inactive cells out of that inheritance path.
                cell.DataContext = null;
            }

            // A bounded scratch array avoids allocating or hashing strings on every row of a wide grid.
            var texts = new MeasuredText[Math.Min(cells.Count, 8)];
            bool initialized = false;
            int first = measuredAutoRows, last = count - 1;
            bool fromEnd = false;
            while (first <= last && cells.Count != 0)
            {
                // Extremes often occur at either end of sorted data. Stop only at a proven
                // width limit. Columns without a limit still see every item exactly once.
                int index = fromEnd ? last-- : first++;
                fromEnd = checkEnds && !fromEnd;
                var item = ItemsView[index];
                row.Content = item is Control ? null : item;
                row.DataContext = item is TableViewRow ownRow ? ownRow.DataContext : item;
                // Height, variant and template classes are stable for this temporary row. Refresh only
                // the item-specific state after the first binding.
                if (!initialized && item is not null)
                {
                    RefreshRow(row, item, index);
                    initialized = true;
                }
                else if (item is not null)
                    RefreshRowState(row, grid, item, index);
                double height = double.IsFinite(row.Height)
                    ? Math.Max(0, row.Height - row.BorderThickness.Top - row.BorderThickness.Bottom)
                    : double.PositiveInfinity;
                var constraint = new Size(double.PositiveInfinity, height);
                int textCount = 0;
                for (int i = cells.Count - 1; i >= 0; i--)
                {
                    var probe = cells[i];
                    if (!probe.Bind(row.DataContext)) continue;
                    var cell = probe.Cell;
                    var column = probe.Column;
                    double width = Math.Min(MeasureNaturalWidth(probe, constraint, scale, texts, ref textCount), probe.Limit);
                    if (width > GetAutoCellWidth(column)) autoCellWidths[column] = width;
                    if (width >= probe.Limit)
                    {
                        // Pin the last valid item. Assigning null would invoke a live template with a synthetic row.
                        cell.DataContext = row.DataContext;
                        cells.RemoveAt(i);
                    }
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

    private bool RealizedCellReachesLimit(TableViewColumn column, int columnIndex, double limit)
    {
        // The previous width is only a hint. Check the current binding and measure again
        // at the new DPI before skipping the offscreen pass.
        foreach (var row in GetRealizedContainers())
        {
            int index = IndexFromContainer(row);
            if (index < 0 || index >= ItemCount || row is not TableViewRow item ||
                !ReferenceEquals(row.DataContext, ItemsView[index]) ||
                row.FindDescendantOfType<AlderDataGridCellsPresenter>() is not { } presenter ||
                columnIndex >= presenter.Children.Count ||
                presenter.Children[columnIndex] is not TableViewCell { IsVisible: true } cell ||
                cell.Column != column || cell.ContentTemplate != column.CellTemplate ||
                !ReferenceEquals(cell.Content, row.DataContext)) continue;
            double height = item.Height - item.BorderThickness.Top - item.BorderThickness.Bottom;
            if (!(height > 0) || !double.IsFinite(height)) continue;
            cell.Measure(new Size(double.PositiveInfinity, height));
            if (cell.DesiredSize.Width >= limit) return true;
        }
        return false;
    }

    private sealed class ProbeThemeMisses : ResourceProvider
    {
        private readonly HashSet<Type> missing = [];
        public override bool HasResources => missing.Count != 0;

        public static void Install(TableViewRow row)
        {
            // Avalonia resolves implicit themes by type without a variant. Avoid repeating a
            // full application resource walk for every new primitive in a large template scan.
            var cache = new ProbeThemeMisses();
            foreach (var type in new[] { typeof(Border), typeof(StackPanel), typeof(TextBlock) })
                if (!row.TryFindResource(type, out _)) cache.missing.Add(type);
            if (!cache.HasResources) return;
            row.Resources.MergedDictionaries.Insert(0, cache);
            row.ResourcesChanged += (_, _) => cache.missing.Clear();
        }

        public override bool TryGetResource(object key, ThemeVariant? theme, out object? value)
        {
            value = null;
            return theme is null && key is Type type && missing.Contains(type);
        }
    }

    private sealed class AutoCell
    {
        public readonly TableViewCell Cell;
        public readonly TableViewColumn Column;
        public readonly double Limit;
        private readonly Func<object, object?>? keySelector;
        private readonly HashSet<object>? measured;
        private HashSet<LabelLayout>? labels;

        public AutoCell(TableViewCell cell, TableViewColumn column, double limit)
        {
            (Cell, Column, Limit) = (cell, column, limit);
            // The temporary cell already has the native row binding for a templated column.
            // Override only its presenter input, never the column or a realized cell.
            if (column is AlderTableColumn { CellTemplate: not null, AutoWidthTemplate: { } template })
                Cell.ContentTemplate = template;
            if (column is AlderTableColumn { CellTemplate: not null, AutoWidthKeySelector: { } selector })
            {
                // Opt out of inheritance before the first row update. Otherwise the factory would
                // already have run by the time we discover an equivalent cell.
                Cell.DataContext = null;
                keySelector = selector;
                measured = new();
            }
        }

        public bool Bind(object? item)
        {
            if (keySelector is null) return true;
            if (item is not null && keySelector(item) is { } key)
            {
                // An unbounded key domain must not retain the entire source during layout.
                if (measured!.Contains(key)) return false;
                if (measured.Count < 256) measured.Add(key);
            }
            Cell.DataContext = item;
            return true;
        }

        public bool AlreadyMeasured(LabelLayout layout)
        {
            // A hit has already contributed to this column's maximum. Do not retain controls or rows.
            labels ??= new();
            return labels.Count < 64 ? !labels.Add(layout) : labels.Contains(layout);
        }
    }

    private struct MeasuredText
    {
        public string Value;
        public TextMeasure Metrics;
        public double Width;
    }

    private static double MeasureNaturalWidth(AutoCell probe, Size constraint, double scale,
        MeasuredText[] texts, ref int count)
    {
        var cell = probe.Cell;
        if (cell.Presenter?.Child is TextBlock { Text: { Length: > 0 } value } &&
            PlainText(cell) is { } metrics)
        {
            for (int i = 0; i < count; i++)
            {
                ref var previous = ref texts[i];
                if (value == previous.Value && previous.Metrics == metrics) return previous.Width;
            }
            double width = SingleRunWidth(value, metrics, constraint.Height, scale) ?? MeasureCell(cell, constraint);
            if (count < texts.Length)
                texts[count++] = new MeasuredText { Value = value, Metrics = metrics, Width = width };
            return width;
        }
        // Always run the template and bind the actual row. Only skip layout once the resolved
        // primitive subtree is known to have the same size as a previous native measurement.
        if (probe.Column.CellTemplate is not null && DecoratedLabel(cell, constraint.Height) is { } label &&
            probe.AlreadyMeasured(label)) return 0;
        return MeasureCell(cell, constraint);
    }

    private readonly record struct LabelLayout(string Text, TextMeasure Metrics, double Height,
        Thickness Padding, Thickness Border, double Spacing, double MarkerWidth);

    private static LabelLayout? DecoratedLabel(TableViewCell cell, double height)
    {
        if (cell.Presenter is not { Child: { } child } presenter || !IsStandardPresenter(cell, presenter) ||
            presenter.BorderThickness != default) return null;
        Thickness padding = default, border = default;
        if (child is Border { Child: { } content } frame && frame.GetType() == typeof(Border) &&
            Standard(frame) && Container.GetSizing(frame) == ContainerSizing.Normal)
        {
            padding = frame.Padding;
            border = frame.BorderThickness;
            child = content;
        }
        double spacing = 0, markerWidth = 0;
        if (child is StackPanel { Orientation: Orientation.Horizontal, Children.Count: 2 } panel &&
            panel.GetType() == typeof(StackPanel) && Standard(panel) &&
            Container.GetSizing(panel) == ContainerSizing.Normal)
        {
            int index = panel.Children[0] is TextBlock ? 1 : 0;
            if (panel.Children[index] is not Border { Child: null } marker || marker.GetType() != typeof(Border) ||
                !marker.IsVisible || !marker.UseLayoutRounding || marker.Margin != default ||
                !double.IsFinite(marker.Width) || marker.MinWidth != 0 || !double.IsPositiveInfinity(marker.MaxWidth) ||
                Container.GetSizing(marker) != ContainerSizing.Normal) return null;
            markerWidth = marker.Width;
            spacing = panel.Spacing;
            child = panel.Children[1 - index];
        }
        if (child is not TextBlock { Text: { } value } text || Container.GetSizing(text) != ContainerSizing.Normal ||
            PlainText(text, presenter.Padding) is not { } metrics) return null;
        return new(value, metrics, height, padding, border, spacing, markerWidth);
    }

    private static double MeasureCell(TableViewCell cell, Size constraint)
    {
        LayoutHelper.InvalidateSelfAndChildrenMeasure(cell);
        cell.Measure(constraint);
        return cell.DesiredSize.Width;
    }

    private static double? SingleRunWidth(string value, TextMeasure metrics, double height, double scale)
    {
        // The same single-run boundary as RichTextPresenter. Bidi, fallback fonts, tabs and line
        // breaks require the native paragraph formatter. Shape the whole run to preserve kerning.
        if (metrics.Direction != FlowDirection.LeftToRight) return null;
        var padding = LayoutHelper.RoundLayoutThickness(metrics.Padding, scale);
        if (height <= padding.Top + padding.Bottom) return null;
        if (!FontManager.Current.TryGetGlyphTypeface(metrics.Face, out var face)) return null;
        foreach (char ch in value)
            if (ch is < ' ' or > '~' || !face.CharacterToGlyphMap.ContainsGlyph(ch)) return null;
        using var glyphs = TextShaper.Current.ShapeText(value.AsMemory(),
            new TextShaperOptions(face, metrics.Size, letterSpacing: metrics.Spacing));
        double width = 0;
        for (int i = 0; i < glyphs.Length; i++) width += glyphs[i].GlyphAdvance;
        // TextBlock rounds before the presenter adds its own rounded padding.
        return LayoutHelper.RoundLayoutValueUp(LayoutHelper.RoundLayoutValueUp(width, scale) +
            padding.Left + padding.Right, scale);
    }

    private static bool IsStandardPresenter(TableViewCell cell, ContentPresenter presenter) =>
        ReferenceEquals(presenter.GetVisualParent(), cell) && presenter.GetType() == typeof(ContentPresenter) &&
        cell.GetType() == typeof(TableViewCell) && Standard(presenter) && Standard(cell);

    private static bool Standard(Control control) => control.IsVisible && control.UseLayoutRounding &&
        control.Margin == default && double.IsNaN(control.Width) && double.IsNaN(control.Height) &&
        control.MinWidth == 0 && double.IsPositiveInfinity(control.MaxWidth) &&
        control.MinHeight == 0 && double.IsPositiveInfinity(control.MaxHeight);

    private readonly record struct TextMeasure(Typeface Face, double Size,
        double LineHeight, double Spacing, FlowDirection Direction, TextTrimming Trimming, Thickness Padding);

    private static TextMeasure? PlainText(TableViewCell cell)
    {
        // The standard cell template is a single presenter. Tree cells, custom wrappers, rich runs and
        // explicit layout constraints must all use the full visual subtree.
        if (cell.Presenter is not { Child: TextBlock text } presenter ||
            !IsStandardPresenter(cell, presenter) || presenter.BorderThickness != default) return null;
        return PlainText(text, presenter.Padding);
    }

    private static TextMeasure? PlainText(TextBlock text, Thickness padding)
    {
        if (text.GetType() != typeof(TextBlock) ||
            text.Inlines is { Count: > 0 } || text.FontFeatures is not null || text.FontVariations is not null ||
            text.TextDecorations is { Count: > 0 } ||
            text.MaxLines != 0 || text.LineSpacing != 0 || text.TextWrapping != TextWrapping.NoWrap ||
            text.Padding != default ||
            !Standard(text)) return null;
        return new(new Typeface(text.FontFamily, text.FontStyle, text.FontWeight, text.FontStretch),
            text.FontSize, text.LineHeight, text.LetterSpacing, text.FlowDirection, text.TextTrimming, padding);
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
        headerLimitedColumns.Clear();
        if (autoCellWidths.Count == 0 && OwnerTable is not AlderDataGrid) return;
        autoCellWidths.Clear();
        ColumnHeaders?.InvalidateMeasure();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        MeasuredWidth = availableSize.Width;
        // Before the scroll viewport exists, the whole table is an upper bound on its height.
        // Select the pool now when overflow is certain, avoiding a second set of initial row containers.
        if (OwnerTable is AlderDataGrid && !Classes.Contains("fixed-rows") && double.IsFinite(availableSize.Height))
            UpdateRowPanel(availableSize.Height);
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
        RefreshRowState(container, table, item, index);
        if (table is AlderDataGrid) container.Classes.Set("data-grid-row", true);
        double height = table is AlderDataGrid { Virtualized: false } ? double.NaN : table.RowHeight;
        if (table is AlderDataGrid || double.IsFinite(height)) container.Height = height;
        container.MinHeight = double.IsNaN(height) ? table.MinRowHeight : Math.Min(table.MinRowHeight, height);
        container.Classes.Set("secondary", Variant == TableVariant.Secondary);
    }

    private void RefreshRowState(Control container, AlderTable table, object item, int index)
    {
        container.IsEnabled = !table.IsRowDisabled(item);
        if (table is AlderDataGrid grid) grid.UpdateReorderRow(container, item);
        container.Classes.Set("last-row", Variant == TableVariant.Primary && index == ItemCount - 1);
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
        if (change.Property == ShowColumnHeadersProperty)
        {
            if (Scroll is ScrollViewer scroll)
                scroll.Classes.Set("without-column-headers", !ShowColumnHeaders);
            if (UsesContentSizedColumns) ColumnHeaders?.InvalidateMeasure();
        }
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
