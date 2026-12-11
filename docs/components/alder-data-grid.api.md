# AlderDataGrid

**English** · [简体中文](alder-data-grid.api.zh-CN.md)

Use `AlderDataGrid` for pinned columns, command-driven drag reordering, external sorting, or explicit virtualization control. It shares columns and keyed selection with `AlderTable`.

[Tables.axaml](../../src/Alder.Avalonia/Themes/Tables.axaml) · [Template contexts and commands](../guides/template-bindings.md)

## Minimal integration

Load `AlderTheme` and declare `alder`, the ViewModel and `x:DataType` in the containing view.

~~~xml
<alder:AlderDataGrid Height="300" RowHeight="40" SortMode="External"
                     ItemsSource="{CompiledBinding Rows}"
                     SortDescriptor="{CompiledBinding Sort, Mode=TwoWay}"
                     SortChangedCommand="{CompiledBinding SortCommand}">
  <alder:AlderTableColumn Key="title" Header="Work item" Width="180" Pin="Start"
                         CanSort="True" x:DataType="vm:WorkItem"
                         Binding="{CompiledBinding Title}" />
  <alder:AlderTableColumn Key="description" Header="Description" Width="Auto"
                         x:DataType="vm:WorkItem" Binding="{CompiledBinding Description}" />
</alder:AlderDataGrid>
~~~

Provide `Rows` and notifying `AlderTableSort? Sort`. `SortCommand` takes the requested sort descriptor and replaces the result set. The app owns sorting and reordering when those commands are supplied.

## Common API

Defaults are the registered values before themes, styles, or bindings override them.

| Member | Type | Default | Integration |
| --- | --- | --- | --- |
| `Virtualized` | `bool` | `true` | Keep the grid in a bounded scroll viewport. |
| `HeadingHeight` / `RowHeight` | `double` | `36` / `NaN` | Set fixed row height only when row content fits it. |
| `SortMode` | `DataGridSortMode` | `Local` | Use External to let the host query on sort changes. |
| `PinSelectionColumn` | `bool` | `true` | Pins the generated selection column. |
| `AlderTableColumn.Pin` | `TableColumnPin` | `None` | Use Start or End to pin a column at a logical edge. |
| `CanReorderRows` / `ReorderCommand` | `bool` / `ICommand?` | `false` / `null` | Command receives DataGridReorderRequest; apply the move to the current business collection. |

For a review checklist, keep completion on each business record. In the column’s `CellTemplate`, bind `AlderCheckBox.IsChecked` or `AlderSwitch.IsChecked` two-way to a notifying row property and count the unfinished records. Use the table’s `SelectedKeys` for row selection and bulk commands. Verify that arrow navigation preserves the count and that toggling the checkbox with Space or a pointer updates it. [AXAML](../../samples/Alder.Avalonia.Scenarios/Views/EditableGridView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/EditableGridViewModel.cs)

`Width="Auto"` uses the header and the widest cell in the current loaded view, bounded by `MinWidth` and `MaxWidth`. It measures rows outside the viewport during the initial layout and updates widths when the row collection changes. Scroll horizontally when the columns exceed the viewport. Headers and ordinary data cells center by default with 6 DIP padding per side. [Column sizing](../guides/data-controls.md#column-sizing)

A fixed `RowHeight` with `Virtualized="True"` lets a scrollable grid rebind its visible row containers in place. Auto sizing measures cell content using a temporary row, while the visible rows continue to use the virtualizing panel.

## Header filters

Set `ShowFilterRow` and give each filterable column a unique `Key` and a `FilterKind`. `Text` matches a substring in that column with `StringComparison.OrdinalIgnoreCase` as you type. `Choice` shows a checkbox list and matches any checked value. Use `AlderDataGridFilterOption` to provide each distinct value and its display label. `FilterPlaceholder` sets the search hint or the caption when no options are checked.

For local filtering, bind each column's `FilterValueSelector` to a function that extracts that column's value from a row. Active column conditions combine with AND and run before local sorting. In a tree, excluding a parent hides its branch. Row reordering pauses while filters are active.

Set `IsActionColumn="True"` on columns whose `CellTemplate` supplies row actions. The filter row leaves an empty slot for an action column and excludes that column from filtering. Marking a column as an action column at runtime clears its existing condition. Published filter snapshots exclude action columns.

For server paging, set `FilterMode="External"` and handle `FilterChangedCommand`. The command receives a read-only snapshot keyed by column key. A text filter stores a string and a choice filter stores an `IReadOnlyList<object?>` of checked values. Unchecking the last option removes the column's condition. Query using the snapshot and replace `ItemsSource` with the resulting page. Discard responses from superseded queries. Bind `Filters` two-way to restore conditions and use `ClearFilters()` to clear them. [Gallery example](../../samples/Alder.Avalonia.Gallery/Views/DataGridExample.axaml)

## Verify

Verify the grid scrolls internally, sort requests reach the host, and selection remains attached to original business keys after refresh. Test drag cancellation and the active-sort reorder policy.

For an Auto column, put the widest value in a row below the viewport. Check that the initial `ActualWidth` fits it, then scroll to that row and check that the width stays the same.

Use bounded widths for pinned columns and count the pinned selection column in the width budget. The grid falls back to normal scrolling when pinned columns leave too little room for a scrollable center. Verify horizontal scrolling at the minimum viewport. With selection checkboxes, also test whether Tab gets beyond the select-all header. [Keyboard entry and compact detail patterns](../guides/data-controls.md#keyboard-access-and-compact-details)

[Table API](../../docs/components/alder-table.api.md) · [Gallery](../../samples/Alder.Avalonia.Gallery/Views/DataGridExample.axaml) · [ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/DataGridViewModel.cs) · [API source](../../src/Alder.Avalonia/Controls/DataDisplay/AlderDataGrid.cs)

[Editable grid / 可编辑表格 AXAML](../../samples/Alder.Avalonia.Scenarios/Views/EditableGridView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/EditableGridViewModel.cs) · [Run / 运行](../../samples/Alder.Avalonia.Scenarios/README.md)

[Complete properties, events and command arguments](generated/alder-data-grid.api.md) · [Appearance and motion](generated/alder-data-grid.api.md#appearance-and-motion--外观与动效)
