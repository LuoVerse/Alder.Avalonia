# Alder.Editor.Lsp.SymbolInformation

**Namespace / 命名空间** `Alder.Editor.Lsp`

An entry returned by a language server that provides a flat symbol list.

## Properties / 属性

- `string? ContainerName`
- `int Kind`
- [`Alder.Editor.Lsp.Location Location`](Alder.Editor.Lsp.Location.md)
- `string Name`

## Methods and constructors / 方法与构造器

- [`Alder.Editor.Lsp.SymbolInformation <Clone>$()`](Alder.Editor.Lsp.SymbolInformation.md)
- [`bool Equals(Alder.Editor.Lsp.SymbolInformation? other)`](Alder.Editor.Lsp.SymbolInformation.md)
- [`new SymbolInformation(string Name, int Kind, Alder.Editor.Lsp.Location Location, string? ContainerName)`](Alder.Editor.Lsp.Location.md)
- [`void Deconstruct(out string Name, out int Kind, out Alder.Editor.Lsp.Location Location, out string? ContainerName)`](Alder.Editor.Lsp.Location.md)
