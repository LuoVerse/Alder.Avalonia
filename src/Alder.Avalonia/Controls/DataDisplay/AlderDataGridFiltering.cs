using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;

namespace Alder.Avalonia.Controls;

/// <summary>Determines how the filter row edits a column's filter.</summary>
public enum DataGridFilterKind
{
    /// <summary>The column has no filter editor.</summary>
    None,
    /// <summary>Matches a substring in the column value using <see cref="StringComparison.OrdinalIgnoreCase"/>.</summary>
    Text,
    /// <summary>Matches any of the checked values for this column.</summary>
    Choice
}

/// <summary>Determines whether the control or its caller filters the rows.</summary>
public enum DataGridFilterMode
{
    /// <summary>Filters the supplied items before applying local sort.</summary>
    Local,
    /// <summary>Leaves the supplied items intact for a caller that filters the data source.</summary>
    External
}

/// <summary>A choice presented in a data grid column filter.</summary>
/// <param name="Value">The value to use in a filter snapshot and to match against the row.</param>
/// <param name="Label">The caption displayed in the filter editor.</param>
public sealed record AlderDataGridFilterOption(object? Value, string Label);

public sealed partial class AlderDataGrid
{
    /// <summary>Shows filter editors in a row immediately beneath the column headings.</summary>
    [GeneratedStyledProperty] public partial bool ShowFilterRow { get; set; }

    /// <summary>Determines whether filters are applied locally or handled by the caller.</summary>
    [GeneratedStyledProperty] public partial DataGridFilterMode FilterMode { get; set; }

    /// <summary>The current filter snapshot keyed by column key. Text filters use strings and choice filters use read-only lists of values.</summary>
    [GeneratedStyledProperty(DefaultBindingMode = BindingMode.TwoWay)]
    public partial IReadOnlyDictionary<string, object?>? Filters { get; set; }

    /// <summary>Receives a filter snapshot when the grid edits or clears a filter condition.</summary>
    [GeneratedStyledProperty] public partial ICommand? FilterChangedCommand { get; set; }

    /// <summary>Identifies the <see cref="HasActiveFilters"/> Avalonia property.</summary>
    public static readonly DirectProperty<AlderDataGrid, bool> HasActiveFiltersProperty =
        AvaloniaProperty.RegisterDirect<AlderDataGrid, bool>(nameof(HasActiveFilters), grid => grid.HasActiveFilters);

    /// <summary>Whether any configured column currently has an active filter.</summary>
    public bool HasActiveFilters { get => field; private set => SetAndRaise(HasActiveFiltersProperty, ref field, value); }

    internal static readonly DirectProperty<AlderDataGrid, Thickness> FilterHeaderMarginProperty =
        AvaloniaProperty.RegisterDirect<AlderDataGrid, Thickness>(nameof(FilterHeaderMargin), grid => grid.FilterHeaderMargin);

    internal Thickness FilterHeaderMargin { get => field; private set => SetAndRaise(FilterHeaderMarginProperty, ref field, value); }
    internal IReadOnlyList<TableViewColumn>? FilterColumns => NativeView?.Columns;
    private AlderDataGridFilterRow? filterRow;
    private double measuredHeadingHeight;

    /// <summary>Clears all column filters and notifies the filter change command when the snapshot changes.</summary>
    public void ClearFilters()
    {
        if (Filters is { Count: > 0 }) PublishFilters(new Dictionary<string, object?>());
    }

    internal void SetFilterRow(AlderDataGridFilterRow? row)
    {
        filterRow = row;
        row?.Refresh();
        UpdateFilterHeaderMargin();
    }

    private void UpdateFilterHeaderMargin() =>
        FilterHeaderMargin = new Thickness(0, Math.Max(HeadingHeight, measuredHeadingHeight) + AlderDataGridFilterRow.RowHeight, 0, 0);

    internal bool CanFilter(AlderTableColumn column) =>
        !column.IsActionColumn && !string.IsNullOrEmpty(column.Key) && column.FilterKind != DataGridFilterKind.None &&
        (FilterMode == DataGridFilterMode.External || column.FilterValueSelector is not null);

    internal bool TryGetFilter(AlderTableColumn column, out object? value)
    {
        value = null;
        if (!CanFilter(column) || Filters?.TryGetValue(column.Key!, out value) != true) return false;
        return column.FilterKind == DataGridFilterKind.Choice
            ? value is not IReadOnlyList<object?> { Count: 0 }
            : value is string text && !string.IsNullOrWhiteSpace(text);
    }

