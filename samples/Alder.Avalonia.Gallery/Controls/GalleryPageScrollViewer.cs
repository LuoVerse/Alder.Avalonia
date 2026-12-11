using Alder.Avalonia.Controls;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Gallery.Controls;

internal sealed class GalleryPageScrollViewer : AlderScrollViewer
{
    private bool checkingEnd;

    public GalleryPageScrollViewer() => Classes.Add("galleryPageScroll");

    protected override Type StyleKeyOverride => typeof(AlderScrollViewer);

    protected override void OnScrollChanged(ScrollChangedEventArgs e)
    {
        base.OnScrollChanged(e);
        if (checkingEnd || e.ExtentDelta.Y <= 0) return;

        double previousEnd = Extent.Height - e.ExtentDelta.Y - Viewport.Height + e.ViewportDelta.Y;
        double offset = Offset.Y;
        if (offset <= 1 || previousEnd <= 1 || offset < previousEnd - 1 || offset >= ScrollBarMaximum.Y) return;

        // Keep an existing end position if laying out newly visible previews extends the page.
        checkingEnd = true;
        Dispatcher.UIThread.Post(() =>
        {
            checkingEnd = false;
            if (this.IsAttachedToVisualTree() && Offset.Y >= Math.Min(offset, ScrollBarMaximum.Y) - 1)
                ScrollToEnd();
        }, DispatcherPriority.Loaded);
    }
}
