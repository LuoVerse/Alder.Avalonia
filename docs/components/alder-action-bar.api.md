# AlderActionBar

**English** · [简体中文](alder-action-bar.api.zh-CN.md)

Use a contextual action bar for current selection. Use `AlderToolbar` for always-visible actions and `AlderOverflowActions` when primary actions stay visible and secondary actions collapse.

[ActionBar.axaml](../../src/Alder.Avalonia/Themes/ActionBar.axaml)

## Minimal integration

Load `AlderTheme` and declare `alder`, the ViewModel and `x:DataType` in the containing view.

~~~xml
<alder:AlderActionBar IsOpen="{CompiledBinding HasSelection, Mode=OneWay}"
                     DismissCommand="{CompiledBinding ClearSelectionCommand}">
  <alder:AlderActionBar.Prefix>
    <alder:AlderTextBlock Text="{CompiledBinding SelectionSummary}" />
  </alder:AlderActionBar.Prefix>
  <alder:AlderButton Content="Complete" Command="{CompiledBinding CompleteCommand}" />
</alder:AlderActionBar>
~~~

`HasSelection` is a notifying derived Boolean, `SelectionSummary` a notifying string, and both commands are `ICommand`. `ClearSelectionCommand` clears selection at its source; the resulting property change closes the bar.

## Common API

Defaults are the registered values before themes, styles, or bindings override them.

| Member | Type | Default | Integration |
| --- | --- | --- | --- |
| `IsOpen` | `bool` | `false` | TwoWay by default; set OneWay when visibility is derived. |
| `DismissCommand` / `DismissCommandParameter` | `ICommand?` / `object?` | `null` / `null` | With a command, dismissal lets the caller update the state. |
| `DismissOnEscape` | `bool` | `true` | Escape dismissal while focus is in the bar. |
| `Prefix` / `Suffix` | `object?` | `null` | Supply a selection count or additional actions. |
| `IsAttached` / `SurfaceBackdropBlurRadius` | `bool` / `double` | `true` / `0` | Choose the attached surface and optionally enable its backdrop blur. |
| `CompactWidth` | `double` | `640` | Updates the compact pseudo-class based on host width. |

## Verify

Test focus, Escape, command eligibility, and selection changes at a narrow width. The reduced-motion preference skips optional bar animation.

[AXAML](../../samples/Alder.Avalonia.Scenarios/Views/WorkItemsView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/WorkItemsViewModel.cs) · [Gallery](../../samples/Alder.Avalonia.Gallery/Views/ActionBarExample.axaml) · [API source](../../src/Alder.Avalonia/Controls/DataDisplay/AlderActionBar.cs)

[Complete properties, events and command arguments](generated/alder-action-bar.api.md) · [Appearance and motion](generated/alder-action-bar.api.md#appearance-and-motion--外观与动效)
