# Alder.NativeMarkdown.UI.MarkdownView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI`

渲染单个 Markdown 文档（非虚拟化，高度随内容增长）。设置 Markdown 显示静态文本， 或设置 Stream / Document 显示流式文档。长会话请使用 TranscriptView。

**Base type / 基类** `Control`

**Interfaces / 接口** [`Alder.NativeMarkdown.UI.Selection.ISelectionHost`](Alder.NativeMarkdown.UI.Selection.ISelectionHost.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Streaming.StreamingDocument? Document`](Alder.NativeMarkdown.Core.Streaming.StreamingDocument.md)
- `int DocumentId` 视图里文档的标识：每次设置 Markdown、Document 或 Stream 都会递增 （这些赋值会清空选区与块状态，相当于换了一个文档）。源码位置与 ReadingAnchor 只在同一个标识内有意义。 外部直接对已绑定的 StreamingDocument 调用 Reset 不会改变它，需要宿主重新赋值。
- `bool IsTaskInteractionEnabled` 任务列表的复选框是否可以点击（或聚焦后按空格 / 回车）。默认关闭，复选框只读； 启用后用户操作只会触发 TaskToggleRequested，由宿主决定是否修改原文。
- `string? Markdown`
- [`Alder.NativeMarkdown.UI.Selection.SearchModel Search`](Alder.NativeMarkdown.UI.Selection.SearchModel.md) 文档内查找。
- [`Alder.NativeMarkdown.UI.Selection.SelectionModel Selection`](Alder.NativeMarkdown.UI.Selection.SelectionModel.md)
- [`Alder.NativeMarkdown.UI.Selection.SelectionController SelectionController`](Alder.NativeMarkdown.UI.Selection.SelectionController.md)
- [`Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot? Snapshot`](Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot.md) 当前显示的快照。
- [`Alder.NativeMarkdown.UI.MarkdownStream? Stream`](Alder.NativeMarkdown.UI.MarkdownStream.md)

## Events / 事件

- [`LinkClicked (EventHandler<Alder.NativeMarkdown.UI.Rendering.LinkClickedEventArgs>)`](Alder.NativeMarkdown.UI.Rendering.LinkClickedEventArgs.md)
- [`TaskToggleRequested (EventHandler<Alder.NativeMarkdown.UI.TaskToggleRequestedEventArgs>)`](Alder.NativeMarkdown.UI.TaskToggleRequestedEventArgs.md) 用户请求切换某个任务复选框（需要 IsTaskInteractionEnabled）；宿主接受时自行修改原文。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Model.SourceRange? GetSelectionSourceRange()`](Alder.NativeMarkdown.Core.Model.SourceRange.md) 当前选区覆盖的源码区间（两端各扩展到完整的块）；没有选区时返回 null。
- `Alder.NativeMarkdown.Core.Model.SourceRange? GetSourceRange(Alder.NativeMarkdown.UI.Selection.TextPoint point)` · [`SourceRange`](Alder.NativeMarkdown.Core.Model.SourceRange.md) · [`TextPoint`](Alder.NativeMarkdown.UI.Selection.TextPoint.md) 渲染位置 → 源码区间，块级精度：返回承载该文本片段的最深的块的完整区间。快照没有对应的块时返回 null。
- `Alder.NativeMarkdown.UI.Selection.AnchorRestoreStatus RestoreAnchor(Alder.NativeMarkdown.UI.Selection.ReadingAnchor anchor)` · [`AnchorRestoreStatus`](Alder.NativeMarkdown.UI.Selection.AnchorRestoreStatus.md) · [`ReadingAnchor`](Alder.NativeMarkdown.UI.Selection.ReadingAnchor.md) 把 CaptureAnchor 记录的位置滚回可视区域顶部。锚点来自另一个文档时不恢复； 锚点所在的块已不存在时滚动到它之后最近的块（Approximate）。 版面还没有稳定（刚改过宽度、字体或内容，需要等一次布局）时返回 LayoutPending。
- [`Alder.NativeMarkdown.UI.Selection.ReadingAnchor? CaptureAnchor()`](Alder.NativeMarkdown.UI.Selection.ReadingAnchor.md) 记录当前阅读位置：外层 ScrollViewer 可视区域顶部的那个字符，以及它相对顶边的像素位移。 没有外层滚动容器或还没有内容时返回 null。
- [`Alder.NativeMarkdown.UI.Selection.SourceNavigationResult ScrollToSourceOffset(int offset)`](Alder.NativeMarkdown.UI.Selection.SourceNavigationResult.md) 滚动到源码偏移处（UTF-16 下标，行 / 列换算见 SourceText），块级精度：列表项、引用等容器里的段落也能命中， 但不会细分到块内的行。偏移是相对当前已应用快照的源码而言的，DocumentId 或文本变了以后请重新换算。 还没有应用快照（刚设置 Markdown 时）返回 NoDocument， 目标块没有排版完成时返回 LayoutPending，两种情况都没有滚动，等下一帧再试。
- [`List<Alder.NativeMarkdown.UI.Selection.OutlineItem> GetOutline()`](Alder.NativeMarkdown.UI.Selection.OutlineItem.md) 文档的目录（标题，按阅读顺序）。
- [`bool IsCurrent(Alder.NativeMarkdown.UI.TaskToggleRequestedEventArgs request)`](Alder.NativeMarkdown.UI.TaskToggleRequestedEventArgs.md) 请求是否仍然对应当前显示的文档：DocumentId 与快照版本都没有变。宿主异步处理请求时用它拒绝过期的请求。
- `bool ScrollToBlock(int blockKey)` 滚动到某个顶层块的开头。
- [`bool ScrollToPoint(Alder.NativeMarkdown.UI.Selection.TextPoint point)`](Alder.NativeMarkdown.UI.Selection.TextPoint.md) 让选区坐标所在位置进入可视区域（由外层滚动容器滚动，例如 ScrollViewer）。找不到目标时返回 false。
- `void ApplyLatest()` 立即应用最新快照（测试或需要同步刷新时使用）。
- `void RefreshMarkdown(string? markdown)` 编辑器预览用的全文刷新：把文本换成 markdown，但和直接设置 Markdown 不同，不会清空视图。 新文本在后台解析完成之前继续显示旧内容；解析完成后，没变的块与整体平移的块（前面增删了文字）原地更新， 视图、排版和块状态都保留，选区与阅读位置按新的源码位置搬过去。 DocumentId 不变，所以此前捕获的 ReadingAnchor 仍然有效（同一个文档的新版本）。 连续刷新时，被后来的文本取代的中间版本不会显示。
- `void Render(DrawingContext context)`
