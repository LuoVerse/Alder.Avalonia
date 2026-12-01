# Alder.NativeMarkdown.UI.Extensions.LinkPolicy

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Extensions`

链接安全策略（Links）：模型输出里的链接可能指向 javascript:、file: 或伪装的地址。默认只允许 https / http / mailto，文内锚点（#…）和相对地址交给宿主。

## Properties / 属性

- `bool AllowRelative` 允许相对地址与文内锚点（宿主据此在工作区内打开文件或滚动到标题）。
- `IReadOnlyCollection<string> AllowedSchemes` 允许的协议（不区分大小写）。
- `bool ConfirmMismatchedText` 链接文字看起来像另一个网址（"https://a.com" 实际指向 b.com）时要求确认。
- [`Alder.NativeMarkdown.UI.Extensions.LinkPolicy Default`](Alder.NativeMarkdown.UI.Extensions.LinkPolicy.md)
- [`Func<string, Alder.NativeMarkdown.UI.Extensions.LinkDecision, Alder.NativeMarkdown.UI.Extensions.LinkDecision>? Override`](Alder.NativeMarkdown.UI.Extensions.LinkDecision.md) 宿主的附加判断（在内置规则之后调用，可以收紧或放宽）。
- `bool RequireConfirmation` 允许的链接也要求宿主先确认（例如打开外部浏览器前弹框）。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Extensions.LinkDecision Evaluate(string url, string? text = null)`](Alder.NativeMarkdown.UI.Extensions.LinkDecision.md)
- [`Alder.NativeMarkdown.UI.Extensions.LinkPolicy <Clone>$()`](Alder.NativeMarkdown.UI.Extensions.LinkPolicy.md)
- [`bool Equals(Alder.NativeMarkdown.UI.Extensions.LinkPolicy? other)`](Alder.NativeMarkdown.UI.Extensions.LinkPolicy.md)
