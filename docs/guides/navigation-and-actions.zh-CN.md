# 导航、浮层和操作栏

[English](navigation-and-actions.md) · **简体中文**

## AppLayout 与 Sidebar

Gallery 在窄窗口中也会从顶部打开 Sidebar 和 AppLayout 示例页。

用 `AlderAppLayout` 放置 `Sidebar`、`Navbar`、`Toolbar`、`Content`、`Aside` 和 `Footer`。侧栏通过 `AlderSidebarGroup`、`AlderSidebarMenu` 组织项目，可以用 `IsSearchEnabled` 启用统一搜索。把 `AlderSidebar.SelectedItem` 绑定到导航模型，收到选择后根据项目的路由打开内容。

当前主题中，侧栏展开时有标题的 `AlderSidebarGroup` 将内容向内缩进 8 DIP，收起为图标栏时，菜单行和行内图标都居中，开启折叠动画时也适用。每级子菜单再缩进 16 DIP。`AlderSidebarMenu.GuideLines` 默认为 `Hidden`。设置 `GuideLines="Always"` 可显示竖向引导线，设置 `GuideLines="Hover"` 可在悬停时显示。[Sidebar Group API](../components/generated/alder-sidebar-group.api.md) · [Sidebar Menu API](../components/generated/alder-sidebar-menu.api.md)

使用 `SidebarCollapse="Icon"` 时，点击折叠栏中带子项的图标会在旁边打开菜单。侧栏位于左边时，菜单从图标右侧弹出。选中子项会更新同一个选中项，侧栏保持折叠。聚焦带子项的图标后可按 `Enter` 打开菜单，按 `Esc` 关闭。侧栏展开时，子项在原处展开，下方菜单随之让位。

切换选中项时，底色沿滚动区滑过菜单行和分组间隔。未选中行的悬停反馈使用固定的中性色，只改变透明度。启用减少动效后，悬停底色立即切换，指示器直接定位到选中行。

保存路由键和独立的侧栏偏好，例如用户在桌面端选择的打开状态。恢复时先加载可用路由，再查找原路由对应的项。失效路由回到应用设定的默认页面。移动端侧栏的临时展开状态可随紧凑布局重新决定。[AppLayout 示例](../../samples/Alder.Avalonia.Gallery/Views/AppLayoutExample.axaml) · [Sidebar 示例](../../samples/Alder.Avalonia.Gallery/Views/SidebarExample.axaml) · [导航绑定 ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/NavigationBindingViewModel.cs)

| 控件 | 数据与恢复 |
| --- | --- |
| Tabs、Expandable Tabs、Morphing Tabs | 从模型或模板建立页签和内容，绑定当前选择。保存业务页签键，加载完页签后解析成控件需要的项或索引。[Tabs](../../samples/Alder.Avalonia.Gallery/Views/TabsExample.axaml) · [Expandable](../../samples/Alder.Avalonia.Gallery/Views/ExpandableTabsExample.axaml) · [Morphing](../../samples/Alder.Avalonia.Gallery/Views/MorphingTabsExample.axaml) |
| Segment | 给 `AlderSegmentItem.Key` 指定稳定值，双向绑定 `SelectedKey`。保存键可在选项换序后恢复同一选择。[示例](../../samples/Alder.Avalonia.Gallery/Views/SegmentExample.axaml) |
| Stepper、Pagination | 从流程模型计算当前步骤及完成状态。分页用 `CurrentPage` 和 `PageCount`，按新结果页数恢复或重置页码。[Stepper](../../samples/Alder.Avalonia.Gallery/Views/StepperExample.axaml) · [Pagination](../../samples/Alder.Avalonia.Gallery/Views/PaginationExample.axaml) |

