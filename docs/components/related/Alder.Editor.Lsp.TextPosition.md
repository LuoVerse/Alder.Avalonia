# Alder.Editor.Lsp.TextPosition

**Namespace / 命名空间** `Alder.Editor.Lsp`

A zero-based LSP position with a UTF-16 character offset.

## Properties / 属性

- `int Character`
- `int Line`

## Methods and constructors / 方法与构造器

- [`bool Equals(Alder.Editor.Lsp.TextPosition other)`](Alder.Editor.Lsp.TextPosition.md)
- `new TextPosition(int Line, int Character)`
- `void Deconstruct(out int Line, out int Character)`
