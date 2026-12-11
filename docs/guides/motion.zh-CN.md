# 动效接入

[English](motion.md) · **简体中文**

优先使用控件自带的动效，并把动效用于用户能理解的状态变化。ViewModel 提交业务状态，视图负责播放。时长变化、减少动效或过渡中断，都应落到同一个最终业务状态。

| 用户操作 | 首选 | 接入方式 |
| --- | --- | --- |
| 按下并释放命令按钮 | 使用 `AlderButton` 的默认行为。需要额外视觉提示时加入 `AlderPressableFeedback`。 | 用 `AlderButton.Feedback` 配置 `Effects="Highlight"`。需要随按压显示波纹或缩放时用 `Ripple` 或 `SpringScale`，保留原来的命令与焦点。 |
| 需要刻意长按确认 | 使用 `AlderPressableFeedback` 的 `HoldConfirm`。 | 从 Gallery 的长按示例接入。命令保持单一执行入口，检查提前释放和键盘激活。 |
| 跟踪真实的异步操作 | 从操作本身发布等待、可测进度和完成状态。 | 用 `AlderButton.IsPending`、旋转指示或进度控件呈现真实状态。`ProgressFeedback` 是点击后播放的扫过效果。 |
| 替换页面、步骤或详情 | 用 `AlderTransitioningContentControl`。 | 普通替换用 `CrossFade`，方向具有导航意义时用 `Slide`。替换 `Content` 前先设置 `IsTransitionReversed`。 |
| 展开内容、打开浮层或浏览 | 使用 AppLayout、Disclosure、菜单、Dialog、Carousel 或 Image View 的控件动效。 | 绑定公开的选中或打开状态。拖动跟随实际操作，按控件的提交或请求契约更新业务状态。 |
| 在加载阶段显示占位提示 | 结构性占位用 `AlderSkeleton`，临时文字提示可用 `AlderTextShimmer`。 | 数据或错误到达后切换状态，开启减少动效再检查等待过程。 |

[按压反馈](../../samples/Alder.Avalonia.Gallery/Views/PressableFeedbackExample.axaml) · [页面过渡](../../samples/Alder.Avalonia.Gallery/Views/TransitioningContentExample.axaml) · [图片查看](../../samples/Alder.Avalonia.Gallery/Views/ImageViewExample.axaml) · [骨架屏](../../samples/Alder.Avalonia.Gallery/Views/SkeletonExample.axaml)

[按控件查实际主题与过渡条件](../components/themes.md)。地图 FlyTo 的减少动效分支在 [AlderMap.cs](../../src/Alder.Avalonia/Controls/DataDisplay/AlderMap.cs)，标记聚类切换见 [AlderMapClusters.cs](../../src/Alder.Avalonia/Controls/DataDisplay/AlderMapClusters.cs)。

Select 和 Autocomplete 的列表在首个可见帧就处于最终位置。Autocomplete 浮层内的搜索框获得焦点时立即显示焦点描边。开启动效时选择器浮层关闭会淡出。Dropdown 从首个合成帧起就在最终尺寸和位置淡入，减少动效时立即显示或隐藏。

标准 Select 会在鼠标悬停或键盘聚焦时，用临时浮层宿主提前布局较短的纯文本列表。预备期间选择器仍处于关闭状态。

## 接入减少动效偏好

`AlderMotion.Reduced` 是可继承的附加属性。可在窗口或布局根绑定一个可通知的布尔偏好，或由宿主调用 `AlderMotion.SetReduced(root, value)`。用户偏好或系统偏好如何读取由宿主决定。浮层由独立宿主承载时，在实际宿主检查生效状态。应用自己写的 Avalonia 动画也应通过样式或代码读取同一偏好。

示例中的 `ReduceMotion` 是可写布尔属性，`IsNavigatingBack` 在替换 `CurrentPage` 前设置。外层视图声明 `alder` 命名空间和 ViewModel 的 `x:DataType`。页面对象需要对应的数据模板。

~~~xml
<StackPanel alder:AlderMotion.Reduced="{CompiledBinding ReduceMotion}" Spacing="12">
  <alder:AlderSwitch Content="Reduce motion"
                     IsChecked="{CompiledBinding ReduceMotion, Mode=TwoWay}" />
  <alder:AlderTransitioningContentControl Content="{CompiledBinding CurrentPage}"
                                         IsTransitionReversed="{CompiledBinding IsNavigatingBack}"
                                         Transition="Slide" MinHeight="120" />
</StackPanel>
~~~

首次内容立即显示。内置过渡的默认时长为 180 到 300 毫秒，可通过 `Duration` 覆盖。`Transition="None"` 或零时长会立即替换。减少动效时，内置动画模式使用最长 120 毫秒的淡入淡出。其他控件可能直接跳过可选动效。两种模式都应保留焦点和最终状态。[偏好属性源码](../../src/Alder.Avalonia/Controls/AlderMotion.cs) · [页面过渡和时长](navigation-and-actions.zh-CN.md#transitioning-content)

## 给已有命令添加按压反馈

~~~xml
<alder:AlderButton Content="Refresh" Command="{CompiledBinding RefreshCommand}">
  <alder:AlderButton.Feedback>
    <alder:AlderPressableFeedback Effects="Highlight" />
  </alder:AlderButton.Feedback>
</alder:AlderButton>
~~~

在外层视图把 `RefreshCommand` 绑定到 ViewModel 的 `ICommand`。验证键盘与指针激活、按压或拖动取消，以及过渡途中再次切换。进度与错误由实际运行状态决定。[反馈选型](feedback.zh-CN.md) · [MVVM 接入](mvvm-integration.zh-CN.md)