分页器按 `CurrentPage` 高亮当前页。默认 `ActivePageVariant="Tertiary"` 使用 `AlderSoft` 底色、`AlderSoftInk` 文字和 `AlderSoftHoverTint` 交互反馈。其他页码使用 Ghost，悬停时显示 `AlderNeutral` 底色。这些画刷均随浅色和深色主题切换。宿主提供选中页对应的数据。[分页器 API](../components/generated/alder-pagination.api.md) · [主题源码](../../src/Alder.Avalonia/Themes/Pagination.axaml)
| Accordion、Disclosure | 组合标题、展开项和内容，按需将展开状态对应到稳定的项目键。[Accordion](../../samples/Alder.Avalonia.Gallery/Views/AccordionExample.axaml) · [Disclosure Group](../../samples/Alder.Avalonia.Gallery/Views/DisclosureGroupExample.axaml) |
| Breadcrumbs、Navbar、Link | 从应用的路由与当前页生成导航内容，链接或命令负责跳转。[Breadcrumbs](../../samples/Alder.Avalonia.Gallery/Views/BreadcrumbsExample.axaml) · [Navbar](../../samples/Alder.Avalonia.Gallery/Views/NavbarExample.axaml) · [Link](../../samples/Alder.Avalonia.Gallery/Views/LinkExample.axaml) |

### 侧栏账号菜单

将 `AlderUserMenu` 放在 `AlderSidebar.Footer`，也适用于 `AlderAppLayout` 内的侧栏或侧栏模板。侧栏主题在入口上方添加分隔线，尾部复用 InlineSelect 图标。弹层宽 188 DIP，优先在按钮右侧打开并对齐底边。空间不足时，弹层翻转并保留 `MenuGap`。

内置 `AlderSegment` 紧接在头像和账号信息下方。选择浅色、深色或跟随系统后，弹层保持打开。双向绑定 `ThemeMode` 可保存主题偏好。默认的 `AutoApplyTheme="True"` 会更新应用和所属窗口的主题。由宿主或局部 `ThemeVariantScope` 管理主题时，设置 `AutoApplyTheme="False"`。设置 `ShowThemeSwitcher="False"` 可隐藏主题切换器。

自定义操作通过 `Items` 或 `ItemsSource` 提供，在弹层中部滚动。`ShowLogOut` 默认为 `False`。设置 `ShowLogOut="True"` 后，内置退出按钮固定在弹层底部，即使没有自定义操作也会显示。可绑定 `LogOutCommand` 和可选的 `LogOutCommandParameter`，或处理 `LogOutRequested` 事件。通过 `LogOutText` 可修改按钮文案。[Sidebar 示例](../../samples/Alder.Avalonia.Gallery/Views/SidebarBindingExample.axaml) · [AppLayout 示例](../../samples/Alder.Avalonia.Gallery/Views/AppLayoutExample.axaml)

## 紧凑工作区页签

顶部文档页签使用 `AlderTabs Variant="Compact"`。绑定 `ItemsSource` 和双向 `SelectedItem`。把可关闭状态绑定到容器的 `AlderTabItem.CanClose`。`CloseTabCommand` 接收源数据项；`ReorderTabCommand` 接收 `AlderTabReorderRequest`，由宿主按 `OldIndex` 和 `NewIndex` 移动集合项。其他页签被拖动时，当前文档保持选中。

当前源码采用中性分层。浅色主题的页签栏为 `#E9E9EC`，选中页签与内容区为 `#F1F1F3`。深色主题分别为 `#202024` 和 `#0C0C0F`。默认卡片与内容区通过面色区分。通过 `Background` 覆盖页签栏底色，通过 `IndicatorBrush` 同时覆盖选中页签与内容区底色。

方向键切换页签，Alt 加左右键排序，Delete 关闭允许关闭的页签。当前页签不接收键盘焦点，鼠标移入时保留选中外观。关闭按钮有独立的命中区域。宽度不足时出现滚动按钮。

可见页签之间切换时，选中轮廓用 150 毫秒滑动就位。旧页签滚出视口后，点击可见页签，轮廓会在首个渲染帧出现在目标处。选择完整可见的页签时，页签栏保持当前滚动位置。内容区交叉淡入淡出，并伴随短距离的纵向移动。减少动效模式下，轮廓直接就位，内容区保留淡入淡出。[Gallery 示例](../components/examples/tabs.md)

## Transitioning Content

将当前页面、步骤或详情对象绑定到 `AlderTransitioningContentControl.Content`。用 `ContentTemplate` 显示同一类型的页面，或在 `DataTemplates` 中为不同类型声明模板。第一次加载直接显示内容，之后替换 `Content` 才会播放过渡。

```xml
<alder:AlderTransitioningContentControl
    Transition="Slide" MinHeight="180" Padding="18"
    Content="{CompiledBinding CurrentPage}"
    ContentTemplate="{StaticResource PageTemplate}"
    IsTransitionReversed="{CompiledBinding IsNavigatingBack}" />
```

