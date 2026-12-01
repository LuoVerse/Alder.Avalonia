# Alder.NativeMarkdown.UI.Images.ImageLoadResult

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

LoadAsync 的结果。加载成功时持有一个 ImageLease， 调用方用完（视图卸载或换图）后必须释放（释放本结果或其 Lease 均可）。

## Properties / 属性

- `string? Host` 需要同意的域名（NeedsConsent），用于占位显示与 Approve。
- [`Alder.NativeMarkdown.UI.Images.ImageLease? Lease`](Alder.NativeMarkdown.UI.Images.ImageLease.md) 图片句柄（仅 Loaded）。
- `PixelSize PixelSize` 原始像素尺寸（仅 Loaded）。
- `string? Reason` 失败或拒绝原因（Failed / Blocked）。
- [`Alder.NativeMarkdown.UI.Images.ImageLoadStatus Status`](Alder.NativeMarkdown.UI.Images.ImageLoadStatus.md)

## Methods and constructors / 方法与构造器

- [`static Alder.NativeMarkdown.UI.Images.ImageLoadResult Blocked(string reason)`](Alder.NativeMarkdown.UI.Images.ImageLoadResult.md)
- [`static Alder.NativeMarkdown.UI.Images.ImageLoadResult Failed(string reason)`](Alder.NativeMarkdown.UI.Images.ImageLoadResult.md)
- `static Alder.NativeMarkdown.UI.Images.ImageLoadResult Loaded(Alder.NativeMarkdown.UI.Images.ImageLease lease)` · [`ImageLoadResult`](Alder.NativeMarkdown.UI.Images.ImageLoadResult.md) · [`ImageLease`](Alder.NativeMarkdown.UI.Images.ImageLease.md)
- [`static Alder.NativeMarkdown.UI.Images.ImageLoadResult NeedsConsent(string host)`](Alder.NativeMarkdown.UI.Images.ImageLoadResult.md)
- `void Dispose()`
