# Alder.NativeMarkdown.Core.Highlighting.IHighlightSession

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Highlighting`

一个代码块的着色会话。流式中代码只在末尾增长：会话应缓存每个完整行结束时的语法状态， 只为新增的完整行和最后一个未完成的行重新着色。

## Methods and constructors / 方法与构造器

- [`IReadOnlyList<ImmutableArray<Alder.NativeMarkdown.Core.Highlighting.HighlightToken>> Update(string code)`](Alder.NativeMarkdown.Core.Highlighting.HighlightToken.md) 用完整的代码文本更新，返回每一行（支持 LF、CRLF 与 CR）的着色片段。 若新文本不是旧文本的追加（例如被替换），会话应从变化处重新着色。
