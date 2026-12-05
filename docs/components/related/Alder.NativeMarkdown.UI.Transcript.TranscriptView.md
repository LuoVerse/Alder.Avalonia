# Alder.NativeMarkdown.UI.Transcript.TranscriptView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Transcript`

长会话视图：滚动容器 + TranscriptPanel。沿用宿主主题中 ScrollViewer 的模板。 向 Entries 添加 MarkdownEntry / ContentEntry 即可。

**Base type / 基类** [`AlderScrollViewer`](../generated/alder-scroll-viewer.api.md)

## Properties / 属性

- `IBrush? Background`
- `IBrush? BorderBrush`
- `Thickness BorderThickness`
- `object? Content`
- `IDataTemplate? ContentTemplate`
- `CornerRadius CornerRadius`
- [`ObservableCollection<Alder.NativeMarkdown.UI.Transcript.TranscriptEntry> Entries`](Alder.NativeMarkdown.UI.Transcript.TranscriptEntry.md)
- `double EntrySpacing`
- `FontFamily FontFamily`
- `double FontSize`
- `FontWeight FontWeight`
- `IBrush? Foreground`
- `ScrollBarVisibility HorizontalScrollBarVisibility`
- `bool IsPinnedToBottom`
- `Size LargeChange`
- `double MaxContentWidth` 内容列的最大宽度（居中）。
- `Thickness Padding`
- [`Alder.NativeMarkdown.UI.Transcript.TranscriptPanel Panel`](Alder.NativeMarkdown.UI.Transcript.TranscriptPanel.md)
- [`Alder.NativeMarkdown.UI.Selection.SearchModel Search`](Alder.NativeMarkdown.UI.Selection.SearchModel.md) 会话内查找（高亮全部结果，Next / Previous 跳转）。
- [`Alder.NativeMarkdown.UI.Selection.SelectionModel Selection`](Alder.NativeMarkdown.UI.Selection.SelectionModel.md)
- [`Alder.NativeMarkdown.UI.Selection.SelectionController SelectionController`](Alder.NativeMarkdown.UI.Selection.SelectionController.md)
- `Size SmallChange`
- `ScrollBarVisibility VerticalScrollBarVisibility`

## Methods and constructors / 方法与构造器

- [`List<Alder.NativeMarkdown.UI.Selection.OutlineItem> GetOutline()`](Alder.NativeMarkdown.UI.Selection.OutlineItem.md) 所有已解析消息的目录。
- `void ScrollToEnd()` 滚动到底部并恢复贴底跟随。
- [`void ScrollToPoint(Alder.NativeMarkdown.UI.Selection.TextPoint point)`](Alder.NativeMarkdown.UI.Selection.TextPoint.md) 滚动到选区坐标所在位置。
