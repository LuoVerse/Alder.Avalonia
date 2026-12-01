# Alder.NativeMarkdown.Core.Remend.RemendHandler

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Remend`

自定义修复步骤。Priority 越小越先执行；内置 handler 的优先级在 0–100 之间。

## Properties / 属性

- `Func<string, string> Handle` 输入文本、返回修改后的文本。
- `string Name` 唯一标识。
- `int Priority` 优先级，默认 100（在所有内置 handler 之后）。

## Methods and constructors / 方法与构造器

- [`Alder.NativeMarkdown.Core.Remend.RemendHandler <Clone>$()`](Alder.NativeMarkdown.Core.Remend.RemendHandler.md)
- [`bool Equals(Alder.NativeMarkdown.Core.Remend.RemendHandler? other)`](Alder.NativeMarkdown.Core.Remend.RemendHandler.md)
- `new RemendHandler(string Name, Func<string, string> Handle, int Priority = 100)`
- `void Deconstruct(out string Name, out Func<string, string> Handle, out int Priority)`
