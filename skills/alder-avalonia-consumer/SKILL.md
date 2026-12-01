---
name: alder-avalonia-consumer
description: Design, implement, or review pages in an Avalonia app that consumes Alder.Avalonia. Select Alder controls by task, then verify version-specific AXAML, MVVM, theme, motion, and feedback contracts. Use for consumer applications that reference Alder.Avalonia, including dashboards, forms, settings, and data screens.
---

# Alder.Avalonia consumer apps

## Resolve the dependency and documentation

For a restored package, first read `.alder-docs/<version>/llms.txt` in the consumer repository or `https://luoverse.github.io/Alder.Avalonia/versions/<version>/llms.txt`. If that snapshot is unavailable, use the matching tagged documentation.

Check the target project, its target framework, and the actual Alder reference before choosing controls. For `ProjectReference`, open `llms.txt` in the referenced Alder checkout. For `PackageReference`, check the resolved version in `obj/project.assets.json` or with `dotnet package list --project MyApp.csproj --include-transitive`. Read `llms.txt` and its linked files from the matching Git tag in the [Alder repository](https://github.com/LuoVerse/Alder.Avalonia/tags). Older tags may require reading their catalog and Gallery code. Confirm APIs using the resolved assembly or its XML documentation.

Use the [Gallery documentation index](https://luoverse.github.io/Alder.Avalonia/llms.txt) to discover topics. Documentation there follows the published Gallery snapshot. Keep examples, source and references on the version selected for the consumer.

## Choose, wire, and verify

1. Open the scenario guide linked from the index. Pick a control for each page region and decide where scrolling lives. Search for both user terminology and class names. For example, search shell or drawer navigation for `AlderAppLayout`, fixed dropdown for `AlderSelect`, bulk actions for `AlderActionBar`, and pinned columns or server-side sorting for `AlderDataGrid`.
2. Find each class in the component API index linked from the version's `llms.txt`. Read the reference and Gallery example to confirm namespace, property types, defaults, binding modes, and command arguments. Follow the existing host theme and navigation. Use `xmlns:alder="using:Alder.Avalonia.Controls"` and load `AlderTheme` according to the theme guide.
3. Declare `x:DataType` for the view and item templates. Bind editable or selected values two-way. Derive pending, visibility, and command eligibility from the application state. Pass window-specific dialogs and notifications through an attached owner. Use Alder semantic brushes with `DynamicResource` and let the controls handle their built-in motion.
4. Build the consumer and exercise the actual task, including its minimum width, Light and Dark, keyboard activation and dismissal, relevant feedback states, and reduced motion. Verify the finite viewport for virtualized rows and stable keys after filtering, sorting, or reopening. Report which paths and package version were verified.
