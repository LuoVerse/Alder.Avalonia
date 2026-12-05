using System.Diagnostics;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SkiaSharp;

namespace Alder.Avalonia.AotSmoke;

internal static class WindowNotificationMotionRenderSmoke
{
    private static readonly Color MarkerColor = Color.Parse("#BD1C86");

    public static void Run()
    {
        var owner = new AlderWindow { Width = 760, Height = 500 };
        owner.Show();
        try
        {
            var top = new Border { Width = 16, Height = 12, HorizontalAlignment = HorizontalAlignment.Left, Background = new SolidColorBrush(MarkerColor) };
            var bottom = new Border { Width = 16, Height = 12, HorizontalAlignment = HorizontalAlignment.Left, Background = new SolidColorBrush(MarkerColor) };
            var topFirst = Add(NotificationPosition.TopLeft, "Top first", top);
            var bottomFirst = Add(NotificationPosition.BottomRight, "Bottom first", bottom);
            var initial = WaitForPositions(Target());
            Add(NotificationPosition.TopLeft, "Top second");
            Add(NotificationPosition.BottomRight, "Bottom second");
            var moving = ObserveMotion(initial, Target());

            // Insert the third message while the second is still entering.
            var topThird = Add(NotificationPosition.TopLeft, "Top third");
            var bottomThird = Add(NotificationPosition.BottomRight, "Bottom third");
            var end = Target();
            ObserveMotion(moving, end);
            var stacked = WaitForPositions(end);
            if (stacked.Top <= initial.Top + 30 || stacked.Bottom >= initial.Bottom - 30)
                throw new InvalidOperationException("Older notifications did not move away from their respective anchors.");

            topThird.Close();
            bottomThird.Close();
            var afterClose = Target();
            ObserveMotion(stacked, afterClose);
            WaitForPositions(afterClose);

            owner.WindowNotification.MaxCount = 2;
            var topIncoming = new Border { Width = 16, Height = 12 };
            var bottomIncoming = new Border { Width = 16, Height = 12 };
            Add(NotificationPosition.TopLeft, "Top newest", topIncoming);
            Add(NotificationPosition.BottomRight, "Bottom newest", bottomIncoming);
            Pump();
            if (!topIncoming.IsAttachedToVisualTree() || !bottomIncoming.IsAttachedToVisualTree() ||
                !top.IsAttachedToVisualTree() || !bottom.IsAttachedToVisualTree() ||
                topFirst.Completion.IsCompleted || bottomFirst.Completion.IsCompleted)
                throw new InvalidOperationException("A full window notification stack did not enter and exit concurrently.");
            var exitStarted = Stopwatch.StartNew();
            while ((!topFirst.Completion.IsCompleted || !bottomFirst.Completion.IsCompleted) && exitStarted.ElapsedMilliseconds < 1500)
            {
                using var tick = new CancellationTokenSource(16);
                Dispatcher.UIThread.MainLoop(tick.Token);
                Pump();
            }
            if (!topFirst.Completion.IsCompletedSuccessfully || topFirst.Completion.Result != ToastCloseReason.Evicted ||
                !bottomFirst.Completion.IsCompletedSuccessfully || bottomFirst.Completion.Result != ToastCloseReason.Evicted ||
                top.IsAttachedToVisualTree() || bottom.IsAttachedToVisualTree())
                throw new InvalidOperationException("The full stack did not close its oldest notification.");

            WindowNotificationHandle Add(NotificationPosition position, string title, Control? content = null) =>
                AlderWindowNotification.Show(title, NotificationType.Information, options: new WindowNotificationOptions
                {
                    Owner = owner, Position = position, Content = content
                });

            (int Top, int Bottom) Target()
            {
                Pump();
                return (Position(top).Y, Position(bottom).Y);
            }

            (int X, int Y) Position(Control control)
            {
                var point = control.TranslatePoint(new Point(8, 3), owner)!.Value;
                return ((int)Math.Round(point.X), (int)Math.Round(point.Y) - 3);
            }

            (int Top, int Bottom) ObserveMotion((int Top, int Bottom) from, (int Top, int Bottom) to)
            {
                var started = Stopwatch.StartNew();
                int? movingTop = null;
                int? movingBottom = null;
                while (started.ElapsedMilliseconds < 500)
                {
                    var sample = Sample();
                    if (Between(sample.Top, from.Top, to.Top)) movingTop = sample.Top;
                    if (Between(sample.Bottom, from.Bottom, to.Bottom)) movingBottom = sample.Bottom;
                    if (movingTop.HasValue && movingBottom.HasValue) return (movingTop.Value, movingBottom.Value);
                    Thread.Sleep(12);
                }
                throw new InvalidOperationException("The window notification stack skipped its intermediate positions.");
            }

            (int Top, int Bottom) WaitForPositions((int Top, int Bottom) expected)
            {
                var started = Stopwatch.StartNew();
                while (started.ElapsedMilliseconds < 1500)
                {
                    var measured = Sample();
                    if (Math.Abs(measured.Top - expected.Top) <= 2 && Math.Abs(measured.Bottom - expected.Bottom) <= 2)
                        return measured;
                    Thread.Sleep(12);
                }
                throw new InvalidOperationException("Window notification positions did not settle after the transition.");
            }

            (int Top, int Bottom) Sample()
            {
                Pump();
                using var frame = owner.CaptureRenderedFrame() ?? throw new InvalidOperationException("No rendered notification frame.");
                using var stream = new MemoryStream();
                frame.Save(stream, PngBitmapEncoderOptions.Default);
                stream.Position = 0;
                using var pixels = SKBitmap.Decode(stream);
                return (Find(pixels, Position(top).X), Find(pixels, Position(bottom).X));
            }

            void Pump()
            {
                Dispatcher.UIThread.RunJobs();
                owner.UpdateLayout();
                AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
                Dispatcher.UIThread.RunJobs();
            }
        }
        finally { owner.Close(); }
    }

    private static int Find(SKBitmap pixels, int x)
    {
        var color = new SKColor(MarkerColor.R, MarkerColor.G, MarkerColor.B);
        for (int y = 0; y < pixels.Height; y++)
            if (pixels.GetPixel(x, y) == color) return y;
        return -1;
    }

    private static bool Between(int value, int from, int to) =>
        value > Math.Min(from, to) + 2 && value < Math.Max(from, to) - 2;
}
