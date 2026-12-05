# Alder.NativeMarkdown.UI.Rendering.DiffViewMode

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

diff 的显示方式。

## Values / 取值

- `Markdown = 0` 与 GitHub Markdown 中的 ```diff 一致（默认）：原样逐行显示，+ 行绿底、- 行红底、@@ 行淡蓝底， 文件头等元数据行为灰色；没有行号、文件标题栏与统计。
- `Unified = 1` 统一视图：旧 / 新两列行号，删除与新增行上下排列。
- `Split = 2` 并排视图：左旧右新，删除与新增行配对对齐。
