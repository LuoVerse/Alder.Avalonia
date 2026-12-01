# Alder.NativeMarkdown.UI.Plugins.BlockStateStore

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Plugins`

块级界面状态（展开 / 折叠、换行、图表与源码切换、滚动位置等），按 (顶层块 key, 状态名) 保存。 每个文档一份，独立于视图：视图被虚拟化回收后再出现、或样式变化重建视图时，状态得以保留。 源码只追加，块 key（源码起点）稳定；宿主整篇替换文本（MarkdownView.RefreshMarkdown）时由 Remap 搬到新 key。只在界面线程访问。

## Methods and constructors / 方法与构造器

- `T? Get<T>(int blockKey, string name, T? fallback)`
- `void Clear()`
- `void Remap(Func<int, int?> map)` 文档被编辑、块的 key（源码偏移）变了时搬运状态：map 返回旧 key 对应的新 key， 返回 null 表示那个块已经不存在，它的状态被丢弃。
- `void Set<T>(int blockKey, string name, T value)`
