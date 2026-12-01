# Alder.NativeMarkdown.UI.Selection.SelectionModel

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Selection`

跨块、跨消息的选区。只记录两个 TextPoint，与哪些视图已实例化无关， 因此被虚拟化移出屏幕的块仍然在选区内，复制时从块模型取文本。

## Properties / 属性

- [`Alder.NativeMarkdown.UI.Selection.TextPoint? Active`](Alder.NativeMarkdown.UI.Selection.TextPoint.md)
- [`Alder.NativeMarkdown.UI.Selection.TextPoint? Anchor`](Alder.NativeMarkdown.UI.Selection.TextPoint.md)
- `bool IsEmpty`
- [`ValueTuple<Alder.NativeMarkdown.UI.Selection.TextPoint, Alder.NativeMarkdown.UI.Selection.TextPoint>? Range`](Alder.NativeMarkdown.UI.Selection.TextPoint.md)

## Events / 事件

- `Changed (Action)` 选区变化（视图据此重绘选区高亮）。

## Methods and constructors / 方法与构造器

- [`IEnumerable<ValueTuple<int, int, bool>> GetHighlights(Alder.NativeMarkdown.UI.Selection.SegmentKey key, int length)`](Alder.NativeMarkdown.UI.Selection.SegmentKey.md) 某个片段内的查找高亮区间；Current 表示当前结果。
- [`ValueTuple<int, int>? GetSegmentRange(Alder.NativeMarkdown.UI.Selection.SegmentKey key, int length)`](Alder.NativeMarkdown.UI.Selection.SegmentKey.md) 某个片段内被选中的字符区间（左闭右开），未选中返回 null。
- `void Clear()`
- `void ClearHighlights()`
- [`void Extend(Alder.NativeMarkdown.UI.Selection.TextPoint active)`](Alder.NativeMarkdown.UI.Selection.TextPoint.md)
- [`void Set(Alder.NativeMarkdown.UI.Selection.TextPoint anchor, Alder.NativeMarkdown.UI.Selection.TextPoint active)`](Alder.NativeMarkdown.UI.Selection.TextPoint.md)
- [`void SetHighlights(IReadOnlyList<ValueTuple<Alder.NativeMarkdown.UI.Selection.TextPoint, Alder.NativeMarkdown.UI.Selection.TextPoint>> matches, int current)`](Alder.NativeMarkdown.UI.Selection.TextPoint.md) 设置查找结果高亮（每个结果位于单个片段内）与当前结果序号。
