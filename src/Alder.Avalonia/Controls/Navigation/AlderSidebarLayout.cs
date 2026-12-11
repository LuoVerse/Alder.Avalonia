using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Media.Transformation;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

/// <summary>Places one shared selection surface behind the realized navigation rows.</summary>
internal sealed class AlderSidebarTrack : Panel
{
    private readonly Transitions slide =
    [
        new TransformOperationsTransition
        {
            Property = RenderTransformProperty,
            Duration = TimeSpan.FromMilliseconds(250),
            Easing = new SplineEasing(.22, .82, .27, 1)
        }
    ];
    private ScrollContentPresenter? scrollViewport;
    private AlderSidebarItem? displayedRow;
    private object? displayedSelection;
    private Rect destination;

    public AlderSidebarTrack() => LayoutUpdated += (_, _) =>
    {
        if (!IsArrangeValid || Children.Count != 2 || Children[0] is not Border marker ||
            TemplatedParent is AlderSidebarMenu { UsesSidebarTrack: true }) return;
        var (selection, row, bounds) = ReadActive();
        if (row is null ? displayedRow is not null :
            CanShow(selection, row, bounds) && (row != displayedRow || bounds != destination ||
                !Equals(selection, displayedSelection) || !marker.IsVisible || NeedsVisibleOrigin(marker, bounds)))
            InvalidateArrange();
    };

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        scrollViewport = this.FindAncestorOfType<ScrollContentPresenter>();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        displayedRow?.SetCurrentRow(false);
        displayedRow = null;
        displayedSelection = null;
        destination = default;
        scrollViewport = null;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == AlderMotion.ReducedProperty) InvalidateArrange();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Children.Count != 2) return base.MeasureOverride(availableSize);
        Children[0].Measure(default);
        Children[1].Measure(availableSize);
        return Children[1].DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Children.Count != 2 || Children[0] is not Border marker) return base.ArrangeOverride(finalSize);
        Children[1].Arrange(new Rect(finalSize));
        var (selection, row, bounds) = ReadActive();
        if (row?.RowSurface is not { } surface || !CanShow(selection, row, bounds))
        {
            displayedRow?.SetCurrentRow(false);
            displayedRow = null;
            marker.IsVisible = false;
            if (selection is null)
            {
                displayedSelection = null;
                destination = default;
            }
            return finalSize;
        }

        var current = ReadPosition(marker);
        bool changed = !Equals(selection, displayedSelection) || !marker.IsVisible || row != displayedRow;
        bool animate = destination.Width > 0 && !AlderMotion.GetReduced(this) &&
            (changed || current != destination.Position);
        if (row != displayedRow)
        {
            displayedRow?.SetCurrentRow(false);
            row.SetCurrentRow(true);
        }
        marker.IsVisible = true;
        marker.SetCurrentValue(Border.CornerRadiusProperty, surface.CornerRadius);
        // Keep the layout origin fixed while the transform interpolates from the on-screen position.
        marker.Arrange(new Rect(bounds.Size));
        var start = animate ? LimitToViewport(current, bounds) : current;
        if (start != current) SetPosition(marker, start, animate: false);
        if (bounds.Position != destination.Position || changed || start != current || (!animate && marker.Transitions is not null))
            SetPosition(marker, bounds.Position, animate);

        displayedRow = row;
        displayedSelection = selection;
        destination = bounds;
        return finalSize;
    }

    private (object? Selection, AlderSidebarItem? Row, Rect Bounds) ReadActive()
    {
        var menu = TemplatedParent switch
        {
            AlderSidebar { SelectedMenu: { UsesSidebarTrack: true } selectedMenu } => selectedMenu,
            AlderSidebarMenu { UsesSidebarTrack: false } standalone => standalone,
            _ => null
        };
        var selection = menu?.SelectedItem;
        var item = menu?.GetSelectionRow();
        return item?.RowSurface is { IsArrangeValid: true, IsEffectivelyVisible: true } row &&
            row.TranslatePoint(default, this) is { } position && row.Bounds.Width > 0 && row.Bounds.Height > 0
            ? (selection, item, new Rect(position, row.Bounds.Size)) : (selection, null, default);
    }

    private bool CanShow(object? selection, AlderSidebarItem row, Rect bounds) =>
        (Equals(selection, displayedSelection) && row == displayedRow) ||
        ReadViewport() is not { } viewport || viewport.Intersects(bounds);

    private Rect? ReadViewport() =>
        scrollViewport is { } viewport && viewport.TranslatePoint(default, this) is { } top
            ? new Rect(top, viewport.Bounds.Size) : null;

    private bool NeedsVisibleOrigin(Border marker, Rect bounds) =>
        marker.Transitions is not null && ReadPosition(marker) is var origin && LimitToViewport(origin, bounds) != origin;

    private Point LimitToViewport(Point origin, Rect target) =>
        ReadViewport() is { } viewport && viewport.Intersects(target)
            ? origin.WithY(Math.Clamp(origin.Y, viewport.Top - target.Height, viewport.Bottom)) : origin;

    private static Point ReadPosition(Border marker)
    {
        var transform = marker.RenderTransform?.Value ?? Matrix.Identity;
        return new Point(transform.M31, transform.M32);
    }

    private void SetPosition(Border marker, Point position, bool animate)
    {
        var transitions = animate ? slide : null;
        if (marker.Transitions != transitions) marker.Transitions = transitions;
        var offset = new TransformOperations.Builder(1);
        offset.AppendTranslate(position.X, position.Y);
        marker.RenderTransform = offset.Build();
    }
}

