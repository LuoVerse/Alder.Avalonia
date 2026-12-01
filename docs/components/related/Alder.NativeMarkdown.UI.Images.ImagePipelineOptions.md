# Alder.NativeMarkdown.UI.Images.ImagePipelineOptions

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

ImagePipeline 的构造选项。

## Properties / 属性

- `double? DecodeDensity` 文档内图片的解码密度上限：每个逻辑像素最多解码多少物理像素（之后可通过 DecodeDensity 修改）。 null 表示按窗口渲染缩放解码（Retina 上为 2，最清晰）；1 表示按逻辑尺寸解码，Retina 上内存约为 1/4，画面略软。 只影响文档内显示，点击图片打开的查看器始终加载原图。
- `string? DiskCacheDirectory` 磁盘缓存目录；null 表示不启用磁盘缓存。
- `long DiskCacheMaxBytes` 磁盘缓存容量上限，默认 512MB。
- `bool DiskThumbnails` 磁盘缩略图：按宽度档位缩小解码（或栅格化 SVG）后，把结果编码存进磁盘缓存，再次打开时直接读缩略图， 不再解码原图（避免整张原图解码的内存峰值与耗时）。需要 DiskCacheDirectory；默认开启。 本地文件按大小与修改时间、远程图片按原图缓存条目判断缩略图是否失效。
- [`IReadOnlyList<Alder.NativeMarkdown.UI.Images.IImageFetcher> Fetchers`](Alder.NativeMarkdown.UI.Images.IImageFetcher.md) 宿主注册的获取器（自定义协议或替换内置实现），优先于内置的 data:/https:/file:。
- `HttpMessageHandler? HttpHandler` 内置 https 获取器使用的处理器（例如设置代理）；null 表示默认 SocketsHttpHandler。必须关闭自动重定向。
- `long MemoryBudgetBytes` 内存缓存的解码字节预算，默认 96MB。
- `TimeSpan NegativeCacheDuration` 失败地址的负缓存时长，默认 5 分钟。
- [`Alder.NativeMarkdown.UI.Images.ImagePolicy Policy`](Alder.NativeMarkdown.UI.Images.ImagePolicy.md) 初始策略（之后可通过 Policy 修改）。
- [`Alder.NativeMarkdown.UI.Images.ISvgRasterizer? SvgRasterizer`](Alder.NativeMarkdown.UI.Images.ISvgRasterizer.md) SVG 栅格化器（例如 StreamMark.Mermaid 的 SvgImageRasterizer）；null 表示不支持 SVG。
- [`Alder.NativeMarkdown.UI.Images.IImageEncoder? ThumbnailEncoder`](Alder.NativeMarkdown.UI.Images.IImageEncoder.md) 缩略图编码器（例如 StreamMark.Mermaid 的 WebP 编码器）；null 表示用 Avalonia 编码为 PNG。
- `TimeProvider? TimeProvider` 时钟（测试可注入）；null 表示系统时钟。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Images.ImagePipelineOptions <Clone>$()`](Alder.NativeMarkdown.UI.Images.ImagePipelineOptions.md)
- [`bool Equals(Alder.NativeMarkdown.UI.Images.ImagePipelineOptions? other)`](Alder.NativeMarkdown.UI.Images.ImagePipelineOptions.md)
