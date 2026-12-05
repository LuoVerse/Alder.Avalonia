# Alder.NativeMarkdown.Core.Parsing.ComponentKind

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Parsing`

## Values / 取值

- `Block = 0` 块级容器：开始标签位于行首，内部按 Markdown 解析，直到对应的结束标签（可跨空行、可嵌套）。
- `InlinePair = 1` 成对的行内组件：<cite>文字</cite>，内部按行内 Markdown 解析。
- `SelfClosing = 2` 自闭合的行内组件：<Citation id="1" />（也接受不带斜杠的空元素写法）。
