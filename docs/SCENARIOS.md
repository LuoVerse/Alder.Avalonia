# Choose Alder controls by scenario

**English** · [简体中文](SCENARIOS.zh-CN.md)

Start with the user's task, then choose the page structure, the controls for each region, and the layer that owns scrolling. Reuse the application's existing shell and theme when they fit. Check all public APIs against the version that the consumer resolves. [Cross-workspace setup](AI-USAGE.md)

## Find controls by task

Read the relevant topic before looking up individual APIs. Each topic links the user task to the closest controls, the conditions for choosing among them, and the Gallery implementation.

| Task area | Look here when you need to… |
| --- | --- |
| [Navigation and layout](scenarios/navigation-and-layout.md) | Choose a window or app shell, navigate between modules, resize panes, or organize expandable sections and surfaces. |
| [Forms, choices, dates, and colors](scenarios/forms-and-colors.md) | Validate a form, choose between fixed and editable input, upload files, or build date, time, and color fields. |
| [Actions, overlays, and feedback](scenarios/actions-and-feedback.md) | Place actions in a toolbar or menu, choose an overlay, or represent loading, progress, empty results, and errors. |
| [Data, media, and content](scenarios/data-and-content.md) | Choose a table, list, tree, board, agenda, or map, or present documents, images, and tags. |
| [Charts and metrics](scenarios/charts-and-metrics.md) | Match a chart to a comparison or show KPIs, trends, and capacity. |
| [AI conversations and documents](scenarios/chat-and-documents.md) | Compose a chat page, present streamed replies, record approvals, or display or edit documents. |

After selecting the controls, use their integration guides to wire the page. [Themes](guides/theming.md) · [Motion](guides/motion.md) · [Feedback](guides/feedback.md) · [MVVM](guides/mvvm-integration.md)

## Page combinations

