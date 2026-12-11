using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

internal class AlderMenuViewport : AlderScrollViewer
{
    public static readonly AttachedProperty<bool> PointerHighlightProperty =
        AvaloniaProperty.RegisterAttached<AlderMenuViewport, StyledElement, bool>("PointerHighlight", inherits: true);

    public static bool GetPointerHighlight(StyledElement element) => element.GetValue(PointerHighlightProperty);
    public static void SetPointerHighlight(StyledElement element, bool value) => element.SetValue(PointerHighlightProperty, value);

    private const double RowTolerance = 1;
    private const double RowGapTolerance = 5;
    private TopLevel? root;
    private ItemsControl? menu;
    private MenuItem? hovered;

    public AlderMenuViewport()
    {
        AddHandler(PointerMovedEvent, TrackPointer, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(PointerPressedEvent, TrackPointer, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(PointerWheelChangedEvent, (_, _) => ClearHighlight(), RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    protected override Type StyleKeyOverride => typeof(AlderScrollViewer);

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        root = TopLevel.GetTopLevel(this);
        root?.AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        root?.RemoveHandler(KeyDownEvent, OnKeyDown);
        root = null;
        ClearHighlight();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        if (e.Pointer.Type == PointerType.Mouse) ClearHighlight();
        base.OnPointerExited(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == OffsetProperty) ClearHighlight();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e) => ClearHighlight();

    private void TrackPointer(object? sender, PointerEventArgs e)
    {
        if (e.Pointer.Type != PointerType.Mouse ||
            Content is not ItemsPresenter { TemplatedParent: ItemsControl owner }) return;

        var row = (e.Source as Visual)?.FindAncestorOfType<MenuItem>(includeSelf: true);
        if (row?.FindAncestorOfType<AlderMenuViewport>() != this) row = null;
        if (menu != owner)
        {
            ClearHighlight();
            menu = owner;
            owner.SetValue(PointerHighlightProperty, true);
        }

        if (e is not PointerPressedEventArgs &&
            hovered is { IsEffectivelyEnabled: true, IsEffectivelyVisible: true } current &&
            current.FindAncestorOfType<AlderMenuViewport>() == this)
        {
            // Keep the current highlight through the visual gap and small movements at a row edge.
            double tolerance = row is null ? RowGapTolerance : RowTolerance;
            if (new Rect(current.Bounds.Size).Inflate(new Thickness(0, tolerance)).ContainsExclusive(e.GetPosition(current)))
                return;
        }

        SetHovered(row is { IsEffectivelyEnabled: true, IsEffectivelyVisible: true } &&
            !row.Classes.Contains(":separator") ? row : null);
    }

    private void ClearHighlight()
    {
        SetHovered(null);
        menu?.ClearValue(PointerHighlightProperty);
        menu = null;
    }

    private void SetHovered(MenuItem? row)
    {
        if (hovered == row) return;
        hovered?.Classes.Remove("alder-menu-hover");
        hovered = row;
        hovered?.Classes.Add("alder-menu-hover");
    }
}
