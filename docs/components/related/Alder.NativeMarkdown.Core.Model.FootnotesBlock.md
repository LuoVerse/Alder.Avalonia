# Alder.NativeMarkdown.Core.Model.FootnotesBlock

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

文末脚注组。

**Base type / 基类** [`Alder.NativeMarkdown.Core.Model.MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)

## Properties / 属性

- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.FootnoteDefinition> Footnotes`](Alder.NativeMarkdown.Core.Model.FootnoteDefinition.md)
- `int Key` 块在源码中的起始偏移，同时作为差异比对和界面状态的 key。
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.FootnotesBlock <Clone>$()`](Alder.NativeMarkdown.Core.Model.FootnotesBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.FootnotesBlock? other)`](Alder.NativeMarkdown.Core.Model.FootnotesBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MarkdownBlock? other)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`new FootnotesBlock(ImmutableArray<Alder.NativeMarkdown.Core.Model.FootnoteDefinition> Footnotes)`](Alder.NativeMarkdown.Core.Model.FootnoteDefinition.md)
- [`void Deconstruct(out ImmutableArray<Alder.NativeMarkdown.Core.Model.FootnoteDefinition> Footnotes)`](Alder.NativeMarkdown.Core.Model.FootnoteDefinition.md)