    // A scalar in a previously saved snapshot represents one checked option.
    internal static IReadOnlyList<object?> ChoiceValues(object? value) => value as IReadOnlyList<object?> ?? [value];

    internal void UpdateColumnFilter(AlderTableColumn column, bool active, object? value)
    {
        if (!CanFilter(column) || column.Key is not { } key) return;
        bool exists = Filters?.ContainsKey(key) == true;
        if (!active && !exists || active && exists && Equals(Filters![key], value)) return;
        var next = Filters is { } current ? new Dictionary<string, object?>(current, StringComparer.Ordinal) : new(StringComparer.Ordinal);
        if (active) next[key] = value;
        else next.Remove(key);
        PublishFilters(next);
    }

    private void PublishFilters(Dictionary<string, object?> values)
    {
        foreach (var column in Columns)
            if (column is { IsActionColumn: true, Key: { } key })
                values.Remove(key);

        var snapshot = new ReadOnlyDictionary<string, object?>(values);
        SetCurrentValue(FiltersProperty, snapshot);
        if (FilterChangedCommand?.CanExecute(snapshot) == true) FilterChangedCommand.Execute(snapshot);
    }

    private void RefreshFilterState()
    {
        HasActiveFilters = Columns.Any(column => TryGetFilter(column, out _));
        CancelReorder();
        CancelRowReorderMotion();
    }

    private void OnFilterPropertyChanged(AvaloniaProperty property)
    {
        if (property == ShowFilterRowProperty || property == ShowColumnHeadersProperty)
            filterRow?.Refresh();
        if (property == FiltersProperty || property == FilterModeProperty)
        {
            RefreshFilterState();
            if (property == FilterModeProperty)
                filterRow?.Refresh();
            else
                filterRow?.SynchronizeEditors();
            if (FilterMode == DataGridFilterMode.Local || property == FilterModeProperty) RebuildRows();
        }
    }

    private void OnFilterColumnChanged(AvaloniaPropertyChangedEventArgs change)
    {
        var property = change.Property;
        if (property == AlderTableColumn.IsActionColumnProperty)
        {
            if (change.Sender is AlderTableColumn { Key: { } key } && Filters is { } current && current.ContainsKey(key))
            {
                var next = new Dictionary<string, object?>(current, StringComparer.Ordinal);
                next.Remove(key);
                PublishFilters(next);
            }
            filterRow?.Refresh();
            return;
        }

        if (property == TableViewColumn.IsVisibleProperty || property == AlderTableColumn.PinProperty)
            filterRow?.UpdateColumnLayout();
        if (property == AlderTableColumn.FilterKindProperty || property == AlderTableColumn.FilterOptionsProperty ||
            property == AlderTableColumn.FilterValueSelectorProperty || property == AlderTableColumn.FilterPlaceholderProperty ||
            property == AlderTableColumn.KeyProperty || property == TableViewColumn.HeaderProperty)
        {
            if (property == AlderTableColumn.FilterKindProperty || property == AlderTableColumn.FilterValueSelectorProperty ||
                property == AlderTableColumn.KeyProperty)
            {
                RefreshFilterState();
                if (property != AlderTableColumn.KeyProperty) RebuildRows();
            }
            filterRow?.Refresh();
        }
    }

    private protected override Predicate<object>? CreateRowFilter()
    {
        if (FilterMode != DataGridFilterMode.Local || !HasActiveFilters) return null;
        var culture = CultureInfo.CurrentCulture;
        var predicates = new List<Predicate<object>>();
        foreach (var column in Columns)
        {
            if (column.FilterValueSelector is not { } select || !TryGetFilter(column, out var value)) continue;
            if (column.FilterKind == DataGridFilterKind.Text && value is string text)
            {
                string search = text.Trim();
                predicates.Add(row =>
                {
                    var selected = select(row);
                    string? caption = selected as string ?? Convert.ToString(selected, culture);
                    return caption?.Contains(search, StringComparison.OrdinalIgnoreCase) == true;
                });
            }
            else
            {
                var values = ChoiceValues(value).ToHashSet();
                predicates.Add(row => values.Contains(select(row)));
            }
        }
        return row => predicates.TrueForAll(predicate => predicate(row));
    }
}
