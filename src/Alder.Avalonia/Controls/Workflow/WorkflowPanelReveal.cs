using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

/// <summary>Clips the live pane during the ripple while leaving its settled shadow free to overflow.</summary>
internal sealed class WorkflowPanelReveal(Control panel)
{
    private static readonly SplineEasing Settle = new(.38, .04, .25, 1);
    private Action? cancel;

    internal bool IsRunning { get; private set; }

    internal void BeginAfterLayout(Control workspace, bool opening, Action ready)
    {
        IsRunning = true;
        panel.IsHitTestVisible = false;
        if (opening) panel.Opacity = 0;
        workspace.LayoutUpdated += OnLayoutUpdated;
        cancel = () => workspace.LayoutUpdated -= OnLayoutUpdated;
        workspace.InvalidateArrange();

        void OnLayoutUpdated(object? sender, EventArgs e)
        {
            workspace.LayoutUpdated -= OnLayoutUpdated;
            cancel = null;
            ready();
        }
    }

    internal void Play(TopLevel root, Visual coordinateSpace, Point origin, bool opening, Action<double>? moveCanvas, Action complete)
    {
        var center = coordinateSpace.TranslatePoint(origin, panel) ?? new Rect(panel.Bounds.Size).Center;
        double farX = Math.Max(Math.Abs(center.X), Math.Abs(panel.Bounds.Width - center.X));
        double farY = Math.Max(Math.Abs(center.Y), Math.Abs(panel.Bounds.Height - center.Y));
        double fullRadius = Math.Sqrt(farX * farX + farY * farY) + 16;
        cancel = Animate(root, panel, TimeSpan.FromMilliseconds(opening ? 540 : 480), Render, () =>
        {
            Reset();
            complete();
        });

        void Render(double progress)
        {
            double fraction = opening ? progress : 1 - progress;
            double radius = Math.Max(.5, fullRadius * fraction);
            // Replacing the clip lets the compositor invalidate its bounds even while opacity is constant.
            panel.Clip = new EllipseGeometry(new Rect(center.X - radius, center.Y - radius, radius * 2, radius * 2));
            // Soften the handoff between the panel and the round launcher at the end of the ripple.
            panel.Opacity = Math.Clamp(fraction * 5, 0, 1);
            moveCanvas?.Invoke(progress);
        }
    }

    internal static Action Animate(TopLevel root, Visual target, TimeSpan duration, Action<double> render, Action complete)
    {
        bool cancelled = false;
        TimeSpan? started = null;
        render(0);
        root.RequestAnimationFrame(OnFrame);
        return () => cancelled = true;

        void OnFrame(TimeSpan now)
        {
            if (cancelled) return;
            // Time the ripple from the first rendering tick so cold layout and setup cannot skip its entrance.
            started ??= now;
            double progress = (now - started.Value) / duration;
            if (progress < 1 && target.IsAttachedToVisualTree() && !AlderMotion.GetReduced(target))
            {
                render(Settle.Ease(progress));
                root.RequestAnimationFrame(OnFrame);
                return;
            }

            render(1);
            complete();
        }
    }

    internal void Reset()
    {
        if (!IsRunning) return;
        cancel?.Invoke();
        cancel = null;
        IsRunning = false;
        panel.Clip = null;
        panel.Opacity = 1;
        panel.IsHitTestVisible = true;
    }
}
