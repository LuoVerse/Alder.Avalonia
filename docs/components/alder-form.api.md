# AlderForm

**English** · [简体中文](alder-form.api.zh-CN.md)

Use `AlderForm` when a submit action should validate multiple fields and move focus to the first invalid field. Use `AlderFieldset` to group fields, or `AlderTextField` alone for a single inline editor without a submit flow.

[Forms.axaml](../../src/Alder.Avalonia/Themes/Forms.axaml)

## Minimal integration

Load `AlderTheme` and declare `alder`, the ViewModel and `x:DataType` in the containing view.

~~~xml
<alder:AlderForm x:Name="ProfileForm" SubmitCommand="{CompiledBinding SaveCommand}"
                 IsSubmitting="{CompiledBinding IsSubmitting}">
  <StackPanel Spacing="12">
    <alder:AlderTextField Label="Display name" IsRequired="True"
                         Text="{CompiledBinding DisplayName, Mode=TwoWay}" />
    <alder:AlderButton Content="Save" Command="{CompiledBinding #ProfileForm.Submit}"
                       IsPending="{CompiledBinding IsSubmitting}" />
  </StackPanel>
</alder:AlderForm>
~~~

`DisplayName` is a notifying `string`; `SaveCommand` is an `ICommand`; `IsSubmitting` comes from the actual asynchronous operation. The full sample keeps the draft on failure and clears pending on completion.

## Common API

Defaults are the registered values before themes, styles, or bindings override them.

| Member | Type | Default | Integration |
| --- | --- | --- | --- |
| `SubmitCommand` | `ICommand?` | `null` | Called after successful validation when CanExecute allows it. |
| `SubmitCommandParameter` | `object?` | `null` | Passed to CanExecute and Execute. |
| `IsSubmitting` | `bool` | `false` | Bind from the caller while saving. |
| `Submit` | `ICommand` | `read-only` | Bind submit controls here to run validation. |
| `TrySubmit()` / `ResetValidation()` | `bool` / `void` | — | Run the submit path, or clear form-owned required errors after resetting a draft. |

Required text rejects whitespace. A required number accepts zero, a checkbox must be checked, and a multi-select or choice group needs at least one selection. A ComboBox with `AllowsCustomValue` also accepts non-blank text. Required dates and times need a complete value, including both endpoints of a date range. The form skips hidden and disabled subtrees and validates nested forms separately. Read-only fields skip the required check. After submission, editing a field updates its required feedback. `ResetValidation()` clears that feedback and preserves bound errors.

## Verify

Test empty submit, first-invalid focus, pending duplicate prevention, and retry with the draft intact. Keep domain errors in the ViewModel, for example through INotifyDataErrorInfo.

[Full AXAML and ViewModel](../../docs/guides/mvvm-integration.md#copy-a-validated-save-form) · [Gallery](../../samples/Alder.Avalonia.Gallery/Views/FormExample.axaml) · [API source](../../src/Alder.Avalonia/Controls/Forms/AlderForm.cs)

[Complete properties, events and command arguments](generated/alder-form.api.md) · [Appearance and motion](generated/alder-form.api.md#appearance-and-motion--外观与动效)
