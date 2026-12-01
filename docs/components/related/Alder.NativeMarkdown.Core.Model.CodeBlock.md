# Alder.NativeMarkdown.Core.Model.CodeBlock

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

代码块。IsOpen 表示流式中尚未出现闭合围栏。

**Base type / 基类** [`Alder.NativeMarkdown.Core.Model.MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)

## Properties / 属性

- `string Code`
- `string? Info`
- `bool IsFenced`
- `bool IsOpen`
- `int Key` 块在源码中的起始偏移，同时作为差异比对和界面状态的 key。
- `string? Language`
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.CodeBlock <Clone>$()`](Alder.NativeMarkdown.Core.Model.CodeBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.CodeBlock? other)`](Alder.NativeMarkdown.Core.Model.CodeBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MarkdownBlock? other)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `new CodeBlock(string? Language, string? Info, string Code, bool IsFenced, bool IsOpen)`
- `void Deconstruct(out string? Language, out string? Info, out string Code, out bool IsFenced, out bool IsOpen)`
