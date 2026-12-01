# Alder.NativeMarkdown.Core.Diff.DiffLine

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Diff`

diff 中的一行。RawLine 是它在原始 diff 文本中的行号，TextStart 是正文（去掉 +/-/空格 标记后） 在该原始行中的起始列，用于把显示位置映射回源码偏移（选区与复制）。

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Diff.DiffLineKind Kind`](Alder.NativeMarkdown.Core.Diff.DiffLineKind.md)
- `int? NewNumber`
- `int? OldNumber`
- `int RawLine`
- `string Text`
- `int TextStart`

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Diff.DiffLine <Clone>$()`](Alder.NativeMarkdown.Core.Diff.DiffLine.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Diff.DiffLine? other)`](Alder.NativeMarkdown.Core.Diff.DiffLine.md)
- [`new DiffLine(Alder.NativeMarkdown.Core.Diff.DiffLineKind Kind, int? OldNumber, int? NewNumber, string Text, int RawLine, int TextStart)`](Alder.NativeMarkdown.Core.Diff.DiffLineKind.md)
- [`void Deconstruct(out Alder.NativeMarkdown.Core.Diff.DiffLineKind Kind, out int? OldNumber, out int? NewNumber, out string Text, out int RawLine, out int TextStart)`](Alder.NativeMarkdown.Core.Diff.DiffLineKind.md)
