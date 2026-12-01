# Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Parsing`

构建 MarkdownProfile。插件在这里注册方言开关、白名单组件、自定义语法规则与 remend 处理器。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfile Build()`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfile.md) 构建方言。没有登记任何语法改动时返回共享的 Default： 只加渲染器、不改语法的插件组合与默认方言是同一个实例，宿主可按引用判断文档与服务是否匹配。
- `Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder AddBlockRule(Alder.NativeMarkdown.Core.Parsing.IBlockSyntaxRule rule)` · [`MarkdownProfileBuilder`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) · [`IBlockSyntaxRule`](Alder.NativeMarkdown.Core.Parsing.IBlockSyntaxRule.md) 追加零依赖的自定义块级语法规则。
- `Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder AddComponent(Alder.NativeMarkdown.Core.Parsing.ComponentSpec spec)` · [`MarkdownProfileBuilder`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) · [`ComponentSpec`](Alder.NativeMarkdown.Core.Parsing.ComponentSpec.md) 登记白名单 HTML 组件；同名时后登记的覆盖先登记的。
- `Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder AddInlineRule(Alder.NativeMarkdown.Core.Parsing.IInlineSyntaxRule rule)` · [`MarkdownProfileBuilder`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) · [`IInlineSyntaxRule`](Alder.NativeMarkdown.Core.Parsing.IInlineSyntaxRule.md) 追加零依赖的自定义行内语法规则。
- `Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder AddRemendHandler(Alder.NativeMarkdown.Core.Remend.RemendHandler handler)` · [`MarkdownProfileBuilder`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) · [`RemendHandler`](Alder.NativeMarkdown.Core.Remend.RemendHandler.md) 追加 remend 处理器（作用于流式活跃叶节点，优先级规则见 Remend）。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder UseAlertBlocks(bool enabled = true)`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) 启用或关闭 GitHub 提示块 > [!NOTE]（默认开启）。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder UseAutoIdentifiers(bool enabled = true)`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) 启用或关闭 GitHub 风格标题自动锚点 Id（默认开启）。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder UseAutoLinks(bool enabled = true)`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) 启用或关闭 GFM 裸自动链接（默认开启）。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder UseCjkFriendlyEmphasis(bool enabled = true)`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) 启用或关闭 CJK 友好强调侧翼规则（默认开启）。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder UseCustomContainers(bool enabled = true)`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) 启用或关闭 ::: 自定义容器（默认开启）。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder UseDefinitionLists(bool enabled = true)`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) 启用或关闭定义列表（默认开启）。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder UseEmojiShortcodes(bool enabled = true)`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) 启用或关闭 :smile: Emoji 短码（默认开启）。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder UseFootnotes(bool enabled = true)`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) 启用或关闭脚注（默认开启）。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder UseMathematics(bool enabled = true)`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) 启用或关闭数学公式（$…$、$$…$$、\(…\)、\[…\]，默认开启）。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder UseSoftlineBreakAsHardline(bool enabled = true)`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) 将段落内的单个软换行视为硬换行（例如聊天消息输入框的换行行为）。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder UseStrikethrough(bool enabled = true)`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) 启用或关闭 ~~ 删除线（默认开启；单波浪下标始终关闭）。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder UseTables(bool enabled = true)`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) 启用或关闭 GFM 管道表格（默认开启）。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder UseTaskLists(bool enabled = true)`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) 启用或关闭 GFM 任务列表（默认开启）。
