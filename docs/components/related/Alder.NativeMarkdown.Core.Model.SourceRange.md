# Alder.NativeMarkdown.Core.Model.SourceRange

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

源码区间（相对整篇 Markdown 源码的字符偏移，左闭右开）。

## Properties / 属性

- `int End`
- `int Length`
- `int Start`

## Methods and constructors / 方法与构造器

- [`bool Equals(Alder.NativeMarkdown.Core.Model.SourceRange other)`](Alder.NativeMarkdown.Core.Model.SourceRange.md)
- `new SourceRange(int Start, int Length)`
- `void Deconstruct(out int Start, out int Length)`
