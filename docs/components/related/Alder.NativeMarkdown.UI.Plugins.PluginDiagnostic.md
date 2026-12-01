# Alder.NativeMarkdown.UI.Plugins.PluginDiagnostic

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Plugins`

插件系统的诊断信息。

## Properties / 属性

- `string? Key` 涉及的登记项，如 block:details、fence:diff、math。
- [`Alder.NativeMarkdown.UI.Plugins.PluginDiagnosticKind Kind`](Alder.NativeMarkdown.UI.Plugins.PluginDiagnosticKind.md) 类别。
- `string Message` 可读说明。
- `string? Plugin` 登记者（插件的 Name）。
- `string? Previous` 被覆盖的登记者。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Plugins.PluginDiagnostic <Clone>$()`](Alder.NativeMarkdown.UI.Plugins.PluginDiagnostic.md)
- [`bool Equals(Alder.NativeMarkdown.UI.Plugins.PluginDiagnostic? other)`](Alder.NativeMarkdown.UI.Plugins.PluginDiagnostic.md)
- [`new PluginDiagnostic(Alder.NativeMarkdown.UI.Plugins.PluginDiagnosticKind Kind, string Message, string? Key = null, string? Plugin = null, string? Previous = null)`](Alder.NativeMarkdown.UI.Plugins.PluginDiagnosticKind.md)
- [`void Deconstruct(out Alder.NativeMarkdown.UI.Plugins.PluginDiagnosticKind Kind, out string Message, out string? Key, out string? Plugin, out string? Previous)`](Alder.NativeMarkdown.UI.Plugins.PluginDiagnosticKind.md)
