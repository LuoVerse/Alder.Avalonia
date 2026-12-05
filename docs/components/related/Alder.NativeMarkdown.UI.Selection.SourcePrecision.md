# Alder.NativeMarkdown.UI.Selection.SourcePrecision

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Selection`

源码位置与渲染位置的对应精度。目前只有块级：不细分到块内的行或字符。

## Values / 取值

- `Block = 0` 偏移落在返回的块区间内（块级精度）。
- `Nearest = 1` 偏移落在块与块之间（空行等）或文档末尾之后，结果是它之后最近的块（末尾之后则为最后一块）。
