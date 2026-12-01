# Alder.NativeMarkdown.UI.Images.ImageLease

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

已解码图片的句柄。持有期间图片不会被淘汰或释放；最后一个句柄释放、且条目已被淘汰时才真正释放图片。 每个句柄只能 Dispose 一次（重复调用无效果）。线程安全。

## Properties / 属性

- `PixelSize DecodedSize` 实际解码的像素尺寸（按宽度档位缩小后可能小于原始尺寸）。
- `IImage Image` 解码后的图片。释放句柄后不应再使用。
- `PixelSize PixelSize` 图片原始像素尺寸（未缩放）。
- `string Url` 规范化后的地址。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Images.ImageLease AddRef()`](Alder.NativeMarkdown.UI.Images.ImageLease.md) 再取得一个独立的句柄（例如交给另一个视图）。
- `void Dispose()`
- `void Evict()` 把这张解码图移出内存缓存，之后的请求不再命中（例如查看器临时加载的原图）；图片在最后一个句柄释放时释放。
