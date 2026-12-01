# Alder.NativeMarkdown.UI.Rendering.MarkdownStyle

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

一次性解析出的不可变样式快照。块视图只读取这个对象，不在每个文本片段上查找资源。 主题或资源变化时由宿主控件重新解析并下发。

## Properties / 属性

- `double BlockSpacing`
- `IBrush CodeBackground`
- `IBrush CodeBorderBrush`
- `double CodeFontSize` 代码块字号；未显式设置时为 Math.Round(FontSize * 0.9)。
- `IBrush CodeForeground`
- `IBrush CodeHeaderForeground`
- `double CodeLineHeight` 代码块行高；未显式设置时为 Math.Round(CodeFontSize * 1.55)。
- `CornerRadius CornerRadius`
- `FontFamily FontFamily`
- `double FontSize`
- `IBrush Foreground`
- [`Alder.NativeMarkdown.Core.Highlighting.HighlightThemeKind HighlightTheme`](Alder.NativeMarkdown.Core.Highlighting.HighlightThemeKind.md)
- `IBrush HoverBackground`
- `IBrush InlineCodeBackground`
- `IBrush InlineCodeForeground`
- `bool IsDark`
- `double LineHeight`
- `IBrush LinkForeground`
- `IBrush ListMarkerForeground`
- `IBrush MarkBackground`
- `FontFamily MonospaceFontFamily`
- `IBrush QuoteBorderBrush`
- `IBrush SearchCurrentBackground`
- `IBrush SearchHighlightBackground`
- `IBrush SecondaryForeground`
- `IBrush SelectionBackground`
- `IBrush TableBorderBrush`
- `IBrush TableHeaderBackground`
- [`Alder.NativeMarkdown.UI.MarkdownTypography Typography`](Alder.NativeMarkdown.UI.MarkdownTypography.md)

## Methods and constructors / 方法与构造器

- `IBrush AlertBrush(string kind)` 提示块（NOTE / TIP / IMPORTANT / WARNING / CAUTION）的强调色。
- `double HeadingFontSize(int level)` 标题字号（1–6 级）。
- [`static Alder.NativeMarkdown.UI.Rendering.MarkdownStyle Resolve(Control control)`](Alder.NativeMarkdown.UI.Rendering.MarkdownStyle.md) 从控件可见的资源（Md.* 键）解析样式。
