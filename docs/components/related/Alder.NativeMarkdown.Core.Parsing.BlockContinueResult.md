# Alder.NativeMarkdown.Core.Parsing.BlockContinueResult

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Parsing`

自定义块级语法规则对后续行的续行判定结果。

## Values / 取值

- `None = 0` 不延续：关闭当前块，并将本行交回外层重新解析。
- `Continue = 1` 延续：保留本行内容（对容器递归解析，对原样块追加正文）。
- `ContinueDiscard = 2` 延续并丢弃本行（例如控制指令行）。
- `Break = 3` 处理本行内容后立即关闭当前块。
- `BreakDiscard = 4` 丢弃本行（例如结束围栏或结束标签行）并立即关闭当前块。
