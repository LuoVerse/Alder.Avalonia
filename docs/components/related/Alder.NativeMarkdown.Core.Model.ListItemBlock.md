# Alder.NativeMarkdown.Core.Model.ListItemBlock

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

列表项。Task 为 null 表示不是任务项。

**Base type / 基类** [`Alder.NativeMarkdown.Core.Model.MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)

## Properties / 属性

- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `int Key` 块在源码中的起始偏移，同时作为差异比对和界面状态的 key。
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)
- `bool? Task`
- [`Alder.NativeMarkdown.Core.Model.SourceRange TaskMarker`](Alder.NativeMarkdown.Core.Model.SourceRange.md) 任务标记 [ ] / [x] 在整篇源码中的区间（共 3 个字符，偏移单位与 Range 相同）； 不是任务项时长度为 0。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.ListItemBlock <Clone>$()`](Alder.NativeMarkdown.Core.Model.ListItemBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.ListItemBlock? other)`](Alder.NativeMarkdown.Core.Model.ListItemBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MarkdownBlock? other)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`new ListItemBlock(bool? Task, ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`void Deconstruct(out bool? Task, out ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
