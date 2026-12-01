# Related API types / 关联 API 类型

Public types used in component signatures. Use the namespace in each heading for C# imports. / 控件签名引用的库内类型，标题包含 C# 所需命名空间。

## Alder.Editor.Lsp.EditorLanguageSession

One LSP session for the editor's plain-text projection. Use the editor thread for document requests and disposal.

- `IReadOnlyList<Alder.Editor.Lsp.Diagnostic> Diagnostics` The most recent diagnostics accepted for the current document version.
- `Task<Alder.Editor.Lsp.Hover?> GetHoverAsync(Alder.Editor.Lsp.TextPosition position, CancellationToken token = null)` Requests hover information at a document position.
- `Task<IReadOnlyList<Alder.Editor.Lsp.Completion>> GetCompletionsAsync(Alder.Editor.Lsp.TextPosition position, CancellationToken token = null)` Requests completion candidates at a document position.
- `Task<IReadOnlyList<Alder.Editor.Lsp.InlayHint>> GetInlayHintsAsync(Alder.Editor.Lsp.TextRange range, CancellationToken token = null)` Requests inlay hints within a document range.
- `Task<IReadOnlyList<Alder.Editor.Lsp.Symbol>> GetDocumentSymbolsAsync(CancellationToken token = null)` Requests the symbol outline of the current document.
- `ValueTask DisposeAsync()`

## Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot

某一时刻的文档快照：已冻结的块（之后的快照中不再变化）+ 尾部块。 快照不可变，可以跨线程传递；同一 Generation 内，后一快照的前 FrozenCount 个块 与前一快照完全相同（同一对象）。

- `IEnumerable<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Blocks`
- `int Count`
- `Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot Empty`
- `int FrozenCount`
- `int FrozenSourceEnd` 已冻结的源码边界。
- `int Generation` 重置或流结束后的整篇重解析会开启新的一代；跨代比较时不能假设冻结前缀相同。
- `bool IsComplete` 流已结束，这是最终结果。
- `int SourceLength` 生成快照时的源码长度。
- `ImmutableArray<Alder.NativeMarkdown.Core.Model.MarkdownBlock> Tail` 尾部（仍可能变化的）块。
- `long Version` 对应的源码版本号（每次追加递增）。

## Alder.NativeMarkdown.Core.Streaming.StreamingDocument

流式 Markdown 文档：任意线程调用 Append 追加文本，后台单线程合并解析， 通过 SnapshotReady（在后台线程触发）或 Latest 取得最新快照。

- `bool IsComplete`
- `Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot Latest` 最新快照（任意线程可读）。
- `int Length` 当前源码长度。
- `Alder.NativeMarkdown.Core.Parsing.MarkdownProfile Profile` 文档使用的 Markdown 方言。
- `long Version` 最新提交的源码版本（每次追加、Complete、Reset、Load 都会递增，跨重置也不回退）。 后台解析是异步的：Version 追上这个值，才说明最新提交的文本已经解析完。
- `Task WhenIdle()` 等待当前所有已提交的文本处理完毕。
- `new StreamingDocument(Alder.NativeMarkdown.Core.Parsing.MarkdownProfile? profile = null, Alder.NativeMarkdown.Core.Remend.RemendOptions? remendOptions = null)`
- `string GetText(int start, int length)` 读取源码片段（越界部分被截断）。
- `void Append(ReadOnlySpan<Char> text)`
- `void Append(string text)`
- `void Complete()` 流结束。之后会做一次整篇重解析，产生 IsComplete 为 true 的最终快照。
- `void Load(string markdown)` 一次性加载完整文本（非流式消息）。清空、写入和标记完成在同一次加锁里完成，工作线程不会取到 "已清空但还没完成"的中间状态，所以不会为这段文本产生一个未完成的快照。
- `void LoadNow(string markdown)` 在调用线程上同步解析完整文本（用于按需解析的历史消息：视图第一次需要它时立即得到最终快照）。 只能用于尚未提交过文本的文档；解析期间其他线程追加的文本会在之后由后台工作者处理。
- `void Reset(string? text = null)` 清空文档（例如重新生成回答），可选地以新文本开始。

