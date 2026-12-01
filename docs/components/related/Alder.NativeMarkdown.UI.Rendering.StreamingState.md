# Alder.NativeMarkdown.UI.Rendering.StreamingState

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

文档的流式显示状态：是否仍在流式输出（显示光标）、最近显示的字符何时出现（渐显）。 由 MarkdownStream 更新，由文档末尾的文本片段读取。

## Properties / 属性

- `TimeSpan FadeDuration`
- `bool FadeEnabled` 是否启用新文本渐显。
- `bool IsActive` 仍在流式输出。
- `bool ShowCaret` 是否显示末尾光标。

## Methods and constructors / 方法与构造器

- `ValueTuple<int, double, double> GetFadingTail(TimeSpan now)` 仍在渐显中的末尾字符：返回 (字符数, 最早那批的不透明度, 最新那批的不透明度)；没有则字符数为 0。
- `new StreamingState(TimeSpan fadeDuration)`
