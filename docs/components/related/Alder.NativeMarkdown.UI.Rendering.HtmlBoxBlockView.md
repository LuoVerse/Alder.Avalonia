# Alder.NativeMarkdown.UI.Rendering.HtmlBoxBlockView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

由 HTML 转换来的盒子（div、p、center、section 等）：外边距、边框、内边距、背景、圆角与宽度由自身处理， 文字样式（颜色、字号、粗细、对齐）通过渲染上下文传给其中所有块。设置了宽度且外层居中 / 右对齐时，盒子本身随之对齐。

**Base type / 基类** [`Alder.NativeMarkdown.UI.Rendering.StackBlockView`](Alder.NativeMarkdown.UI.Rendering.StackBlockView.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.MarkdownBlock? Block`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`Alder.NativeMarkdown.UI.Rendering.RenderContext? CurrentContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) 当前使用的渲染上下文。
- `int TopKey` 所属顶层块的 key。

## Methods and constructors / 方法与构造器

- `void Render(DrawingContext context)`
