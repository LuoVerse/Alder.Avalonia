# Alder.NativeMarkdown.UI.MarkdownStream

**Namespace / 命名空间** `Alder.NativeMarkdown.UI`

一条流式回答：把网络分片经 StreamPacer 平滑后送入 StreamingDocument， 并记录每批文本的显示时间供渐显动画使用。Push / Complete 可在任意线程调用。

显示它的视图挂到窗口后，节奏控制器随显示帧（RequestAnimationFrame）推进，每帧最多放出一次文本； 未挂载或窗口不再出帧（最小化、无头环境未驱动渲染）时退回 16ms 计时器，保证流总能结束。 高频 Push 会在入口先合并再投递到界面线程，避免 300+ TPS 时向调度器队列投递大量闭包。

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Streaming.StreamingDocument Document`](Alder.NativeMarkdown.Core.Streaming.StreamingDocument.md)
- `bool ShowCaret` 是否在流式输出期间在末尾显示块状光标（默认 true）。
- [`Alder.NativeMarkdown.UI.Rendering.StreamingState State`](Alder.NativeMarkdown.UI.Rendering.StreamingState.md)

## Events / 事件

- `Completed (Action)` 流（包括平滑放出的积压）已全部结束。

## Methods and constructors / 方法与构造器

- `new MarkdownStream(Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions? pacing = null, bool smooth = true, TimeSpan? fadeDuration = null, Alder.NativeMarkdown.Core.Parsing.MarkdownProfile? profile = null)` · [`StreamPacerOptions`](Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions.md) · [`MarkdownProfile`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfile.md)
- `void Complete()`
- `void Flush()` 立即显示全部积压（例如用户点击"跳到结尾"或窗口被隐藏）。
- `void Push(string text)`
