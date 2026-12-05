# Related API types / 关联 API 类型

Types reached through public signatures, including concrete implementations. / 公开签名引用的关联类型及具体实现。

## Alder.Editor.Lsp.CodeSample

[`Alder.Editor.Lsp.CodeSample`](related/Alder.Editor.Lsp.CodeSample.md) · A hover code fragment with its syntax-highlighting language.

## Alder.Editor.Lsp.Completion

[`Alder.Editor.Lsp.Completion`](related/Alder.Editor.Lsp.Completion.md) · A completion candidate and its optional insertion and documentation details.

## Alder.Editor.Lsp.CompletionEdit

[`Alder.Editor.Lsp.CompletionEdit`](related/Alder.Editor.Lsp.CompletionEdit.md) · The edit to apply when accepting a completion.

## Alder.Editor.Lsp.Diagnostic

[`Alder.Editor.Lsp.Diagnostic`](related/Alder.Editor.Lsp.Diagnostic.md) · A diagnostic associated with a range of the current document.

## Alder.Editor.Lsp.DiagnosticCode

[`Alder.Editor.Lsp.DiagnosticCode`](related/Alder.Editor.Lsp.DiagnosticCode.md) · A diagnostic identifier supplied by a language server.

## Alder.Editor.Lsp.DocumentSymbol

[`Alder.Editor.Lsp.DocumentSymbol`](related/Alder.Editor.Lsp.DocumentSymbol.md) · A symbol in a document outline with its optional children.

## Alder.Editor.Lsp.Documentation

[`Alder.Editor.Lsp.Documentation`](related/Alder.Editor.Lsp.Documentation.md) · Plain or marked-up documentation for a language feature.

## Alder.Editor.Lsp.EditorLanguageSession

[`Alder.Editor.Lsp.EditorLanguageSession`](related/Alder.Editor.Lsp.EditorLanguageSession.md) · One LSP session for the editor's plain-text projection. Use the editor thread for document requests and disposal.

## Alder.Editor.Lsp.Hover

[`Alder.Editor.Lsp.Hover`](related/Alder.Editor.Lsp.Hover.md) · Hover content and the optional range to which it applies.

## Alder.Editor.Lsp.HoverContents

[`Alder.Editor.Lsp.HoverContents`](related/Alder.Editor.Lsp.HoverContents.md) · The content of a hover response, which may contain several entries.

## Alder.Editor.Lsp.HoverPart

[`Alder.Editor.Lsp.HoverPart`](related/Alder.Editor.Lsp.HoverPart.md) · A single text, markup, or code entry in a hover response.

## Alder.Editor.Lsp.InlayHint

[`Alder.Editor.Lsp.InlayHint`](related/Alder.Editor.Lsp.InlayHint.md) · An inline annotation supplied by the language server.

## Alder.Editor.Lsp.InlayLabel

[`Alder.Editor.Lsp.InlayLabel`](related/Alder.Editor.Lsp.InlayLabel.md) · Inlay hint text or an array of individually annotated label segments.

## Alder.Editor.Lsp.InsertReplace

[`Alder.Editor.Lsp.InsertReplace`](related/Alder.Editor.Lsp.InsertReplace.md) · A completion edit with separate ranges for insert and replace modes.

## Alder.Editor.Lsp.LabelPart

[`Alder.Editor.Lsp.LabelPart`](related/Alder.Editor.Lsp.LabelPart.md) · One segment of an inlay hint label with an optional tooltip.

## Alder.Editor.Lsp.Location

[`Alder.Editor.Lsp.Location`](related/Alder.Editor.Lsp.Location.md) · A range in the document identified by a URI.

## Alder.Editor.Lsp.Markup

[`Alder.Editor.Lsp.Markup`](related/Alder.Editor.Lsp.Markup.md) · Content marked as plain text or Markdown by the language server.

## Alder.Editor.Lsp.Replacement

[`Alder.Editor.Lsp.Replacement`](related/Alder.Editor.Lsp.Replacement.md) · Text to substitute for a single range.

## Alder.Editor.Lsp.Symbol

[`Alder.Editor.Lsp.Symbol`](related/Alder.Editor.Lsp.Symbol.md) · A hierarchical or flat document symbol.

## Alder.Editor.Lsp.SymbolInformation

[`Alder.Editor.Lsp.SymbolInformation`](related/Alder.Editor.Lsp.SymbolInformation.md) · An entry returned by a language server that provides a flat symbol list.

## Alder.Editor.Lsp.TextPosition

[`Alder.Editor.Lsp.TextPosition`](related/Alder.Editor.Lsp.TextPosition.md) · A zero-based LSP position with a UTF-16 character offset.

## Alder.Editor.Lsp.TextRange

[`Alder.Editor.Lsp.TextRange`](related/Alder.Editor.Lsp.TextRange.md) · A range with an inclusive start and an exclusive end.

## Alder.NativeMarkdown.Core.Diff.DiffDocument

[`Alder.NativeMarkdown.Core.Diff.DiffDocument`](related/Alder.NativeMarkdown.Core.Diff.DiffDocument.md) · API

## Alder.NativeMarkdown.Core.Diff.DiffFile

[`Alder.NativeMarkdown.Core.Diff.DiffFile`](related/Alder.NativeMarkdown.Core.Diff.DiffFile.md) · API

## Alder.NativeMarkdown.Core.Diff.DiffHunk

[`Alder.NativeMarkdown.Core.Diff.DiffHunk`](related/Alder.NativeMarkdown.Core.Diff.DiffHunk.md) · API

## Alder.NativeMarkdown.Core.Diff.DiffLine

[`Alder.NativeMarkdown.Core.Diff.DiffLine`](related/Alder.NativeMarkdown.Core.Diff.DiffLine.md) · diff 中的一行。RawLine 是它在原始 diff 文本中的行号，TextStart 是正文（去掉 +/-/空格 标记后） 在该原始行中的起始列，用于把显示位置映射回源码偏移（选区与复制）。

## Alder.NativeMarkdown.Core.Diff.DiffLineKind

[`Alder.NativeMarkdown.Core.Diff.DiffLineKind`](related/Alder.NativeMarkdown.Core.Diff.DiffLineKind.md) · 统一差异视图中的行类型。

## Alder.NativeMarkdown.Core.Highlighting.HighlightFontStyle

[`Alder.NativeMarkdown.Core.Highlighting.HighlightFontStyle`](related/Alder.NativeMarkdown.Core.Highlighting.HighlightFontStyle.md) · 可组合的代码高亮字体样式。

## Alder.NativeMarkdown.Core.Highlighting.HighlightThemeKind

[`Alder.NativeMarkdown.Core.Highlighting.HighlightThemeKind`](related/Alder.NativeMarkdown.Core.Highlighting.HighlightThemeKind.md) · 代码高亮的明暗主题。

## Alder.NativeMarkdown.Core.Highlighting.HighlightToken

[`Alder.NativeMarkdown.Core.Highlighting.HighlightToken`](related/Alder.NativeMarkdown.Core.Highlighting.HighlightToken.md) · 一行中的一个着色片段。Start 相对行首；Foreground 为 0xAARRGGBB，0 表示使用默认前景色。

## Alder.NativeMarkdown.Core.Highlighting.IHighlightSession

[`Alder.NativeMarkdown.Core.Highlighting.IHighlightSession`](related/Alder.NativeMarkdown.Core.Highlighting.IHighlightSession.md) · 一个代码块的着色会话。流式中代码只在末尾增长：会话应缓存每个完整行结束时的语法状态， 只为新增的完整行和最后一个未完成的行重新着色。

## Alder.NativeMarkdown.Core.Highlighting.ISyntaxHighlighter

[`Alder.NativeMarkdown.Core.Highlighting.ISyntaxHighlighter`](related/Alder.NativeMarkdown.Core.Highlighting.ISyntaxHighlighter.md) · 代码高亮器。语言检测和创建会话可能在后台执行，且可由多个代码块并发调用。 同一个会话的更新和释放会串行执行。

## Alder.NativeMarkdown.Core.Model.AlertBlock

