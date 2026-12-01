# Alder.NativeMarkdown.UI.Transcript.MarkdownEntry

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Transcript`

一条 Markdown 消息（静态或流式）。每个顶层块成为会话面板中的一行，可独立虚拟化。

**Base type / 基类** [`Alder.NativeMarkdown.UI.Transcript.TranscriptEntry`](Alder.NativeMarkdown.UI.Transcript.TranscriptEntry.md)

## Properties / 属性

- `string? DeferredText` 尚未解析时的原文；已解析时为 null。
- [`Alder.NativeMarkdown.Core.Streaming.StreamingDocument Document`](Alder.NativeMarkdown.Core.Streaming.StreamingDocument.md)
- `bool IsParsed` 是否已解析（非按需创建的条目始终为 true）。
- [`Alder.NativeMarkdown.UI.Rendering.StreamingState? State`](Alder.NativeMarkdown.UI.Rendering.StreamingState.md)
- [`Alder.NativeMarkdown.UI.MarkdownStream? Stream`](Alder.NativeMarkdown.UI.MarkdownStream.md) 流式消息的节奏控制器（会话面板把显示帧来源交给它）。
- `object? Tag` 宿主附加的数据（例如消息 ID）。

## Methods and constructors / 方法与构造器

- `new MarkdownEntry(Alder.NativeMarkdown.Core.Streaming.StreamingDocument document, Alder.NativeMarkdown.UI.Rendering.StreamingState? state = null)` · [`StreamingDocument`](Alder.NativeMarkdown.Core.Streaming.StreamingDocument.md) · [`StreamingState`](Alder.NativeMarkdown.UI.Rendering.StreamingState.md)
- [`new MarkdownEntry(Alder.NativeMarkdown.UI.MarkdownStream stream)`](Alder.NativeMarkdown.UI.MarkdownStream.md)
- `static Alder.NativeMarkdown.UI.Transcript.MarkdownEntry FromText(string markdown, Alder.NativeMarkdown.Core.Parsing.MarkdownProfile? profile = null, object? tag = null)` · [`MarkdownEntry`](Alder.NativeMarkdown.UI.Transcript.MarkdownEntry.md) · [`MarkdownProfile`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfile.md) 静态消息。profile 应与宿主的插件匹配（MarkdownServices.Profile）。
- `static Alder.NativeMarkdown.UI.Transcript.MarkdownEntry FromTextDeferred(string markdown, Alder.NativeMarkdown.Core.Parsing.MarkdownProfile? profile = null, object? tag = null)` · [`MarkdownEntry`](Alder.NativeMarkdown.UI.Transcript.MarkdownEntry.md) · [`MarkdownProfile`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfile.md) 按需解析的静态消息（例如会话历史）：创建时只保存文本，会话面板第一次需要实例化它的行 （或选区 / 复制跨过它）时才在界面线程上同步解析。解析前按字符数与换行数估算高度。
- `void EnsureParsed()` 立即解析按需条目（已解析时什么也不做）。
