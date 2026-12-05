# 反馈接入

[English](feedback.md) · **简体中文**

根据发生了什么、用户在哪里能采取行动、信息应保留多久来选反馈。用真实的数据及请求状态计算可见性和文案。关键信息用文字表达，并让键盘和辅助技术用户也能触达。

| 状态 | 首选 | 绑定或提供 |
| --- | --- | --- |
| 首次加载，内容布局已知 | 内容区用 `AlderSkeleton`。紧凑的等待提示用 `AlderSpinner`，独立加载区可用 `AlderLoader`。 | 由首次加载状态决定是否显示。上下文无法说明在等什么时，补上可读的加载文案。 |
| 刷新时旧结果仍有用 | 保留结果，在入口用 `AlderButton.IsPending` 或小型旋转指示。 | 将等待状态绑定到当前请求，阻止重复发起命令。 |
| 传输或任务的进度可测 | 横向行或面板用 `AlderProgressBar`，紧凑环形用 `AlderProgressCircle`。 | `Minimum`、`Maximum` 和 `Value` 使用同一单位。未知进度用 `IsIndeterminate`，避免显示虚构百分比。 |
| 展示容量或使用率 | 用 `AlderMeter`，例如已用存储空间与总容量。 | 测量值、范围、单位和警告阈值由应用维护。 |
| 查询成功但没有结果 | 用 `AlderEmptyState`，按情况提供清除筛选或创建首条记录的操作。 | 成功且结果数为零时显示。设置 `Title` 和 `Description`，操作放在内容区。 |
| 某个字段校验失败 | 用 `AlderTextField` 的校验，或把 `AlderFieldError` 关联到独立输入控件。 | 业务校验用 `INotifyDataErrorInfo` 或字段公开的错误属性。通过 `AlderForm.Submit` 提交，让表单定位第一个无效字段。 |
| 业务错误需要重试、缺少权限或必须处理 | 在受影响区域保留 `AlderAlert`。 | 绑定 `Title`、`Description` 和可见性，通过 `Actions` 放重试或恢复操作。严重程度同时用文字和颜色表达。 |
| 短暂成功或非阻断结果 | 在归属窗口调用 `Toast.Show`。 | 结果产生后触发一次。关键说明和必做操作放在页面或对话框。 |
| 必须先让用户决定 | 标准询问用 `MessageBox.ShowAsync`，结构化输入用 `Dialog.ShowModalAsync`。 | 等待结果再提交。取消后保留应保留的草稿。 |

[反馈场景](../scenarios/actions-and-feedback.zh-CN.md#请求与结果状态) · [表单用法](forms.zh-CN.md) · [对话框宿主](navigation-and-actions.zh-CN.md#dialogdrawersheet-与菜单)

## 用同一套请求生命周期驱动页面

1. 首次加载时，在等待请求前把对应区域标记为加载中。
2. 当前请求返回后，根据结果进入有内容、空结果或出错状态。刷新失败后如果保留旧数据，将错误放在旧数据附近，并保留重试入口。
3. 异步搜索返回顺序可能与发送顺序不同。发布新状态前，取消或忽略已经失效的结果。页面关闭时按应用约定取消或断开任务。
4. 保存失败时保留草稿，无论结果如何都撤下等待状态。应用确认保存后再显示成功。表单先走控件内置的校验流程。

同一结果在需要时提供一次可读状态提示。给纯图标操作设置无障碍名称。开启减少动效或无法区分颜色时，仍应能区分等待与失败。[MVVM 表单示例](mvvm-integration.zh-CN.md#复制带校验的保存表单) · [减少动效](motion.zh-CN.md#接入减少动效偏好)

## 找到 Toast 的宿主

`Toast.Show` 在 UI 线程调用。将已附加到目标窗口的控件作为 `owner`，多窗口时就能找到正确宿主。`AlderWindow` 打开后会提供默认宿主。其他拥有浮层的窗口可在打开后调用 `Toast.Register(topLevel)`，关闭时对返回的宿主调用 `Unregister()`。使用命名宿主时，注册和显示都传同一个 `hostId`。

~~~csharp
using Alder.Avalonia.Controls;
using Avalonia.Controls;

static ToastHandle ShowSaved(Control owner) =>
    Toast.Show(new ToastOptions("Preferences saved") { Variant = ToastVariant.Success }, owner);
~~~

Toast 跟踪后台操作时，保留返回的 `ToastHandle`。`TryUpdate` 可更新仍然存在的提示并重启它的显示时长，`Completion` 返回提示关闭原因。操作是否成功仍由应用任务决定。在 MVVM 中，由拥有正确窗口控件的视图或通知呈现服务发出提示。[Toast 源码](../../src/Alder.Avalonia/Controls/Overlays/Toast.cs) · [Toast 与宿主示例](../../samples/Alder.Avalonia.Gallery/ViewModels/ToastViewModel.cs)

## 通知中心与窗口通知

将 `AlderNotificationCenter.ItemsSource` 绑定到按展示顺序排列的 `ObservableCollection<AlderNotificationItem>`。条目支持标题、描述、分组、时间、类型和可选命令。打开一条消息会标记已读并执行该条目的命令。未读筛选和全部标为已读使用同一份数据。应用可以保存 `IsRead`，也可以通过 `OpenInboxCommand` 打开完整历史页面。

`AlderWindowNotification.Show` 显示 304 DIP 宽的紧凑消息。`NotificationType` 决定图标和颜色。纯文本消息显示标题和正文。通过 `WindowNotificationOptions.Content` 和可选的 `ContentTemplate` 提供富内容正文。

~~~csharp
using Alder.Avalonia.Controls;
using Avalonia.Controls.Notifications;

var handle = AlderWindowNotification.Show("构建失败", NotificationType.Error,
    "Gallery 预览未生成。", new WindowNotificationOptions
    {
        Owner = ownerControl,
        Key = "gallery-build",
        Position = NotificationPosition.BottomRight
    });
handle.TryUpdate("构建完成", NotificationType.Success);
~~~

默认位置为 `BottomRight`，支持 `NotificationPosition` 的六个位置。默认 `Expiration` 为零，消息保持显示直到关闭。使用句柄或同一窗口内的相同键，可原位更新正在显示的消息。每个位置默认显示三条。可以在 `AlderWindow` 中设置 `this.WindowNotification.MaxCount = 5`，绑定 `WindowNotificationMaxCount`，或调用 `AlderWindowNotification.SetMaxCount(5, owner: ownerControl)`。达到上限后，新消息入场，同时该位置最早的消息退出，关闭原因为 `ToastCloseReason.Evicted`。调低上限时，从最早的消息开始关闭超出的条目。顶部弹出新消息时，旧消息向下让位。底部弹出时，旧消息向上让位。关闭一条后，剩余消息平滑补位。减少动效模式下直接定位到最终位置。`Close` 和 `CloseAll` 关闭窗口弹窗，通知中心继续通过应用的数据保留历史和已读状态。

`AlderWindow` 自动挂载和卸载宿主。使用单视图宿主时，在视图附加后调用 `AlderWindowNotification.Register(topLevel)`。需要投递到指定窗口时，显式传入 `Owner`。[Gallery 示例](../../samples/Alder.Avalonia.Gallery/Views/NotificationCenterExample.axaml)
