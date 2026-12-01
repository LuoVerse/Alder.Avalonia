# Alder.NativeMarkdown.UI.Rendering.CodeBlockView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

代码块：头部（语言 / 路径、插件操作、换行切换、复制）+ 代码区。代码按行排版并缓存； 切行与增量高亮放在块共享状态 CodeBlockState 中，回收后重建或分段显示都不重复计算。 会话视图中的超长代码会拆成多段（SetChunk），只有第一段显示头部，所有分段共用一个选区片段。

**Base type / 基类** [`Alder.NativeMarkdown.UI.Rendering.BlockView`](Alder.NativeMarkdown.UI.Rendering.BlockView.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.MarkdownBlock? Block`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `ValueTuple<int, int> Chunk` 当前分段（0 起）与分段总数。
- `string Code`
- [`Alder.NativeMarkdown.UI.Rendering.RenderContext? CurrentContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) 当前使用的渲染上下文。
- `bool IsCollapsed` 是否处于折叠状态。
- `int TopKey` 所属顶层块的 key。
- `bool Wrap`

## Methods and constructors / 方法与构造器

- [`IEnumerable<Alder.NativeMarkdown.UI.Selection.ISelectableSegment> Segments()`](Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md)
- `Task DownloadAsync()` 下载：交给 Save，默认弹出保存对话框写入文件。
- `void Render(DrawingContext context)`
- `void SetChunk(int index, int count, int linesPerChunk)` 作为超长代码的第 index 段（每段 linesPerChunk 行）显示。
- `void ToggleExpanded()` 展开 / 折叠（状态保存在块状态存储中，回收后保留）。
