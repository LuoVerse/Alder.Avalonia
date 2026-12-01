# Alder.NativeMarkdown.UI.Images.ImageDiskCache

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

图片磁盘缓存：原始字节存为 <dir>/<sha256(地址)>.bin，元数据存为同名 .json。 写入先写临时文件再原子改名；读取遇到 IO 冲突时重试，遇到损坏的元数据时删除整对文件， 因此多个进程可以共用同一目录。容量超过上限（默认 512MB）时在后台按最近访问时间做 LRU 清理， 启动时也会清理一次。线程安全。

## Properties / 属性

- `string DirectoryPath` 缓存目录（绝对路径）。
- `long MaxBytes` 容量上限。

## Methods and constructors / 方法与构造器

- `Task ClearAsync()` 清空缓存目录中由本缓存创建的文件。
- `Task RemoveAsync(string url)` 删除一张图片。
- `Task TrimAsync()` 立即执行一次清理（容量超限时按最近访问时间淘汰），并等待完成。
- [`Task UpdateAsync(Alder.NativeMarkdown.UI.Images.ImageDiskCacheEntry entry, CancellationToken cancellationToken = null)`](Alder.NativeMarkdown.UI.Images.ImageDiskCacheEntry.md) 只更新元数据（例如 304 之后刷新过期时间）。
- [`Task WriteAsync(string url, Byte[] data, Alder.NativeMarkdown.UI.Images.ImageDiskCacheEntry entry, CancellationToken cancellationToken = null)`](Alder.NativeMarkdown.UI.Images.ImageDiskCacheEntry.md) 写入（或替换）一张图片的字节与元数据，之后按需在后台清理。
- [`Task<Alder.NativeMarkdown.UI.Images.ImageDiskCacheHit?> TryReadAsync(string url, CancellationToken cancellationToken = null)`](Alder.NativeMarkdown.UI.Images.ImageDiskCacheHit.md) 读取缓存的字节与元数据，并更新最近访问时间。未命中或文件不一致时返回 null。
- `Task<long> GetSizeAsync()` 缓存占用的总字节数（数据与元数据）。
- [`bool IsFresh(Alder.NativeMarkdown.UI.Images.ImageDiskCacheEntry entry)`](Alder.NativeMarkdown.UI.Images.ImageDiskCacheEntry.md) 元数据是否仍新鲜（无需重新验证）。
- [`bool TryGetEntry(string url, out Alder.NativeMarkdown.UI.Images.ImageDiskCacheEntry entry)`](Alder.NativeMarkdown.UI.Images.ImageDiskCacheEntry.md) 同步读取元数据（用于排版占位时取像素尺寸），不更新访问时间。
- `new ImageDiskCache(string directory, long maxBytes = 536870912, TimeProvider? timeProvider = null)`
- `static string HashKey(string url)` 地址对应的文件名主干：SHA256(UTF-8 地址) 的小写十六进制。
