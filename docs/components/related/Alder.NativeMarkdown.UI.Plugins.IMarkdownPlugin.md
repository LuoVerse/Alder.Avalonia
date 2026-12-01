# Alder.NativeMarkdown.UI.Plugins.IMarkdownPlugin

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Plugins`

Markdown 插件：在 Configure 中注册语法（白名单组件、方言开关、自定义语法规则、remend 处理器）、渲染（块组件视图、 行内组件、代码围栏视图）与交互（代码块头部操作）。插件只通过委托与工厂注册，NativeAOT 安全。

**Derived or implementing types / 派生或实现类型** [`Alder.NativeMarkdown.UI.Plugins.BuiltInComponentsPlugin`](Alder.NativeMarkdown.UI.Plugins.BuiltInComponentsPlugin.md)

## Properties / 属性

- `string Name`

## Methods and constructors / 方法与构造器

- [`void Configure(Alder.NativeMarkdown.UI.Plugins.MarkdownPluginBuilder builder)`](Alder.NativeMarkdown.UI.Plugins.MarkdownPluginBuilder.md)
