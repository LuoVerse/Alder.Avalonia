---
name: alder-avalonia-consumer
description: Design, implement, or review pages in an Avalonia app that consumes Alder.Avalonia. Select Alder controls by task, then verify version-specific AXAML, MVVM, theme, motion, and feedback contracts. Use for consumer applications that reference Alder.Avalonia, including dashboards, forms, settings, and data screens.
---

# Alder.Avalonia consumer apps

## Resolve the dependency and documentation

Check the consuming project and its target framework. For ProjectReference, read the referenced checkout’s `llms.txt`. For PackageReference, read the resolved version in `obj/project.assets.json` or run `dotnet package list --project MyApp.csproj --include-transitive`. Use these sources in order and follow relative links within the same version.

1. The extracted archive at `.alder-docs/<version>/llms.txt` in the consumer project.
2. The public snapshot at `https://luoverse.github.io/Alder.Avalonia/versions/<version>/llms.txt`. Its source metadata records the package version.
3. The [matching Git tag](https://github.com/LuoVerse/Alder.Avalonia/tags). For older tags without an index, check that tag’s Gallery, sources and the installed assembly XML docs.

## Choose, wire, and verify

1. Open the scenario guide linked from the index. Pick a control for each page region and decide where scrolling lives. Search for both user terminology and class names. For example, search shell or drawer navigation for `AlderAppLayout`, fixed dropdown for `AlderSelect`, bulk actions for `AlderActionBar`, and pinned columns or server-side sorting for `AlderDataGrid`.
2. Find each class in the component API index linked from the version's `llms.txt`. Read the reference and Gallery example to confirm namespace, property types, defaults, binding modes, and command arguments. Follow the existing host theme and navigation. Use `xmlns:alder="using:Alder.Avalonia.Controls"` and load `AlderTheme` according to the theme guide.
3. Declare `x:DataType` for the view and item templates. Bind editable or selected values two-way. Derive pending, visibility, and command eligibility from the application state. Pass window-specific dialogs and notifications through an attached owner. Use Alder semantic brushes with `DynamicResource` and let the controls handle their built-in motion.
4. Build the consumer and exercise the actual task, including its minimum width, Light and Dark, keyboard activation and dismissal, relevant feedback states, and reduced motion. Verify the finite viewport for virtualized rows and stable keys after filtering, sorting, or reopening. Report which paths and package version were verified.

For a visual preview, use the component reference's **Appearance and motion** section. Trace the selected variant and state to the Light/Dark resource or the linked code, then render the matching Gallery example using the actual package and `AlderTheme`. [Native preview instructions](../../docs/components/appearance.md)

For report templates, open the version's ReportDesign example manifest to get both the template JSON and the sample records. For a document workspace, check the Tabs guide for Compact close and reorder command parameters. For forms and data pickers, distinguish required-field errors from ViewModel errors, and retain keyed selections across result pages. For trees, bind checked keys independently of the selected row and honor the child loader's cancellation token.

For fixed-format fields, use the [masked input guide](../../docs/guides/forms.md#masked-text-input) to distinguish formatted `Text` from `UnmaskedText`. For [pull to refresh](../../docs/guides/navigation-and-actions.md#pull-to-refresh), reuse the content's scroll viewport and complete the event deferral when the host finishes. For a [toggle with options](../../docs/guides/navigation-and-actions.md#toggle-split-button), bind the primary state two-way and attach the related options to `Flyout`.

For workflow templates, read the [binding and JSON guide](../../samples/Alder.Avalonia.WorkflowPrototype/README.md) and [Gallery source manifest](../../docs/components/examples/workflow-editor.md). Bind `Workflow` two-way and map the directory's stable IDs. Save the `AlderWorkflowDefinition` snapshot from `SaveCommand` and use `ValidateWorkflow()` separately. Verify parallel branches and save/reopen. Keep execution and role resolution in the host.

For model conversations, follow the [chat and Markdown guide](../../docs/guides/chat-and-markdown.md) and the [Gallery conversation sources](../../docs/components/examples/chat-conversation.md) for the resolved version. Bind draft text, send and stop commands, and request state. Verify streaming, cancellation, saved messages, and tool-approval display using the host's records. Open the matching API's **Appearance and motion** section for visual or motion changes.

Place the account menu in the sidebar footer. Set `AutoApplyTheme="False"` when a ViewModel or local theme scope applies the bound theme preference. For built-in sign-out, set `ShowLogOut="True"` and bind `LogOutCommand`. Reserve `Items` or `ItemsSource` for other actions. Check the popup layout against the resolved version's guide. [Sidebar account menu](../../docs/guides/navigation-and-actions.md#sidebar-account-menu)

Use the resolved version's guides to check `AlderSidebarMenu.GuideLines` and the default `AlderFileTree` row spacing. Set guide visibility explicitly if the application relies on a particular setting across versions. [Sidebar layout](../../docs/guides/navigation-and-actions.md#applayout-and-sidebar) · [File Tree layout](../../docs/guides/data-controls.md#file-tree)
