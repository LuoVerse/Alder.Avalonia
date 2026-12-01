# Alder.NativeMarkdown.UI.Selection.OutlineItem

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Selection`

目录中的一项：标题所在位置（可直接交给 ScrollToPoint）、级别、文字与锚点 id。

## Properties / 属性

- `string? Id`
- `int Level`
- [`Alder.NativeMarkdown.UI.Selection.TextPoint Target`](Alder.NativeMarkdown.UI.Selection.TextPoint.md)
- `string Text`

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Selection.OutlineItem <Clone>$()`](Alder.NativeMarkdown.UI.Selection.OutlineItem.md)
- [`bool Equals(Alder.NativeMarkdown.UI.Selection.OutlineItem? other)`](Alder.NativeMarkdown.UI.Selection.OutlineItem.md)
- [`new OutlineItem(Alder.NativeMarkdown.UI.Selection.TextPoint Target, int Level, string Text, string? Id)`](Alder.NativeMarkdown.UI.Selection.TextPoint.md)
- [`void Deconstruct(out Alder.NativeMarkdown.UI.Selection.TextPoint Target, out int Level, out string Text, out string? Id)`](Alder.NativeMarkdown.UI.Selection.TextPoint.md)
