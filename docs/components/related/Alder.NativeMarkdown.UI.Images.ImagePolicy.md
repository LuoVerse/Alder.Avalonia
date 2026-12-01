# Alder.NativeMarkdown.UI.Images.ImagePolicy

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Images`

图片加载策略（宿主可配置，不可变）。默认：https 自动加载，http 禁止，不限制域名， 不允许任何本地目录；单张 20MB、超时 30 秒、最多 5 次重定向。

域名列表中的条目不区分大小写：example.com 只匹配该域名本身， *.example.com 或 .example.com 匹配其所有子域名（不含 example.com 本身）。

## Properties / 属性

- `bool AllowHttp` 是否允许明文 http（含重定向到 http）。默认禁止。
- `IReadOnlyList<string> AllowedFileRoots` 允许读取 file: 图片的根目录（例如项目工作区）；为空时禁止所有本地文件。
- `IReadOnlyCollection<string>? AllowedHosts` 允许的域名；null 表示不限制。
- `bool AutoLoad` 远程图片总开关；为 false 时所有远程图片都需要用户同意（Approve）才加载。
- `bool AutoLoadHttps` 是否自动加载 https（及已允许的 http）图片；为 false 时与 AutoLoad = false 等效，但只作用于网络图片。
- `IReadOnlyCollection<string>? BlockedHosts` 禁止的域名；null 表示不禁止。优先于 AllowedHosts。
- [`Alder.NativeMarkdown.UI.Images.ImagePolicy Default`](Alder.NativeMarkdown.UI.Images.ImagePolicy.md) 默认策略。
- `long MaxBytes` 单张图片原始字节上限，默认 20MB。
- `int MaxRedirects` 最多跟随的重定向次数，默认 5。
- `TimeSpan Timeout` 单次网络获取（含重定向）的总超时，默认 30 秒。
- `string? UserAgent` 请求使用的 User-Agent；null 或空表示不发送。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Images.ImagePolicy <Clone>$()`](Alder.NativeMarkdown.UI.Images.ImagePolicy.md)
- [`bool Equals(Alder.NativeMarkdown.UI.Images.ImagePolicy? other)`](Alder.NativeMarkdown.UI.Images.ImagePolicy.md)
- `string? CheckUri(Uri uri)` 检查一个绝对地址（含重定向目标）的协议和域名是否被策略允许。 返回 null 表示允许，否则返回拒绝原因。不检查同意状态和本地目录。
