# Alder.NativeMarkdown.UI.Images.ImageDiskCacheEntry

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

磁盘缓存中一张图片的元数据（<sha256>.json）。

## Properties / 属性

- `string? ContentType`
- `string? ETag`
- `DateTime ExpiresUtc` 过期时间（UTC）；此后使用前需要重新验证。
- `double FreshnessSeconds` 新鲜期（秒），304 响应未带缓存头时沿用。
- `bool HasValidators` 是否带有可用于条件请求的校验器（ETag 或 Last-Modified）。
- `DateTime LastAccessUtc` 最近访问时间（UTC），用于 LRU 清理。
- `DateTimeOffset? LastModified`
- `bool MustRevalidate` must-revalidate：过期且重新验证失败时不得使用旧内容。
- `int PixelHeight`
- `int PixelWidth`
- `long Size` 原始字节数。
- `string? SourceVersion` 缩略图条目：生成它时原图的版本（本地文件为大小与修改时间，远程为原图缓存条目的校验信息）；不一致即失效。
- `string Url` 规范化地址。
- `int Version` 格式版本。
