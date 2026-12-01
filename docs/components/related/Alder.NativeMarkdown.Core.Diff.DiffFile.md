# Alder.NativeMarkdown.Core.Diff.DiffFile

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Diff`

## Properties / 属性

- `int Additions`
- `int Deletions`
- `string? DisplayPath` 显示用路径：新路径（删除文件时取旧路径），重命名时为 "旧 → 新"。
- [`ImmutableArray<Alder.NativeMarkdown.Core.Diff.DiffHunk> Hunks`](Alder.NativeMarkdown.Core.Diff.DiffHunk.md)
- `string? NewPath`
- `string? OldPath`
- `int RawLine`

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Diff.DiffFile <Clone>$()`](Alder.NativeMarkdown.Core.Diff.DiffFile.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Diff.DiffFile? other)`](Alder.NativeMarkdown.Core.Diff.DiffFile.md)
- [`new DiffFile(string? OldPath, string? NewPath, ImmutableArray<Alder.NativeMarkdown.Core.Diff.DiffHunk> Hunks, int RawLine)`](Alder.NativeMarkdown.Core.Diff.DiffHunk.md)
- [`void Deconstruct(out string? OldPath, out string? NewPath, out ImmutableArray<Alder.NativeMarkdown.Core.Diff.DiffHunk> Hunks, out int RawLine)`](Alder.NativeMarkdown.Core.Diff.DiffHunk.md)
