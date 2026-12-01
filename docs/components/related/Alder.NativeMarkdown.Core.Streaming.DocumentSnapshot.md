# Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Streaming`

某一时刻的文档快照：已冻结的块（之后的快照中不再变化）+ 尾部块。 快照不可变，可以跨线程传递；同一 Generation 内，后一快照的前 FrozenCount 个块 与前一快照完全相同（同一对象）。

## Properties / 属性

- [`IEnumerable<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Blocks`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `int Count`
- [`Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot Empty`](Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot.md)
- `int FrozenCount`
- `int FrozenSourceEnd` 已冻结的源码边界。
- `int Generation` 重置或流结束后的整篇重解析会开启新的一代；跨代比较时不能假设冻结前缀相同。
- `bool IsComplete` 流已结束，这是最终结果。
- `int SourceLength` 生成快照时的源码长度。
- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Tail`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md) 尾部（仍可能变化的）块。
- `long Version` 对应的源码版本号（每次追加递增）。
