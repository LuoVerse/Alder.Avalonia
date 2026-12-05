# AlderActionBar

[English](alder-action-bar.api.md) · **简体中文**

当前选中项触发的上下文批量操作用 `AlderActionBar`。常驻操作用 `AlderToolbar`，主操作常驻且次要操作可折叠时用 `AlderOverflowActions`。

[ActionBar.axaml](../../src/Alder.Avalonia/Themes/ActionBar.axaml)

## 最小接入

外层视图应已加载 `AlderTheme`，并声明 `alder`、相应的 ViewModel 与 `x:DataType`。

~~~xml
<alder:AlderActionBar IsOpen="{CompiledBinding HasSelection, Mode=OneWay}"
                     DismissCommand="{CompiledBinding ClearSelectionCommand}">
  <alder:AlderActionBar.Prefix>
    <alder:AlderTextBlock Text="{CompiledBinding SelectionSummary}" />
  </alder:AlderActionBar.Prefix>
  <alder:AlderButton Content="Complete" Command="{CompiledBinding CompleteCommand}" />
</alder:AlderActionBar>
~~~

`HasSelection` 是可通知的派生布尔值，`SelectionSummary` 是可通知的字符串，两个命令都是 `ICommand`。`ClearSelectionCommand` 清除源选择，由属性变更关闭操作栏。

## 常用 API

默认值来自属性注册，主题、样式和绑定可覆盖。

| 成员 | 类型 | 默认 | 接入 |
| --- | --- | --- | --- |
| `IsOpen` | `bool` | `false` | 默认双向，派生可见性用 OneWay。 |
| `DismissCommand` / `DismissCommandParameter` | `ICommand?` / `object?` | `null` / `null` | 有命令时由调用方更新状态。 |
| `DismissOnEscape` | `bool` | `true` | 焦点在栏内时可用 Escape 关闭。 |
| `Prefix` / `Suffix` | `object?` | `null` | 显示选中计数或辅助操作。 |
| `IsAttached` / `SurfaceBackdropBlurRadius` | `bool` / `double` | `true` / `0` | 选择附着方式，并按需设置背景模糊。 |
| `CompactWidth` | `double` | `640` | 按宿主宽度更新紧凑伪类。 |

## 验证

在窄窗测试焦点、Escape、命令可用性和选择变化。减少动效会跳过操作栏的可选动画。

[AXAML](../../samples/Alder.Avalonia.Scenarios/Views/WorkItemsView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/WorkItemsViewModel.cs) · [Gallery 示例](../../samples/Alder.Avalonia.Gallery/Views/ActionBarExample.axaml) · [API 源码](../../src/Alder.Avalonia/Controls/DataDisplay/AlderActionBar.cs)

[完整属性、事件和命令参数](generated/alder-action-bar.api.md) · [外观与动效](generated/alder-action-bar.api.md#appearance-and-motion--外观与动效)
