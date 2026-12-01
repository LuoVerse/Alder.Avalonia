# Alder.NativeMarkdown.UI.Extensions.ISourceProvider

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Extensions`

宿主提供引用来源（例如联网搜索结果）：按引用 id 返回标题、地址、网站名与摘要。 设置在 Sources；只在界面线程调用，应快速返回（结果由宿主预先准备好）。

**Derived or implementing types / 派生或实现类型** [`Alder.NativeMarkdown.UI.Extensions.DictionarySourceProvider`](Alder.NativeMarkdown.UI.Extensions.DictionarySourceProvider.md)

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Extensions.CitationSource? GetSource(string id)`](Alder.NativeMarkdown.UI.Extensions.CitationSource.md)
