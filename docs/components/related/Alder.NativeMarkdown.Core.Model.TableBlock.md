# Alder.NativeMarkdown.Core.Model.TableBlock

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

**Base type / 基类** [`Alder.NativeMarkdown.Core.Model.MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)

## Properties / 属性

- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.TableAlignment> Columns`](Alder.NativeMarkdown.Core.Model.TableAlignment.md)
- `int Key` 块在源码中的起始偏移，同时作为差异比对和界面状态的 key。
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)
- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.TableRow> Rows`](Alder.NativeMarkdown.Core.Model.TableRow.md)

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.TableBlock <Clone>$()`](Alder.NativeMarkdown.Core.Model.TableBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MarkdownBlock? other)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.TableBlock? other)`](Alder.NativeMarkdown.Core.Model.TableBlock.md)
- `new TableBlock(ImmutableArray<Alder.NativeMarkdown.Core.Model.TableAlignment> Columns, ImmutableArray<Alder.NativeMarkdown.Core.Model.TableRow> Rows)` · [`TableAlignment`](Alder.NativeMarkdown.Core.Model.TableAlignment.md) · [`TableRow`](Alder.NativeMarkdown.Core.Model.TableRow.md)
- `void Deconstruct(out ImmutableArray<Alder.NativeMarkdown.Core.Model.TableAlignment> Columns, out ImmutableArray<Alder.NativeMarkdown.Core.Model.TableRow> Rows)` · [`TableAlignment`](Alder.NativeMarkdown.Core.Model.TableAlignment.md) · [`TableRow`](Alder.NativeMarkdown.Core.Model.TableRow.md)
