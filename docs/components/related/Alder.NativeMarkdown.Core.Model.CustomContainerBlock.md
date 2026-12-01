# Alder.NativeMarkdown.Core.Model.CustomContainerBlock

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

::: 自定义容器，Info 为开头围栏后的信息串（如 warning）。

**Base type / 基类** [`Alder.NativeMarkdown.Core.Model.MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)

## Properties / 属性

- `string? Arguments`
- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `string? Info`
- `int Key` 块在源码中的起始偏移，同时作为差异比对和界面状态的 key。
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.CustomContainerBlock <Clone>$()`](Alder.NativeMarkdown.Core.Model.CustomContainerBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.CustomContainerBlock? other)`](Alder.NativeMarkdown.Core.Model.CustomContainerBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MarkdownBlock? other)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`new CustomContainerBlock(string? Info, string? Arguments, ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`void Deconstruct(out string? Info, out string? Arguments, out ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Children)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
