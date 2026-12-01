# Alder.NativeMarkdown.UI.Rendering.DiffBlockView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

```diff / ```patch 代码块：解析 unified diff，按文件显示标题与增删统计、区段头、行号、增删背景与行内改动， 支持统一 / 并排两种视图（头部切换，保存在块状态中；宽度不足时并排视图退回统一视图），按文件扩展名语法着色。 整块是一个选区片段，文本为原始 diff；每个显示单元格映射回原始行，复制得到的就是 diff 源码。

**Base type / 基类** [`Alder.NativeMarkdown.UI.Rendering.BlockView`](Alder.NativeMarkdown.UI.Rendering.BlockView.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.MarkdownBlock? Block`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `string Code`
- [`Alder.NativeMarkdown.UI.Rendering.RenderContext? CurrentContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) 当前使用的渲染上下文。
- [`Alder.NativeMarkdown.Core.Diff.DiffDocument Document`](Alder.NativeMarkdown.Core.Diff.DiffDocument.md)
- [`Alder.NativeMarkdown.UI.Rendering.DiffViewMode EffectiveMode`](Alder.NativeMarkdown.UI.Rendering.DiffViewMode.md) 实际使用的显示方式。
- [`Alder.NativeMarkdown.UI.Rendering.DiffViewMode Mode`](Alder.NativeMarkdown.UI.Rendering.DiffViewMode.md) 当前选择的显示方式（宽度不足时实际以统一视图显示，见 EffectiveMode）。
- `int TopKey` 所属顶层块的 key。

## Methods and constructors / 方法与构造器

- [`IEnumerable<Alder.NativeMarkdown.UI.Selection.ISelectableSegment> Segments()`](Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md)
- `void Render(DrawingContext context)`
