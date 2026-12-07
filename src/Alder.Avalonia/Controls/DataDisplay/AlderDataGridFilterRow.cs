using Avalonia;
using Avalonia.Automation;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

internal sealed class AlderDataGridFilterRow : Panel
{
    internal const double RowHeight = 38;
    private sealed record Cell(TableViewColumn Column, Border Slot, Control? Editor);

    private readonly List<Cell> cells = [];
    private AlderDataGrid? grid;
    private bool synchronizing;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        grid = this.FindAncestorOfType<AlderDataGrid>();
        grid?.SetFilterRow(this);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        grid?.SetFilterRow(null);
        grid = null;
        base.OnDetachedFromVisualTree(e);
    }

    internal void Refresh()
    {
        foreach (var cell in cells)
        {
            if (cell.Editor is AlderSearchField search) search.PropertyChanged -= OnSearchChanged;
            if (cell.Editor is AlderSelect select) select.SelectionChanged -= OnChoicesChanged;
        }
        cells.Clear();
        Children.Clear();
        IsVisible = grid is { ShowFilterRow: true, ShowColumnHeaders: true };
        if (!IsVisible || grid?.FilterColumns is not { } columns) return;

        foreach (var column in columns)
        {
            var editor = column is AlderTableColumn definition && grid.CanFilter(definition)
                ? CreateEditor(definition)
                : null;
            // Retain a slot for generated and unfiltered columns so the same layout can arrange both rows.
            var slot = new Border
            {
                Padding = new Thickness(4),
                Child = editor,
                ClipToBounds = true,
                IsHitTestVisible = editor is not null,
                IsVisible = column.IsVisible
            };
            cells.Add(new Cell(column, slot, editor));
            Children.Add(slot);
            if (editor is AlderSearchField search) search.PropertyChanged += OnSearchChanged;
            if (editor is AlderSelect select) select.SelectionChanged += OnChoicesChanged;
        }
        SynchronizeEditors();
    }

    internal void UpdateColumnLayout()
    {
        foreach (var cell in cells)
        {
            cell.Slot.IsVisible = cell.Column.IsVisible;
            if (cell is { Column: AlderTableColumn column, Editor: AlderSelect select })
                select.DropDownHorizontalAlignment = DropDownAlignment(column);
        }
    }

    private Control CreateEditor(AlderTableColumn column)
    {
        Control editor;
        if (column.FilterKind == DataGridFilterKind.Text)
        {
            var search = new AlderSearchField();
            search[!ThemeProperty] = new DynamicResourceExtension("AlderDataGridTextFilterTheme");
            if (column.FilterPlaceholder is { } placeholder) search.PlaceholderText = placeholder;
            editor = search;
        }
        else
        {
            var select = new AlderSelect
            {
                DropDownHorizontalAlignment = DropDownAlignment(column),
                DropDownListThemeKey = "AlderDataGridChoiceFilterListTheme",
                SelectionCountFormatKey = "AlderText.DataGridFilterSelectedCount",
                SelectionMode = SelectionMode.Multiple,
                ItemsSource = column.FilterOptions,
                TextSelector = item => (item as AlderDataGridFilterOption)?.Label
            };
            select[!ThemeProperty] = new DynamicResourceExtension("AlderDataGridChoiceFilterTheme");
            if (column.FilterPlaceholder is { } placeholder) select.PlaceholderText = placeholder;
            editor = select;
        }
        AutomationProperties.SetName(editor, column.Header as string ?? column.Key);
        return editor;
    }

    private static HorizontalAlignment DropDownAlignment(AlderTableColumn column) =>
        column.Pin == TableColumnPin.End ? HorizontalAlignment.Right : HorizontalAlignment.Left;

    internal void SynchronizeEditors()
    {
        if (grid is not { } owner) return;
        synchronizing = true;
        try
        {
            foreach (var cell in cells)
            {
                if (cell is not { Column: AlderTableColumn column, Editor: { } editor }) continue;
                bool active = owner.TryGetFilter(column, out var value);
                if (editor is AlderSearchField search)
                {
                    string text = active ? value as string ?? "" : "";
                    if (search.Text != text) search.Text = text;
                }
                else if (editor is AlderSelect select)
                {
                    select.Classes.Set("active", active);
                    var selected = active ? AlderDataGrid.ChoiceValues(value).ToHashSet() : null;
                    var options = select.ItemsView.OfType<AlderDataGridFilterOption>()
                        .Where(option => selected?.Contains(option.Value) == true).ToHashSet();
                    var current = select.SelectedItems?.OfType<AlderDataGridFilterOption>() ?? [];
                    if (!options.SetEquals(current))
                        select.SelectedItems = new AvaloniaList<AlderDataGridFilterOption>(options);
                }
            }
        }
        finally { synchronizing = false; }
    }

    private void OnSearchChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (!synchronizing && change.Property == AlderSearchField.TextProperty &&
            grid is { } owner && sender is AlderSearchField search &&
            cells.Find(cell => ReferenceEquals(cell.Editor, search))?.Column is AlderTableColumn column)
        {
            owner.UpdateColumnFilter(column, !string.IsNullOrWhiteSpace(search.Text), search.Text);
        }
    }

    private void OnChoicesChanged(object? sender, SelectionChangedEventArgs change)
    {
        if (synchronizing || !ReferenceEquals(sender, change.Source) || grid is not { } owner ||
            sender is not AlderSelect select ||
            cells.Find(cell => ReferenceEquals(cell.Editor, select))?.Column is not AlderTableColumn column) return;

        var values = select.SelectedItems!.OfType<AlderDataGridFilterOption>().Select(option => option.Value).ToArray();
        owner.UpdateColumnFilter(column, values.Length > 0, Array.AsReadOnly(values));
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        MeasureCells();
        return new Size(0, RowHeight);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        // Column widths can change during the heading's arrange pass, including star and auto sizing.
        MeasureCells();
        grid?.GetColumnLayout()?.Arrange(Children, finalSize.Height, header: true);
        return finalSize;
    }

    private void MeasureCells()
    {
        foreach (var cell in cells)
        {
            double width = AlderTableColumn.LayoutWidth(cell.Column);
            cell.Slot.Measure(new Size(double.IsFinite(width) ? Math.Max(0, width) : 0, RowHeight));
        }
    }
}
