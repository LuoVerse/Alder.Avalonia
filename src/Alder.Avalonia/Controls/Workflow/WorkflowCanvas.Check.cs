using Avalonia;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

internal sealed partial class WorkflowCanvas
{
    internal sealed class CheckPath(WorkflowNode source, WorkflowNode target, WorkflowOutput output, WorkflowWireRouter.Path? route)
    {
        public WorkflowNode Source { get; } = source;
        public WorkflowNode Target { get; } = target;
        public WorkflowOutput Output { get; } = output;
        public WorkflowWireRouter.Path? Route { get; } = route;
        public double Length => Route?.Length ?? 0;
    }

    internal sealed record CheckFrame(WorkflowNode[] Nodes, CheckPath[] Paths, double Progress, WorkflowNode? FailedNode = null);

    private readonly HashSet<WorkflowNode> checkedNodes = [];
    private readonly HashSet<WorkflowOutput> checkedOutputs = [];
    internal IReadOnlySet<WorkflowNode> CheckedNodes => checkedNodes;
    internal IReadOnlySet<WorkflowOutput> CheckedOutputs => checkedOutputs;
    internal CheckFrame? CurrentCheckFrame { get; private set; }
    private bool HasCheckHighlights => CurrentCheckFrame is not null || checkedNodes.Count != 0 || checkedOutputs.Count != 0;

    internal CheckPath[] GetCheckPaths() => wires.GetCheckPaths();

    internal void ShowCheckFrame(CheckFrame? frame)
    {
        if (CurrentCheckFrame is null && frame is null) return;
        bool hadHighlights = HasCheckHighlights;
        CurrentCheckFrame = frame;
        if (hadHighlights != HasCheckHighlights) wires.InvalidateVisual();
        ports.InvalidateVisual();
    }

    internal void MarkCheckStageComplete(WorkflowNode[] nodes, CheckPath[] paths)
    {
        checkedNodes.UnionWith(nodes);
        foreach (var path in paths) checkedOutputs.Add(path.Output);
        if (paths.Length != 0) wires.InvalidateVisual();
        ports.InvalidateVisual();
    }

    internal void ClearCheckHighlights()
    {
        checkedNodes.Clear();
        checkedOutputs.Clear();
        CurrentCheckFrame = null;
        wires.InvalidateVisual();
        ports.InvalidateVisual();
    }

    private void RenderCheckFrame(DrawingContext context)
    {
        var accent = Brush(this, "AlderAccent");
        if (checkedNodes.Count != 0)
        {
            var outline = new Pen(accent, 1.8);
            foreach (var node in checkedNodes)
                context.DrawRectangle(null, outline, NodeBounds(node).Inflate(2), 12, 12);
        }
        if (CurrentCheckFrame is not { } frame) return;
        if (frame.FailedNode is { } failed)
        {
            DrawNodePulse(context, failed, Brush(this, "AlderDanger"), 0);
            return;
        }

        foreach (var node in frame.Nodes)
            DrawNodePulse(context, node, accent, frame.Progress);
        foreach (var path in frame.Paths)
            DrawLinkPulse(context, path, frame.Progress, accent);
    }

    private static void DrawNodePulse(DrawingContext context, WorkflowNode node, IBrush brush, double progress)
    {
        using (context.PushOpacity(1 - progress * .74))
        {
            var bounds = NodeBounds(node).Inflate(2);
            using (context.PushOpacity(.22))
                context.DrawRectangle(null, new Pen(brush, 4), bounds.Inflate(3 + 7 * progress), 14, 14);
            context.DrawRectangle(null, new Pen(brush, 2.5), bounds, 12, 12);
        }
    }

    private void DrawLinkPulse(DrawingContext context, CheckPath path, double progress, IBrush accent)
    {
        if (path.Route is not { } route) return;
        double headDistance = path.Length * progress;
        if (!route.IsVisible(headDistance, headDistance)) return;
        var head = route.At(headDistance);
        double prior = headDistance;
        // Widen the edge immediately behind the dot, then taper back to the original wire.
        for (int i = 1; i <= 5 && headDistance > (i - 1) * 4; i++)
        {
            var distance = Math.Max(0, headDistance - i * 4);
            if (!route.IsVisible(distance, prior)) break;
            var pen = new Pen(accent, 8 - i * 1.25, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
            route.DrawSection(context, pen, distance, prior);
            prior = distance;
        }
        using (context.PushOpacity(.23))
            context.DrawEllipse(accent, null, head, 9, 9);
        context.DrawEllipse(accent, new Pen(Brush(this, "AlderOnAccent"), 1.5), head, 5.5, 5.5);
    }
}
