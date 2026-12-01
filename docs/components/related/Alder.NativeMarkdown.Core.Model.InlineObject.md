# Alder.NativeMarkdown.Core.Model.InlineObject

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

嵌在文本中的对象（行内公式、图片、任务复选框）。在 Text 中以 U+FFFC 占位，Offset 为占位字符的位置。

## Properties / 属性

- `string? Alt`
- [`Alder.NativeMarkdown.Core.Model.ComponentAttributes Attributes`](Alder.NativeMarkdown.Core.Model.ComponentAttributes.md) 组件属性（Component 与带属性的图片）。
- `bool Flag`
- [`Alder.NativeMarkdown.Core.Model.InlineObjectKind Kind`](Alder.NativeMarkdown.Core.Model.InlineObjectKind.md)
- `int Offset`
- `string? Title`
- `string Value`

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.InlineObject <Clone>$()`](Alder.NativeMarkdown.Core.Model.InlineObject.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Model.InlineObject? other)`](Alder.NativeMarkdown.Core.Model.InlineObject.md)
- [`new InlineObject(int Offset, Alder.NativeMarkdown.Core.Model.InlineObjectKind Kind, string Value, string? Alt = null, string? Title = null, bool Flag = false)`](Alder.NativeMarkdown.Core.Model.InlineObjectKind.md)
- [`void Deconstruct(out int Offset, out Alder.NativeMarkdown.Core.Model.InlineObjectKind Kind, out string Value, out string? Alt, out string? Title, out bool Flag)`](Alder.NativeMarkdown.Core.Model.InlineObjectKind.md)
