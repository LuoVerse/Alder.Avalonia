# Alder.NativeMarkdown.Core.Model.MathBlock

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

块级公式（$$…$$ 或 \[…\]）。

**Base type / 基类** [`Alder.NativeMarkdown.Core.Model.MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)

## Properties / 属性

- `bool IsOpen`
- `int Key` 块在源码中的起始偏移，同时作为差异比对和界面状态的 key。
- `string Latex`
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.MathBlock <Clone>$()`](Alder.NativeMarkdown.Core.Model.MathBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MarkdownBlock? other)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MathBlock? other)`](Alder.NativeMarkdown.Core.Model.MathBlock.md)
- `new MathBlock(string Latex, bool IsOpen)`
- `void Deconstruct(out string Latex, out bool IsOpen)`
