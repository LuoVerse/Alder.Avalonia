# Theme integration

**English** · [简体中文](theming.zh-CN.md)

Load [`AlderTheme`](../../src/Alder.Avalonia/Themes/AlderTheme.axaml) in `Application.Styles`. In a mixed app, load its base theme first and Alder after it. Use `AlderWindow` for Alder desktop chrome. Keep an existing compatible application theme and window setup when integrating a single page. [Installation](../NuGet.md) · [Alder-only example](../../samples/Alder.Avalonia.Scenarios/App.axaml)

Look up the control in the [versioned theme source index](../components/themes.md). For example, [Tables.axaml](../../src/Alder.Avalonia/Themes/Tables.axaml) defines AlderTableRowHover in both Light and Dark and tests AlderMotion.Reduced for scrolling transitions. Included dictionaries are available in the offline archive.

## Choose the scope of customization

| Need | Start with | Verify |
| --- | --- | --- |
| Standard Alder page | Use control defaults, documented `Variant` and `Size` values, and `DynamicResource` for backgrounds and text on custom layout elements. | Light and Dark, keyboard focus, selected, disabled, and invalid states where applicable. |
| Emphasis changes for one control | Set its public properties. For buttons, use `Primary` for the leading action, `Secondary` or `Ghost` for supporting actions, and `Danger` or `DangerSoft` for destructive actions. | Choose variants from that control's enum. Other control families have their own variant sets. |
| Repeated page-specific changes | Use a class or a resource override on the nearest common view or window. Override the keys the current component template actually reads. | Check that neighboring views keep their own appearance and that the themed popup or overlay resolves the intended resources. |
| Application-wide branding | Override related keys in the application's Light and Dark dictionaries. Include the appropriate foreground, hover, soft fill, or focus resources used by the targeted controls. | Verify every affected state and the actual foreground/background contrast. One semantic key can be shared by multiple control families. |
| Custom control structure | Inspect the version's resource dictionary and use a `ControlTheme` only if the task requires replacing control chrome or changing template structure. | Preserve required template parts, focus, accessibility, commands, and two-way bindings. |

Use `AlderInk` and `AlderMuted` for text; `AlderSurface`, `AlderSurfaceSecondary`, and `AlderNeutral` for layers; `AlderBorder` and `AlderSeparator` for boundaries. The Primary Button uses the shared `AlderAccent` fill, `AlderAccentHover` interaction fill, and `AlderOnAccent` foreground. Secondary fields use `AlderSecondaryFieldFill` and `AlderSecondaryFieldHover`. Links use `AlderInk`. The default Tabs indicator uses `AlderTabIndicator`. Dialog status icons use the success and warning soft colors for the active theme. A control may read its own focus, selected, pressed, or shadow resources. Trace the type theme and its state selectors before overriding a token. Use `StaticResource` for fixed geometry or a named template and `DynamicResource` for theme-dependent brushes and shadows. [Shared resources](../../src/Alder.Avalonia/Themes/AlderTheme.axaml) · [Button theme](../../src/Alder.Avalonia/Themes/Buttons.axaml) · [Design rules](../../DESIGN.md)

## Apply Light, Dark, or system mode

An application or window can set `RequestedThemeVariant` to `ThemeVariant.Light`, `ThemeVariant.Dark`, or `ThemeVariant.Default`. Default follows the inherited or system choice when there is no explicit ancestor override. A `ThemeVariantScope` can preview a theme locally. For a saved preference, persist a stable key such as `system`, map it to the theme variant, and bind the window once. If the ViewModel controls the theme, set `AlderUserMenu.AutoApplyTheme="False"` when using the menu's theme switcher and bind `ThemeMode`; this gives the saved preference a single owner. [Settings ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/SettingsViewModel.cs) · [Window binding](../../samples/Alder.Avalonia.Scenarios/Views/WorkspaceWindow.axaml) · [AppLayout preview with theme scope](../../samples/Alder.Avalonia.Gallery/Views/AppLayoutBindingExample.axaml)

## Scope an accent override to one view

The example changes the primary action palette in this view. Other component states may use separate keys. It assumes the app has already loaded `AlderTheme`.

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

For a popup or an overlay, trace the host that owns it and check the rendered keys and focus in that host. Leave room for shadows and focus rings. Put rounded clipping on the interior layer that needs it and verify the visible edges in Light and Dark at the intended width and DPI. [Menu and overlay guidance](navigation-and-actions.md#dialog-drawer-sheet-and-menus) · [MVVM bindings](mvvm-integration.md)
