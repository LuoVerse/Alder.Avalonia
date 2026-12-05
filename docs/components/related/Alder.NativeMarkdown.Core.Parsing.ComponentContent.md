# Alder.NativeMarkdown.Core.Parsing.ComponentContent

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Parsing`

块级组件内部内容的处理方式。

## Values / 取值

- `Markdown = 0` 内部按 Markdown 解析，结果在 Children。
- `Raw = 1` 内部原样保留（数据而非 Markdown，例如 <tool-call>{json}</tool-call>），结果在 Raw。 遇到第一个结束标签即结束（不支持同名嵌套）；结束标签须在行尾（独占一行，或跟在内容后面）。
