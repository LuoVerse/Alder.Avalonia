# Alder.NativeMarkdown.Core.Model.InlineStyle

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Model`

行内样式标志，可叠加。

## Values / 取值

Flags can be combined. / 标志值可以组合。

- `None = 0` 无附加行内样式。
- `Bold = 1` 粗体强调。
- `Italic = 2` 斜体强调。
- `Strikethrough = 4` 删除线。
- `Code = 8` 行内代码。
- `Link = 16` 具有链接目标的文字。
- `Superscript = 32` 上标。
- `Subscript = 64` 下标。
- `Keyboard = 128` 键盘按键标记。
- `FootnoteReference = 256` 脚注引用。
- `IncompleteLink = 512` 未闭合（流式中由 remend 补全）的链接，渲染为占位样式且不可点击。
- `Mark = 1024` 高亮（<mark>）。
- `Underline = 2048` 下划线。
