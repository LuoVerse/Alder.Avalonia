# Alder.NativeMarkdown.UI.Extensions.HtmlColorMode

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Extensions`

HTML 颜色（color、background、<font color>）的处理方式。

## Values / 取值

- `Readable = 0` 使用作者颜色；文字颜色与所在背景对比度不足时（例如暗色主题中的 #333）改用主题文字色。
- `Exact = 1` 完全按作者颜色。
- `Ignore = 2` 忽略所有作者颜色，只用主题颜色。
