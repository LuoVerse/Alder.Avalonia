# Alder.NativeMarkdown.Core.Highlighting.HighlightToken

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Highlighting`

一行中的一个着色片段。Start 相对行首；Foreground 为 0xAARRGGBB，0 表示使用默认前景色。

## Properties / 属性

- `UInt32 Foreground`
- `int Length`
- `int Start`
- [`Alder.NativeMarkdown.Core.Highlighting.HighlightFontStyle Style`](Alder.NativeMarkdown.Core.Highlighting.HighlightFontStyle.md)

## Methods and constructors / 方法与构造器

- [`bool Equals(Alder.NativeMarkdown.Core.Highlighting.HighlightToken other)`](Alder.NativeMarkdown.Core.Highlighting.HighlightToken.md)
- [`new HighlightToken(int Start, int Length, UInt32 Foreground, Alder.NativeMarkdown.Core.Highlighting.HighlightFontStyle Style = None)`](Alder.NativeMarkdown.Core.Highlighting.HighlightFontStyle.md)
- [`void Deconstruct(out int Start, out int Length, out UInt32 Foreground, out Alder.NativeMarkdown.Core.Highlighting.HighlightFontStyle Style)`](Alder.NativeMarkdown.Core.Highlighting.HighlightFontStyle.md)
