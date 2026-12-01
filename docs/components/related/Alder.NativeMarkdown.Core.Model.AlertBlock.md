# Alder.NativeMarkdown.Core.Model.AlertBlock

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

GitHub 提示块（> [!NOTE] 等），Kind 为大写类型名。

**Base type / 基类** [`Alder.NativeMarkdown.Core.Model.MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)

## Properties / 属性

- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `int Key` 块在源码中的起始偏移，同时作为差异比对和界面状态的 key。
- `string Kind`
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.AlertBlock <Clone>$()`](Alder.NativeMarkdown.Core.Model.AlertBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.AlertBlock? other)`](Alder.NativeMarkdown.Core.Model.AlertBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MarkdownBlock? other)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`new AlertBlock(string Kind, ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`void Deconstruct(out string Kind, out ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
