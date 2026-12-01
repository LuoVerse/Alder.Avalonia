# Alder.NativeMarkdown.UI.Selection.SourceTarget

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Selection`

源码偏移解析出的渲染位置：Point 可直接交给 ScrollToPoint； Range 是命中块（容器内取最深的块）的源码区间。

## Properties / 属性

- [`Alder.NativeMarkdown.UI.Selection.TextPoint Point`](Alder.NativeMarkdown.UI.Selection.TextPoint.md)
- [`Alder.NativeMarkdown.UI.Selection.SourcePrecision Precision`](Alder.NativeMarkdown.UI.Selection.SourcePrecision.md)
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)

## Methods and constructors / 方法与构造器

- [`bool Equals(Alder.NativeMarkdown.UI.Selection.SourceTarget other)`](Alder.NativeMarkdown.UI.Selection.SourceTarget.md)
- `new SourceTarget(Alder.NativeMarkdown.UI.Selection.TextPoint Point, Alder.NativeMarkdown.Core.Model.SourceRange Range, Alder.NativeMarkdown.UI.Selection.SourcePrecision Precision)` · [`TextPoint`](Alder.NativeMarkdown.UI.Selection.TextPoint.md) · [`SourceRange`](Alder.NativeMarkdown.Core.Model.SourceRange.md) · [`SourcePrecision`](Alder.NativeMarkdown.UI.Selection.SourcePrecision.md)
- `void Deconstruct(out Alder.NativeMarkdown.UI.Selection.TextPoint Point, out Alder.NativeMarkdown.Core.Model.SourceRange Range, out Alder.NativeMarkdown.UI.Selection.SourcePrecision Precision)` · [`TextPoint`](Alder.NativeMarkdown.UI.Selection.TextPoint.md) · [`SourceRange`](Alder.NativeMarkdown.Core.Model.SourceRange.md) · [`SourcePrecision`](Alder.NativeMarkdown.UI.Selection.SourcePrecision.md)
