# Alder.NativeMarkdown.Core.Model.HtmlTextStyle

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

可继承的文字样式（CSS 中的 color、font-size、font-weight、font-style、text-align 等）。 用于 HTML 盒子（作用于其中所有块）和行内区间。null 表示沿用外层。

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.TextAlign Align`](Alder.NativeMarkdown.Core.Model.TextAlign.md)
- [`Alder.NativeMarkdown.Core.Model.CssColor? Background`](Alder.NativeMarkdown.Core.Model.CssColor.md) 行内背景色（只用于行内区间）。
- `bool? Bold`
- `double? FontScale` 相对外层字号的缩放（em、%、smaller / larger 等）。
- `double? FontSize` 绝对字号（像素）。
- [`Alder.NativeMarkdown.Core.Model.CssColor? Foreground`](Alder.NativeMarkdown.Core.Model.CssColor.md)
- `bool IsDefault`
- `bool? Italic`

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.HtmlTextStyle <Clone>$()`](Alder.NativeMarkdown.Core.Model.HtmlTextStyle.md)
- [`Alder.NativeMarkdown.Core.Model.HtmlTextStyle Over(Alder.NativeMarkdown.Core.Model.HtmlTextStyle outer)`](Alder.NativeMarkdown.Core.Model.HtmlTextStyle.md) 在 outer 之上叠加本样式（本样式中非空的项优先）。
- [`bool Equals(Alder.NativeMarkdown.Core.Model.HtmlTextStyle? other)`](Alder.NativeMarkdown.Core.Model.HtmlTextStyle.md)
