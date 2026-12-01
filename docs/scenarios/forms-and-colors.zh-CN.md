# 表单、选择、日期与颜色

[English](forms-and-colors.md) · **简体中文** · [场景总览](../SCENARIOS.zh-CN.md)

先确定用户提交的是哪种值、如何输入或选择、何时生效。需要区分编辑中的状态与已提交的值时，在 ViewModel 中分别维护。

## 通用编辑与校验

| 我想做什么 | 首选控件与使用条件 | Gallery 示例 |
| --- | --- | --- |
| 输入单行文字，可带帮助说明 | 需要内置标签、说明和错误时用 `AlderTextField`。外层自备标签时用 `AlderInput`，带前缀、后缀或行内操作时用 `AlderInputGroup`。 | [Text Field](../../samples/Alder.Avalonia.Gallery/Views/TextFieldExample.axaml) · [Input](../../samples/Alder.Avalonia.Gallery/Views/InputExample.axaml) · [Input Group](../../samples/Alder.Avalonia.Gallery/Views/InputGroupExample.axaml) |
| 筛选结果或提交搜索 | 用 `AlderSearchField`。本地即时筛选绑定 `Text`。异步查询由宿主处理提交命令 `SubmitCommand` 或输入防抖。 | [Search Field](../../samples/Alder.Avalonia.Gallery/Views/SearchFieldExample.axaml) |
| 写普通备注或编辑带格式的文档 | 多行纯文本用 `AlderTextArea`。需要编辑格式和保存文档状态时用 `AlderRichTextEditor`。只读渲染用 `AlderMarkdown`。 | [Text Area](../../samples/Alder.Avalonia.Gallery/Views/TextAreaExample.axaml) · [Rich Text Editor](../../samples/Alder.Avalonia.Gallery/Views/RichTextEditorExample.axaml) |
| 输入短验证码 | 用 `AlderInputOtp` 并绑定 `Text`。提交、过期和清空逻辑由应用负责。 | [Input OTP](../../samples/Alder.Avalonia.Gallery/Views/InputOtpExample.axaml) |
| 校验并提交分组字段 | 组合 `AlderForm` 与 `AlderFieldset`。帮助说明用 `AlderDescription`，字段错误用 `AlderFieldError`，应用错误用 `AlderErrorMessage`。通过 `AlderForm.Submit` 提交并绑定异步忙碌状态。 | [Form](../../samples/Alder.Avalonia.Gallery/Views/FormExample.axaml) · [Fieldset](../../samples/Alder.Avalonia.Gallery/Views/FieldsetExample.axaml) · [Field Messages](../../samples/Alder.Avalonia.Gallery/Views/FieldMessagesExample.axaml) |
| 输入数字或按固定步长增减 | 以键入为主用 `AlderNumberField`，经常按步长增减用 `AlderNumberStepper`。绑定数值 `Value`，按业务规定单位和范围。 | [Number Field](../../samples/Alder.Avalonia.Gallery/Views/NumberFieldExample.axaml) · [Number Stepper](../../samples/Alder.Avalonia.Gallery/Views/NumberStepperExample.axaml) |
| 拖动调整数值或区间 | 单值用 `AlderSlider`，双端区间用 `AlderRangeSlider`，设置行内用 `AlderCellSlider`。ViewModel 保留业务单位。 | [Slider](../../samples/Alder.Avalonia.Gallery/Views/SliderExample.axaml) · [Cell Slider](../../samples/Alder.Avalonia.Gallery/Views/CellSliderExample.axaml) |
| 拖入文件并显示上传进度 | 用 `AlderDropZone` 接收候选文件并显示逐项状态。校验、上传、重试和移除由 ViewModel 处理。 | [Drop Zone](../../samples/Alder.Avalonia.Gallery/Views/DropZoneExample.axaml) |

## 固定选项、搜索和开关

