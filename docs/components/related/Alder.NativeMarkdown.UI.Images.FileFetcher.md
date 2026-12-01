# Alder.NativeMarkdown.UI.Images.FileFetcher

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

读取 file: 图片，只允许位于 AllowedFileRoots 之下的文件。 路径先规范化（消除 ..），再逐级解析符号链接，防止越界。

**Interfaces / 接口** [`Alder.NativeMarkdown.UI.Images.IImageFetcher`](Alder.NativeMarkdown.UI.Images.IImageFetcher.md)

## Properties / 属性

- `bool IsRemote`

## Methods and constructors / 方法与构造器

- `Task<Alder.NativeMarkdown.UI.Images.ImageFetchResult> FetchAsync(Alder.NativeMarkdown.UI.Images.ImageFetchRequest request, CancellationToken cancellationToken)` · [`ImageFetchResult`](Alder.NativeMarkdown.UI.Images.ImageFetchResult.md) · [`ImageFetchRequest`](Alder.NativeMarkdown.UI.Images.ImageFetchRequest.md)
- `bool CanFetch(string scheme)`
