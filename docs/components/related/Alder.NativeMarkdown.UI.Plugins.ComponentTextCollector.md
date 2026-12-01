# Alder.NativeMarkdown.UI.Plugins.ComponentTextCollector

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Plugins`

块级组件的复制 / 选区 / 搜索文本：按阅读顺序把片段交给 text。 片段的个数与顺序必须与组件视图在 OnUpdate 里消耗片段号（ref segment）的顺序完全一致。 在界面线程调用；只读模型，不要有副作用。

**Base type / 基类** `MulticastDelegate`

## Methods and constructors / 方法与构造器

- `IAsyncResult BeginInvoke(Alder.NativeMarkdown.Core.Model.ComponentBlock component, Alder.NativeMarkdown.UI.Plugins.ComponentTextContext text, AsyncCallback callback, object object)` · [`ComponentBlock`](Alder.NativeMarkdown.Core.Model.ComponentBlock.md) · [`ComponentTextContext`](Alder.NativeMarkdown.UI.Plugins.ComponentTextContext.md)
- `new ComponentTextCollector(object object, IntPtr method)`
- `void EndInvoke(IAsyncResult result)`
- `void Invoke(Alder.NativeMarkdown.Core.Model.ComponentBlock component, Alder.NativeMarkdown.UI.Plugins.ComponentTextContext text)` · [`ComponentBlock`](Alder.NativeMarkdown.Core.Model.ComponentBlock.md) · [`ComponentTextContext`](Alder.NativeMarkdown.UI.Plugins.ComponentTextContext.md)
