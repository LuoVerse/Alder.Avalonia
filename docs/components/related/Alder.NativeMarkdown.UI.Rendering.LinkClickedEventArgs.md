# Alder.NativeMarkdown.UI.Rendering.LinkClickedEventArgs

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

**Base type / 基类** `RoutedEventArgs`

## Properties / 属性

- `bool RequiresConfirmation` 链接策略要求宿主先请用户确认（RequireConfirmation 或链接文字与地址不符）。
- `object? Source`
- `string? Title`
- `string Url`

## Methods and constructors / 方法与构造器

- `new LinkClickedEventArgs(RoutedEvent routedEvent, object source, string url, string? title, bool requiresConfirmation = false)`
