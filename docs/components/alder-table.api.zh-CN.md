# AlderTable

[English](alder-table.api.md) · **简体中文**

用于按列比较记录，并按需启用按键选中与排序。每行需要自由布局时用 `AlderListView`；固定列、命令驱动重排或服务端排序用 `AlderDataGrid`。

[Tables.axaml](../../src/Alder.Avalonia/Themes/Tables.axaml) · [模板上下文与命令](../guides/template-bindings.zh-CN.md)

## 最小接入

外层视图应已加载 `AlderTheme`，并声明 `alder`、相应的 ViewModel 与 `x:DataType`。

~~~xml
<alder:AlderTable Height="240" ItemsSource="{CompiledBinding VisibleRows}"
                  RowKeySelector="{CompiledBinding RowKey}" SelectionMode="Multiple"
                  SelectedKeys="{CompiledBinding SelectedKeys, Mode=TwoWay}">
  <alder:AlderTableColumn Key="title" Header="Work item" Width="Auto"
                         x:DataType="vm:WorkItem" Binding="{CompiledBinding Title}" />
</alder:AlderTable>
~~~

行对象可用 `WorkItem(int Id, string Title)`，`RowKey` 为 `Func<object, object>`，`SelectedKeys` 为可通知的 `IReadOnlyCollection<object>?`。恢复时保留键的原类型。

## 常用 API

默认值来自属性注册，主题、样式和绑定可覆盖。

| 成员 | 类型 | 默认 | 接入 |
| --- | --- | --- | --- |
| `ItemsSource` | `IEnumerable?` | `null` | 提供当前结果集。 |
| `RowKeySelector` | `Func<object, object>?` | `null` | 提供唯一稳定键，省略时使用对象本身。 |
| `SelectedKeys` | `IReadOnlyCollection<object>?` | `null` | 默认双向。 |
| `SelectionMode` / `ShowSelectionCheckboxes` | `TableSelectionMode` / `bool` | `None` / `false` | 选择 Single 或 Multiple，按需显示复选框。 |
| `SortDescriptor` / `SortChangedCommand` | `AlderTableSort?` / `ICommand?` | `null` / `null` | 排序描述默认双向，命令接收该描述。 |
| `RowHeight` / `MinRowHeight` | `double` | `NaN` / `45` | 使用自然行高，或设置正数固定行高。 |
| `VisibleRowCount` | `int` | `read-only` | 展开后的总行数，包含视口之外的行。 |

复核清单中的“已完成”属于业务记录。在列的 `CellTemplate` 中把 `AlderCheckBox.IsChecked` 或 `AlderSwitch.IsChecked` 双向绑定到行模型的布尔字段，从这些字段统计剩余数。表格的 `SelectedKeys` 用于选中记录和批量操作。验收时单独按方向键移动焦点，再用空格或鼠标切换复选框，只有实际修改字段才应改变计数。 [AXAML](../../samples/Alder.Avalonia.Scenarios/Views/EditableGridView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/EditableGridViewModel.cs)

使用 `Width="Auto"` 按表头和已测量的行内容调整列宽。表头和普通单元格默认居中，左右各留 6 DIP。每列可单独设置 `MinWidth`、`MaxWidth` 和 `HorizontalContentAlignment`。[列宽与对齐](../guides/data-controls.zh-CN.md#列宽与对齐)

设置固定 `RowHeight` 且内容超出视口时，AlderTable 滚动时会在原位复用行容器。分页数据由宿主通过 `ItemsSource` 提供。

## 验证

给表格有限高度。检查滚动、隐藏或删除的选中项、排序，以及启用批量操作前如何处理过滤掉的键。

[AXAML](../../samples/Alder.Avalonia.Scenarios/Views/WorkItemsView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/WorkItemsViewModel.cs) · [Gallery 示例](../../samples/Alder.Avalonia.Gallery/Views/TableExample.axaml) · [API 源码](../../src/Alder.Avalonia/Controls/DataDisplay/AlderTable.cs)

[完整属性、事件和命令参数](generated/alder-table.api.md) · [外观与动效](generated/alder-table.api.md#appearance-and-motion--外观与动效)
