# Alder.NativeMarkdown.UI.Rendering.TextSegmentView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

一个文本片段（段落、标题、表格单元格等）：用一个 TextLayout 自绘， 行内样式通过自定义 ITextSource 提供，公式 / 图片 / 复选框以 DrawableTextRun 嵌入。 选区高亮只绘制矩形，不触发重新排版。

**Base type / 基类** `Control`

**Interfaces / 接口** [`Alder.NativeMarkdown.UI.Selection.ISelectableSegment`](Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md)

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.InlineContent Content`](Alder.NativeMarkdown.Core.Model.InlineContent.md)
- `bool IsDocumentTail` 是否是文档最后一个片段（流式时绘制渐显和光标）。
- [`Alder.NativeMarkdown.UI.Selection.SegmentKey Key`](Alder.NativeMarkdown.UI.Selection.SegmentKey.md) 片段身份（选区坐标）。
- [`Alder.NativeMarkdown.UI.Rendering.SegmentLayout? Layout`](Alder.NativeMarkdown.UI.Rendering.SegmentLayout.md) 当前排版（逐行）。

## Events / 事件

- [`ComponentClicked (EventHandler<Alder.NativeMarkdown.UI.Rendering.ComponentClickedEventArgs>)`](Alder.NativeMarkdown.UI.Rendering.ComponentClickedEventArgs.md)
- [`ImageClicked (EventHandler<Alder.NativeMarkdown.UI.Rendering.ImageClickedEventArgs>)`](Alder.NativeMarkdown.UI.Rendering.ImageClickedEventArgs.md)
- [`LinkClicked (EventHandler<Alder.NativeMarkdown.UI.Rendering.LinkClickedEventArgs>)`](Alder.NativeMarkdown.UI.Rendering.LinkClickedEventArgs.md)
- [`LinkHovered (EventHandler<Alder.NativeMarkdown.UI.Rendering.LinkHoveredEventArgs>)`](Alder.NativeMarkdown.UI.Rendering.LinkHoveredEventArgs.md)

## Methods and constructors / 方法与构造器

- `Rect GetCharacterBounds(int offset)` 字符偏移 → 本地矩形。
- `int HitTest(Point point)` 本地坐标 → 字符偏移。
- `void Render(DrawingContext context)`
- `void Set(Alder.NativeMarkdown.UI.Rendering.RenderContext context, Alder.NativeMarkdown.UI.Selection.SegmentKey key, Alder.NativeMarkdown.Core.Model.InlineContent content, double fontSize, FontWeight weight = 0, IBrush? foreground = null, TextAlignment alignment = Left, TextWrapping wrapping = Wrap)` · [`RenderContext`](Alder.NativeMarkdown.UI.Rendering.RenderContext.md) · [`SegmentKey`](Alder.NativeMarkdown.UI.Selection.SegmentKey.md) · [`InlineContent`](Alder.NativeMarkdown.Core.Model.InlineContent.md) 设置内容与外观；内容或外观未变时不重新排版。
