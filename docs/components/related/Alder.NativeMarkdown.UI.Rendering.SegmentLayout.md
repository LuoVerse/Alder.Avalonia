# Alder.NativeMarkdown.UI.Rendering.SegmentLayout

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

文本片段的逐行排版：与 TextLayout 结果相同（行高、对齐、空行、命中测试），但可以从任意行重新排版。 流式追加时只从差异点所在行的前一行开始重新整形、断行，之前的行（及其已录制的绘制内容）保持不变。

从行首重新开始等价于整段排版：行首本身是断行机会，前一行的断行只取决于它自己的文字与紧随其后的字符， 因此从差异点所在行的前一行开始即可覆盖禁则（如行首不能是句号）把前一行末字拉到下一行的情况。 前提是文本源给出的 run 与从哪里开始取无关，且整形结果不随缓冲起点变化（书写系统按 run 分开，见 TextSegmentView 的 ScriptCut）。 两端对齐（只来自 HTML 继承样式）依赖 Avalonia 内部的词间对齐实现，整段交给 TextLayout 排版后接管其行。

## Properties / 属性

- `double Height`
- `double MaxWidth` 排版宽度（不换行时为无穷大）。
- `IReadOnlyList<TextLine> TextLines` 所有行（按显示顺序）。
- `double Width`
- `double WidthIncludingTrailingWhitespace`

## Methods and constructors / 方法与构造器

- `IEnumerable<Rect> HitTestTextRange(int start, int length)`
- `Rect HitTestTextPosition(int textPosition)`
- `TextHitTestResult HitTestPoint(in Point point)`
- `void Dispose()`
