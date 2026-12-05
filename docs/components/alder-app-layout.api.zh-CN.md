# AlderAppLayout

[English](alder-app-layout.api.md) · **简体中文**

用于整个窗口的响应式应用壳，承载导航、当前页面和可选的上下文区。单个页面内拖动分栏用 `AlderResizable`，同一区域切换多个视图用 `AlderTabs`。

[AppLayout.axaml](../../src/Alder.Avalonia/Themes/AppLayout.axaml)

## 最小接入

外层视图应已加载 `AlderTheme`，并声明 `alder`、相应的 ViewModel 与 `x:DataType`。

~~~xml
<alder:AlderAppLayout ScrollMode="Host" SidebarCollapse="Icon"
                      IsSidebarOpen="{CompiledBinding IsSidebarOpen, Mode=TwoWay}"
                      Content="{CompiledBinding ActiveRoute.Page}">
  <alder:AlderAppLayout.Sidebar>
    <alder:AlderSidebar Header="Workspace"
                        SelectedItem="{CompiledBinding ActiveRoute, Mode=TwoWay}">
      <alder:AlderSidebarMenu ItemsSource="{CompiledBinding Routes}" />
    </alder:AlderSidebar>
  </alder:AlderAppLayout.Sidebar>
</alder:AlderAppLayout>
~~~

`IsSidebarOpen` 是可通知的 `bool`。`ActiveRoute` 是 `Routes` 中所选路由对象，`Page` 通过对应的数据模板显示。完整示例提供标签与图标模板。

## 常用 API

默认值来自属性注册，主题、样式和绑定可覆盖。

| 成员 | 类型 | 默认 | 接入 |
| --- | --- | --- | --- |
| `Sidebar` / `Navbar` / `Toolbar` / `Content` / `Aside` / `Footer` | `object?` | `null` | 向对应区域提供内容。 |
| `SidebarBreakpoint` / `AsideBreakpoint` | `double` | `768` / `1024` | 侧栏与详情区的紧凑断点，单位 DIP。 |
| `IsSidebarOpen` / `IsAsideOpen` | `bool` | `true` / `true` | 默认双向，表示桌面面板状态。 |
| `SidebarWidth` / `AsideWidth` | `double` | `240` / `320` | 默认双向，可拖拽时按需保存宽度。 |
| `SidebarCollapse` | `AppLayoutSidebarCollapse` | `Icon` | 桌面默认图标栏，也支持 OffCanvas 和 None。 |
| `ScrollMode` | `AppLayoutScrollMode` | `Content` | Host 关闭应用壳纵向滚动，用于自带有限视口的页面。 |
| `ActiveOverlay` | `AppLayoutOverlay` | `None` | 只读紧凑浮层状态，与桌面偏好分别处理。 |

## 验证

检查桌面图标栏、窄窗抽屉、Escape 和关闭后的焦点。确认浮层读取到减少动效偏好。内嵌表格需有有限视口。

[AXAML](../../samples/Alder.Avalonia.Scenarios/Views/WorkspaceWindow.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/WorkspaceViewModel.cs) · [Gallery 示例](../../samples/Alder.Avalonia.Gallery/Views/AppLayoutExample.axaml) · [API 源码](../../src/Alder.Avalonia/Controls/Layout/AlderAppLayout.cs)

[完整属性、事件和命令参数](generated/alder-app-layout.api.md) · [外观与动效](generated/alder-app-layout.api.md#appearance-and-motion--外观与动效)
