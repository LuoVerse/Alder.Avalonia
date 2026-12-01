# Alder.NativeMarkdown.UI.Images.HttpsFetcher

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

基于 HttpClient 获取 https（以及策略允许时的 http）图片： 不发送也不保存 Cookie；手动跟随重定向并对每一跳重新检查策略；校验 Content-Type 为 image/*； 边读边检查大小上限；整体超时；支持 If-None-Match / If-Modified-Since 条件请求。

**Interfaces / 接口** [`Alder.NativeMarkdown.UI.Images.IImageFetcher`](Alder.NativeMarkdown.UI.Images.IImageFetcher.md)

## Properties / 属性

- `bool IsRemote`

## Methods and constructors / 方法与构造器

- `Task<Alder.NativeMarkdown.UI.Images.ImageFetchResult> FetchAsync(Alder.NativeMarkdown.UI.Images.ImageFetchRequest request, CancellationToken cancellationToken)` · [`ImageFetchResult`](Alder.NativeMarkdown.UI.Images.ImageFetchResult.md) · [`ImageFetchRequest`](Alder.NativeMarkdown.UI.Images.ImageFetchRequest.md)
- `bool CanFetch(string scheme)`
- `new HttpsFetcher(HttpMessageHandler handler, bool disposeHandler)`
- `static SocketsHttpHandler CreateDefaultHandler()` 创建默认处理器。
- `void Dispose()`