先更新 `IsNavigatingBack`，再替换 `CurrentPage`。默认方向为向前，横向推移从右侧入场，垂直浮入从下方入场，遮罩从左侧揭示。返回时三个方向反转。预览区域可用 `Height` 固定尺寸，或用 `MinHeight` 给短内容预留空间。`Background`、`BorderBrush`、`BorderThickness` 和 `CornerRadius` 控制固定外框，`Padding` 控制内容内距。

| `Transition` | 默认时长 | 行为 |
| --- | ---: | --- |
| `CrossFade` | 180 ms | 两层原地淡入淡出，默认模式 |
| `Slide` | 260 ms | 两页等距水平推移 |
| `Rise` | 220 ms | 入场位移 24 DIP，并伴随淡入淡出 |
| `Scale` | 240 ms | 旧内容略微缩小，新内容从 94% 缩放到正常尺寸 |
| `Blur` | 260 ms | 旧内容失焦，新内容渐清 |
| `Reveal` | 300 ms | 同一条遮罩边界水平扫过，扫过的区域显示新页，另一侧保留旧页 |
| `None` | 即时 | 直接显示新内容 |

`Duration` 接受可绑定的 `TimeSpan?`。例如 `Duration="0:0:0.4"` 将过渡设为 400 ms，设为零可即时切换。窗口或任意祖先上的 `AlderMotion.Reduced="True"` 会使用最多 120 ms 的原地淡入淡出。继承的 `PageTransition` 可接入自定义 Avalonia 过渡。若需要在退出完成后释放页面资源，可订阅 `TransitionCompleted` 并检查 `HasRunToCompletion` 和 `From`。

Gallery 为六种动效各提供独立的 Preview、AXAML 和 C#。在每个示例中可双向切换概览、活动和版本，也可开启慢放和减少动效。[Gallery 示例](../../samples/Alder.Avalonia.Gallery/Views/TransitioningContentExample.axaml) · [绑定 ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/TransitioningContentViewModel.cs)

## Resizable

在 `AlderResizable` 中交替放置 `AlderResizablePanel` 和 `AlderResizableHandle`。下面是一个左右布局。让 ViewModel 的 `SidebarSize` 使用 `GridLength?`，`SidebarCollapsed` 使用 `bool`。

```xml
<alder:AlderResizable>
  <alder:AlderResizablePanel DefaultSize="240" MinSize="160" IsCollapsible="True"
                              Size="{CompiledBinding SidebarSize, Mode=TwoWay}"
                              IsCollapsed="{CompiledBinding SidebarCollapsed, Mode=TwoWay}">
    <TextBlock Text="侧栏" />
  </alder:AlderResizablePanel>
  <alder:AlderResizableHandle />
  <alder:AlderResizablePanel DefaultSize="*">
    <TextBlock Text="内容" />
  </alder:AlderResizablePanel>
</alder:AlderResizable>
```

保存尺寸时同时记录数值与单位，如 `240` DIP 或 `1` 星号。恢复时重建 `GridLength`，用保存的开关状态初始化 `IsCollapsed`。首次打开可留空 `Size` 以使用 `DefaultSize`。需要记住折叠之前的尺寸时，业务层可单独记录上一次展开尺寸。[布局示例](../../samples/Alder.Avalonia.Gallery/Views/ResizableExample.axaml) · [拖动绑定 ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/ResizableViewModel.cs)

## 下拉刷新

将 `AlderRefreshContainer` 放进高度有限的区域。它会复用直接传入的滚动容器，以及列表、树和 Alder 表格的视口。自定义内容已有滚动容器时设置 `UseContentScrollViewer`，其余内容由默认模板的 `AlderScrollViewer` 滚动。

从列表顶部下拉，达到 `PullThreshold` 后松手刷新，默认阈值为 64 DIP。静止时内容贴着视口顶部。下拉让出空间时提示逐渐淡入，达到阈值时箭头转向，继续下拉会逐渐增加阻力。等待异步刷新时，状态文字旁的图标持续转动。刷新完成或取消后，提示随内容淡出，内容在 240 毫秒内回位。动画只改变视觉位置，滚动偏移和行布局保持不变。设置 `IsMouseEnabled` 可用鼠标拖拉，桌面按钮也可调用 `RequestRefresh()`，滚动到任意位置都能刷新。