| 我想做什么 | 首选控件与使用条件 | Gallery 示例 |
| --- | --- | --- |
| 从短列表或长列表中选固定项 | 默认用 `AlderSelect`。句子或紧凑工具栏用 `AlderInlineSelect`，设置行用 `AlderCellSelect`。仅需简单单选与带主题的 Avalonia 弹层时用 `AlderNativeSelect`。选项会变动时保存选项 ID。 | [Select](../../samples/Alder.Avalonia.Gallery/Views/SelectExample.axaml) · [Inline Select](../../samples/Alder.Avalonia.Gallery/Views/InlineSelectExample.axaml) · [Cell Select](../../samples/Alder.Avalonia.Gallery/Views/CellSelectExample.axaml) · [Native Select](../../samples/Alder.Avalonia.Gallery/Views/NativeSelectExample.axaml) |
| 搜索建议项，或允许提交手输值 | 以搜索建议为主或需要标签式多选时用 `AlderAutocomplete`。需要可编辑且可单独配置下拉列表时用 `AlderComboBox`。业务允许提交手输值时开启 `AllowsCustomValue`。分别维护输入文本和已提交的选择。 | [Autocomplete](../../samples/Alder.Avalonia.Gallery/Views/AutocompleteExample.axaml) · [Combo Box](../../samples/Alder.Avalonia.Gallery/Views/ComboBoxExample.axaml) |
| 选择多个独立选项或单个互斥项 | 独立勾选用 `AlderCheckBox` 或 `AlderCheckboxGroup`。互斥单选用 `AlderRadioGroup` 配合单选按钮。选项需要按钮式外观时用 `AlderCheckboxButtonGroup` 或 `AlderRadioButtonGroup`。 | [Check Box](../../samples/Alder.Avalonia.Gallery/Views/CheckBoxExample.axaml) · [Choice](../../samples/Alder.Avalonia.Gallery/Views/ChoiceExample.axaml) · [Radio Group](../../samples/Alder.Avalonia.Gallery/Views/RadioGroupExample.axaml) · [Checkbox Button Group](../../samples/Alder.Avalonia.Gallery/Views/CheckboxButtonGroupExample.axaml) · [Radio Button Group](../../samples/Alder.Avalonia.Gallery/Views/RadioButtonGroupExample.axaml) |
| 开关一个应用偏好 | 普通即时开关用 `AlderSwitch`。希望整行可点击且带标签时用 `AlderCellSwitch`，双向绑定 `IsChecked`。随表单提交的勾选项用复选框。 | [Notification](../../samples/Alder.Avalonia.Gallery/Views/NotificationExample.axaml) · [Cell Switch](../../samples/Alder.Avalonia.Gallery/Views/CellSwitchExample.axaml) |
| 选择表情或给出评分 | 插入表情用 `AlderEmojiPicker`，最近使用由应用保存。顺序评分用 `AlderRating`。给现有内容切换回应时用 `AlderEmojiReactionButton`。 | [Emoji Picker](../../samples/Alder.Avalonia.Gallery/Views/EmojiPickerExample.axaml) · [Rating](../../samples/Alder.Avalonia.Gallery/Views/RatingExample.axaml) |

## 日期、时间与颜色

| 我想做什么 | 首选控件与使用条件 | Gallery 示例 |
| --- | --- | --- |
| 输入日期或在可见日历上选择 | 分段键入用 `AlderDateField`，需要弹出日历用 `AlderDatePicker`，日历始终可见时用 `AlderCalendar`。绑定 `Value` 并设置业务范围。 | [Date Field](../../samples/Alder.Avalonia.Gallery/Views/DateFieldExample.axaml) · [Date Picker](../../samples/Alder.Avalonia.Gallery/Views/DatePickerExample.axaml) · [Calendar](../../samples/Alder.Avalonia.Gallery/Views/CalendarExample.axaml) |
| 选择起止日期 | 表单字段用 `AlderDateRangePicker`，嵌入式日历用 `AlderRangeCalendar`。需要在时间轴上同时查看已排事件时用日程控件。 | [Date Range Picker](../../samples/Alder.Avalonia.Gallery/Views/DateRangePickerExample.axaml) · [Range Calendar](../../samples/Alder.Avalonia.Gallery/Views/RangeCalendarExample.axaml) |
| 输入时刻或同一个日期时间 | 分段时间输入用 `AlderTimeField`，弹层选择用 `AlderTimePicker`。所用版本提供 `AlderDateTimePicker` 且需要将两部分作为同一个可空 `DateTime` 提交时，用组合控件。使用已发布的 `2.0.1-preview` 包时，在 ViewModel 中组合 `AlderDatePicker` 和 `AlderTimePicker` 的值。 | [Time Field](../../samples/Alder.Avalonia.Gallery/Views/TimeFieldExample.axaml) · [Time Picker](../../samples/Alder.Avalonia.Gallery/Views/TimePickerExample.axaml) · [Date Time Picker](../../samples/Alder.Avalonia.Gallery/Views/DateTimePickerExample.axaml) |
| 编辑或预览自定义颜色 | 完整调色用 `AlderColorPicker`，设置行用 `AlderCellColorPicker`。明确即时生效还是确认后提交，分别绑定已提交的 `Value` 和预览用的 `DraftValue`。 | [Color Picker](../../samples/Alder.Avalonia.Gallery/Views/ColorPickerExample.axaml) · [Cell Color Picker](../../samples/Alder.Avalonia.Gallery/Views/CellColorPickerExample.axaml) |
| 拼装调色板或提供预设色 | 色块展示用 `AlderColorSwatch`，从预设中选择用 `AlderColorSwatchPicker`。自定义编辑时，组合 `AlderColorArea`、`AlderColorSlider` 和 `AlderColorField`，共享一个 `AlderColorValue`。 | [Color Swatch](../../samples/Alder.Avalonia.Gallery/Views/ColorSwatchExample.axaml) · [Color Swatch Picker](../../samples/Alder.Avalonia.Gallery/Views/ColorSwatchPickerExample.axaml) · [Color Area](../../samples/Alder.Avalonia.Gallery/Views/ColorAreaExample.axaml) · [Color Slider](../../samples/Alder.Avalonia.Gallery/Views/ColorSliderExample.axaml) · [Color Field](../../samples/Alder.Avalonia.Gallery/Views/ColorFieldExample.axaml) |

[表单接入指南](../guides/forms.zh-CN.md) · [富文本接入指南](../guides/rich-text-editor.zh-CN.md)
