# Alder.NativeMarkdown.UI.Images.ImageMemoryCache

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

已解码图片的内存缓存。键为（规范化地址，解码宽度档位），档位按 256px 向上取整，0 表示原始尺寸。 按解码字节估算（宽 × 高 × 4）做 LRU 淘汰，默认预算 96MB；被句柄引用的条目不会被淘汰。 同时记录原始像素尺寸，以及失败地址的负缓存（默认 5 分钟）。线程安全。

## Properties / 属性

- `long ByteBudget` 字节预算。
- `int Count` 当前缓存的条目数。
- `long CurrentBytes` 当前缓存的解码字节估算。
- `TimeSpan NegativeCacheDuration` 负缓存时长。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Images.ImageLease Add(string url, int bucket, IImage image, PixelSize decodedSize, PixelSize naturalSize)`](Alder.NativeMarkdown.UI.Images.ImageLease.md) 加入解码结果并返回一个句柄。若同键已存在，释放新图片并返回已有条目的句柄。 加入后按预算淘汰未被引用的最久未用条目。
- [`Alder.NativeMarkdown.UI.Images.ImageLease? TryAcquire(string url, int bucket)`](Alder.NativeMarkdown.UI.Images.ImageLease.md) 查找可用的解码结果：同档位、原始尺寸（档位 0）或更大档位都可满足请求。命中时返回新句柄并刷新 LRU。
- `bool TryGetFailure(string url, out string reason)` 查询负缓存；过期的记录会被移除。
- `bool TryGetPixelSize(string url, out PixelSize size)` 已知的原始像素尺寸（即使解码结果已被淘汰）。
- `new ImageMemoryCache(long byteBudget = 100663296, TimeSpan? negativeCacheDuration = null, TimeProvider? timeProvider = null)`
- `void AddFailure(string url, string reason)` 记录一次失败，在 NegativeCacheDuration 内不再重试。
- `void Clear()` 移除所有条目；仍被句柄引用的图片在最后一个句柄释放时才释放。负缓存一并清除。
- `void Dispose()`
- `void ForgetFailure(string url)` 清除某个地址的负缓存（例如用户点击“重试”）。
- `void RememberPixelSize(string url, PixelSize size)` 记录原始像素尺寸（例如从磁盘元数据读到）。
