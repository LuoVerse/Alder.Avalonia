# Alder.NativeMarkdown.Core.Parsing.IInlineSyntaxRule

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Parsing`

零依赖的自定义行内语法扩展规则：通过 OpeningCharacters 合并进 SIMD 扫描集， 命中时直接向 InlineSyntaxContext 输出。

## Properties / 属性

- `string OpeningCharacters` 可触发该规则的首字符集合。

## Methods and constructors / 方法与构造器

- [`bool TryMatch(ReadOnlySpan<Char> text, Alder.NativeMarkdown.Core.Parsing.InlineSyntaxContext context, out int consumed)`](Alder.NativeMarkdown.Core.Parsing.InlineSyntaxContext.md) 尝试在 text 开头匹配自定义行内语法。 返回 true 时必须设置 consumed > 0。
