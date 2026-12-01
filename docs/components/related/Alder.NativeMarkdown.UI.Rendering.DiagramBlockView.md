# Alder.NativeMarkdown.UI.Rendering.DiagramBlockView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

图表代码块（如 Mermaid）：代码块闭合后在后台渲染；渲染完成前和失败时显示源码。 头部可在"图表 / 源码"之间切换。渲染结果按 (语言, 代码, 明暗, 实际用到的颜色与字体) 缓存，视图回收后再出现不会重复渲染。

**Base type / 基类** [`Alder.NativeMarkdown.UI.Rendering.BlockView`](Alder.NativeMarkdown.UI.Rendering.BlockView.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.MarkdownBlock? Block`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`Alder.NativeMarkdown.UI.Rendering.RenderContext? CurrentContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) 当前使用的渲染上下文。
- `bool IsShowingDiagram` 当前显示的是渲染好的图表（而不是源码）。
- `int TopKey` 所属顶层块的 key。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Rendering.ImageViewer? OpenFullscreen()`](Alder.NativeMarkdown.UI.Rendering.ImageViewer.md) 全屏查看图表（可缩放、平移）。
- [`IEnumerable<Alder.NativeMarkdown.UI.Selection.ISelectableSegment> Segments()`](Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md)
- `void Render(DrawingContext context)`
