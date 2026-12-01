# Alder.NativeMarkdown.Core.Highlighting.ISyntaxHighlighter

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Highlighting`

代码高亮器。语言检测和创建会话可能在后台执行，且可由多个代码块并发调用。 同一个会话的更新和释放会串行执行。

## Methods and constructors / 方法与构造器

- `Alder.NativeMarkdown.Core.Highlighting.IHighlightSession CreateSession(string language, Alder.NativeMarkdown.Core.Highlighting.HighlightThemeKind theme)` · [`IHighlightSession`](Alder.NativeMarkdown.Core.Highlighting.IHighlightSession.md) · [`HighlightThemeKind`](Alder.NativeMarkdown.Core.Highlighting.HighlightThemeKind.md) 为一个代码块创建增量着色会话。
- [`ValueTuple<UInt32, UInt32> GetThemeColors(Alder.NativeMarkdown.Core.Highlighting.HighlightThemeKind theme)`](Alder.NativeMarkdown.Core.Highlighting.HighlightThemeKind.md) 主题的默认前景色和背景色（0xAARRGGBB），用于代码块底色与未着色文本。
- `bool SupportsLanguage(string? language)` 是否认识这个语言名（Markdown 围栏信息串的第一个词，如 "csharp"、"ts"、"py"）。
