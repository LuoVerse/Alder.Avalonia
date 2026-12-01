# Alder.NativeMarkdown.Core.Parsing.MarkdownProfile

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Parsing`

一套 Markdown 方言配置：原生增量解析器的方言开关、白名单组件、自定义块/行内语法规则与 remend 处理器。 不可变、线程安全，由 MarkdownProfileBuilder 构建；同一宿主的所有文档通常共用一个实例。

## Properties / 属性

- [`ImmutableArray<Alder.NativeMarkdown.Core.Parsing.IBlockSyntaxRule> BlockRules`](Alder.NativeMarkdown.Core.Parsing.IBlockSyntaxRule.md) 自定义块级语法规则。
- [`ImmutableArray<Alder.NativeMarkdown.Core.Parsing.ComponentSpec> Components`](Alder.NativeMarkdown.Core.Parsing.ComponentSpec.md) 白名单 HTML 组件表。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfile Default`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfile.md) 默认方言：GFM、数学、脚注、提示块、自定义容器、CJK 友好强调、Emoji 短码等，加上内置白名单组件。
- `bool EnableAlertBlocks`
- `bool EnableAutoIdentifiers`
- `bool EnableAutoLinks`
- `bool EnableCjkFriendlyEmphasis`
- `bool EnableCustomContainers`
- `bool EnableDefinitionLists`
- `bool EnableEmojiShortcodes`
- `bool EnableFootnotes`
- `bool EnableMathematics`
- `bool EnableStrikethrough`
- `bool EnableTables`
- `bool EnableTaskLists`
- [`ImmutableArray<Alder.NativeMarkdown.Core.Parsing.IInlineSyntaxRule> InlineRules`](Alder.NativeMarkdown.Core.Parsing.IInlineSyntaxRule.md) 自定义行内语法规则。
- [`ImmutableArray<Alder.NativeMarkdown.Core.Remend.RemendHandler> RemendHandlers`](Alder.NativeMarkdown.Core.Remend.RemendHandler.md) 插件追加的 remend 处理器（流式活跃叶节点使用）。
- `bool SoftlineBreakAsHardline` 单次软换行是否按硬换行（\n）输出（聊天消息常用）。
