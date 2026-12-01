# Alder.NativeMarkdown.UI.Selection.ISelectableSegment

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Selection`

可参与选区的文本片段视图（段落文本、代码文本、公式源码等）。

**Derived or implementing types / 派生或实现类型** [`Alder.NativeMarkdown.UI.Rendering.CodeTextView`](Alder.NativeMarkdown.UI.Rendering.CodeTextView.md) · [`Alder.NativeMarkdown.UI.Rendering.DiffBodyView`](Alder.NativeMarkdown.UI.Rendering.DiffBodyView.md) · [`Alder.NativeMarkdown.UI.Rendering.MathBlockView`](Alder.NativeMarkdown.UI.Rendering.MathBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.TextSegmentView`](Alder.NativeMarkdown.UI.Rendering.TextSegmentView.md)

## Properties / 属性

- [`Alder.NativeMarkdown.UI.Selection.SegmentKey Key`](Alder.NativeMarkdown.UI.Selection.SegmentKey.md)
- `string Text` 片段文本（复制时 U+FFFC 占位对象会被替换为其源码或替代文字）。
- `Control View` 片段对应的控件，用于坐标换算。

## Methods and constructors / 方法与构造器

- `Rect GetCharacterBounds(int offset)` 字符偏移 → 本地矩形。
- `int HitTest(Point point)` 本地坐标 → 字符偏移。
