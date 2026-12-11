# AI 对话、工具与文档

[English](chat-and-documents.md) · **简体中文** · [场景总览](../SCENARIOS.zh-CN.md)

根据用户是在阅读文档、撰写消息，还是跟踪运行来搭建界面。网络请求、保存、取消、重试、审批和文件访问由宿主管理。

## 对话布局与输入

| 我想做什么 | 首选控件与使用条件 | Gallery 示例 |
| --- | --- | --- |
| 搭建带历史记录和输入区的会话页 | 切换历史会话时用 `AlderChatListView`。将 `AlderChatConversation` 放入有限高度的消息区，把 `AlderPromptInput` 放进独立底部行。宿主保存会话 ID。 | [Chat List View](../../samples/Alder.Avalonia.Gallery/Views/ChatListViewExample.axaml) · [Chat Conversation](../../samples/Alder.Avalonia.Gallery/Views/ChatConversationExample.axaml) · [Prompt Input](../../samples/Alder.Avalonia.Gallery/Views/PromptInputExample.axaml) |
| 呈现发送者、消息内容与操作 | 用 `AlderChatMessage` 呈现消息内容，用 `AlderChatMessageActions` 放所属消息的操作。将消息 ID 或记录作为命令上下文。 | [Chat Message](../../samples/Alder.Avalonia.Gallery/Views/ChatMessageExample.axaml) · [Chat Message Actions](../../samples/Alder.Avalonia.Gallery/Views/ChatMessageActionsExample.axaml) |
| 提供起始提示或允许切换模型 | 可重复使用的建议用 `AlderPromptSuggestion`，模型和推理级别用 `AlderModelSelector`。明确点击建议后填入草稿还是提交。按模型 ID 恢复选择。 | [Prompt Suggestion](../../samples/Alder.Avalonia.Gallery/Views/PromptSuggestionExample.axaml) · [Model Selector](../../samples/Alder.Avalonia.Gallery/Views/ModelSelectorExample.axaml) |
| 显示用户附件或已引用来源 | 文件引用用 `AlderChatAttachment`，带标题和跳转目标的引用来源用 `AlderChatSource`。用文件选择器或 `AlderDropZone` 接收文件，宿主管理文件操作。 | [Chat Attachment](../../samples/Alder.Avalonia.Gallery/Views/ChatAttachmentExample.axaml) · [Chat Source](../../samples/Alder.Avalonia.Gallery/Views/ChatSourceExample.axaml) |

## 运行状态与文档内容

| 我想做什么 | 首选控件与使用条件 | Gallery 示例 |
| --- | --- | --- |
| 显示回复等待与流式输出 | 首段内容返回前用 `AlderChatLoader`。流式内容进入消息区或 `AlderMarkdown`。用实际请求状态驱动 `AlderPromptInput.IsRunning` 与停止命令。 | [Chat Loader](../../samples/Alder.Avalonia.Gallery/Views/ChatLoaderExample.axaml) · [Chat Conversation](../../samples/Alder.Avalonia.Gallery/Views/ChatConversationExample.axaml) · [Markdown](../../samples/Alder.Avalonia.Gallery/Views/MarkdownExample.axaml) |
| 展示工具执行并让用户作出审批 | 工具状态、参数和结果用 `AlderChatTool`。必须等待用户决定时用 `AlderApprovalCard`。决定由应用记录并执行。 | [Chat Tool](../../samples/Alder.Avalonia.Gallery/Views/ChatToolExample.axaml) · [Approval Card](../../samples/Alder.Avalonia.Gallery/Views/ApprovalCardExample.axaml) |
| 显示运行摘要或用户可见的步骤 | 用户可见的摘要用 `AlderReasoning`。检索、工具调用等可观察步骤用 `AlderChainOfThought`。从宿主允许展示的记录生成界面。 | [Reasoning](../../samples/Alder.Avalonia.Gallery/Views/ReasoningExample.axaml) · [Chain Of Thought](../../samples/Alder.Avalonia.Gallery/Views/ChainOfThoughtExample.axaml) |
| 预览文档或编辑富文本 | 只读或流式 Markdown 用 `AlderMarkdown`，独立代码段用 `AlderCodeBlock`。需要编辑格式并保存文档状态时用 `AlderRichTextEditor`。 | [Markdown](../../samples/Alder.Avalonia.Gallery/Views/MarkdownExample.axaml) · [Code Block](../../samples/Alder.Avalonia.Gallery/Views/CodeBlockExample.axaml) · [Rich Text Editor](../../samples/Alder.Avalonia.Gallery/Views/RichTextEditorExample.axaml) |

[对话与 Markdown 接入指南](../guides/chat-and-markdown.zh-CN.md) · [富文本编辑指南](../guides/rich-text-editor.zh-CN.md) · [为编码 Agent 查找匹配版本文档](../AI-USAGE.zh-CN.md#按项目实际引用查文档)
