using System.Diagnostics;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Controls.Presenters;
using Avalonia.Media;
using Avalonia.Rendering.Composition;
using Avalonia.Threading;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderTabs
{
    // Only these two presenter visuals change during a switch. Heavy pages keep their
    // rendered content and the UI thread is free to handle the next pointer event.
    private sealed class CompactContentMotion(ContentPresenter from, ContentPresenter to, CompositionVisual outgoing,
        CompositionVisual incoming, bool reduced, CancellationToken token) : ITabContentMotion
    {
        private static readonly CubicEaseOut Enter = new();
        private static readonly QuinticEaseOut Exit = new();
        private readonly TimeSpan enterTime = TimeSpan.FromMilliseconds(reduced ? 120 : 210);
        private readonly TimeSpan exitTime = TimeSpan.FromMilliseconds(reduced ? 80 : 120);
        private readonly double fromOpacity = from.Opacity;
        private readonly double fromY = (from.RenderTransform as TranslateTransform)?.Y ?? 0;
        private readonly TaskCompletionSource completion = new();
        private CancellationTokenRegistration cancellation;
        private IDisposable? timer;
        private long start;

        public bool IsRunning => !completion.Task.IsCompleted;
        public bool KeepOutgoingOnCancel { get; set; }
        public bool IncomingIsDominant => Progress(Enter, enterTime) >= fromOpacity * (1 - Progress(Exit, exitTime));

        public Task Start()
        {
            from.IsHitTestVisible = false;
            from.ZIndex = 0;
            to.ZIndex = 1;
            to.Opacity = 0;
            from.RenderTransform = null;
            cancellation = token.Register(Cancel);
            // Start in the layout commit that presents the new page, after Avalonia
            // has synchronized the presenters' own composition properties.
            incoming.Compositor.RequestCompositionUpdate(() =>
            {
                if (!IsRunning) return;
                start = Stopwatch.GetTimestamp();
                Animate(outgoing, fromOpacity, 0, fromY, -5, exitTime, Exit);
                Animate(incoming, 0, 1, 8, 0, enterTime, Enter);
                timer = DispatcherTimer.RunOnce(() => Complete(), enterTime, DispatcherPriority.Render);
            });
            return completion.Task;
        }

        private void Animate(CompositionVisual visual, double opacity, double endOpacity,
            double y, double endY, TimeSpan duration, Easing easing)
        {
            var fade = visual.Compositor.CreateScalarKeyFrameAnimation();
            fade.Duration = duration;
            fade.InsertKeyFrame(0, (float)opacity);
            fade.InsertKeyFrame(1, (float)endOpacity, easing);
            visual.StartAnimation(nameof(CompositionVisual.Opacity), fade);
            if (reduced) return;
            var slide = visual.Compositor.CreateVector3DKeyFrameAnimation();
            slide.Duration = duration;
            slide.InsertKeyFrame(0, new Vector3D(0, y, 0));
            slide.InsertKeyFrame(1, new Vector3D(0, endY, 0), easing);
            visual.StartAnimation(nameof(CompositionVisual.Translation), slide);
        }

        private double Progress(Easing easing, TimeSpan duration) => start == 0 ? 0 :
            easing.Ease(Math.Clamp(Stopwatch.GetElapsedTime(start) / duration, 0, 1));

        public void Complete(bool keepIncoming = false) => Finish(false, keepIncoming);
        private void Cancel() => Finish(true, false);

        private void Finish(bool canceled, bool keepIncoming)
        {
            if (!IsRunning) return;
            timer?.Dispose();
            cancellation.Dispose();
            double exit = canceled && KeepOutgoingOnCancel ? Progress(Exit, exitTime) : 0;
            double enter = keepIncoming ? Progress(Enter, enterTime) : 1;
            Restore(from, outgoing, canceled && KeepOutgoingOnCancel ? fromOpacity * (1 - exit) : 1,
                canceled && KeepOutgoingOnCancel && !reduced ? fromY + (-5 - fromY) * exit : 0);
            Restore(to, incoming, enter, reduced ? 0 : 8 * (1 - enter));
            if (canceled) completion.TrySetCanceled(token);
            else completion.TrySetResult();
        }

        private static void Restore(ContentPresenter presenter, CompositionVisual visual, double opacity, double y)
        {
            visual.StopAnimation(nameof(CompositionVisual.Opacity));
            visual.StopAnimation(nameof(CompositionVisual.Translation));
            visual.Translation = default;
            visual.Opacity = (float)opacity;
            presenter.Opacity = opacity;
            presenter.RenderTransform = y == 0 ? null : new TranslateTransform(0, y);
            presenter.IsHitTestVisible = true;
        }
    }
}
