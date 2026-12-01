# Alder.NativeMarkdown.UI.Rendering.MathBlockView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

块级公式：居中绘制。流式中公式未写完、暂时无法排版时保留上一次成功的结果， 从未成功过则显示源码。过宽时等比缩小（最小 60%）。

**Base type / 基类** [`Alder.NativeMarkdown.UI.Rendering.BlockView`](Alder.NativeMarkdown.UI.Rendering.BlockView.md)

**Interfaces / 接口** [`Alder.NativeMarkdown.UI.Selection.ISelectableSegment`](Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.MarkdownBlock? Block`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`Alder.NativeMarkdown.UI.Rendering.RenderContext? CurrentContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) 当前使用的渲染上下文。
- [`Alder.NativeMarkdown.UI.Selection.SegmentKey Key`](Alder.NativeMarkdown.UI.Selection.SegmentKey.md)
- `string Text`
- `int TopKey` 所属顶层块的 key。
- `Control View`

## Methods and constructors / 方法与构造器

- [`IEnumerable<Alder.NativeMarkdown.UI.Selection.ISelectableSegment> Segments()`](Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md)
- `Rect GetCharacterBounds(int offset)`
- `int HitTest(Point point)`
- `void Render(DrawingContext context)`
