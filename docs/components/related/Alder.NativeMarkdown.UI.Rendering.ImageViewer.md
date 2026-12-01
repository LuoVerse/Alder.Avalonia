# Alder.NativeMarkdown.UI.Rendering.ImageViewer

**Namespace / 命名空间** `Alder.NativeMarkdown.UI.Rendering`

全屏图片查看：显示在窗口的覆盖层上，初始按窗口大小适配；滚轮缩放（以指针为中心）、拖动平移、 双击在适配与 100% 之间切换，Esc 或点击背景关闭。不依赖宿主主题模板。

**Base type / 基类** `Control`

## Events / 事件

- `Closed (EventHandler)` 查看器关闭时触发（只触发一次）。

## Methods and constructors / 方法与构造器

- [`static Alder.NativeMarkdown.UI.Rendering.ImageViewer? Show(Visual anchor, IImage image, string? caption = null)`](Alder.NativeMarkdown.UI.Rendering.ImageViewer.md) 在 anchor 所在窗口的覆盖层上打开查看器；没有覆盖层时返回 null。
- [`static Alder.NativeMarkdown.UI.Rendering.ImageViewer? Show(Visual anchor, Size size, Action<DrawingContext, Rect> draw, IBrush? contentBackground = null, string? caption = null)`](Alder.NativeMarkdown.UI.Rendering.ImageViewer.md) 全屏查看任意可绘制内容（例如图表）：size 为自然尺寸，draw 把内容画进给定矩形； contentBackground 为内容底色（深色遮罩上显示主题色内容时保证对比度）。
- `void Close()`
- `void Render(DrawingContext context)`
