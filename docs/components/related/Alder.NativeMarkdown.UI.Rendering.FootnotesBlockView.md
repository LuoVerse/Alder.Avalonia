# Alder.NativeMarkdown.UI.Rendering.FootnotesBlockView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

文末脚注：分隔线 + 编号列表。

**Base type / 基类** [`Alder.NativeMarkdown.UI.Rendering.BlockView`](Alder.NativeMarkdown.UI.Rendering.BlockView.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.MarkdownBlock? Block`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`Alder.NativeMarkdown.UI.Rendering.RenderContext? CurrentContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) 当前使用的渲染上下文。
- `int TopKey` 所属顶层块的 key。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Rendering.TextSegmentView? LastSegment()`](Alder.NativeMarkdown.UI.Rendering.TextSegmentView.md)
- [`IEnumerable<Alder.NativeMarkdown.UI.Selection.ISelectableSegment> Segments()`](Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md)
- `void Render(DrawingContext context)`
