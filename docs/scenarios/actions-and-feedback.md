# Actions, overlays, and feedback

**English** · [简体中文](actions-and-feedback.zh-CN.md) · [Scenario overview](../SCENARIOS.md)

Choose by what triggers the interaction, where it belongs, and whether it needs a result. Keep command eligibility in the application and verify focus after dismissing an overlay.

## Commands and menus

| User task | Recommended controls and when to use them | Gallery examples |
| --- | --- | --- |
| Offer a primary action, related actions, or a persistent mode | Use `AlderButton` with a command, `AlderButtonGroup` for contiguous related actions, or `AlderToggleButton` when the pressed state remains meaningful after activation. | [Button](../../samples/Alder.Avalonia.Gallery/Views/ButtonExample.axaml) · [Button Group](../../samples/Alder.Avalonia.Gallery/Views/ButtonGroupExample.axaml) · [Toggle Button](../../samples/Alder.Avalonia.Gallery/Views/ToggleButtonExample.axaml) |
| Keep a toolbar visible or reveal extra actions | Use `AlderToolbar` for persistent actions, `AlderExpandableActionBar` when icon labels should appear on expansion, and `AlderOverflowActions` when primary commands stay visible and others can collapse. | [Toolbar](../../samples/Alder.Avalonia.Gallery/Views/ToolbarExample.axaml) · [Expandable Action Bar](../../samples/Alder.Avalonia.Gallery/Views/ExpandableActionBarExample.axaml) · [Overflow Actions](../../samples/Alder.Avalonia.Gallery/Views/OverflowActionsExample.axaml) |
| Act on a current selection | Use `AlderActionBar`, derive `IsOpen` from selection, and recheck eligibility before executing each command. Its dismissal can clear selection through `DismissCommand`. | [Action Bar](../../samples/Alder.Avalonia.Gallery/Views/ActionBarExample.axaml) |
| Find and run commands by typing | Use `AlderCommand` with groups, keywords, and command callbacks. Use an in-page search field if the results stay in the current view for inspection. | [Command](../../samples/Alder.Avalonia.Gallery/Views/CommandExample.axaml) |
| Open desktop, contextual, or trigger-anchored commands | Use `AlderMenu` for a desktop menu bar, `AlderContextMenu` for item context, and `AlderDropdownFlyout` or `AlderMenuFlyout` for an explicit trigger. Use `AlderBloomMenu` when the trigger opens a compact visual action grid. | [Menu](../../samples/Alder.Avalonia.Gallery/Views/MenuExample.axaml) · [Context Menu](../../samples/Alder.Avalonia.Gallery/Views/ContextMenuExample.axaml) · [Bloom Menu](../../samples/Alder.Avalonia.Gallery/Views/BloomMenuExample.axaml) |
| React to a message or record | Use `AlderEmojiReactionButton` for existing reaction counts and toggles. Bind user reaction state in the app. Use the emoji picker when choosing a new emoji from a larger set. | [Emoji Reaction Button](../../samples/Alder.Avalonia.Gallery/Views/EmojiReactionButtonExample.axaml) |

## Overlays and focus

| User task | Recommended controls and when to use them | Gallery examples |
| --- | --- | --- |
| Ask a simple question or confirm a structured edit | Use `MessageBox.ShowAsync` for a standard prompt with buttons. Use `Dialog.ShowModalAsync` for custom content with a result, or `Dialog.ShowWindowAsync` for a separate desktop window. Provide the appropriate `DialogHost` and await the result. | [Message Box](../../samples/Alder.Avalonia.Gallery/Views/MessageBoxExample.axaml) · [Dialog](../../samples/Alder.Avalonia.Gallery/Views/DialogExample.axaml) |
| Open a temporary inspector or edge panel | Use `Drawer.ShowAsync` for a temporary side panel, or `Sheet.ShowAsync` when an edge panel needs drag stops through `SheetOptions.SnapPoints`. Keep a persistent inspector in the page layout. | [Drawer](../../samples/Alder.Avalonia.Gallery/Views/DrawerExample.axaml) · [Sheet](../../samples/Alder.Avalonia.Gallery/Views/SheetExample.axaml) |
| Show a hint, rich preview, or anchored editor | Use `AlderToolTip` for a short label or hint, `AlderHoverCard` for a richer preview, and `AlderPopover` for deliberately opened content with controls. Put essential information in the page or a keyboard-accessible trigger. | [Tooltip](../../samples/Alder.Avalonia.Gallery/Views/ToolTipExample.axaml) · [Hover Card](../../samples/Alder.Avalonia.Gallery/Views/HoverCardExample.axaml) · [Popover](../../samples/Alder.Avalonia.Gallery/Views/PopoverExample.axaml) |

## Request and result states

| User task | Recommended controls and when to use them | Gallery examples |
| --- | --- | --- |
| Report results or an issue that needs attention | Use `Toast.Show` for brief confirmation. Keep recoverable errors or warnings near the affected region with `AlderAlert`. Use inline form errors when a specific input needs correction. | [Toast](../../samples/Alder.Avalonia.Gallery/Views/ToastExample.axaml) · [Alert](../../samples/Alder.Avalonia.Gallery/Views/AlertExample.axaml) |
| Explain why a view has no results | Use `AlderEmptyState` after a successful empty result. Distinguish first use from a filtered-out list and offer the action that resolves that condition. | [Empty State](../../samples/Alder.Avalonia.Gallery/Views/EmptyStateExample.axaml) |
| Show measured completion or work of unknown duration | Bind `Value` on `AlderProgressBar` or `AlderProgressCircle` for measured completion. Use `AlderSpinner` for compact indeterminate activity and `AlderLoader` for a dedicated loading presentation. | [Progress Bar](../../samples/Alder.Avalonia.Gallery/Views/ProgressBarExample.axaml) · [Progress Circle](../../samples/Alder.Avalonia.Gallery/Views/ProgressCircleExample.axaml) · [Spinner](../../samples/Alder.Avalonia.Gallery/Views/SpinnerExample.axaml) · [Loader](../../samples/Alder.Avalonia.Gallery/Views/LoaderExample.axaml) |
| Reserve space or mark temporary text while loading | Use `AlderSkeleton` when the incoming layout is known. Use `AlderTextShimmer` for temporary text emphasis. Switch to the real results or error state when the request settles. | [Skeleton](../../samples/Alder.Avalonia.Gallery/Views/SkeletonExample.axaml) · [Text Shimmer](../../samples/Alder.Avalonia.Gallery/Views/TextShimmerExample.axaml) |
| Add press feedback to an existing interactive surface | Use `AlderPressableFeedback` where the underlying component already owns activation, focus, and accessibility. Use `AlderButton` for a newly introduced command surface. | [Pressable Feedback](../../samples/Alder.Avalonia.Gallery/Views/PressableFeedbackExample.axaml) |

[Navigation and actions guide](../guides/navigation-and-actions.md) · [Component catalog](../COMPONENTS.md)
