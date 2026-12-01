# Alder.NativeMarkdown.UI.Rendering.CodeTextView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

代码文本：等宽、逐行排版并缓存，支持不换行时的横向滚动。可只显示一个行窗口（长代码分段）， 偏移始终是整个代码块中的全局偏移，因此各分段共用一个选区片段。

**Base type / 基类** `Control`

**Interfaces / 接口** [`Alder.NativeMarkdown.UI.Selection.ISelectableSegment`](Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md)

## Properties / 属性

- [`Alder.NativeMarkdown.UI.Selection.SegmentKey Key`](Alder.NativeMarkdown.UI.Selection.SegmentKey.md)
- `string Text` 整个代码块的文本（选区与复制按全局偏移计算）。
- `Control View`
- `bool Wrap`

## Methods and constructors / 方法与构造器

- `Rect GetCharacterBounds(int offset)`
- `int HitTest(Point point)`
- `void Render(DrawingContext context)`
