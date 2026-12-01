# Alder.NativeMarkdown.Core.Remend.RemendOptions

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Remend`

Complete 的配置。除 InlineKatex 外各项默认开启，设为 false 关闭对应补全。

## Properties / 属性

- `bool Bold` 补全粗体（**text → **text**）。
- `bool BoldItalic` 补全粗斜体（***text → ***text***）。
- `bool ComparisonOperators` 转义列表项中的比较运算符（- > 25 → - \> 25）。
- [`Alder.NativeMarkdown.Core.Remend.RemendOptions Default`](Alder.NativeMarkdown.Core.Remend.RemendOptions.md) 默认配置。
- [`IReadOnlyList<Alder.NativeMarkdown.Core.Remend.RemendHandler>? Handlers`](Alder.NativeMarkdown.Core.Remend.RemendHandler.md) 自定义 handler，与内置 handler 一起按优先级排序执行。
- `bool HtmlTags` 去掉末尾未完成的 HTML 标签（text <custom → text）。
- `bool Images` 补全图片（![alt](url → ![alt](streammark:incomplete-image)）。
- `bool InlineCode` 补全行内代码。
- `bool InlineKatex` 补全行内公式（$equation → $equation$）。默认关闭：单个 $ 常是货币符号。
- `bool Italic` 补全斜体（*text / _text）。
- `bool Katex` 补全块级公式（$$equation → $$equation$$）。
- [`Alder.NativeMarkdown.Core.Remend.LinkMode LinkMode`](Alder.NativeMarkdown.Core.Remend.LinkMode.md) 未完成链接的处理方式。
- `bool Links` 补全链接与图片（[text](url → [text](streammark:incomplete-link)）。
- `bool SetextHeadings` 处理未完成的 setext 标题下划线。
- `bool SingleTilde` 转义单词字符之间的单个 ~（20~25 → 20\~25）。
- `bool Strikethrough` 补全删除线（~~text → ~~text~~）。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Remend.RemendOptions <Clone>$()`](Alder.NativeMarkdown.Core.Remend.RemendOptions.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Remend.RemendOptions? other)`](Alder.NativeMarkdown.Core.Remend.RemendOptions.md)
