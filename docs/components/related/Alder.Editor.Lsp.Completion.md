# Alder.Editor.Lsp.Completion

**Namespace / 命名空间** `Alder.Editor.Lsp`

A completion candidate and its optional insertion and documentation details.

## Properties / 属性

- `string? Detail`
- [`Alder.Editor.Lsp.Documentation? Documentation`](Alder.Editor.Lsp.Documentation.md)
- `string? InsertText`
- `string Label`
- [`Alder.Editor.Lsp.CompletionEdit? TextEdit`](Alder.Editor.Lsp.CompletionEdit.md)

## Methods and constructors / 方法与构造器

- [`Alder.Editor.Lsp.Completion <Clone>$()`](Alder.Editor.Lsp.Completion.md)
- [`bool Equals(Alder.Editor.Lsp.Completion? other)`](Alder.Editor.Lsp.Completion.md)
- `new Completion(string Label, string? InsertText, string? Detail, Alder.Editor.Lsp.Documentation? Documentation, Alder.Editor.Lsp.CompletionEdit? TextEdit)` · [`Documentation`](Alder.Editor.Lsp.Documentation.md) · [`CompletionEdit`](Alder.Editor.Lsp.CompletionEdit.md)
- `void Deconstruct(out string Label, out string? InsertText, out string? Detail, out Alder.Editor.Lsp.Documentation? Documentation, out Alder.Editor.Lsp.CompletionEdit? TextEdit)` · [`Documentation`](Alder.Editor.Lsp.Documentation.md) · [`CompletionEdit`](Alder.Editor.Lsp.CompletionEdit.md)