## Alder.NativeMarkdown.UI.Extensions.MarkdownServices

渲染扩展的集合：公式、代码高亮、图表、图片。通过可继承的附加属性 ServicesProperty 设置在窗口或任意祖先上，其下所有 Markdown 视图共用。

- `Alder.NativeMarkdown.UI.Extensions.CodeBlockOptions CodeBlocks` 代码块选项：行号、折叠、下载。
- `bool ContextMenu` 显示右键菜单（复制、复制为 Markdown、全选、查找）。
- `Alder.NativeMarkdown.UI.Extensions.MarkdownServices Default`
- `IReadOnlyList<Alder.NativeMarkdown.UI.Extensions.IDiagramRenderer> Diagrams` 兼容写法：等同于注册只提供图表渲染的插件。
- `Alder.NativeMarkdown.Core.Highlighting.ISyntaxHighlighter? Highlighter` 兼容写法：等同于注册一个只提供代码高亮的插件。
- `Alder.NativeMarkdown.UI.Extensions.HtmlColorMode HtmlColors` HTML 中作者指定的颜色如何处理（默认：按作者颜色，但与背景对比度不足时改用主题颜色）。
- `string? ImageBaseUri` 相对图片地址（如 images/a.png）的基准目录或地址，可继承：设在会话视图 / 文档预览上， 通常为项目根目录。本地文件还需在 AllowedFileRoots 中放行。
- `Alder.NativeMarkdown.UI.Images.ImagePipeline Images` 图片管线（加载策略、内存 / 磁盘缓存）。默认是进程共享的仅内存缓存实例； 宿主通常自建一个带磁盘缓存目录的实例（并负责释放）。
- `Alder.NativeMarkdown.UI.Extensions.LinkPolicy Links` 链接安全策略：允许的协议、确认要求。
- `Alder.NativeMarkdown.UI.Extensions.IMathRenderer? Math` 兼容写法：等同于注册一个只提供公式的插件。
- `Func<Alder.NativeMarkdown.UI.Selection.MarkdownMenuCommand, string> MenuText` 右键菜单文字（每次打开菜单时调用，可随界面语言变化）。
- `IReadOnlyList<Alder.NativeMarkdown.UI.Plugins.IMarkdownPlugin> Plugins` 插件（公式、高亮、图表、组件等）。内置组件（details、think、kbd、引用等）总是启用。
- `Alder.NativeMarkdown.Core.Parsing.MarkdownProfile Profile` 与插件匹配的 Markdown 方言。文档最好用 CreateDocument / CreateStream / CreateEntry 创建； 自己 new 时要传入它，否则插件登记的组件标签不会被解析。插件都不改语法时它就是 Default。
- `Alder.NativeMarkdown.UI.Plugins.PluginRegistry Registry` 汇总后的插件注册表（首次访问时构建，只构建一次，任意线程访问都得到同一个实例）。 插件配置失败时抛出 PluginConfigurationException，之后每次访问都重新抛出同一个异常，不会重试。
- `Alder.NativeMarkdown.UI.Extensions.MarkdownServices Services`
- `Alder.NativeMarkdown.UI.Extensions.ISourceProvider? Sources` 引用来源（<Citation id> 悬停卡片与点击），没有时只显示标签。
- `Alder.NativeMarkdown.Core.Streaming.StreamingDocument CreateDocument()` 用这组服务的方言创建文档。
- `Alder.NativeMarkdown.UI.Extensions.IDiagramRenderer? FindDiagramRenderer(string? language)`
- `Alder.NativeMarkdown.UI.MarkdownStream CreateStream(Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions? pacing = null, bool smooth = true, TimeSpan? fadeDuration = null)` 用这组服务的方言创建流式回答（参数同 MarkdownStream 的构造函数）。
- `Alder.NativeMarkdown.UI.Transcript.MarkdownEntry CreateDeferredEntry(string markdown, object? tag = null)` 用这组服务的方言创建按需解析的会话消息（同 FromTextDeferred）。
- `Alder.NativeMarkdown.UI.Transcript.MarkdownEntry CreateEntry(string markdown, object? tag = null)` 用这组服务的方言创建静态会话消息（同 FromText）。
- `static Alder.NativeMarkdown.UI.Extensions.MarkdownServices GetServices(AvaloniaObject target)`
- `static string ResolveImageUrl(string url, string? baseUri)` 把图片地址解析为绝对地址：相对路径按 baseUri 解析，绝对文件路径转为 file: 地址。
- `static string? GetImageBaseUri(AvaloniaObject target)`
- `static void SetImageBaseUri(AvaloniaObject target, string? value)`
- `static void SetServices(AvaloniaObject target, Alder.NativeMarkdown.UI.Extensions.MarkdownServices value)`

