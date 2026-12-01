# Alder.NativeMarkdown.Core.Model.QuoteBlock

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

**Base type / 基类** [`Alder.NativeMarkdown.Core.Model.MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)

## Properties / 属性

- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `int Key` 块在源码中的起始偏移，同时作为差异比对和界面状态的 key。
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.QuoteBlock <Clone>$()`](Alder.NativeMarkdown.Core.Model.QuoteBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MarkdownBlock? other)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.QuoteBlock? other)`](Alder.NativeMarkdown.Core.Model.QuoteBlock.md)
- [`new QuoteBlock(ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`void Deconstruct(out ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
