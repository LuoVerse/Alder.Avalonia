# AlderDataGrid

[English](alder-data-grid.api.md) · **简体中文**

需要固定列、命令驱动的拖动重排、外部排序或显式控制虚拟化时，用 `AlderDataGrid`。列定义与按键选中契约沿用 `AlderTable`。

[Tables.axaml](../../src/Alder.Avalonia/Themes/Tables.axaml) · [模板上下文与命令](../guides/template-bindings.zh-CN.md)

## 最小接入

外层视图应已加载 `AlderTheme`，并声明 `alder`、相应的 ViewModel 与 `x:DataType`。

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

提供 `Rows` 和可通知的 `AlderTableSort? Sort`。`SortCommand` 接收排序描述并替换结果集。选用外部排序或重排命令时由应用修改数据。

## 常用 API

默认值来自属性注册，主题、样式和绑定可覆盖。

| 成员 | 类型 | 默认 | 接入 |
| --- | --- | --- | --- |
| `Virtualized` | `bool` | `true` | 给表格有限的滚动视口。 |
| `HeadingHeight` / `RowHeight` | `double` | `36` / `NaN` | 仅在内容适合时设固定行高。 |
| `SortMode` | `DataGridSortMode` | `Local` | 用 External 将排序变化交给宿主查询。 |
| `PinSelectionColumn` | `bool` | `true` | 固定生成的选择列。 |
| `AlderTableColumn.Pin` | `TableColumnPin` | `None` | 用 Start 或 End 固定到逻辑边缘。 |
| `CanReorderRows` / `ReorderCommand` | `bool` / `ICommand?` | `false` / `null` | 命令接收 DataGridReorderRequest，在当前业务集合中执行移动。 |

复核清单中的“已完成”属于业务记录。在列的 `CellTemplate` 中把 `AlderCheckBox.IsChecked` 或 `AlderSwitch.IsChecked` 双向绑定到行模型的布尔字段，从这些字段统计剩余数。表格的 `SelectedKeys` 用于选中记录和批量操作。验收时单独按方向键移动焦点，再用空格或鼠标切换复选框，只有实际修改字段才应改变计数。 [AXAML](../../samples/Alder.Avalonia.Scenarios/Views/EditableGridView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/EditableGridViewModel.cs)

`Width="Auto"` 按表头和已测量的行内容调整列宽，并应用 `MinWidth` 和 `MaxWidth`。总宽超出视口时可横向滚动。表头和普通单元格默认居中，左右各留 6 DIP。[列宽与对齐](../guides/data-controls.zh-CN.md#列宽与对齐)

设置固定 `RowHeight` 并开启 `Virtualized="True"` 时，可滚动网格会在原位复用行容器。Auto 列仍测量每个已生成行的内容，包括横向视口外的列。

## 验证

检查网格内部滚动、排序请求到达应用，以及刷新后按原业务键保持选中。检查取消拖动和排序时的重排策略。

给固定列设置有限宽度，并把固定的选择列计入宽度预算。固定列挤占可滚动中间区域时，网格会回退到普通滚动。应在最小视口下实际横向滚动验证。显示选择复选框时，还应检查 Tab 能否从全选表头进入数据行。[键盘入口与窄窗详情接法](../guides/data-controls.zh-CN.md#键盘进入网格与窄窗详情)

[Table API](../../docs/components/alder-table.api.zh-CN.md) · [Gallery 示例](../../samples/Alder.Avalonia.Gallery/Views/DataGridExample.axaml) · [ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/DataGridViewModel.cs) · [API 源码](../../src/Alder.Avalonia/Controls/DataDisplay/AlderDataGrid.cs)

[Editable grid / 可编辑表格 AXAML](../../samples/Alder.Avalonia.Scenarios/Views/EditableGridView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/EditableGridViewModel.cs) · [Run / 运行](../../samples/Alder.Avalonia.Scenarios/README.md)

[完整属性、事件和命令参数](generated/alder-data-grid.api.md) · [外观与动效](generated/alder-data-grid.api.md#appearance-and-motion--外观与动效)
