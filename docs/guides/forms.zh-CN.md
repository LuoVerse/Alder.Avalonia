# 表单、选择与文件输入

[English](forms.md) · **简体中文**

可编辑字段双向绑定到 ViewModel 的可通知属性。保存表单时从 ViewModel 读取业务值。重新打开时先加载选项与约束，再填入保存的值。涉及本地化时保存日期、数字、颜色或选项 ID 等结构化值，展示格式由控件和当前语言决定。

| 控件 | 绑定与保存 |
| --- | --- |
| Input、Input Group、Text Area、Search Field | 用 `Text` 绑定输入。Input Group 可以组合前后缀与操作。搜索字段的提交和结果加载由应用接管，按需保存查询文本。[Input](../../samples/Alder.Avalonia.Gallery/Views/InputExample.axaml) · [Text Area](../../samples/Alder.Avalonia.Gallery/Views/TextAreaExample.axaml) · [Search Field](../../samples/Alder.Avalonia.Gallery/Views/SearchFieldExample.axaml) |
| Number Field、Number Stepper | 用 `Value` 绑定数值，按业务设置范围和步长。保存数字，可按需要用 `FormatString` 呈现带单位的文本。[Number Field](../../samples/Alder.Avalonia.Gallery/Views/NumberFieldExample.axaml) · [Number Stepper](../../samples/Alder.Avalonia.Gallery/Views/NumberStepperExample.axaml) |
| CheckBox、Switch、Cell Switch、Toggle Button | 用 `IsChecked` 绑定布尔状态。业务有第三种状态时，为支持三态的控件配置相应能力，再保存可空值。[CheckBox](../../samples/Alder.Avalonia.Gallery/Views/CheckBoxExample.axaml) · [Switch](../../samples/Alder.Avalonia.Gallery/Views/NotificationExample.axaml) · [Cell Switch](../../samples/Alder.Avalonia.Gallery/Views/CellSwitchExample.axaml) |
| Choice、Radio Group、Checkbox Button Group、Radio Button Group | 用项键标记业务选项，以相应组的选择属性作为 ViewModel 的状态。比如 `AlderRadioGroup.SelectedKeys` 接收选择键。[Choice](../../samples/Alder.Avalonia.Gallery/Views/ChoiceExample.axaml) · [Radio Group](../../samples/Alder.Avalonia.Gallery/Views/RadioGroupExample.axaml) · [Checkbox Button Group](../../samples/Alder.Avalonia.Gallery/Views/CheckboxButtonGroupExample.axaml) · [Radio Button Group](../../samples/Alder.Avalonia.Gallery/Views/RadioButtonGroupExample.axaml) |
| Select、Cell Select、Inline Select、Native Select | 建立选项列表，用 `SelectedItem` 或 `SelectedIndex` 绑定选择。选项可能重排时保存选项 ID，读取后映射到新的选项对象或索引。[Select 用法](../COMPONENTS.zh-CN.md#在表单中选择组件) · [Native Select](../../samples/Alder.Avalonia.Gallery/Views/NativeSelectExample.axaml) |
| ComboBox、Autocomplete | 分别维护候选项、已选项和编辑中的文本。持久化前由业务决定接收已选项还是允许输入的自定义值。[ComboBox](../../samples/Alder.Avalonia.Gallery/Views/ComboBoxExample.axaml) · [Autocomplete](../../samples/Alder.Avalonia.Gallery/Views/AutocompleteExample.axaml) |
| Slider、Cell Slider、Rating | 双向绑定 `Value`，保留业务单位并以同一范围恢复。Slider 的基本示例通过 `AlderSliderTheme` 使用 Avalonia Slider。[Slider](../../samples/Alder.Avalonia.Gallery/Views/SliderExample.axaml) · [Cell Slider](../../samples/Alder.Avalonia.Gallery/Views/CellSliderExample.axaml) · [Rating](../../samples/Alder.Avalonia.Gallery/Views/RatingExample.axaml) |
| Input OTP | 用 `Text` 取得当前验证码，按应用的提交和超时逻辑清除。[示例](../../samples/Alder.Avalonia.Gallery/Views/InputOtpExample.axaml) |

## 卡片内表单

将主样式的 `AlderInput` 和 `AlderSelect` 放进默认 `AlderCard` 的内容区。卡片的标题、正文和底部共用一层底色，浅色为 `#FBFBFB`，深色为 `#1D1D20`。卡片内的控件在静止时分别用 `#FFFFFF` 和 `#232325`，并沿用主题的边框和阴影。启用背景模糊的卡片、独立字段、Secondary 字段及 Select 弹层各自使用原有主题底色。可通过 `Background` 单独覆盖卡片或字段的默认底色。[Gallery 项目设置示例](../../samples/Alder.Avalonia.Gallery/Views/CardExample.axaml)

## 输入框操作

```xml
<alder:AlderInput Text="{Binding Website}" ShowClearButton="True" ShowCopyButton="True" />
<alder:AlderInput Type="Password" Text="{Binding Password}" ShowPasswordToggle="True" />
```

`AlderInputGroup` 从 `AlderInput` 继承相同操作。清除、密码显隐和复制共用直径 28 DIP 的圆形 `AlderInputActionButtonTheme`。内置按钮位于字段末尾时，最后一个按钮离输入框内侧边缘 3 DIP。自定义 `Suffix` 图标按钮也可将 `AlderButton.Theme` 设为这个资源。内置的显隐按钮会更新 `RevealPassword`，需要把状态同步给 ViewModel 时可双向绑定。复制按钮把完整文本写入剪贴板，支持只读字段，适用于非密码文本。[Gallery Input](../../samples/Alder.Avalonia.Gallery/Views/InputExample.axaml) · [Gallery Input Group](../../samples/Alder.Avalonia.Gallery/Views/InputGroupExample.axaml)

## 分页搜索与跨页多选

`AlderAutocomplete`、`AlderComboBox` 和 `AlderSelect` 共用 `Text` 和 `LoadMoreCommand`。Select 可用 `IsSearchEnabled="True"` 开启弹层搜索。在 ViewModel 中双向绑定查询文本，替换当前结果或追加下一页。接口已经筛选结果时设置 `IsExternallyFiltered="True"`。用 `IsLoading` 表示正在请求，用命令的 `CanExecute` 表示还有下一页。

多选时设置 `ItemKeySelector` 并双向绑定 `SelectedKeys`，集合中的键须唯一、稳定。更新选择时替换整个键集合。`SelectedItems` 反映当前候选中选中的对象，提交表单使用完整的 `SelectedKeys`。`AlderAutocomplete.ShowSelectionTags` 可显示和删除已离开结果页的选项。控件只缓存已选项的显示文字，尚未出现在任何结果中的键先显示键本身。[Gallery 示例](../../samples/Alder.Avalonia.Gallery/Views/AutocompleteExample.axaml)

`AlderAutocomplete` 在 `SelectionMode="Multiple"` 时，已选文本和可删除标签都在单行内垂直居中。只有内容超出可用宽度时，字段底边才会出现细滚动条。Gallery 多选示例初始选中两项，继续选择到超宽后，可拖动滑块查看后面的选项。字段保持默认 36 DIP 高度。[Gallery 示例](../../samples/Alder.Avalonia.Gallery/Views/AutocompleteExample.axaml) · [Autocomplete API](../components/generated/alder-autocomplete.api.md)


## 选择和恢复设置值

`AlderCellSelect` 与 `AlderSelect` 使用同一选择模型。给对象列表设置 `ItemTemplate` 可定制弹层中的选项。用 `SelectionTemplate` 定义关闭后显示的值。两个位置可以共用同一个标签模板。加载选项后，将 `SelectedItem` 绑定到 `ItemsSource` 中匹配的对象。选项可能重排或替换时，保存选项 ID。

布尔偏好可用 `AlderCellSwitch`，用 `Content` 指定行标题、`Description` 提供说明，并双向绑定 `IsChecked`。仅在第三种状态有业务含义时用可空值。ViewModel 可以像示例里的主题选择一样即时应用，也可以先保留草稿，提交时再保存。[设置页场景](../SCENARIOS.zh-CN.md#设置页) · [Gallery Cell Select](../../samples/Alder.Avalonia.Gallery/Views/CellSelectExample.axaml) · [Gallery Cell Switch](../../samples/Alder.Avalonia.Gallery/Views/CellSwitchExample.axaml)

## 日期、时间和范围

`AlderDateField` 与 `AlderDatePicker` 的 `Value` 使用 `DateOnly?`，`AlderTimeField` 与 `AlderTimePicker` 使用 `TimeOnly?`，`AlderDateRangePicker` 使用 `AlderDateRange?`。把日期范围的开始和结束分别保存。使用结构化字段或固定格式记录，避免按打开时的语言解析上次的显示文本。

```xml
<alder:AlderDatePicker Value="{CompiledBinding AppointmentDate, Mode=TwoWay}"
                       DisplayFormat="dd MMM yyyy" ParseFormat="yyyyMMdd"
                       IsRequired="True" />
<alder:AlderTimePicker Value="{CompiledBinding AppointmentTime, Mode=TwoWay}"
                       DisplayFormat="h:mm tt" ParseFormat="HHmmss" />
```

`DisplayFormat` 决定分段字段的显示顺序、分隔符和数字位数。日期段支持年、月、日、月份名称和星期，时间段支持小时、分钟、秒及上午／下午。时间字段设置 `DisplayFormat` 后，由格式中的 `h`、`H` 和 `s` 决定时制和秒。省略格式时沿用 `Culture`、`Clock` 和 `Granularity`。分段输入沿用键盘编辑，`ParseFormat` 用于粘贴和整段文本的精确解析。日期范围的两个端点共用这两个格式。

独立的 `AlderCalendar` 和 `AlderRangeCalendar` 可以用 `DisplayFormat` 控制日期标题，`AlderAgenda` 用它控制时间轴和事件时间标签。

同样可以绑定 `AlderCalendar` 与 `AlderRangeCalendar` 的 `Value`，视需求把日历放在页面内。用 `Minimum`、`Maximum` 和验证属性表达输入约束。修改约束后，在 ViewModel 中检查历史数据是否仍有效。[日期与时间示例索引](../COMPONENTS.zh-CN.md#输入与编辑) · [日期范围 ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/DateRangePickerViewModel.cs)

## 调色和提交

用一个 `AlderColorValue` 作为颜色状态，可同时绑定 `AlderColorField`、`AlderColorArea` 和 `AlderColorSlider` 的 `Value`。色板通过 `ItemsSource` 提供预设，并绑定 `SelectedItem`。选择器需要确认后发布时，设 `CommitOnApply="True"`，把实时预览绑定到 `DraftValue`，把最终颜色绑定到 `Value`。

若业务只需恢复颜色外观，用 `Value.ToColor()` 读取 `R`、`G`、`B`、`A` 字节并保存，加载后通过 `AlderColorValue.FromColor(Color.FromArgb(a, r, g, b))` 恢复。若还要恢复用户选择的颜色空间或预设，在记录中保留对应信息。[颜色控件索引](../COMPONENTS.zh-CN.md#颜色) · [颜色 ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/ColorsViewModel.cs)

## Drop Zone

`AlderDropZone` 处理浏览文件和拖放。配置 `AllowMultiple`、`FileTypeFilter`、`MaxFiles` 和 `MaxFileSize`，在 `FilesChanged` 中接收新增与拒绝的文件。每个接受项的 `File` 是可供宿主读取的文件句柄，上传或导入过程可更新条目的 `Status` 和 `Progress`。通过 `RetryRequested` 将重试交给同一处理逻辑。

宿主在读取、上传或复制成功后，保存业务文件 ID、文件名和所需元数据。重新打开时，从这些记录重建已上传文件列表。应用需要再次读取本地文件时，使用平台允许重新访问的引用，或由用户重新选择。[Drop Zone 示例](../../samples/Alder.Avalonia.Gallery/Views/DropZoneExample.axaml) · [文件反馈与重试 ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/DropZoneViewModel.cs)
