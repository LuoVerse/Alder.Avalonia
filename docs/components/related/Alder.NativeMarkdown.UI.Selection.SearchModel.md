# Alder.NativeMarkdown.UI.Selection.SearchModel

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Selection`

在文档 / 会话中查找文字。在块模型上按片段搜索（与视图无关，被虚拟化移出屏幕的内容也能找到； 会话中尚未解析的按需条目会被解析），结果以选区坐标表示，由视图绘制高亮。 Next / Previous 移动当前结果并滚动到它。

## Properties / 属性

- `int Count`
- `int CurrentIndex` 当前结果序号（0 起），没有结果时为 -1。
- `bool MatchCase`
- [`IReadOnlyList<ValueTuple<Alder.NativeMarkdown.UI.Selection.TextPoint, Alder.NativeMarkdown.UI.Selection.TextPoint>> Matches`](Alder.NativeMarkdown.UI.Selection.TextPoint.md)
- `string Query`

## Events / 事件

- `Changed (Action)` 结果或当前结果变化。

## Methods and constructors / 方法与构造器

- `int Find(string query, bool matchCase = false)` 查找并高亮全部结果，当前结果设为第一个（不滚动）。返回结果数。
- `void Clear()` 清除查找结果与高亮。
- `void MoveTo(int index)` 移动到指定结果并滚动到它。
- `void Next()` 移动到下一个结果（循环）并滚动到它。
- `void Previous()` 移动到上一个结果（循环）并滚动到它。
