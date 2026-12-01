# Alder.NativeMarkdown.UI.Plugins.BlockComponentOptions

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Plugins`

AddBlockComponent 的选项。

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Parsing.ComponentContent Content`](Alder.NativeMarkdown.Core.Parsing.ComponentContent.md) 组件内部内容的处理方式。Raw：内容是数据（JSON、图表描述等），原样放进 Raw，不按 Markdown 解析，remend 也不会在其中补全或转义。只在 RegisterTag 为 true 时生效。
- `bool RegisterTag` 同时把 name 登记为白名单块级标签（默认 true）；false 时标签须已由别处登记。
- [`Alder.NativeMarkdown.UI.Plugins.ComponentTextCollector? Text`](Alder.NativeMarkdown.UI.Plugins.ComponentTextCollector.md) 复制 / 选区 / 搜索文本；null 时按默认规则收集子块。片段个数与顺序必须与视图消耗的片段号一致。
- `bool WhileStreaming` 结束标签出现之前（IsOpen）是否就用这个视图。false 时流式中先按默认容器显示 （Markdown 内容照常显示子块，原样内容不显示），闭合后再换成插件视图，语义与 AddFenceView 的 whileStreaming 相同。 默认 true：视图在流式中每帧收到新模型，自己负责增量显示。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Plugins.BlockComponentOptions <Clone>$()`](Alder.NativeMarkdown.UI.Plugins.BlockComponentOptions.md)
- [`bool Equals(Alder.NativeMarkdown.UI.Plugins.BlockComponentOptions? other)`](Alder.NativeMarkdown.UI.Plugins.BlockComponentOptions.md)
