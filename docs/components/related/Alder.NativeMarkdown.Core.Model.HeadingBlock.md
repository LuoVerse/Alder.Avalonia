# Alder.NativeMarkdown.Core.Model.HeadingBlock

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

**Base type / 基类** [`Alder.NativeMarkdown.Core.Model.MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.InlineContent Content`](Alder.NativeMarkdown.Core.Model.InlineContent.md)
- `string? Id`
- `int Key` 块在源码中的起始偏移，同时作为差异比对和界面状态的 key。
- `int Level`
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.HeadingBlock <Clone>$()`](Alder.NativeMarkdown.Core.Model.HeadingBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.HeadingBlock? other)`](Alder.NativeMarkdown.Core.Model.HeadingBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MarkdownBlock? other)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`new HeadingBlock(int Level, Alder.NativeMarkdown.Core.Model.InlineContent Content, string? Id)`](Alder.NativeMarkdown.Core.Model.InlineContent.md)
- [`void Deconstruct(out int Level, out Alder.NativeMarkdown.Core.Model.InlineContent Content, out string? Id)`](Alder.NativeMarkdown.Core.Model.InlineContent.md)
