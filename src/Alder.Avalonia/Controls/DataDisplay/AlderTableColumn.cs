using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace Alder.Avalonia.Controls;

/// <summary>Specifies whether a column scrolls or stays pinned at a logical edge.</summary>
public enum TableColumnPin
{
    /// <summary>Lets the column scroll horizontally with the table.</summary>
    None,
    /// <summary>Pins the column to the logical leading edge.</summary>
    Start,
    /// <summary>Pins the column to the logical trailing edge.</summary>
    End
}
/// <summary>Specifies the direction in which a table column is ordered.</summary>
public enum TableSortDirection
{
    /// <summary>Orders values from lowest to highest.</summary>
    Ascending,
    /// <summary>Orders values from highest to lowest.</summary>
    Descending
}
/// <summary>Identifies the column and direction of the current sort.</summary>
/// <param name="ColumnKey">The key of the sorted column.</param>
/// <param name="Direction">The active sort direction.</param>
public sealed record AlderTableSort(string ColumnKey, TableSortDirection Direction);

/// <summary>A typed-binding column with an optional sort key and local comparison.</summary>
/// <remarks>Auto width fits the header and measured row content. AlderDataGrid measures all rows in its current view, including rows outside the viewport. The requested Width stays Auto while ActualWidth describes the layout.</remarks>
public sealed partial class AlderTableColumn : TableViewColumn
{
    static AlderTableColumn() =>
        HorizontalContentAlignmentProperty.OverrideDefaultValue<AlderTableColumn>(global::Avalonia.Layout.HorizontalAlignment.Center);

    /// <summary>Identifies the <see cref="ActualWidth"/> Avalonia property.</summary>
    public new static readonly DirectProperty<AlderTableColumn, double> ActualWidthProperty =
        TableViewColumn.ActualWidthProperty.AddOwner<AlderTableColumn>(column => column.ActualWidth);
    private double? arrangedWidth;

    /// <summary>The width resolved by the current table layout, in device-independent pixels.</summary>
    public new double ActualWidth => arrangedWidth ?? base.ActualWidth;

    internal bool SetArrangedWidth(double? width)
    {
        double previous = ActualWidth;
        arrangedWidth = width;
        double current = ActualWidth;
        if (previous.Equals(current)) return false;
        RaisePropertyChanged(ActualWidthProperty, previous, current);
        return true;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TableViewProperty && TableView is null) SetArrangedWidth(null);
    }

    internal static double LayoutWidth(TableViewColumn column) =>
        column is AlderTableColumn definition ? definition.ActualWidth : column.ActualWidth;

    /// <summary>Identifies the <see cref="Pin"/> Avalonia property.</summary>
    public static readonly StyledProperty<TableColumnPin> PinProperty =
        AvaloniaProperty.Register<AlderTableColumn, TableColumnPin>(nameof(Pin));
    /// <summary>Identifies the <see cref="Key"/> Avalonia property.</summary>
    public static readonly StyledProperty<string?> KeyProperty =
        AvaloniaProperty.Register<AlderTableColumn, string?>(nameof(Key));
    /// <summary>Identifies the <see cref="CanSort"/> Avalonia property.</summary>
    public static readonly StyledProperty<bool> CanSortProperty =
        AvaloniaProperty.Register<AlderTableColumn, bool>(nameof(CanSort));
    /// <summary>Identifies the <see cref="SortComparison"/> Avalonia property.</summary>
    public static readonly StyledProperty<Comparison<object>?> SortComparisonProperty =
        AvaloniaProperty.Register<AlderTableColumn, Comparison<object>?>(nameof(SortComparison));
    /// <summary>Identifies the <see cref="SortDirection"/> Avalonia property.</summary>
    public static readonly DirectProperty<AlderTableColumn, TableSortDirection?> SortDirectionProperty =
        AvaloniaProperty.RegisterDirect<AlderTableColumn, TableSortDirection?>(nameof(SortDirection), column => column.SortDirection);

    /// <summary>Fixes this column to a logical edge when displayed in an AlderDataGrid.</summary>
    public TableColumnPin Pin { get => GetValue(PinProperty); set => SetValue(PinProperty, value); }
    /// <summary>The stable key used to identify this column in sort and tree configuration.</summary>
    public string? Key { get => GetValue(KeyProperty); set => SetValue(KeyProperty, value); }
    /// <summary>Whether the header can request a sort on this column.</summary>
    public bool CanSort { get => GetValue(CanSortProperty); set => SetValue(CanSortProperty, value); }
    /// <summary>An optional comparison function for ordering rows by this column.</summary>
    public Comparison<object>? SortComparison { get => GetValue(SortComparisonProperty); set => SetValue(SortComparisonProperty, value); }
    /// <summary>The active direction displayed by this column's header, or null for an unsorted column.</summary>
    public TableSortDirection? SortDirection { get => field; internal set => SetAndRaise(SortDirectionProperty, ref field, value); }

    /// <summary>Marks this as a row-action column and excludes it from AlderDataGrid filtering.</summary>
    [GeneratedStyledProperty] public partial bool IsActionColumn { get; set; }

    /// <summary>The editor to display for this column in an AlderDataGrid filter row.</summary>
    [GeneratedStyledProperty] public partial DataGridFilterKind FilterKind { get; set; }

    /// <summary>Extracts this column's value from a row when the grid filters locally.</summary>
    [GeneratedStyledProperty] public partial Func<object, object?>? FilterValueSelector { get; set; }

    /// <summary>Optional width-equivalence key for an Auto column with a CellTemplate in AlderDataGrid.</summary>
    /// <remarks>Equal non-null keys must give the same natural cell width, including formatting and icons.
    /// Return null for rows that need individual measurement. Keys are scoped to one column and measurement pass.</remarks>
    [GeneratedStyledProperty] public partial Func<object, object?>? AutoWidthKeySelector { get; set; }

    /// <summary>Optional template used only to measure Auto width for templated AlderDataGrid cells.</summary>
    /// <remarks>Use a recyclable template with the same natural width as CellTemplate for every row.
    /// Visible cells always use CellTemplate. The default is null, which measures CellTemplate itself.</remarks>
    [GeneratedStyledProperty] public partial IDataTemplate? AutoWidthTemplate { get; set; }

    /// <summary>The values and labels offered by a choice filter, in display order.</summary>
    [GeneratedStyledProperty] public partial IReadOnlyList<AlderDataGridFilterOption>? FilterOptions { get; set; }

    /// <summary>The placeholder shown when this column has no search text or checked options.</summary>
    [GeneratedStyledProperty] public partial string? FilterPlaceholder { get; set; }

    internal bool CanInvokeSort => CanSort && !string.IsNullOrEmpty(Key);
}