## Alder.NativeMarkdown.UI.MarkdownStream

一条流式回答：把网络分片经 StreamPacer 平滑后送入 StreamingDocument， 并记录每批文本的显示时间供渐显动画使用。Push / Complete 可在任意线程调用。

- `Alder.NativeMarkdown.Core.Streaming.StreamingDocument Document`
- `bool ShowCaret` 是否在流式输出期间在末尾显示块状光标（默认 true）。
- `Alder.NativeMarkdown.UI.Rendering.StreamingState State`
- `new MarkdownStream(Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions? pacing = null, bool smooth = true, TimeSpan? fadeDuration = null, Alder.NativeMarkdown.Core.Parsing.MarkdownProfile? profile = null)`
- `void Complete()`
- `void Flush()` 立即显示全部积压（例如用户点击"跳到结尾"或窗口被隐藏）。
- `void Push(string text)`

## Alder.NativeMarkdown.UI.MarkdownView

渲染单个 Markdown 文档（非虚拟化，高度随内容增长）。设置 Markdown 显示静态文本， 或设置 Stream / Document 显示流式文档。长会话请使用 TranscriptView。

- `Alder.NativeMarkdown.Core.Streaming.StreamingDocument? Document`
- `int DocumentId` 视图里文档的标识：每次设置 Markdown、Document 或 Stream 都会递增 （这些赋值会清空选区与块状态，相当于换了一个文档）。源码位置与 ReadingAnchor 只在同一个标识内有意义。 外部直接对已绑定的 StreamingDocument 调用 Reset 不会改变它，需要宿主重新赋值。
- `bool IsTaskInteractionEnabled` 任务列表的复选框是否可以点击（或聚焦后按空格 / 回车）。默认关闭，复选框只读； 启用后用户操作只会触发 TaskToggleRequested，由宿主决定是否修改原文。
- `string? Markdown`
- `Alder.NativeMarkdown.UI.Selection.SearchModel Search` 文档内查找。
- `Alder.NativeMarkdown.UI.Selection.SelectionModel Selection`
- `Alder.NativeMarkdown.UI.Selection.SelectionController SelectionController`
- `Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot? Snapshot` 当前显示的快照。
- `Alder.NativeMarkdown.UI.MarkdownStream? Stream`
- `Alder.NativeMarkdown.Core.Model.SourceRange? GetSelectionSourceRange()` 当前选区覆盖的源码区间（两端各扩展到完整的块）；没有选区时返回 null。
- `Alder.NativeMarkdown.Core.Model.SourceRange? GetSourceRange(Alder.NativeMarkdown.UI.Selection.TextPoint point)` 渲染位置 → 源码区间，块级精度：返回承载该文本片段的最深的块的完整区间。快照没有对应的块时返回 null。
- `Alder.NativeMarkdown.UI.Selection.AnchorRestoreStatus RestoreAnchor(Alder.NativeMarkdown.UI.Selection.ReadingAnchor anchor)` 把 CaptureAnchor 记录的位置滚回可视区域顶部。锚点来自另一个文档时不恢复； 锚点所在的块已不存在时滚动到它之后最近的块（Approximate）。 版面还没有稳定（刚改过宽度、字体或内容，需要等一次布局）时返回 LayoutPending。
- `Alder.NativeMarkdown.UI.Selection.ReadingAnchor? CaptureAnchor()` 记录当前阅读位置：外层 ScrollViewer 可视区域顶部的那个字符，以及它相对顶边的像素位移。 没有外层滚动容器或还没有内容时返回 null。
- `Alder.NativeMarkdown.UI.Selection.SourceNavigationResult ScrollToSourceOffset(int offset)` 滚动到源码偏移处（UTF-16 下标，行 / 列换算见 SourceText），块级精度：列表项、引用等容器里的段落也能命中， 但不会细分到块内的行。偏移是相对当前已应用快照的源码而言的，DocumentId 或文本变了以后请重新换算。 还没有应用快照（刚设置 Markdown 时）返回 NoDocument， 目标块没有排版完成时返回 LayoutPending，两种情况都没有滚动，等下一帧再试。
- `List<Alder.NativeMarkdown.UI.Selection.OutlineItem> GetOutline()` 文档的目录（标题，按阅读顺序）。
- `bool IsCurrent(Alder.NativeMarkdown.UI.TaskToggleRequestedEventArgs request)` 请求是否仍然对应当前显示的文档：DocumentId 与快照版本都没有变。宿主异步处理请求时用它拒绝过期的请求。
- `bool ScrollToBlock(int blockKey)` 滚动到某个顶层块的开头。
- `bool ScrollToPoint(Alder.NativeMarkdown.UI.Selection.TextPoint point)` 让选区坐标所在位置进入可视区域（由外层滚动容器滚动，例如 ScrollViewer）。找不到目标时返回 false。
- `void ApplyLatest()` 立即应用最新快照（测试或需要同步刷新时使用）。
- `void RefreshMarkdown(string? markdown)` 编辑器预览用的全文刷新：把文本换成 markdown，但和直接设置 Markdown 不同，不会清空视图。 新文本在后台解析完成之前继续显示旧内容；解析完成后，没变的块与整体平移的块（前面增删了文字）原地更新， 视图、排版和块状态都保留，选区与阅读位置按新的源码位置搬过去。 DocumentId 不变，所以此前捕获的 ReadingAnchor 仍然有效（同一个文档的新版本）。 连续刷新时，被后来的文本取代的中间版本不会显示。
- `void Render(DrawingContext context)`

