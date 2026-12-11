# Using Alder and coding agents in another workspace

**English** · [简体中文](AI-USAGE.zh-CN.md)

Give the coding agent the consumer `.csproj` path, the target page, and the expected behavior. Start at the [Alder documentation index](../llms.txt). Use the version resolved for the target framework in `obj/project.assets.json`. Before restore, read the docs for the version declared by the project and confirm the resolved version at build time. Share the repository instruction below or include it in a single task.

## Component entry points in 2.2.0

| Consumer task | Integration |
| --- | --- |
| Edit a fixed-format field | Set `AlderMaskedTextBox.Mask`, bind formatted `Text`, and read `UnmaskedText` for entered characters. In a form, use `AlderFieldError.Target` to show required and incomplete-mask errors. [Masked text input](guides/forms.md#masked-text-input) · [Gallery source](components/examples/masked-text-box.md) |
| Reload a scrollable view | Wrap a bounded viewport in `AlderRefreshContainer`. Acquire a deferral before awaiting the load, pass `e.CancellationToken`, and complete the deferral in `finally`. Enable `IsMouseEnabled` for desktop drag or call `RequestRefresh()` from a button. [Pull to refresh](guides/navigation-and-actions.md#pull-to-refresh) · [Gallery source](components/examples/refresh-container.md) |
| Toggle a setting with related options | Bind `AlderToggleSplitButton.IsChecked` two-way, use `Command` for the primary action, and attach an `AlderMenuFlyout` with a localized `MenuButtonName`. [Toggle split button](guides/navigation-and-actions.md#toggle-split-button) · [Gallery source](components/examples/toggle-split-button.md) |
| Open a radial action menu | Bind `AlderRadialMenu.OpenDuration` as a `TimeSpan` and bind item commands. It is 600 ms by default. Set zero to open instantly. Confirmed actions clear their highlight on reopen. [Radial Menu](guides/navigation-and-actions.md#radial-menu) |
| Add a sidebar account menu | Place `AlderUserMenu` in `AlderSidebar.Footer`, including inside `AlderAppLayout`. Bind `ThemeMode` two-way to save the preference and set `AutoApplyTheme="False"` when the host applies it. Enable built-in sign-out with `ShowLogOut="True"` and bind `LogOutCommand`. Use `ItemsSource` for the remaining account actions. [Account menu guide](guides/navigation-and-actions.md#sidebar-account-menu) |
| Add password visibility or copy to an input | Set `ShowPasswordToggle` on a password field or `ShowCopyButton` on a non-password field. Both properties work with `AlderInput` and `AlderInputGroup`. Apply `AlderInputActionButtonTheme` to a custom suffix button to match the built-in actions. [Input actions](guides/forms.md#input-actions) |
| Design approval workflows | Bind `AlderWorkflowEditor.Workflow` two-way, then bind `UserItems`, `RoleItems`, and `ConditionalTypes`. `SaveCommand` receives an `AlderWorkflowDefinition` snapshot. Call `ValidateWorkflow()` separately for completeness checks. Set `ShowAdvancedBranchConfiguration="False"` for one comparison with Match and Otherwise. Use `AllowedTimeoutActions` to expose AutoApprove, Wait and RouteToNode when required. Files containing AutoApprove or Wait use schema 8 and require 2.0.5 or a compatible reader. The host resolves role references and executes approvals and deadlines. [Integration and JSON](../samples/Alder.Avalonia.WorkflowPrototype/README.md) · [Gallery sources](components/examples/workflow-editor.md) |
| Edit report templates | Bind `AlderReportDesign.Document` two-way and supply records separately through `SampleData`. Read the `AlderReportDocument` contract for paper size, margins, and band positions. Compact layouts stack the editor actions and use an icon for Sample data. [Template and data](components/examples/report-design.md) · [Document API](components/generated/alder-report-document.api.md) |
| Connect model conversations | Bind the draft, send and stop commands, and request state on `AlderPromptInput`. Give `AlderChatConversation` a bounded viewport. The host owns model requests, cancellation, history, and tool calls. [Streaming and history](guides/chat-and-markdown.md) |
| Show notifications | Bind the inbox to `AlderNotificationItem` records. Use `AlderWindowNotification.Show` with the owning window for pop-up messages. Set `WindowNotification.MaxCount` on that window to override the default of three per position. [Notification guide](guides/feedback.md#notification-center-and-window-notifications) |
| Manage document tabs | Use the Compact variant of `AlderTabs`. The close command receives the item and the reorder command receives both indices. [Tabs guide](guides/navigation-and-actions.md#compact-workspace-tabs) |
| Display QR codes or barcodes | Bind `Value` to text. Use `AlderQrCode.Size` for a QR preset, or set `Width` and `Height` explicitly on either control. Read `Status` after layout to handle `TooSmall`. Set `Format` and `ShowText` on `AlderBarcode`. [Codes guide](guides/data-controls.md#qr-codes-and-barcodes) |
| Select across result pages or load a tree on demand | Submit the full `SelectedKeys`. Autocomplete multi-select keeps the selection on one horizontally scrollable row. Track tree checks with `CheckedKeys` and pass cancellation through the child loader. [Pickers](guides/forms.md) · [Trees](guides/data-controls.md) |
| Validate an edit form | Use the form's `Submit` command or `TrySubmit()` for required checks. The host owns domain errors and persistence. [Form contract](components/alder-form.api.md) |

[Full release notes](releases/2.2.0.md)

## Button layouts and semantic colors in the current source

Set `AlderButton.Shape` to Capsule, Rounded, or SmallRadius, or set `CornerRadius` directly. Use `Layout="Vertical"` to put the icon on a separate tile above the label. Select a semantic `Color` with Soft or Solid, or use it to tint the icon of a Ghost button with `IsIconOnly="True"`. Bind the action to `Command`. The standard Outline button draws a 1 DIP border with a separate 2 DIP keyboard focus ring. Secondary fields use the theme’s translucent field fill. Primary Input, InputGroup, and TextArea share the Web hover tint and draw their focus rings against the field edge. Standard Select and Autocomplete keep their resting fill on keyboard focus and use the theme background in their 2 DIP ring gap. A focused ComboBox editor uses the accent ring while invalid. Use the released snapshot that matches your installed package. [Button guide](guides/navigation-and-actions.md#buttons) · [Button API](components/generated/alder-button.api.md)

## Shared button and input corners in the current source

Set `Shape` in AXAML or call `control.Shape = ButtonShape.Rounded` in C#. Use `Capsule`, `Rounded`, or `SmallRadius` for 24, 12, or 6 DIP, and `Default` for the existing theme. The preset is opt-in per control. Joined buttons use the radius only on exposed edges and fields also apply it to their focus outlines. [Buttons](guides/navigation-and-actions.md#buttons) · [Inputs](guides/forms.md#input-corner-presets)

## Tags in the current source

Bind `AlderTag.Color` to a `TagColor`, or set a preset name or hex value in AXAML. Combine it with Solid, Filled, or Outlined, and select Small, Medium, or Large. Use `AlderTagGroup` for inherited defaults and bind `RemoveCommand` to update the collection. [Tag guide](guides/data-controls.md#tags) · [Tag API](components/generated/alder-tag.api.md)

## Navigation and File Tree in the current source

- Hover-open Expandable Action Bar keeps the original action until the pointer moves. Menu flyouts retain the hovered row through small movements at its edge. The Primary Button uses the shared accent colors for its default and interaction fills. Dropdown starts its fade on the first composited frame at its final placement. Select prepares its standard popup on hover or focus, including layout of short text lists. Larger lists use virtualization. Select and Autocomplete keep the hover highlight continuous between adjacent enabled choices. Autocomplete draws its search focus outline immediately. [Navigation and actions](guides/navigation-and-actions.md) · [Motion](guides/motion.md)
- Use `AlderSidebarGroup` with a header to add an 8 DIP inset to grouped content in the expanded sidebar. The collapsed rail centers each navigation icon in its row. Use `AlderSidebarMenu` for nested navigation. Its `GuideLines` default is `Hidden`, with `Always` and `Hover` available. Unselected rows fade their neutral hover fill. The selection indicator slides across groups. In an icon rail, a branch opens a menu beside its icon and selecting a child keeps the sidebar collapsed. [Sidebar integration](guides/navigation-and-actions.md#applayout-and-sidebar) · [Sidebar Menu API](components/generated/alder-sidebar-menu.api.md)
- Bind `AlderBloomMenu.CloseLabel` to a localized accessible name. The compact close button uses a transparent resting surface and a neutral fill during interaction. [Bloom Menu](COMPONENTS.md#actions--menus)
- Use `AlderTabs Variant="Compact"` beside a Sidebar for a multi-page workspace. The default neutral panel gives `AlderCard` a distinct surface. `Background` styles the strip and `IndicatorBrush` styles the selected tab and its content surface. When the previous header is offscreen, the outline appears immediately on the clicked header. [Compact tabs guide](guides/navigation-and-actions.md#compact-workspace-tabs)
- Use `AlderFileTree` for file browsing and node moves. The default theme adds 3 DIP between visible rows at every level. [File Tree integration](guides/data-controls.md#file-tree) · [File Tree API](components/generated/alder-file-tree.api.md)
- Bind `AlderFloatingToc.ScrollHost` to the article's scroll viewer. Wheel input over the expanded panel stays inside it even at the list's scroll limits. [Floating TOC guide](guides/data-controls.md#other-data-displays)

## Forms in a Card in the current source

Use a default `AlderCard` with primary `AlderInput` and `AlderSelect` controls. The theme paints the card as one surface and supplies the field fills for Light and Dark. [Forms in cards](guides/forms.md#forms-in-cards)

## Table columns in the current source

Set `AlderTableColumn.Width="Auto"` in `AlderTable` and `AlderDataGrid` to fit the header and measured content. Keep the table in a bounded viewport so wide columns scroll horizontally. The header and rows share the same pixel-aligned scroll offset. Headers and data cells center by default with 6 DIP on each side. Ordinary fixed-height cells use 7 DIP of vertical padding. [Table layout and examples](guides/data-controls.md#column-sizing)

`AlderDataGrid` sizes Auto columns from all rows in the current loaded view before scrolling, including cells outside the viewport. With server paging, this applies to the rows in the supplied `ItemsSource`. [DataGrid API](components/alder-data-grid.api.md#common-api)

Set `RowHeight` when the rows have a consistent height so the scrollable table can reuse row containers in place. Use `AlderPagination.CurrentPage` as the page index for the table's data. The default active page uses accent text and fill, and the other page numbers use a neutral hover fill. [Pagination appearance](components/generated/alder-pagination.api.md#appearance-and-motion--外观与动效)

## DataGrid header filters and Radial Menu feedback in 2.1.3

Set `ShowFilterRow="True"` to enable column-specific filters in `AlderDataGrid`. Use `FilterKind` for text or checkbox filters and `IsActionColumn="True"` for columns that hold row actions. [Header filters](guides/data-controls.md#header-filters)

The Radial Menu center button keeps its resting color under the pointer. Sectors highlight on hover, tint during click confirmation, and show an outline for keyboard focus. [Radial Menu](guides/navigation-and-actions.md#radial-menu)

## Notifications in the current source

Bind the inbox to observable `AlderNotificationItem` records. Use `AlderWindowNotification.Show` for owner-scoped, manually managed messages and pass custom content for actions or progress. Each new notification slides in from its anchor as the visible stack makes room. Set the per-position capacity with `AlderWindow.WindowNotification.MaxCount` or `AlderWindowNotification.SetMaxCount`. At capacity the oldest message exits while the new one enters. [Notification integration](guides/feedback.md#notification-center-and-window-notifications)

## Start in a consumer repository

Copy the [consumer AGENTS.md](../samples/Alder.Avalonia.Scenarios/AGENTS.md) into a new application template, or merge its Alder section into the existing project instructions. After restore, read the resolved version from `obj/project.assets.json`. Open `https://luoverse.github.io/Alder.Avalonia/versions/<version>/llms.txt`. A published snapshot records its package version and documentation commit in `docs/source.json`.

For offline use, download `Alder.Avalonia.Docs-<version>.zip` from the same version directory or the GitHub release and extract it to `.alder-docs/<version>/` in the consumer. Give the agent the extracted `llms.txt` path and follow relative links to that version's API, Gallery AXAML, ViewModels, and sample data. For older releases without a snapshot, use the corresponding tag.

To run the desktop Gallery from the archive, put the `.nupkg` from the same GitHub Release in a local package source and use it with your existing dependency cache. This also works before NuGet.org offers the package for restore. Run the commands from the extracted directory. Use the `packageVersion` recorded in `docs/source.json` and your actual source paths.

~~~sh
dotnet restore samples/Alder.Avalonia.Gallery -p:AlderPackageVersion=2.2.0 --source /path/to/release-packages --source /path/to/cached-dependencies
dotnet run --project samples/Alder.Avalonia.Gallery -p:AlderPackageVersion=2.2.0 --no-restore
~~~

The [example source index](components/examples.md) lists the view, sample data and supporting types. Command property rows identify the argument passed to `ICommand.Execute`. Follow the linked types for constructors and return values.

For a visual preview, open **Appearance and motion** on the component reference. Read the selector alongside the theme value and follow the implementation for code-driven motion. Render the matching Gallery example with the resolved package and `AlderTheme`. The current documentation bundle records an appearance source fingerprint in `docs/source.json`. [Native preview instructions](components/appearance.md)

From the extracted ZIP or checkout root, create a desktop project with the instructions and runnable pages already present.

~~~sh
dotnet new install ./samples/Alder.Avalonia.Scenarios
dotnet new alder-workspace -n MyWorkspace
~~~

## Match the project's reference

| Reference | Where to read |
| --- | --- |
| `PackageReference`, including central or transitive references | Check the resolved version for the target framework in `obj/project.assets.json` or run `dotnet package list --project MyApp.csproj --include-transitive`. Read the local `.alder-docs/<version>/llms.txt`, then the Pages index at `versions/<version>/llms.txt`, then the [matching tag](https://github.com/LuoVerse/Alder.Avalonia/tags). Follow links within the chosen version. |
| `ProjectReference` or a local source checkout | Resolve the path from the consuming project to the Alder source tree and read its root `llms.txt`. Resolve links within that checkout. |
| Older releases or custom packages | Open the catalog, Gallery and sources at the tag or commit used to build that package. Check the public API against the resolved assembly and its XML documentation when available. |

The [raw default-branch index](https://raw.githubusercontent.com/LuoVerse/Alder.Avalonia/main/llms.txt) can help locate a guide. Confirm every type and member against the consumed version before using it. For example, a new control in a source checkout can share the version string of an earlier preview package.

## Gallery Markdown and reusable Agent Skill

The [Gallery text index](https://luoverse.github.io/Alder.Avalonia/llms.txt) links to Markdown and worked examples without loading the WebAssembly app. It identifies the source commit. For a package-pinned app follow the local, versioned Pages, then tag lookup order above.

Copy the entire [alder-avalonia-consumer skill](../skills/alder-avalonia-consumer/SKILL.md) folder into your agent's configured skills directory, or give the agent the file directly. For individual tasks, the repository instruction below is enough to locate the same documents.

## Integrate the page

1. Use the [scenario guide](SCENARIOS.md) to pick the page layout, each region's control, and its scroll host. Find the classes in the [component API index](components/index.md), then open the matching AXAML and C# Gallery examples.
2. Follow the [theme guide](guides/theming.md) for theme setup and local overrides. Use the [motion guide](guides/motion.md) to choose built-in motion and honor the same reduced-motion preference throughout the page.
3. Use the [feedback guide](guides/feedback.md) to map pending, progress, empty, failure, and success to the right control. Use the [MVVM guide](guides/mvvm-integration.md) to confirm binding modes, command parameters, and state ownership.
4. Build with the resolved dependency. Exercise narrow layout, Light and Dark, keyboard focus and dismissal, reduced motion, and the task's relevant request states.

## Connect a real AI request

1. Bind `AlderPromptInput.Text` two-way. `SendCommand` receives the draft text and `StopCommand` cancels the current request. Use `IsSubmitting` while accepting the submission and `IsRunning` while generating a reply. [Composer API](components/generated/alder-prompt-input.api.md)
2. Bind transcript entries to `AlderChatConversation.ItemsSource`. Create a streaming Markdown entry on the UI thread, forward text deltas into it, and complete the stream when the request ends. Store message bodies, stable IDs, and request outcomes in the host model to restore the conversation later. [Conversation API](components/generated/alder-chat-conversation.api.md) · [Streaming examples](guides/chat-and-markdown.md)
3. Handle model calls, credentials, retries, file uploads, and tool authorization in the host client or service. Verify send, stop, and reopen with the Gallery data before wiring the live model. [Gallery conversation example and ViewModel](components/examples/chat-conversation.md)
4. Give the agent the consumer project path, the expected send/stop/restore behavior, and the matching `llms.txt`. Validate with an existing local restore or use the release package and cached dependencies as local sources. For layout or motion, open **Appearance and motion** for the relevant control and preview it in the theme and viewport that the application uses. [Native preview](components/appearance.md)

## Copy into the consumer project's AGENTS.md

~~~markdown
## Alder.Avalonia pages

Before implementing or changing an Avalonia page, check the project's existing
layout, theme, and resolved Alder.Avalonia reference. Read llms.txt from the
Alder checkout for a ProjectReference. For a PackageReference, first read .alder-docs/<version>/llms.txt in this project, then
https://luoverse.github.io/Alder.Avalonia/versions/<version>/llms.txt.
If unavailable, find the matching version at https://github.com/LuoVerse/Alder.Avalonia/tags and read
llms.txt and its linked docs from that tag. If the tag has no index, use its
catalog, Gallery, and public source or the resolved assembly XML docs.

Use the scenario guide to choose the page structure and controls. Find each
class and Gallery example in the component API index. Confirm namespaces,
binding types and modes, command parameters, and which layer owns scrolling. Preserve the app's existing
navigation and theme conventions. Follow the theme, motion, feedback, and
MVVM integration guides linked from llms.txt. Bind application state to the
controls and reuse Alder's semantic resources and built-in motion.

Read the component's Appearance and motion section and enum values in the same snapshot.
Use the actual Alder controls and the matching Gallery example to render visual previews.
Build against the resolved dependency and check narrow layout, Light and
Dark, keyboard focus, reduced motion, and relevant request states.
~~~

## Ask for a page

Give the agent the task, project path, and behavior that affects the choice. For example:

> In `MyApp.csproj`, build a work-item page with status and text filters, inline details for a single selected row, and one action for multiple selected rows. Keep filters visible while the rows scroll. Verify the page at the minimum supported window width.

> In `MyApp.csproj`, add an approval template page using `AlderWorkflowEditor` from `.alder-docs/2.2.0/llms.txt`. Reuse the stable IDs of the existing staff and role catalogs. Save drafts through `SaveCommand` and expose completeness checks separately. Verify single-comparison amount branches, role countersignature, a dedicated timeout route, and destination and position restoration after reopening.

The [scenario guide](SCENARIOS.md#filtered-management-page) leads to the table, selection and layout examples for this task. The [standalone sample](../samples/Alder.Avalonia.Scenarios/README.md) can run from source or be copied into another workspace and built with a package reference.
