# Alder.NativeMarkdown.Core.Parsing.BlockRuleState

**Namespace / 命名空间** `Alder.NativeMarkdown.Core.Parsing`

自定义块级语法规则在解析期间持有的状态（由增量引擎跨行传递并在 1 行推测回滚时还原）。

## Properties / 属性

- [`Alder.NativeMarkdown.Core.Model.ComponentAttributes Attributes`](Alder.NativeMarkdown.Core.Model.ComponentAttributes.md) 附加属性。
- `bool CloseAfterLine` 开启行内容之后是否立即关闭（例如同行内已出现结束标记）。
- `int ConsumedLength` 开启行前缀中已由开启语法消耗的字符数（剩余部分若非空会作为首行内容）。
- `object? Data` 规则私有状态（若可变则应在回滚时注意不可变性；推荐不可变对象或值类型）。
- [`Alder.NativeMarkdown.Core.Parsing.BlockRuleKind Kind`](Alder.NativeMarkdown.Core.Parsing.BlockRuleKind.md) 块形态。
- `string Name` 逻辑名称（常作为 Name）。
- `bool SawClose` 是否已遇到显式结束标记（用于区分 IsOpen）。
