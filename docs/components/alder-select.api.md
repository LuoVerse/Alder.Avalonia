# AlderSelect

**English** · [简体中文](alder-select.api.zh-CN.md)

Use a select for choices already known to the application. Use `AlderCellSelect` in settings, `AlderInlineSelect` within a sentence or compact toolbar, `AlderAutocomplete` for suggestions while typing, and `AlderComboBox` for editable values.

[Pickers.axaml](../../src/Alder.Avalonia/Themes/Pickers.axaml) · [Template contexts and commands](../guides/template-bindings.md)

## Minimal integration

Load `AlderTheme` and declare `alder`, the ViewModel and `x:DataType` in the containing view.

~~~xml
<alder:AlderSelect Label="Status" ItemsSource="{CompiledBinding StatusFilters}"
                   SelectedItem="{CompiledBinding StatusFilter, Mode=TwoWay}" />
~~~

`StatusFilters` can be `IReadOnlyList<string>` and `StatusFilter` a notifying `string` property. For object options, use a data template and restore the selected object by its stable business ID after loading the list.

## Common API

Defaults are the registered values before themes, styles, or bindings override them.

| Member | Type | Default | Integration |
| --- | --- | --- | --- |
| `ItemsSource` | `IEnumerable?` | `null` | Supply options from the application. |
| `SelectedItem` / `SelectedIndex` | `object?` / `int` | `null` / `-1` | Inherited selection. Bind the value or index two-way when the app owns it. |
| `ItemTemplate` / `SelectionTemplate` | `IDataTemplate?` | `null` / `null` | Popup row and closed trigger value. Set both for object display when needed. |
| `IsDropDownOpen` | `bool` | `false` | TwoWay by default. Observe programmatic or user-driven open state. |
| `MaxDropDownHeight` | `double` | `PositiveInfinity` | Set a maximum for long lists; window constraints still apply. |
| `Label` / `Description` / `ErrorText` | `string?` | `null` | Use field context and a readable error when applicable. |

In the current source, a primary `AlderSelect` inside a default Card uses the Card field fill for its trigger. The option list uses the regular popup surface. [Forms in cards](../guides/forms.md#forms-in-cards)

## Verify

Move the pointer slowly between adjacent enabled rows and check that the hover highlight transfers directly. Test pointer and keyboard selection, dismissal, focus restoration, long option labels, and the closed selection template in both themes.

[AXAML](../../samples/Alder.Avalonia.Scenarios/Views/WorkItemsView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/WorkItemsViewModel.cs) · [Gallery](../../samples/Alder.Avalonia.Gallery/Views/SelectExample.axaml) · [API source](../../src/Alder.Avalonia/Controls/Pickers/AlderPicker.cs)

[Complete properties, events and command arguments](generated/alder-select.api.md) · [Appearance and motion](generated/alder-select.api.md#appearance-and-motion--外观与动效)
