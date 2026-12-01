# Alder.NativeMarkdown.Core.Model.InlineContent

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

一个段落级文本单元：渲染层可以直接据此构造一个 TextLayout。 文本是扁平字符串，样式以不重叠、按起点排序的区间给出；未被任何区间覆盖的文本为普通样式。

## Properties / 属性

- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.InlineComponent> Components`](Alder.NativeMarkdown.Core.Model.InlineComponent.md) 成对行内组件表，由 ComponentIndex 引用。
- `bool IsEmpty`
- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.LinkTarget> Links`](Alder.NativeMarkdown.Core.Model.LinkTarget.md)
- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.InlineObject> Objects`](Alder.NativeMarkdown.Core.Model.InlineObject.md)
- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.InlineSpan> Spans`](Alder.NativeMarkdown.Core.Model.InlineSpan.md)
- `string Text`
- [`ImmutableArray<Alder.NativeMarkdown.Core.Model.HtmlTextStyle> TextStyles`](Alder.NativeMarkdown.Core.Model.HtmlTextStyle.md) HTML 行内文字样式表，由 TextStyleIndex 引用。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.InlineContent <Clone>$()`](Alder.NativeMarkdown.Core.Model.InlineContent.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.InlineContent? other)`](Alder.NativeMarkdown.Core.Model.InlineContent.md)
- `new InlineContent(string Text, ImmutableArray<Alder.NativeMarkdown.Core.Model.InlineSpan> Spans, ImmutableArray<Alder.NativeMarkdown.Core.Model.LinkTarget> Links, ImmutableArray<Alder.NativeMarkdown.Core.Model.InlineObject> Objects)` · [`InlineSpan`](Alder.NativeMarkdown.Core.Model.InlineSpan.md) · [`LinkTarget`](Alder.NativeMarkdown.Core.Model.LinkTarget.md) · [`InlineObject`](Alder.NativeMarkdown.Core.Model.InlineObject.md)
- `void Deconstruct(out string Text, out ImmutableArray<Alder.NativeMarkdown.Core.Model.InlineSpan> Spans, out ImmutableArray<Alder.NativeMarkdown.Core.Model.LinkTarget> Links, out ImmutableArray<Alder.NativeMarkdown.Core.Model.InlineObject> Objects)` · [`InlineSpan`](Alder.NativeMarkdown.Core.Model.InlineSpan.md) · [`LinkTarget`](Alder.NativeMarkdown.Core.Model.LinkTarget.md) · [`InlineObject`](Alder.NativeMarkdown.Core.Model.InlineObject.md)
