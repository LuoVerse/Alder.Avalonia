using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderWorkflowEditor
{
    private readonly Canvas placementLayer = new() { IsHitTestVisible = false };
    private readonly AlderCard placementPreview = new()
    {
        Name = "NodePlacementPreview", Width = WorkflowCanvas.NodeWidth, Height = WorkflowCanvas.NodeHeight,
        Opacity = .75, IsVisible = false, RenderTransformOrigin = RelativePoint.TopLeft
    };
    private Grid placementBoard = null!;
    private PlacementDrag? placement;

    private sealed class PlacementDrag(IPointer pointer, AlderButton source, Point origin, WorkflowNodeKind kind, WorkflowGraph document)
    {
        public IPointer Pointer { get; } = pointer;
        public AlderButton Source { get; } = source;
        public Point Origin { get; } = origin;
        public WorkflowNodeKind Kind { get; } = kind;
        public WorkflowGraph Document { get; } = document;
        public bool Started { get; set; }
        public bool SwitchedPane { get; set; }
    }

    private void ConfigurePlacementBoard(Grid board)
    {
        placementBoard = board;
        board.Focusable = true;
        placementLayer.Children.Add(placementPreview);
        board.Children.Add(placementLayer);
        board.PointerMoved += MovePlacement;
        board.PointerReleased += ReleasePlacement;
        board.PointerCaptureLost += (_, e) =>
        {
            if (e.Pointer == placement?.Pointer && e.Pointer.Captured != board) EndPlacement(false);
        };
        board.KeyDown += (_, e) =>
        {
            if (placement is null || e.Key != Key.Escape) return;
            EndPlacement(false);
            e.Handled = true;
        };
        board.DetachedFromVisualTree += (_, _) => EndPlacement(false);
    }

    private void EnablePaletteDrag(AlderButton button, WorkflowNodeKind kind)
    {
        button.AddHandler(PointerPressedEvent, (_, e) =>
        {
            if (placement is not null || canvasPanDrag is not null || !button.IsEffectivelyEnabled ||
                !e.GetCurrentPoint(button).Properties.IsLeftButtonPressed) return;
            placement = new(e.Pointer, button, e.GetPosition(this), kind, workflow);
            placementBoard.Focus(NavigationMethod.Pointer);
            e.PreventGestureRecognition();
            e.Pointer.Capture(placementBoard);
            e.Handled = true;
        }, RoutingStrategies.Tunnel);
    }

    private void MovePlacement(object? sender, PointerEventArgs e)
    {
        if (placement is not { } drag || drag.Pointer != e.Pointer) return;
        if (!drag.Started)
        {
            Vector delta = e.GetPosition(this) - drag.Origin;
            if (delta.Length < 5) return;
            if (singlePane && new Rect(drag.Source.Bounds.Size).Contains(e.GetPosition(drag.Source))) return;
            drag.Started = true;
            if (singlePane && compactPane == WorkspacePane.Library)
            {
                drag.SwitchedPane = true;
                ShowCompactPane(WorkspacePane.Canvas);
                TopLevel.GetTopLevel(this)?.UpdateLayout();
            }
            placementPreview.Content = Row(9, Glyph(WorkflowCanvas.IconKey(drag.Kind), WorkflowCanvas.Tone(drag.Kind), 22),
                new AlderTypography { Text = WorkflowCanvas.KindName(drag.Kind), Type = TypographyType.H6 });
            placementPreview.RenderTransform = new ScaleTransform(zoom, zoom);
        }
        var display = DropPosition(e).HasValue ? viewport.TranslatePoint(PreviewTopLeft(e), placementLayer) : null;
        placementPreview.IsVisible = display.HasValue;
        if (display is { } point)
        {
            Canvas.SetLeft(placementPreview, point.X);
            Canvas.SetTop(placementPreview, point.Y);
        }
        e.Handled = true;
    }

    private Point PreviewTopLeft(PointerEventArgs e)
    {
        var point = e.GetPosition(viewport);
        return point - new Vector(WorkflowCanvas.NodeWidth * zoom / 2, WorkflowCanvas.NodeHeight * zoom / 2);
    }

    private Point? DropPosition(PointerEventArgs e)
    {
        if (!viewport.IsEffectivelyVisible || !ReferenceEquals(placement?.Document, workflow)) return null;
        if (!new Rect(viewport.Bounds.Size).Contains(e.GetPosition(viewport))) return null;
        // Capture stays on the board, including when the compact library is replaced by the canvas.
        // Check the arranged surfaces directly so the very first drag frame can show a valid preview.
        foreach (var overlay in placementBoard.Children)
            if (overlay != viewport && CoversDropPoint(overlay)) return null;
        if (CoversDropPoint(checkNotice)) return null;
        var presenter = viewport.GetVisualDescendants().OfType<ScrollContentPresenter>().FirstOrDefault();
        return presenter is not null && new Rect(presenter.Bounds.Size).Contains(e.GetPosition(presenter))
            ? WorkflowCanvas.PlacementPosition(canvas.ToWorld(e.GetPosition(canvas))) : null;

        bool CoversDropPoint(Control overlay) => overlay.IsHitTestVisible && overlay.IsEffectivelyVisible &&
            new Rect(overlay.Bounds.Size).Contains(e.GetPosition(overlay));
    }

    private void ReleasePlacement(object? sender, PointerReleasedEventArgs e)
    {
        if (placement is not { } drag || drag.Pointer != e.Pointer || e.InitialPressMouseButton != MouseButton.Left) return;
        var position = drag.Started ? DropPosition(e) : null;
        EndPlacement(position.HasValue);
        if (position is { } point)
        {
            fit = false;
            AddNode(drag.Kind, point);
        }
        e.Handled = true;
    }

    private void EndPlacement(bool committed)
    {
        if (placement is not { } drag) return;
        placement = null;
        placementPreview.IsVisible = false;
        if (drag.Pointer.Captured == placementBoard) drag.Pointer.Capture(null);
        if (!committed && drag.SwitchedPane && singlePane) ShowCompactPane(WorkspacePane.Library);
    }
}
