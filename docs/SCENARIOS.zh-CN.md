# 按场景选择 Alder 控件

[English](SCENARIOS.md) · **简体中文**

先确定用户要完成的任务，再选页面结构、每个区域的控件，以及负责滚动的层。沿用应用现有的窗口骨架和主题，按消费项目实际解析的版本核对公开 API。[跨工作区接入](AI-USAGE.zh-CN.md)

## 按任务查控件

先读对应主题，再查单个 API。每篇都给出实际任务的首选控件、近似控件的选型条件，以及可跟进的 Gallery 示例。

| 任务领域 | 适合什么时候查 |
| --- | --- |
| [导航与布局](scenarios/navigation-and-layout.zh-CN.md) | 选窗口或应用壳、切换模块、拖动分栏、组织折叠内容或卡片表面。 |
| [表单、选择、日期与颜色](scenarios/forms-and-colors.zh-CN.md) | 校验表单、选择固定或可编辑字段、上传文件，以及录入日期时间或颜色。 |
| [操作、浮层与状态反馈](scenarios/actions-and-feedback.zh-CN.md) | 放置工具栏或菜单、选择浮层，或展示加载、进度、空结果和错误。 |
| [数据、媒体与内容](scenarios/data-and-content.zh-CN.md) | 选择表格、列表、树、看板、日程或地图，或展示文档、图片与标签。 |
| [图表与指标](scenarios/charts-and-metrics.zh-CN.md) | 按比较目标选图表，或展示核心指标、变化趋势与容量。 |
| [AI 对话与文档](scenarios/chat-and-documents.zh-CN.md) | 组合会话页、展示流式回复、记录审批，或预览和编辑文档。 |

选定控件后，按接入指南落实页面。[主题](guides/theming.zh-CN.md) · [动效](guides/motion.zh-CN.md) · [反馈](guides/feedback.zh-CN.md) · [MVVM](guides/mvvm-integration.zh-CN.md)

## 整页组合

