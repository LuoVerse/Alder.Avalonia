# Alder.NativeMarkdown.Core.Parsing.BlockRuleKind

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Parsing`

自定义块级语法规则的内容形态。

## Values / 取值

- `SingleLine = 0` 单行闭合块（打开本行即结束）。
- `Container = 1` 容器块：内部子行继续按 Markdown 块与行内规则递归解析。
- `RawBody = 2` 原样文本块：内部行不按 Markdown 解析，原样保留为 Raw（或自定义块内容）。
