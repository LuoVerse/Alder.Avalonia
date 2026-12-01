# Alder.Editor.Lsp.EditorLanguageSession

**Namespace / 命名空间** `Alder.Editor.Lsp`

One LSP session for the editor's plain-text projection. Use the editor thread for document requests and disposal.

## Properties / 属性

- [`IReadOnlyList<Alder.Editor.Lsp.Diagnostic> Diagnostics`](Alder.Editor.Lsp.Diagnostic.md) The most recent diagnostics accepted for the current document version.

## Methods and constructors / 方法与构造器

- `Task<Alder.Editor.Lsp.Hover?> GetHoverAsync(Alder.Editor.Lsp.TextPosition position, CancellationToken token = null)` · [`Hover`](Alder.Editor.Lsp.Hover.md) · [`TextPosition`](Alder.Editor.Lsp.TextPosition.md) Requests hover information at a document position.
- `Task<IReadOnlyList<Alder.Editor.Lsp.Completion>> GetCompletionsAsync(Alder.Editor.Lsp.TextPosition position, CancellationToken token = null)` · [`Completion`](Alder.Editor.Lsp.Completion.md) · [`TextPosition`](Alder.Editor.Lsp.TextPosition.md) Requests completion candidates at a document position.
- `Task<IReadOnlyList<Alder.Editor.Lsp.InlayHint>> GetInlayHintsAsync(Alder.Editor.Lsp.TextRange range, CancellationToken token = null)` · [`InlayHint`](Alder.Editor.Lsp.InlayHint.md) · [`TextRange`](Alder.Editor.Lsp.TextRange.md) Requests inlay hints within a document range.
- [`Task<IReadOnlyList<Alder.Editor.Lsp.Symbol>> GetDocumentSymbolsAsync(CancellationToken token = null)`](Alder.Editor.Lsp.Symbol.md) Requests the symbol outline of the current document.
- `ValueTask DisposeAsync()`
