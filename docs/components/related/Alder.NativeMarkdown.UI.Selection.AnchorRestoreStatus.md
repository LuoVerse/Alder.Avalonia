# Alder.NativeMarkdown.UI.Selection.AnchorRestoreStatus

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Selection`

## Values / 取值

- `Restored = 0` 已恢复到捕获时的位置。
- `Approximate = 1` 锚点所在的块已不存在，改为滚动到它之后最近的块（没有则最后一块）。
- `WrongDocument = 2` 锚点来自另一个文档（DocumentId 不同），没有恢复。
- `NoDocument = 3` 还没有应用任何快照，或文档没有块。
- `NoViewport = 4` 找不到外层滚动容器（ScrollViewer），没有恢复。
- `LayoutPending = 5` 目标块的视图还没有完成排版，没有恢复；等下一帧再试。
