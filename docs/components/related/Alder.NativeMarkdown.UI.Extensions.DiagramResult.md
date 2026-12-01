# Alder.NativeMarkdown.UI.Extensions.DiagramResult

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Extensions`

渲染好的图表，可按任意尺寸绘制。

## Properties / 属性

- `Size Size` 图表的自然尺寸（设备无关像素）。
- `string? Warning` 错误信息（部分渲染时可用）。

## Methods and constructors / 方法与构造器

- `void Dispose()`
- `void Draw(DrawingContext context, Rect destination)` 绘制到目标矩形（保持宽高比由调用方负责）。必须在界面线程调用。
