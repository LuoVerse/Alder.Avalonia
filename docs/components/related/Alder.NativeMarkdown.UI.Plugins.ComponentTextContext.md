# Alder.NativeMarkdown.UI.Plugins.ComponentTextContext

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Plugins`

组件文本的收集器。

## Methods and constructors / 方法与构造器

- [`void AddBlocks(IEnumerable<Alder.NativeMarkdown.Core.Model.MarkdownBlock> blocks)`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md) 按默认规则收集子块（与 UpdateChildren 分配片段号的顺序一致）。
- [`void AddInline(Alder.NativeMarkdown.Core.Model.InlineContent content)`](Alder.NativeMarkdown.Core.Model.InlineContent.md) 一个行内内容片段（对应视图里一个 TextSegmentView）。
- `void AddText(string text)` 一个纯文本片段（对应视图里一个只显示纯文本的片段，例如从属性取的标题）。
