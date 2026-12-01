# Alder.Editor.Lsp.DocumentSymbol

**Namespace / 命名空间** `Alder.Editor.Lsp`

A symbol in a document outline with its optional children.

## Properties / 属性

- [`Alder.Editor.Lsp.DocumentSymbol[]? Children`](Alder.Editor.Lsp.DocumentSymbol.md)
- `int Kind`
- `string Name`
- [`Alder.Editor.Lsp.TextRange Range`](Alder.Editor.Lsp.TextRange.md)
- [`Alder.Editor.Lsp.TextRange SelectionRange`](Alder.Editor.Lsp.TextRange.md)

## Methods and constructors / 方法与构造器

- [`Alder.Editor.Lsp.DocumentSymbol <Clone>$()`](Alder.Editor.Lsp.DocumentSymbol.md)
- [`bool Equals(Alder.Editor.Lsp.DocumentSymbol? other)`](Alder.Editor.Lsp.DocumentSymbol.md)
- `new DocumentSymbol(string Name, int Kind, Alder.Editor.Lsp.TextRange Range, Alder.Editor.Lsp.TextRange SelectionRange, Alder.Editor.Lsp.DocumentSymbol[]? Children)` · [`TextRange`](Alder.Editor.Lsp.TextRange.md) · [`DocumentSymbol`](Alder.Editor.Lsp.DocumentSymbol.md)
- `void Deconstruct(out string Name, out int Kind, out Alder.Editor.Lsp.TextRange Range, out Alder.Editor.Lsp.TextRange SelectionRange, out Alder.Editor.Lsp.DocumentSymbol[]? Children)` · [`TextRange`](Alder.Editor.Lsp.TextRange.md) · [`DocumentSymbol`](Alder.Editor.Lsp.DocumentSymbol.md)
