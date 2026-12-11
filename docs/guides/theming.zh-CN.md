# 主题接入

[English](theming.md) · **简体中文**

在 `Application.Styles` 加载 [`AlderTheme`](../../src/Alder.Avalonia/Themes/AlderTheme.axaml)。混用时先加载应用的基础主题，再加载 Alder。桌面窗口需要 Alder 标题栏时用 `AlderWindow`。给现有应用接入单个页面时，沿用已有兼容的主题和窗口配置。[安装说明](../NuGet.zh-CN.md) · [仅加载 Alder 的示例](../../samples/Alder.Avalonia.Scenarios/App.axaml)

从[版本主题源码索引](../components/themes.md)查目标控件的模板、样式和局部资源。比如 [Tables.axaml](../../src/Alder.Avalonia/Themes/Tables.axaml) 在 Light 和 Dark 字典中分别定义 AlderTableRowHover；搜索 AlderMotion.Reduced 可找到滚动部件的过渡条件。离线 ZIP 包含入口字典间接引用的主题。

## 按需求选定制范围

| 需求 | 从哪里开始 | 验证什么 |
| --- | --- | --- |
| 使用标准 Alder 外观 | 使用控件默认值和公开的 `Variant`、`Size`。页面自己绘制的背景与文字通过 `DynamicResource` 取值。 | 在浅色和深色下检查键盘焦点、选中、禁用和无效状态。 |
| 改单个控件的强调程度 | 设置公开属性。按钮主操作用 `Primary`，辅助操作用 `Secondary` 或 `Ghost`，破坏性操作用 `Danger` 或 `DangerSoft`。 | 查当前控件自己的枚举。各控件家族的变体可能不同。 |
| 页面内重复使用的局部调整 | 用样式类，或在最近的共同视图、窗口上覆盖资源。修改前确认控件模板实际读取的是哪些键。 | 检查相邻页面是否维持各自外观，并验证弹层或浮层能取到预期资源。 |
| 应用级品牌色 | 在应用的 Light 和 Dark 字典中成组调整同一语义的资源。按受影响控件补齐前景、悬停、浅色填充及焦点资源。 | 检查受影响的状态及实际文字对比度。同一个键可能影响多个控件家族。 |
| 控件结构确实需要调整 | 查看当前版本的主题字典。需要换控件外壳或调整模板结构时再使用 `ControlTheme`。 | 保留模板必需部件、焦点、无障碍、命令和双向绑定。 |

文字用 `AlderInk` 或 `AlderMuted`，表面用 `AlderSurface`、`AlderSurfaceSecondary` 或 `AlderNeutral`，边界用 `AlderBorder` 或 `AlderSeparator`。主按钮使用共享的 `AlderAccent` 底色、`AlderAccentHover` 交互底色和 `AlderOnAccent` 文字色。次要字段使用 `AlderSecondaryFieldFill` 和 `AlderSecondaryFieldHover`，链接使用 `AlderInk`，默认标签页选中块使用 `AlderTabIndicator`。对话框状态图标使用相应主题的成功或警告柔和配色。焦点、选中、按压和阴影可能各有专用资源，覆盖前查看类型主题和对应状态选择器。固定几何图标和命名模板通常用 `StaticResource`，随主题变化的画刷和阴影用 `DynamicResource`。[公共资源](../../src/Alder.Avalonia/Themes/AlderTheme.axaml) · [按钮主题](../../src/Alder.Avalonia/Themes/Buttons.axaml) · [设计规则](../../DESIGN.zh-CN.md)

## 应用浅色、深色或跟随系统

应用或窗口可用 `RequestedThemeVariant` 选择 `ThemeVariant.Light`、`ThemeVariant.Dark` 或 `ThemeVariant.Default`。没有上层显式覆盖时，Default 跟随继承值或系统主题。`ThemeVariantScope` 可用于局部预览。需要保存偏好时，可保存 `system` 这样的稳定键，再映射到主题变体并绑定到窗口。使用 `AlderUserMenu` 的主题切换器且由 ViewModel 管理主题时，设置 `AutoApplyTheme="False"` 并绑定 `ThemeMode`，让偏好只有一个写入来源。[设置 ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/SettingsViewModel.cs) · [窗口绑定](../../samples/Alder.Avalonia.Scenarios/Views/WorkspaceWindow.axaml) · [主题局部预览](../../samples/Alder.Avalonia.Gallery/Views/AppLayoutBindingExample.axaml)

## 局部覆盖主题色

以下示例调整单个视图里的主操作配色。其他控件状态可能使用单独的键。示例假定应用已加载 `AlderTheme`。

~~~xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:alder="using:Alder.Avalonia.Controls">
  <UserControl.Resources>
    <ResourceDictionary>
      <ResourceDictionary.ThemeDictionaries>
        <ResourceDictionary x:Key="Light">
          <SolidColorBrush x:Key="AlderAccent" Color="#5B358B" />
          <SolidColorBrush x:Key="AlderAccentHover" Color="#6F46A3" />
          <SolidColorBrush x:Key="AlderOnAccent" Color="#FFFFFF" />
        </ResourceDictionary>
        <ResourceDictionary x:Key="Dark">
          <SolidColorBrush x:Key="AlderAccent" Color="#BFA7FF" />
          <SolidColorBrush x:Key="AlderAccentHover" Color="#D0C0FF" />
          <SolidColorBrush x:Key="AlderOnAccent" Color="#20173A" />
        </ResourceDictionary>
      </ResourceDictionary.ThemeDictionaries>
    </ResourceDictionary>
  </UserControl.Resources>
  <Border Padding="16" Background="{DynamicResource AlderSurface}"
          BorderBrush="{DynamicResource AlderBorder}" BorderThickness="1">
    <StackPanel Spacing="8">
      <alder:AlderTextBlock Text="Workspace" Foreground="{DynamicResource AlderInk}" />
      <alder:AlderButton Variant="Primary" Content="Continue" HorizontalAlignment="Left" />
    </StackPanel>
  </Border>
</UserControl>
~~~

涉及弹层和浮层时，到实际拥有浮层的宿主内检查资源和焦点。为外阴影与焦点环留空间，只裁剪需要圆角的内层。在目标窗宽和 DPI 下检查浅色、深色的实际边缘。[菜单和浮层指南](navigation-and-actions.zh-CN.md#dialogdrawersheet-与菜单) · [MVVM 绑定](mvvm-integration.zh-CN.md)
