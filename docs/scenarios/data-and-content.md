# Data, media, and content display

**English** · [简体中文](data-and-content.zh-CN.md) · [Scenario overview](../SCENARIOS.md)

Choose the view by data shape and the user's main operation. Keep domain data, selection keys, and persisted order in the application so the view can be rebuilt.

## Records, hierarchies, and planning

| User task | Recommended controls and when to use them | Gallery examples |
| --- | --- | --- |
| Edit a paginated report template | Bind `AlderReportDesign` to an `AlderReportDocument` two-way and supply preview records separately as JSON. | [ReportDesign](../../samples/Alder.Avalonia.Gallery/Views/ReportDesignExample.axaml) |
| Check off individual review items and count unfinished records | For a review checklist, keep completion on each business record. In the column’s `CellTemplate`, bind `AlderCheckBox.IsChecked` or `AlderSwitch.IsChecked` two-way to a notifying row property and count the unfinished records. Use the table’s `SelectedKeys` for row selection and bulk commands. Verify that arrow navigation preserves the count and that toggling the checkbox with Space or a pointer updates it. | [Table](../../samples/Alder.Avalonia.Gallery/Views/TableExample.axaml) · [DataGrid](../../samples/Alder.Avalonia.Gallery/Views/DataGridExample.axaml) |
| Compare columns, browse rich rows, or manage a large grid | Use `AlderTable` for row and column data with selection. Use `AlderListView` when each item is a flexible row template. Use `AlderDataGrid` for pinned columns, row reordering, or server-side sorting, and give it a bounded scroll viewport. | [Table](../../samples/Alder.Avalonia.Gallery/Views/TableExample.axaml) · [List View](../../samples/Alder.Avalonia.Gallery/Views/ListViewExample.axaml) · [Data Grid](../../samples/Alder.Avalonia.Gallery/Views/DataGridExample.axaml) |
| Browse a hierarchy or move files | Use `AlderTreeView` with hierarchical templates for general entities. Use `AlderFileTree` for file-oriented node state and move operations. Resolve restored selection and expansion from stable keys. | [Tree View](../../samples/Alder.Avalonia.Gallery/Views/TreeViewExample.axaml) · [File Tree](../../samples/Alder.Avalonia.Gallery/Views/FileTreeExample.axaml) |
| Move tasks through work states | Use `AlderKanban`. Bind columns and cards; apply the requested move to the app's data and persist the resulting column and order. | [Kanban](../../samples/Alder.Avalonia.Gallery/Views/KanbanExample.axaml) |
| Edit workflow structure and branches | Use `AlderWorkflowEditor` to design and check templates with approval, copy, and conditional nodes. Bind `SaveCommand` to store a draft in the host. The host resolves assignees and executes the workflow. Use `AlderStepper` when users simply move through predefined steps. | [Workflow Editor](../../samples/Alder.Avalonia.Gallery/Views/WorkflowEditorExample.axaml) |
| Schedule events or read a chronological history | Use `AlderAgenda` for events on a time grid and their edit requests. Use `AlderTimeline` for an activity or audit history ordered by events. Use date pickers when the task is just selecting a date or range. | [Agenda](../../samples/Alder.Avalonia.Gallery/Views/AgendaExample.axaml) · [Timeline](../../samples/Alder.Avalonia.Gallery/Views/TimelineExample.axaml) |
| Select a place and inspect geographic data | Use `AlderMap` to present layers and markers. Bind viewport and marker selection; keep the source of map layers and the business IDs of places in the application. | [Map](../../samples/Alder.Avalonia.Gallery/Views/MapExample.axaml) |
| Arrange dashboard tiles with their own content | Use `AlderWidget` for dashboard sections that present a named unit of content. Use `AlderCard` for a general standalone panel. Keep metric and layout preferences in application state. | [Widget](../../samples/Alder.Avalonia.Gallery/Views/WidgetExample.axaml) |

## Documents, images, and labels

| User task | Recommended controls and when to use them | Gallery examples |
| --- | --- | --- |
| Render prose, Markdown, or a standalone code sample | Use `AlderTypography` and text elements for structured application copy, `AlderMarkdown` for Markdown documents, and `AlderCodeBlock` for standalone highlighted code. Use `AlderKbd` to display a keyboard shortcut. | [Typography](../../samples/Alder.Avalonia.Gallery/Views/TypographyExample.axaml) · [Markdown](../../samples/Alder.Avalonia.Gallery/Views/MarkdownExample.axaml) · [Code Block](../../samples/Alder.Avalonia.Gallery/Views/CodeBlockExample.axaml) · [Kbd](../../samples/Alder.Avalonia.Gallery/Views/KbdExample.axaml) |
| Browse media or inspect an image closely | Use `AlderCarousel` to step through items. Use `AlderImageView` if the task requires zoom, pan, thumbnails, or an immersive preview. Use `AlderImage` for a static image. | [Carousel](../../samples/Alder.Avalonia.Gallery/Views/CarouselExample.axaml) · [Image View](../../samples/Alder.Avalonia.Gallery/Views/ImageViewExample.axaml) |
| Show people, teams, or a count on another element | Use `AlderAvatar` for a person and `AlderAvatarGroup` for multiple people. Anchor a compact count or status dot with `AlderBadge` and `AlderBadgeAnchor`. | [Avatar](../../samples/Alder.Avalonia.Gallery/Views/AvatarExample.axaml) · [Avatar Group](../../samples/Alder.Avalonia.Gallery/Views/AvatarGroupExample.axaml) · [Badge](../../samples/Alder.Avalonia.Gallery/Views/BadgeExample.axaml) |
| Display category chips or manage selectable tags | Use `AlderChip` for a compact status or category label. Use `AlderTag` for a standalone removable token and `AlderTagGroup` for a wrapping collection with selection and application-owned removal. | [Chip](../../samples/Alder.Avalonia.Gallery/Views/ChipExample.axaml) · [Tag](../../samples/Alder.Avalonia.Gallery/Views/TagExample.axaml) |

[Data controls integration guide](../guides/data-controls.md) · [Component catalog](../COMPONENTS.md)
