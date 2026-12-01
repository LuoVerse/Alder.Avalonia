# Alder.NativeMarkdown.Core.Streaming.StreamingDocument

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Streaming`

流式 Markdown 文档：任意线程调用 Append 追加文本，后台单线程合并解析， 通过 SnapshotReady（在后台线程触发）或 Latest 取得最新快照。

解析进行中再有文本到达时只标记"脏"，当前解析结束后再处理一次最新文本，中间版本被跳过； 因此解析频率随解析成本自动降低，界面线程从不阻塞。界面层应在每帧最多取一次 Latest， 用 SnapshotDiff 与上次应用的快照比较后更新控件。

## Properties / 属性

- `bool IsComplete`
- [`Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot Latest`](Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot.md) 最新快照（任意线程可读）。
- `int Length` 当前源码长度。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfile Profile`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfile.md) 文档使用的 Markdown 方言。
- `long Version` 最新提交的源码版本（每次追加、Complete、Reset、Load 都会递增，跨重置也不回退）。 后台解析是异步的：Version 追上这个值，才说明最新提交的文本已经解析完。

## Events / 事件

- [`SnapshotReady (Action<Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot>)`](Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot.md) 新快照就绪，在后台线程触发。处理函数应尽快返回（例如只请求下一帧刷新）。

## Methods and constructors / 方法与构造器

- `Task WhenIdle()` 等待当前所有已提交的文本处理完毕。
- `new StreamingDocument(Alder.NativeMarkdown.Core.Parsing.MarkdownProfile? profile = null, Alder.NativeMarkdown.Core.Remend.RemendOptions? remendOptions = null)` · [`MarkdownProfile`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfile.md) · [`RemendOptions`](Alder.NativeMarkdown.Core.Remend.RemendOptions.md)
- `string GetText(int start, int length)` 读取源码片段（越界部分被截断）。
- `void Append(ReadOnlySpan<Char> text)`
- `void Append(string text)`
- `void Complete()` 流结束。之后会做一次整篇重解析，产生 IsComplete 为 true 的最终快照。
- `void Load(string markdown)` 一次性加载完整文本（非流式消息）。清空、写入和标记完成在同一次加锁里完成，工作线程不会取到 "已清空但还没完成"的中间状态，所以不会为这段文本产生一个未完成的快照。
- `void LoadNow(string markdown)` 在调用线程上同步解析完整文本（用于按需解析的历史消息：视图第一次需要它时立即得到最终快照）。 只能用于尚未提交过文本的文档；解析期间其他线程追加的文本会在之后由后台工作者处理。
- `void Reset(string? text = null)` 清空文档（例如重新生成回答），可选地以新文本开始。
