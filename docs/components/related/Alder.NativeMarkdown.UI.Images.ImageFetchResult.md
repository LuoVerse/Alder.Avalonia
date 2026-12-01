# Alder.NativeMarkdown.UI.Images.ImageFetchResult

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

获取结果。

## Properties / 属性

- [`Alder.NativeMarkdown.UI.Images.ImageCacheHeaders Cache`](Alder.NativeMarkdown.UI.Images.ImageCacheHeaders.md) 缓存头部（Ok 与 NotModified）。
- `string? ContentType` Content-Type（不含参数，小写）。
- `Byte[]? Data` 原始字节（仅 Ok）。
- `string? Error` 失败或拒绝原因。
- [`Alder.NativeMarkdown.UI.Images.ImageFetchStatus Status`](Alder.NativeMarkdown.UI.Images.ImageFetchStatus.md)

## Methods and constructors / 方法与构造器

- [`static Alder.NativeMarkdown.UI.Images.ImageFetchResult Blocked(string reason)`](Alder.NativeMarkdown.UI.Images.ImageFetchResult.md)
- [`static Alder.NativeMarkdown.UI.Images.ImageFetchResult Failed(string error)`](Alder.NativeMarkdown.UI.Images.ImageFetchResult.md)
- `static Alder.NativeMarkdown.UI.Images.ImageFetchResult NotModified(Alder.NativeMarkdown.UI.Images.ImageCacheHeaders? cache = null)` · [`ImageFetchResult`](Alder.NativeMarkdown.UI.Images.ImageFetchResult.md) · [`ImageCacheHeaders`](Alder.NativeMarkdown.UI.Images.ImageCacheHeaders.md)
- `static Alder.NativeMarkdown.UI.Images.ImageFetchResult Ok(Byte[] data, string? contentType, Alder.NativeMarkdown.UI.Images.ImageCacheHeaders? cache = null)` · [`ImageFetchResult`](Alder.NativeMarkdown.UI.Images.ImageFetchResult.md) · [`ImageCacheHeaders`](Alder.NativeMarkdown.UI.Images.ImageCacheHeaders.md)
