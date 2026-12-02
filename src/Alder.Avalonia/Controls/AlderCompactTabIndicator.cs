using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Rendering.Composition;

namespace Alder.Avalonia.Controls;

// Paint just the header. The stationary content surface meets its open lower edge.
internal sealed class AlderCompactTabIndicator : Control
{
    public static readonly StyledProperty<IBrush?> FillProperty = AvaloniaProperty.Register<AlderCompactTabIndicator, IBrush?>(nameof(Fill));
    public static readonly StyledProperty<IBrush?> StrokeProperty = AvaloniaProperty.Register<AlderCompactTabIndicator, IBrush?>(nameof(Stroke));
    public IBrush? Fill { get => GetValue(FillProperty); set => SetValue(FillProperty, value); }
    public IBrush? Stroke { get => GetValue(StrokeProperty); set => SetValue(StrokeProperty, value); }

    private StreamGeometry? contour;
    private double offset;

    static AlderCompactTabIndicator() => AffectsRender<AlderCompactTabIndicator>(FillProperty, StrokeProperty);

    public override void Render(DrawingContext context)
    {
        var (width, height) = Bounds.Size;
        if (width < 12 || height < 10) return;
        if (contour is null)
        {
            contour = new StreamGeometry();
            using var path = contour.Open();
            double bottom = height - .5;
            path.BeginFigure(new(-4, bottom), true);
            path.QuadraticBezierTo(new(.5, bottom), new(.5, bottom - 4));
            path.LineTo(new(.5, 6.5));
            path.QuadraticBezierTo(new(.5, .5), new(6.5, .5));
            path.LineTo(new(width - 6.5, .5));
            path.QuadraticBezierTo(new(width - .5, .5), new(width - .5, 6.5));
            path.LineTo(new(width - .5, bottom - 4));
            path.QuadraticBezierTo(new(width - .5, bottom), new(width + 4, bottom));
            path.EndFigure(false);
        }
        context.DrawGeometry(Fill, Stroke is null ? null : new Pen(Stroke), contour);
        if (Fill is { } fill) context.FillRectangle(fill, new Rect(0, height - 1, width, 1));
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        contour = null;
        InvalidateVisual();
    }

    internal void FollowHeader(double x)
    {
        if (x == offset || ElementComposition.GetElementVisual(this) is not { } visual) return;
        offset = x;
        visual.StopAnimation(nameof(CompositionVisual.Translation));
        visual.StopAnimation(nameof(CompositionVisual.Scale));
        visual.Translation = new Vector3D(x, 0, 0);
    }
}
