# MVVM 接入

[English](mvvm-integration.md) · **简体中文**

Alder 使用标准 Avalonia 绑定与 `ICommand`。沿用应用已有的 MVVM 框架，也可直接实现 `INotifyPropertyChanged` 与 `ICommand`。为视图声明 `x:DataType`，为每个条目或内容模板声明自己的数据类型。使用编译绑定，并在组合根或数据模板中提供运行时 `DataContext`。

[表格、选择、树、地图的模板数据与页面命令](template-bindings.zh-CN.md)

## 明确状态由谁维护

| 归属 | 适用状态 |
| --- | --- |
| ViewModel 或应用 | 路由、选中 ID、草稿值、排序、命令可用性、请求状态、错误和用户偏好。提供匹配的类型及属性变更通知。 |
| 控件和主题 | 指针与焦点反馈、打开关闭动效、键盘焦点移动，以及编辑或拖动中的短暂状态。应用确实要读取或控制时，再绑定相应的公开属性。 |
| 视图或拥有窗口的 UI 服务 | 打开对话框与 Toast、恢复焦点、访问平台服务。由视图层解析正确的窗口宿主，并把结果或请求交回 ViewModel。 |

用户编辑且应用需要接收的字段或选择用 `TwoWay`。从应用状态推导的展示值用 `OneWay`，例如 `IsSubmitting` 或随选择出现的操作栏。在示例中把这些绑定方向写清楚。集合变动用可观察集合，或替换集合并发出 `PropertyChanged`。绑定到 UI 的集合在 UI 线程更新。

## 常用控件的绑定和命令契约

| 场景 | 绑定和类型 | 应用负责什么 |
| --- | --- | --- |
| 编辑文本或从固定项中选择 | 双向绑定 `AlderTextField.Text` 和 `AlderSelect.SelectedItem`。选择项来自 `ItemsSource`，对象标签按需提供选项或已选项模板。 | 持久化稳定的选项键，先重建列表再恢复选中。 |
| 录入数值、日期或时间 | 双向绑定相应控件的 `Value`。日期及时间选择器分别用 `DateOnly?` 和 `TimeOnly?`。区间和组合类型按实际引用的版本检查。 | 保留业务值和单位，视图负责展示格式。 |
| 表单提交 | 把 `ICommand` 绑定到 `AlderForm.SubmitCommand`，需要参数时用 `SubmitCommandParameter`。提交按钮绑定表单的 `Submit`。应用驱动 `IsSubmitting`。 | 表单负责校验并定位首个无效字段。业务校验可用 `INotifyDataErrorInfo`。保存失败保留草稿，并阻止重复提交。 |
| 导航和拖动分栏 | `AlderSidebar.SelectedItem` 绑定到路由对象。需要恢复分栏时，双向绑定 `AlderResizablePanel.Size` 的 `GridLength?` 和 `IsCollapsed` 的 `bool`。 | 保存路由键或带单位的尺寸。桌面侧栏偏好与紧凑抽屉的临时状态分别维护。 |
| 排序、选中与批量操作 | `AlderTable.RowKeySelector` 用 `Func<object, object>`，`SelectedKeys` 用 `IReadOnlyCollection<object>?` 双向绑定，排序描述用 `AlderTableSort?`。由选中状态决定操作栏时，将 `AlderActionBar.IsOpen` 单向绑定。 | 保存并恢复键的原始类型。决定筛掉的项是否继续选中。用 `DismissCommand` 清除选择，执行批量命令时重新判断是否可用。 |
| 拖动重排 | `AlderDataGrid.ReorderCommand` 接收 `DataGridReorderRequest`，`AlderKanban.ReorderCommand` 接收 `KanbanMoveRequest`。 | 按最新状态定位源项、目标与落点，修改数据并持久化排序。 |
| 上传文件 | `AlderDropZone.FilesChangedCommand` 接收 `DropZoneFilesChangedEventArgs`，重试及移除命令接收 `AlderDropZoneFile`。 | 将有效文件加入队列，管理真实进度和取消。恢复历史时按业务状态决定如何继续。 |
| 会话和审批 | 双向绑定 `AlderPromptInput.Text`。由真实请求驱动 `IsSubmitting`、`IsRunning`、`SendCommand`、`StopCommand`。用 `AlderApprovalCard.CommandParameter` 传请求 ID。 | 控件先更新 `Decision`，再调用命令。用应用状态核对待处理请求，按请求 ID 只记录一次决定。 |

[应用壳与设置绑定](../../samples/Alder.Avalonia.Scenarios/README.md) · [数据绑定示例](data-controls.zh-CN.md) · [操作和浮层示例](navigation-and-actions.zh-CN.md) · [会话和流式输出](chat-and-markdown.zh-CN.md)

## 用带类型的模板展示选中记录

由页面 ViewModel 提供可通知的 `WorkItem?` 类型 `Details` 和派生的 `HasDetails`。页面正文用 `AlderContentControl` 承载绑定内容和模板，给模板声明自己的 `x:DataType`。`Content` 的绑定读取页面 ViewModel，模板内的绑定读取选中的行。