[`Alder.NativeMarkdown.Core.Model.AlertBlock`](related/Alder.NativeMarkdown.Core.Model.AlertBlock.md) · GitHub 提示块（> [!NOTE] 等），Kind 为大写类型名。

## Alder.NativeMarkdown.Core.Model.CodeBlock

[`Alder.NativeMarkdown.Core.Model.CodeBlock`](related/Alder.NativeMarkdown.Core.Model.CodeBlock.md) · 代码块。IsOpen 表示流式中尚未出现闭合围栏。

## Alder.NativeMarkdown.Core.Model.ComponentAttributes

[`Alder.NativeMarkdown.Core.Model.ComponentAttributes`](related/Alder.NativeMarkdown.Core.Model.ComponentAttributes.md) · 组件属性（保持源码顺序，名称不区分大小写）。

## Alder.NativeMarkdown.Core.Model.ComponentBlock

[`Alder.NativeMarkdown.Core.Model.ComponentBlock`](related/Alder.NativeMarkdown.Core.Model.ComponentBlock.md) · 块级 HTML 组件（白名单标签，如 <details>、<think> 或插件注册的标签）。 内部内容按 Markdown 解析时在 Children；组件声明为 ComponentContent.Raw 时原样放在 Raw， Children 为空。插件也可以自己构造它，作为自定义块的载体。

## Alder.NativeMarkdown.Core.Model.CssColor

[`Alder.NativeMarkdown.Core.Model.CssColor`](related/Alder.NativeMarkdown.Core.Model.CssColor.md) · CSS 颜色（sRGB，带不透明度）。

## Alder.NativeMarkdown.Core.Model.CustomContainerBlock

[`Alder.NativeMarkdown.Core.Model.CustomContainerBlock`](related/Alder.NativeMarkdown.Core.Model.CustomContainerBlock.md) · ::: 自定义容器，Info 为开头围栏后的信息串（如 warning）。

## Alder.NativeMarkdown.Core.Model.DefinitionItem

[`Alder.NativeMarkdown.Core.Model.DefinitionItem`](related/Alder.NativeMarkdown.Core.Model.DefinitionItem.md) · API

## Alder.NativeMarkdown.Core.Model.DefinitionListBlock

[`Alder.NativeMarkdown.Core.Model.DefinitionListBlock`](related/Alder.NativeMarkdown.Core.Model.DefinitionListBlock.md) · API

## Alder.NativeMarkdown.Core.Model.Edges

[`Alder.NativeMarkdown.Core.Model.Edges`](related/Alder.NativeMarkdown.Core.Model.Edges.md) · 四边距离（像素）。

## Alder.NativeMarkdown.Core.Model.FootnoteDefinition

[`Alder.NativeMarkdown.Core.Model.FootnoteDefinition`](related/Alder.NativeMarkdown.Core.Model.FootnoteDefinition.md) · API

## Alder.NativeMarkdown.Core.Model.FootnotesBlock

[`Alder.NativeMarkdown.Core.Model.FootnotesBlock`](related/Alder.NativeMarkdown.Core.Model.FootnotesBlock.md) · 文末脚注组。

## Alder.NativeMarkdown.Core.Model.HeadingBlock

[`Alder.NativeMarkdown.Core.Model.HeadingBlock`](related/Alder.NativeMarkdown.Core.Model.HeadingBlock.md) · API

## Alder.NativeMarkdown.Core.Model.HtmlBlock

[`Alder.NativeMarkdown.Core.Model.HtmlBlock`](related/Alder.NativeMarkdown.Core.Model.HtmlBlock.md) · 原始 HTML 块。渲染层只解释白名单标签，其余按纯文本显示。

## Alder.NativeMarkdown.Core.Model.HtmlBoxBlock

[`Alder.NativeMarkdown.Core.Model.HtmlBoxBlock`](related/Alder.NativeMarkdown.Core.Model.HtmlBoxBlock.md) · 由原始 HTML 转换来的盒子（div、p、center、section 等，或一段 HTML 中的多个顶层元素）： 盒子样式（外边距、内边距、背景、边框、宽度）作用于自身，文字样式由其中所有块继承。

## Alder.NativeMarkdown.Core.Model.HtmlBoxStyle

[`Alder.NativeMarkdown.Core.Model.HtmlBoxStyle`](related/Alder.NativeMarkdown.Core.Model.HtmlBoxStyle.md) · HTML 盒子的非继承样式：外边距、内边距、背景、边框、宽度。

## Alder.NativeMarkdown.Core.Model.HtmlTextStyle

[`Alder.NativeMarkdown.Core.Model.HtmlTextStyle`](related/Alder.NativeMarkdown.Core.Model.HtmlTextStyle.md) · 可继承的文字样式（CSS 中的 color、font-size、font-weight、font-style、text-align 等）。 用于 HTML 盒子（作用于其中所有块）和行内区间。null 表示沿用外层。

## Alder.NativeMarkdown.Core.Model.InlineComponent

[`Alder.NativeMarkdown.Core.Model.InlineComponent`](related/Alder.NativeMarkdown.Core.Model.InlineComponent.md) · 成对的行内组件（如 <cite href="…">文字</cite>）的名称与属性。

## Alder.NativeMarkdown.Core.Model.InlineContent

[`Alder.NativeMarkdown.Core.Model.InlineContent`](related/Alder.NativeMarkdown.Core.Model.InlineContent.md) · 一个段落级文本单元：渲染层可以直接据此构造一个 TextLayout。 文本是扁平字符串，样式以不重叠、按起点排序的区间给出；未被任何区间覆盖的文本为普通样式。

## Alder.NativeMarkdown.Core.Model.InlineObject

[`Alder.NativeMarkdown.Core.Model.InlineObject`](related/Alder.NativeMarkdown.Core.Model.InlineObject.md) · 嵌在文本中的对象（行内公式、图片、任务复选框）。在 Text 中以 U+FFFC 占位，Offset 为占位字符的位置。

## Alder.NativeMarkdown.Core.Model.InlineObjectKind

[`Alder.NativeMarkdown.Core.Model.InlineObjectKind`](related/Alder.NativeMarkdown.Core.Model.InlineObjectKind.md) · 占据行内位置的嵌入对象类型。

## Alder.NativeMarkdown.Core.Model.InlineSpan

[`Alder.NativeMarkdown.Core.Model.InlineSpan`](related/Alder.NativeMarkdown.Core.Model.InlineSpan.md) · 扁平文本中的一段样式区间。LinkIndex 指向 Links， ComponentIndex 指向 Components（成对的行内组件，如 <cite>）， TextStyleIndex 指向 TextStyles（HTML 的 color / font-size 等），-1 表示没有。

## Alder.NativeMarkdown.Core.Model.InlineStyle

[`Alder.NativeMarkdown.Core.Model.InlineStyle`](related/Alder.NativeMarkdown.Core.Model.InlineStyle.md) · 行内样式标志，可叠加。

## Alder.NativeMarkdown.Core.Model.LinkTarget

[`Alder.NativeMarkdown.Core.Model.LinkTarget`](related/Alder.NativeMarkdown.Core.Model.LinkTarget.md) · API

## Alder.NativeMarkdown.Core.Model.ListBlock

[`Alder.NativeMarkdown.Core.Model.ListBlock`](related/Alder.NativeMarkdown.Core.Model.ListBlock.md) · API

## Alder.NativeMarkdown.Core.Model.ListItemBlock

[`Alder.NativeMarkdown.Core.Model.ListItemBlock`](related/Alder.NativeMarkdown.Core.Model.ListItemBlock.md) · 列表项。Task 为 null 表示不是任务项。

## Alder.NativeMarkdown.Core.Model.MarkdownBlock

[`Alder.NativeMarkdown.Core.Model.MarkdownBlock`](related/Alder.NativeMarkdown.Core.Model.MarkdownBlock.md) · 不可变的块模型。顶层块的 Key 为其在源码中的起始偏移：源码只追加， 所以同一个块在多次重解析之间 key 保持不变，渲染层据此复用控件。

## Alder.NativeMarkdown.Core.Model.MathBlock

[`Alder.NativeMarkdown.Core.Model.MathBlock`](related/Alder.NativeMarkdown.Core.Model.MathBlock.md) · 块级公式（$$…$$ 或 \[…\]）。

