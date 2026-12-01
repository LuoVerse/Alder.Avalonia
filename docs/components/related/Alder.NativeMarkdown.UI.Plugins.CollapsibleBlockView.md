# Alder.NativeMarkdown.UI.Plugins.CollapsibleBlockView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Plugins`

可折叠块：<details>（标题取 <summary>）与 <think>（标题取 title 属性，默认 "Thinking"）。 展开状态保存在 BlockStateStore（视图回收后保留）；默认折叠，可用 open 属性默认展开。

**Base type / 基类** [`Alder.NativeMarkdown.UI.Rendering.BlockView`](Alder.NativeMarkdown.UI.Rendering.BlockView.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.MarkdownBlock? Block`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`Alder.NativeMarkdown.UI.Rendering.RenderContext? CurrentContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) 当前使用的渲染上下文。
- `bool IsOpen`
- `int TopKey` 所属顶层块的 key。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Rendering.TextSegmentView? LastSegment()`](Alder.NativeMarkdown.UI.Rendering.TextSegmentView.md)
- [`IEnumerable<Alder.NativeMarkdown.UI.Selection.ISelectableSegment> Segments()`](Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md)
- `void Render(DrawingContext context)`
- `void Toggle()`
