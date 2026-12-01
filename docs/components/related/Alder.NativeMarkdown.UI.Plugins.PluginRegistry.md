# Alder.NativeMarkdown.UI.Plugins.PluginRegistry

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Plugins`

汇总后的插件注册表（不可变）：渲染层据此分派；Profile 供文档解析使用。

## Properties / 属性

- [`ImmutableArray<Alder.NativeMarkdown.UI.Plugins.BlockActionDescriptor> BlockActions`](Alder.NativeMarkdown.UI.Plugins.BlockActionDescriptor.md)
- [`ImmutableArray<Alder.NativeMarkdown.UI.Plugins.PluginDiagnostic> Diagnostics`](Alder.NativeMarkdown.UI.Plugins.PluginDiagnostic.md) 构建注册表时记录的诊断（例如同名登记被后来的插件覆盖）。
- [`ImmutableArray<Alder.NativeMarkdown.UI.Extensions.IDiagramRenderer> Diagrams`](Alder.NativeMarkdown.UI.Extensions.IDiagramRenderer.md)
- [`Alder.NativeMarkdown.Core.Highlighting.ISyntaxHighlighter? Highlighter`](Alder.NativeMarkdown.Core.Highlighting.ISyntaxHighlighter.md)
- [`Alder.NativeMarkdown.UI.Extensions.IMathRenderer? Math`](Alder.NativeMarkdown.UI.Extensions.IMathRenderer.md)
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfile Profile`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfile.md) 与这些插件匹配的 Markdown 方言：宿主创建文档时应传入，否则插件注册的组件标签不会被解析。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Extensions.IDiagramRenderer? FindDiagramRenderer(string? language)`](Alder.NativeMarkdown.UI.Extensions.IDiagramRenderer.md)
- [`Alder.NativeMarkdown.UI.Plugins.ComponentTextCollector? FindComponentText(string name)`](Alder.NativeMarkdown.UI.Plugins.ComponentTextCollector.md) 组件登记的复制文本收集器；没有时按默认规则（子块按序）收集。
- [`Alder.NativeMarkdown.UI.Plugins.IInlineComponentRenderer? FindInlineComponent(string name)`](Alder.NativeMarkdown.UI.Plugins.IInlineComponentRenderer.md)
- `ImmutableArray<Alder.NativeMarkdown.UI.Plugins.BlockActionDescriptor> ActionsFor(Alder.NativeMarkdown.UI.Plugins.BlockActionTargets target)` · [`BlockActionDescriptor`](Alder.NativeMarkdown.UI.Plugins.BlockActionDescriptor.md) · [`BlockActionTargets`](Alder.NativeMarkdown.UI.Plugins.BlockActionTargets.md) 某一类块头部的操作（构建时按 Targets 分好组，视图只遍历自己那一组）。 传入多个标志时返回登记了其中任一类的操作。
- `bool TryGetBlockComponent(string name, out Func<Alder.NativeMarkdown.Core.Model.ComponentBlock, Alder.NativeMarkdown.UI.Rendering.BlockView> factory)` · [`ComponentBlock`](Alder.NativeMarkdown.Core.Model.ComponentBlock.md) · [`BlockView`](Alder.NativeMarkdown.UI.Rendering.BlockView.md)
