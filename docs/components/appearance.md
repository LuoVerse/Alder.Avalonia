# Native appearance and motion / 原生外观与动效

## Build a native preview

1. Resolve the consumer project's Alder.Avalonia version. Follow the API, Gallery, and theme links from that version's `llms.txt`. With a source reference, use the referenced checkout.
2. Pick the control and read its property table and **Appearance and motion** section. The property table shows registration defaults and supported enum values. The appearance section shows template declarations, variant and state selectors, and Light/Dark resource values where they can be resolved from AXAML. Read declarations in the context of their selector. Follow the implementation links for bindings, drawing, and motion created in C#.
3. Load `AlderTheme` in a native Avalonia host. Copy the matching Gallery AXAML, ViewModel, and sample data, retaining the requested variant, size, and host theme. Use native controls and their resources for the preview. Honor the inherited `AlderMotion.Reduced` setting.
4. Capture Light and Dark from the running preview. Exercise the states the screen uses, including selection, keyboard focus, disabled controls, open popups, and narrow widths. Verify motion by switching states with reduced motion disabled and enabled.

[API and examples](index.md) · [Theme dictionaries](themes.md) · [Install AlderTheme](../guides/theming.md) · [Reduced motion](../guides/motion.md#wire-the-reduced-motion-preference) · [Version resolution](../AI-USAGE.md#match-the-projects-reference)

## 构建原生预览

1. 先确认消费项目实际解析的 Alder.Avalonia 版本，沿该版本的 `llms.txt` 查 API、Gallery 示例及主题。通过源码引用时，读取所引用检出的文档。
2. 选好控件后查看属性表和「外观与动效」。属性表列出注册默认值和枚举取值，外观表列出模板声明、变体与状态选择器，以及可由 AXAML 追溯的深浅色资源值。按选择器确定值适用的状态。C# 内的绑定、绘制和动效沿实现链接查阅。
3. 在原生 Avalonia 宿主中加载 `AlderTheme`，复用同版本的 Gallery AXAML、ViewModel 和示例数据，保持目标控件的变体、尺寸和宿主主题。使用真实控件及其资源渲染预览，并遵循从宿主继承的 `AlderMotion.Reduced`。
4. 从运行中的预览截取浅色和深色图。核对页面实际用到的选中、键盘焦点、禁用、弹层打开和窄窗布局。分别在正常和减少动效时触发状态变化。

[组件 API 与示例](index.md) · [主题字典](themes.md) · [加载 AlderTheme](../guides/theming.zh-CN.md) · [减少动效](../guides/motion.zh-CN.md) · [选择版本文档](../AI-USAGE.zh-CN.md#按项目实际引用查文档)

## AlderTabs and AlderCard

| Region / 区域 | Light | Dark | Resource / 资源 |
| --- | --- | --- | --- |
| Compact tab strip / Compact 页签栏 | `#E9E9EC` | `#202024` | `AlderCompactTabsHeaderBackground` |
| Selected tab and page / 选中页签与内容区 | `#F1F1F3` | `#0C0C0F` | `AlderCompactTabsContentBackground` |
| Default Card / 默认卡片 | `#FFFFFF` | `#18181B` | `AlderSurface` |

Compact pages share their surface with the selected tab. `Background` sets the strip and `IndicatorBrush` sets the selected tab and page. The moving header uses 210 ms with spline `(.2, .8, .2, 1)`. Page entry moves from 8 DIP below over 210 ms with `CubicEaseOut`. Page exit moves up 5 DIP over 120 ms with `QuinticEaseOut`. Both also fade. Reduced motion places the header immediately and keeps a 120 ms entry and 80 ms exit fade. The default Card in the panel draws a shadow on its own layer with a 24 DIP radius, 16 DIP padding, and zero border thickness.

Compact 的选中页签与内容区连成同一面。`Background` 改页签栏，`IndicatorBrush` 同时改选中页签和内容区。选中轮廓在 210 ms 内以 `(.2, .8, .2, 1)` 缓动移动。内容进入以 `CubicEaseOut` 从下方 8 DIP 淡入，耗时 210 ms。退出以 `QuinticEaseOut` 向上 5 DIP 淡出，耗时 120 ms。减少动效时页签轮廓立即定位，内容仅做 120 ms 淡入和 80 ms 淡出。默认 Card 的圆角为 24 DIP，内边距为 16 DIP，边框宽度为 0，阴影由独立图层绘制。

[Tabs API](generated/alder-tabs.api.md) · [Card API](generated/alder-card.api.md) · [Compact page motion](../../src/Alder.Avalonia/Controls/AlderTabs.CompactContent.cs) · [Tabs Gallery](examples/tabs.md)

## AlderButton and fields

`AlderButton` uses `Variant` for emphasis. `Soft` and `Solid` use the palette selected by `Color`. Each palette supplies rest, hover, and pressed fills in both themes. Use `Layout` and `Shape` for the icon arrangement and corners. The vertical layout places the icon and pending indicator in a square tile. Its Small, Medium, and Large tiles are 40, 48, and 56 DIP. `Feedback` selects the press behavior. The shared feedback implementation handles reduced motion.

`AlderButton` 的 `Variant` 控制强调程度，`Soft` 及 `Solid` 使用 `Color` 指定的语义色板。每套色板都有浅色与深色下的常态、悬停和按下配色。`Layout` 和 `Shape` 控制图标布局和圆角。竖排的图标和等待动画位于方形底座内，Small、Medium、Large 分别为 40、48、56 DIP。`Feedback` 选择按压反馈，共用反馈实现处理减少动效。

An `AlderInput` owns its field surface, border, focus ring, and validation state. `AlderSelect` and `AlderAutocomplete` have both a closed field and an open popup. Check their layout, item sizes, and selected and focused states separately. Use the matching Gallery example for each and check the open state in both themes.

`AlderInput` 自带输入区底色、边框、焦点环和无效态。`AlderSelect` 与 `AlderAutocomplete` 要分别检查关闭时的输入区域和打开后的弹层，尤其是行尺寸、选中和焦点。使用各自的 Gallery 示例，在浅色与深色下验证弹层。

[Button API and palettes](generated/alder-button.api.md) · [Press feedback source](../../src/Alder.Avalonia/Controls/Feedback/AlderPressableFeedback.Motion.cs) · [Input API](generated/alder-input.api.md) · [Select theme declarations](generated/alder-select.api.md) · [Autocomplete API](generated/alder-autocomplete.api.md)

## AlderTable and AlderDataGrid

Headers and ordinary data cells use centered content with 6 DIP horizontal padding per side. Ordinary fixed-height cells use 7 DIP vertical padding. Auto columns fit the natural width of the shown header and measured cells. Scroll horizontally when their combined width exceeds the viewport.

两种表格的表头和普通单元格默认居中，左右各留 6 DIP。固定行高的普通单元格上下各留 7 DIP。Auto 列按可见表头和已测量单元格的自然宽度布局。列宽超过视口时可横向滚动。

[Column sizing and alignment](../guides/data-controls.md#column-sizing) · [列宽与对齐](../guides/data-controls.zh-CN.md#列宽与对齐) · [Tables theme](../../src/Alder.Avalonia/Themes/Tables.axaml)

## Action bars, menus, and the report designer

The expandable action bar retains the entry action as its labels open. Popup menu highlight holds through small pointer movement at a row edge. Select and Autocomplete show the surface at the start of entrance motion. The Primary Button uses dedicated resting and hover fills. On narrow report designer surfaces, controls stack and the Sample data action uses an icon with an accessible name.

可展开操作栏在标签展开时保留进入时的目标。浮层菜单在指针于行边缘轻微移动时保留背景高亮。Select 和 Autocomplete 在入场首帧显示浮层。主按钮使用独立的常态和交互底色。报表设计器在窄版中纵向排列工具，样例数据按钮使用带可访问名称的图标。

## AlderSidebar and AlderFileTree

The Sidebar host chooses its presentation by available width. A titled group in the expanded sidebar insets its content by 8 DIP. Each nested menu level adds 16 DIP. The icon rail centers its 36 DIP square rows and the icons within them. Selecting a collapsed branch opens a menu beside the icon, and choosing a child keeps the rail collapsed. The selection indicator slides between rows across group gaps. Reduced motion snaps the indicator to the selected row. `AlderSidebarMenu.GuideLines` controls the optional vertical guides. Sidebar page swaps use a horizontal slide and crossfade over 300 ms. Reduced motion skips this page transition. FileTree rows leave 3 DIP between visible nodes. Check the selected row, animated chevron, and drop target or preview when a view supports reordering.

Sidebar 宿主按可用宽度选择布局。展开时，有标题的 Group 内容向内缩进 8 DIP，每级子菜单再缩进 16 DIP。收起为图标栏时，36 DIP 的正方形菜单行和行内图标都居中。点击分支会在图标旁打开子菜单，选中子项后保持折叠。选中指示器沿滚动区滑过分组间隔，减少动效时直接定位到选中行。竖向引导线由 `AlderSidebarMenu.GuideLines` 控制。Sidebar 切换页面时以 300 ms 横向滑动并交叉淡入淡出，减少动效时直接切换。FileTree 的可见节点间距为 3 DIP，支持重排的页面还要检查选中行、箭头展开与拖放预览。

[Sidebar API](generated/alder-sidebar.api.md) · [Sidebar pages](generated/alder-sidebar-pages.api.md) · [File Tree API](generated/alder-file-tree.api.md) · [File Tree row styles](generated/alder-file-tree-item.api.md)

## AlderWorkflowEditor

| Region / 区域 | Light | Dark | Resource / 资源 |
| --- | --- | --- | --- |
| Canvas / 画布 | `#F8F8F9` | `#111113` | `WorkflowCanvasBrush` |
| Inspector / 属性栏 | `#EDEDEE` | `#17171A` | `WorkflowInspectorSurface` |
| Node Card at rest / 普通节点卡片 | `#FFFFFF` | `#232325` | `WorkflowNodeSurface` |

The editor builds the toolbar and canvas inside a single Card. The floating node library and inspector reveal from their launcher position, over 540 ms on opening and 480 ms on closing. When validation focuses an invalid node, the canvas pans and highlights that node. Template validation can animate dots through its routes and preserve traversed edges. Reduced motion advances the visual check without stepping through the animation. The preview and dotted canvas come from native drawing.

编辑器用一张 Card 包住工具栏与画布。浮动节点库和属性栏从按钮位置展开，展开为 540 ms，收起为 480 ms。校验会聚焦并高亮有误的节点，可用圆点沿路径展示检查进度，并保留已走过线路的高亮。开启减少动效时直接推进检查状态。小地图和网点画布由原生控件绘制。

[Workflow Editor API](generated/alder-workflow-editor.api.md) · [Palette source](../../src/Alder.Avalonia/Controls/Workflow/WorkflowResources.cs) · [Panel motion source](../../src/Alder.Avalonia/Controls/Workflow/WorkflowPanelReveal.cs) · [Inspector field theme](../../src/Alder.Avalonia/Themes/WorkflowInspectorFields.axaml) · [Gallery](examples/workflow-editor.md)
