using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class FloatingTocInteractions
{
    [AvaloniaTheory]
    [InlineData(6, true)]
    [InlineData(24, false)]
    public void WheelStaysInTheExpandedToc(int entryCount, bool lightDismissEnabled)
    {
        var toc = new AlderFloatingToc
        {
            ItemsSource = Enumerable.Range(1, entryCount).Select(index => new AlderTocEntry($"section-{index}", $"Section {index}")),
            Header = "Contents",
            TriggerMode = FloatingTocTriggerMode.Press,
            IsLightDismissEnabled = lightDismissEnabled,
            Margin = new Thickness(0, 0, 24, 0)
        };
        AlderMotion.SetReduced(toc, true);
        var page = new AlderScrollViewer
        {
            Content = new Grid { Height = 820, Background = Brushes.Transparent, Children = { toc } }
        };
        var window = new AlderTestWindow { Width = lightDismissEnabled ? 320 : 440, Height = 520, Content = page };
        window.Show();
        try
        {
            UpdateLayout();
            var pageOffset = new Vector(0, 150);
            page.Offset = pageOffset;
            toc.IsOpen = true;
            UpdateLayout();

            var list = window.GetVisualDescendants().OfType<AlderListBox>().Single();
            var listScroll = list.GetVisualDescendants().OfType<AlderScrollViewer>().Single();
            var heading = window.GetVisualDescendants().OfType<AlderTextBlock>().Single(text => text.Name == "ContentsHeading");
            var chrome = window.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "SurfaceChrome");
            Point listPoint = list.TranslatePoint(new Point(20, 16), window)!.Value;
            Point headingPoint = heading.TranslatePoint(new Rect(heading.Bounds.Size).Center, window)!.Value;
            Point paddingPoint = chrome.TranslatePoint(new Point(3, chrome.Bounds.Height / 2), window)!.Value;
            var up = new Vector(0, 1);
            var down = new Vector(0, -1);

            window.MouseWheel(listPoint, up);
            Assert.Equal(pageOffset, page.Offset);

            window.MouseWheel(listPoint, down);
            UpdateLayout();
            double end = listScroll.Extent.Height - listScroll.Viewport.Height;
            if (entryCount == 24)
                Assert.True(listScroll.Offset.Y > 0);
            else
                Assert.Equal(0, end);
            Assert.Equal(pageOffset, page.Offset);

            listScroll.Offset = new Vector(0, end);
            UpdateLayout();
            window.MouseWheel(listPoint, down);
            Assert.Equal(end, listScroll.Offset.Y);
            Assert.Equal(pageOffset, page.Offset);

            window.MouseWheel(headingPoint, down);
            Assert.Equal(pageOffset, page.Offset);
            window.MouseWheel(paddingPoint, down);
            Assert.Equal(pageOffset, page.Offset);

            if (lightDismissEnabled)
            {
                toc.IsOpen = false;
                UpdateLayout();
            }
            window.MouseWheel(new Point(20, 60), down);
            Assert.True(page.Offset.Y > pageOffset.Y);
        }
        finally { window.Close(); }

        void UpdateLayout()
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [AvaloniaFact]
    public void NavigationKeepsTheRequestedHeadingWhenScrollingClampsAtTheEnd()
    {
        string[] keys = ["first", "second", "third", "last"];
        var document = new StackPanel();
        var toc = new AlderFloatingToc();
        foreach (string key in keys)
        {
            var section = new Border { Height = 80, Child = new TextBlock { Text = key } };
            AlderFloatingToc.SetAnchorKey(section, key);
            document.Children.Add(section);
            toc.Items.Add(new(key, key));
        }

        var scroll = new AlderScrollViewer { Height = 210, Content = document };
        toc.ScrollHost = scroll;
        AlderMotion.SetReduced(toc, true);
        var window = new AlderTestWindow { Width = 420, Height = 250, Content = new Grid { Children = { scroll, toc } } };
        window.Show();
        try
        {
            UpdateLayout();
            Assert.True(toc.NavigateTo("third"));
            UpdateLayout();

            double end = scroll.Extent.Height - scroll.Viewport.Height;
            Assert.Equal(end, scroll.Offset.Y, .5);
            Assert.Equal("third", toc.ActiveKey);

            scroll.Offset = new Vector(0, 12);
            UpdateLayout();
            Assert.Equal("first", toc.ActiveKey);

            scroll.Offset = new Vector(0, end);
            UpdateLayout();
            Assert.Equal("last", toc.ActiveKey);
        }
        finally { window.Close(); }

        void UpdateLayout()
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
        }
    }
}
