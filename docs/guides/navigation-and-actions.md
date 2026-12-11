# Navigation, overlays, and action bars

**English** · [简体中文](navigation-and-actions.zh-CN.md)

## AppLayout and Sidebar

Use `AlderAppLayout` to host `Sidebar`, `Navbar`, `Toolbar`, `Content`, `Aside`, and `Footer`. Organize sidebar items with `AlderSidebarGroup` and `AlderSidebarMenu`. Set `IsSearchEnabled` to enable search across the sidebar. Bind `AlderSidebar.SelectedItem` to the navigation model and use the selected item's route to open content.

In the current theme, a titled `AlderSidebarGroup` adds an 8 DIP leading inset to its content in the expanded sidebar. The icon rail centers both its rows and their icons, including when motion is enabled. Each submenu level adds 16 DIP. `AlderSidebarMenu.GuideLines` defaults to `Hidden`. Set `GuideLines="Always"` to show the vertical guides or `GuideLines="Hover"` to show them on hover. [Sidebar Group API](../components/generated/alder-sidebar-group.api.md) · [Sidebar Menu API](../components/generated/alder-sidebar-menu.api.md)

With `SidebarCollapse="Icon"`, clicking a collapsed branch opens its children beside the icon. A left sidebar opens the menu to the right. Choosing a child updates the same selection and leaves the rail collapsed. Press `Enter` on a focused branch to open its menu and `Escape` to close it. In an expanded sidebar, children open inline and move the following rows.

Gallery opens the Sidebar and AppLayout examples at the top of the page, including when its window is narrow. The selected background slides between rows in the scrolling area, including across group gaps. Unselected rows fade in and out using a fixed neutral hover color. Reduced motion applies the hover fill and selection position immediately.

Save the route key and separate sidebar preferences, such as whether the desktop sidebar was left open. Load the available routes before restoring the saved item. For an invalid route, open the application's default page. Let the compact layout determine whether the sidebar is initially expanded on mobile. [AppLayout example](../../samples/Alder.Avalonia.Gallery/Views/AppLayoutExample.axaml) · [Sidebar example](../../samples/Alder.Avalonia.Gallery/Views/SidebarExample.axaml) · [Navigation binding ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/NavigationBindingViewModel.cs)

| Control | Data and restoration |
| --- | --- |
| Tabs, Expandable Tabs, Morphing Tabs | Build tabs and content from models or templates and bind the current selection. Save a tab key and resolve it to the item or index after loading the tabs. [Tabs](../../samples/Alder.Avalonia.Gallery/Views/TabsExample.axaml) · [Expandable](../../samples/Alder.Avalonia.Gallery/Views/ExpandableTabsExample.axaml) · [Morphing](../../samples/Alder.Avalonia.Gallery/Views/MorphingTabsExample.axaml) |
| Segment | Assign a stable `AlderSegmentItem.Key` and bind `SelectedKey` two-way. A saved key restores the same selection if the options are reordered. [Example](../../samples/Alder.Avalonia.Gallery/Views/SegmentExample.axaml) |
| Stepper, Pagination | Derive the current step and completion states from the flow model. For pagination, use `CurrentPage` and `PageCount` and restore or reset the page number based on the new result count. [Stepper](../../samples/Alder.Avalonia.Gallery/Views/StepperExample.axaml) · [Pagination](../../samples/Alder.Avalonia.Gallery/Views/PaginationExample.axaml) |