## Alder.NativeMarkdown.Core.Model.ParagraphBlock

[`Alder.NativeMarkdown.Core.Model.ParagraphBlock`](related/Alder.NativeMarkdown.Core.Model.ParagraphBlock.md) · API

## Alder.NativeMarkdown.Core.Model.QuoteBlock

[`Alder.NativeMarkdown.Core.Model.QuoteBlock`](related/Alder.NativeMarkdown.Core.Model.QuoteBlock.md) · API

## Alder.NativeMarkdown.Core.Model.SourceRange

[`Alder.NativeMarkdown.Core.Model.SourceRange`](related/Alder.NativeMarkdown.Core.Model.SourceRange.md) · 源码区间（相对整篇 Markdown 源码的字符偏移，左闭右开）。

## Alder.NativeMarkdown.Core.Model.TableAlignment

[`Alder.NativeMarkdown.Core.Model.TableAlignment`](related/Alder.NativeMarkdown.Core.Model.TableAlignment.md) · Markdown 表格列声明的水平对齐方式。

## Alder.NativeMarkdown.Core.Model.TableBlock

[`Alder.NativeMarkdown.Core.Model.TableBlock`](related/Alder.NativeMarkdown.Core.Model.TableBlock.md) · API

## Alder.NativeMarkdown.Core.Model.TableRow

[`Alder.NativeMarkdown.Core.Model.TableRow`](related/Alder.NativeMarkdown.Core.Model.TableRow.md) · API

## Alder.NativeMarkdown.Core.Model.TextAlign

[`Alder.NativeMarkdown.Core.Model.TextAlign`](related/Alder.NativeMarkdown.Core.Model.TextAlign.md) · 文字水平对齐。Inherit 表示沿用外层。

## Alder.NativeMarkdown.Core.Model.ThematicBreakBlock

[`Alder.NativeMarkdown.Core.Model.ThematicBreakBlock`](related/Alder.NativeMarkdown.Core.Model.ThematicBreakBlock.md) · API

## Alder.NativeMarkdown.Core.Pacing.PacingPreset

[`Alder.NativeMarkdown.Core.Pacing.PacingPreset`](related/Alder.NativeMarkdown.Core.Pacing.PacingPreset.md) · 节奏预设：目标落后时间越短，显示越贴近网络到达，越长越平滑。

## Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions

[`Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions`](related/Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions.md) · API

## Alder.NativeMarkdown.Core.Parsing.BlockContinueResult

[`Alder.NativeMarkdown.Core.Parsing.BlockContinueResult`](related/Alder.NativeMarkdown.Core.Parsing.BlockContinueResult.md) · 自定义块级语法规则对后续行的续行判定结果。

## Alder.NativeMarkdown.Core.Parsing.BlockRuleKind

[`Alder.NativeMarkdown.Core.Parsing.BlockRuleKind`](related/Alder.NativeMarkdown.Core.Parsing.BlockRuleKind.md) · 自定义块级语法规则的内容形态。

## Alder.NativeMarkdown.Core.Parsing.BlockRuleState

[`Alder.NativeMarkdown.Core.Parsing.BlockRuleState`](related/Alder.NativeMarkdown.Core.Parsing.BlockRuleState.md) · 自定义块级语法规则在解析期间持有的状态（由增量引擎跨行传递并在 1 行推测回滚时还原）。

## Alder.NativeMarkdown.Core.Parsing.ComponentContent

[`Alder.NativeMarkdown.Core.Parsing.ComponentContent`](related/Alder.NativeMarkdown.Core.Parsing.ComponentContent.md) · 块级组件内部内容的处理方式。

## Alder.NativeMarkdown.Core.Parsing.ComponentKind

[`Alder.NativeMarkdown.Core.Parsing.ComponentKind`](related/Alder.NativeMarkdown.Core.Parsing.ComponentKind.md) · API

## Alder.NativeMarkdown.Core.Parsing.ComponentSpec

[`Alder.NativeMarkdown.Core.Parsing.ComponentSpec`](related/Alder.NativeMarkdown.Core.Parsing.ComponentSpec.md) · 白名单 HTML 组件的声明。标签名不区分大小写。

## Alder.NativeMarkdown.Core.Parsing.IBlockSyntaxRule

[`Alder.NativeMarkdown.Core.Parsing.IBlockSyntaxRule`](related/Alder.NativeMarkdown.Core.Parsing.IBlockSyntaxRule.md) · 零依赖的自定义块级语法扩展规则：原生接入增量块解析器的开放栈、单行推测回滚、 原样文本缓冲（RawBody）与顶层冻结机制。

## Alder.NativeMarkdown.Core.Parsing.IInlineSyntaxRule

[`Alder.NativeMarkdown.Core.Parsing.IInlineSyntaxRule`](related/Alder.NativeMarkdown.Core.Parsing.IInlineSyntaxRule.md) · 零依赖的自定义行内语法扩展规则：通过 OpeningCharacters 合并进 SIMD 扫描集， 命中时直接向 InlineSyntaxContext 输出。

## Alder.NativeMarkdown.Core.Parsing.InlineSyntaxContext

[`Alder.NativeMarkdown.Core.Parsing.InlineSyntaxContext`](related/Alder.NativeMarkdown.Core.Parsing.InlineSyntaxContext.md) · 自定义行内语法规则的输出上下文：直接向底层 InlineContent 构建器写入文本、对象、链接或递归解析子区间， 无需构造中间 AST 节点。

## Alder.NativeMarkdown.Core.Parsing.MarkdownProfile

[`Alder.NativeMarkdown.Core.Parsing.MarkdownProfile`](related/Alder.NativeMarkdown.Core.Parsing.MarkdownProfile.md) · 一套 Markdown 方言配置：原生增量解析器的方言开关、白名单组件、自定义块/行内语法规则与 remend 处理器。 不可变、线程安全，由 MarkdownProfileBuilder 构建；同一宿主的所有文档通常共用一个实例。

## Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder

[`Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder`](related/Alder.NativeMarkdown.Core.Parsing.MarkdownProfileBuilder.md) · 构建 MarkdownProfile。插件在这里注册方言开关、白名单组件、自定义语法规则与 remend 处理器。

## Alder.NativeMarkdown.Core.Remend.LinkMode

[`Alder.NativeMarkdown.Core.Remend.LinkMode`](related/Alder.NativeMarkdown.Core.Remend.LinkMode.md) · 未完成链接的处理方式。

## Alder.NativeMarkdown.Core.Remend.RemendHandler

[`Alder.NativeMarkdown.Core.Remend.RemendHandler`](related/Alder.NativeMarkdown.Core.Remend.RemendHandler.md) · 自定义修复步骤。Priority 越小越先执行；内置 handler 的优先级在 0–100 之间。

## Alder.NativeMarkdown.Core.Remend.RemendOptions

[`Alder.NativeMarkdown.Core.Remend.RemendOptions`](related/Alder.NativeMarkdown.Core.Remend.RemendOptions.md) · Complete 的配置。除 InlineKatex 外各项默认开启，设为 false 关闭对应补全。

## Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot

[`Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot`](related/Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot.md) · 某一时刻的文档快照：已冻结的块（之后的快照中不再变化）+ 尾部块。 快照不可变，可以跨线程传递；同一 Generation 内，后一快照的前 FrozenCount 个块 与前一快照完全相同（同一对象）。

## Alder.NativeMarkdown.Core.Streaming.StreamingDocument

[`Alder.NativeMarkdown.Core.Streaming.StreamingDocument`](related/Alder.NativeMarkdown.Core.Streaming.StreamingDocument.md) · 流式 Markdown 文档：任意线程调用 Append 追加文本，后台单线程合并解析， 通过 SnapshotReady（在后台线程触发）或 Latest 取得最新快照。

## Alder.NativeMarkdown.UI.Extensions.CitationSource

[`Alder.NativeMarkdown.UI.Extensions.CitationSource`](related/Alder.NativeMarkdown.UI.Extensions.CitationSource.md) · 引用来源（<Citation id="1" /> 悬停卡片显示的内容）。

