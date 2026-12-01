# Alder.NativeMarkdown.Core.Model.HtmlBlock

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

原始 HTML 块。渲染层只解释白名单标签，其余按纯文本显示。

**Base type / 基类** [`Alder.NativeMarkdown.Core.Model.MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)

## Properties / 属性

- `string Html`
- `int Key` 块在源码中的起始偏移，同时作为差异比对和界面状态的 key。
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.HtmlBlock <Clone>$()`](Alder.NativeMarkdown.Core.Model.HtmlBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.HtmlBlock? other)`](Alder.NativeMarkdown.Core.Model.HtmlBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MarkdownBlock? other)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `new HtmlBlock(string Html)`
- `void Deconstruct(out string Html)`