Pagination highlights the page indicated by `CurrentPage`. With the default `ActivePageVariant="Tertiary"`, the current page uses `AlderSoft` for its surface, `AlderSoftInk` for the label and `AlderSoftHoverTint` for interaction feedback. Other page buttons use Ghost with the `AlderNeutral` hover fill. These brushes resolve in both Light and Dark. The host supplies the records for the selected page. [Pagination API](../components/generated/alder-pagination.api.md) · [Theme source](../../src/Alder.Avalonia/Themes/Pagination.axaml)
| Accordion, Disclosure | Compose headings, expandable items, and content. Associate expansion state with stable item keys where needed. [Accordion](../../samples/Alder.Avalonia.Gallery/Views/AccordionExample.axaml) · [Disclosure Group](../../samples/Alder.Avalonia.Gallery/Views/DisclosureGroupExample.axaml) |
| Breadcrumbs, Navbar, Link | Generate navigation from the application's routes and current page. Use links or commands to navigate. [Breadcrumbs](../../samples/Alder.Avalonia.Gallery/Views/BreadcrumbsExample.axaml) · [Navbar](../../samples/Alder.Avalonia.Gallery/Views/NavbarExample.axaml) · [Link](../../samples/Alder.Avalonia.Gallery/Views/LinkExample.axaml) |

### Sidebar account menu

Put `AlderUserMenu` in `AlderSidebar.Footer`, including inside an `AlderAppLayout` sidebar or its sidebar template. The sidebar theme supplies a divider above the trigger, the InlineSelect indicator, and a 188-DIP popup that opens to the right and aligns with the trigger's bottom edge. The popup can flip with its `MenuGap` preserved.

The built-in `AlderSegment` sits directly below the avatar and account details. Selecting Light, Dark, or System keeps the popup open. Bind `ThemeMode` two-way to store the preference. With the default `AutoApplyTheme="True"`, the menu updates the app and its window. Set `AutoApplyTheme="False"` when the host or a local `ThemeVariantScope` applies the theme. Set `ShowThemeSwitcher="False"` to hide the selector.

Place custom actions in `Items` or `ItemsSource`. They scroll between the theme selector and the footer. Set `ShowLogOut="True"` to pin the built-in sign-out action at the bottom, even when the menu has no custom actions. This option defaults to `False`. Bind `LogOutCommand` and an optional `LogOutCommandParameter`, or handle `LogOutRequested`. Override `LogOutText` to change the label. [Sidebar example](../../samples/Alder.Avalonia.Gallery/Views/SidebarBindingExample.axaml) · [AppLayout example](../../samples/Alder.Avalonia.Gallery/Views/AppLayoutExample.axaml)

## Compact workspace tabs

Use `AlderTabs Variant="Compact"` for a top document strip. Bind `ItemsSource` and two-way `SelectedItem`. Set `AlderTabItem.CanClose` on each container. `CloseTabCommand` receives the source item. `ReorderTabCommand` receives an `AlderTabReorderRequest`; move the item from `OldIndex` to `NewIndex` in the host collection. Reordering another header preserves the current document.

The current neutral palette gives the strip and content panel separate surfaces. In Light theme, the strip is `#E9E9EC` and the selected tab and panel use `#F1F1F3`. In Dark theme, these colors are `#202024` and `#0C0C0F`. The panel color separates default cards from the page by surface color even when the card shadow is faint. Set `Background` to override the strip and `IndicatorBrush` to override the selected tab and panel together.

Arrow keys switch pages, Alt with Left or Right reorders, and Delete closes an eligible tab. The selected header skips keyboard focus and keeps its selected appearance on hover. The close button has its own hit target. Overflow arrows appear at narrow widths.

The selected outline slides between visible headers in 150 ms. When the previous header is outside the strip viewport, the outline appears at the clicked header on the first rendered frame. Selecting a fully visible header keeps the scroll position. The content crossfades with a short vertical movement. Reduced motion places the outline immediately and keeps the content fade. [Gallery example](../components/examples/tabs.md)

## Transitioning Content

Bind the current page, step, or detail object to `AlderTransitioningContentControl.Content`. Use `ContentTemplate` for pages of the same type or declare templates for different types in `DataTemplates`. The first content appears immediately. Replacing `Content` plays the transition.

```xml
<alder:AlderTransitioningContentControl
    Transition="Slide" MinHeight="180" Padding="18"
    Content="{CompiledBinding CurrentPage}"
    ContentTemplate="{StaticResource PageTemplate}"
    IsTransitionReversed="{CompiledBinding IsNavigatingBack}" />
```

