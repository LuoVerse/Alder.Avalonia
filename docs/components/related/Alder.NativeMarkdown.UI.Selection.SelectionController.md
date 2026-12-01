# Alder.NativeMarkdown.UI.Selection.SelectionController

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Selection`

处理鼠标选择（单击定位、拖拽、双击选词、三击选段、Shift 扩展）与复制。 选区坐标与视图无关，复制时从块模型取文本，所以被虚拟化移出屏幕的块也能复制。

## Properties / 属性

- [`Alder.NativeMarkdown.UI.Selection.SelectionModel Selection`](Alder.NativeMarkdown.UI.Selection.SelectionModel.md) 所控制的选区。

## Methods and constructors / 方法与构造器

- `Task CopyAsync(bool asMarkdown = false)`
- `bool ExtendByKey(Key key, KeyModifiers modifiers = Shift)` 键盘扩展选区（需要已有选区或插入点）：Shift+←/→ 按字符（Alt / Ctrl 按词），可跨片段；Shift+↑/↓ 按显示行； Shift+Home/End 到片段首尾。返回是否处理了该按键。
- [`new SelectionController(Alder.NativeMarkdown.UI.Selection.ISelectionHost host)`](Alder.NativeMarkdown.UI.Selection.ISelectionHost.md)
- `string GetSelectedMarkdown()` 选中内容所覆盖的完整块的 Markdown 源码。
- `string GetSelectedText()` 选中内容的纯文本（公式为 $latex$，表格单元格以制表符分隔）。
- `void SelectAll()`
