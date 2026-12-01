# Alder.NativeMarkdown.UI.Extensions.IMathRenderer

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Extensions`

数学公式排版器。Layout 必须线程安全（渲染层可能在后台线程预排版）。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.UI.Extensions.MathLayout? Layout(string latex, bool display, out string? error)`](Alder.NativeMarkdown.UI.Extensions.MathLayout.md) 排版 LaTeX。display 为 true 表示块级（$$…$$、\[…\]）。 无法排版时（流式中公式未写完、语法错误）返回 null 并给出错误信息。
