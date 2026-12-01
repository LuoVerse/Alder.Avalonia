# Alder.NativeMarkdown.UI.Plugins.BlockActionDescriptor

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Plugins`

块头部操作。AppliesTo 在视图拿到新的渲染上下文、首次显示，或代码块的信息串变化时求值， 不在每次内容更新时求值；它与 Execute 都在界面线程调用。

## Properties / 属性

- [`Func<Alder.NativeMarkdown.Core.Model.MarkdownBlock, bool> AppliesTo`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md)
- [`Func<Alder.NativeMarkdown.UI.Plugins.BlockActionContext, Task> Execute`](Alder.NativeMarkdown.UI.Plugins.BlockActionContext.md)
- `object Icon`
- `string Id`
- `string Label`
- [`Alder.NativeMarkdown.UI.Plugins.BlockActionTargets Targets`](Alder.NativeMarkdown.UI.Plugins.BlockActionTargets.md) 出现在哪类块上（默认只有代码块，与早期版本一致）。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Plugins.BlockActionDescriptor <Clone>$()`](Alder.NativeMarkdown.UI.Plugins.BlockActionDescriptor.md)
- [`bool Equals(Alder.NativeMarkdown.UI.Plugins.BlockActionDescriptor? other)`](Alder.NativeMarkdown.UI.Plugins.BlockActionDescriptor.md)
- `new BlockActionDescriptor(string Id, string Label, object Icon, Func<Alder.NativeMarkdown.Core.Model.MarkdownBlock, bool> AppliesTo, Func<Alder.NativeMarkdown.UI.Plugins.BlockActionContext, Task> Execute)` · [`MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md) · [`BlockActionContext`](Alder.NativeMarkdown.UI.Plugins.BlockActionContext.md)
- `void Deconstruct(out string Id, out string Label, out object Icon, out Func<Alder.NativeMarkdown.Core.Model.MarkdownBlock, bool> AppliesTo, out Func<Alder.NativeMarkdown.UI.Plugins.BlockActionContext, Task> Execute)` · [`MarkdownBlock`](Alder.NativeMarkdown.Core.Model.MarkdownBlock.md) · [`BlockActionContext`](Alder.NativeMarkdown.UI.Plugins.BlockActionContext.md)
