# AlderSelect

[English](alder-select.api.md) · **简体中文**

用于从应用已有的选项中选择。设置行用 `AlderCellSelect`，句子或紧凑工具栏内用 `AlderInlineSelect`，随输入显示建议用 `AlderAutocomplete`，编辑选项值用 `AlderComboBox`。

[Pickers.axaml](../../src/Alder.Avalonia/Themes/Pickers.axaml) · [模板上下文与命令](../guides/template-bindings.zh-CN.md)

## 最小接入

外层视图应已加载 `AlderTheme`，并声明 `alder`、相应的 ViewModel 与 `x:DataType`。

~~~xml
<alder:AlderSelect Label="Status" ItemsSource="{CompiledBinding StatusFilters}"
                   SelectedItem="{CompiledBinding StatusFilter, Mode=TwoWay}" />
~~~

`StatusFilters` 可为 `IReadOnlyList<string>`，`StatusFilter` 为可通知的 `string` 属性。对象选项使用数据模板，加载列表后按业务 ID 恢复选中的对象。

## 常用 API

默认值来自属性注册，主题、样式和绑定可覆盖。

| 成员 | 类型 | 默认 | 接入 |
| --- | --- | --- | --- |
| `ItemsSource` | `IEnumerable?` | `null` | 提供应用的选项数据。 |
| `SelectedItem` / `SelectedIndex` | `object?` / `int` | `null` / `-1` | 继承的选择属性。由应用维护时，对项或索引使用双向绑定。 |
| `ItemTemplate` / `SelectionTemplate` | `IDataTemplate?` | `null` / `null` | 分别用于弹层选项和关闭后显示的值。对象标签按需同时配置。 |
| `IsDropDownOpen` | `bool` | `false` | 默认双向，可观察用户或程序控制的打开状态。 |
| `MaxDropDownHeight` | `double` | `PositiveInfinity` | 长列表可给出高度上限，仍受窗口范围约束。 |
| `Label` / `Description` / `ErrorText` | `string?` | `null` | 提供字段标签、帮助和可读的错误说明。 |

在当前源码中，默认 Card 内的主样式 `AlderSelect` 使用卡片字段底色。展开后的选项列表使用常规弹层底色。[卡片内表单](../guides/forms.zh-CN.md#卡片内表单)

## 验证

缓慢跨过相邻可用选项，检查高亮是否直接交接。检查鼠标和键盘选中、关闭、焦点回归、长选项标签，以及浅深色下关闭后的选项模板。

[AXAML](../../samples/Alder.Avalonia.Scenarios/Views/WorkItemsView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/WorkItemsViewModel.cs) · [Gallery 示例](../../samples/Alder.Avalonia.Gallery/Views/SelectExample.axaml) · [API 源码](../../src/Alder.Avalonia/Controls/Pickers/AlderPicker.cs)

[完整属性、事件和命令参数](generated/alder-select.api.md) · [外观与动效](generated/alder-select.api.md#appearance-and-motion--外观与动效)
