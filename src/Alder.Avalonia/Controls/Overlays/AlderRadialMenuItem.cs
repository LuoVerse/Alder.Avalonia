using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using ShapePath = Avalonia.Controls.Shapes.Path;
using Avalonia.Input;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

/// <summary>A radial menu action with an optional icon and the standard button command API.</summary>
public sealed class AlderRadialMenuItem : AlderButton
{
    private readonly RotateTransform orbit = new();
    private readonly RotateTransform upright = new();
    private readonly ScaleTransform reveal = new();
    private readonly TranslateTransform travel = new();
    private readonly ScaleTransform pressure = new();
    private readonly TranslateTransform elevation = new();
    private Canvas? face;
    private Control? caption;
    private Canvas? captionLayer;
    private Border? hit;
    private ShapePath? fill;
    private ShapePath? shadow;
    private ShapePath? hover;
    private ShapePath? confirmation;
    private ShapePath? outline;
    private double angle;
    private double halfAngle = 30;
    private bool confirmed;

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new RadialItemPeer(this);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        face = e.NameScope.Find<Canvas>("PART_Face");
        caption = e.NameScope.Find<Control>("PART_Caption");
        captionLayer = e.NameScope.Find<Canvas>("PART_CaptionLayer");
        hit = e.NameScope.Find<Border>("PART_Hit");
        fill = e.NameScope.Find<ShapePath>("PART_Fill");
        shadow = e.NameScope.Find<ShapePath>("PART_Shadow");
        hover = e.NameScope.Find<ShapePath>("PART_Hover");
        confirmation = e.NameScope.Find<ShapePath>("PART_Confirmation");
        outline = e.NameScope.Find<ShapePath>("PART_Outline");
        RenderTransform = new TransformGroup { Children = { reveal, travel, orbit } };
        if (face is not null) face.RenderTransform = new TransformGroup { Children = { pressure, elevation } };
        if (captionLayer is not null) captionLayer.RenderTransform = upright;
        if (shadow is not null) shadow.Effect = new BlurEffect { Radius = 5.5 };
        UpdateShape();
        UpdateFeedback();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsPressedProperty || change.Property == IsPointerOverProperty ||
            change.Property == IsFocusedProperty || change.Property == IsEffectivelyEnabledProperty || change.Property == AlderMotion.ReducedProperty)
            UpdateFeedback();
    }

    internal void SetPlacement(double centerAngle, double span)
    {
        if (angle == centerAngle && halfAngle == span / 2) return;
        angle = centerAngle;
        halfAngle = span / 2;
        UpdateShape();
    }

    internal void ApplyPose(double turn, double expansion, double opacity, bool interactive, bool reduced)
    {
        orbit.Angle = turn;
        upright.Angle = -turn;
        reveal.ScaleX = reveal.ScaleY = reduced ? 1 : .77 + .23 * expansion;
        var offset = AlderRadialMenuPanel.PolarVector(reduced ? 0 : -34 * (1 - expansion), angle);
        travel.X = offset.X;
        travel.Y = offset.Y;
        Opacity = opacity;
        IsHitTestVisible = interactive && expansion > .91;
    }

    internal void ResetFeedback() => SetConfirmed(false);

    internal void SetConfirmed(bool value)
    {
        confirmed = value;
        PseudoClasses.Set(":confirmed", value);
        UpdateFeedback();
    }

    private void UpdateShape()
    {
        if (hit is null || face is null || caption is null || captionLayer is null || fill is null || shadow is null ||
            hover is null || confirmation is null || outline is null) return;
        hit.Clip = fill.Data = shadow.Data = AlderRadialMenuPanel.Wedge(angle, halfAngle);
        var shadowOffset = AlderRadialMenuPanel.PolarVector(1.65, angle);
        shadow.RenderTransform = new TranslateTransform(shadowOffset.X, shadowOffset.Y);
        hover.Data = confirmation.Data = AlderRadialMenuPanel.Wedge(angle, halfAngle, .55);
        outline.Data = AlderRadialMenuPanel.Wedge(angle, halfAngle, 2.15);
        var point = AlderRadialMenuPanel.Polar(107, angle);
        double chord = 2 * 107 * Math.Sin(Math.Min(halfAngle, 90) * Math.PI / 180) - 10;
        caption.Width = Math.Clamp(chord, 4, 78);
        Canvas.SetLeft(caption, point.X - caption.Width / 2);
        Canvas.SetTop(caption, point.Y - 22.5);
        face.RenderTransformOrigin = captionLayer.RenderTransformOrigin = new RelativePoint(
            point.X / AlderRadialMenuPanel.Extent, point.Y / AlderRadialMenuPanel.Extent, RelativeUnit.Relative);
    }

    private void UpdateFeedback()
    {
        if (face is null) return;
        bool reduced = AlderMotion.GetReduced(this);
        bool pressed = IsEffectivelyEnabled && (IsPressed || confirmed);
        bool raised = IsEffectivelyEnabled && (IsPointerOver || Classes.Contains(":focus-visible")) && !pressed;
        if (reduced)
        {
            pressure.Transitions = null;
            elevation.Transitions = null;
        }
        else if (pressure.Transitions is null)
        {
            pressure.Transitions = new Transitions { FeedbackTransition(ScaleTransform.ScaleXProperty), FeedbackTransition(ScaleTransform.ScaleYProperty) };
            elevation.Transitions = new Transitions { FeedbackTransition(TranslateTransform.XProperty), FeedbackTransition(TranslateTransform.YProperty) };
        }
        pressure.ScaleX = pressure.ScaleY = !reduced && pressed ? .96 : 1;
        var offset = AlderRadialMenuPanel.PolarVector(reduced ? 0 : raised ? 3.2 : pressed ? -1.5 : 0, angle);
        elevation.X = offset.X;
        elevation.Y = offset.Y + (reduced ? 0 : raised ? -1.2 : pressed ? 1.35 : 0);
    }

    private static DoubleTransition FeedbackTransition(AvaloniaProperty property) => new()
    {
        Property = property, Duration = TimeSpan.FromMilliseconds(105), Easing = new CubicEaseOut(),
    };

    private sealed class RadialItemPeer(AlderRadialMenuItem owner) : ButtonAutomationPeer(owner)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.MenuItem;
    }
}
