# Alder.NativeMarkdown.UI.Images.ISvgRasterizer

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

把 SVG 字节栅格化为位图（在线程池上调用，必须线程安全）。

## Methods and constructors / 方法与构造器

- `Bitmap? Rasterize(Byte[] svg, int targetWidth, out PixelSize naturalSize)` 栅格化。targetWidth 为期望的像素宽度（0 表示按 SVG 的自然尺寸）； naturalSize 返回 SVG 的自然尺寸（像素）。失败返回 null。