## Alder.NativeMarkdown.UI.Rendering.LinkClickedEventArgs

- `bool RequiresConfirmation` 链接策略要求宿主先请用户确认（RequireConfirmation 或链接文字与地址不符）。
- `object? Source`
- `string? Title`
- `string Url`
- `new LinkClickedEventArgs(RoutedEvent routedEvent, object source, string url, string? title, bool requiresConfirmation = false)`

## Alder.NativeMarkdown.UI.Selection.SearchModel

在文档 / 会话中查找文字。在块模型上按片段搜索（与视图无关，被虚拟化移出屏幕的内容也能找到； 会话中尚未解析的按需条目会被解析），结果以选区坐标表示，由视图绘制高亮。 Next / Previous 移动当前结果并滚动到它。

- `int Count`
- `int CurrentIndex` 当前结果序号（0 起），没有结果时为 -1。
- `bool MatchCase`
- `IReadOnlyList<ValueTuple<Alder.NativeMarkdown.UI.Selection.TextPoint, Alder.NativeMarkdown.UI.Selection.TextPoint>> Matches`
- `string Query`
- `int Find(string query, bool matchCase = false)` 查找并高亮全部结果，当前结果设为第一个（不滚动）。返回结果数。
- `void Clear()` 清除查找结果与高亮。
- `void MoveTo(int index)` 移动到指定结果并滚动到它。
- `void Next()` 移动到下一个结果（循环）并滚动到它。
- `void Previous()` 移动到上一个结果（循环）并滚动到它。

