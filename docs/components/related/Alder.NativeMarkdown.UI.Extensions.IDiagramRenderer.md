# Alder.NativeMarkdown.UI.Extensions.IDiagramRenderer

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Extensions`

代码块图表渲染器（如 Mermaid）。代码块闭合后才会调用；RenderAsync 可在后台线程执行。

## Methods and constructors / 方法与构造器

- `Task<Alder.NativeMarkdown.UI.Extensions.DiagramResult?> RenderAsync(string language, string code, Alder.NativeMarkdown.UI.Extensions.DiagramRenderContext context, CancellationToken cancellationToken)` · [`DiagramResult`](Alder.NativeMarkdown.UI.Extensions.DiagramResult.md) · [`DiagramRenderContext`](Alder.NativeMarkdown.UI.Extensions.DiagramRenderContext.md) 渲染图表。失败时返回 null 并给出错误信息（界面将回退为显示源码）。
- `bool CanRender(string? language)` 是否处理这个围栏语言（如 "mermaid"）。
