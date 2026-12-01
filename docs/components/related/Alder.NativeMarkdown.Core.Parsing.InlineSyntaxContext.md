# Alder.NativeMarkdown.Core.Parsing.InlineSyntaxContext

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Parsing`

自定义行内语法规则的输出上下文：直接向底层 InlineContent 构建器写入文本、对象、链接或递归解析子区间， 无需构造中间 AST 节点。

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.InlineStyle Style`](Alder.NativeMarkdown.Core.Model.InlineStyle.md) 当前生效的继承样式。

## Methods and constructors / 方法与构造器

- [`int BeginComponent(string name, Alder.NativeMarkdown.Core.Model.ComponentAttributes? attributes = null)`](Alder.NativeMarkdown.Core.Model.ComponentAttributes.md) 开启一个成对行内组件作用域（返回作用域索引，与 EndComponent 配对）。
- [`void AppendLink(ReadOnlySpan<Char> text, string url, string? title = null, bool isAutoLink = false, Alder.NativeMarkdown.Core.Model.InlineStyle extraStyle = None)`](Alder.NativeMarkdown.Core.Model.InlineStyle.md) 输出带样式的链接文字。
- `void AppendObject(Alder.NativeMarkdown.Core.Model.InlineObjectKind kind, string value, Alder.NativeMarkdown.Core.Model.ComponentAttributes? attributes = null, string? alt = null, string? title = null, bool flag = false)` · [`InlineObjectKind`](Alder.NativeMarkdown.Core.Model.InlineObjectKind.md) · [`ComponentAttributes`](Alder.NativeMarkdown.Core.Model.ComponentAttributes.md) 输出嵌入行内对象（图片、公式、自闭合组件等）。
- [`void AppendText(ReadOnlySpan<Char> text, Alder.NativeMarkdown.Core.Model.InlineStyle extraStyle = None)`](Alder.NativeMarkdown.Core.Model.InlineStyle.md) 输出纯文本并叠加可选样式。
- `void EndComponent(int token)` 结束最近开启的行内组件作用域。
- [`void ParseInlines(ReadOnlySpan<Char> slice, Alder.NativeMarkdown.Core.Model.InlineStyle extraStyle = None)`](Alder.NativeMarkdown.Core.Model.InlineStyle.md) 以当前上下文及附加样式递归解析一段行内源码。
