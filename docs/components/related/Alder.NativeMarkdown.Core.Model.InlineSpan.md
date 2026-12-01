# Alder.NativeMarkdown.Core.Model.InlineSpan

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

扁平文本中的一段样式区间。LinkIndex 指向 Links， ComponentIndex 指向 Components（成对的行内组件，如 <cite>）， TextStyleIndex 指向 TextStyles（HTML 的 color / font-size 等），-1 表示没有。

## Properties / 属性

- `int ComponentIndex`
- `int End`
- `int Length`
- `int LinkIndex`
- `int Start`
- [`Alder.NativeMarkdown.Core.Model.InlineStyle Style`](Alder.NativeMarkdown.Core.Model.InlineStyle.md)
- `int TextStyleIndex`

## Methods and constructors / 方法与构造器

- [`bool Equals(Alder.NativeMarkdown.Core.Model.InlineSpan other)`](Alder.NativeMarkdown.Core.Model.InlineSpan.md)
- [`new InlineSpan(int Start, int Length, Alder.NativeMarkdown.Core.Model.InlineStyle Style, int LinkIndex = -1, int ComponentIndex = -1, int TextStyleIndex = -1)`](Alder.NativeMarkdown.Core.Model.InlineStyle.md)
- [`void Deconstruct(out int Start, out int Length, out Alder.NativeMarkdown.Core.Model.InlineStyle Style, out int LinkIndex, out int ComponentIndex, out int TextStyleIndex)`](Alder.NativeMarkdown.Core.Model.InlineStyle.md)
