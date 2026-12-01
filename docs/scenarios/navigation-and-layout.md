# Navigation, windows, and layout

**English** · [简体中文](navigation-and-layout.zh-CN.md) · [Scenario overview](../SCENARIOS.md)

Choose the navigation level and layout contract first. Decide which pane owns scrolling and what remains visible at the minimum width.

## Navigation and page changes

| User task | Recommended controls and when to use them | Gallery examples |
| --- | --- | --- |
| Switch between application modules | `AlderAppLayout` with `AlderSidebar` for persistent navigation and a compact drawer. Bind `AlderSidebar.SelectedItem` to the active route. Add `AlderNavbar` for a horizontal top-level menu. | [App Layout](../../samples/Alder.Avalonia.Gallery/Views/AppLayoutExample.axaml) · [Sidebar](../../samples/Alder.Avalonia.Gallery/Views/SidebarExample.axaml) · [Navbar](../../samples/Alder.Avalonia.Gallery/Views/NavbarExample.axaml) |
| Switch between content views in one page | Start with `AlderTabs`. Choose `AlderExpandableTabs` when a compact icon strip should open a panel above the selected tab, or `AlderTabs` with `Variant="Morphing"` for that animated appearance. Restore selection by the application's tab key. | [Tabs](../../samples/Alder.Avalonia.Gallery/Views/TabsExample.axaml) · [Expandable Tabs](../../samples/Alder.Avalonia.Gallery/Views/ExpandableTabsExample.axaml) · [Morphing Tabs](../../samples/Alder.Avalonia.Gallery/Views/MorphingTabsExample.axaml) |
| Keep a few mutually exclusive modes visible | Use `AlderSegment` with stable `AlderSegmentItem.Key` values and bind `SelectedKey`. Choose tabs when each option owns a content view. | [Segment](../../samples/Alder.Avalonia.Gallery/Views/SegmentExample.axaml) |
| Navigate to a parent, a destination, or a section | Use `AlderBreadcrumbs` for the current route hierarchy, `AlderLink` for a destination, and `AlderFloatingToc` with `ScrollHost` and matching `AnchorKey` values for the headings of a long page. | [Breadcrumbs](../../samples/Alder.Avalonia.Gallery/Views/BreadcrumbsExample.axaml) · [Link](../../samples/Alder.Avalonia.Gallery/Views/LinkExample.axaml) · [Floating TOC](../../samples/Alder.Avalonia.Gallery/Views/FloatingTocExample.axaml) |
| Change result page or advance a wizard | Bind `CurrentPage` and `PageCount` on `AlderPagination` for paged results. Use `AlderStepper` when steps have business meaning and the workflow tracks completion. | [Pagination](../../samples/Alder.Avalonia.Gallery/Views/PaginationExample.axaml) · [Stepper](../../samples/Alder.Avalonia.Gallery/Views/StepperExample.axaml) |
| Animate replacement of a page, step, or detail | Bind `AlderTransitioningContentControl.Content`. Use the task's navigation direction for directional transitions and test with `AlderMotion.Reduced` enabled. | [Transitioning Content](../../samples/Alder.Avalonia.Gallery/Views/TransitioningContentExample.axaml) |

## Panels, surfaces, and windows

| User task | Recommended controls and when to use them | Gallery examples |
| --- | --- | --- |
| Keep a list beside a resizable inspector | Use `AlderResizable` with a handle between panels. Bind panel `Size` if the split must survive reopening. Choose a fixed `Grid` when users cannot resize the panels, or draw the inspector from `AlderAppLayout.Aside` when it belongs to the app shell. | [Resizable](../../samples/Alder.Avalonia.Gallery/Views/ResizableExample.axaml) · [App Layout](../../samples/Alder.Avalonia.Gallery/Views/AppLayoutExample.axaml) |
| Reveal optional details on demand | Use `AlderDisclosure` for one expandable section or `AlderDisclosureGroup` for a series of disclosure rows. Use `AlderAccordion` when collapsible sections make up the primary navigation through the content. | [Disclosure](../../samples/Alder.Avalonia.Gallery/Views/DisclosureExample.axaml) · [Disclosure Group](../../samples/Alder.Avalonia.Gallery/Views/DisclosureGroupExample.axaml) · [Accordion](../../samples/Alder.Avalonia.Gallery/Views/AccordionExample.axaml) |
| Group a section, card, or collection of records | Use `AlderSurface` as a general background and `AlderSeparator` between adjoining regions. Use `AlderCard` for a standalone content unit or `AlderItemCard` and `AlderItemCardGroup` for structured records. Reserve `AlderHoloCard` for content that benefits from pointer-driven depth. | [Surface](../../samples/Alder.Avalonia.Gallery/Views/SurfaceExample.axaml) · [Separator](../../samples/Alder.Avalonia.Gallery/Views/SeparatorExample.axaml) · [Card](../../samples/Alder.Avalonia.Gallery/Views/CardExample.axaml) · [Item Card](../../samples/Alder.Avalonia.Gallery/Views/ItemCardExample.axaml) · [Holo Card](../../samples/Alder.Avalonia.Gallery/Views/HoloCardExample.axaml) |
| Make offscreen content discoverable | Use `AlderScrollShadow` for edge cues and give the actual scroll host a finite viewport. Test both ends of travel and any nested scroll region. | [Scroll Shadow](../../samples/Alder.Avalonia.Gallery/Views/ScrollShadowExample.axaml) |
| Start an app or open a dedicated sign-in window | Use `AlderWindow` for a normal desktop window. Choose `AlderSalashWindow` for a dedicated sign-in flow with a result and handoff to the next window. Keep the flow's state in the application. | [SalashWindow](../../samples/Alder.Avalonia.Gallery/Views/SalashWindowExample.axaml) · [App Layout](../../samples/Alder.Avalonia.Gallery/Views/AppLayoutExample.axaml) |

[Navigation and actions guide](../guides/navigation-and-actions.md) · [Design system](../../DESIGN.md)
