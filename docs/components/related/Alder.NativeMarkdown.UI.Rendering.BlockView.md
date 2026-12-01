# Alder.NativeMarkdown.UI.Rendering.BlockView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

块视图基类。视图按块模型更新自身；同类型的新模型复用同一个视图（流式中尾部块每帧更新）。 文本片段编号在构建时按阅读顺序分配，必须与 BlockText 的遍历顺序一致。

**Base type / 基类** `Control`

**Derived or implementing types / 派生或实现类型** [`Alder.NativeMarkdown.UI.Plugins.CollapsibleBlockView`](Alder.NativeMarkdown.UI.Plugins.CollapsibleBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.CodeBlockView`](Alder.NativeMarkdown.UI.Rendering.CodeBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.DefinitionListBlockView`](Alder.NativeMarkdown.UI.Rendering.DefinitionListBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.DiagramBlockView`](Alder.NativeMarkdown.UI.Rendering.DiagramBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.DiffBlockView`](Alder.NativeMarkdown.UI.Rendering.DiffBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.FootnotesBlockView`](Alder.NativeMarkdown.UI.Rendering.FootnotesBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.ListBlockView`](Alder.NativeMarkdown.UI.Rendering.ListBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.MathBlockView`](Alder.NativeMarkdown.UI.Rendering.MathBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.StackBlockView`](Alder.NativeMarkdown.UI.Rendering.StackBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.TableBlockView`](Alder.NativeMarkdown.UI.Rendering.TableBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.TextBlockView`](Alder.NativeMarkdown.UI.Rendering.TextBlockView.md) · [`Alder.NativeMarkdown.UI.Rendering.ThematicBreakBlockView`](Alder.NativeMarkdown.UI.Rendering.ThematicBreakBlockView.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.MarkdownBlock? Block`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`Alder.NativeMarkdown.UI.Rendering.RenderContext? CurrentContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) 当前使用的渲染上下文。
- `int TopKey` 所属顶层块的 key。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Rendering.TextSegmentView? LastSegment()`](Alder.NativeMarkdown.UI.Rendering.TextSegmentView.md) 深度优先的最后一个文本片段（用于流式渐显和光标）。
- [`IEnumerable<Alder.NativeMarkdown.UI.Selection.ISelectableSegment> Segments()`](Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md) 按阅读顺序列出所有文本片段视图（用于选区命中）。
