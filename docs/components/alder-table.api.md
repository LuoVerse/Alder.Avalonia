# AlderTable

**English** · [简体中文](alder-table.api.zh-CN.md)

Use a table for records that users compare by column, with optional keyed selection and sorting. Use `AlderListView` for free-form row layouts or `AlderDataGrid` for pinned columns, command-driven reordering, or server-side sorting.

[Tables.axaml](../../src/Alder.Avalonia/Themes/Tables.axaml) · [Template contexts and commands](../guides/template-bindings.md)

## Minimal integration

Load `AlderTheme` and declare `alder`, the ViewModel and `x:DataType` in the containing view.

~~~xml
<alder:AlderTable Height="240" ItemsSource="{CompiledBinding VisibleRows}"
                  RowKeySelector="{CompiledBinding RowKey}" SelectionMode="Multiple"
                  SelectedKeys="{CompiledBinding SelectedKeys, Mode=TwoWay}">
  <alder:AlderTableColumn Key="title" Header="Work item" Width="Auto"
                         x:DataType="vm:WorkItem" Binding="{CompiledBinding Title}" />
</alder:AlderTable>
~~~

Use a row type such as `WorkItem(int Id, string Title)`, `RowKey` of type `Func<object, object>`, and `SelectedKeys` as a notifying `IReadOnlyCollection<object>?`. Restore keys with their original types.

## Common API

Defaults are the registered values before themes, styles, or bindings override them.

| Member | Type | Default | Integration |
| --- | --- | --- | --- |
| `ItemsSource` | `IEnumerable?` | `null` | Supply the current results from the ViewModel. |
| `RowKeySelector` | `Func<object, object>?` | `null` | Supply unique, stable keys; otherwise the item itself is used. |
| `SelectedKeys` | `IReadOnlyCollection<object>?` | `null` | TwoWay by default. |
| `SelectionMode` / `ShowSelectionCheckboxes` | `TableSelectionMode` / `bool` | `None` / `false` | Set Single or Multiple; enable checkboxes as needed. |
| `SortDescriptor` / `SortChangedCommand` | `AlderTableSort?` / `ICommand?` | `null` / `null` | SortDescriptor defaults to TwoWay. The command receives the sort descriptor. |
| `RowHeight` / `MinRowHeight` | `double` | `NaN` / `45` | Allow natural row height, or provide a positive fixed height. |
| `VisibleRowCount` | `int` | `read-only` | Count of flattened visible rows, including rows outside the viewport. |

For a review checklist, keep completion on each business record. In the column’s `CellTemplate`, bind `AlderCheckBox.IsChecked` or `AlderSwitch.IsChecked` two-way to a notifying row property and count the unfinished records. Use the table’s `SelectedKeys` for row selection and bulk commands. Verify that arrow navigation preserves the count and that toggling the checkbox with Space or a pointer updates it. [AXAML](../../samples/Alder.Avalonia.Scenarios/Views/EditableGridView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/EditableGridViewModel.cs)

Set `Width="Auto"` to fit the header and measured row content. Both are centered by default with 6 DIP of padding on each side. You can set `MinWidth`, `MaxWidth`, and `HorizontalContentAlignment` per column. [Column sizing](../guides/data-controls.md#column-sizing)

With a fixed `RowHeight` and a scrollable viewport, AlderTable rebinds visible row containers in place while scrolling. Paged records remain supplied by the host through `ItemsSource`.

## Verify

Give the table finite height. Test scrolling, hidden or removed selections, sorting, and policy for filtered-out keys before exposing bulk actions.

[AXAML](../../samples/Alder.Avalonia.Scenarios/Views/WorkItemsView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/WorkItemsViewModel.cs) · [Gallery](../../samples/Alder.Avalonia.Gallery/Views/TableExample.axaml) · [API source](../../src/Alder.Avalonia/Controls/DataDisplay/AlderTable.cs)

[Complete properties, events and command arguments](generated/alder-table.api.md) · [Appearance and motion](generated/alder-table.api.md#appearance-and-motion--外观与动效)
