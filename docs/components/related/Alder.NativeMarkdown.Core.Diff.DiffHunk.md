# Alder.NativeMarkdown.Core.Diff.DiffHunk

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Diff`

## Properties / 属性

- `string Header`
- [`ImmutableArray<Alder.NativeMarkdown.Core.Diff.DiffLine> Lines`](Alder.NativeMarkdown.Core.Diff.DiffLine.md)
- `int NewStart`
- `int OldStart`
- `int RawLine`
- `string? Section`

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Diff.DiffHunk <Clone>$()`](Alder.NativeMarkdown.Core.Diff.DiffHunk.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Diff.DiffHunk? other)`](Alder.NativeMarkdown.Core.Diff.DiffHunk.md)
- [`new DiffHunk(string Header, int OldStart, int NewStart, string? Section, ImmutableArray<Alder.NativeMarkdown.Core.Diff.DiffLine> Lines, int RawLine)`](Alder.NativeMarkdown.Core.Diff.DiffLine.md)
- [`void Deconstruct(out string Header, out int OldStart, out int NewStart, out string? Section, out ImmutableArray<Alder.NativeMarkdown.Core.Diff.DiffLine> Lines, out int RawLine)`](Alder.NativeMarkdown.Core.Diff.DiffLine.md)
