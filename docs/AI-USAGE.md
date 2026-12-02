# Using Alder from another workspace

**English** · [简体中文](AI-USAGE.zh-CN.md)

Use the [Alder documentation index](../llms.txt) as the entry point for coding agents. If the checkout is outside the project's workspace, supply the path to its readable `llms.txt` or use the raw index URL. A user can put the instruction below in the consuming repository or add it to a single task.

## Component entry points in 2.0.3

| Consumer task | Integration |
| --- | --- |
| Add a sidebar account menu | Place `AlderUserMenu` in `AlderSidebar.Footer`, including when the sidebar is hosted by `AlderAppLayout`. The theme supplies the divider, indicator and Light, Dark and System selector. Bind `ThemeMode` two-way if the app saves a preference. Use `AutoApplyTheme="False"` when the host applies its own theme. [Account menu guide](guides/navigation-and-actions.md#sidebar-account-menu) |
| Edit report templates | Bind `AlderReportDesign.Document` two-way and supply records separately through `SampleData`. [Template and data](components/examples/report-design.md) |
| Manage document tabs | Use the Compact variant of `AlderTabs`. The close command receives the item and the reorder command receives both indices. [Tabs guide](guides/navigation-and-actions.md#compact-workspace-tabs) |
| Select across result pages or load a tree on demand | Submit the full `SelectedKeys`. Track tree checks with `CheckedKeys` and pass cancellation through the child loader. [Pickers](guides/forms.md) · [Trees](guides/data-controls.md) |
| Validate an edit form | Use the form's `Submit` command or `TrySubmit()` for required checks. The host owns domain errors and persistence. [Form contract](components/alder-form.api.md) |

[Full release notes](releases/2.0.3.md)

## Start in a consumer repository

Copy the [consumer AGENTS.md](../samples/Alder.Avalonia.Scenarios/AGENTS.md) into a new application template, or merge its Alder section into the existing project instructions. After restore, read the resolved version from `obj/project.assets.json`. Open `https://luoverse.github.io/Alder.Avalonia/versions/<version>/llms.txt`. A published snapshot records its package version and documentation commit in `docs/source.json`.

For offline use, download `Alder.Avalonia.Docs-<version>.zip` from the same version directory or the GitHub release and extract it to `.alder-docs/<version>/` in the consumer. Start at the extracted `llms.txt`. The bundle includes the scenario project, Gallery views, ViewModels, sample data and referenced API sources. To run the scenarios from the bundle, pass `-p:AlderPackageVersion=<version>` and restore from a feed or package cache containing the dependencies. Older releases without snapshots use the tagged index below.

To run the desktop Gallery from the extracted archive, use the command below with the `packageVersion` recorded in `docs/source.json`. The ZIP includes the examples, images, map data, language catalogs and C# source generator. Restore NuGet dependencies before disconnecting.

~~~sh
dotnet run --project samples/Alder.Avalonia.Gallery -p:AlderPackageVersion=2.0.3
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

The [scenario guide](SCENARIOS.md#filtered-management-page) leads to the table, selection and layout examples for this task. The [standalone sample](../samples/Alder.Avalonia.Scenarios/README.md) can run from source or be copied into another workspace and built with a package reference.
