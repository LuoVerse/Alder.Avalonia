# Alder.NativeMarkdown.UI.Rendering.StackBlockView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

纵向排列子块的容器视图（引用、提示块、列表项、脚注等）。子视图按位置复用：类型相同则更新，否则替换。

**Base type / 基类** [`Alder.NativeMarkdown.UI.Rendering.BlockView`](Alder.NativeMarkdown.UI.Rendering.BlockView.md)

**Derived or implementing types / 派生或实现类型** [`Alder.NativeMarkdown.UI.Plugins.ComponentContainerView`](Alder.NativeMarkdown.UI.Plugins.ComponentContainerView.md) · [`Alder.NativeMarkdown.UI.Rendering.AlertBlockView`](Alder.NativeMarkdown.UI.Rendering.AlertBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.ContainerBlockView`](Alder.NativeMarkdown.UI.Rendering.ContainerBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.DefinitionBodyView`](Alder.NativeMarkdown.UI.Rendering.DefinitionBodyView.md) · [`Alder.NativeMarkdown.UI.Rendering.HtmlBoxBlockView`](Alder.NativeMarkdown.UI.Rendering.HtmlBoxBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.ListItemBlockView`](Alder.NativeMarkdown.UI.Rendering.ListItemBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.QuoteBlockView`](Alder.NativeMarkdown.UI.Rendering.QuoteBlockView.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.MarkdownBlock? Block`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`Alder.NativeMarkdown.UI.Rendering.RenderContext? CurrentContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) 当前使用的渲染上下文。
- `int TopKey` 所属顶层块的 key。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Rendering.TextSegmentView? LastSegment()`](Alder.NativeMarkdown.UI.Rendering.TextSegmentView.md)
- [`IEnumerable<Alder.NativeMarkdown.UI.Selection.ISelectableSegment> Segments()`](Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md)