Update `IsNavigatingBack` before replacing `CurrentPage`. By default, navigation moves forward. The horizontal slide enters from the right, the rise enters from below, and the reveal starts on the left. These directions reverse when going back. Use `Height` to size the preview area or `MinHeight` to reserve space for shorter content. Set the outer frame with `Background`, `BorderBrush`, `BorderThickness`, and `CornerRadius`, and set content spacing with `Padding`.

| `Transition` | Default duration | Behavior |
| --- | ---: | --- |
| `CrossFade` | 180 ms | Fades both layers in place. This is the default. |
| `Slide` | 260 ms | Slides both pages horizontally by the same distance. |
| `Rise` | 220 ms | Moves the incoming content by 24 DIP with a crossfade. |
| `Scale` | 240 ms | Shrinks the old content slightly and scales the new content from 94% to full size. |
| `Blur` | 260 ms | Blurs the old content and brings the new content into focus. |
| `Reveal` | 300 ms | Moves a horizontal mask boundary across the viewport, revealing the new page while the old page remains on the other side. |
| `None` | Instant | Shows new content immediately. |

`Duration` accepts a bindable `TimeSpan?`. For example, `Duration="0:0:0.4"` sets it to 400 ms, and zero switches content immediately. Setting `AlderMotion.Reduced="True"` on the window or any ancestor gives an in-place crossfade of at most 120 ms. Use inherited `PageTransition` to supply a custom Avalonia transition. To release resources when a page finishes exiting, subscribe to `TransitionCompleted` and check `HasRunToCompletion` and `From`.

The Gallery has separate Preview, AXAML, and C# tabs for all six animated transitions. Each example lets you navigate both ways among Overview, Activity, and Releases, try slow motion, and enable reduced motion. [Gallery example](../../samples/Alder.Avalonia.Gallery/Views/TransitioningContentExample.axaml) · [Binding ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/TransitioningContentViewModel.cs)

## Resizable

Alternate `AlderResizablePanel` and `AlderResizableHandle` inside `AlderResizable`. The example below lays out two panels horizontally. Use `GridLength?` for the ViewModel's `SidebarSize` and `bool` for `SidebarCollapsed`.

```xml
<alder:AlderResizable>
  <alder:AlderResizablePanel DefaultSize="240" MinSize="160" IsCollapsible="True"
                              Size="{CompiledBinding SidebarSize, Mode=TwoWay}"
                              IsCollapsed="{CompiledBinding SidebarCollapsed, Mode=TwoWay}">
    <TextBlock Text="Sidebar" />
  </alder:AlderResizablePanel>
  <alder:AlderResizableHandle />
  <alder:AlderResizablePanel DefaultSize="*">
    <TextBlock Text="Content" />
  </alder:AlderResizablePanel>
</alder:AlderResizable>
```

Persist the size and unit together, such as 240 DIP or 1 star. Restore a `GridLength` and initialize `IsCollapsed` from the saved state. On first open, leave `Size` unset to use `DefaultSize`. To remember the size before collapse, store the last expanded size separately in the application. [Layout example](../../samples/Alder.Avalonia.Gallery/Views/ResizableExample.axaml) · [Resize binding ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/ResizableViewModel.cs)

## Pull to refresh

Use `AlderRefreshContainer` around a bounded viewport. It reuses a direct scroll viewer or the viewport of a list, tree, or Alder table. Set `UseContentScrollViewer` for custom content that already owns its scrolling. The default template uses an `AlderScrollViewer` for other content.

Pull down from the top and release after reaching `PullThreshold` (64 DIP by default). At rest, content starts at the top of the viewport. The indicator fades in as the pull creates space, and its chevron turns at the threshold. Pulling beyond the threshold gradually adds resistance. During a refresh deferral, a spinner rotates beside the status text. On completion or cancellation, the indicator fades as the content settles back over 240 ms. This translation preserves scroll offset and row layout. Mouse dragging is opt-in with `IsMouseEnabled`. A desktop button can call `RequestRefresh()` regardless of scroll position.

