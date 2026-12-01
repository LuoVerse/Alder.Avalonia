# Alder.NativeMarkdown.UI.Images.IImageEncoder

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

把解码后的位图编码为可存盘的字节（在线程池上调用，必须线程安全）。

## Methods and constructors / 方法与构造器

- `Byte[]? Encode(Bitmap bitmap)` 编码；失败返回 null（该缩略图不落盘）。