| 用户要做什么 | 首选组合 | 什么情况下换用其他控件 |
| --- | --- | --- |
| 在应用的不同模块间切换 | [`AlderAppLayout` 和 `AlderSidebar`](#应用壳) | 同一页内切换多个视图时用 `AlderTabs`。少量互斥模式或筛选项用 `AlderSegment`。 |
| 筛选记录、查看一条详情、对多项执行操作 | [`AlderSearchField`、`AlderTable` 和 `AlderActionBar`](#筛选管理页) | 固定列、拖拽行或服务端排序时用 `AlderDataGrid`。列表与详情需要用户拖动分隔时，用 `AlderResizable`。 |
| 修改应用偏好 | [`AlderCellSelect` 和 `AlderCellSwitch`](#设置页) | 常规表单字段用 `AlderSelect`。需要键入内容或展示建议时，比较 `AlderAutocomplete` 和 `AlderComboBox` 的输入行为。 |
| 发送消息、查看流式回复 | [`AlderChatConversation` 和 `AlderPromptInput`](#对话页) | 独立的只读文档或消息正文用 `AlderMarkdown`。需要格式化编辑时用富文本编辑器。 |

### 更多页面组合

| 页面 | 布局和控件 | 状态与检查 |
| --- | --- | --- |
| 主从编辑页 | 主区用 `AlderListView` 或 `AlderTable`，旁边显示详情。允许拖动分隔时用 `AlderResizable`。窄窗下把详情放进抽屉或独立页面。[数据视图](scenarios/data-and-content.zh-CN.md) · [面板布局](scenarios/navigation-and-layout.zh-CN.md#面板表面与桌面窗口) | 宿主保存选中记录的业务 ID 和编辑草稿。列表和详情独立滚动时，各自需要有限视口。 [可运行 AXAML](../samples/Alder.Avalonia.Scenarios/Views/RecordEditorView.axaml) · [ViewModel](../samples/Alder.Avalonia.Scenarios/ViewModels/RecordEditorViewModel.cs) |
| 分步表单 | 在当前步骤的 `AlderForm` 上方放 `AlderStepper`，用 `AlderFieldset` 组织相关字段。[导航](scenarios/navigation-and-layout.zh-CN.md#导航层级与页面切换) · [表单校验](scenarios/forms-and-colors.zh-CN.md#通用编辑与校验) | ViewModel 保存草稿和步骤状态。前进前校验，失败时聚焦首个无效字段。 [可运行 AXAML](../samples/Alder.Avalonia.Scenarios/Views/ProjectSetupView.axaml) · [ViewModel](../samples/Alder.Avalonia.Scenarios/ViewModels/ProjectSetupViewModel.cs) |
| 监控仪表盘 | 先放 `AlderKpiGroup`，再用 `AlderWidget` 容纳图表和其他数据。按用户需要的比较方式选图。[图表和指标](scenarios/charts-and-metrics.zh-CN.md) | 各区域使用同一个已应用时间范围。窄窗时将区块纵向排列，给图表足够尺寸。 [可运行 AXAML](../samples/Alder.Avalonia.Scenarios/Views/DashboardView.axaml) · [ViewModel](../samples/Alder.Avalonia.Scenarios/ViewModels/DashboardViewModel.cs) |
| 排期页 | 工具栏放日期或范围选择，主区放 `AlderAgenda`，事件编辑放进 Dialog 或 Drawer。[排期](scenarios/data-and-content.zh-CN.md#记录层级与规划) · [日期和时间](scenarios/forms-and-colors.zh-CN.md#日期时间与颜色) | 分别维护当前浏览时段和正在编辑的事件。新增、移动和编辑结果写回业务数据。 |
| 文件或素材浏览器 | `AlderFileTree` 负责导航，`AlderListView` 或记录卡片展示结果，`AlderImageView` 用于检查图像。[数据与媒体](scenarios/data-and-content.zh-CN.md) | 用业务 ID 恢复目录和选中项。上传入口与浏览区各司其职，缩放和平移使用图像视口。 |
| 长篇帮助或更新说明 | 阅读区用 `AlderMarkdown` 渲染各节并提供锚点，`AlderFloatingToc` 关联同一个滚动容器。独立代码示例用 `AlderCodeBlock`。[文档](scenarios/chat-and-documents.zh-CN.md#运行状态与文档内容) · [导航](scenarios/navigation-and-layout.zh-CN.md#导航层级与页面切换) | 保持章节锚点稳定，在内容或窗宽变化后检查跳转。 |

## 应用壳

- 把模块导航放进 `AlderAppLayout.Sidebar`，当前页面放进 `Content`，页名或全局操作放进 `Navbar`。窗口级的上下文面板可使用 `Aside`。
- 用 `AlderSidebarMenu.ItemsSource` 提供路由对象，双向绑定 `AlderSidebar.SelectedItem`，再按路由打开页面。需要恢复导航时保存稳定路由键。桌面侧栏偏好和紧凑宽度的抽屉临时状态分别处理。
- `SidebarCollapse="Icon"` 提供桌面图标栏。给入口配置图标和图标栏提示。紧凑抽屉默认复用 `Sidebar`，有单独内容时设置 `MobileSidebar`。在低于 `SidebarBreakpoint` 的宽度下检查键盘开启、关闭和焦点。
- 普通页面可用默认的 `ScrollMode="Content"`。窗口给页面提供有限视口、页面自行管理滚动时，用 `ScrollMode="Host"`，例如表格处于星号行的管理页。

[独立示例 AXAML](../samples/Alder.Avalonia.Scenarios/Views/WorkspaceWindow.axaml) · [ViewModel](../samples/Alder.Avalonia.Scenarios/ViewModels/WorkspaceViewModel.cs) · [Gallery AppLayout](../samples/Alder.Avalonia.Gallery/Views/AppLayoutExample.axaml) · [导航指南](guides/navigation-and-actions.zh-CN.md#applayout-与-sidebar)

## 筛选管理页

- 在有限高度的容器中，筛选控件放在 `Auto` 行，表格放在 `*` 行。详情和批量操作可以各占一行。用户需要同时查看列表与详情时，可以使用独立的详情面板。示例使用行内详情区，保持窄窗下的阅读顺序。
- 在 ViewModel 中筛选应用数据。用 `RowKeySelector` 提供稳定的业务 ID，双向绑定 `SelectedKeys`。先决定筛选后如何处理隐藏项，再启用批量操作。示例保留仍可见的键，清除被筛掉的键。
- 用 `AlderActionBar.IsOpen` 反映当前选择，绑定 `DismissCommand` 以清空选择。只有一个选中键命中当前数据时显示该行详情。命令能否执行及数据更新由 ViewModel 处理。空结果时保留筛选入口。
- 基础行列展示和选择可用 `AlderTable`。固定列、行重排和外部排序使用共享列模型的 `AlderDataGrid`。在有限视口下验证表格内部滚动和实际生成的行。

[独立示例 AXAML](../samples/Alder.Avalonia.Scenarios/Views/WorkItemsView.axaml) · [ViewModel](../samples/Alder.Avalonia.Scenarios/ViewModels/WorkItemsViewModel.cs) · [表格指南](guides/data-controls.zh-CN.md#table-与-data-grid) · [Gallery Action Bar](../samples/Alder.Avalonia.Gallery/Views/ActionBarExample.axaml)

键盘操作或窄低窗口是主要场景时，检查[网格与详情的焦点路径](guides/data-controls.zh-CN.md#键盘进入网格与窄窗详情)，并确认[选中记录的正文模板](guides/mvvm-integration.zh-CN.md#用带类型的模板展示选中记录)实际渲染。

## 设置页

- 按用途分组，放进一列可滚动的页面。固定选项用 `AlderCellSelect`，设置 `Label` 并双向绑定 `SelectedItem`。布尔偏好用 `AlderCellSwitch`，设置 `Content` 和可选的 `Description`，双向绑定 `IsChecked`。
- 由应用保存偏好。持久化时保存稳定选项 ID，加载可选项后再恢复对应值。根据业务选择即时生效或编辑草稿后保存。示例切换主题时即时应用，偏好保留在当前窗口会话的内存中。
- 给标签和键盘焦点预留空间，检查滚动后及窄窗下下拉菜单能否正常打开和关闭。

[独立示例 AXAML](../samples/Alder.Avalonia.Scenarios/Views/SettingsView.axaml) · [ViewModel](../samples/Alder.Avalonia.Scenarios/ViewModels/SettingsViewModel.cs) · [表单指南](guides/forms.zh-CN.md) · [Gallery Cell Select](../samples/Alder.Avalonia.Gallery/Views/CellSelectExample.axaml) · [Gallery Cell Switch](../samples/Alder.Avalonia.Gallery/Views/CellSwitchExample.axaml)

## 对话页

- 给 `AlderChatConversation` 有限高度的消息视口，将 `AlderPromptInput` 放在独立的底部行。绑定消息集合和输入状态。用户可以切换模型时，在输入区的工具栏放置 `AlderModelSelector`。
- 发送、流式更新、取消、重试、审批和恢复历史由应用负责。检查首次打开、运行、出错和历史恢复。嵌入只读 Markdown 内容时，根据其容器安排滚动。

[对话与 Markdown 指南](guides/chat-and-markdown.zh-CN.md) · [Gallery Conversation](../samples/Alder.Avalonia.Gallery/Views/ChatConversationExample.axaml) · [Gallery Prompt Input](../samples/Alder.Avalonia.Gallery/Views/PromptInputExample.axaml)