## Alder.NativeMarkdown.UI.Selection.SelectionController

处理鼠标选择（单击定位、拖拽、双击选词、三击选段、Shift 扩展）与复制。 选区坐标与视图无关，复制时从块模型取文本，所以被虚拟化移出屏幕的块也能复制。

- `Alder.NativeMarkdown.UI.Selection.SelectionModel Selection` 所控制的选区。
- `Task CopyAsync(bool asMarkdown = false)`
- `bool ExtendByKey(Key key, KeyModifiers modifiers = Shift)` 键盘扩展选区（需要已有选区或插入点）：Shift+←/→ 按字符（Alt / Ctrl 按词），可跨片段；Shift+↑/↓ 按显示行； Shift+Home/End 到片段首尾。返回是否处理了该按键。
- `new SelectionController(Alder.NativeMarkdown.UI.Selection.ISelectionHost host)`
- `string GetSelectedMarkdown()` 选中内容所覆盖的完整块的 Markdown 源码。
- `string GetSelectedText()` 选中内容的纯文本（公式为 $latex$，表格单元格以制表符分隔）。
- `void SelectAll()`

## Alder.NativeMarkdown.UI.Selection.SelectionModel

跨块、跨消息的选区。只记录两个 TextPoint，与哪些视图已实例化无关， 因此被虚拟化移出屏幕的块仍然在选区内，复制时从块模型取文本。

- `Alder.NativeMarkdown.UI.Selection.TextPoint? Active`
- `Alder.NativeMarkdown.UI.Selection.TextPoint? Anchor`
- `bool IsEmpty`
- `ValueTuple<Alder.NativeMarkdown.UI.Selection.TextPoint, Alder.NativeMarkdown.UI.Selection.TextPoint>? Range`
- `IEnumerable<ValueTuple<int, int, bool>> GetHighlights(Alder.NativeMarkdown.UI.Selection.SegmentKey key, int length)` 某个片段内的查找高亮区间；Current 表示当前结果。
- `ValueTuple<int, int>? GetSegmentRange(Alder.NativeMarkdown.UI.Selection.SegmentKey key, int length)` 某个片段内被选中的字符区间（左闭右开），未选中返回 null。
- `void Clear()`
- `void ClearHighlights()`
- `void Extend(Alder.NativeMarkdown.UI.Selection.TextPoint active)`
- `void Set(Alder.NativeMarkdown.UI.Selection.TextPoint anchor, Alder.NativeMarkdown.UI.Selection.TextPoint active)`
- `void SetHighlights(IReadOnlyList<ValueTuple<Alder.NativeMarkdown.UI.Selection.TextPoint, Alder.NativeMarkdown.UI.Selection.TextPoint>> matches, int current)` 设置查找结果高亮（每个结果位于单个片段内）与当前结果序号。

## Alder.NativeMarkdown.UI.TaskToggleRequestedEventArgs

宿主启用任务交互（IsTaskInteractionEnabled）后，用户点击或用键盘激活任务复选框时发出的请求。 StreamMark 不会写文件，也不会改动快照：宿主自行决定接受或拒绝，接受就修改自己的原文 （并记入撤销栈、保存），再把新文本交给视图；拒绝则什么都不用做，视图的勾选状态不会变。

- `int DocumentId` 请求发出时 DocumentId 的值。
- `bool IsChecked` 当前是否已勾选。
- `Alder.NativeMarkdown.Core.Model.SourceRange Marker` 任务标记 [ ] / [x] 在源码中的区间（3 个字符，UTF-16 偏移，与 SourceRange 的其他用法相同）。
- `bool RequestedChecked` 用户想要的状态（与 IsChecked 相反）。
- `long Version` 请求所基于的快照版本（DocumentSnapshot.Version）。
- `new TaskToggleRequestedEventArgs(int documentId, long version, Alder.NativeMarkdown.Core.Model.SourceRange marker, bool isChecked)`
- `string? ApplyTo(string source)` 把 source 中的标记改成 RequestedChecked：只替换方括号里的那一个字符， 其余文本、缩进和换行（包括 CRLF）原样保留。source 必须是发出请求时的那份源码； 标记处的文字与 IsChecked 不符（源码已经变了）时返回 null。

