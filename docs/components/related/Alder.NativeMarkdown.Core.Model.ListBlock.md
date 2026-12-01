# Alder.NativeMarkdown.Core.Model.ListBlock

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

**Base type / 基类** [`Alder.NativeMarkdown.Core.Model.MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)

## Properties / 属性

- `Char Bullet`
- `bool IsLoose`
- `bool IsOrdered`
- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.ListItemBlock> Items`](Alder.NativeMarkdown.Core.Model.ListItemBlock.md)
- `int Key` 块在源码中的起始偏移，同时作为差异比对和界面状态的 key。
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)
- `int StartNumber`

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.ListBlock <Clone>$()`](Alder.NativeMarkdown.Core.Model.ListBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.ListBlock? other)`](Alder.NativeMarkdown.Core.Model.ListBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MarkdownBlock? other)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`new ListBlock(bool IsOrdered, int StartNumber, Char Bullet, bool IsLoose, ImmutableArray<Alder.NativeMarkdown.Core.Model.ListItemBlock> Items)`](Alder.NativeMarkdown.Core.Model.ListItemBlock.md)
- [`void Deconstruct(out bool IsOrdered, out int StartNumber, out Char Bullet, out bool IsLoose, out ImmutableArray<Alder.NativeMarkdown.Core.Model.ListItemBlock> Items)`](Alder.NativeMarkdown.Core.Model.ListItemBlock.md)
