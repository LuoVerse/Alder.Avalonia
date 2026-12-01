# Alder.NativeMarkdown.UI.Selection.TextPoint

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Selection`

选区中的一个位置：第几个文档（会话中的消息序号）、顶层块的 key（源码起始偏移）、 块内第几个文本片段、片段内的字符偏移。按字典序比较即为阅读顺序。 源码只追加，所以这些坐标在流式重解析之间保持有效。

## Properties / 属性

- `int BlockKey`
- `int Entry`
- `int Offset`
- `int Segment`

## Methods and constructors / 方法与构造器

- [`bool Equals(Alder.NativeMarkdown.UI.Selection.TextPoint other)`](Alder.NativeMarkdown.UI.Selection.TextPoint.md)
- [`int CompareTo(Alder.NativeMarkdown.UI.Selection.TextPoint other)`](Alder.NativeMarkdown.UI.Selection.TextPoint.md)
- `new TextPoint(int Entry, int BlockKey, int Segment, int Offset)`
- `void Deconstruct(out int Entry, out int BlockKey, out int Segment, out int Offset)`
