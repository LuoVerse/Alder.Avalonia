# Alder.NativeMarkdown.Core.Model.MarkdownBlock

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

不可变的块模型。顶层块的 Key 为其在源码中的起始偏移：源码只追加， 所以同一个块在多次重解析之间 key 保持不变，渲染层据此复用控件。

**Derived or implementing types / 派生或实现类型** [`Alder.NativeMarkdown.Core.Model.AlertBlock`](Alder.NativeMarkdown.Core.Model.AlertBlock.md) · [`Alder.NativeMarkdown.Core.Model.CodeBlock`](Alder.NativeMarkdown.Core.Model.CodeBlock.md) · [`Alder.NativeMarkdown.Core.Model.ComponentBlock`](Alder.NativeMarkdown.Core.Model.ComponentBlock.md) · [`Alder.NativeMarkdown.Core.Model.CustomContainerBlock`](Alder.NativeMarkdown.Core.Model.CustomContainerBlock.md) · [`Alder.NativeMarkdown.Core.Model.DefinitionListBlock`](Alder.NativeMarkdown.Core.Model.DefinitionListBlock.md) · [`Alder.NativeMarkdown.Core.Model.FootnotesBlock`](Alder.NativeMarkdown.Core.Model.FootnotesBlock.md) · [`Alder.NativeMarkdown.Core.Model.HeadingBlock`](Alder.NativeMarkdown.Core.Model.HeadingBlock.md) · [`Alder.NativeMarkdown.Core.Model.HtmlBlock`](Alder.NativeMarkdown.Core.Model.HtmlBlock.md) · [`Alder.NativeMarkdown.Core.Model.HtmlBoxBlock`](Alder.NativeMarkdown.Core.Model.HtmlBoxBlock.md) · [`Alder.NativeMarkdown.Core.Model.ListBlock`](Alder.NativeMarkdown.Core.Model.ListBlock.md) · [`Alder.NativeMarkdown.Core.Model.ListItemBlock`](Alder.NativeMarkdown.Core.Model.ListItemBlock.md) · [`Alder.NativeMarkdown.Core.Model.MathBlock`](Alder.NativeMarkdown.Core.Model.MathBlock.md) · [`Alder.NativeMarkdown.Core.Model.ParagraphBlock`](Alder.NativeMarkdown.Core.Model.ParagraphBlock.md) · [`Alder.NativeMarkdown.Core.Model.QuoteBlock`](Alder.NativeMarkdown.Core.Model.QuoteBlock.md) · [`Alder.NativeMarkdown.Core.Model.TableBlock`](Alder.NativeMarkdown.Core.Model.TableBlock.md) · [`Alder.NativeMarkdown.Core.Model.ThematicBreakBlock`](Alder.NativeMarkdown.Core.Model.ThematicBreakBlock.md)

## Properties / 属性

- `int Key` 块在源码中的起始偏移，同时作为差异比对和界面状态的 key。
- [`Alder.NativeMarkdown.Core.Model.SourceRange Range`](Alder.NativeMarkdown.Core.Model.SourceRange.md)

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.MarkdownBlock <Clone>$()`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- `UInt64 ComputeFingerprint()` 渲染内容指纹（不含 Range）：相同指纹的两个块渲染结果相同。每次调用重新计算。
- [`bool Equals(Alder.NativeMarkdown.Core.Model.MarkdownBlock? other)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
