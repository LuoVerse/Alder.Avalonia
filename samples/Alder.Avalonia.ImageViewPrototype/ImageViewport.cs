using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Rendering.Composition;

namespace Alder.Avalonia.ImageViewPrototype;

public sealed class ImageViewport : Canvas
{
    private static readonly Cursor OpenHand = new(StandardCursorType.Hand);
    private static readonly Cursor DragHand = new(StandardCursorType.SizeAll);
    private static readonly Easing EaseOut = new CubicEaseOut();
    private readonly Image _image = new() { Stretch = Stretch.Fill, IsHitTestVisible = false };
    private Bitmap? _bitmap;
    private Vector _offset;
    private IPointer? _dragPointer;
    private Point _dragStart;
    private Vector _dragOrigin;

    public ImageViewport()
    {
        ClipToBounds = true;
        Focusable = true;
        Children.Add(_image);
        Loaded += (_, _) => ResizeView();
        SizeChanged += (_, _) => ResizeView();
    }

    public double Scale { get; private set; } = 1;
    public double FitScale { get; private set; } = 1;
    public bool IsFit { get; private set; } = true;
    public Rect ImageBounds { get; private set; }
    public event EventHandler? ViewChanged;

    private double RenderScaling => TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
    private Size PixelSize => _bitmap is { } bitmap ? new Size(bitmap.PixelSize.Width, bitmap.PixelSize.Height) : default;
    private Point Center => new(Bounds.Width / 2, Bounds.Height / 2);
    private double DisplayFactor => Scale / RenderScaling;
    private bool CanPan => ImageBounds.Width > Bounds.Width + 0.5 || ImageBounds.Height > Bounds.Height + 0.5;

    public void ShowImage(Bitmap bitmap, string description, bool animate)
    {
        _dragPointer?.Capture(null);
        _bitmap = bitmap;
        _image.Source = bitmap;
        _image.Width = bitmap.PixelSize.Width;
        _image.Height = bitmap.PixelSize.Height;
        AutomationProperties.SetName(this, description);
        IsFit = true;
        _offset = default;
        ResizeView();
        if (animate) FadeIn(_image, 0.72f, 150);
    }

    public void Fit() => SetView(FitScale, default, fit: true, animate: true);

    public void ActualSize() => SetView(1, default, fit: false, animate: true);

    public void ZoomBy(double factor) => ZoomAt(Scale * factor, Center, animate: true);

    public void AnimateLayoutFrom(Rect previousBounds)
    {
        if (previousBounds.Width > 0 && ImageBounds.Width > 0 && !AlderMotion.GetReduced(this))
            CommitTransform(animate: true, previousBounds, milliseconds: 200);
    }

    public void CompleteMotion()
    {
        CommitTransform(false);
        if (ElementComposition.GetElementVisual(_image) is { } visual)
        {
            visual.StopAnimation(nameof(CompositionVisual.Opacity));
            visual.Opacity = 1;
        }
    }

