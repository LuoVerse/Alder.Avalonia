using System.Collections.ObjectModel;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class NotificationInteractions
{
    [AvaloniaFact]
    public void WindowNotificationsEvictTheOldestUpdateInPlaceAndCloseIndependently()
    {
        var window = Show(new StackPanel());
        try
        {
            var host = Assert.IsType<ToastHost>(ToastHost.Find(window, AlderWindowNotification.HostId));
            Assert.Equal(3, host.MaxVisible);
            var defaultToast = Toast.Show(new ToastOptions("Normal toast") { Duration = TimeSpan.Zero }, window);
            var options = new WindowNotificationOptions { Owner = window, Key = "build", Position = NotificationPosition.TopRight };
            var oldest = AlderWindowNotification.Show("Oldest", NotificationType.Information,
                options: options with { Key = null });
            var build = AlderWindowNotification.Show("Build failed", NotificationType.Error, "Could not render.", options);
            var second = AlderWindowNotification.Show("Second", NotificationType.Warning, options: options with { Key = null });
            var newest = AlderWindowNotification.Show("Newest", NotificationType.Information, options: options with { Key = null });
            Pump(window);
            Assert.Equal(3, host.GetVisualDescendants().OfType<ToastCard>().Count());
            Assert.Equal(ToastCloseReason.Evicted, oldest.Completion.Result);
            Assert.False(newest.Completion.IsCompleted);
            Assert.Contains(host.GetVisualDescendants().OfType<TextBlock>(), control => control.Text == "Newest");
            var card = Assert.Single(host.GetVisualDescendants().OfType<ToastCard>(),
                item => item.GetVisualDescendants().OfType<TextBlock>().Any(text => text.Text == "Build failed"));
            var position = card.TranslatePoint(default, host)!.Value;
            Assert.Equal(host.Bounds.Width - host.SafePadding.Right - card.Bounds.Width, position.X, 1);
            Assert.True(position.Y >= host.SafePadding.Top - 1);
            Assert.Equal(304, card.Bounds.Width, 1);
            var close = card.GetVisualDescendants().OfType<AlderButton>().Single(control => control.Name == "PART_WindowNotificationClose");
            Assert.Equal(new Size(24, 24), close.Bounds.Size);
            var closePosition = close.TranslatePoint(default, card)!.Value;
            Assert.Equal(6, closePosition.Y, 1);
            Assert.Equal(8, card.Bounds.Width - closePosition.X - close.Bounds.Width, 1);
            Assert.Equal(new Size(10, 10), Assert.Single(close.GetVisualDescendants().OfType<AlderPathIcon>(),
                icon => icon.Name == "PART_WindowNotificationCloseGlyph").Bounds.Size);
            var custom = new AlderButton { Content = "Open log" };
            var updated = AlderWindowNotification.Show("Build recovered", NotificationType.Success, "Hidden text", options with { Content = custom });
            Pump(window);
            Assert.Same(build, updated);
            Assert.Contains(custom, card.GetVisualDescendants());
            Assert.DoesNotContain(card.GetVisualDescendants().OfType<TextBlock>(),
                control => control.IsEffectivelyVisible && control.Text == "Hidden text");
            AlderWindowNotification.Close("build", window);
            Pump(window);
            Assert.Equal(ToastCloseReason.Dismissed, build.Completion.Result);

            AlderWindowNotification.CloseAll(window);
            Assert.All(new[] { second, newest }, item => Assert.Equal(ToastCloseReason.Dismissed, item.Completion.Result));
            Assert.False(defaultToast.Completion.IsCompleted);
            var final = AlderWindowNotification.Show("Owned", NotificationType.Information, options: options);
            window.Close();
            Assert.Equal(ToastCloseReason.HostRemoved, final.Completion.Result);
            Assert.Equal(ToastCloseReason.HostRemoved, defaultToast.Completion.Result);
        }
        finally { if (window.IsVisible) window.Close(); }
    }

    [AvaloniaFact]
    public void WindowNotificationLimitsApplyBeforeOpeningAndWhileVisiblePerWindowAndPosition()
    {
        var window = new AlderTestWindow { Width = 600, Height = 500 };
        var other = Show(new Panel());
        AlderMotion.SetReduced(window, true);
        window.WindowNotification.MaxCount = 5;
        window.Show();
        try
        {
            var host = Assert.IsType<ToastHost>(ToastHost.Find(window, AlderWindowNotification.HostId));
            var otherHost = Assert.IsType<ToastHost>(ToastHost.Find(other, AlderWindowNotification.HostId));
            Assert.Equal(5, host.MaxVisible);
            var notices = Enumerable.Range(1, 6).Select(index => AlderWindowNotification.Show($"Notice {index}",
                NotificationType.Information, options: new WindowNotificationOptions { Owner = window })).ToArray();
            var top = AlderWindowNotification.Show("Top notice", NotificationType.Information,
                options: new WindowNotificationOptions { Owner = window, Position = NotificationPosition.TopLeft });
            Assert.Equal(ToastCloseReason.Evicted, notices[0].Completion.Result);
            Assert.All(notices.Skip(1), notice => Assert.False(notice.Completion.IsCompleted));

            AlderWindowNotification.SetMaxCount(2, owner: window);
            Assert.Equal(2, window.WindowNotification.MaxCount);
            Assert.Equal(2, host.MaxVisible);
            Assert.All(notices.Take(4), notice => Assert.Equal(ToastCloseReason.Evicted, notice.Completion.Result));
            Assert.All(notices.Skip(4).Append(top), notice => Assert.False(notice.Completion.IsCompleted));
            Assert.Equal(3, otherHost.MaxVisible);
            Assert.Equal(3, Toast.Register(window).MaxVisible);
            Assert.Throws<ArgumentOutOfRangeException>(() => AlderWindowNotification.SetMaxCount(0, owner: window));
        }
        finally
        {
            window.Close();
            other.Close();
        }
    }

    [AvaloniaFact]
    public void NotificationCenterFiltersReadsAndRetainsTheOriginalItems()
    {
        var first = new AlderNotificationItem { Title = "Review ready", Group = "Today" };
        var second = new AlderNotificationItem { Title = "Build complete", Group = "Today", Type = NotificationType.Success };
        var read = new AlderNotificationItem { Title = "Already read", Group = "Yesterday", IsRead = true };
        var history = new ObservableCollection<AlderNotificationItem> { first, second, read };
        var center = new AlderNotificationCenter
        {
            ItemsSource = history, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(20)
        };
        var window = Show(center);
        try
        {
            Assert.Equal(2, center.UnreadCount);
            var badge = center.GetVisualDescendants().OfType<AlderBadge>().Single();
            Assert.True(badge.IsVisible);
            var trigger = center.GetVisualDescendants().OfType<AlderButton>().Single(button => button.Name == "PART_Trigger");
            Click(window, trigger);
            Assert.True(center.IsOpen);
            var feed = Assert.Single(window.GetVisualDescendants().OfType<NotificationFeed>());
            var filters = Assert.Single(feed.GetVisualDescendants().OfType<AlderSegment>());
            Click(window, Assert.IsType<AlderSegmentItem>(filters.Items[1]));
            Assert.DoesNotContain(feed.GetVisualDescendants().OfType<TextBlock>(),
                text => text.IsEffectivelyVisible && text.Text == "Already read");
            var firstRow = Assert.Single(feed.GetVisualDescendants().OfType<AlderButton>(),
                button => button.GetVisualDescendants().OfType<TextBlock>().Any(text => text.Text == "Review ready"));
            Click(window, firstRow);
            Assert.True(first.IsRead);
            Assert.Equal(1, center.UnreadCount);
            center.MarkAllRead();
            Pump(window);
            Assert.Equal(0, center.UnreadCount);
            Assert.False(badge.IsVisible);
            Assert.True(second.IsRead);
            Assert.Equal(3, history.Count);
            var empty = Assert.Single(feed.GetVisualDescendants().OfType<AlderEmptyState>());
            Assert.True(empty.IsVisible);
            window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            Pump(window);
            Assert.False(center.IsOpen);
            history.Add(new AlderNotificationItem { Title = "New item" });
            Assert.Equal(1, center.UnreadCount);
        }
        finally { window.Close(); }
    }

    private static AlderWindow Show(Control content)
    {
        var window = new AlderTestWindow { Width = 540, Height = 460, Content = content };
        AlderMotion.SetReduced(window, true);
        window.Show();
        Pump(window);
        return window;
    }

    private static void Click(Window window, Control target)
    {
        var point = target.TranslatePoint(new Rect(target.Bounds.Size).Center, window)!.Value;
        window.MouseMove(point);
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Pump(window);
    }

    private static void Pump(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }
}
