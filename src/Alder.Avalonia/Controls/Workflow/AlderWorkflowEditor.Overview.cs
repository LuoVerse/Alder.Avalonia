using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderWorkflowEditor
{
    private WorkflowOverview? overviewSurface;

    private sealed class WorkflowOverview : Grid
    {
        private const double Radius = 6;
        private static readonly Cursor NavigateCursor = new(StandardCursorType.Hand);
        private readonly AlderWorkflowEditor editor;
        private readonly WorkflowCanvas scene;
        private readonly Viewbox scaleHost = new()
        {
            Stretch = Stretch.Uniform, Margin = new Thickness(6.5), IsHitTestVisible = false
        };
        private readonly ViewportOutline outline;
        private IPointer? pointer;
        private Point pressPosition;
        private Vector grabOffset;
        private bool moved;

        public WorkflowOverview(AlderWorkflowEditor editor)
        {
            this.editor = editor;
            scene = new WorkflowCanvas(interactive: false, routeSource: editor.canvas) { IsHitTestVisible = false };
            outline = new ViewportOutline(this) { IsHitTestVisible = false };
            Name = "WorkflowMiniMap";
            Width = 216;
            Height = 136;
            ClipToBounds = true;
            Background = Brushes.Transparent;
            Cursor = NavigateCursor;
            var backdrop = new Border { CornerRadius = new CornerRadius(Radius), BorderThickness = new Thickness(1), IsHitTestVisible = false };
            backdrop[!Border.BackgroundProperty] = new DynamicResourceExtension("WorkflowCanvasBrush");
            backdrop[!Border.BorderBrushProperty] = new DynamicResourceExtension("AlderBorder");
            Children.Add(backdrop);
            Children.Add(scaleHost);
            Children.Add(outline);
            scaleHost.SizeChanged += (_, _) => outline.InvalidateVisual();
            scene.SizeChanged += (_, _) => outline.InvalidateVisual();
            editor.viewport.SizeChanged += (_, _) => InvalidateViewport();
            editor.scaledCanvas.SizeChanged += (_, _) => InvalidateViewport();
            AutomationProperties.SetName(this, "流程小地图");
            AutomationProperties.SetHelpText(this, "点击定位画布，或拖动视口框查看其他区域。");
            ActualThemeVariantChanged += (_, _) => InvalidateViewport();
        }

        public void SetOpen(bool open)
        {
            scaleHost.Child = open ? scene : null;
            UpdateScene();
        }

        public void UpdateScene()
        {
            if (scaleHost.Child is null) return;
            // Use the same native node and wire visuals, with an independent viewport so
            // the renderer also draws nodes currently outside the main canvas viewport.
            scene.Update(editor.workflow, editor.selected, editor.sources, editor.ShowRejectRoutes,
                editor.ShowApprovalDeadlines, editor.inspectedOutput, editor.conditions);
            InvalidateViewport();
        }

        public void SelectNode(WorkflowNode node)
        {
            if (scaleHost.Child is not null) scene.SelectCard(node);
        }

        public void InspectOutput(WorkflowOutput? output)
        {
            if (scaleHost.Child is not null) scene.InspectOutput(output);
        }

        public void MoveNode(WorkflowNode node)
        {
            if (scaleHost.Child is not null) scene.SyncPosition(node);
        }

        public void InvalidateViewport()
        {
            if (scaleHost.Child is null) return;
            // Keep the pointer-to-world mapping fixed while the overview itself is being dragged.
            if (pointer is null)
            {
                var extent = editor.canvas.OverviewExtent;
                if (WorldViewport() is { } viewport) extent = extent.Union(viewport);
                scene.SetExtent(extent);
            }
            outline.InvalidateVisual();
        }

        private Rect Area => new Rect(Bounds.Size).Deflate(.5);

        private Rect? WorldViewport()
        {
            var viewport = editor.viewport;
            if (viewport.Bounds.Width <= 0 || viewport.Bounds.Height <= 0 ||
                viewport.TranslatePoint(default, editor.canvas) is not { } first ||
                viewport.TranslatePoint(new Rect(viewport.Bounds.Size).BottomRight, editor.canvas) is not { } last)
                return null;
            return new Rect(editor.canvas.ToWorld(first), editor.canvas.ToWorld(last));
        }

        private Rect? VisibleArea()
        {
            if (WorldViewport() is not { } viewport ||
                scene.TranslatePoint(scene.ToCanvas(viewport.TopLeft), this) is not { } topLeft ||
                scene.TranslatePoint(scene.ToCanvas(viewport.BottomRight), this) is not { } bottomRight)
                return null;
            return new Rect(topLeft, bottomRight);
        }

        private void RenderViewport(DrawingContext context)
        {
            var area = Area;
            if (VisibleArea() is not { } view) return;
            view = view.Intersect(area.Deflate(2));
            if (view.Width <= 0 || view.Height <= 0) return;

            using var clip = context.PushClip(new RoundedRect(area.Deflate(1), Radius - 1));
            using (context.PushOpacity(.12))
            {
                var shade = WorkflowCanvas.Brush(this, "AlderInk");
                context.FillRectangle(shade, new Rect(area.X, area.Y, area.Width, view.Top - area.Top));
                context.FillRectangle(shade, new Rect(area.X, view.Bottom, area.Width, area.Bottom - view.Bottom));
                context.FillRectangle(shade, new Rect(area.X, view.Top, view.Left - area.Left, view.Height));
                context.FillRectangle(shade, new Rect(view.Right, view.Top, area.Right - view.Right, view.Height));
            }
            context.DrawRectangle(null, new Pen(WorkflowCanvas.Brush(this, "AlderAccent"), 1), view, 3, 3);
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            var cursor = e.GetCurrentPoint(this);
            if (!cursor.Properties.IsLeftButtonPressed || pointer is not null || !Area.Contains(cursor.Position) ||
                this.TranslatePoint(cursor.Position, scene) is not { } world) return;

            pointer = e.Pointer;
            pressPosition = cursor.Position;
            var view = VisibleArea();
            bool grabbing = view is { } visible && visible.Contains(pressPosition);
            grabOffset = grabbing && this.TranslatePoint(view!.Value.Center, scene) is { } center
                ? (Vector)(world - center) : default;
            moved = false;
            if (!grabbing) CenterOn(scene.ToWorld(world));
            e.PreventGestureRecognition();
            e.Pointer.Capture(this);
            e.Handled = true;
        }

        protected override void OnPointerMoved(PointerEventArgs e)
        {
            base.OnPointerMoved(e);
            if (e.Pointer != pointer) return;
            var position = e.GetPosition(this);
            if (!moved && ((Vector)(position - pressPosition)).Length < 3) return;
            moved = true;
            MoveTo(position);
            e.Handled = true;
        }

        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            base.OnPointerReleased(e);
            if (e.Pointer != pointer || e.InitialPressMouseButton != MouseButton.Left) return;
            if (moved) MoveTo(e.GetPosition(this));
            else if (grabOffset != default && this.TranslatePoint(pressPosition, scene) is { } world) CenterOn(scene.ToWorld(world));
            pointer = null;
            e.Pointer.Capture(null);
            InvalidateViewport();
            e.Handled = true;
        }

        protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
        {
            base.OnPointerCaptureLost(e);
            if (e.Pointer != pointer) return;
            pointer = null;
            InvalidateViewport();
        }

        private void MoveTo(Point position)
        {
            // Keep the original grip point as the pointer moves.
            if (this.TranslatePoint(position, scene) is { } world) CenterOn(scene.ToWorld(world - grabOffset));
        }

        private void CenterOn(Point world)
        {
            var viewport = editor.viewport;
            var extent = scene.Extent;
            world = new(Math.Clamp(world.X, extent.Left, extent.Right), Math.Clamp(world.Y, extent.Top, extent.Bottom));
            if (editor.canvas.TranslatePoint(editor.canvas.ToCanvas(world), viewport) is not { } screen) return;
            var requestedScroll = (Vector)(screen - new Rect(viewport.Bounds.Size).Center);
            var before = viewport.Offset;
            viewport.Offset += requestedScroll;
            editor.MoveCanvasBy(viewport.Offset - before - requestedScroll);
        }

        private sealed class ViewportOutline(WorkflowOverview owner) : Control
        {
            public override void Render(DrawingContext context) => owner.RenderViewport(context);
        }
    }
}
