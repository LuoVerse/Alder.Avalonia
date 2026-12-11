using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace Alder.Avalonia.Controls;

internal sealed class InputFocusRing : Control
{
    public static readonly StyledProperty<CornerRadius> CornerRadiusProperty =
        TemplatedControl.CornerRadiusProperty.AddOwner<InputFocusRing>();
    public static readonly StyledProperty<BoxShadows> BoxShadowProperty =
        Border.BoxShadowProperty.AddOwner<InputFocusRing>();
    public static readonly StyledProperty<IBrush?> OffsetBrushProperty =
        AvaloniaProperty.Register<InputFocusRing, IBrush?>(nameof(OffsetBrush));

    public CornerRadius CornerRadius { get => GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public BoxShadows BoxShadow { get => GetValue(BoxShadowProperty); set => SetValue(BoxShadowProperty, value); }
    public IBrush? OffsetBrush { get => GetValue(OffsetBrushProperty); set => SetValue(OffsetBrushProperty, value); }
    public double Outset { get; init; }

    static InputFocusRing() => AffectsRender<InputFocusRing>(CornerRadiusProperty, BoxShadowProperty, OffsetBrushProperty);

    public override void Render(DrawingContext context)
    {
        if (BoxShadow.Count == 0 || Bounds.Width <= 0 || Bounds.Height <= 0) return;
        var field = new RoundedRect(new Rect(Bounds.Size), CornerRadius);
        if (Outset > 0 && OffsetBrush is { } offsetBrush)
        {
            // Cover the field shadow in the gap while leaving the face and any explicit border visible.
            var halfGap = Outset / 2;
            context.DrawRectangle(null, new Pen(offsetBrush, Outset), field.Inflate(halfGap, halfGap));
        }
        for (int i = 0; i < BoxShadow.Count; i++)
        {
            var ring = BoxShadow[i];
            if (ring.Spread <= 0 || ring.Color.A == 0) continue;
            // Center each stroke outside the field so fractional spread grows from its edge.
            var halfSpread = Outset + ring.Spread / 2;
            var outline = field.Inflate(halfSpread, halfSpread);
            context.DrawRectangle(null, new ImmutablePen(new ImmutableSolidColorBrush(ring.Color), ring.Spread), outline);
        }
    }
}
