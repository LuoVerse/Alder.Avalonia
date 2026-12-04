# Using Alder and coding agents in another workspace

**English** · [简体中文](AI-USAGE.zh-CN.md)

Give the coding agent the consumer `.csproj` path, the target page, and the expected behavior. Start at the [Alder documentation index](../llms.txt). Use the version resolved for the target framework in `obj/project.assets.json`. Before restore, read the docs for the version declared by the project and confirm the resolved version at build time. Share the repository instruction below or include it in a single task.

## Component entry points in 2.1.0

| Consumer task | Integration |
| --- | --- |
| Open a radial action menu | Bind `AlderRadialMenu.OpenDuration` as a `TimeSpan` and bind item commands. It is 600 ms by default. Set zero to open instantly. Confirmed actions clear their highlight on reopen. [Radial Menu](guides/navigation-and-actions.md#radial-menu) |
| Add a sidebar account menu | Place `AlderUserMenu` in `AlderSidebar.Footer`, including inside `AlderAppLayout`. Bind `ThemeMode` two-way to save the preference and set `AutoApplyTheme="False"` when the host applies it. Enable built-in sign-out with `ShowLogOut="True"` and bind `LogOutCommand`. Use `ItemsSource` for the remaining account actions. [Account menu guide](guides/navigation-and-actions.md#sidebar-account-menu) |
| Design approval workflows | Bind `AlderWorkflowEditor.Workflow` two-way, then bind `UserItems`, `RoleItems`, and `ConditionalTypes`. `SaveCommand` receives an `AlderWorkflowDefinition` snapshot. Call `ValidateWorkflow()` separately for completeness checks. Set `ShowAdvancedBranchConfiguration="False"` for one comparison with Match and Otherwise. Use `AllowedTimeoutActions` to expose AutoApprove, Wait and RouteToNode when required. Files containing AutoApprove or Wait use schema 8 and require 2.0.5 or a compatible reader. The host resolves role references and executes approvals and deadlines. [Integration and JSON](../samples/Alder.Avalonia.WorkflowPrototype/README.md) · [Gallery sources](components/examples/workflow-editor.md) |
| Edit report templates | Bind `AlderReportDesign.Document` two-way and supply records separately through `SampleData`. Read the `AlderReportDocument` contract for paper size, margins, and band positions. [Template and data](components/examples/report-design.md) · [Document API](components/generated/alder-report-document.api.md) |
| Connect model conversations | Bind the draft, send and stop commands, and request state on `AlderPromptInput`. Give `AlderChatConversation` a bounded viewport. The host owns model requests, cancellation, history, and tool calls. [Streaming and history](guides/chat-and-markdown.md) |
| Manage document tabs | Use the Compact variant of `AlderTabs`. The close command receives the item and the reorder command receives both indices. [Tabs guide](guides/navigation-and-actions.md#compact-workspace-tabs) |
| Select across result pages or load a tree on demand | Submit the full `SelectedKeys`. Track tree checks with `CheckedKeys` and pass cancellation through the child loader. [Pickers](guides/forms.md) · [Trees](guides/data-controls.md) |
| Validate an edit form | Use the form's `Submit` command or `TrySubmit()` for required checks. The host owns domain errors and persistence. [Form contract](components/alder-form.api.md) |

[Full release notes](releases/2.1.0.md)

## Start in a consumer repository

Copy the [consumer AGENTS.md](../samples/Alder.Avalonia.Scenarios/AGENTS.md) into a new application template, or merge its Alder section into the existing project instructions. After restore, read the resolved version from `obj/project.assets.json`. Open `https://luoverse.github.io/Alder.Avalonia/versions/<version>/llms.txt`. A published snapshot records its package version and documentation commit in `docs/source.json`.

For offline use, download `Alder.Avalonia.Docs-<version>.zip` from the same version directory or the GitHub release and extract it to `.alder-docs/<version>/` in the consumer. Give the agent the extracted `llms.txt` path and follow relative links to that version's API, Gallery AXAML, ViewModels, and sample data. For older releases without a snapshot, use the corresponding tag.

To run the desktop Gallery from the archive, put the `.nupkg` from the same release in a local package source and use it with your existing dependency cache. Run the commands from the extracted directory. Use the `packageVersion` recorded in `docs/source.json` and your actual source paths.

~~~sh
dotnet restore samples/Alder.Avalonia.Gallery -p:AlderPackageVersion=2.1.0 --source /path/to/release-packages --source /path/to/cached-dependencies
dotnet run --project samples/Alder.Avalonia.Gallery -p:AlderPackageVersion=2.1.0 --no-restore
~~~

The [example source index](components/examples.md) lists the view, sample data and supporting types. Command property rows identify the argument passed to `ICommand.Execute`. Follow the linked types for constructors and return values.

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

Build against the resolved dependency and check narrow layout, Light and
Dark, keyboard focus, reduced motion, and relevant request states.
~~~

## Ask for a page

Give the agent the task, project path, and behavior that affects the choice. For example:

> In `MyApp.csproj`, build a work-item page with status and text filters, inline details for a single selected row, and one action for multiple selected rows. Keep filters visible while the rows scroll. Verify the page at the minimum supported window width.

> In `MyApp.csproj`, add an approval template page using `AlderWorkflowEditor` from `.alder-docs/2.1.0/llms.txt`. Reuse the stable IDs of the existing staff and role catalogs. Save drafts through `SaveCommand` and expose completeness checks separately. Verify single-comparison amount branches, role countersignature, a dedicated timeout route, and destination and position restoration after reopening.

The [scenario guide](SCENARIOS.md#filtered-management-page) leads to the table, selection and layout examples for this task. The [standalone sample](../samples/Alder.Avalonia.Scenarios/README.md) can run from source or be copied into another workspace and built with a package reference.