在 `RefreshRequested` 中先调用 `e.GetDeferral()` 再等待异步操作，在 `finally` 中完成延迟。使用 `e.CancellationToken` 在控件卸载时取消加载，并在 ViewModel 中处理加载失败。刷新期间重复发起请求会返回 false。可绑定 `IsRefreshing` 禁用其他刷新入口。减少动效时，内容仍跟随下拉，松手和刷新结束时直接到达目标位置，刷新中的图标采用静态样式。

[Gallery 示例](../../samples/Alder.Avalonia.Gallery/Views/RefreshContainerExample.axaml) · [组件 API](../components/generated/alder-refresh-container.api.md)

## Command Palette

给 `AlderCommand.Groups` 提供 `AlderCommandGroup`。每一项用 `Label`、`Keywords` 和 `Command` 描述执行内容，或者用嵌套的 `Groups` 建立下一级菜单。可以用 `ShowAsync(owner)` 打开浮层。

```csharp
using System.Threading.Tasks;
using System.Windows.Input;
using Alder.Avalonia.Controls;
using Avalonia.Controls;

static Task<DialogResult> ShowCommandsAsync(Control owner, ICommand openSettings)
{
    var palette = new AlderCommand
    {
        Groups = new[]
        {
            new AlderCommandGroup
            {
                Heading = "应用",
                Items = new[]
                {
                    new AlderCommandItem
                    {
                        Label = "打开设置",
                        Keywords = "preferences",
                        Command = openSettings
                    }
                }
            }
        }
    };
    return palette.ShowAsync(owner);
}
```

收藏命令或记录历史时保存应用命令 ID，通过当前命令注册重新绑定操作。查询文本、键盘活跃项等状态可随一次打开结束而重置。[Command 示例](../../samples/Alder.Avalonia.Gallery/Views/CommandExample.axaml) · [分组、子菜单和预览 ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/CommandViewModel.cs)

## Dialog、Drawer、Sheet 与菜单

给覆盖内容提供 `DialogHost`，再调用 `Dialog.ShowModalAsync`、`Drawer.ShowAsync`、`Sheet.ShowAsync` 或 `MessageBox.ShowAsync` 并等待结果。独立桌面窗口可用 `Dialog.ShowWindowAsync`。为对话框表单保留一个临时草稿，在收到确认结果后提交。需要恢复未提交编辑时保存草稿及业务记录 ID，载入时重新创建对话框内容。

```csharp
using System.Threading.Tasks;
using Alder.Avalonia.Controls;
using Avalonia.Controls;

static async Task<bool> ConfirmAsync(Control owner)
{
    var result = await MessageBox.ShowAsync(
        "保存当前修改？",
        new MessageBoxOptions { Buttons = DialogButtons.YesNo },
        owner: owner);
    return result == DialogResult.Yes;
}
```

| 场景 | 接入方式 |
| --- | --- |
| Dialog、Drawer、Sheet | 从视图或 ViewModel 创建内容，按场景选择模态确认、侧边编辑或贴边呈现。[Dialog](../../samples/Alder.Avalonia.Gallery/Views/DialogExample.axaml) · [Drawer](../../samples/Alder.Avalonia.Gallery/Views/DrawerExample.axaml) · [Sheet](../../samples/Alder.Avalonia.Gallery/Views/SheetExample.axaml) |
| Context Menu、Popover、Bloom Menu | 由触发器提供业务上下文，给各菜单条目绑定命令及参数。开关状态用于控制这次交互。[Context Menu](../../samples/Alder.Avalonia.Gallery/Views/ContextMenuExample.axaml) · [Popover](../../samples/Alder.Avalonia.Gallery/Views/PopoverExample.axaml) · [Bloom Menu](../../samples/Alder.Avalonia.Gallery/Views/BloomMenuExample.axaml) |
| Emoji Picker | 绑定 `SelectedEmoji`，用 `RecentEmojis` 提供最近选择的可写列表。保存 Emoji 字符串，重新打开时填充该列表。[示例](../../samples/Alder.Avalonia.Gallery/Views/EmojiPickerExample.axaml) |
| Toast、Tooltip、Hover Card | Toast 由操作结果触发，Tooltip 与 Hover Card 从当前元素及其数据生成提示内容。[Toast](../../samples/Alder.Avalonia.Gallery/Views/ToastExample.axaml) · [Tooltip](../../samples/Alder.Avalonia.Gallery/Views/ToolTipExample.axaml) · [Hover Card](../../samples/Alder.Avalonia.Gallery/Views/HoverCardExample.axaml) |

