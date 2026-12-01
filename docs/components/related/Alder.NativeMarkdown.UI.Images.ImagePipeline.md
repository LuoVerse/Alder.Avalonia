# Alder.NativeMarkdown.UI.Images.ImagePipeline

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

图片加载管线，每个宿主一份。流程：规范化地址 → 内存缓存 → 合并进行中的同一请求 → 磁盘缓存（新鲜直接用；过期则条件请求重新验证）→ 获取 → 后台解码（按宽度档位缩小）→ 写回两级缓存。 所有公开成员都可以在任意线程调用。

## Properties / 属性

- `double? DecodeDensity` 文档内图片的解码密度上限（见 DecodeDensity）。修改后对之后排版的图片生效。
- [`Alder.NativeMarkdown.UI.Images.ImageDiskCache? Disk`](Alder.NativeMarkdown.UI.Images.ImageDiskCache.md) 磁盘缓存；未提供目录时为 null。宿主可用它的 ClearAsync / GetSizeAsync 做设置页。
- [`Alder.NativeMarkdown.UI.Images.ImageMemoryCache Memory`](Alder.NativeMarkdown.UI.Images.ImageMemoryCache.md) 内存缓存。
- [`Alder.NativeMarkdown.UI.Images.ImagePolicy Policy`](Alder.NativeMarkdown.UI.Images.ImagePolicy.md) 当前策略。可随时替换（例如设置页修改），对之后的请求生效。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Images.ImageLease? TryGetCached(string url, int decodeWidth)`](Alder.NativeMarkdown.UI.Images.ImageLease.md) 同步查询内存缓存（不发起任何加载），命中时返回新句柄，用于渲染时立即显示已加载的图片。
- [`Task<Alder.NativeMarkdown.UI.Images.ImageLoadResult> LoadAsync(string url, int decodeWidth, CancellationToken cancellationToken = null)`](Alder.NativeMarkdown.UI.Images.ImageLoadResult.md) 加载图片。decodeWidth 是显示所需的物理像素宽度（0 = 原始尺寸），按 256px 档位解码。 取消只影响本次等待：底层获取会继续完成并写入缓存，之后的请求直接命中。 返回 Loaded 时调用方负责释放结果。
- `bool IsApproved(string host)` 该域名是否已被用户同意。
- `bool TryGetPixelSize(string url, out PixelSize size)` 同步取得原始像素尺寸（不解码、不联网）：依次查内存记录、磁盘元数据、data: URI 文件头。 用于在图片加载前按正确宽高比占位。
- [`new ImagePipeline(Alder.NativeMarkdown.UI.Images.ImagePipelineOptions? options = null)`](Alder.NativeMarkdown.UI.Images.ImagePipelineOptions.md)
- `static int GetDecodeBucket(int decodeWidth)` 宽度档位：按 256px 向上取整，0 表示原始尺寸。decodeWidth 是物理像素（逻辑宽度 × 渲染缩放）。
- `static string? NormalizeUrl(string url)` 规范化地址：去掉首尾空白与片段（#...），协议和域名小写、去掉默认端口；data: URI 原样保留。 相对地址或无法解析时返回 null。
- `void Approve(string host)` 用户同意加载该域名的图片（AutoLoad = false 时）。
- `void Dispose()`
- `void ForgetFailure(string url)` 清除某地址的失败记录，下次请求会重新获取（“重试”按钮）。
