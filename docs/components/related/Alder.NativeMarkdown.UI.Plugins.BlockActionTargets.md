# Alder.NativeMarkdown.UI.Plugins.BlockActionTargets

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Plugins`

块操作出现在哪类块的头部。

## Values / 取值

Flags can be combined. / 标志值可以组合。

- `Code = 1` 代码块（AppliesTo 收到 CodeBlock）。
- `Table = 2` 表格（收到 TableBlock；按钮与复制、全屏一起在悬停时出现）。
- `Diagram = 4` 已渲染为图表的代码块（收到 CodeBlock）。
