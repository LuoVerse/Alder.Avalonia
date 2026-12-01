# 导航、窗口与页面布局

[English](navigation-and-layout.md) · **简体中文** · [场景总览](../SCENARIOS.zh-CN.md)

先确定导航层级和页面分区，再确定每个区域由谁滚动、在最小宽度下保留什么。

## 导航层级与页面切换

| 我想做什么 | 首选控件与使用条件 | Gallery 示例 |
| --- | --- | --- |
| 在应用模块之间切换 | `AlderAppLayout` 配合 `AlderSidebar`，提供常驻侧栏和窄窗抽屉。将 `AlderSidebar.SelectedItem` 绑定到当前路由。顶层横向导航用 `AlderNavbar`。 | [App Layout](../../samples/Alder.Avalonia.Gallery/Views/AppLayoutExample.axaml) · [Sidebar](../../samples/Alder.Avalonia.Gallery/Views/SidebarExample.axaml) · [Navbar](../../samples/Alder.Avalonia.Gallery/Views/NavbarExample.axaml) |
| 切换同一页里的多个内容视图 | 首选 `AlderTabs`。需要在紧凑图标栏的选中项上方打开面板时用 `AlderExpandableTabs`。需要 Morphing 动效时用 `AlderTabs` 的 `Variant="Morphing"`。用业务页签键恢复选中。 | [Tabs](../../samples/Alder.Avalonia.Gallery/Views/TabsExample.axaml) · [Expandable Tabs](../../samples/Alder.Avalonia.Gallery/Views/ExpandableTabsExample.axaml) · [Morphing Tabs](../../samples/Alder.Avalonia.Gallery/Views/MorphingTabsExample.axaml) |
| 让少量互斥模式始终可见 | 用 `AlderSegment`，为 `AlderSegmentItem.Key` 设置稳定值并绑定 `SelectedKey`。每个选项对应完整内容视图时用页签。 | [Segment](../../samples/Alder.Avalonia.Gallery/Views/SegmentExample.axaml) |
| 跳转到上级、目标页面或页内章节 | 用 `AlderBreadcrumbs` 展示当前路由层级，用 `AlderLink` 连到单个目标。长页的章节导航用 `AlderFloatingToc`，关联 `ScrollHost`，为目标章节设置匹配的 `AnchorKey`。 | [Breadcrumbs](../../samples/Alder.Avalonia.Gallery/Views/BreadcrumbsExample.axaml) · [Link](../../samples/Alder.Avalonia.Gallery/Views/LinkExample.axaml) · [Floating TOC](../../samples/Alder.Avalonia.Gallery/Views/FloatingTocExample.axaml) |
| 切换结果页或推进向导步骤 | 分页结果用 `AlderPagination` 并绑定 `CurrentPage` 和 `PageCount`。步骤有业务含义且要表示完成情况时，用 `AlderStepper`。 | [Pagination](../../samples/Alder.Avalonia.Gallery/Views/PaginationExample.axaml) · [Stepper](../../samples/Alder.Avalonia.Gallery/Views/StepperExample.axaml) |
| 为页面、步骤或详情切换添加过渡 | 绑定 `AlderTransitioningContentControl.Content`。方向性动效根据实际导航方向设置，并开启 `AlderMotion.Reduced` 验证。 | [Transitioning Content](../../samples/Alder.Avalonia.Gallery/Views/TransitioningContentExample.axaml) |

## 面板、表面与桌面窗口

| 我想做什么 | 首选控件与使用条件 | Gallery 示例 |
| --- | --- | --- |
| 列表旁显示可拖动的详情面板 | 用 `AlderResizable`，在面板之间放置拖动柄。需要恢复分隔位置时绑定 `Size`。固定分栏用 `Grid`。属于整个应用壳的详情区可放入 `AlderAppLayout.Aside`。 | [Resizable](../../samples/Alder.Avalonia.Gallery/Views/ResizableExample.axaml) · [App Layout](../../samples/Alder.Avalonia.Gallery/Views/AppLayoutExample.axaml) |
| 按需展开附加内容 | 单个补充区域用 `AlderDisclosure`，多条展开行用 `AlderDisclosureGroup`。折叠章节是内容的主要阅读入口时用 `AlderAccordion`。 | [Disclosure](../../samples/Alder.Avalonia.Gallery/Views/DisclosureExample.axaml) · [Disclosure Group](../../samples/Alder.Avalonia.Gallery/Views/DisclosureGroupExample.axaml) · [Accordion](../../samples/Alder.Avalonia.Gallery/Views/AccordionExample.axaml) |
| 区分内容区、独立卡片和记录集合 | 一般背景用 `AlderSurface`，相邻区域分界用 `AlderSeparator`。独立内容用 `AlderCard`，有固定信息结构的记录用 `AlderItemCard` 或 `AlderItemCardGroup`。需要指针驱动立体反馈的内容才用 `AlderHoloCard`。 | [Surface](../../samples/Alder.Avalonia.Gallery/Views/SurfaceExample.axaml) · [Separator](../../samples/Alder.Avalonia.Gallery/Views/SeparatorExample.axaml) · [Card](../../samples/Alder.Avalonia.Gallery/Views/CardExample.axaml) · [Item Card](../../samples/Alder.Avalonia.Gallery/Views/ItemCardExample.axaml) · [Holo Card](../../samples/Alder.Avalonia.Gallery/Views/HoloCardExample.axaml) |
| 提示还有内容可滚动 | 用 `AlderScrollShadow` 提示滚动边缘，给实际滚动容器有限视口。检查两端以及嵌套滚动区域。 | [Scroll Shadow](../../samples/Alder.Avalonia.Gallery/Views/ScrollShadowExample.axaml) |
| 启动应用或打开独立登录窗 | 普通桌面窗口用 `AlderWindow`。需要返回登录结果并接续主窗口时，用 `AlderSalashWindow`，登录状态由应用管理。 | [SalashWindow](../../samples/Alder.Avalonia.Gallery/Views/SalashWindowExample.axaml) · [App Layout](../../samples/Alder.Avalonia.Gallery/Views/AppLayoutExample.axaml) |

[导航与操作指南](../guides/navigation-and-actions.zh-CN.md) · [设计系统](../../DESIGN.zh-CN.md)
