# Alder.Editor.Lsp.InlayHint

**Namespace / 命名空间** `Alder.Editor.Lsp`

An inline annotation supplied by the language server.

## Properties / 属性

- `int? Kind`
- [`Alder.Editor.Lsp.InlayLabel Label`](Alder.Editor.Lsp.InlayLabel.md)
- [`Alder.Editor.Lsp.TextPosition Position`](Alder.Editor.Lsp.TextPosition.md)
- [`Alder.Editor.Lsp.Documentation? Tooltip`](Alder.Editor.Lsp.Documentation.md)

## Methods and constructors / 方法与构造器

- [`Alder.Editor.Lsp.InlayHint <Clone>$()`](Alder.Editor.Lsp.InlayHint.md)
- [`bool Equals(Alder.Editor.Lsp.InlayHint? other)`](Alder.Editor.Lsp.InlayHint.md)
- `new InlayHint(Alder.Editor.Lsp.TextPosition Position, Alder.Editor.Lsp.InlayLabel Label, int? Kind, Alder.Editor.Lsp.Documentation? Tooltip)` · [`TextPosition`](Alder.Editor.Lsp.TextPosition.md) · [`InlayLabel`](Alder.Editor.Lsp.InlayLabel.md) · [`Documentation`](Alder.Editor.Lsp.Documentation.md)
- `void Deconstruct(out Alder.Editor.Lsp.TextPosition Position, out Alder.Editor.Lsp.InlayLabel Label, out int? Kind, out Alder.Editor.Lsp.Documentation? Tooltip)` · [`TextPosition`](Alder.Editor.Lsp.TextPosition.md) · [`InlayLabel`](Alder.Editor.Lsp.InlayLabel.md) · [`Documentation`](Alder.Editor.Lsp.Documentation.md)
