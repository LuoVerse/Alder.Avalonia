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

`Width="Auto"` uses the header and measured row content and respects `MinWidth` and `MaxWidth`. Scroll horizontally when the columns exceed the viewport. Headers and ordinary data cells center by default with 6 DIP padding per side. [Column sizing](../guides/data-controls.md#column-sizing)

A fixed `RowHeight` with `Virtualized="True"` lets a scrollable grid rebind its visible row containers in place. Auto columns still measure every realized row, including content outside the horizontal viewport.

## Verify

Verify the grid scrolls internally, sort requests reach the host, and selection remains attached to original business keys after refresh. Test drag cancellation and the active-sort reorder policy.

Use bounded widths for pinned columns and count the pinned selection column in the width budget. The grid falls back to normal scrolling when pinned columns leave too little room for a scrollable center. Verify horizontal scrolling at the minimum viewport. With selection checkboxes, also test whether Tab gets beyond the select-all header. [Keyboard entry and compact detail patterns](../guides/data-controls.md#keyboard-access-and-compact-details)

[Table API](../../docs/components/alder-table.api.md) · [Gallery](../../samples/Alder.Avalonia.Gallery/Views/DataGridExample.axaml) · [ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/DataGridViewModel.cs) · [API source](../../src/Alder.Avalonia/Controls/DataDisplay/AlderDataGrid.cs)

[Editable grid / 可编辑表格 AXAML](../../samples/Alder.Avalonia.Scenarios/Views/EditableGridView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/EditableGridViewModel.cs) · [Run / 运行](../../samples/Alder.Avalonia.Scenarios/README.md)

[Complete properties, events and command arguments](generated/alder-data-grid.api.md) · [Appearance and motion](generated/alder-data-grid.api.md#appearance-and-motion--外观与动效)
