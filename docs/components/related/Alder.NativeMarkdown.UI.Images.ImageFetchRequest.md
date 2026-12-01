# Alder.NativeMarkdown.UI.Images.ImageFetchRequest

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

一次获取请求。

## Properties / 属性

- `DateTimeOffset? IfModifiedSince` 条件请求：上次的 Last-Modified。
- `string? IfNoneMatch` 条件请求：上次的 ETag（原样，含引号）。
- [`Alder.NativeMarkdown.UI.Images.ImagePolicy Policy`](Alder.NativeMarkdown.UI.Images.ImagePolicy.md) 当前生效的策略。
- `Uri? Uri` 解析后的地址；data: URI 可能过长而为 null。
- `string Url` 规范化后的地址字符串（data: URI 原样保留）。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Images.ImageFetchRequest <Clone>$()`](Alder.NativeMarkdown.UI.Images.ImageFetchRequest.md)
- [`bool Equals(Alder.NativeMarkdown.UI.Images.ImageFetchRequest? other)`](Alder.NativeMarkdown.UI.Images.ImageFetchRequest.md)
