# Forms, selection, and file input

**English** · [简体中文](forms.zh-CN.md)

Bind editable fields two-way to ViewModel properties that raise change notifications. Read the application values from the ViewModel when saving a form. When reopening one, load the options and constraints before assigning the saved values. For localized forms, persist structured values such as dates, numbers, colors, and option IDs. The control and current language determine the display format.

| Control | Binding and persistence |
| --- | --- |
| Input, Input Group, Text Area, Search Field | Bind input with `Text`. Input Group can combine prefixes, suffixes, and actions. The application handles search submission and result loading. Save the query text if needed. [Input](../../samples/Alder.Avalonia.Gallery/Views/InputExample.axaml) · [Text Area](../../samples/Alder.Avalonia.Gallery/Views/TextAreaExample.axaml) · [Search Field](../../samples/Alder.Avalonia.Gallery/Views/SearchFieldExample.axaml) |
| Number Field, Number Stepper | Bind numbers through `Value`. Set the range and step based on the field requirements. Persist the number and use `FormatString` to display units if needed. [Number Field](../../samples/Alder.Avalonia.Gallery/Views/NumberFieldExample.axaml) · [Number Stepper](../../samples/Alder.Avalonia.Gallery/Views/NumberStepperExample.axaml) |
| CheckBox, Switch, Cell Switch, Toggle Button | Bind Boolean state through `IsChecked`. If a third state is meaningful, enable it on a control that supports it and persist a nullable value. [CheckBox](../../samples/Alder.Avalonia.Gallery/Views/CheckBoxExample.axaml) · [Switch](../../samples/Alder.Avalonia.Gallery/Views/NotificationExample.axaml) · [Cell Switch](../../samples/Alder.Avalonia.Gallery/Views/CellSwitchExample.axaml) |
| Choice, Radio Group, Checkbox Button Group, Radio Button Group | Assign each option a key and bind the group's selection property to the ViewModel. For example, `AlderRadioGroup.SelectedKeys` accepts the selected keys. [Choice](../../samples/Alder.Avalonia.Gallery/Views/ChoiceExample.axaml) · [Radio Group](../../samples/Alder.Avalonia.Gallery/Views/RadioGroupExample.axaml) · [Checkbox Button Group](../../samples/Alder.Avalonia.Gallery/Views/CheckboxButtonGroupExample.axaml) · [Radio Button Group](../../samples/Alder.Avalonia.Gallery/Views/RadioButtonGroupExample.axaml) |
| Select, Cell Select, Inline Select, Native Select | Provide a list of options and bind `SelectedItem` or `SelectedIndex`. If options can move, persist an option ID and resolve it to the corresponding item or index on load. [Choosing a select control](../COMPONENTS.md#choosing-form-controls) · [Native Select](../../samples/Alder.Avalonia.Gallery/Views/NativeSelectExample.axaml) |
| ComboBox, Autocomplete | Track suggestions, the selected item, and the text being edited separately. Decide whether to persist a selected item or allow a custom value. [ComboBox](../../samples/Alder.Avalonia.Gallery/Views/ComboBoxExample.axaml) · [Autocomplete](../../samples/Alder.Avalonia.Gallery/Views/AutocompleteExample.axaml) |
| Slider, Cell Slider, Rating | Bind `Value` two-way, keep the application units, and restore the value within the same range. The basic Slider example uses Avalonia Slider with `AlderSliderTheme`. [Slider](../../samples/Alder.Avalonia.Gallery/Views/SliderExample.axaml) · [Cell Slider](../../samples/Alder.Avalonia.Gallery/Views/CellSliderExample.axaml) · [Rating](../../samples/Alder.Avalonia.Gallery/Views/RatingExample.axaml) |
| Input OTP | Read the current code from `Text` and clear it according to the application's submission and timeout behavior. [Example](../../samples/Alder.Avalonia.Gallery/Views/InputOtpExample.axaml) |

## Field fills and borders

Secondary Input-family controls, NumberField, Select, Autocomplete, and ComboBox use a translucent foreground tint over the host surface. The Light fills are 4.5% at rest and 7% on hover. The Dark fills are 9% at rest and 12% on hover. The default field border is zero DIP. Text entry uses a 2 DIP focus ring against the field edge. Select and Autocomplete show a 2 DIP keyboard focus ring with a 2 DIP gap. The default dark Input, Select, Autocomplete, and ComboBox surfaces use a 1 DIP translucent light edge as part of their shadow. Primary Input, InputGroup, TextArea, Select, and Autocomplete use the Web hover tint. Over the default page background, it renders as `#F9F9F9` in Light and `#1A1A1D` in Dark. The standard Select and Autocomplete triggers restore their resting fill on keyboard focus. The 2 DIP space inside their focus rings uses the theme background and covers the resting shadow. InputGroup and TextArea draw their 2 DIP focus rings directly against the field edge. Validation uses a 1 DIP danger outline at rest and a 2 DIP danger ring on focus. A focused ComboBox editor uses a 2 DIP accent ring in the invalid state, matching HeroUI Web. An explicit field border keeps its layout thickness across input states.

## Input corner presets

Set `Shape` to `Capsule` (24 DIP), `Rounded` (12 DIP), or `SmallRadius` (6 DIP). This applies to the field and its focus or validation outline. It also reaches the edit field inside TextField, both fields inside DateTimePicker, and each slot in Input OTP. Select, Autocomplete, ComboBox, and the date and time pickers apply it to the field and keep their own popup settings. Use `Default` to restore the theme. A local `CornerRadius` overrides the preset on a field that draws its own surface.

```axaml
<alder:AlderInput Shape="SmallRadius" PlaceholderText="Project name" />
<alder:AlderSelect Shape="SmallRadius" ItemsSource="{Binding Projects}" />
```

The corresponding Gallery component pages each provide a Corner shapes example.

## Forms in cards

Place primary `AlderInput` and `AlderSelect` controls in the content of a default `AlderCard`. The card paints one surface behind its header, body, and footer. Its Light and Dark fills are `#FBFBFB` and `#1D1D20`. The resting fields inside it use `#FFFFFF` and `#232325`, with the standard field borders and shadows. Cards with backdrop blur, standalone fields, Secondary fields, and Select popups use their usual theme fills. An explicit `Background` can override the default on the card or on an individual field. [Gallery project settings](../../samples/Alder.Avalonia.Gallery/Views/CardExample.axaml)

## Input actions

```xml
<alder:AlderInput Text="{Binding Website}" ShowClearButton="True" ShowCopyButton="True" />
<alder:AlderInput Type="Password" Text="{Binding Password}" ShowPasswordToggle="True" />
```

`AlderInputGroup` inherits the same actions from `AlderInput`. Clear, password visibility, and copy share the 28 DIP circular `AlderInputActionButtonTheme`. The last built-in action has a 3 DIP inset when it is the trailing content. Apply the same theme to an `AlderButton` for a custom icon action in `Suffix`. The built-in password action updates `RevealPassword`, which can be bound two-way when the view model needs to observe it. Copy writes the full text to the clipboard, works with read-only fields, and is available for non-password text. [Gallery Input](../../samples/Alder.Avalonia.Gallery/Views/InputExample.axaml) · [Gallery Input Group](../../samples/Alder.Avalonia.Gallery/Views/InputGroupExample.axaml)

## Masked text input

Use `AlderMaskedTextBox` for a fixed format such as a phone number or a product code. Use the native Avalonia mask syntax. For example, `000 0000 0000` has eleven required digit positions. Bind the formatted `Text` for editing and read `UnmaskedText` for the entered characters without separators. Password fields return a null unmasked value.

```xml
<alder:AlderLabel Content="Phone number" Target="{CompiledBinding #Phone}" IsRequired="True" />
<alder:AlderMaskedTextBox x:Name="Phone" Mask="000 0000 0000" Text="{CompiledBinding PhoneNumber}"
                          PlaceholderText="Enter an 11-digit phone number"
                          ShowClearButton="True" IsRequired="True" />
<alder:AlderFieldError Target="{CompiledBinding #Phone}" />
```

`HidePromptOnLeave` defaults to true. The normal Alder focus outline remains stable while the editor fills its slots. An empty focused mask keeps the caret at the first editable position, including when the mask starts with a literal. Clicks and selection follow the native editor as soon as characters have been entered. A partial value shows its incomplete-mask error on focus loss or form submission. An empty required field is checked when `Validate()` or `AlderForm.TrySubmit()` is called. Use `IncompleteErrorMessage` to describe the expected format and `MaskCompleted` to check that all required positions are filled. `IsInvalid` can display application validation.

[Gallery example](../../samples/Alder.Avalonia.Gallery/Views/MaskedTextBoxExample.axaml) · [Component API](../components/generated/alder-masked-text-box.api.md)

## Paged search and persistent selection

`AlderAutocomplete`, `AlderComboBox` and `AlderSelect` share `Text` and `LoadMoreCommand`. Enable popup search on Select with `IsSearchEnabled="True"`. Bind the query two-way and replace or append results in the ViewModel. Set `IsExternallyFiltered="True"` for prefiltered results. Bind `IsLoading` during a request and use the command's `CanExecute` to indicate that another page exists.

For multi-select, configure `ItemKeySelector` and bind `SelectedKeys` two-way. Supply unique, stable keys and replace the collection to update it. `SelectedItems` reflects the available subset. Submit the full `SelectedKeys`. With `AlderAutocomplete.ShowSelectionTags`, users can remove a selection even after its result leaves the page. Only selected captions are cached. A key that has never appeared displays its own text. [Gallery example](../../samples/Alder.Avalonia.Gallery/Views/AutocompleteExample.axaml)

In `AlderAutocomplete` with `SelectionMode="Multiple"`, the selection text and removable tags stay on one line and are vertically centered. A thin scrollbar appears at the bottom edge only when the selection exceeds the available width. The Gallery multiple-selection example starts with two tags. Select more items to see the scrollbar, then drag it to reach later items. The trigger keeps its standard 36 DIP height. [Gallery example](../../samples/Alder.Avalonia.Gallery/Views/AutocompleteExample.axaml) · [Autocomplete API](../components/generated/alder-autocomplete.api.md)


A Select without popup search, a custom header, or a custom footer prepares its popup template on mouse hover or keyboard focus. It lays out short lists of plain text choices in an overlay host before opening and reuses those rows while the source and selection are current. Longer lists use virtualized rows. Adjacent enabled choices in Select and Autocomplete keep a continuous hover highlight as the pointer crosses the spacing between rows. Headers, separators and disabled choices break the handoff. Autocomplete focuses its popup search field and shows the focus outline immediately on focus.

## Choosing and restoring settings values

`AlderCellSelect` uses the same selection model as `AlderSelect`. For an object collection, `ItemTemplate` controls how the popup lists choices. Use `SelectionTemplate` for the value shown in the closed row. The same label template can serve both slots. Bind `SelectedItem` to the matching object from `ItemsSource` after loading options. Save an option ID if the options can be reordered or replaced.

For an on/off setting, `AlderCellSwitch` uses `Content` for the row label and `Description` for help text. Bind `IsChecked` two-way and use a nullable state only when a third state has meaning. A settings ViewModel can apply changes immediately, as in the sample's theme selector, or collect a draft and save on submission. [Settings scenario](../SCENARIOS.md#settings-page) · [Gallery Cell Select](../../samples/Alder.Avalonia.Gallery/Views/CellSelectExample.axaml) · [Gallery Cell Switch](../../samples/Alder.Avalonia.Gallery/Views/CellSwitchExample.axaml)

## Date, time, and ranges

`AlderDateField` and `AlderDatePicker` expose a `DateOnly?` value. `AlderTimeField` and `AlderTimePicker` use `TimeOnly?`, and `AlderDateRangePicker` uses `AlderDateRange?`. Save the two endpoints of a date range separately. Persist them as structured fields or in a fixed format so reopening the form works in any display language.

```xml
<alder:AlderDatePicker Value="{CompiledBinding AppointmentDate, Mode=TwoWay}"
                       DisplayFormat="dd MMM yyyy" ParseFormat="yyyyMMdd"
                       IsRequired="True" />
<alder:AlderTimePicker Value="{CompiledBinding AppointmentTime, Mode=TwoWay}"
                       DisplayFormat="h:mm tt" ParseFormat="HHmmss" />
```

`DisplayFormat` controls segment order, separators, and digit counts. Date segments cover years, months, days, month names, and weekdays. Time segments cover hours, minutes, seconds, and AM/PM. When you set `DisplayFormat` on a time field, `h`, `H`, and `s` determine the hour cycle and whether seconds are shown. When you omit the format, `Culture`, `Clock`, and `Granularity` apply. Keyboard editing still works segment by segment, while `ParseFormat` defines exact parsing for pastes and complete text. Both endpoints of a date range share the same formats.

On a standalone `AlderCalendar` or `AlderRangeCalendar`, `DisplayFormat` formats date headings. On an `AlderAgenda`, it formats the time axis and event time labels.

To place a calendar directly on a page, bind `Value` on `AlderCalendar` or `AlderRangeCalendar`. Use `Minimum`, `Maximum`, and validation properties to express the input constraints. When requirements change, check whether saved values are still valid in the ViewModel. [Date and time examples](../COMPONENTS.md#input--editing) · [Date range ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/DateRangePickerViewModel.cs)

## Selecting and applying colors

Use a single `AlderColorValue` to represent the color and bind it to `Value` on `AlderColorField`, `AlderColorArea`, and `AlderColorSlider`. Pass preset swatches to `ItemsSource` and bind `SelectedItem`. To apply a picker change only after confirmation, set `CommitOnApply="True"`. Bind the live preview to `DraftValue` and the applied color to `Value`.

To persist the color's appearance, read the `R`, `G`, `B`, and `A` bytes with `Value.ToColor()` and restore them with `AlderColorValue.FromColor(Color.FromArgb(a, r, g, b))`. Save the color space or preset as well if those choices matter to your application. [Color controls](../COMPONENTS.md#colors) · [Color ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/ColorsViewModel.cs)

## Drop Zone

`AlderDropZone` handles file browsing and drag and drop. Configure `AllowMultiple`, `FileTypeFilter`, `MaxFiles`, and `MaxFileSize`, then handle accepted and rejected files in `FilesChanged`. Each accepted entry's `File` is a handle the host can read. Update the entry's `Status` and `Progress` during upload or import. Use `RetryRequested` to route retries to the same processing logic.

Once reading, uploading, or copying succeeds, save the application file ID, file name, and any required metadata. Rebuild the uploaded file list from those records when reopening the form. To read the local file again, use a persistent reference the platform supports or ask the user to pick it again. [Drop Zone example](../../samples/Alder.Avalonia.Gallery/Views/DropZoneExample.axaml) · [File feedback and retry ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/DropZoneViewModel.cs)
