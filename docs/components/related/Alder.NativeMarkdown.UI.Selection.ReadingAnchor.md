# Alder.NativeMarkdown.UI.Selection.ReadingAnchor

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Selection`

阅读锚点：重新排版（宽度、字体、主题变化）后回到同一处阅读位置所需的信息。 位置以文本坐标记录（BlockKey 是块的源码起始偏移），所以内容重新折行后仍然指向同一个字； Displacement 是该位置相对可视区域顶部的像素位移。

## Properties / 属性

- `int BlockKey` 顶层块的源码起始偏移。
- `double Displacement` 锚点位置的顶边到可视区域顶边的距离，向下为正；位置在可视区域上方时为负。
- `int DocumentId` 捕获时 DocumentId 的值；不相等的视图文档不会恢复。
- `int Offset` 片段内的字符偏移（不是源码偏移）。
- `int Segment` 块内文本片段序号；块里没有文本片段时为 -1。
- `int SourceOffset` 锚点所在块在源码中的起始偏移（等于 BlockKey）。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Selection.ReadingAnchor <Clone>$()`](Alder.NativeMarkdown.UI.Selection.ReadingAnchor.md)
- [`bool Equals(Alder.NativeMarkdown.UI.Selection.ReadingAnchor? other)`](Alder.NativeMarkdown.UI.Selection.ReadingAnchor.md)
- `new ReadingAnchor(int DocumentId, int BlockKey, int Segment, int Offset, double Displacement)`
- `void Deconstruct(out int DocumentId, out int BlockKey, out int Segment, out int Offset, out double Displacement)`
