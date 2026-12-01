# Alder.NativeMarkdown.UI.Plugins.IInlineComponentRenderer

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Plugins`

行内组件渲染器。

## Methods and constructors / 方法与构造器

- `Alder.NativeMarkdown.UI.Plugins.InlineComponentStyle? GetStyle(Alder.NativeMarkdown.Core.Model.InlineComponent component, Alder.NativeMarkdown.UI.Rendering.MarkdownStyle style)` · [`InlineComponentStyle`](Alder.NativeMarkdown.UI.Plugins.InlineComponentStyle.md) · [`InlineComponent`](Alder.NativeMarkdown.Core.Model.InlineComponent.md) · [`MarkdownStyle`](Alder.NativeMarkdown.UI.Rendering.MarkdownStyle.md) 成对组件内部文字的样式（前景色、背景、下划线等），返回 null 表示保持继承样式。
- `DrawableTextRun? CreateRun(Alder.NativeMarkdown.Core.Model.InlineObject component, Alder.NativeMarkdown.UI.Plugins.InlineComponentContext context)` · [`InlineObject`](Alder.NativeMarkdown.Core.Model.InlineObject.md) · [`InlineComponentContext`](Alder.NativeMarkdown.UI.Plugins.InlineComponentContext.md) 为自闭合组件创建嵌入文本行的绘制对象；返回 null 则显示为空。
- [`bool IsClickable(Alder.NativeMarkdown.Core.Model.ComponentAttributes attributes)`](Alder.NativeMarkdown.Core.Model.ComponentAttributes.md) 是否可点击（悬停显示手型，点击触发 ComponentClickedEvent）。
- [`string ToPlainText(Alder.NativeMarkdown.Core.Model.InlineObject component)`](Alder.NativeMarkdown.Core.Model.InlineObject.md) 复制为纯文本时的输出（自闭合组件），默认为空字符串。