| The user needs to… | Start with | Choose another control when… |
| --- | --- | --- |
| Navigate between application modules | [`AlderAppLayout` and `AlderSidebar`](#application-shell) | Use `AlderTabs` for views within one page. Use `AlderSegment` for a small set of mutually exclusive modes or filters. |
| Filter records, inspect one row, and act on many | [`AlderSearchField`, `AlderTable`, and `AlderActionBar`](#filtered-management-page) | Choose `AlderDataGrid` for fixed columns, row reordering, or server-side sorting. Use `AlderResizable` if the list and inspector need a user-adjustable split. |
| Change application preferences | [`AlderCellSelect` and `AlderCellSwitch`](#settings-page) | Use `AlderSelect` for a regular form field, and `AlderAutocomplete` or `AlderComboBox` if typing or suggestions are part of the interaction. |
| Send messages and follow streamed replies | [`AlderChatConversation` and `AlderPromptInput`](#conversation-page) | Use `AlderMarkdown` for a standalone read-only document or message body. Use the rich text editor for formatted document editing. |

### More page patterns

| Page | Layout and controls | State and checks |
| --- | --- | --- |
| Master–detail editor | Put `AlderListView` or `AlderTable` in the primary pane and detail content beside it. Use `AlderResizable` if users adjust the split. At compact widths, open details in a drawer or a separate view. [Data views](scenarios/data-and-content.md) · [Panels](scenarios/navigation-and-layout.md#panels-surfaces-and-windows) | Keep the selected business ID and the editor draft in the host. Give the list and detail bounded viewports when they scroll independently. [Runnable AXAML](../samples/Alder.Avalonia.Scenarios/Views/RecordEditorView.axaml) · [ViewModel](../samples/Alder.Avalonia.Scenarios/ViewModels/RecordEditorViewModel.cs) |
| Multi-step form | Place `AlderStepper` above an `AlderForm` for the active step. Group related fields with `AlderFieldset`. [Navigation](scenarios/navigation-and-layout.md#navigation-and-page-changes) · [Form validation](scenarios/forms-and-colors.md#general-editing-and-validation) | Keep draft data and step completion in the ViewModel. Validate before moving forward and focus the first invalid field. [Runnable AXAML](../samples/Alder.Avalonia.Scenarios/Views/ProjectSetupView.axaml) · [ViewModel](../samples/Alder.Avalonia.Scenarios/ViewModels/ProjectSetupViewModel.cs) |
| Monitoring dashboard | Place `AlderKpiGroup` before `AlderWidget` regions for trends and data. Choose a chart by the comparison users need. [Charts and metrics](scenarios/charts-and-metrics.md) | Bind all regions to the applied date range. At narrow widths, stack widgets and keep each chart measurable. [Runnable AXAML](../samples/Alder.Avalonia.Scenarios/Views/DashboardView.axaml) · [ViewModel](../samples/Alder.Avalonia.Scenarios/ViewModels/DashboardViewModel.cs) |
| Scheduler | Place date or range controls in the toolbar, `AlderAgenda` in the main viewport, and event fields in a dialog or drawer. [Planning](scenarios/data-and-content.md#records-hierarchies-and-planning) · [Date and time](scenarios/forms-and-colors.md#dates-times-and-colors) | Keep the visible period and edited event separate. Apply additions, moves, and edits to application data. |
| File or asset browser | Use `AlderFileTree` for navigation, `AlderListView` or item cards for results, and `AlderImageView` for inspecting images. [Data and media](scenarios/data-and-content.md) | Restore folder and item IDs, distinguish upload from browsing, and give zoom and pan their own viewport. |
| Long-form help or release notes | Render sections with `AlderMarkdown` in the reading viewport, expose section anchors, and connect `AlderFloatingToc` to that scroll host. Use `AlderCodeBlock` for standalone examples. [Documents](scenarios/chat-and-documents.md#run-states-and-document-content) · [Navigation](scenarios/navigation-and-layout.md#navigation-and-page-changes) | Keep section anchors stable and test navigation after content or window size changes. |

## Application shell

- Place module navigation in `AlderAppLayout.Sidebar` and the active view in `Content`. Put the page title or shell commands in `Navbar`. Use `Aside` for contextual content that belongs to the shell.
- Supply route objects through `AlderSidebarMenu.ItemsSource`, bind `AlderSidebar.SelectedItem` two-way, and resolve the active view from the route. Save a stable route key if the application restores navigation. Keep desktop sidebar preferences independent of the compact drawer's transient state.
- `SidebarCollapse="Icon"` provides a desktop rail. Give items icons and rail tooltips. The compact drawer reuses `Sidebar` unless the app supplies `MobileSidebar`. Check the toggle and dismissal with keyboard focus at a width below the shell's `SidebarBreakpoint`.
- The default `ScrollMode="Content"` is a fit for naturally scrolling pages. Use `ScrollMode="Host"` in a bounded shell when a page owns its scroll viewport, such as a table in a star-sized row.

[Runnable AXAML](../samples/Alder.Avalonia.Scenarios/Views/WorkspaceWindow.axaml) · [ViewModel](../samples/Alder.Avalonia.Scenarios/ViewModels/WorkspaceViewModel.cs) · [Gallery AppLayout](../samples/Alder.Avalonia.Gallery/Views/AppLayoutExample.axaml) · [Navigation guide](guides/navigation-and-actions.md#applayout-and-sidebar)

## Filtered management page

- Put the filter controls in an `Auto` row and the table in a `*` row under a finite-height host. Keep details and contextual actions in adjacent rows or use an inspector panel if users need to view it alongside the list. The example uses inline details to keep the same reading order at compact widths.
- Filter the application data in the ViewModel. Assign a stable business ID with `RowKeySelector` and bind `SelectedKeys` two-way. Define what happens to hidden selections before enabling bulk actions. The example keeps keys for visible rows and clears keys that disappear from the filtered result.
- Use `AlderActionBar.IsOpen` to reflect selection and bind `DismissCommand` to clear it. Show the single row's details only when exactly one selected key resolves. Keep command eligibility and updates on the ViewModel. Include an empty state with filters still accessible.
- Start with `AlderTable` for columns and selection. `AlderDataGrid` shares the column model and supports advanced cases like fixed columns, row reordering, and external sorting. Verify internal scrolling and row realization in a bounded viewport.

[Runnable AXAML](../samples/Alder.Avalonia.Scenarios/Views/WorkItemsView.axaml) · [ViewModel](../samples/Alder.Avalonia.Scenarios/ViewModels/WorkItemsViewModel.cs) · [Table and Data Grid guide](guides/data-controls.md#table-and-data-grid) · [Gallery Action Bar](../samples/Alder.Avalonia.Gallery/Views/ActionBarExample.axaml)

For a keyboard-first page or a narrow window with a short viewport, verify the [grid and detail focus path](guides/data-controls.md#keyboard-access-and-compact-details) and the [rendered detail template](guides/mvvm-integration.md#show-a-selected-record-with-a-typed-template).

## Settings page

- Group preferences by purpose in a single scrolling column. Use `AlderCellSelect` with `Label` and a two-way `SelectedItem` for a fixed set of choices. Use `AlderCellSwitch` with `Content`, optional `Description`, and two-way `IsChecked` for an on/off preference.
- Keep preference values in the application. Save stable option IDs and restore the matching option after loading the choices. Decide whether editing applies immediately or updates a draft that the user saves. The sample applies color theme changes immediately and keeps preferences in memory for the window session.
- Reserve enough space for row labels and keyboard focus. Test the select popup and dismissal when the page is scrolled and the window is narrow.

[Runnable AXAML](../samples/Alder.Avalonia.Scenarios/Views/SettingsView.axaml) · [ViewModel](../samples/Alder.Avalonia.Scenarios/ViewModels/SettingsViewModel.cs) · [Forms guide](guides/forms.md) · [Gallery Cell Select](../samples/Alder.Avalonia.Gallery/Views/CellSelectExample.axaml) · [Gallery Cell Switch](../samples/Alder.Avalonia.Gallery/Views/CellSwitchExample.axaml)

## Conversation page

- Give `AlderChatConversation` a bounded transcript region and place `AlderPromptInput` in a separate bottom row. Bind transcript entries and the input state. Add `AlderModelSelector` to the input's tools area if users can switch models.
- The application owns sending, streaming, cancellation, retry, approvals, and restoring history. Check initial, running, error, and restored states. Give an embedded read-only Markdown region its own appropriate viewport.

[Chat and Markdown guide](guides/chat-and-markdown.md) · [Gallery Conversation](../samples/Alder.Avalonia.Gallery/Views/ChatConversationExample.axaml) · [Gallery Prompt Input](../samples/Alder.Avalonia.Gallery/Views/PromptInputExample.axaml)
