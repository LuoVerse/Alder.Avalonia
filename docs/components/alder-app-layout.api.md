# AlderAppLayout

**English** · [简体中文](alder-app-layout.api.zh-CN.md)

Use this responsive shell when navigation, the active view, and optional context belong to the window. Use `AlderResizable` for a splitter inside one page and `AlderTabs` for switching views within one region.

[AppLayout.axaml](../../src/Alder.Avalonia/Themes/AppLayout.axaml)

## Minimal integration

Load `AlderTheme` and declare `alder`, the ViewModel and `x:DataType` in the containing view.

~~~xml
<alder:AlderAppLayout ScrollMode="Host" SidebarCollapse="Icon"
                      IsSidebarOpen="{CompiledBinding IsSidebarOpen, Mode=TwoWay}"
                      Content="{CompiledBinding ActiveRoute.Page}">
  <alder:AlderAppLayout.Sidebar>
    <alder:AlderSidebar Header="Workspace"
                        SelectedItem="{CompiledBinding ActiveRoute, Mode=TwoWay}">
      <alder:AlderSidebarMenu ItemsSource="{CompiledBinding Routes}" />
    </alder:AlderSidebar>
  </alder:AlderAppLayout.Sidebar>
</alder:AlderAppLayout>
~~~

`IsSidebarOpen` is a notifying `bool`; `ActiveRoute` is the selected route object in `Routes`, with `Page` resolved by an appropriate data template. See the full example for label and icon templates.

## Common API

Defaults are the registered values before themes, styles, or bindings override them.

| Member | Type | Default | Integration |
| --- | --- | --- | --- |
| `Sidebar` / `Navbar` / `Toolbar` / `Content` / `Aside` / `Footer` | `object?` | `null` | Place content in named regions. |
| `SidebarBreakpoint` / `AsideBreakpoint` | `double` | `768` / `1024` | Compact thresholds in DIPs. |
| `IsSidebarOpen` / `IsAsideOpen` | `bool` | `true` / `true` | TwoWay by default for desktop panels. |
| `SidebarWidth` / `AsideWidth` | `double` | `240` / `320` | TwoWay by default. Store widths if the panels are resizable. |
| `SidebarCollapse` | `AppLayoutSidebarCollapse` | `Icon` | Icon rail for desktop; OffCanvas and None are alternatives. |
| `ScrollMode` | `AppLayoutScrollMode` | `Content` | Host disables shell vertical scrolling for a bounded view with its own viewport. |
| `ActiveOverlay` | `AppLayoutOverlay` | `None` | Read-only compact overlay state; observe it separately from the desktop preference. |

## Verify

Test the rail, drawer at narrow widths, Escape and focus return. Verify the effective reduced-motion preference in the overlay. Give any nested grid a finite viewport.

[AXAML](../../samples/Alder.Avalonia.Scenarios/Views/WorkspaceWindow.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/WorkspaceViewModel.cs) · [Gallery](../../samples/Alder.Avalonia.Gallery/Views/AppLayoutExample.axaml) · [API source](../../src/Alder.Avalonia/Controls/Layout/AlderAppLayout.cs)

[Complete properties, events and command arguments](generated/alder-app-layout.api.md) · [Appearance and motion](generated/alder-app-layout.api.md#appearance-and-motion--外观与动效)