    private static void FadeIn(Control control, float from, int milliseconds)
    {
        if (ElementComposition.GetElementVisual(control) is not { } visual) return;
        visual.StopAnimation(nameof(CompositionVisual.Opacity));
        visual.Opacity = 1;
        if (AlderMotion.GetReduced(control)) return;

        var animation = visual.Compositor.CreateScalarKeyFrameAnimation();
        animation.Duration = TimeSpan.FromMilliseconds(milliseconds);
        animation.InsertKeyFrame(0, from);
        animation.InsertKeyFrame(1, 1, EaseOut);
        visual.StartAnimation(nameof(CompositionVisual.Opacity), animation);
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        if (_bitmap is null || e.Delta.Y == 0) return;
        ZoomAt(Scale * Math.Pow(1.18, e.Delta.Y), e.GetPosition(this), animate: false);
        e.Handled = true;
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        var point = e.GetPosition(this);
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed || !ImageBounds.Contains(point)) return;
        Focus(NavigationMethod.Pointer);
        if (e.ClickCount == 2)
        {
            if (!IsFit) Fit();
            else if (FitScale < 1) ZoomAt(1, point, animate: true);
            else ActualSize();
            e.Handled = true;
            return;
        }
        if (!CanPan || _dragPointer is not null) return;
        CompleteMotion();
        _dragStart = point;
        _dragOrigin = _offset;
        _dragPointer = e.Pointer;
        e.Pointer.Capture(this);
        UpdateCursor();
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        if (!ReferenceEquals(e.Pointer, _dragPointer)) return;
        var movement = e.GetPosition(this) - _dragStart;
        var offset = _dragOrigin + new Vector(
            ImageBounds.Width > Bounds.Width ? movement.X : 0,
            ImageBounds.Height > Bounds.Height ? movement.Y : 0);
        SetView(Scale, offset, fit: false, animate: false);
        e.Handled = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        if (!ReferenceEquals(e.Pointer, _dragPointer)) return;
        e.Pointer.Capture(null);
        e.Handled = true;
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        _dragPointer = null;
        UpdateCursor();
    }

    public void ResizeView()
    {
        if (_bitmap is null || Bounds.Width <= 0 || Bounds.Height <= 0) return;
        const double inset = 20;
        var scaling = RenderScaling;
        FitScale = Math.Clamp(Math.Min((Bounds.Width - 2 * inset) / PixelSize.Width,
                                      (Bounds.Height - 2 * inset) / PixelSize.Height) * scaling, 0.01, 1);
        SetView(IsFit ? FitScale : Math.Max(Scale, FitScale), _offset, IsFit, animate: false);
    }

    private void ZoomAt(double scale, Point anchor, bool animate)
    {
        scale = Math.Clamp(scale, FitScale, 4);
        if (scale <= FitScale + 0.00001)
        {
            SetView(FitScale, default, fit: true, animate);
            return;
        }

        var pointFromCenter = anchor - Center;
        var offset = pointFromCenter - (pointFromCenter - _offset) * (scale / Scale);
        SetView(scale, offset, fit: false, animate);
    }

    private void SetView(double scale, Vector offset, bool fit, bool animate)
    {
        if (_bitmap is null) return;
        Scale = scale;
        IsFit = fit;
        var imageSize = PixelSize * DisplayFactor;
        // Give anchored zoom room to shift without moving a small picture out of view
        // or dragging a large picture beyond its edge.
        var limitX = Math.Abs(imageSize.Width - Bounds.Width) / 2;
        var limitY = Math.Abs(imageSize.Height - Bounds.Height) / 2;
        _offset = new Vector(Math.Clamp(offset.X, -limitX, limitX), Math.Clamp(offset.Y, -limitY, limitY));
        ImageBounds = new Rect(Center + _offset - new Vector(imageSize.Width / 2, imageSize.Height / 2), imageSize);
        CommitTransform(animate);
        UpdateCursor();
        ViewChanged?.Invoke(this, EventArgs.Empty);
    }

    private void UpdateCursor() => Cursor = _dragPointer is not null ? DragHand : CanPan ? OpenHand : null;

    private void CommitTransform(bool animate, Rect? previousBounds = null, int milliseconds = 160)
    {
        var factor = DisplayFactor;
        var x = ImageBounds.X;
        var y = ImageBounds.Y;
        if (ElementComposition.GetElementVisual(_image) is not { } visual)
        {
            _image.RenderTransformOrigin = RelativePoint.TopLeft;
            _image.RenderTransform = new MatrixTransform(Matrix.CreateScale(factor, factor) * Matrix.CreateTranslation(x, y));
            return;
        }

        _image.RenderTransform = null;
        var scale = new Vector3D(factor, factor, 1);
        var translation = new Vector3D(x, y, 0);
        if (!animate || AlderMotion.GetReduced(this))
        {
            visual.StopAnimation(nameof(CompositionVisual.Scale));
            visual.StopAnimation(nameof(CompositionVisual.Translation));
            visual.Scale = scale;
            visual.Translation = translation;
            return;
        }

        var previousScale = previousBounds is { } initial ? initial.Width / PixelSize.Width : (double?)null;
        Animate(nameof(CompositionVisual.Scale), scale,
            previousScale is { } value ? new Vector3D(value, value, 1) : null);
        Animate(nameof(CompositionVisual.Translation), translation,
            previousBounds is { } bounds ? new Vector3D(bounds.X, bounds.Y, 0) : null);

        void Animate(string property, Vector3D to, Vector3D? from)
        {
            var animation = visual.Compositor.CreateVector3DKeyFrameAnimation();
            animation.Duration = TimeSpan.FromMilliseconds(milliseconds);
            if (from is { } start) animation.InsertKeyFrame(0, start);
            animation.InsertKeyFrame(1, to, EaseOut);
            visual.StartAnimation(property, animation);
        }
    }
}
