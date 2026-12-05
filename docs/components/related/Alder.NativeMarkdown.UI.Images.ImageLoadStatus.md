# Alder.NativeMarkdown.UI.Images.ImageLoadStatus

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

加载结果种类。

## Values / 取值

- `Loaded = 0` 已加载：Lease 可用。
- `Failed = 1` 失败（网络、格式、超限等）；已进入负缓存，期满前再次请求直接返回失败。
- `NeedsConsent = 2` 需要用户同意（AutoLoad = false）；同意后调用 Approve 再重新请求。
- `Blocked = 3` 被策略拒绝（协议、域名、本地目录），不会重试。
