# Alder.NativeMarkdown.UI.Images.IImageFetcher

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

按协议获取图片原始字节。内置 DataUriFetcher、HttpsFetcher、FileFetcher； 宿主可通过 Fetchers 注册自定义协议（优先于内置实现）。 实现必须线程安全。

**Derived or implementing types / 派生或实现类型** [`Alder.NativeMarkdown.UI.Images.DataUriFetcher`](Alder.NativeMarkdown.UI.Images.DataUriFetcher.md) · [`Alder.NativeMarkdown.UI.Images.FileFetcher`](Alder.NativeMarkdown.UI.Images.FileFetcher.md) · [`Alder.NativeMarkdown.UI.Images.HttpsFetcher`](Alder.NativeMarkdown.UI.Images.HttpsFetcher.md)

## Properties / 属性

- `bool IsRemote` 是否为远程来源：远程来源受 AutoLoad（用户同意）约束，并写入磁盘缓存。 本地来源（data:、file:）不需要同意，也不落盘。

## Methods and constructors / 方法与构造器

- `Task<Alder.NativeMarkdown.UI.Images.ImageFetchResult> FetchAsync(Alder.NativeMarkdown.UI.Images.ImageFetchRequest request, CancellationToken cancellationToken)` · [`ImageFetchResult`](Alder.NativeMarkdown.UI.Images.ImageFetchResult.md) · [`ImageFetchRequest`](Alder.NativeMarkdown.UI.Images.ImageFetchRequest.md) 获取图片。失败时返回 Failed 而不是抛出；调用方取消时抛出 OperationCanceledException。
- `bool CanFetch(string scheme)` 是否处理该协议（小写，不含冒号，例如 https）。
