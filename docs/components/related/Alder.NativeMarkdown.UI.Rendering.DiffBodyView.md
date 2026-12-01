# Alder.NativeMarkdown.UI.Rendering.DiffBodyView

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

diff 的正文：文件标题、区段头与代码行；两种视图共用，负责命中测试与选区绘制。

**Base type / 基类** `Control`

**Interfaces / 接口** [`Alder.NativeMarkdown.UI.Selection.ISelectableSegment`](Alder.NativeMarkdown.UI.Selection.ISelectableSegment.md)

## Properties / 属性

- [`Alder.NativeMarkdown.UI.Rendering.DiffViewMode EffectiveMode`](Alder.NativeMarkdown.UI.Rendering.DiffViewMode.md)
- [`Alder.NativeMarkdown.UI.Selection.SegmentKey Key`](Alder.NativeMarkdown.UI.Selection.SegmentKey.md)
- [`Alder.NativeMarkdown.UI.Rendering.DiffViewMode Mode`](Alder.NativeMarkdown.UI.Rendering.DiffViewMode.md)
- `string Text`
- `Control View`

## Methods and constructors / 方法与构造器

- `Rect GetCharacterBounds(int offset)`
- `int HitTest(Point point)`
- `void Render(DrawingContext context)`
