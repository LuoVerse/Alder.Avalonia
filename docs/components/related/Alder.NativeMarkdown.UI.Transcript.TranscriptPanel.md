# Alder.NativeMarkdown.UI.Transcript.TranscriptPanel

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Transcript`

会话面板：把所有消息摊平成行（每个 Markdown 顶层块一行，每个宿主内容一行），只实例化视口附近的行。

未测量的行使用按内容估算的高度；实例化后用真实高度替换，并调整滚动偏移，使视口内首行位置不跳动（滚动锚定）。贴底：滚动到底部时自动跟随新内容；用户向上滚动即解除，滚回底部恢复。每帧最多应用一次各文档的最新快照（）。选区与视图无关（见 ），被回收的行仍可复制。

**Base type / 基类** `Panel`

**Interfaces / 接口** [`Alder.NativeMarkdown.UI.Selection.ISelectionHost`](Alder.NativeMarkdown.UI.Selection.ISelectionHost.md)

## Properties / 属性

- `IBrush? Background`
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
- [`Alder.NativeMarkdown.UI.Selection.SearchModel Search`](Alder.NativeMarkdown.UI.Selection.SearchModel.md) 会话内查找。
- [`Alder.NativeMarkdown.UI.Selection.SelectionModel Selection`](Alder.NativeMarkdown.UI.Selection.SelectionModel.md)
- [`Alder.NativeMarkdown.UI.Selection.SelectionController SelectionController`](Alder.NativeMarkdown.UI.Selection.SelectionController.md)
- `Size Viewport`

## Events / 事件

- `ScrollInvalidated (EventHandler)`

## Methods and constructors / 方法与构造器

- `Control? GetControlInDirection(NavigationDirection direction, Control? from)`
- [`List<Alder.NativeMarkdown.UI.Selection.OutlineItem> GetOutline()`](Alder.NativeMarkdown.UI.Selection.OutlineItem.md) 所有已解析条目的目录（按需条目尚未解析时不包含，避免一次解析整个历史）。
- `bool BringIntoView(Control target, Rect targetRect)`
- `void ApplyLatest()` 把所有文档的最新快照应用到行上（每帧最多一次；测试中可直接调用）。
- `void RaiseScrollInvalidated(EventArgs e)`
- `void ScrollToBlock(int entry, int blockKey)` 滚动到某个顶层块的开头。
- `void ScrollToEnd()` 滚动到底部并恢复贴底。
- [`void ScrollToPoint(Alder.NativeMarkdown.UI.Selection.TextPoint point)`](Alder.NativeMarkdown.UI.Selection.TextPoint.md) 滚动到选区坐标所在位置（放在视口上部约 30% 处），必要时先解析按需条目。
- [`void SetEntries(IReadOnlyList<Alder.NativeMarkdown.UI.Transcript.TranscriptEntry> entries)`](Alder.NativeMarkdown.UI.Transcript.TranscriptEntry.md)
