# Alder.Editor.Lsp.Diagnostic

**Namespace / 命名空间** `Alder.Editor.Lsp`

A diagnostic associated with a range of the current document.

## Properties / 属性

- [`Alder.Editor.Lsp.DiagnosticCode? Code`](Alder.Editor.Lsp.DiagnosticCode.md)
- `string Message`
- [`Alder.Editor.Lsp.TextRange Range`](Alder.Editor.Lsp.TextRange.md)
- `int? Severity`

## Methods and constructors / 方法与构造器

- [`Alder.Editor.Lsp.Diagnostic <Clone>$()`](Alder.Editor.Lsp.Diagnostic.md)
- [`bool Equals(Alder.Editor.Lsp.Diagnostic? other)`](Alder.Editor.Lsp.Diagnostic.md)
- `new Diagnostic(Alder.Editor.Lsp.TextRange Range, string Message, Alder.Editor.Lsp.DiagnosticCode? Code, int? Severity)` · [`TextRange`](Alder.Editor.Lsp.TextRange.md) · [`DiagnosticCode`](Alder.Editor.Lsp.DiagnosticCode.md)
- `void Deconstruct(out Alder.Editor.Lsp.TextRange Range, out string Message, out Alder.Editor.Lsp.DiagnosticCode? Code, out int? Severity)` · [`TextRange`](Alder.Editor.Lsp.TextRange.md) · [`DiagnosticCode`](Alder.Editor.Lsp.DiagnosticCode.md)