## Alder.NativeMarkdown.UI.Extensions.CodeBlockOptions

[`Alder.NativeMarkdown.UI.Extensions.CodeBlockOptions`](related/Alder.NativeMarkdown.UI.Extensions.CodeBlockOptions.md) · 代码块的显示选项（CodeBlocks）。

## Alder.NativeMarkdown.UI.Extensions.CodeSaveRequest

[`Alder.NativeMarkdown.UI.Extensions.CodeSaveRequest`](related/Alder.NativeMarkdown.UI.Extensions.CodeSaveRequest.md) · "下载"代码块的请求：建议的文件名与内容。

## Alder.NativeMarkdown.UI.Extensions.DiagramRenderContext

[`Alder.NativeMarkdown.UI.Extensions.DiagramRenderContext`](related/Alder.NativeMarkdown.UI.Extensions.DiagramRenderContext.md) · 图表渲染的环境信息。DiagramBlockView 传入的颜色已经是叠到真实底色上的不透明色； 其它调用方传入的颜色可以带透明度（宿主主题常用半透明的文字 / 填充），渲染器需要不透明色时用 Flatten。

## Alder.NativeMarkdown.UI.Extensions.DiagramResult

[`Alder.NativeMarkdown.UI.Extensions.DiagramResult`](related/Alder.NativeMarkdown.UI.Extensions.DiagramResult.md) · 渲染好的图表，可按任意尺寸绘制。

## Alder.NativeMarkdown.UI.Extensions.DictionarySourceProvider

[`Alder.NativeMarkdown.UI.Extensions.DictionarySourceProvider`](related/Alder.NativeMarkdown.UI.Extensions.DictionarySourceProvider.md) · 基于字典的简单实现。

## Alder.NativeMarkdown.UI.Extensions.HtmlColorMode

[`Alder.NativeMarkdown.UI.Extensions.HtmlColorMode`](related/Alder.NativeMarkdown.UI.Extensions.HtmlColorMode.md) · HTML 颜色（color、background、<font color>）的处理方式。

## Alder.NativeMarkdown.UI.Extensions.IDiagramRenderer

[`Alder.NativeMarkdown.UI.Extensions.IDiagramRenderer`](related/Alder.NativeMarkdown.UI.Extensions.IDiagramRenderer.md) · 代码块图表渲染器（如 Mermaid）。代码块闭合后才会调用；RenderAsync 可在后台线程执行。

## Alder.NativeMarkdown.UI.Extensions.IMathRenderer

[`Alder.NativeMarkdown.UI.Extensions.IMathRenderer`](related/Alder.NativeMarkdown.UI.Extensions.IMathRenderer.md) · 数学公式排版器。Layout 必须线程安全（渲染层可能在后台线程预排版）。

## Alder.NativeMarkdown.UI.Extensions.ISourceProvider

[`Alder.NativeMarkdown.UI.Extensions.ISourceProvider`](related/Alder.NativeMarkdown.UI.Extensions.ISourceProvider.md) · 宿主提供引用来源（例如联网搜索结果）：按引用 id 返回标题、地址、网站名与摘要。 设置在 Sources；只在界面线程调用，应快速返回（结果由宿主预先准备好）。

## Alder.NativeMarkdown.UI.Extensions.LinkDecision

[`Alder.NativeMarkdown.UI.Extensions.LinkDecision`](related/Alder.NativeMarkdown.UI.Extensions.LinkDecision.md) · API

## Alder.NativeMarkdown.UI.Extensions.LinkPolicy

[`Alder.NativeMarkdown.UI.Extensions.LinkPolicy`](related/Alder.NativeMarkdown.UI.Extensions.LinkPolicy.md) · 链接安全策略（Links）：模型输出里的链接可能指向 javascript:、file: 或伪装的地址。默认只允许 https / http / mailto，文内锚点（#…）和相对地址交给宿主。

## Alder.NativeMarkdown.UI.Extensions.MarkdownServices

[`Alder.NativeMarkdown.UI.Extensions.MarkdownServices`](related/Alder.NativeMarkdown.UI.Extensions.MarkdownServices.md) · 渲染扩展的集合：公式、代码高亮、图表、图片。通过可继承的附加属性 ServicesProperty 设置在窗口或任意祖先上，其下所有 Markdown 视图共用。

## Alder.NativeMarkdown.UI.Extensions.MathLayout

[`Alder.NativeMarkdown.UI.Extensions.MathLayout`](related/Alder.NativeMarkdown.UI.Extensions.MathLayout.md) · 与字号无关的公式排版结果（以 em 为单位），可在任意字号、颜色下绘制。不可变、可跨线程共享。

## Alder.NativeMarkdown.UI.Images.DataUriFetcher