Handle `RefreshRequested` and acquire `e.GetDeferral()` before awaiting. Complete it in `finally`, use `e.CancellationToken` to stop work when the container detaches, and handle load failures in the view model. Requests made while a refresh is active return false. Bind `IsRefreshing` to disable other refresh triggers if needed. With reduced motion, content still follows the pull and moves directly to the next position on release and completion. The status icon remains static during refresh.

[Gallery example](../../samples/Alder.Avalonia.Gallery/Views/RefreshContainerExample.axaml) · [Component API](../components/generated/alder-refresh-container.api.md)

## Command Palette

Populate `AlderCommand.Groups` with `AlderCommandGroup` objects. Define each action with `Label`, `Keywords`, and `Command`, or use nested `Groups` for a submenu. Open the palette with `ShowAsync(owner)`.

```csharp
using System.Threading.Tasks;
using System.Windows.Input;
using Alder.Avalonia.Controls;
using Avalonia.Controls;

static Task<DialogResult> ShowCommandsAsync(Control owner, ICommand openSettings)
{
    var palette = new AlderCommand
    {
        Groups = new[]
        {
            new AlderCommandGroup
            {
                Heading = "Application",
                Items = new[]
                {
                    new AlderCommandItem
                    {
                        Label = "Open settings",
                        Keywords = "preferences",
                        Command = openSettings
                    }
                }
            }
        }
    };
    return palette.ShowAsync(owner);
}
```

Store application command IDs for favorites and history, and resolve them through the current command registry. Reset transient state such as the search query and the active keyboard item when the palette closes. [Command example](../../samples/Alder.Avalonia.Gallery/Views/CommandExample.axaml) · [Groups, submenus, and preview ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/CommandViewModel.cs)

## Dialog, Drawer, Sheet, and menus

Provide a `DialogHost` for overlays, then await `Dialog.ShowModalAsync`, `Drawer.ShowAsync`, `Sheet.ShowAsync`, or `MessageBox.ShowAsync`. For a standalone desktop window, use `Dialog.ShowWindowAsync`. Keep a temporary draft for dialog forms and commit it after confirmation. To restore unsubmitted edits, persist the draft and record ID and recreate the dialog content on load.

```csharp
using System.Threading.Tasks;
using Alder.Avalonia.Controls;
using Avalonia.Controls;

static async Task<bool> ConfirmAsync(Control owner)
{
    var result = await MessageBox.ShowAsync(
        "Save your changes?",
        new MessageBoxOptions { Buttons = DialogButtons.YesNo },
        owner: owner);
    return result == DialogResult.Yes;
}
```

| Scenario | Integration |
| --- | --- |
| Dialog, Drawer, Sheet | Create content from a view or ViewModel. Choose a modal confirmation, side panel, or edge-aligned surface for the task. [Dialog](../../samples/Alder.Avalonia.Gallery/Views/DialogExample.axaml) · [Drawer](../../samples/Alder.Avalonia.Gallery/Views/DrawerExample.axaml) · [Sheet](../../samples/Alder.Avalonia.Gallery/Views/SheetExample.axaml) |
| Context Menu, Popover, Bloom Menu | Use the trigger to provide the application context and bind each item's command and parameters. Use open state to control the current interaction. [Context Menu](../../samples/Alder.Avalonia.Gallery/Views/ContextMenuExample.axaml) · [Popover](../../samples/Alder.Avalonia.Gallery/Views/PopoverExample.axaml) · [Bloom Menu](../../samples/Alder.Avalonia.Gallery/Views/BloomMenuExample.axaml) |
| Emoji Picker | Bind `SelectedEmoji` and supply a writable list of recent choices through `RecentEmojis`. Persist emoji strings and populate the list on reopen. [Example](../../samples/Alder.Avalonia.Gallery/Views/EmojiPickerExample.axaml) |
| Toast, Tooltip, Hover Card | Show a toast based on an action's result. Use the current element and its data to populate tooltips and hover cards. [Toast](../../samples/Alder.Avalonia.Gallery/Views/ToastExample.axaml) · [Tooltip](../../samples/Alder.Avalonia.Gallery/Views/ToolTipExample.axaml) · [Hover Card](../../samples/Alder.Avalonia.Gallery/Views/HoverCardExample.axaml) |

