# Alder.NativeMarkdown.Core.Parsing.IBlockSyntaxRule

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Parsing`

零依赖的自定义块级语法扩展规则：原生接入增量块解析器的开放栈、单行推测回滚、 原样文本缓冲（RawBody）与顶层冻结机制。

## Properties / 属性

- `bool CanInterruptParagraph` 是否允许打断当前正在延续的段落（默认 true）。
- `string OpeningCharacters` 可触发该规则的开启首字符集合（用于 O(1) 字符表分发）。

## Methods and constructors / 方法与构造器

- `Alder.NativeMarkdown.Core.Model.MarkdownBlock Build(in Alder.NativeMarkdown.Core.Parsing.BlockRuleState state, ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> children, string? rawContent, bool isOpen, Alder.NativeMarkdown.Core.Model.SourceRange range)` · [`MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md) · [`BlockRuleState`](Alder.NativeMarkdown.Core.Parsing.BlockRuleState.md) · [`SourceRange`](Alder.NativeMarkdown.Core.Model.SourceRange.md) 构造最终不可变块模型（推荐返回 ComponentBlock）。
- `Alder.NativeMarkdown.Core.Parsing.BlockContinueResult TryContinue(ReadOnlySpan<Char> line, ref Alder.NativeMarkdown.Core.Parsing.BlockRuleState state)` · [`BlockContinueResult`](Alder.NativeMarkdown.Core.Parsing.BlockContinueResult.md) · [`BlockRuleState`](Alder.NativeMarkdown.Core.Parsing.BlockRuleState.md) 判断后续行是否延续该自定义块。
- [`bool TryOpen(ReadOnlySpan<Char> line, out Alder.NativeMarkdown.Core.Parsing.BlockRuleState state)`](Alder.NativeMarkdown.Core.Parsing.BlockRuleState.md) 尝试在当前行首（已剥离外层容器前缀与 0–3 空格缩进）打开一个自定义块。
