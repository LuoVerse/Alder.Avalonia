# Alder.NativeMarkdown.UI.Selection.ISelectionHost

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Selection`

选区宿主：提供已实例化的文本片段、各文档的快照与源码。

**Derived or implementing types / 派生或实现类型** [`Alder.NativeMarkdown.UI.MarkdownView`](Alder.NativeMarkdown.UI.MarkdownView.md) · [`Alder.NativeMarkdown.UI.Transcript.TranscriptPanel`](Alder.NativeMarkdown.UI.Transcript.TranscriptPanel.md)

## Properties / 属性

- `int EntryCount`
- `Control HostControl`
- [`Alder.NativeMarkdown.UI.Plugins.PluginRegistry? Plugins`](Alder.NativeMarkdown.UI.Plugins.PluginRegistry.md) 插件注册表（复制时行内组件的纯文本由插件提供）。
- [`Alder.NativeMarkdown.UI.Selection.SelectionModel Selection`](Alder.NativeMarkdown.UI.Selection.SelectionModel.md)

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot? GetSnapshot(int entry)`](Alder.NativeMarkdown.Core.Streaming.DocumentSnapshot.md) 第 entry 个文档的当前快照（非 Markdown 条目返回 null）。
- [`IEnumerable<Alder.NativeMarkdown.UI.Selection.ISelectableSegment> RealizedSegments()`](Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md) 已实例化的文本片段（阅读顺序）。
- `string GetSource(int entry, int start, int length)` 第 entry 个文档的源码片段。
- `void OnSelectionDrag(Point hostPoint)` 拖拽选择时指针超出可视区域，宿主可借此自动滚动。
- [`void ScrollToPoint(Alder.NativeMarkdown.UI.Selection.TextPoint point)`](Alder.NativeMarkdown.UI.Selection.TextPoint.md) 滚动到选区坐标所在位置（查找结果跳转）。
