# Alder.NativeMarkdown.UI.Extensions.MathLayout

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Extensions`

与字号无关的公式排版结果（以 em 为单位），可在任意字号、颜色下绘制。不可变、可跨线程共享。

## Properties / 属性

- `double Ascent` 基线以上高度（em）。
- `double Descent` 基线以下深度（em）。
- `double Width` 宽度（em）。

## Methods and constructors / 方法与构造器

- `void Draw(DrawingContext context, Point origin, double fontSize, IBrush foreground)` 在 origin（排版框左上角）绘制。必须在界面线程调用。 foreground 为默认颜色；公式中显式的 \color 应保留。
