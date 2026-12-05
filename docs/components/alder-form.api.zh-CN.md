# AlderForm

[English](alder-form.api.md) · **简体中文**

提交时需要校验多个字段并聚焦首个无效字段，用 `AlderForm`。字段分组用 `AlderFieldset`，单个无需提交的行内编辑用 `AlderTextField`。

[Forms.axaml](../../src/Alder.Avalonia/Themes/Forms.axaml)

## 最小接入

外层视图应已加载 `AlderTheme`，并声明 `alder`、相应的 ViewModel 与 `x:DataType`。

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

`DisplayName` 为可通知的 `string`，`SaveCommand` 是 `ICommand`，`IsSubmitting` 来自实际异步操作。完整示例在失败时保留草稿，并在结束时撤下等待状态。

## 常用 API

默认值来自属性注册，主题、样式和绑定可覆盖。

| 成员 | 类型 | 默认 | 接入 |
| --- | --- | --- | --- |
| `SubmitCommand` | `ICommand?` | `null` | 校验通过且 CanExecute 允许时调用。 |
| `SubmitCommandParameter` | `object?` | `null` | 传入 CanExecute 和 Execute。 |
| `IsSubmitting` | `bool` | `false` | 由应用绑定真实的保存状态。 |
| `Submit` | `ICommand` | `read-only` | 提交按钮绑定到此命令以执行校验。 |
| `TrySubmit()` / `ResetValidation()` | `bool` / `void` | — | 执行提交流程，或在重置草稿后清理表单触发的必填错误。 |

必填文本须包含非空白字符。数字可以为零，复选框须勾选，多选和选择组至少要选一项。启用 `AllowsCustomValue` 的 ComboBox 也接受非空白自定义文本。日期、时间须填写完整，日期范围须填写两个端点。表单跳过隐藏和禁用的控件子树，嵌套表单独立校验。只读字段跳过必填检查。提交后，修改字段会即时更新必填反馈。`ResetValidation()` 清除本次必填反馈，保留绑定错误。

## 验证

验证空值提交、第一个错误的焦点、等待期间防重复提交，以及保留草稿的重试。业务校验由 ViewModel 暴露，可使用 INotifyDataErrorInfo。

[完整 AXAML 和 ViewModel](../../docs/guides/mvvm-integration.zh-CN.md#复制带校验的保存表单) · [Gallery 示例](../../samples/Alder.Avalonia.Gallery/Views/FormExample.axaml) · [API 源码](../../src/Alder.Avalonia/Controls/Forms/AlderForm.cs)

[完整属性、事件和命令参数](generated/alder-form.api.md) · [外观与动效](generated/alder-form.api.md#appearance-and-motion--外观与动效)
