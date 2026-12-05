# Alder.NativeMarkdown.UI.Images.ImageFetchStatus

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

获取结果状态。

## Values / 取值

- `Ok = 0` 成功取得内容。
- `NotModified = 1` 条件请求返回 304，内容未变化。
- `Failed = 2` 失败（网络错误、非图片、超出大小等），会进入负缓存。
- `Blocked = 3` 被策略拒绝（例如重定向到禁止的域名、本地路径越界），不进入负缓存。
