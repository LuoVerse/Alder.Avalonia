# Alder.NativeMarkdown.UI.TaskToggleRequestedEventArgs

**Namespace / 命名空间** `Alder.NativeMarkdown.UI`

宿主启用任务交互（IsTaskInteractionEnabled）后，用户点击或用键盘激活任务复选框时发出的请求。 StreamMark 不会写文件，也不会改动快照：宿主自行决定接受或拒绝，接受就修改自己的原文 （并记入撤销栈、保存），再把新文本交给视图；拒绝则什么都不用做，视图的勾选状态不会变。

只在快照已经完整（IsComplete）时发出；流式输出中源码还会变化，点击会被忽略。 宿主异步处理请求时，用 IsCurrent 检查它是否已经过期。

**Base type / 基类** `EventArgs`

## Properties / 属性

- `int DocumentId` 请求发出时 DocumentId 的值。
- `bool IsChecked` 当前是否已勾选。
- [`Alder.NativeMarkdown.Core.Model.SourceRange Marker`](Alder.NativeMarkdown.Core.Model.SourceRange.md) 任务标记 [ ] / [x] 在源码中的区间（3 个字符，UTF-16 偏移，与 SourceRange 的其他用法相同）。
- `bool RequestedChecked` 用户想要的状态（与 IsChecked 相反）。
- `long Version` 请求所基于的快照版本（DocumentSnapshot.Version）。

## Methods and constructors / 方法与构造器

- [`new TaskToggleRequestedEventArgs(int documentId, long version, Alder.NativeMarkdown.Core.Model.SourceRange marker, bool isChecked)`](Alder.NativeMarkdown.Core.Model.SourceRange.md)
- `string? ApplyTo(string source)` 把 source 中的标记改成 RequestedChecked：只替换方括号里的那一个字符， 其余文本、缩进和换行（包括 CRLF）原样保留。source 必须是发出请求时的那份源码； 标记处的文字与 IsChecked 不符（源码已经变了）时返回 null。