~~~xml
<alder:AlderContentControl Content="{CompiledBinding Details}"
                           IsVisible="{CompiledBinding HasDetails}">
  <alder:AlderContentControl.ContentTemplate>
    <DataTemplate x:DataType="local:WorkItem">
      <StackPanel Spacing="4">
        <alder:AlderTextBlock Text="{CompiledBinding Title}" FontWeight="SemiBold"
                              TextWrapping="Wrap" />
        <alder:AlderTextBlock Text="{CompiledBinding Description}" TextWrapping="Wrap" />
      </StackPanel>
    </DataTemplate>
  </alder:AlderContentControl.ContentTemplate>
</alder:AlderContentControl>
~~~

将 `local` 命名空间与行类型替换成项目实际使用的类型。检查可滚动详情时，要在选中及切换布局后确认标题和正文实际渲染。直接把 `ContentPresenter` 放进滚动区时，即使 ViewModel 中有选中记录，页面正文也可能为空。[键盘与窄窗布局](data-controls.zh-CN.md#键盘进入网格与窄窗详情)

## 复制带校验的保存表单

三个代码块分别放到 `ProfileView.axaml`、`ProfileView.axaml.cs` 和 `ProfileViewModel.cs`。按需改 `Example` 命名空间，在应用中加载 `AlderTheme`。由宿主提供模型，例如 `new ProfileView { DataContext = new ProfileViewModel(SaveProfileAsync) }`。

~~~xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:alder="using:Alder.Avalonia.Controls"
             xmlns:vm="using:Example"
             x:Class="Example.ProfileView" x:DataType="vm:ProfileViewModel">
  <alder:AlderForm x:Name="ProfileForm" SubmitCommand="{CompiledBinding SaveCommand}"
                   IsSubmitting="{CompiledBinding IsSubmitting}" AutomationProperties.Name="Profile">
    <StackPanel Spacing="12">
      <alder:AlderTextField Label="Display name" IsRequired="True"
                           IsReadOnly="{CompiledBinding IsSubmitting}"
                           Text="{CompiledBinding DisplayName, Mode=TwoWay}" />
      <alder:AlderAlert Title="Could not save" Description="Your draft is ready to retry."
                        Color="Danger" IsVisible="{CompiledBinding HasError}" />
      <alder:AlderTextBlock Text="Profile saved" IsVisible="{CompiledBinding HasSaved}" />
      <alder:AlderButton Content="Save" Command="{CompiledBinding #ProfileForm.Submit}"
                         IsPending="{CompiledBinding IsSubmitting}" HorizontalAlignment="Left" />
    </StackPanel>
  </alder:AlderForm>
</UserControl>
~~~

~~~csharp
using Avalonia.Controls;

namespace Example;

public sealed partial class ProfileView : UserControl
{
    public ProfileView() => InitializeComponent();
}
~~~

保存回调在成功持久化后返回 `true`，预期的业务或服务失败返回 `false`。由宿主按应用的错误处理规则映射基础设施异常。示例将 `IOException` 作为可重试失败，在 UI 线程发起并发布状态。项目已有处理取消和错误的异步命令时可继续复用。

~~~csharp
using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Example;

public sealed class ProfileViewModel : INotifyPropertyChanged
{
    private enum SaveState { Idle, Saving, Saved, Failed }

    private readonly Func<string, Task<bool>> saveProfile;
    private readonly SubmitCommand submit;
    private SaveState state;
    private string displayName = "";

    public ProfileViewModel(Func<string, Task<bool>> saveProfile)
    {
        this.saveProfile = saveProfile;
        submit = new SubmitCommand(this);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string DisplayName
    {
        get => displayName;
        set
        {
            if (displayName == value)
                return;

            displayName = value;
            Notify(nameof(DisplayName));
            if (!IsSubmitting)
                SetState(SaveState.Idle);
        }
    }

    public ICommand SaveCommand => submit;
    public bool IsSubmitting => state == SaveState.Saving;
    public bool HasError => state == SaveState.Failed;
    public bool HasSaved => state == SaveState.Saved;

    private async Task SaveAsync()
    {
        if (IsSubmitting || string.IsNullOrWhiteSpace(DisplayName))
            return;

        var name = DisplayName.Trim();
        var outcome = SaveState.Idle;
        SetState(SaveState.Saving);
        try
        {
            outcome = await saveProfile(name) ? SaveState.Saved : SaveState.Failed;
        }
        catch (IOException)
        {
            outcome = SaveState.Failed;
        }
        finally
        {
            SetState(outcome);
        }
    }

    private void SetState(SaveState next)
    {
        if (state == next)
            return;

        state = next;
        Notify(nameof(IsSubmitting));
        Notify(nameof(HasError));
        Notify(nameof(HasSaved));
        submit.Refresh();
    }

    private void Notify(string property) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));

    private sealed class SubmitCommand(ProfileViewModel owner) : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => !owner.IsSubmitting;
        public async void Execute(object? parameter) => await owner.SaveAsync();
        public void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
~~~

字段为空时依旧可以点击提交，让控件校验并显示必填错误。保存方法也有独立的执行保护。按钮先调用表单的命令，校验通过后才调用 ViewModel。可以依次验证空值、等待、失败后重试与保存成功。[Gallery 表单示例](../../samples/Alder.Avalonia.Gallery/Views/FormExample.axaml) · [反馈用法](feedback.zh-CN.md)
