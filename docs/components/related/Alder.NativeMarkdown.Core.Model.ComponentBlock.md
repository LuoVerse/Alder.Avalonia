# Alder.NativeMarkdown.Core.Model.ComponentBlock

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

块级 HTML 组件（白名单标签，如 <details>、<think> 或插件注册的标签）。 内部内容按 Markdown 解析时在 Children；组件声明为 ComponentContent.Raw 时原样放在 Raw， Children 为空。插件也可以自己构造它，作为自定义块的载体。

**Base type / 基类** [`Alder.NativeMarkdown.Core.Model.MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.ComponentAttributes Attributes`](Alder.NativeMarkdown.Core.Model.ComponentAttributes.md)
- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `bool IsOpen` 流式中尚未出现结束标签（与 IsOpen 同义）。没有结束标签就随外层块结束的组件也是 true。
- `int Key` 块在源码中的起始偏移，同时作为差异比对和界面状态的 key。
- `string Name`
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)
- `string? Raw` 原样保留的内部文本（行之间用 \n）；内容按 Markdown 解析的组件为 null。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.ComponentBlock <Clone>$()`](Alder.NativeMarkdown.Core.Model.ComponentBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.ComponentBlock? other)`](Alder.NativeMarkdown.Core.Model.ComponentBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MarkdownBlock? other)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `new ComponentBlock(string Name, Alder.NativeMarkdown.Core.Model.ComponentAttributes Attributes, ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children)` · [`ComponentAttributes`](Alder.NativeMarkdown.Core.Model.ComponentAttributes.md) · [`MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `void Deconstruct(out string Name, out Alder.NativeMarkdown.Core.Model.ComponentAttributes Attributes, out ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children)` · [`ComponentAttributes`](Alder.NativeMarkdown.Core.Model.ComponentAttributes.md) · [`MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
