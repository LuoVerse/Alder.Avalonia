# AI conversations, tools, and documents

**English** · [简体中文](chat-and-documents.zh-CN.md) · [Scenario overview](../SCENARIOS.md)

Choose a layout based on whether users are reading a document, composing messages, or following an active run. The host owns network requests, storage, cancellation, retries, approvals, and file access.

## Conversation layout and input

| User task | Recommended controls and when to use them | Gallery examples |
| --- | --- | --- |
| Build a conversation with history and a composer | Put `AlderChatListView` in a history pane when users switch conversations. Place `AlderChatConversation` in a bounded transcript viewport and `AlderPromptInput` in a separate bottom row. Preserve conversation IDs in the host. | [Chat List View](../../samples/Alder.Avalonia.Gallery/Views/ChatListViewExample.axaml) · [Chat Conversation](../../samples/Alder.Avalonia.Gallery/Views/ChatConversationExample.axaml) · [Prompt Input](../../samples/Alder.Avalonia.Gallery/Views/PromptInputExample.axaml) |
| Display author, message content, and actions | Use `AlderChatMessage` for styled message content and `AlderChatMessageActions` for actions owned by that message. Pass the message ID or record as command context. | [Chat Message](../../samples/Alder.Avalonia.Gallery/Views/ChatMessageExample.axaml) · [Chat Message Actions](../../samples/Alder.Avalonia.Gallery/Views/ChatMessageActionsExample.axaml) |
| Offer starter prompts or let users choose a model | Use `AlderPromptSuggestion` for reusable suggestions and `AlderModelSelector` for model and effort choices. Decide whether activating a suggestion fills the draft or submits it. Restore model selection by ID. | [Prompt Suggestion](../../samples/Alder.Avalonia.Gallery/Views/PromptSuggestionExample.axaml) · [Model Selector](../../samples/Alder.Avalonia.Gallery/Views/ModelSelectorExample.axaml) |
| Present user files or cited sources | Use `AlderChatAttachment` for file references and `AlderChatSource` for citations with a title and destination. Use a file picker or `AlderDropZone` to acquire files and handle file operations in the host. | [Chat Attachment](../../samples/Alder.Avalonia.Gallery/Views/ChatAttachmentExample.axaml) · [Chat Source](../../samples/Alder.Avalonia.Gallery/Views/ChatSourceExample.axaml) |

## Run states and document content

| User task | Recommended controls and when to use them | Gallery examples |
| --- | --- | --- |
| Show that a reply is starting or streaming | Use `AlderChatLoader` while waiting for the first content. Use the transcript or `AlderMarkdown` for streamed content, and bind `AlderPromptInput.IsRunning` and its stop command to the actual request. | [Chat Loader](../../samples/Alder.Avalonia.Gallery/Views/ChatLoaderExample.axaml) · [Chat Conversation](../../samples/Alder.Avalonia.Gallery/Views/ChatConversationExample.axaml) · [Markdown](../../samples/Alder.Avalonia.Gallery/Views/MarkdownExample.axaml) |
| Show tool execution and require user approval | Use `AlderChatTool` for tool status, arguments, and results. Use `AlderApprovalCard` when the user must choose whether work may proceed. The application records and enforces the decision. | [Chat Tool](../../samples/Alder.Avalonia.Gallery/Views/ChatToolExample.axaml) · [Approval Card](../../samples/Alder.Avalonia.Gallery/Views/ApprovalCardExample.axaml) |
| Display a run summary or a sequence of observable steps | Use `AlderReasoning` for a user-facing summary and `AlderChainOfThought` for a sequence of observable steps, such as retrieval or tool calls. Map these controls from the records the host exposes to the user. | [Reasoning](../../samples/Alder.Avalonia.Gallery/Views/ReasoningExample.axaml) · [Chain Of Thought](../../samples/Alder.Avalonia.Gallery/Views/ChainOfThoughtExample.axaml) |
| Preview a document or edit rich text | Use `AlderMarkdown` to render read-only or streaming Markdown and `AlderCodeBlock` for standalone code. Use `AlderRichTextEditor` when users need editable formatting and durable document state. | [Markdown](../../samples/Alder.Avalonia.Gallery/Views/MarkdownExample.axaml) · [Code Block](../../samples/Alder.Avalonia.Gallery/Views/CodeBlockExample.axaml) · [Rich Text Editor](../../samples/Alder.Avalonia.Gallery/Views/RichTextEditorExample.axaml) |

[Chat and Markdown integration guide](../guides/chat-and-markdown.md) · [Rich text editing guide](../guides/rich-text-editor.md) · [Versioned setup for coding agents](../AI-USAGE.md#match-the-projects-reference)
