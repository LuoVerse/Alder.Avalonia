using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

internal sealed class AlderRadialMenuPanel : Panel
{
    internal const double Extent = 364;
    internal const double Center = Extent / 2;
    private const double Inner = 62;
    private const double Outer = 150;
    private static readonly Size Square = new(Extent, Extent);

    protected override Size MeasureOverride(Size availableSize)
    {
        foreach (var child in Children) child.Measure(Square);
        return Square;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        double span = 360d / Math.Max(1, Children.Count);
        for (int i = 0; i < Children.Count; i++)
        {
            if (Children[i] is AlderRadialMenuItem item) item.SetPlacement(-90 + span * i, span);
            Children[i].Arrange(new Rect(Square));
        }
        return finalSize;
    }

    internal static Point Polar(double radius, double degrees) => new Point(Center, Center) + PolarVector(radius, degrees);

    internal static Vector PolarVector(double radius, double degrees)
    {
        double radians = degrees * Math.PI / 180;
        return new Vector(radius * Math.Cos(radians), radius * Math.Sin(radians));
    }

    internal static Geometry Wedge(double angle, double halfAngle, double inset = 0)
    {
        double outer = Outer - inset;
        double inner = Inner + inset;
        double edgeOuter = Math.Min((4 + inset) / outer * 180 / Math.PI, halfAngle * .22);
        double edgeInner = Math.Min((4 + inset) / inner * 180 / Math.PI, halfAngle * .22);
        double corner = Math.Min(10, (halfAngle - edgeInner) * Math.PI / 180 * inner * .54);
        double roundOuter = corner / outer * 180 / Math.PI;
        double roundInner = corner / inner * 180 / Math.PI;
        double startOuter = angle - halfAngle + edgeOuter;
        double endOuter = angle + halfAngle - edgeOuter;
        double startInner = angle - halfAngle + edgeInner;
        double endInner = angle + halfAngle - edgeInner;
        var geometry = new StreamGeometry();
        using var path = geometry.Open();
        path.BeginFigure(Polar(outer, startOuter + roundOuter), true);
        path.ArcTo(Polar(outer, endOuter - roundOuter), new Size(outer, outer), 0,
            endOuter - startOuter - 2 * roundOuter > 180, SweepDirection.Clockwise);
        path.QuadraticBezierTo(Polar(outer, endOuter), Polar(outer - corner, endOuter));
        path.LineTo(Polar(inner + corner, endInner));
        path.QuadraticBezierTo(Polar(inner, endInner), Polar(inner, endInner - roundInner));
        path.ArcTo(Polar(inner, startInner + roundInner), new Size(inner, inner), 0,
            endInner - startInner - 2 * roundInner > 180, SweepDirection.CounterClockwise);
        path.QuadraticBezierTo(Polar(inner, startInner), Polar(inner + corner, startInner));
        path.LineTo(Polar(outer - corner, startOuter));
        path.QuadraticBezierTo(Polar(outer, startOuter), Polar(outer, startOuter + roundOuter));
        path.EndFigure(true);
        return geometry;
    }
}
