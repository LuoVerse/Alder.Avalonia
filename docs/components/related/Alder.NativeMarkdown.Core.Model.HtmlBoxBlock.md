# Alder.NativeMarkdown.Core.Model.HtmlBoxBlock

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

由原始 HTML 转换来的盒子（div、p、center、section 等，或一段 HTML 中的多个顶层元素）： 盒子样式（外边距、内边距、背景、边框、宽度）作用于自身，文字样式由其中所有块继承。

**Base type / 基类** [`Alder.NativeMarkdown.Core.Model.MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.HtmlBoxStyle Box`](Alder.NativeMarkdown.Core.Model.HtmlBoxStyle.md)
- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `int Key` 块在源码中的起始偏移，同时作为差异比对和界面状态的 key。
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)
- `string Tag`
- [`Alder.NativeMarkdown.Core.Model.HtmlTextStyle Text`](Alder.NativeMarkdown.Core.Model.HtmlTextStyle.md)

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.HtmlBoxBlock <Clone>$()`](Alder.NativeMarkdown.Core.Model.HtmlBoxBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.HtmlBoxBlock? other)`](Alder.NativeMarkdown.Core.Model.HtmlBoxBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MarkdownBlock? other)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `new HtmlBoxBlock(string Tag, Alder.NativeMarkdown.Core.Model.HtmlBoxStyle Box, Alder.NativeMarkdown.Core.Model.HtmlTextStyle Text, ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children)` · [`HtmlBoxStyle`](Alder.NativeMarkdown.Core.Model.HtmlBoxStyle.md) · [`HtmlTextStyle`](Alder.NativeMarkdown.Core.Model.HtmlTextStyle.md) · [`MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `void Deconstruct(out string Tag, out Alder.NativeMarkdown.Core.Model.HtmlBoxStyle Box, out Alder.NativeMarkdown.Core.Model.HtmlTextStyle Text, out ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children)` · [`HtmlBoxStyle`](Alder.NativeMarkdown.Core.Model.HtmlBoxStyle.md) · [`HtmlTextStyle`](Alder.NativeMarkdown.Core.Model.HtmlTextStyle.md) · [`MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
