# 数据、媒体与内容展示

[English](data-and-content.md) · **简体中文** · [场景总览](../SCENARIOS.zh-CN.md)

按数据结构和用户的主要操作选择视图。业务数据、选中键和持久化顺序由应用保存，页面可以从这些状态重建。

## 记录、层级与规划

| 我想做什么 | 首选控件与使用条件 | Gallery 示例 |
| --- | --- | --- |
| 编辑分页报表模板 | 用 `AlderReportDesign` 双向绑定 `AlderReportDocument`，独立提供 JSON 预览数据。 | [ReportDesign](../../samples/Alder.Avalonia.Gallery/Views/ReportDesignExample.axaml) |
| 逐行勾选复核项并统计剩余数量 | 复核清单中的“已完成”属于业务记录。在列的 `CellTemplate` 中把 `AlderCheckBox.IsChecked` 或 `AlderSwitch.IsChecked` 双向绑定到行模型的布尔字段，从这些字段统计剩余数。表格的 `SelectedKeys` 用于选中记录和批量操作。验收时单独按方向键移动焦点，再用空格或鼠标切换复选框，只有实际修改字段才应改变计数。 | [Table](../../samples/Alder.Avalonia.Gallery/Views/TableExample.axaml) · [DataGrid](../../samples/Alder.Avalonia.Gallery/Views/DataGridExample.axaml) |
| 比较列数据、浏览丰富行或处理高级表格 | 可比较的行列数据用 `AlderTable`。每行以自由布局呈现时用 `AlderListView`。需要固定列、拖拽行或服务端排序时用 `AlderDataGrid`，并提供有限滚动视口。 | [Table](../../samples/Alder.Avalonia.Gallery/Views/TableExample.axaml) · [List View](../../samples/Alder.Avalonia.Gallery/Views/ListViewExample.axaml) · [Data Grid](../../samples/Alder.Avalonia.Gallery/Views/DataGridExample.axaml) |
| 浏览层级或移动文件 | 普通层级用 `AlderTreeView` 和层级模板。需要文件节点行为和移动操作时用 `AlderFileTree`。按稳定键恢复选中项和展开项。 | [Tree View](../../samples/Alder.Avalonia.Gallery/Views/TreeViewExample.axaml) · [File Tree](../../samples/Alder.Avalonia.Gallery/Views/FileTreeExample.axaml) |
| 把任务拖到不同工作状态 | 用 `AlderKanban` 绑定列和卡片。在业务数据中执行控件发出的移动请求，保存移动后的列与顺序。 | [Kanban](../../samples/Alder.Avalonia.Gallery/Views/KanbanExample.axaml) |
| 编辑流程结构和分支 | 用 `AlderWorkflowEditor` 设计和检查包含审批、抄送和条件分支的模板。通过 `SaveCommand` 将草稿保存到宿主。宿主负责解析审批对象和执行流程。用户只需沿固定步骤推进时用 `AlderStepper`。 | [Workflow Editor](../../samples/Alder.Avalonia.Gallery/Views/WorkflowEditorExample.axaml) |
| 排期或查看按时间排列的历史 | 用 `AlderAgenda` 在时间网格上查看事件并接收编辑请求。活动或审计记录用 `AlderTimeline`。只选日期或日期范围时用日期选择器。 | [Agenda](../../samples/Alder.Avalonia.Gallery/Views/AgendaExample.axaml) · [Timeline](../../samples/Alder.Avalonia.Gallery/Views/TimelineExample.axaml) |
| 选地点并查看地理信息 | 用 `AlderMap` 展示图层和标记，绑定视口与标记选择。地图图层来源及地点业务 ID 由应用维护。 | [Map](../../samples/Alder.Avalonia.Gallery/Views/MapExample.axaml) |
| 排列带独立内容的仪表盘区块 | 仪表盘上带标题和独立内容的区块用 `AlderWidget`。通用独立内容面板用 `AlderCard`。指标及布局偏好保存在应用状态中。 | [Widget](../../samples/Alder.Avalonia.Gallery/Views/WidgetExample.axaml) |

## 文档、图片与标签

| 我想做什么 | 首选控件与使用条件 | Gallery 示例 |
| --- | --- | --- |
| 显示正文、Markdown 或独立代码段 | 应用正文用 `AlderTypography` 和文本元素，Markdown 文档用 `AlderMarkdown`，独立高亮代码用 `AlderCodeBlock`。展示快捷键用 `AlderKbd`。 | [Typography](../../samples/Alder.Avalonia.Gallery/Views/TypographyExample.axaml) · [Markdown](../../samples/Alder.Avalonia.Gallery/Views/MarkdownExample.axaml) · [Code Block](../../samples/Alder.Avalonia.Gallery/Views/CodeBlockExample.axaml) · [Kbd](../../samples/Alder.Avalonia.Gallery/Views/KbdExample.axaml) |
| 浏览媒体或放大检查图像 | 逐项浏览用 `AlderCarousel`。需要缩放、平移、缩略图或沉浸预览时用 `AlderImageView`。静态图片用 `AlderImage`。 | [Carousel](../../samples/Alder.Avalonia.Gallery/Views/CarouselExample.axaml) · [Image View](../../samples/Alder.Avalonia.Gallery/Views/ImageViewExample.axaml) |
| 显示人物、团队或附在控件上的计数 | 单人用 `AlderAvatar`，多人用 `AlderAvatarGroup`。在其他元素上附加计数或状态点时用 `AlderBadge` 和 `AlderBadgeAnchor`。 | [Avatar](../../samples/Alder.Avalonia.Gallery/Views/AvatarExample.axaml) · [Avatar Group](../../samples/Alder.Avalonia.Gallery/Views/AvatarGroupExample.axaml) · [Badge](../../samples/Alder.Avalonia.Gallery/Views/BadgeExample.axaml) |
| 显示类别标记或管理可选择的标签 | 紧凑状态或分类标签用 `AlderChip`，单个可移除标记用 `AlderTag`。需要自动换行、单选或多选并由应用处理删除的标签集合用 `AlderTagGroup`。 | [Chip](../../samples/Alder.Avalonia.Gallery/Views/ChipExample.axaml) · [Tag](../../samples/Alder.Avalonia.Gallery/Views/TagExample.axaml) |

[数据控件接入指南](../guides/data-controls.zh-CN.md) · [组件目录](../COMPONENTS.zh-CN.md)
