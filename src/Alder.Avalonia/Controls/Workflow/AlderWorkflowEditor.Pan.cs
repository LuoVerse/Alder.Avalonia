using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderWorkflowEditor
{
    private readonly TranslateTransform canvasPanTransform = new();
    private readonly MatrixTransform canvasPaneTransform = new(Matrix.Identity);
    private readonly TranslateTransform canvasToolsPaneTransform = new();
    private readonly Cursor canvasHand = new(StandardCursorType.Hand);
    private readonly Cursor canvasMoving = new(StandardCursorType.SizeAll);
    private CanvasPanDrag? canvasPanDrag;
    private DotField? canvasDots;
    private int canvasPaneMotionVersion;
    private Action? cancelCanvasFocus;
    private Vector CanvasPan => new(canvasPanTransform.X, canvasPanTransform.Y);

    private sealed class CanvasPanDrag(IPointer pointer, Point origin, Vector offset)
    {
        public IPointer Pointer { get; } = pointer;
        public Point Origin { get; } = origin;
        public Vector Offset { get; } = offset;
        public bool Started { get; set; }
    }

    private void ConfigureCanvasPan()
    {
        scaledCanvas.RenderTransformOrigin = RelativePoint.TopLeft;
        scaledCanvas.RenderTransform = new TransformGroup { Children = { canvasPaneTransform, canvasPanTransform } };
        viewport.Cursor = canvasHand;
        viewport.PointerPressed += BeginCanvasPan;
        viewport.PointerMoved += UpdateCanvasPan;
        viewport.PointerReleased += EndCanvasPanOnRelease;
        viewport.AddHandler(PointerWheelChangedEvent, ZoomCanvasOnWheel, RoutingStrategies.Tunnel);
        viewport.PointerCaptureLost += (_, e) =>
        {
            if (e.Pointer == canvasPanDrag?.Pointer && e.Pointer.Captured != viewport) FinishCanvasPan();
        };
        viewport.DetachedFromVisualTree += (_, _) => FinishCanvasPan();
        viewport.ScrollChanged += (_, _) => UpdateCanvasDotPhase();
    }

    private void ZoomCanvasOnWheel(object? sender, PointerWheelEventArgs e)
    {
        if ((e.KeyModifiers & KeyModifiers.Control) == 0)
        {
            if (e.Delta != default) fit = false;
            return;
        }
        if (e.Delta.Y == 0) return;
        e.Handled = true;
        ChangeZoom(zoom + (double)zoomField.Increment * e.Delta.Y, e.GetPosition(viewport));
    }

    private void BeginCanvasPan(object? sender, PointerPressedEventArgs e)
    {
        // Node cards handle their own presses before the event reaches the viewport.
        if (canvasPanDrag is not null || placement is not null || e.Pointer.Type != PointerType.Mouse ||
            !e.GetCurrentPoint(viewport).Properties.IsLeftButtonPressed || e.Source is not Visual source) return;
        foreach (var part in source.GetSelfAndVisualAncestors())
        {
            if (part is ScrollBar) return;
            if (part is not ScrollContentPresenter) continue;
            InterruptCanvasFocus();
            canvasPanDrag = new CanvasPanDrag(e.Pointer, e.GetPosition(viewport), CanvasPan);
            e.Pointer.Capture(viewport);
            e.PreventGestureRecognition();
            e.Handled = true;
            return;
        }
    }

    private void UpdateCanvasPan(object? sender, PointerEventArgs e)
    {
        if (canvasPanDrag is not { } drag || drag.Pointer != e.Pointer) return;
        Vector delta = e.GetPosition(viewport) - drag.Origin;
        if (!drag.Started)
        {
            if (delta.Length < 4) return;
            drag.Started = true;
            fit = false;
            viewport.Cursor = canvasMoving;
        }
        SetCanvasPan(drag.Offset + delta);
        e.Handled = true;
    }

    private void EndCanvasPanOnRelease(object? sender, PointerReleasedEventArgs e)
    {
        if (canvasPanDrag is not { } drag || e.Pointer != drag.Pointer || e.InitialPressMouseButton != MouseButton.Left) return;
        if (drag.Started)
            SetCanvasPan(drag.Offset + (Vector)(e.GetPosition(viewport) - drag.Origin));
        FinishCanvasPan();
        e.Handled = true;
    }

    private void FinishCanvasPan()
    {
        if (canvasPanDrag is not { } drag) return;
        canvasPanDrag = null;
        viewport.Cursor = canvasHand;
        if (drag.Pointer.Captured == viewport) drag.Pointer.Capture(null);
    }

    private void MoveCanvasBy(Vector delta)
    {
        if (delta == default) return;
        fit = false;
        SetCanvasPan(CanvasPan + delta);
    }

    private void SetCanvasPan(Vector offset)
    {
        if (CanvasPan == offset) return;
        canvasPanTransform.X = offset.X;
        canvasPanTransform.Y = offset.Y;
        UpdateCanvasDotPhase();
        overviewSurface?.InvalidateViewport();
    }

    private void UpdateCanvasDotPhase() => canvasDots?.SetPhase(CanvasPan - viewport.Offset);

    private void PreserveCanvasCamera(Rect previousExtent)
    {
        if (!fit && canvas.TranslatePoint(default(Point) - (Vector)previousExtent.TopLeft, viewport) is { } before)
        {
            // A new node on the left or top moves the sheet's local origin. Keep the
            // document origin fixed on screen so a node stays under the pointer.
            viewport.UpdateLayout();
            if (canvas.TranslatePoint(canvas.ToCanvas(default), viewport) is { } after)
                SetCanvasPan(CanvasPan + (Vector)(before - after));
        }
        overviewSurface?.InvalidateViewport();
    }

    private readonly record struct CanvasFrame(Point Origin, double Scale, Point? ToolsOrigin, Vector DotPhase);

    private CanvasFrame? CaptureCanvasFrame(Visual relativeTo, Control tools)
    {
        if (canvas.TranslatePoint(canvas.ToCanvas(default), relativeTo) is not { } origin ||
            canvas.TranslatePoint(canvas.ToCanvas(new Point(1, 0)), relativeTo) is not { } atOne) return null;
        return new CanvasFrame(origin, ((Vector)(atOne - origin)).Length, tools.TranslatePoint(default, relativeTo), CanvasPan - viewport.Offset);
    }

    private Action<double>? TweenCanvasToLayout(Visual relativeTo, Control tools, CanvasFrame? previous)
    {
        if (previous is not { Scale: > 0 } start || CaptureCanvasFrame(relativeTo, tools) is not { Scale: > 0 } end ||
            scaledCanvas.TranslatePoint(default, relativeTo) is not { } pivot) return null;

        var travel = (Vector)(start.Origin - end.Origin);
        var toolsTravel = start.ToolsOrigin is { } from && end.ToolsOrigin is { } to ? (Vector)(from - to) : default;
        double zoomRatio = start.Scale / end.Scale;
        if (travel.Length < .01 && toolsTravel.Length < .01 && Math.Abs(1 - zoomRatio) < .0001) return null;

        int version = canvasPaneMotionVersion;
        // Commit the final fit once. The temporary transform puts the live graph back at its
        // on-screen start, including both the position and scale, and relaxes to that fit.
        return progress =>
        {
            if (version != canvasPaneMotionVersion) return;
            double remaining = 1 - progress;
            double scale = 1 + (zoomRatio - 1) * remaining;
            var offset = travel * remaining + (Vector)(end.Origin - pivot) * (1 - scale);
            canvasPaneTransform.Matrix = Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(offset.X, offset.Y);
            canvasToolsPaneTransform.X = toolsTravel.X * remaining;
            canvasToolsPaneTransform.Y = toolsTravel.Y * remaining;
            canvasDots?.SetPhase(end.DotPhase + (start.DotPhase - end.DotPhase) * remaining);
            overviewSurface?.InvalidateViewport();
        };
    }

    private void ResetCanvasPaneMotion()
    {
        cancelCanvasFocus?.Invoke();
        cancelCanvasFocus = null;
        canvasPaneMotionVersion++;
        canvasPaneTransform.Matrix = Matrix.Identity;
        canvasToolsPaneTransform.X = 0;
        canvasToolsPaneTransform.Y = 0;
        UpdateCanvasDotPhase();
    }

    private void CenterCanvasOn(WorkflowNode node)
    {
        double width = viewport.Bounds.Width - libraryInset;
        if (width <= 0 || viewport.Bounds.Height <= 0) return;
        double scale = Math.Min(zoom, width / (WorkflowCanvas.NodeWidth + 24));
        if (scale < zoom)
        {
            SetZoom(scale);
            viewport.UpdateLayout();
        }
        var center = node.Position + new Vector(WorkflowCanvas.NodeWidth / 2, WorkflowCanvas.NodeHeight / 2);
        if (canvas.TranslatePoint(canvas.ToCanvas(center), viewport) is { } position)
            SetCanvasPan(CanvasPan + (Vector)(new Point(libraryInset + width / 2, viewport.Bounds.Height / 2) - position));
    }

    private void AnimateCanvasFocus(Visual target, Action<double> moveCanvas)
    {
        if (TopLevel.GetTopLevel(target) is { } root)
            cancelCanvasFocus = WorkflowPanelReveal.Animate(root, target, TimeSpan.FromMilliseconds(540), moveCanvas, () => cancelCanvasFocus = null);
    }

    private void InterruptCanvasFocus()
    {
        if (cancelCanvasFocus is null) return;
        var from = canvas.TranslatePoint(default, viewport);
        ResetCanvasPaneMotion();
        if (from is { } previous && canvas.TranslatePoint(default, viewport) is { } settled)
            SetCanvasPan(CanvasPan + (Vector)(previous - settled));
    }
}
