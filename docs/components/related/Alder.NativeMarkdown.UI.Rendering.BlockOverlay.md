# Alder.NativeMarkdown.UI.Rendering.BlockOverlay

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

全屏查看一个块（表格等）：显示在窗口覆盖层上，按内容自然宽度排版（不超过窗口），滚轮纵向滚动、Shift+滚轮横向滚动， Esc 或点击背景关闭。副本使用独立的选区，不影响文档中的选区。不依赖宿主主题模板。

**Base type / 基类** `Control`

## Properties / 属性

- [`Alder.NativeMarkdown.UI.Rendering.BlockView View`](Alder.NativeMarkdown.UI.Rendering.BlockView.md)

## Methods and constructors / 方法与构造器

- `static Alder.NativeMarkdown.UI.Rendering.BlockOverlay? Show(Visual anchor, Alder.NativeMarkdown.UI.Rendering.RenderContext context, Alder.NativeMarkdown.Core.Model.MarkdownBlock block, Func<Alder.NativeMarkdown.UI.Rendering.BlockView> create)` · [`BlockOverlay`](Alder.NativeMarkdown.UI.Rendering.BlockOverlay.md) · [`RenderContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) · [`MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md) · [`BlockView`](Alder.NativeMarkdown.UI.Rendering.BlockView.md)
- `void Close()`
- `void Render(DrawingContext context)`
