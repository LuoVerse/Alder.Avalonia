# Alder.NativeMarkdown.UI.Extensions.MarkdownServices

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Extensions`

渲染扩展的集合：公式、代码高亮、图表、图片。通过可继承的附加属性 ServicesProperty 设置在窗口或任意祖先上，其下所有 Markdown 视图共用。

## Properties / 属性

- [`Alder.NativeMarkdown.UI.Extensions.CodeBlockOptions CodeBlocks`](Alder.NativeMarkdown.UI.Extensions.CodeBlockOptions.md) 代码块选项：行号、折叠、下载。
- `bool ContextMenu` 显示右键菜单（复制、复制为 Markdown、全选、查找）。
- [`Alder.NativeMarkdown.UI.Extensions.MarkdownServices Default`](Alder.NativeMarkdown.UI.Extensions.MarkdownServices.md)
- [`IReadOnlyList<Alder.NativeMarkdown.UI.Extensions.IDiagramRenderer> Diagrams`](Alder.NativeMarkdown.UI.Extensions.IDiagramRenderer.md) 兼容写法：等同于注册只提供图表渲染的插件。
- [`Alder.NativeMarkdown.Core.Highlighting.ISyntaxHighlighter? Highlighter`](Alder.NativeMarkdown.Core.Highlighting.ISyntaxHighlighter.md) 兼容写法：等同于注册一个只提供代码高亮的插件。
- [`Alder.NativeMarkdown.UI.Extensions.HtmlColorMode HtmlColors`](Alder.NativeMarkdown.UI.Extensions.HtmlColorMode.md) HTML 中作者指定的颜色如何处理（默认：按作者颜色，但与背景对比度不足时改用主题颜色）。
- `string? ImageBaseUri` 相对图片地址（如 images/a.png）的基准目录或地址，可继承：设在会话视图 / 文档预览上， 通常为项目根目录。本地文件还需在 AllowedFileRoots 中放行。
- [`Alder.NativeMarkdown.UI.Images.ImagePipeline Images`](Alder.NativeMarkdown.UI.Images.ImagePipeline.md) 图片管线（加载策略、内存 / 磁盘缓存）。默认是进程共享的仅内存缓存实例； 宿主通常自建一个带磁盘缓存目录的实例（并负责释放）。
- [`Alder.NativeMarkdown.UI.Extensions.LinkPolicy Links`](Alder.NativeMarkdown.UI.Extensions.LinkPolicy.md) 链接安全策略：允许的协议、确认要求。
- [`Alder.NativeMarkdown.UI.Extensions.IMathRenderer? Math`](Alder.NativeMarkdown.UI.Extensions.IMathRenderer.md) 兼容写法：等同于注册一个只提供公式的插件。
- [`Func<Alder.NativeMarkdown.UI.Selection.MarkdownMenuCommand, string> MenuText`](Alder.NativeMarkdown.UI.Selection.MarkdownMenuCommand.md) 右键菜单文字（每次打开菜单时调用，可随界面语言变化）。
- [`IReadOnlyList<Alder.NativeMarkdown.UI.Plugins.IMarkdownPlugin> Plugins`](Alder.NativeMarkdown.UI.Plugins.IMarkdownPlugin.md) 插件（公式、高亮、图表、组件等）。内置组件（details、think、kbd、引用等）总是启用。
- [`Alder.NativeMarkdown.Core.Parsing.MarkdownProfile Profile`](Alder.NativeMarkdown.Core.Parsing.MarkdownProfile.md) 与插件匹配的 Markdown 方言。文档最好用 CreateDocument / CreateStream / CreateEntry 创建； 自己 new 时要传入它，否则插件登记的组件标签不会被解析。插件都不改语法时它就是 Default。
- [`Alder.NativeMarkdown.UI.Plugins.PluginRegistry Registry`](Alder.NativeMarkdown.UI.Plugins.PluginRegistry.md) 汇总后的插件注册表（首次访问时构建，只构建一次，任意线程访问都得到同一个实例）。 插件配置失败时抛出 PluginConfigurationException，之后每次访问都重新抛出同一个异常，不会重试。
- [`Alder.NativeMarkdown.UI.Extensions.MarkdownServices Services`](Alder.NativeMarkdown.UI.Extensions.MarkdownServices.md)
- [`Alder.NativeMarkdown.UI.Extensions.ISourceProvider? Sources`](Alder.NativeMarkdown.UI.Extensions.ISourceProvider.md) 引用来源（<Citation id> 悬停卡片与点击），没有时只显示标签。

## Events / 事件

- [`Diagnostic (Action<Alder.NativeMarkdown.UI.Plugins.PluginDiagnostic>)`](Alder.NativeMarkdown.UI.Plugins.PluginDiagnostic.md) 运行期诊断（目前是 ProfileMismatch：宿主自己创建的文档没有用这组服务的方言）。 在界面线程触发；同一个文档只报告一次。同时写入 Trace。 构建期的诊断见 Diagnostics。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Streaming.StreamingDocument CreateDocument()`](Alder.NativeMarkdown.Core.Streaming.StreamingDocument.md) 用这组服务的方言创建文档。
- [`Alder.NativeMarkdown.UI.Extensions.IDiagramRenderer? FindDiagramRenderer(string? language)`](Alder.NativeMarkdown.UI.Extensions.IDiagramRenderer.md)
- `Alder.NativeMarkdown.UI.MarkdownStream CreateStream(Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions? pacing = null, bool smooth = true, TimeSpan? fadeDuration = null)` · [`MarkdownStream`](Alder.NativeMarkdown.UI.MarkdownStream.md) · [`StreamPacerOptions`](Alder.NativeMarkdown.Core.Pacing.StreamPacerOptions.md) 用这组服务的方言创建流式回答（参数同 MarkdownStream 的构造函数）。
- [`Alder.NativeMarkdown.UI.Transcript.MarkdownEntry CreateDeferredEntry(string markdown, object? tag = null)`](Alder.NativeMarkdown.UI.Transcript.MarkdownEntry.md) 用这组服务的方言创建按需解析的会话消息（同 FromTextDeferred）。
- [`Alder.NativeMarkdown.UI.Transcript.MarkdownEntry CreateEntry(string markdown, object? tag = null)`](Alder.NativeMarkdown.UI.Transcript.MarkdownEntry.md) 用这组服务的方言创建静态会话消息（同 FromText）。
- [`static Alder.NativeMarkdown.UI.Extensions.MarkdownServices GetServices(AvaloniaObject target)`](Alder.NativeMarkdown.UI.Extensions.MarkdownServices.md)
- `static string ResolveImageUrl(string url, string? baseUri)` 把图片地址解析为绝对地址：相对路径按 baseUri 解析，绝对文件路径转为 file: 地址。
- `static string? GetImageBaseUri(AvaloniaObject target)`
- `static void SetImageBaseUri(AvaloniaObject target, string? value)`
- [`static void SetServices(AvaloniaObject target, Alder.NativeMarkdown.UI.Extensions.MarkdownServices value)`](Alder.NativeMarkdown.UI.Extensions.MarkdownServices.md)