[`Alder.NativeMarkdown.UI.Images.DataUriFetcher`](related/Alder.NativeMarkdown.UI.Images.DataUriFetcher.md) · 解析 data:image/*[;base64],... 内联图片，不发起任何请求。

## Alder.NativeMarkdown.UI.Images.FileFetcher

[`Alder.NativeMarkdown.UI.Images.FileFetcher`](related/Alder.NativeMarkdown.UI.Images.FileFetcher.md) · 读取 file: 图片，只允许位于 AllowedFileRoots 之下的文件。 路径先规范化（消除 ..），再逐级解析符号链接，防止越界。

## Alder.NativeMarkdown.UI.Images.HttpsFetcher

[`Alder.NativeMarkdown.UI.Images.HttpsFetcher`](related/Alder.NativeMarkdown.UI.Images.HttpsFetcher.md) · 基于 HttpClient 获取 https（以及策略允许时的 http）图片： 不发送也不保存 Cookie；手动跟随重定向并对每一跳重新检查策略；校验 Content-Type 为 image/*； 边读边检查大小上限；整体超时；支持 If-None-Match / If-Modified-Since 条件请求。

## Alder.NativeMarkdown.UI.Images.IImageEncoder

[`Alder.NativeMarkdown.UI.Images.IImageEncoder`](related/Alder.NativeMarkdown.UI.Images.IImageEncoder.md) · 把解码后的位图编码为可存盘的字节（在线程池上调用，必须线程安全）。

## Alder.NativeMarkdown.UI.Images.IImageFetcher

[`Alder.NativeMarkdown.UI.Images.IImageFetcher`](related/Alder.NativeMarkdown.UI.Images.IImageFetcher.md) · 按协议获取图片原始字节。内置 DataUriFetcher、HttpsFetcher、FileFetcher； 宿主可通过 Fetchers 注册自定义协议（优先于内置实现）。 实现必须线程安全。

## Alder.NativeMarkdown.UI.Images.ISvgRasterizer

[`Alder.NativeMarkdown.UI.Images.ISvgRasterizer`](related/Alder.NativeMarkdown.UI.Images.ISvgRasterizer.md) · 把 SVG 字节栅格化为位图（在线程池上调用，必须线程安全）。

## Alder.NativeMarkdown.UI.Images.ImageCacheHeaders

[`Alder.NativeMarkdown.UI.Images.ImageCacheHeaders`](related/Alder.NativeMarkdown.UI.Images.ImageCacheHeaders.md) · 响应中与缓存相关的头部。

## Alder.NativeMarkdown.UI.Images.ImageDiskCache

[`Alder.NativeMarkdown.UI.Images.ImageDiskCache`](related/Alder.NativeMarkdown.UI.Images.ImageDiskCache.md) · 图片磁盘缓存：原始字节存为 <dir>/<sha256(地址)>.bin，元数据存为同名 .json。 写入先写临时文件再原子改名；读取遇到 IO 冲突时重试，遇到损坏的元数据时删除整对文件， 因此多个进程可以共用同一目录。容量超过上限（默认 512MB）时在后台按最近访问时间做 LRU 清理， 启动时也会清理一次。线程安全。

## Alder.NativeMarkdown.UI.Images.ImageDiskCacheEntry

[`Alder.NativeMarkdown.UI.Images.ImageDiskCacheEntry`](related/Alder.NativeMarkdown.UI.Images.ImageDiskCacheEntry.md) · 磁盘缓存中一张图片的元数据（<sha256>.json）。

## Alder.NativeMarkdown.UI.Images.ImageDiskCacheHit

[`Alder.NativeMarkdown.UI.Images.ImageDiskCacheHit`](related/Alder.NativeMarkdown.UI.Images.ImageDiskCacheHit.md) · 磁盘缓存命中：元数据与原始字节。

## Alder.NativeMarkdown.UI.Images.ImageFetchRequest

[`Alder.NativeMarkdown.UI.Images.ImageFetchRequest`](related/Alder.NativeMarkdown.UI.Images.ImageFetchRequest.md) · 一次获取请求。

## Alder.NativeMarkdown.UI.Images.ImageFetchResult

[`Alder.NativeMarkdown.UI.Images.ImageFetchResult`](related/Alder.NativeMarkdown.UI.Images.ImageFetchResult.md) · 获取结果。

## Alder.NativeMarkdown.UI.Images.ImageFetchStatus

[`Alder.NativeMarkdown.UI.Images.ImageFetchStatus`](related/Alder.NativeMarkdown.UI.Images.ImageFetchStatus.md) · 获取结果状态。

## Alder.NativeMarkdown.UI.Images.ImageLease

[`Alder.NativeMarkdown.UI.Images.ImageLease`](related/Alder.NativeMarkdown.UI.Images.ImageLease.md) · 已解码图片的句柄。持有期间图片不会被淘汰或释放；最后一个句柄释放、且条目已被淘汰时才真正释放图片。 每个句柄只能 Dispose 一次（重复调用无效果）。线程安全。

## Alder.NativeMarkdown.UI.Images.ImageLoadResult

[`Alder.NativeMarkdown.UI.Images.ImageLoadResult`](related/Alder.NativeMarkdown.UI.Images.ImageLoadResult.md) · LoadAsync 的结果。加载成功时持有一个 ImageLease， 调用方用完（视图卸载或换图）后必须释放（释放本结果或其 Lease 均可）。

## Alder.NativeMarkdown.UI.Images.ImageLoadStatus

[`Alder.NativeMarkdown.UI.Images.ImageLoadStatus`](related/Alder.NativeMarkdown.UI.Images.ImageLoadStatus.md) · 加载结果种类。

## Alder.NativeMarkdown.UI.Images.ImageMemoryCache

[`Alder.NativeMarkdown.UI.Images.ImageMemoryCache`](related/Alder.NativeMarkdown.UI.Images.ImageMemoryCache.md) · 已解码图片的内存缓存。键为（规范化地址，解码宽度档位），档位按 256px 向上取整，0 表示原始尺寸。 按解码字节估算（宽 × 高 × 4）做 LRU 淘汰，默认预算 96MB；被句柄引用的条目不会被淘汰。 同时记录原始像素尺寸，以及失败地址的负缓存（默认 5 分钟）。线程安全。

## Alder.NativeMarkdown.UI.Images.ImagePipeline

[`Alder.NativeMarkdown.UI.Images.ImagePipeline`](related/Alder.NativeMarkdown.UI.Images.ImagePipeline.md) · 图片加载管线，每个宿主一份。流程：规范化地址 → 内存缓存 → 合并进行中的同一请求 → 磁盘缓存（新鲜直接用；过期则条件请求重新验证）→ 获取 → 后台解码（按宽度档位缩小）→ 写回两级缓存。 所有公开成员都可以在任意线程调用。

## Alder.NativeMarkdown.UI.Images.ImagePipelineOptions

[`Alder.NativeMarkdown.UI.Images.ImagePipelineOptions`](related/Alder.NativeMarkdown.UI.Images.ImagePipelineOptions.md) · ImagePipeline 的构造选项。

## Alder.NativeMarkdown.UI.Images.ImagePolicy

[`Alder.NativeMarkdown.UI.Images.ImagePolicy`](related/Alder.NativeMarkdown.UI.Images.ImagePolicy.md) · 图片加载策略（宿主可配置，不可变）。默认：https 自动加载，http 禁止，不限制域名， 不允许任何本地目录；单张 20MB、超时 30 秒、最多 5 次重定向。

## Alder.NativeMarkdown.UI.MarkdownStream

[`Alder.NativeMarkdown.UI.MarkdownStream`](related/Alder.NativeMarkdown.UI.MarkdownStream.md) · 一条流式回答：把网络分片经 StreamPacer 平滑后送入 StreamingDocument， 并记录每批文本的显示时间供渐显动画使用。Push / Complete 可在任意线程调用。

## Alder.NativeMarkdown.UI.MarkdownTypography

[`Alder.NativeMarkdown.UI.MarkdownTypography`](related/Alder.NativeMarkdown.UI.MarkdownTypography.md) · Determines how headings, lists and adjacent blocks are laid out.

## Alder.NativeMarkdown.UI.MarkdownView

[`Alder.NativeMarkdown.UI.MarkdownView`](related/Alder.NativeMarkdown.UI.MarkdownView.md) · 渲染单个 Markdown 文档（非虚拟化，高度随内容增长）。设置 Markdown 显示静态文本， 或设置 Stream / Document 显示流式文档。长会话请使用 TranscriptView。

## Alder.NativeMarkdown.UI.Plugins.BlockActionContext

[`Alder.NativeMarkdown.UI.Plugins.BlockActionContext`](related/Alder.NativeMarkdown.UI.Plugins.BlockActionContext.md) · 执行块操作时的上下文。Fence 只有代码块与图表才有。

## Alder.NativeMarkdown.UI.Plugins.BlockActionDescriptor

[`Alder.NativeMarkdown.UI.Plugins.BlockActionDescriptor`](related/Alder.NativeMarkdown.UI.Plugins.BlockActionDescriptor.md) · 块头部操作。AppliesTo 在视图拿到新的渲染上下文、首次显示，或代码块的信息串变化时求值， 不在每次内容更新时求值；它与 Execute 都在界面线程调用。

## Alder.NativeMarkdown.UI.Plugins.BlockActionTargets

[`Alder.NativeMarkdown.UI.Plugins.BlockActionTargets`](related/Alder.NativeMarkdown.UI.Plugins.BlockActionTargets.md) · 块操作出现在哪类块的头部。

## Alder.NativeMarkdown.UI.Plugins.BlockComponentOptions

[`Alder.NativeMarkdown.UI.Plugins.BlockComponentOptions`](related/Alder.NativeMarkdown.UI.Plugins.BlockComponentOptions.md) · AddBlockComponent 的选项。

## Alder.NativeMarkdown.UI.Plugins.BlockStateStore

[`Alder.NativeMarkdown.UI.Plugins.BlockStateStore`](related/Alder.NativeMarkdown.UI.Plugins.BlockStateStore.md) · 块级界面状态（展开 / 折叠、换行、图表与源码切换、滚动位置等），按 (顶层块 key, 状态名) 保存。 每个文档一份，独立于视图：视图被虚拟化回收后再出现、或样式变化重建视图时，状态得以保留。 源码只追加，块 key（源码起点）稳定；宿主整篇替换文本（MarkdownView.RefreshMarkdown）时由 Remap 搬到新 key。只在界面线程访问。

## Alder.NativeMarkdown.UI.Plugins.BuiltInComponentsPlugin

[`Alder.NativeMarkdown.UI.Plugins.BuiltInComponentsPlugin`](related/Alder.NativeMarkdown.UI.Plugins.BuiltInComponentsPlugin.md) · 内置组件（总是启用）：<details>/<summary> 与 <think> 折叠块、<Citation /> 引用标签、 <cite> 引用文字。kbd / sub / sup / mark / u 在解析时直接映射为样式，img 映射为图片。 宿主可以注册同名组件覆盖这些默认实现。

## Alder.NativeMarkdown.UI.Plugins.CodeFenceInfo

[`Alder.NativeMarkdown.UI.Plugins.CodeFenceInfo`](related/Alder.NativeMarkdown.UI.Plugins.CodeFenceInfo.md) · 代码围栏信息串解析结果：```cs src/App.cs#L10-20。

## Alder.NativeMarkdown.UI.Plugins.CollapsibleBlockView

[`Alder.NativeMarkdown.UI.Plugins.CollapsibleBlockView`](related/Alder.NativeMarkdown.UI.Plugins.CollapsibleBlockView.md) · 可折叠块：<details>（标题取 <summary>）与 <think>（标题取 title 属性，默认 "Thinking"）。 展开状态保存在 BlockStateStore（视图回收后保留）；默认折叠，可用 open 属性默认展开。

## Alder.NativeMarkdown.UI.Plugins.ComponentContainerView

[`Alder.NativeMarkdown.UI.Plugins.ComponentContainerView`](related/Alder.NativeMarkdown.UI.Plugins.ComponentContainerView.md) · 未注册视图的块级组件：按普通容器显示其内容。

## Alder.NativeMarkdown.UI.Plugins.ComponentTextCollector

[`Alder.NativeMarkdown.UI.Plugins.ComponentTextCollector`](related/Alder.NativeMarkdown.UI.Plugins.ComponentTextCollector.md) · 块级组件的复制 / 选区 / 搜索文本：按阅读顺序把片段交给 text。 片段的个数与顺序必须与组件视图在 OnUpdate 里消耗片段号（ref segment）的顺序完全一致。 在界面线程调用；只读模型，不要有副作用。

## Alder.NativeMarkdown.UI.Plugins.ComponentTextContext

[`Alder.NativeMarkdown.UI.Plugins.ComponentTextContext`](related/Alder.NativeMarkdown.UI.Plugins.ComponentTextContext.md) · 组件文本的收集器。

## Alder.NativeMarkdown.UI.Plugins.IInlineComponentRenderer

[`Alder.NativeMarkdown.UI.Plugins.IInlineComponentRenderer`](related/Alder.NativeMarkdown.UI.Plugins.IInlineComponentRenderer.md) · 行内组件渲染器。

## Alder.NativeMarkdown.UI.Plugins.IMarkdownPlugin

[`Alder.NativeMarkdown.UI.Plugins.IMarkdownPlugin`](related/Alder.NativeMarkdown.UI.Plugins.IMarkdownPlugin.md) · Markdown 插件：在 Configure 中注册语法（白名单组件、方言开关、自定义语法规则、remend 处理器）、渲染（块组件视图、 行内组件、代码围栏视图）与交互（代码块头部操作）。插件只通过委托与工厂注册，NativeAOT 安全。

## Alder.NativeMarkdown.UI.Plugins.InlineComponentContext

[`Alder.NativeMarkdown.UI.Plugins.InlineComponentContext`](related/Alder.NativeMarkdown.UI.Plugins.InlineComponentContext.md) · 创建行内组件绘制对象时的上下文。

## Alder.NativeMarkdown.UI.Plugins.InlineComponentStyle

[`Alder.NativeMarkdown.UI.Plugins.InlineComponentStyle`](related/Alder.NativeMarkdown.UI.Plugins.InlineComponentStyle.md) · 成对行内组件的样式覆盖。

## Alder.NativeMarkdown.UI.Plugins.MarkdownPluginBuilder

[`Alder.NativeMarkdown.UI.Plugins.MarkdownPluginBuilder`](related/Alder.NativeMarkdown.UI.Plugins.MarkdownPluginBuilder.md) · 插件注册入口。

## Alder.NativeMarkdown.UI.Plugins.PluginDiagnostic

[`Alder.NativeMarkdown.UI.Plugins.PluginDiagnostic`](related/Alder.NativeMarkdown.UI.Plugins.PluginDiagnostic.md) · 插件系统的诊断信息。

## Alder.NativeMarkdown.UI.Plugins.PluginDiagnosticKind

[`Alder.NativeMarkdown.UI.Plugins.PluginDiagnosticKind`](related/Alder.NativeMarkdown.UI.Plugins.PluginDiagnosticKind.md) · API

## Alder.NativeMarkdown.UI.Plugins.PluginRegistry

[`Alder.NativeMarkdown.UI.Plugins.PluginRegistry`](related/Alder.NativeMarkdown.UI.Plugins.PluginRegistry.md) · 汇总后的插件注册表（不可变）：渲染层据此分派；Profile 供文档解析使用。

## Alder.NativeMarkdown.UI.Rendering.AlertBlockView

[`Alder.NativeMarkdown.UI.Rendering.AlertBlockView`](related/Alder.NativeMarkdown.UI.Rendering.AlertBlockView.md) · GitHub 提示块：彩色竖线 + 标题。

## Alder.NativeMarkdown.UI.Rendering.BlockOverlay

[`Alder.NativeMarkdown.UI.Rendering.BlockOverlay`](related/Alder.NativeMarkdown.UI.Rendering.BlockOverlay.md) · 全屏查看一个块（表格等）：显示在窗口覆盖层上，按内容自然宽度排版（不超过窗口），滚轮纵向滚动、Shift+滚轮横向滚动， Esc 或点击背景关闭。副本使用独立的选区，不影响文档中的选区。不依赖宿主主题模板。

## Alder.NativeMarkdown.UI.Rendering.BlockView

[`Alder.NativeMarkdown.UI.Rendering.BlockView`](related/Alder.NativeMarkdown.UI.Rendering.BlockView.md) · 块视图基类。视图按块模型更新自身；同类型的新模型复用同一个视图（流式中尾部块每帧更新）。 文本片段编号在构建时按阅读顺序分配，必须与 BlockText 的遍历顺序一致。

## Alder.NativeMarkdown.UI.Rendering.CodeBlockView

[`Alder.NativeMarkdown.UI.Rendering.CodeBlockView`](related/Alder.NativeMarkdown.UI.Rendering.CodeBlockView.md) · 代码块：头部（语言 / 路径、插件操作、换行切换、复制）+ 代码区。代码按行排版并缓存； 切行与增量高亮放在块共享状态 CodeBlockState 中，回收后重建或分段显示都不重复计算。 会话视图中的超长代码会拆成多段（SetChunk），只有第一段显示头部，所有分段共用一个选区片段。

## Alder.NativeMarkdown.UI.Rendering.CodeTextView

[`Alder.NativeMarkdown.UI.Rendering.CodeTextView`](related/Alder.NativeMarkdown.UI.Rendering.CodeTextView.md) · 代码文本：等宽、逐行排版并缓存，支持不换行时的横向滚动。可只显示一个行窗口（长代码分段）， 偏移始终是整个代码块中的全局偏移，因此各分段共用一个选区片段。

## Alder.NativeMarkdown.UI.Rendering.ComponentClickedEventArgs

[`Alder.NativeMarkdown.UI.Rendering.ComponentClickedEventArgs`](related/Alder.NativeMarkdown.UI.Rendering.ComponentClickedEventArgs.md) · API

## Alder.NativeMarkdown.UI.Rendering.ContainerBlockView

[`Alder.NativeMarkdown.UI.Rendering.ContainerBlockView`](related/Alder.NativeMarkdown.UI.Rendering.ContainerBlockView.md) · ::: 自定义容器：带标题的边框盒。

## Alder.NativeMarkdown.UI.Rendering.DefinitionBodyView

[`Alder.NativeMarkdown.UI.Rendering.DefinitionBodyView`](related/Alder.NativeMarkdown.UI.Rendering.DefinitionBodyView.md) · API

## Alder.NativeMarkdown.UI.Rendering.DefinitionListBlockView

[`Alder.NativeMarkdown.UI.Rendering.DefinitionListBlockView`](related/Alder.NativeMarkdown.UI.Rendering.DefinitionListBlockView.md) · 定义列表：术语加粗，释义缩进。

## Alder.NativeMarkdown.UI.Rendering.DiagramBlockView

[`Alder.NativeMarkdown.UI.Rendering.DiagramBlockView`](related/Alder.NativeMarkdown.UI.Rendering.DiagramBlockView.md) · 图表代码块（如 Mermaid）：代码块闭合后在后台渲染；渲染完成前和失败时显示源码。 头部可在"图表 / 源码"之间切换。渲染结果按 (语言, 代码, 明暗, 实际用到的颜色与字体) 缓存，视图回收后再出现不会重复渲染。

## Alder.NativeMarkdown.UI.Rendering.DiffBlockView

[`Alder.NativeMarkdown.UI.Rendering.DiffBlockView`](related/Alder.NativeMarkdown.UI.Rendering.DiffBlockView.md) · ```diff / ```patch 代码块：解析 unified diff，按文件显示标题与增删统计、区段头、行号、增删背景与行内改动， 支持统一 / 并排两种视图（头部切换，保存在块状态中；宽度不足时并排视图退回统一视图），按文件扩展名语法着色。 整块是一个选区片段，文本为原始 diff；每个显示单元格映射回原始行，复制得到的就是 diff 源码。

## Alder.NativeMarkdown.UI.Rendering.DiffBodyView

[`Alder.NativeMarkdown.UI.Rendering.DiffBodyView`](related/Alder.NativeMarkdown.UI.Rendering.DiffBodyView.md) · diff 的正文：文件标题、区段头与代码行；两种视图共用，负责命中测试与选区绘制。

## Alder.NativeMarkdown.UI.Rendering.DiffViewMode

[`Alder.NativeMarkdown.UI.Rendering.DiffViewMode`](related/Alder.NativeMarkdown.UI.Rendering.DiffViewMode.md) · diff 的显示方式。

## Alder.NativeMarkdown.UI.Rendering.FootnotesBlockView

[`Alder.NativeMarkdown.UI.Rendering.FootnotesBlockView`](related/Alder.NativeMarkdown.UI.Rendering.FootnotesBlockView.md) · 文末脚注：分隔线 + 编号列表。

## Alder.NativeMarkdown.UI.Rendering.HtmlBoxBlockView

[`Alder.NativeMarkdown.UI.Rendering.HtmlBoxBlockView`](related/Alder.NativeMarkdown.UI.Rendering.HtmlBoxBlockView.md) · 由 HTML 转换来的盒子（div、p、center、section 等）：外边距、边框、内边距、背景、圆角与宽度由自身处理， 文字样式（颜色、字号、粗细、对齐）通过渲染上下文传给其中所有块。设置了宽度且外层居中 / 右对齐时，盒子本身随之对齐。

## Alder.NativeMarkdown.UI.Rendering.ImageClickedEventArgs

[`Alder.NativeMarkdown.UI.Rendering.ImageClickedEventArgs`](related/Alder.NativeMarkdown.UI.Rendering.ImageClickedEventArgs.md) · API

## Alder.NativeMarkdown.UI.Rendering.ImageViewer

[`Alder.NativeMarkdown.UI.Rendering.ImageViewer`](related/Alder.NativeMarkdown.UI.Rendering.ImageViewer.md) · 全屏图片查看：显示在窗口的覆盖层上，初始按窗口大小适配；滚轮缩放（以指针为中心）、拖动平移、 双击在适配与 100% 之间切换，Esc 或点击背景关闭。不依赖宿主主题模板。

## Alder.NativeMarkdown.UI.Rendering.LinkClickedEventArgs

[`Alder.NativeMarkdown.UI.Rendering.LinkClickedEventArgs`](related/Alder.NativeMarkdown.UI.Rendering.LinkClickedEventArgs.md) · API

## Alder.NativeMarkdown.UI.Rendering.LinkHoveredEventArgs

[`Alder.NativeMarkdown.UI.Rendering.LinkHoveredEventArgs`](related/Alder.NativeMarkdown.UI.Rendering.LinkHoveredEventArgs.md) · 指针进入 / 离开链接。离开时 Url 为 null。宿主可在状态栏显示真实地址。

## Alder.NativeMarkdown.UI.Rendering.ListBlockView

[`Alder.NativeMarkdown.UI.Rendering.ListBlockView`](related/Alder.NativeMarkdown.UI.Rendering.ListBlockView.md) · 有序 / 无序 / 任务列表。

## Alder.NativeMarkdown.UI.Rendering.ListItemBlockView

[`Alder.NativeMarkdown.UI.Rendering.ListItemBlockView`](related/Alder.NativeMarkdown.UI.Rendering.ListItemBlockView.md) · 列表项：左侧绘制项目符号 / 序号 / 复选框，右侧是子块。 上下文带有 TaskToggle 时任务项的复选框可交互（点击、聚焦后按空格或回车）， 只是向宿主发出"请求"，视图自己的勾选状态仍然只由快照决定。

## Alder.NativeMarkdown.UI.Rendering.MarkdownStyle

[`Alder.NativeMarkdown.UI.Rendering.MarkdownStyle`](related/Alder.NativeMarkdown.UI.Rendering.MarkdownStyle.md) · 一次性解析出的不可变样式快照。块视图只读取这个对象，不在每个文本片段上查找资源。 主题或资源变化时由宿主控件重新解析并下发。

## Alder.NativeMarkdown.UI.Rendering.MathBlockView

[`Alder.NativeMarkdown.UI.Rendering.MathBlockView`](related/Alder.NativeMarkdown.UI.Rendering.MathBlockView.md) · 块级公式：居中绘制。流式中公式未写完、暂时无法排版时保留上一次成功的结果， 从未成功过则显示源码。过宽时等比缩小（最小 60%）。

## Alder.NativeMarkdown.UI.Rendering.QuoteBlockView

[`Alder.NativeMarkdown.UI.Rendering.QuoteBlockView`](related/Alder.NativeMarkdown.UI.Rendering.QuoteBlockView.md) · 引用：左侧竖线。

## Alder.NativeMarkdown.UI.Rendering.RenderContext

[`Alder.NativeMarkdown.UI.Rendering.RenderContext`](related/Alder.NativeMarkdown.UI.Rendering.RenderContext.md) · 一个文档的渲染上下文：样式、扩展服务、选区、流式状态。同一文档的所有块视图共享一个实例； 样式或服务变化时宿主替换为新实例并通知视图刷新。

## Alder.NativeMarkdown.UI.Rendering.SegmentLayout

[`Alder.NativeMarkdown.UI.Rendering.SegmentLayout`](related/Alder.NativeMarkdown.UI.Rendering.SegmentLayout.md) · 文本片段的逐行排版：与 TextLayout 结果相同（行高、对齐、空行、命中测试），但可以从任意行重新排版。 流式追加时只从差异点所在行的前一行开始重新整形、断行，之前的行（及其已录制的绘制内容）保持不变。

## Alder.NativeMarkdown.UI.Rendering.StackBlockView

[`Alder.NativeMarkdown.UI.Rendering.StackBlockView`](related/Alder.NativeMarkdown.UI.Rendering.StackBlockView.md) · 纵向排列子块的容器视图（引用、提示块、列表项、脚注等）。子视图按位置复用：类型相同则更新，否则替换。

## Alder.NativeMarkdown.UI.Rendering.StreamingState

[`Alder.NativeMarkdown.UI.Rendering.StreamingState`](related/Alder.NativeMarkdown.UI.Rendering.StreamingState.md) · 文档的流式显示状态：是否仍在流式输出（显示光标）、最近显示的字符何时出现（渐显）。 由 MarkdownStream 更新，由文档末尾的文本片段读取。

## Alder.NativeMarkdown.UI.Rendering.TableBlockView

[`Alder.NativeMarkdown.UI.Rendering.TableBlockView`](related/Alder.NativeMarkdown.UI.Rendering.TableBlockView.md) · 表格：自定义布局（不使用 Grid，流式追加行时不会触发 Grid 的测量问题）。 列宽取各列自然宽度，超出可用宽度时按比例收缩并换行，仍放不下时允许横向滚动。 悬停时在表格边框上方（网格外）显示「复制为 Markdown」，需要时还有全屏。按钮不进单元格，避免被表头文字盖住。

## Alder.NativeMarkdown.UI.Rendering.TextBlockView

[`Alder.NativeMarkdown.UI.Rendering.TextBlockView`](related/Alder.NativeMarkdown.UI.Rendering.TextBlockView.md) · 段落、标题、HTML 块：一个文本片段。

## Alder.NativeMarkdown.UI.Rendering.TextSegmentView

[`Alder.NativeMarkdown.UI.Rendering.TextSegmentView`](related/Alder.NativeMarkdown.UI.Rendering.TextSegmentView.md) · 一个文本片段（段落、标题、表格单元格等）：用一个 TextLayout 自绘， 行内样式通过自定义 ITextSource 提供，公式 / 图片 / 复选框以 DrawableTextRun 嵌入。 选区高亮只绘制矩形，不触发重新排版。

## Alder.NativeMarkdown.UI.Rendering.ThematicBreakBlockView

[`Alder.NativeMarkdown.UI.Rendering.ThematicBreakBlockView`](related/Alder.NativeMarkdown.UI.Rendering.ThematicBreakBlockView.md) · 分隔线。

## Alder.NativeMarkdown.UI.Selection.AnchorRestoreStatus

[`Alder.NativeMarkdown.UI.Selection.AnchorRestoreStatus`](related/Alder.NativeMarkdown.UI.Selection.AnchorRestoreStatus.md) · API

## Alder.NativeMarkdown.UI.Selection.ISelectableSegment

[`Alder.NativeMarkdown.UI.Selection.ISelectableSegment`](related/Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md) · 可参与选区的文本片段视图（段落文本、代码文本、公式源码等）。

## Alder.NativeMarkdown.UI.Selection.ISelectionHost

[`Alder.NativeMarkdown.UI.Selection.ISelectionHost`](related/Alder.NativeMarkdown.UI.Selection.ISelectionHost.md) · 选区宿主：提供已实例化的文本片段、各文档的快照与源码。

## Alder.NativeMarkdown.UI.Selection.MarkdownMenuCommand

[`Alder.NativeMarkdown.UI.Selection.MarkdownMenuCommand`](related/Alder.NativeMarkdown.UI.Selection.MarkdownMenuCommand.md) · 右键菜单的命令。

## Alder.NativeMarkdown.UI.Selection.OutlineItem

[`Alder.NativeMarkdown.UI.Selection.OutlineItem`](related/Alder.NativeMarkdown.UI.Selection.OutlineItem.md) · 目录中的一项：标题所在位置（可直接交给 ScrollToPoint）、级别、文字与锚点 id。

## Alder.NativeMarkdown.UI.Selection.ReadingAnchor

[`Alder.NativeMarkdown.UI.Selection.ReadingAnchor`](related/Alder.NativeMarkdown.UI.Selection.ReadingAnchor.md) · 阅读锚点：重新排版（宽度、字体、主题变化）后回到同一处阅读位置所需的信息。 位置以文本坐标记录（BlockKey 是块的源码起始偏移），所以内容重新折行后仍然指向同一个字； Displacement 是该位置相对可视区域顶部的像素位移。

## Alder.NativeMarkdown.UI.Selection.SearchModel

[`Alder.NativeMarkdown.UI.Selection.SearchModel`](related/Alder.NativeMarkdown.UI.Selection.SearchModel.md) · 在文档 / 会话中查找文字。在块模型上按片段搜索（与视图无关，被虚拟化移出屏幕的内容也能找到； 会话中尚未解析的按需条目会被解析），结果以选区坐标表示，由视图绘制高亮。 Next / Previous 移动当前结果并滚动到它。

## Alder.NativeMarkdown.UI.Selection.SegmentKey

[`Alder.NativeMarkdown.UI.Selection.SegmentKey`](related/Alder.NativeMarkdown.UI.Selection.SegmentKey.md) · 一个文本片段的身份。

## Alder.NativeMarkdown.UI.Selection.SelectionController

[`Alder.NativeMarkdown.UI.Selection.SelectionController`](related/Alder.NativeMarkdown.UI.Selection.SelectionController.md) · 处理鼠标选择（单击定位、拖拽、双击选词、三击选段、Shift 扩展）与复制。 选区坐标与视图无关，复制时从块模型取文本，所以被虚拟化移出屏幕的块也能复制。

## Alder.NativeMarkdown.UI.Selection.SelectionModel

[`Alder.NativeMarkdown.UI.Selection.SelectionModel`](related/Alder.NativeMarkdown.UI.Selection.SelectionModel.md) · 跨块、跨消息的选区。只记录两个 TextPoint，与哪些视图已实例化无关， 因此被虚拟化移出屏幕的块仍然在选区内，复制时从块模型取文本。

## Alder.NativeMarkdown.UI.Selection.SourceNavigationResult

[`Alder.NativeMarkdown.UI.Selection.SourceNavigationResult`](related/Alder.NativeMarkdown.UI.Selection.SourceNavigationResult.md) · API

## Alder.NativeMarkdown.UI.Selection.SourceNavigationStatus

[`Alder.NativeMarkdown.UI.Selection.SourceNavigationStatus`](related/Alder.NativeMarkdown.UI.Selection.SourceNavigationStatus.md) · API

## Alder.NativeMarkdown.UI.Selection.SourcePrecision

[`Alder.NativeMarkdown.UI.Selection.SourcePrecision`](related/Alder.NativeMarkdown.UI.Selection.SourcePrecision.md) · 源码位置与渲染位置的对应精度。目前只有块级：不细分到块内的行或字符。

## Alder.NativeMarkdown.UI.Selection.SourceTarget

[`Alder.NativeMarkdown.UI.Selection.SourceTarget`](related/Alder.NativeMarkdown.UI.Selection.SourceTarget.md) · 源码偏移解析出的渲染位置：Point 可直接交给 ScrollToPoint； Range 是命中块（容器内取最深的块）的源码区间。

## Alder.NativeMarkdown.UI.Selection.TextPoint

[`Alder.NativeMarkdown.UI.Selection.TextPoint`](related/Alder.NativeMarkdown.UI.Selection.TextPoint.md) · 选区中的一个位置：第几个文档（会话中的消息序号）、顶层块的 key（源码起始偏移）、 块内第几个文本片段、片段内的字符偏移。按字典序比较即为阅读顺序。 源码只追加，所以这些坐标在流式重解析之间保持有效。

## Alder.NativeMarkdown.UI.TaskToggleRequestedEventArgs

[`Alder.NativeMarkdown.UI.TaskToggleRequestedEventArgs`](related/Alder.NativeMarkdown.UI.TaskToggleRequestedEventArgs.md) · 宿主启用任务交互（IsTaskInteractionEnabled）后，用户点击或用键盘激活任务复选框时发出的请求。 StreamMark 不会写文件，也不会改动快照：宿主自行决定接受或拒绝，接受就修改自己的原文 （并记入撤销栈、保存），再把新文本交给视图；拒绝则什么都不用做，视图的勾选状态不会变。

## Alder.NativeMarkdown.UI.Transcript.ContentEntry

[`Alder.NativeMarkdown.UI.Transcript.ContentEntry`](related/Alder.NativeMarkdown.UI.Transcript.ContentEntry.md) · 宿主提供的任意内容（用户消息气泡、工具调用卡片、推理过程折叠块等）。 Content 是控件时直接使用；否则通过数据模板构建。整条内容作为一行虚拟化。

## Alder.NativeMarkdown.UI.Transcript.MarkdownEntry

[`Alder.NativeMarkdown.UI.Transcript.MarkdownEntry`](related/Alder.NativeMarkdown.UI.Transcript.MarkdownEntry.md) · 一条 Markdown 消息（静态或流式）。每个顶层块成为会话面板中的一行，可独立虚拟化。

## Alder.NativeMarkdown.UI.Transcript.TranscriptEntry

[`Alder.NativeMarkdown.UI.Transcript.TranscriptEntry`](related/Alder.NativeMarkdown.UI.Transcript.TranscriptEntry.md) · 会话中的一条内容。

## Alder.NativeMarkdown.UI.Transcript.TranscriptPanel

[`Alder.NativeMarkdown.UI.Transcript.TranscriptPanel`](related/Alder.NativeMarkdown.UI.Transcript.TranscriptPanel.md) · 会话面板：把所有消息摊平成行（每个 Markdown 顶层块一行，每个宿主内容一行），只实例化视口附近的行。

## Alder.NativeMarkdown.UI.Transcript.TranscriptView

[`Alder.NativeMarkdown.UI.Transcript.TranscriptView`](related/Alder.NativeMarkdown.UI.Transcript.TranscriptView.md) · 长会话视图：滚动容器 + TranscriptPanel。沿用宿主主题中 ScrollViewer 的模板。 向 Entries 添加 MarkdownEntry / ContentEntry 即可。