/// <summary>Centers the row surface as the host approaches the width of the icon rail.</summary>
internal sealed class AlderSidebarRowFrame : Decorator
{
    public static readonly StyledProperty<double> RailSizeProperty =
        AvaloniaProperty.Register<AlderSidebarRowFrame, double>(nameof(RailSize), 36);

    public double RailSize { get => GetValue(RailSizeProperty); set => SetValue(RailSizeProperty, value); }

    static AlderSidebarRowFrame() => AffectsMeasure<AlderSidebarRowFrame>(RailSizeProperty);

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Child is not { } child) return default;
        // Measure the button at the inset width so the fading label cannot widen its layout.
        double inset = GetInset(availableSize.Width);
        child.Measure(new Size(availableSize.Width - 2 * inset, availableSize.Height));
        return child.DesiredSize.WithWidth(child.DesiredSize.Width + 2 * inset);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        double inset = GetInset(finalSize.Width);
        Child?.Arrange(new Rect(inset, 0, finalSize.Width - 2 * inset, finalSize.Height));
        return finalSize;
    }

    private double GetInset(double width)
    {
        double collapsedWidth = this.FindAncestorOfType<AlderAppLayout>()?.CollapsedSidebarWidth ?? 48;
        if (width <= collapsedWidth) return Math.Max(0, (width - RailSize) / 2);
        return Math.Clamp((collapsedWidth + 16 - width) / 16, 0, 1) * Math.Max(0, (collapsedWidth - RailSize) / 2);
    }
}

/// <summary>Preserves label measurement while moving the icon between the row inset and the center of the rail.</summary>
internal sealed class AlderSidebarRowContent : Panel
{
    private const double LabelGap = 12;
    private const double IconRailContentWidth = 20;
    private bool ReserveIconSpace => TemplatedParent is AlderSidebarItem { IsNested: true };

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Children.Count < 2) return base.MeasureOverride(availableSize);
        double remaining = availableSize.Width;
        double width = 0;
        double height = 0;
        var icon = Children[0];
        if (icon.IsVisible)
        {
            icon.Measure(new Size(double.PositiveInfinity, availableSize.Height));
            double contribution = icon.DesiredSize.Width + LabelGap;
            width += contribution;
            remaining -= contribution;
            height = icon.DesiredSize.Height;
        }
        else if (ReserveIconSpace)
        {
            width += IconRailContentWidth + LabelGap;
            remaining -= IconRailContentWidth + LabelGap;
        }
        for (int index = Children.Count - 1; index >= 1; index--)
        {
            var child = Children[index];
            if (!child.IsVisible) continue;
            double allowed = index == 1 ? Math.Max(64, remaining) : double.PositiveInfinity;
            child.Measure(new Size(allowed, availableSize.Height));
            double contribution = child.DesiredSize.Width + LabelGap;
            remaining -= contribution;
            width += contribution;
            height = Math.Max(height, child.DesiredSize.Height);
        }
        return new Size(Math.Min(availableSize.Width, Math.Max(0, width - LabelGap)), height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Children.Count < 2) return base.ArrangeOverride(finalSize);
        var icon = Children[0];
        var label = Children[1];
        double width = finalSize.Width;
        double compactWidth = TemplatedParent is AlderSidebar
            ? this.FindAncestorOfType<AlderAppLayout>()?.CollapsedSidebarWidth ?? 48
            : IconRailContentWidth;
        double rail = 1 - Math.Clamp((width - compactWidth) / 62, 0, 1);
        double iconX = Math.Max(0, (width - icon.DesiredSize.Width) / 2) * rail * rail;
        if (icon.IsVisible) Place(icon, iconX, icon.DesiredSize.Width);

        double right = width;
        for (int index = Children.Count - 1; index >= 2; index--)
        {
            var trailing = Children[index];
            if (!trailing.IsVisible) continue;
            right -= trailing.DesiredSize.Width;
            Place(trailing, right, trailing.DesiredSize.Width);
            right -= LabelGap;
        }

        double left = icon.IsVisible ? iconX + icon.DesiredSize.Width + LabelGap :
            ReserveIconSpace ? IconRailContentWidth + LabelGap : 0;
        if (label.IsVisible) Place(label, left, Math.Max(64, right - left));
        return finalSize;

        void Place(Control child, double x, double childWidth) => child.Arrange(new Rect(x,
            Math.Max(0, (finalSize.Height - child.DesiredSize.Height) / 2), childWidth, child.DesiredSize.Height));
    }
}