### Menu pointer feedback

The default `AlderDropdownFlyout`, `AlderMenuFlyout`, and `AlderContextMenu` retain the current row highlight through small pointer movements at a row boundary. The highlight transfers on entry to the next row. Keyboard navigation switches back to the focused menu item. Dropdown starts its fade with the first composited frame at its final size and position. Reduced motion shows or hides the final popup surface immediately.

## Buttons

Bind `Command` and `CommandParameter` for the action and `IsPending` for in-flight work. `AlderButton` starts with the Primary variant and the Horizontal layout. The horizontal button has a minimum height of 36 DIP in Medium and 32 DIP in Small. Set `Shape="Capsule"`, `Shape="Rounded"`, or `Shape="SmallRadius"` for 24, 12, or 6 DIP. Set `CornerRadius` directly to use a custom value.

To give buttons and fields the same radius, set `Shape` to `Capsule` (24 DIP), `Rounded` (12 DIP), or `SmallRadius` (6 DIP). AlderButton, ToggleButton, Toggle Split Button, and ButtonGroup accept the preset. The group forwards it to its buttons, and joined buttons round their exposed edges. Set the preset on a checkbox or radio button card item to round its surface. A local `CornerRadius` on a button takes precedence. [Input corner presets](forms.md#input-corner-presets)

`Variant="Soft"` and `Variant="Solid"` use `Color`. Choose Neutral, Success, Info, Warning, or Error. Neutral is the default semantic color. The theme provides light and dark fills for rest, hover, and press, a visible keyboard focus ring, and neutral disabled colors. Primary uses `AlderAccent` (#0485F7) at rest and `AlderAccentHover` (#3592F9) on hover, press, and keyboard focus. The default `AlderOnAccent` foreground (#FCFCFC) and both fills match the HeroUI Web default Primary palette. Danger uses the Alder danger brushes. Standard horizontal buttons use a 2 DIP blue keyboard focus ring with a 2 DIP gap. Joined buttons draw their focus ring inside the segment. Outline keeps its 1 DIP border in all interaction states. Standard Tertiary and Ghost use `AlderMuted`.

For an icon-only Ghost button, set `IsIconOnly="True"` (or `Classes="icon"`) and choose a semantic `Color` to set the icon's foreground. Neutral and disabled buttons use the standard Ghost foreground. The surface stays transparent at rest and uses the usual neutral interaction fill. An icon control with its own explicit foreground keeps that brush.

```axaml
<alder:AlderButton Variant="Ghost" IsIconOnly="True" Color="Error"
                   Icon="{StaticResource AlderIconTrash}" AutomationProperties.Name="Delete" />
```

Use `Layout="Vertical"` for an icon tile above a separate label. The tile measures 40, 48, or 56 DIP square in Small, Medium, or Large. Its default corner radius is 12 DIP. Capsule gives the tile a circular shape, and `CornerRadius` overrides the tile radius. The tile and the label share one command and one tab stop. During pending, the spinner takes the icon slot. A vertical button with no icon keeps its label and collapses its empty tile. Set `AutomationProperties.Name` when a button has no visible label. In a button group, set `Joined="False"` to space vertical items independently.

```axaml
<alder:AlderButton Layout="Vertical" Shape="Rounded"
                   Variant="Soft" Color="Info" Size="Small"
                   Icon="{StaticResource AlderIconInfo}" Content="View details"
                   Command="{CompiledBinding ViewDetailsCommand}" />
```

[Button API](../components/generated/alder-button.api.md) · [Gallery examples](../components/examples/button.md)

## Toggle split button

`AlderToggleSplitButton` joins a toggle with a menu arrow. Bind `IsChecked` two-way, use `Command` for the primary action, and assign an `AlderMenuFlyout` to `Flyout`. The default menu aligns its leading edge with the whole split button and flips above it when needed. Explicit flyout placement uses the same full-button anchor. Opening or dismissing the menu preserves the primary state. Menu items may explicitly set that state when applying a preset.

Set `MenuButtonName` for a contextual accessible name. The two parts take focus independently. Down on the arrow or Alt+Down on the control opens the menu. Escape closes it. Small, Medium, and Large draw 12, 14, and 16 DIP icons and keep the standard 32, 36, and 40 DIP arrow targets. Light and Dark share the same geometry and use the theme's selected brushes on the primary segment.

[Gallery example](../../samples/Alder.Avalonia.Gallery/Views/ToggleSplitButtonExample.axaml) · [Component API](../components/generated/alder-toggle-split-button.api.md)

## Radial Menu

Add `AlderRadialMenuItem` entries for a compact group of actions. Use the standard button `Command` and `CommandParameter`, and set `Icon` to a geometry or an icon control. Use `ItemsSource` and `ItemTemplate` when the action list comes from a view model. Set `OpenLabel` and `CloseLabel` for localized names.

`OpenDuration` is a non-negative `TimeSpan` and defaults to 600 ms. Set it to zero to open immediately, or bind it to an application setting. A change applies on the next opening. The menu rotates clockwise as it expands and counterclockwise as it closes. Closing a fully open menu takes 480 ms. The center button keeps its solid surface as it returns to the trigger. `AlderMotion.Reduced` skips both transitions.

`IsOpen` binds two-way. Arrow keys cycle through enabled actions, Enter or Space invokes the focused action, and Esc dismisses the overlay. Action confirmation is transient. Keep any active tool or other application state in the view model.

The center button keeps its resting fill under the pointer. Sectors highlight and lift on hover, and clicking a sector briefly tints its fill. The outline indicates keyboard focus. Reduced motion keeps the hover tint and skips the lift.

```xml
<a:AlderRadialMenu OpenDuration="0:0:0.8" OpenLabel="Tools" CloseLabel="Close">
  <a:AlderRadialMenuItem Content="Brush" Command="{CompiledBinding UseBrush}" />
  <a:AlderRadialMenuItem Content="Eraser" Command="{CompiledBinding UseEraser}" />
  <a:AlderRadialMenuItem Content="Zoom" Command="{CompiledBinding Zoom}" />
</a:AlderRadialMenu>
```

[Gallery](../../samples/Alder.Avalonia.Gallery/Views/RadialMenuExample.axaml) · [AlderRadialMenu API](../components/generated/alder-radial-menu.api.md)

## Action Bar, Expandable Action Bar, and Overflow Actions

- Use `AlderActionBar` for bulk actions on selected rows. Derive `IsOpen` and action availability from the application selection, and use `Prefix` to show the selected count. Recompute action state from the restored selection keys. [Example](../../samples/Alder.Avalonia.Gallery/Views/ActionBarExample.axaml) · [Action ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/ActionBarViewModel.cs)
- Use `AlderExpandableActionBar` for a persistent icon toolbar. Use `AlderExpandableActionBarItem.Command` to execute actions and `IconMotion` to set icon animations. To remember the selected tool, save its application ID and map it back to `SelectedIndex`. Pointer entry, a first pointer move over the toolbar, keyboard focus, or application settings can expand the toolbar. Pointer-triggered expansion keeps the original action highlighted and clickable while the pointer remains at its entry position. Moving to another action hands off the highlight and click target. [Example](../../samples/Alder.Avalonia.Gallery/Views/ExpandableActionBarExample.axaml) · [ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/ExpandableActionBarViewModel.cs)
- In `AlderOverflowActions`, assign the main actions to `PrimaryActions` and secondary actions to `OverflowActions`. Each item is an `AlderOverflowAction` with a bindable command. Set `CollapseOnAction` to control whether the overflow collapses after an action. The application can rebuild the action lists based on permissions and current data. [Example](../../samples/Alder.Avalonia.Gallery/Views/OverflowActionsExample.axaml) · [ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/OverflowActionsViewModel.cs)
