# Alder.NativeMarkdown.UI.Selection.SourceNavigationStatus

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Selection`

## Values / 取值

- `Navigated = 0` 已滚动到目标。
- `NoDocument = 1` 还没有应用任何快照（刚设置 Markdown 时就是这样），或文档没有块。
- `OutOfRange = 2` 偏移为负，或超过当前快照的源码长度。
- `LayoutPending = 3` 目标块的视图还没有完成排版，没有滚动；等下一帧再试。
