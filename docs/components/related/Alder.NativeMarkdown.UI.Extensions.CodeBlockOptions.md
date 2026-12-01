# Alder.NativeMarkdown.UI.Extensions.CodeBlockOptions

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Extensions`

代码块的显示选项（CodeBlocks）。

## Properties / 属性

- `int CollapseAfterLines` 超过这个行数的已完成代码块默认折叠（0 表示从不折叠）。流式输出中的代码块不折叠。
- `Func<string> CollapseText` 展开后折叠栏的文字（每次显示时调用）。
- `int CollapsedLines` 折叠时显示的行数。
- [`Alder.NativeMarkdown.UI.Extensions.CodeBlockOptions Default`](Alder.NativeMarkdown.UI.Extensions.CodeBlockOptions.md)
- [`Alder.NativeMarkdown.UI.Rendering.DiffViewMode DiffMode`](Alder.NativeMarkdown.UI.Rendering.DiffViewMode.md) ```diff / ```patch 的默认显示方式（用户在头部切换后按块保存）。
- [`Func<Alder.NativeMarkdown.UI.Rendering.DiffViewMode, string> DiffModeText`](Alder.NativeMarkdown.UI.Rendering.DiffViewMode.md) diff 头部切换按钮的提示：参数为要切换到的显示方式（每次显示时调用）。
- `double DiffSplitMinWidth` 并排视图所需的最小宽度，更窄时以统一视图显示。
- `Func<int, string> ExpandText` 折叠栏文字：参数为总行数。每次显示时调用，可随界面语言变化。
- [`Func<Alder.NativeMarkdown.UI.Extensions.CodeSaveRequest, Task>? Save`](Alder.NativeMarkdown.UI.Extensions.CodeSaveRequest.md) 保存代码的处理函数。为 null 时用窗口的 IStorageProvider.SaveFilePickerAsync 选择文件并写入 UTF-8 文本。
- `bool ShowDownload` 头部显示"下载"按钮。
- `bool ShowHeader` 显示代码语言及顶部工具栏。紧凑的工具参数可直接显示代码。
- `bool ShowLineNumbers` 显示行号。围栏信息带起始行（```cs src/App.cs#L10-20）时从该行开始编号。
- `bool ShowWrapToggle` 显示手动切换代码换行的按钮。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Extensions.CodeBlockOptions <Clone>$()`](Alder.NativeMarkdown.UI.Extensions.CodeBlockOptions.md)
- [`bool Equals(Alder.NativeMarkdown.UI.Extensions.CodeBlockOptions? other)`](Alder.NativeMarkdown.UI.Extensions.CodeBlockOptions.md)
