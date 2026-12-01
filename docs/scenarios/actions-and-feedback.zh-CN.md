# 操作、浮层与状态反馈

[English](actions-and-feedback.md) · **简体中文** · [场景总览](../SCENARIOS.zh-CN.md)

先明确操作从哪里触发、属于哪个区域、是否需要返回结果。应用负责判断命令是否可执行，关闭浮层后检查焦点。

## 命令与菜单

| 我想做什么 | 首选控件与使用条件 | Gallery 示例 |
| --- | --- | --- |
| 提供主操作、关联操作或可保持的模式 | 普通命令用 `AlderButton`，相邻关联操作用 `AlderButtonGroup`，激活后需要保留开关状态时用 `AlderToggleButton`。 | [Button](../../samples/Alder.Avalonia.Gallery/Views/ButtonExample.axaml) · [Button Group](../../samples/Alder.Avalonia.Gallery/Views/ButtonGroupExample.axaml) · [Toggle Button](../../samples/Alder.Avalonia.Gallery/Views/ToggleButtonExample.axaml) |
| 常驻工具栏或按需展示次要操作 | 常驻工具栏用 `AlderToolbar`。图标栏需要展开后显示标签时用 `AlderExpandableActionBar`。主操作常驻、次要操作折叠时用 `AlderOverflowActions`。 | [Toolbar](../../samples/Alder.Avalonia.Gallery/Views/ToolbarExample.axaml) · [Expandable Action Bar](../../samples/Alder.Avalonia.Gallery/Views/ExpandableActionBarExample.axaml) · [Overflow Actions](../../samples/Alder.Avalonia.Gallery/Views/OverflowActionsExample.axaml) |
| 对当前选中项执行操作 | 用 `AlderActionBar`，从选中状态派生 `IsOpen`。执行时按当前数据校验可用性。关闭时可用 `DismissCommand` 清空选择。 | [Action Bar](../../samples/Alder.Avalonia.Gallery/Views/ActionBarExample.axaml) |
| 通过键入查找并执行命令 | 用 `AlderCommand` 配置分组、关键字和命令。搜索结果需要留在当前页面查看时，用页内搜索字段。 | [Command](../../samples/Alder.Avalonia.Gallery/Views/CommandExample.axaml) |
| 打开桌面菜单、右键菜单或按钮菜单 | 桌面菜单栏用 `AlderMenu`，记录的右键菜单用 `AlderContextMenu`，按钮明确触发的菜单用 `AlderDropdownFlyout` 或 `AlderMenuFlyout`。触发器需要展开为紧凑的操作网格时用 `AlderBloomMenu`。 | [Menu](../../samples/Alder.Avalonia.Gallery/Views/MenuExample.axaml) · [Context Menu](../../samples/Alder.Avalonia.Gallery/Views/ContextMenuExample.axaml) · [Bloom Menu](../../samples/Alder.Avalonia.Gallery/Views/BloomMenuExample.axaml) |
| 给消息或记录添加表情回应 | 已有回应的计数与开关用 `AlderEmojiReactionButton`，当前用户的回应状态由应用维护。需要从较多选项中添加新表情时用表情选择器。 | [Emoji Reaction Button](../../samples/Alder.Avalonia.Gallery/Views/EmojiReactionButtonExample.axaml) |

## 浮层与焦点

| 我想做什么 | 首选控件与使用条件 | Gallery 示例 |
| --- | --- | --- |
| 询问简单问题或确认一组表单修改 | 标准提示和按钮用 `MessageBox.ShowAsync`。带自定义内容和结果的模态层用 `Dialog.ShowModalAsync`，独立桌面窗口用 `Dialog.ShowWindowAsync`。按示例提供 `DialogHost` 并等待结果。 | [Message Box](../../samples/Alder.Avalonia.Gallery/Views/MessageBoxExample.axaml) · [Dialog](../../samples/Alder.Avalonia.Gallery/Views/DialogExample.axaml) |
| 打开临时检查区或贴边面板 | 临时侧边检查区可用 `Drawer.ShowAsync`，需要让贴边面板拖动到多个停靠位置时用 `Sheet.ShowAsync` 和 `SheetOptions.SnapPoints`。长期可见的检查区放在页面布局中。 | [Drawer](../../samples/Alder.Avalonia.Gallery/Views/DrawerExample.axaml) · [Sheet](../../samples/Alder.Avalonia.Gallery/Views/SheetExample.axaml) |
| 显示简短提示、内容预览或锚定编辑器 | 简短标签或提示用 `AlderToolTip`，较丰富的预览用 `AlderHoverCard`，主动打开且包含操作的内容用 `AlderPopover`。关键信息应在页面或可键盘触发的入口中可达。 | [Tooltip](../../samples/Alder.Avalonia.Gallery/Views/ToolTipExample.axaml) · [Hover Card](../../samples/Alder.Avalonia.Gallery/Views/HoverCardExample.axaml) · [Popover](../../samples/Alder.Avalonia.Gallery/Views/PopoverExample.axaml) |

## 请求与结果状态

| 我想做什么 | 首选控件与使用条件 | Gallery 示例 |
| --- | --- | --- |
| 提示操作结果或需要处理的问题 | 短暂确认用 `Toast.Show`。可恢复的错误或警告用 `AlderAlert` 留在受影响的区域。需要改某个字段时把错误放在该字段旁。 | [Toast](../../samples/Alder.Avalonia.Gallery/Views/ToastExample.axaml) · [Alert](../../samples/Alder.Avalonia.Gallery/Views/AlertExample.axaml) |
| 解释页面为什么没有结果 | 请求成功但没有结果时用 `AlderEmptyState`。按首次没有数据和筛选无匹配分别提供合适的操作。 | [Empty State](../../samples/Alder.Avalonia.Gallery/Views/EmptyStateExample.axaml) |
| 显示可计算的进度或未知时长的等待 | 有实测进度时绑定 `AlderProgressBar` 或 `AlderProgressCircle` 的 `Value`。紧凑位置用 `AlderSpinner` 表示未知时长，单独的加载区可用 `AlderLoader`。 | [Progress Bar](../../samples/Alder.Avalonia.Gallery/Views/ProgressBarExample.axaml) · [Progress Circle](../../samples/Alder.Avalonia.Gallery/Views/ProgressCircleExample.axaml) · [Spinner](../../samples/Alder.Avalonia.Gallery/Views/SpinnerExample.axaml) · [Loader](../../samples/Alder.Avalonia.Gallery/Views/LoaderExample.axaml) |
| 加载时预留布局或标记临时文本 | 知道结果布局时用 `AlderSkeleton` 预留位置，临时文本的动态提示用 `AlderTextShimmer`。请求结束后切换到实际结果或错误状态。 | [Skeleton](../../samples/Alder.Avalonia.Gallery/Views/SkeletonExample.axaml) · [Text Shimmer](../../samples/Alder.Avalonia.Gallery/Views/TextShimmerExample.axaml) |
| 为现有交互层增加按压反馈 | 已有控件负责激活、焦点和无障碍时，可加 `AlderPressableFeedback`。新增命令入口时优先用 `AlderButton`。 | [Pressable Feedback](../../samples/Alder.Avalonia.Gallery/Views/PressableFeedbackExample.axaml) |

[导航、浮层与操作栏用法](../guides/navigation-and-actions.zh-CN.md) · [组件目录](../COMPONENTS.zh-CN.md)
