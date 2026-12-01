# Alder.NativeMarkdown.Core.Parsing.ComponentSpec

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Parsing`

白名单 HTML 组件的声明。标签名不区分大小写。

## Properties / 属性

- [`ImmutableArray<Alder.NativeMarkdown.Core.Parsing.ComponentSpec> BuiltIn`](Alder.NativeMarkdown.Core.Parsing.ComponentSpec.md) 内置组件：折叠块、推理块、按键 / 上下标 / 高亮 / 下划线、引用、图片。
- [`Alder.NativeMarkdown.Core.Parsing.ComponentContent Content`](Alder.NativeMarkdown.Core.Parsing.ComponentContent.md) 块级组件内部内容的处理方式（只对 Block 有效）。
- [`Alder.NativeMarkdown.Core.Parsing.ComponentKind Kind`](Alder.NativeMarkdown.Core.Parsing.ComponentKind.md)
- `string Name`

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Parsing.ComponentSpec <Clone>$()`](Alder.NativeMarkdown.Core.Parsing.ComponentSpec.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Parsing.ComponentSpec? other)`](Alder.NativeMarkdown.Core.Parsing.ComponentSpec.md)
- [`new ComponentSpec(string Name, Alder.NativeMarkdown.Core.Parsing.ComponentKind Kind)`](Alder.NativeMarkdown.Core.Parsing.ComponentKind.md)
- [`void Deconstruct(out string Name, out Alder.NativeMarkdown.Core.Parsing.ComponentKind Kind)`](Alder.NativeMarkdown.Core.Parsing.ComponentKind.md)
