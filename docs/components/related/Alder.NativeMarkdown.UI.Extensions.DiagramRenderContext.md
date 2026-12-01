# Alder.NativeMarkdown.UI.Extensions.DiagramRenderContext

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Extensions`

图表渲染的环境信息。DiagramBlockView 传入的颜色已经是叠到真实底色上的不透明色； 其它调用方传入的颜色可以带透明度（宿主主题常用半透明的文字 / 填充），渲染器需要不透明色时用 Flatten。

## Properties / 属性

- `Color Accent`
- `Color Background`
- `string? FontFamily`
- `double FontSize`
- `Color Foreground`
- `bool IsDark`

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Extensions.DiagramRenderContext <Clone>$()`](Alder.NativeMarkdown.UI.Extensions.DiagramRenderContext.md)
- [`bool Equals(Alder.NativeMarkdown.UI.Extensions.DiagramRenderContext? other)`](Alder.NativeMarkdown.UI.Extensions.DiagramRenderContext.md)
- `new DiagramRenderContext(bool IsDark, Color Foreground, Color Background, Color Accent, string? FontFamily, double FontSize)`
- `static Color Flatten(Color color, Color backdrop)` 把带透明度的 color 叠到 backdrop 上，得到视觉上等效的不透明色。 完全透明时就是底色；backdrop 的透明度被忽略。
- `void Deconstruct(out bool IsDark, out Color Foreground, out Color Background, out Color Accent, out string? FontFamily, out double FontSize)`
