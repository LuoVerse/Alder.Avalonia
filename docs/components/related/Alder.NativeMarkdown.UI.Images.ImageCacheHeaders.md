# Alder.NativeMarkdown.UI.Images.ImageCacheHeaders

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

响应中与缓存相关的头部。

## Properties / 属性

- `TimeSpan? Age` Age 头部。
- `DateTimeOffset? Date` Date 头部。
- `string? ETag`
- `DateTimeOffset? Expires` Expires 头部（解析成功时）。
- `bool ExpiresInvalid` 存在 Expires 头部但无法解析（按 HTTP 语义视为已过期）。
- `DateTimeOffset? LastModified`
- `TimeSpan? MaxAge` Cache-Control: max-age。
- `bool MustRevalidate` Cache-Control: must-revalidate（过期后重新验证失败时不得使用旧内容）。
- `bool NoCache` Cache-Control: no-cache（可存储，但每次使用前都要重新验证）。
- `bool NoStore` Cache-Control: no-store。
- [`Alder.NativeMarkdown.UI.Images.ImageCacheHeaders None`](Alder.NativeMarkdown.UI.Images.ImageCacheHeaders.md) 无任何缓存信息。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Images.ImageCacheHeaders <Clone>$()`](Alder.NativeMarkdown.UI.Images.ImageCacheHeaders.md)
- `TimeSpan? ExplicitFreshness(DateTimeOffset now)` 计算新鲜期：null 表示响应未给出显式新鲜度（由调用方套用默认值）。no-cache 返回 0。
- [`bool Equals(Alder.NativeMarkdown.UI.Images.ImageCacheHeaders? other)`](Alder.NativeMarkdown.UI.Images.ImageCacheHeaders.md)