### 菜单指针反馈

默认的 `AlderDropdownFlyout`、`AlderMenuFlyout` 和 `AlderContextMenu` 会在指针于菜单项边缘轻微移动时保留高亮，进入下一项后再切换。使用键盘时，高亮随菜单焦点变化。Dropdown 从首个合成帧起就在最终尺寸和位置淡入，减少动效时立即显示或隐藏。

## 按钮

用 `Command` 和 `CommandParameter` 绑定操作，通过 `IsPending` 绑定进行中的请求。按钮默认使用 `Primary` 样式和横排布局。横排 Medium 最小高度为 36 DIP，Small 为 32 DIP。设置 `Shape="Capsule"`、`Shape="Rounded"` 或 `Shape="SmallRadius"`，分别使用 24、12、6 DIP 圆角。也可以直接设置 `CornerRadius` 自定义圆角。

按钮和输入框需要用同一档圆角时，将 `Shape` 设为 `Capsule`（24 DIP）、`Rounded`（12 DIP）或 `SmallRadius`（6 DIP）。AlderButton、ToggleButton、Toggle Split Button 和 ButtonGroup 可直接使用。按钮组把档位传给组内按钮，拼接时只有外侧边角使用圆角。复选卡片和单选卡片可在各自的项上设置档位。直接给按钮设置 `CornerRadius` 时优先使用该值。[输入控件圆角档位](forms.zh-CN.md#输入控件圆角档位)

选择 `Variant="Soft"` 或 `Variant="Solid"` 后，用 `Color` 选取 Neutral、Success、Info、Warning 或 Error，默认为 Neutral。主题提供深浅配色下的默认、悬停、按下和中性禁用色，并显示键盘焦点环。Primary 默认使用 `AlderAccent`（#0485F7），悬停、按下及键盘聚焦时使用 `AlderAccentHover`（#3592F9）。默认文字色 `AlderOnAccent`（#FCFCFC）和两种底色与 HeroUI Web 的默认 Primary 配色一致。Danger 使用 Alder 的危险操作配色。标准横向按钮使用 2 DIP 蓝色键盘焦点环，距离按钮 2 DIP。拼接按钮在分段内部绘制焦点环。Outline 在各交互状态下使用 1 DIP 边框。标准 Tertiary 和 Ghost 使用 `AlderMuted`。

纯图标 Ghost 按钮可通过 `IsIconOnly="True"` 或 `Classes="icon"` 启用，并用 `Color` 设置图标颜色。Neutral 和禁用态用 Ghost 的默认前景色。按钮静止时透明，交互时使用原有的中性底色。自带显式前景色的图标控件会保留其颜色。

```axaml
<alder:AlderButton Variant="Ghost" IsIconOnly="True" Color="Error"
                   Icon="{StaticResource AlderIconTrash}" AutomationProperties.Name="删除" />
```

设置 `Layout="Vertical"` 后，图标底座与下方文字分开绘制。Small、Medium、Large 的底座边长分别为 40、48、56 DIP，默认圆角为 12 DIP。选择 Capsule 可将底座设为圆形，`CornerRadius` 可覆盖底座圆角。图标和文字共用一个命令和 Tab 焦点。等待时，旋转指示器占用图标位置。没有图标时收起空底座，保留文字。对于只有图标的按钮，设置 `AutomationProperties.Name`。如果需要在按钮组中让竖排项单独排列，设置 `Joined="False"`。

```axaml
<alder:AlderButton Layout="Vertical" Shape="Rounded"
                   Variant="Soft" Color="Info" Size="Small"
                   Icon="{StaticResource AlderIconInfo}" Content="查看详情"
                   Command="{CompiledBinding ViewDetailsCommand}" />
```

[按钮 API](../components/generated/alder-button.api.md) · [Gallery 示例](../components/examples/button.md)

## 分裂切换按钮

`AlderToggleSplitButton` 将开关按钮与菜单箭头组合在一起。双向绑定 `IsChecked`，在主按钮上使用 `Command`，并将 `AlderMenuFlyout` 赋给 `Flyout`。菜单默认与整组按钮的起始边对齐，底部空间不足时翻到上方。显式配置的弹出方向也使用整组按钮作锚点。打开或关闭菜单会保留主按钮的状态。菜单项可在应用预设时主动设置开关状态。

用 `MenuButtonName` 指定有上下文的无障碍名称。两段可各自获得焦点。箭头获焦后按向下键，或在控件内按 Alt+↓，即可打开菜单。按 Esc 关闭。Small、Medium 和 Large 的图标分别为 12、14 和 16 DIP，箭头点击区仍为标准的 32、36 和 40 DIP。浅色和深色共用尺寸，主按钮使用主题内的选中颜色。

[Gallery 示例](../../samples/Alder.Avalonia.Gallery/Views/ToggleSplitButtonExample.axaml) · [组件 API](../components/generated/alder-toggle-split-button.api.md)

## 放射菜单

用 `AlderRadialMenuItem` 定义一组短操作。使用标准按钮的 `Command` 和 `CommandParameter`，`Icon` 可接收几何图形或图标控件。操作来自视图模型时可绑定 `ItemsSource` 和 `ItemTemplate`。通过 `OpenLabel` 和 `CloseLabel` 设置本地化名称。

`OpenDuration` 接受非负 `TimeSpan`，默认 600 毫秒。设为零可立即展开，也可绑定应用设置。修改在下一次展开生效。菜单顺时针旋出、逆时针旋回。完全展开后收起用时 480 毫秒。中心按钮回到触发位置时持续显示底色。`AlderMotion.Reduced` 会跳过开合过渡。

`IsOpen` 默认双向绑定。方向键在可用操作间循环，Enter 或空格执行当前操作，Esc 关闭浮层。点击高亮仅用于当次反馈。当前工具等业务状态由视图模型保存。

鼠标停在中心按钮上时，按钮保持默认底色。扇形菜单项悬停时会着色并抬升，点击时短暂显示确认底色。描边用于提示键盘焦点。减少动态效果时，扇形菜单项保留悬停着色并取消抬升。

```xml
<a:AlderRadialMenu OpenDuration="0:0:0.8" OpenLabel="工具" CloseLabel="收起">
  <a:AlderRadialMenuItem Content="画笔" Command="{CompiledBinding UseBrush}" />
  <a:AlderRadialMenuItem Content="橡皮擦" Command="{CompiledBinding UseEraser}" />
  <a:AlderRadialMenuItem Content="缩放" Command="{CompiledBinding Zoom}" />
</a:AlderRadialMenu>
```

[Gallery](../../samples/Alder.Avalonia.Gallery/Views/RadialMenuExample.axaml) · [AlderRadialMenu API](../components/generated/alder-radial-menu.api.md)

## Action Bar、Expandable Action Bar 与 Overflow Actions

Expandable Action Bar 由鼠标悬停触发展开时，会保留最初进入的操作的高亮和点击归属。鼠标移动到另一项后，高亮和点击目标随之切换。

- `AlderActionBar` 适用于选中行后的批量操作。由业务选中项决定 `IsOpen` 和操作可用性，`Prefix` 可以显示选中数量。恢复后根据加载的选择键重新计算操作状态。[示例](../../samples/Alder.Avalonia.Gallery/Views/ActionBarExample.axaml) · [操作 ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/ActionBarViewModel.cs)
- `AlderExpandableActionBar` 适用于常驻图标工具栏。用 `AlderExpandableActionBarItem.Command` 执行动作，`IconMotion` 设置图标效果。需要记住选中工具时，保存应用的工具 ID，再映射到 `SelectedIndex`。指针移入、首次在工具栏内移动、键盘聚焦或应用设置可展开工具栏。[示例](../../samples/Alder.Avalonia.Gallery/Views/ExpandableActionBarExample.axaml) · [ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/ExpandableActionBarViewModel.cs)
- `AlderOverflowActions` 把主要操作放入 `PrimaryActions`，将次要操作放入 `OverflowActions`。每一项是可绑定命令的 `AlderOverflowAction`，`CollapseOnAction` 控制执行后是否收起。应用可按权限和数据上下文重建操作列表。[示例](../../samples/Alder.Avalonia.Gallery/Views/OverflowActionsExample.axaml) · [ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/OverflowActionsViewModel.cs)