## Alder.NativeMarkdown.UI.Transcript.TranscriptEntry

会话中的一条内容。


## Alder.NativeMarkdown.UI.Transcript.TranscriptPanel

会话面板：把所有消息摊平成行（每个 Markdown 顶层块一行，每个宿主内容一行），只实例化视口附近的行。

- `bool CanHorizontallyScroll`
- `bool CanVerticallyScroll`
- `double EntrySpacing` 消息之间的间距。
- `Size Extent`
- `bool IsLogicalScrollEnabled`
- `bool IsPinnedToBottom` 贴底跟随新内容。
- `double MaxContentWidth` 内容列的最大宽度：内容在面板内水平居中，滚动条仍在面板边缘。
- `Vector Offset`
- `Size PageScrollSize`
- `int RealizedCount` 当前实例化的行数（用于诊断与测试）。
- `int RowCount`
- `Size ScrollSize`
- `Alder.NativeMarkdown.UI.Selection.SearchModel Search` 会话内查找。
- `Alder.NativeMarkdown.UI.Selection.SelectionModel Selection`
- `Alder.NativeMarkdown.UI.Selection.SelectionController SelectionController`
- `Size Viewport`
- `Control? GetControlInDirection(NavigationDirection direction, Control? from)`
- `List<Alder.NativeMarkdown.UI.Selection.OutlineItem> GetOutline()` 所有已解析条目的目录（按需条目尚未解析时不包含，避免一次解析整个历史）。
- `bool BringIntoView(Control target, Rect targetRect)`
- `void ApplyLatest()` 把所有文档的最新快照应用到行上（每帧最多一次；测试中可直接调用）。
- `void RaiseScrollInvalidated(EventArgs e)`
- `void ScrollToBlock(int entry, int blockKey)` 滚动到某个顶层块的开头。
- `void ScrollToEnd()` 滚动到底部并恢复贴底。
- `void ScrollToPoint(Alder.NativeMarkdown.UI.Selection.TextPoint point)` 滚动到选区坐标所在位置（放在视口上部约 30% 处），必要时先解析按需条目。
- `void SetEntries(IReadOnlyList<Alder.NativeMarkdown.UI.Transcript.TranscriptEntry> entries)`

## Alder.NativeMarkdown.UI.Transcript.TranscriptView

长会话视图：滚动容器 + TranscriptPanel。沿用宿主主题中 ScrollViewer 的模板。 向 Entries 添加 MarkdownEntry / ContentEntry 即可。

- `object? Content`
- `IDataTemplate? ContentTemplate`
- `ObservableCollection<Alder.NativeMarkdown.UI.Transcript.TranscriptEntry> Entries`
- `double EntrySpacing`
- `ScrollBarVisibility HorizontalScrollBarVisibility`
- `bool IsPinnedToBottom`
- `Size LargeChange`
- `double MaxContentWidth` 内容列的最大宽度（居中）。
- `Alder.NativeMarkdown.UI.Transcript.TranscriptPanel Panel`
- `Alder.NativeMarkdown.UI.Selection.SearchModel Search` 会话内查找（高亮全部结果，Next / Previous 跳转）。
- `Alder.NativeMarkdown.UI.Selection.SelectionModel Selection`
- `Alder.NativeMarkdown.UI.Selection.SelectionController SelectionController`
- `Size SmallChange`
- `ScrollBarVisibility VerticalScrollBarVisibility`
- `List<Alder.NativeMarkdown.UI.Selection.OutlineItem> GetOutline()` 所有已解析消息的目录。
- `void ScrollToEnd()` 滚动到底部并恢复贴底跟随。
- `void ScrollToPoint(Alder.NativeMarkdown.UI.Selection.TextPoint point)` 滚动到选区坐标所在位置。
