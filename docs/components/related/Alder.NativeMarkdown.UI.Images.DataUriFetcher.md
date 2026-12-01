# Alder.NativeMarkdown.UI.Images.DataUriFetcher

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

解析 data:image/*[;base64],... 内联图片，不发起任何请求。

**Interfaces / 接口** [`Alder.NativeMarkdown.UI.Images.IImageFetcher`](Alder.NativeMarkdown.UI.Images.IImageFetcher.md)

## Properties / 属性

- `bool IsRemote`

## Methods and constructors / 方法与构造器

- `Task<Alder.NativeMarkdown.UI.Images.ImageFetchResult> FetchAsync(Alder.NativeMarkdown.UI.Images.ImageFetchRequest request, CancellationToken cancellationToken)` · [`ImageFetchResult`](Alder.NativeMarkdown.UI.Images.ImageFetchResult.md) · [`ImageFetchRequest`](Alder.NativeMarkdown.UI.Images.ImageFetchRequest.md)
- `bool CanFetch(string scheme)`
