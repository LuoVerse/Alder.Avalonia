# Alder.NativeMarkdown.UI.Rendering.RenderContext

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

一个文档的渲染上下文：样式、扩展服务、选区、流式状态。同一文档的所有块视图共享一个实例； 样式或服务变化时宿主替换为新实例并通知视图刷新。

## Properties / 属性

- `int Entry` 文档在宿主中的序号（选区坐标的第一维）。
- [`Alder.NativeMarkdown.Core.Model.CssColor? HtmlBackground`](Alder.NativeMarkdown.Core.Model.CssColor.md) 外层 HTML 盒子的背景色（用于判断作者颜色是否可读），没有时为 null。
- `string? ImageBaseUri` 相对图片地址的基准。
- [`Alder.NativeMarkdown.Core.Model.HtmlTextStyle? Inherited`](Alder.NativeMarkdown.Core.Model.HtmlTextStyle.md) 外层 HTML 盒子继承下来的文字样式（颜色、字号、粗细、对齐），没有时为 null。
- [`Alder.NativeMarkdown.UI.Plugins.PluginRegistry Plugins`](Alder.NativeMarkdown.UI.Plugins.PluginRegistry.md) 插件注册表（等同于 Services.Registry）。
- [`Alder.NativeMarkdown.UI.Selection.SelectionModel Selection`](Alder.NativeMarkdown.UI.Selection.SelectionModel.md)
- [`Alder.NativeMarkdown.UI.Extensions.MarkdownServices Services`](Alder.NativeMarkdown.UI.Extensions.MarkdownServices.md)
- [`Alder.NativeMarkdown.UI.Plugins.BlockStateStore State`](Alder.NativeMarkdown.UI.Plugins.BlockStateStore.md) 文档的块级界面状态（跨视图回收与重建保留）。
- [`Alder.NativeMarkdown.UI.Rendering.StreamingState? Streaming`](Alder.NativeMarkdown.UI.Rendering.StreamingState.md) 流式状态（渐显、光标），静态文档为 null。
- [`Alder.NativeMarkdown.UI.Rendering.MarkdownStyle Style`](Alder.NativeMarkdown.UI.Rendering.MarkdownStyle.md)

## Methods and constructors / 方法与构造器

- `Alder.NativeMarkdown.UI.Rendering.RenderContext With(Alder.NativeMarkdown.UI.Rendering.MarkdownStyle? style = null, Alder.NativeMarkdown.UI.Extensions.MarkdownServices? services = null, int? entry = null)` · [`RenderContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) · [`MarkdownStyle`](Alder.NativeMarkdown.UI.Rendering.MarkdownStyle.md) · [`MarkdownServices`](Alder.NativeMarkdown.UI.Extensions.MarkdownServices.md)
- `Alder.NativeMarkdown.UI.Rendering.RenderContext WithHtml(Alder.NativeMarkdown.Core.Model.HtmlTextStyle text, Alder.NativeMarkdown.Core.Model.CssColor? background)` · [`RenderContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) · [`HtmlTextStyle`](Alder.NativeMarkdown.Core.Model.HtmlTextStyle.md) · [`CssColor`](Alder.NativeMarkdown.Core.Model.CssColor.md) 进入一个 HTML 盒子：叠加其文字样式与背景。
- `new RenderContext(Alder.NativeMarkdown.UI.Rendering.MarkdownStyle style, Alder.NativeMarkdown.UI.Extensions.MarkdownServices services, Alder.NativeMarkdown.UI.Selection.SelectionModel selection, int entry, Alder.NativeMarkdown.UI.Rendering.StreamingState? streaming, Alder.NativeMarkdown.UI.Plugins.BlockStateStore? state = null, string? imageBaseUri = null)` · [`MarkdownStyle`](Alder.NativeMarkdown.UI.Rendering.MarkdownStyle.md) · [`MarkdownServices`](Alder.NativeMarkdown.UI.Extensions.MarkdownServices.md) · [`SelectionModel`](Alder.NativeMarkdown.UI.Selection.SelectionModel.md) · [`StreamingState`](Alder.NativeMarkdown.UI.Rendering.StreamingState.md) · [`BlockStateStore`](Alder.NativeMarkdown.UI.Plugins.BlockStateStore.md)
