# Alder.NativeMarkdown.UI.Rendering.TableBlockView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

表格：自定义布局（不使用 Grid，流式追加行时不会触发 Grid 的测量问题）。 列宽取各列自然宽度，超出可用宽度时按比例收缩并换行，仍放不下时允许横向滚动。 悬停时在表格边框上方（网格外）显示「复制为 Markdown」，需要时还有全屏。按钮不进单元格，避免被表头文字盖住。

**Base type / 基类** [`Alder.NativeMarkdown.UI.Rendering.BlockView`](Alder.NativeMarkdown.UI.Rendering.BlockView.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.MarkdownBlock? Block`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`Alder.NativeMarkdown.UI.Rendering.RenderContext? CurrentContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) 当前使用的渲染上下文。
- `int TopKey` 所属顶层块的 key。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Rendering.BlockOverlay? OpenFullscreen()`](Alder.NativeMarkdown.UI.Rendering.BlockOverlay.md) 在覆盖层中全屏查看表格（按自然列宽排版，可滚动）。
- [`Alder.NativeMarkdown.UI.Rendering.TextSegmentView? LastSegment()`](Alder.NativeMarkdown.UI.Rendering.TextSegmentView.md)
- [`IEnumerable<Alder.NativeMarkdown.UI.Selection.ISelectableSegment> Segments()`](Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md)
- [`static string ToMarkdown(Alder.NativeMarkdown.Core.Model.TableBlock table)`](Alder.NativeMarkdown.Core.Model.TableBlock.md) 以 GitHub 表格语法输出。
- `void Render(DrawingContext context)`
