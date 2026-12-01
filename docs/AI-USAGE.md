# Using Alder from another workspace

**English** · [简体中文](AI-USAGE.zh-CN.md)

Use the [Alder documentation index](../llms.txt) as the entry point for coding agents. If the checkout is outside the project's workspace, supply the path to its readable `llms.txt` or use the raw index URL. A user can put the instruction below in the consuming repository or add it to a single task.

## Match the project's reference

| Reference | Where to read |
| --- | --- |
| `PackageReference`, including central or transitive references | Check the resolved version for the target framework in `obj/project.assets.json` or run `dotnet package list --project MyApp.csproj --include-transitive`. Find the corresponding release under [tags](https://github.com/LuoVerse/Alder.Avalonia/tags). For a tag containing this index, fetch `https://raw.githubusercontent.com/LuoVerse/Alder.Avalonia/<tag>/llms.txt` and resolve its relative links under the same tag. |
| `ProjectReference` or a local source checkout | Resolve the path from the consuming project to the Alder source tree and read its root `llms.txt`. Resolve links within that checkout. |
| Older releases or custom packages | Open the catalog, Gallery and sources at the tag or commit used to build that package. Check the public API against the resolved assembly and its XML documentation when available. |

The [raw default-branch index](https://raw.githubusercontent.com/LuoVerse/Alder.Avalonia/main/llms.txt) can help locate a guide. Confirm every type and member against the consumed version before using it. For example, a new control in a source checkout can share the version string of an earlier preview package.

## Copy into the consumer project's AGENTS.md

~~~markdown
## Alder.Avalonia pages

Before implementing or changing an Avalonia page, check the project's existing
layout, theme, and resolved Alder.Avalonia reference. Read llms.txt from the
Alder checkout for a ProjectReference. For a PackageReference, find the
matching version at https://github.com/LuoVerse/Alder.Avalonia/tags and read
llms.txt and its linked docs from that tag. If the tag has no index, use its
catalog, Gallery, and public source or the resolved assembly XML docs.

Use the scenario guide to choose the page structure and controls. Start with
the matching examples. Confirm namespaces, binding types and modes, command
parameters, and which layer owns scrolling. Preserve the app's existing
navigation and theme conventions.

Build the consuming project against its existing dependency and check the
relevant narrow layout, keyboard path, and view states.
~~~

## Ask for a page

Give the agent the task, project path, and behavior that affects the choice. For example:

> In `MyApp.csproj`, build a work-item page with status and text filters, inline details for a single selected row, and one action for multiple selected rows. Keep filters visible while the rows scroll. Verify the page at the minimum supported window width.

The [scenario guide](SCENARIOS.md#filtered-management-page) leads to the table, selection and layout examples for this task. The [standalone sample](../samples/Alder.Avalonia.Scenarios/README.md) can run from source or be copied into another workspace and built with a package reference.
