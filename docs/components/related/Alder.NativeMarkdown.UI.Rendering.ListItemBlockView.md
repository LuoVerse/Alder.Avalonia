# Alder.NativeMarkdown.UI.Rendering.ListItemBlockView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

列表项：左侧绘制项目符号 / 序号 / 复选框，右侧是子块。 上下文带有 TaskToggle 时任务项的复选框可交互（点击、聚焦后按空格或回车）， 只是向宿主发出"请求"，视图自己的勾选状态仍然只由快照决定。

**Base type / 基类** [`Alder.NativeMarkdown.UI.Rendering.StackBlockView`](Alder.NativeMarkdown.UI.Rendering.StackBlockView.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.MarkdownBlock? Block`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`Alder.NativeMarkdown.UI.Rendering.RenderContext? CurrentContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) 当前使用的渲染上下文。
- `string Marker`
- `bool? Task`
- `bool Tight`
- `int TopKey` 所属顶层块的 key。

## Methods and constructors / 方法与构造器

- `void Render(DrawingContext context)`
