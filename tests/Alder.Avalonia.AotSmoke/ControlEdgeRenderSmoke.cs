using System.Diagnostics;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SkiaSharp;

namespace Alder.Avalonia.AotSmoke;

internal static class ControlEdgeRenderSmoke
{
    public static void Run()
    {
        VerifyWorkflowWireGeometry();
        foreach (var theme in new[] { ThemeVariant.Light, ThemeVariant.Dark })
        {
            foreach (double scale in new[] { 1d, 1.25d, 2d })
            {
                VerifyRoundedWindow(theme, scale);
                VerifyWorkflowWorkspaceCorners(theme, scale);
                VerifyCompactReportChrome(theme, scale);
                VerifySalashWindowFrame(theme, scale);
                VerifyColorArea(theme, scale);
                VerifyColorSlider(theme, scale);
                VerifyEmojiGlyph(theme, scale);
                VerifyChartTooltipShadow(theme, scale);
                VerifyPromptStarterShadow(theme, scale);
                VerifyGhostToggleHover(theme, scale);
                VerifyPaginationCurrentPage(theme, scale);
                VerifyCompactTabSurfaces(theme, scale);
                VerifyCompactTabFocus(theme, scale);
                VerifyCompactTabSwitch(theme, scale);
                VerifyCompactTabCloseHover(theme, scale);
                VerifyAutoColumnText(theme, scale);
                VerifyPopoverBackdrop(theme, scale);
                VerifyHoverCardBackdrop(theme, scale);
                VerifyNavbarBackdrop(theme, scale);
                VerifySidebarRailIcons(theme, scale);
                VerifySidebarRowHover(theme, scale);
                VerifyImageToolbarBackdrop(theme, scale);
                VerifyExpandableToolbarBackdrop(theme, scale);
                VerifyActionBarBackdrop(theme, scale);
                VerifyMapZoomBackdrop(theme, scale);
                VerifyFloatingTocTrigger(theme, scale);
                VerifyFloatingTocBackdrop(theme, scale);
                VerifyFloatingTocScrollBar(theme, scale);
                VerifyPickerPopupScrollBars(theme, scale);
                VerifyFullBleedPopoverScrollBars(theme, scale);
                VerifyCardBackdrop(theme, scale);
                VerifyOverflowActionsBackdrop(theme, scale);
                VerifyDatePickerPopupBackdrop(theme, scale);
                VerifyTimePickerPopup(theme, scale);
                VerifyDateTimePickerFocus(theme, scale);
                VerifyContextMenuScrollBar(theme, scale);
                VerifyMenuHoverHandoff(theme, scale);
                VerifyMenuEntrance(theme, scale);
            }

            foreach (double scale in new[] { 1d, 2d })
            {
                VerifyWorkflowMiniMap(theme, scale);
                VerifyIndicators(theme, scale);
                VerifyChatSourcesChevron(theme, scale);
                VerifyInputLoadingIndicator(theme, scale);
                VerifyButtonFocus(theme, scale);
                VerifyStandardEdges(theme, scale);
                VerifyButtonStyles(theme, scale);
                VerifyPopoverFocusReturn(theme, scale);
                VerifySegmentFocus(theme, scale);
                VerifyFieldActionFocus(theme, scale);
                VerifyRequiredFieldFeedback(theme, scale);
                VerifyFileTreeArrow(theme, scale);
                VerifyDenseLineChart(theme, scale);
                VerifyChipGeometry(theme, scale);
                VerifyCells(theme, scale);
                VerifyCellSliderDrag(theme, scale);
                VerifyPickerChartAndMarkdownFocus(theme, scale);
                VerifyPickerHighlightModes(theme, scale);
                VerifyInlineSelectScrollBar(theme, scale);
                VerifyAutocompleteSelectionScrollbar(theme, scale);
                VerifyAgendaCorners(theme, scale);
                VerifyBloomMenuEdges(theme, scale);
                VerifyTagVariantsAndSizes(theme, scale);
                VerifyApprovalDismissIcon(theme, scale);
            }
        }
        VerifyRowHover();
        VerifyCollapsedReportBands(false, 1);
        VerifyCollapsedReportBands(true, 2);
        foreach (double scale in new[] { 1d, 1.25d, 2d })
        {
            VerifyOpenColorPickerEdge(scale);
            VerifyDataGridRowBoundary(TableVariant.Primary, scale);
            VerifyDataGridRowBoundary(TableVariant.Secondary, scale);
            VerifyDataGridActionMenu(TableColumnPin.End, scale);
            VerifyDataGridActionMenu(TableColumnPin.None, scale);
        }
    }

    private static void VerifySidebarRailIcons(ThemeVariant theme, double scale)
    {
        var square = Geometry.Parse("M0,0 H16 V16 H0 Z");
        var selected = new AlderSidebarItem { Header = "Dashboard overview", Icon = square };
        var grouped = new AlderSidebarItem { Header = "Workspace settings", Icon = square };
        var sidebar = new AlderSidebar
        {
            CompactRows = true, IsSearchEnabled = true, SelectedItem = selected,
            Content = new StackPanel
            {
                Children =
                {
                    new AlderSidebarMenu { Items = { selected } },
                    new AlderSidebarGroup { Header = "Workspace", Content = new AlderSidebarMenu { Items = { grouped } } }
                }
            }
        };
        var host = new AlderSidebarHost
        {
            Sidebar = sidebar, SidebarBreakpoint = 0, SidebarCollapse = AppLayoutSidebarCollapse.Icon, IsSidebarOpen = false
        };
        var window = Show(host, theme, scale);
        try
        {
            AlderMotion.SetReduced(window, false);
            using var frame = Capture(window);
            if (!sidebar.IsRail) throw new InvalidOperationException("Expected the Sidebar icon rail.");
            var rail = new Rect(sidebar.TranslatePoint(default, window)!.Value, sidebar.Bounds.Size);
            foreach (var item in new[] { selected, grouped })
            {
                var row = item.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "RowSurface");
                var icon = item.GetVisualDescendants().OfType<AlderIconPresenter>().Single(part => part.Name == "RowIcon");
                var ink = ((ISolidColorBrush)icon.Foreground!).Color;
                var expected = new SKColor(ink.R, ink.G, ink.B);
                var center = row.TranslatePoint(new Rect(row.Bounds.Size).Center, window)!.Value;
                int y = (int)(center.Y * scale);
                int first = frame.Width, last = -1;
                for (int x = (int)Math.Ceiling(rail.Left * scale); x < (int)(rail.Right * scale); x++)
                {
                    if (Difference(frame.GetPixel(x, y), expected) > 16) continue;
                    first = Math.Min(first, x);
                    last = x;
                }

                double inkCenter = (first + last + 1) / 2d;
                if (last - first + 1 < 14 * scale ||
                    Math.Abs(inkCenter - center.X * scale) > 1 ||
                    Math.Abs(inkCenter - rail.Center.X * scale) > 1)
                    throw new InvalidOperationException(
                        $"Sidebar rail icon '{item.Header}' at {inkCenter}px was not centered on its row at {center.X * scale}px ({theme.Key}, {scale}×).");
            }
        }
        finally { window.Close(); }
    }

    private static void VerifySidebarRowHover(ThemeVariant theme, double scale)
    {
        var selected = new AlderSidebarItem { Header = "Selected page" };
        var first = new AlderSidebarItem { Header = "First page" };
        var second = new AlderSidebarItem { Header = "Second page" };
        var sidebar = new AlderSidebar
        {
            Width = 220, HorizontalAlignment = HorizontalAlignment.Left, SelectedItem = selected,
            Content = new AlderSidebarMenu { Items = { selected, first, second } }
        };
        var window = Show(sidebar, theme, scale);
        try
        {
            using var initial = Capture(window);
            var selectedPoint = RowPoint(selected);
            var firstPoint = RowPoint(first);
            var secondPoint = RowPoint(second);
            var outside = new Point(300, firstPoint.Y);
            var selectedFill = Pixel(initial, selectedPoint, scale);
            var firstIdle = Pixel(initial, firstPoint, scale);
            var secondIdle = Pixel(initial, secondPoint, scale);
            window.MouseMove(firstPoint);
            using var firstHovered = Capture(window);
            var firstHover = Pixel(firstHovered, firstPoint, scale);
            window.MouseMove(secondPoint);
            using var secondHovered = Capture(window);
            var secondHover = Pixel(secondHovered, secondPoint, scale);
            if (Difference(firstIdle, firstHover) < 6 || Difference(secondIdle, secondHover) < 6)
                throw new InvalidOperationException($"Sidebar rows did not show hover feedback in {theme} at {scale}×.");
            window.MouseMove(outside);
            using var idle = Capture(window);
            AlderMotion.SetReduced(window, false);

            VerifyTransition(firstPoint, firstIdle, firstHover, secondIdle, secondIdle);
            VerifyTransition(secondPoint, firstHover, firstIdle, secondIdle, secondHover);
            VerifyTransition(outside, firstIdle, firstIdle, secondHover, secondIdle);

            Point RowPoint(AlderSidebarItem item)
            {
                var row = item.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "RowSurface");
                return row.TranslatePoint(new Point(row.Bounds.Width - 25, row.Bounds.Height / 2), window)!.Value;
            }

            void VerifyTransition(Point pointer, SKColor firstFrom, SKColor firstTo, SKColor secondFrom, SKColor secondTo)
            {
                window.MouseMove(pointer);
                var elapsed = Stopwatch.StartNew();
                do
                {
                    using var frame = Capture(window);
                    var firstFill = Pixel(frame, firstPoint, scale);
                    var secondFill = Pixel(frame, secondPoint, scale);
                    if (!IsColorBetween(firstFill, firstFrom, firstTo) || !IsColorBetween(secondFill, secondFrom, secondTo) ||
                        Difference(Pixel(frame, selectedPoint, scale), selectedFill) > 2)
                        throw new InvalidOperationException(
                            $"Sidebar row fill flashed in {theme} at {scale}× ({firstFrom} → {firstFill} → {firstTo}, {secondFrom} → {secondFill} → {secondTo}).");
                    using var nextFrame = new CancellationTokenSource(TimeSpan.FromMilliseconds(10));
                    Dispatcher.UIThread.MainLoop(nextFrame.Token);
                } while (elapsed.ElapsedMilliseconds < 160);

                using var settled = Capture(window);
                if (Difference(Pixel(settled, firstPoint, scale), firstTo) > 2 ||
                    Difference(Pixel(settled, secondPoint, scale), secondTo) > 2)
                    throw new InvalidOperationException($"Sidebar row fill did not settle in {theme} at {scale}×.");
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyCompactReportChrome(ThemeVariant theme, double scale)
    {
        var editor = new AlderReportDesign { EditorLanguage = "en" };
        var window = Show(editor, theme, scale);
        window.Width = 348;
        window.Height = 760;
        try
        {
            using var frame = Capture(window);
            var marginTool = Button("Page margins");
            var preview = Button("Preview");
            var data = Button("Sample data");
            var bounds = new Rect(editor.Bounds.Size);
            var previewBounds = InEditor(preview);
            var dataBounds = InEditor(data);
            if (previewBounds.Top <= InEditor(marginTool).Bottom ||
                !bounds.Contains(previewBounds) || !bounds.Contains(dataBounds) || !data.IsIconOnly)
                throw new InvalidOperationException($"Compact Report Designer tools overlap or overflow ({theme.Key}, {scale}×).");

            var center = data.TranslatePoint(new Rect(data.Bounds.Size).Center, window)!.Value;
            var dataColor = ((ISolidColorBrush)data.Foreground!).Color;
            var glyphColor = new SKColor(dataColor.R, dataColor.G, dataColor.B);
            int ink = 0;
            for (int y = -8; y <= 8; y++)
            for (int x = -8; x <= 8; x++)
                if (Difference(Pixel(frame, center + new Vector(x, y), scale), glyphColor) <= 16) ink++;
            if (ink < 5)
                throw new InvalidOperationException($"The compact Sample data icon did not paint ({theme.Key}, {scale}×).");
        }
        finally { window.Close(); }

        AlderButton Button(string name) => editor.GetVisualDescendants().OfType<AlderButton>()
            .Single(button => AutomationProperties.GetName(button) == name);

        Rect InEditor(Control control) =>
            new(control.TranslatePoint(default, editor)!.Value, control.Bounds.Size);
    }

    private static void VerifyCollapsedReportBands(bool preview, double scale)
    {
        var table = new ReportElement(Guid.NewGuid(), ReportElementKind.Table, ReportBand.Header,
            "Header table", .12, .10, .7, .17) { Columns = [new("Item", "name")] };
        var footer = new ReportElement(Guid.NewGuid(), ReportElementKind.Line, ReportBand.Footer,
            "Signature", .12, .93, .65, .04) { Bold = true };
        var document = new AlderReportDocument { Elements = [table, footer] };
        var canvas = new ReportCanvas { Preview = preview };
        var window = Show(canvas, ThemeVariant.Light, scale);
        try
        {
            SKBitmap Frame(AlderReportDocument value)
            {
                canvas.SetDocument(value, null);
                return Capture(window);
            }
            int ChangedPixels(SKBitmap content, SKBitmap blank, Rect region, (double Top, double Bottom)? skipRows = null)
            {
                var pixels = 0;
                for (int y = (int)(region.Y * scale); y < (int)(region.Bottom * scale); y++)
                {
                    if (skipRows is { } rows && y >= rows.Top && y <= rows.Bottom) continue;
                    for (int x = (int)(region.X * scale); x < (int)(region.Right * scale); x++)
                        if (Difference(content.GetPixel(x, y), blank.GetPixel(x, y)) > 8) pixels++;
                }
                return pixels;
            }
            using var opened = Frame(document);
            var inkBounds = canvas.OnScreen(table).Union(canvas.OnScreen(footer)).Inflate(4);
            var offset = canvas.TranslatePoint(default, window)!.Value;
            var area = new Rect(offset.X + inkBounds.X, offset.Y, inkBounds.Width, canvas.Bounds.Height);
            using var empty = Frame(document with { Elements = [] });
            if (ChangedPixels(opened, empty, area) < 20)
                throw new InvalidOperationException("Expanded report content must be visible.");

            var collapsed = document.WithEdge(ReportBandEdge.HeaderBottom, document.EdgeMm(ReportBandEdge.HeaderTop))
                .WithEdge(ReportBandEdge.FooterTop, document.EdgeMm(ReportBandEdge.FooterBottom));
            canvas.Selected = table.Id;
            using var hidden = Frame(collapsed);
            using var hiddenEmpty = Frame(collapsed with { Elements = [] });
            if (ChangedPixels(hidden, hiddenEmpty, area) != 0)
                throw new InvalidOperationException("Collapsed report bands still paint content or selection handles.");

            canvas.Selected = null;
            var narrow = collapsed.WithEdge(ReportBandEdge.HeaderBottom, collapsed.EdgeMm(ReportBandEdge.HeaderTop) + 1);
            using var clipped = Frame(narrow);
            using var clippedEmpty = Frame(narrow with { Elements = [] });
            var top = (offset.Y + canvas.BandHandle(ReportBandEdge.HeaderTop).Y) * scale;
            var bottom = (offset.Y + canvas.BandHandle(ReportBandEdge.HeaderBottom).Y) * scale;
            if (ChangedPixels(clipped, clippedEmpty, area, (Math.Floor(top) - 1, Math.Ceiling(bottom) + 1)) != 0)
                throw new InvalidOperationException("A narrow header paints outside its ruler boundaries.");
        }
        finally { window.Close(); }
    }

    private static void VerifyCompactTabSurfaces(ThemeVariant theme, double scale)
    {
        var card = new AlderCard { Title = "Stock", Height = 70, BoxShadow = default };
        var tabs = new AlderTabs
        {
            Variant = AlderTabsVariant.Compact, SelectedIndex = 0, Margin = new Thickness(12),
            Items = { new AlderTabItem { Header = "Overview", Content = card }, new AlderTabItem { Header = "History" } }
        };
        var window = Show(tabs, theme, scale);
        try
        {
            var dark = theme == ThemeVariant.Dark;
            var cardSurface = SKColor.Parse(dark ? "#1D1D20" : "#FBFBFB");
            VerifyColors(SKColor.Parse(dark ? "#202024" : "#E9E9EC"), SKColor.Parse(dark ? "#0C0C0F" : "#F1F1F3"));

            tabs.Background = Brushes.SlateGray;
            tabs.IndicatorBrush = Brushes.LightSlateGray;
            VerifyColors(SKColors.SlateGray, SKColors.LightSlateGray);

            void VerifyColors(SKColor header, SKColor content)
            {
                using var frame = Capture(window);
                var strip = tabs.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "StripFrame");
                var indicator = tabs.GetVisualDescendants().OfType<AlderCompactTabIndicator>().Single();
                var stripSample = strip.TranslatePoint(new Point(strip.Bounds.Width - 12, strip.Bounds.Height / 2), window)!.Value;
                var selectedSample = indicator.TranslatePoint(new Point(indicator.Bounds.Width / 2, 4), window)!.Value;
                var cardTop = card.TranslatePoint(new Point(card.Bounds.Width / 2, 0), window)!.Value;
                var pageSample = cardTop + new Vector(0, -3);
                var cardSample = cardTop + new Vector(0, 3);
                if (Pixel(frame, stripSample, scale) != header ||
                    Pixel(frame, selectedSample, scale) != content ||
                    Pixel(frame, pageSample, scale) != content ||
                    Pixel(frame, cardSample, scale) != cardSurface)
                    throw new InvalidOperationException($"Compact Tabs lost the selected tab and card surface separation ({theme.Key}, {scale}×).");
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyCompactTabFocus(ThemeVariant theme, double scale)
    {
        var selected = new AlderTabItem { Header = "Overview" };
        var header = new AlderTabItem { Header = "Inventory", Content = "Stock" };
        var tabs = new AlderTabs { Variant = AlderTabsVariant.Compact, SelectedIndex = 0, Margin = new Thickness(20),
            Items = { selected, header } };
        var window = Show(tabs, theme, scale);
        try
        {
            window.UpdateLayout();
            if (selected.Focus(NavigationMethod.Tab) || selected.IsFocused)
                throw new InvalidOperationException("The selected compact tab accepted keyboard focus.");
            var origin = header.TranslatePoint(default, window)!.Value;
            var center = origin + new Point(header.Bounds.Width / 2, header.Bounds.Height / 2);
            window.MouseMove(center);
            using var hovered = Capture(window);
            window.MouseMove(new Point(5, 120));
            if (!header.Focus(NavigationMethod.Tab)) throw new InvalidOperationException("Cannot focus compact tab");
            using var focused = Capture(window);
            var hoverFill = theme == ThemeVariant.Dark ? SKColor.Parse("#2E2E31") : SKColor.Parse("#E1E1E2");
            var inside = new Point(origin.X + 10, origin.Y + 6);
            if (Difference(hovered.GetPixel((int)(inside.X * scale), (int)(inside.Y * scale)), hoverFill) > 2)
                throw new InvalidOperationException($"Compact tab hover fill is missing ({theme.Key}, {scale}×).");
            for (int y = (int)(origin.Y * scale); y < (origin.Y + header.Bounds.Height) * scale; y++)
            for (int x = (int)(origin.X * scale); x < (origin.X + header.Bounds.Width) * scale; x++)
                if (Difference(hovered.GetPixel(x, y), focused.GetPixel(x, y)) > 2)
                    throw new InvalidOperationException($"Compact tab focus differs from hover at ({x},{y}), {theme.Key}, {scale}×.");
        }
        finally { window.Close(); }
    }

    private static void VerifyCompactTabSwitch(ThemeVariant theme, double scale)
    {
        var tabs = new AlderTabs
        {
            Variant = AlderTabsVariant.Compact, Margin = new Thickness(12),
            ReorderTabCommand = new SmokeModel().Activate
        };
        var items = Enumerable.Range(1, 30).Select(i => new AlderTabItem
        {
            Header = $"Document {i:00}", Content = new AlderTextBlock { Text = $"Page {i:00}" }
        }).ToArray();
        foreach (var item in items) tabs.Items.Add(item);
        tabs.SelectedIndex = 0;
        var window = Show(tabs, theme, scale);
        try
        {
            var viewport = tabs.GetVisualDescendants().OfType<ScrollContentPresenter>()
                .Single(p => p.TemplatedParent is AlderScrollViewer { Name: "PART_TabScroller" });
            var viewer = (ScrollViewer)viewport.TemplatedParent!;
            var selectedColor = SKColor.Parse(theme == ThemeVariant.Dark ? "#0C0C0F" : "#F1F1F3");

            ClickVisibleTab(items[1], previousIsOffscreen: false);
            foreach (int index in new[] { 19, 8 })
            {
                var target = items[index];
                var center = target.TranslatePoint(new Rect(target.Bounds.Size).Center, viewport)!.Value;
                viewer.Offset += new Vector(center.X - viewport.Bounds.Width / 2, 0);
                ClickVisibleTab(target, previousIsOffscreen: true);
            }

            void ClickVisibleTab(AlderTabItem target, bool previousIsOffscreen)
            {
                using var before = Capture(window);
                var old = (TabItem)tabs.SelectedItem!;
                var oldBounds = new Rect(old.TranslatePoint(default, viewport)!.Value, old.Bounds.Size);
                if (new Rect(viewport.Bounds.Size).Intersects(oldBounds) == previousIsOffscreen)
                    throw new InvalidOperationException($"Compact Tabs did not start with the expected header in view ({theme.Key}, {scale}×).");
                var offset = viewer.Offset;
                var hit = target.TranslatePoint(new Rect(target.Bounds.Size).Center, window)!.Value;
                var sample = target.TranslatePoint(new Point(target.Bounds.Width / 2, 4), window)!.Value;
                if (Difference(Pixel(before, sample, scale), selectedColor) <= 2)
                    throw new InvalidOperationException("Compact Tabs sampled an already-selected header.");
                AlderMotion.SetReduced(window, false);
                window.MouseMove(hit);
                window.MouseDown(hit, MouseButton.Left);
                window.MouseUp(hit, MouseButton.Left);
                using var firstFrame = Capture(window);
                if (!ReferenceEquals(tabs.SelectedItem, target) || Math.Abs(viewer.Offset.X - offset.X) > .5)
                    throw new InvalidOperationException($"Compact Tabs scrolled while selecting a visible header ({theme.Key}, {scale}×).");
                var actualColor = Pixel(firstFrame, sample, scale);
                if (previousIsOffscreen && Difference(actualColor, selectedColor) > 2)
                    throw new InvalidOperationException($"Compact Tabs drew {actualColor} at {sample} on the clicked header on the first frame, expected {selectedColor} ({theme.Key}, {scale}×).");
                AlderMotion.SetReduced(window, true);
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyCompactTabCloseHover(ThemeVariant theme, double scale)
    {
        var tab = new AlderTabItem { Header = "Inventory" };
        var tabs = new AlderTabs { Variant = AlderTabsVariant.Compact, SelectedIndex = 0, Margin = new Thickness(12),
            CloseTabCommand = new SmokeModel().Activate, Items = { tab, new AlderTabItem { Header = "Overview" } } };
        var window = Show(tabs, theme, scale);
        try
        {
            var close = tab.GetVisualDescendants().OfType<AlderButton>().Single(b => b.Name == "PART_TabClose");
            var origin = close.TranslatePoint(default, window)!.Value;
            var center = origin + new Point(12, 12);
            var sample = origin + new Point(12, 5);
            var label = tab.TranslatePoint(new Point(10, 7), window)!.Value;
            window.MouseMove(new Point(1, 1));
            using var idle = Capture(window);
            window.MouseMove(label);
            using var overLabel = Capture(window);
            var surface = Pixel(idle, sample, scale);
            if (Difference(Pixel(idle, label, scale), Pixel(overLabel, label, scale)) > 1)
                throw new InvalidOperationException($"Selected compact tab gained a hover fill ({theme.Key}, {scale}×).");

            window.MouseMove(center);
            using var overClose = Capture(window);
            var tint = Pixel(overClose, sample, scale);
            if (Difference(surface, tint) < 12 || Difference(Pixel(idle, label, scale), Pixel(overClose, label, scale)) > 1)
                throw new InvalidOperationException($"Close hover must highlight only the button ({theme.Key}, {scale}×).");
            foreach (var corner in new[] { new Point(1, 1), new Point(22, 1), new Point(1, 22), new Point(22, 22) })
            {
                window.MouseMove(origin + corner);
                using var frame = Capture(window);
                if (!close.IsPointerOver || Difference(Pixel(frame, sample, scale), tint) > 1)
                    throw new InvalidOperationException($"Close hover dropped at {corner} ({theme.Key}, {scale}×).");
            }

            AlderMotion.SetReduced(window, false);
            foreach (var target in new[] { label, center, label, center, label })
            {
                window.MouseMove(target);
                for (int i = 0; i < 3; i++)
                {
                    PumpFrames(12);
                    using var frame = Capture(window);
                    var pixel = Pixel(frame, sample, scale);
                    if (Difference(surface, pixel) + Difference(pixel, tint) > Difference(surface, tint) + 4)
                        throw new InvalidOperationException($"Close hover flashed to {pixel} ({theme.Key}, {scale}×).");
                }
            }
            PumpFrames(160);
            using var released = Capture(window);
            if (Difference(Pixel(released, sample, scale), surface) > 1)
                throw new InvalidOperationException($"Close hover did not clear on exit ({theme.Key}, {scale}×).");
        }
        finally { window.Close(); }
    }

    private static void VerifyBloomMenuEdges(ThemeVariant theme, double scale)
    {
        var menu = new AlderBloomMenu { Foreground = new SolidColorBrush(Color.Parse("#129B38")) };
        var itemInk = new SolidColorBrush(Color.Parse("#D52B69"));
        var glyph = Geometry.Parse("M0 0 H16 V16 H0 Z");
        foreach (var label in new[] { "Doc", "Board", "Table", "Folder", "Reminder", "Link" })
            menu.Items.Add(new AlderBloomMenuItem { Content = label, Icon = glyph, Foreground = itemInk });

        var preview = new Border { Child = menu, Height = 300, CornerRadius = new CornerRadius(14), ClipToBounds = true };
        var window = Show(new AlderScrollViewer { Content = preview }, theme, scale);
        window.Width = 280;
        // Keep the shadow measurable against the same background in both themes.
        window.Background = Brushes.Gray;
        try
        {
            using var before = Capture(window);
            AlderMotion.SetReduced(window, false);
            menu.IsOpen = true;
            var surface = window.GetVisualDescendants().OfType<AlderBloomMenuSurface>().Single();
            VerifyBloomMenuHandoff(window, menu, scale);
            surface.FinishMotion();
            using var after = Capture(window);
            var chrome = surface.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "PART_Chrome");
            var bounds = new Rect(chrome.TranslatePoint(default, window)!.Value, chrome.Bounds.Size);
            var offset = new Vector(0, -28);
            var edge = Pixel(after, new Point(bounds.Left + .25, bounds.Center.Y) + offset, scale);
            var fill = Pixel(after, new Point(bounds.Left + 4, bounds.Center.Y) + offset, scale);

            if (Difference(edge, fill) < 6)
                throw new InvalidOperationException($"Bloom Menu lost its panel edge in {theme} at {scale}×.");
            VerifyBackdropShadow("Bloom Menu", before, after, bounds, theme, scale);

            var close = surface.GetVisualDescendants().OfType<AlderButton>().Single(part => part.Name == "PART_Close");
            var glyphView = (AlderPathIcon)close.Content!;
            var origin = close.TranslatePoint(default, window)!.Value;
            var sample = origin + new Vector(3, 10);
            var header = origin + new Vector(-4, 10);
            var center = origin + new Vector(10, 10);
            if (close.Bounds.Size != new Size(20, 20) || glyphView.Bounds.Size != new Size(12, 12) ||
                Pixel(after, sample, scale) != Pixel(after, header, scale))
                throw new InvalidOperationException($"Bloom Menu needs a compact, transparent close button in {theme} at {scale}×.");

            AlderMotion.SetReduced(window, true);
            window.MouseMove(center);
            using var hovered = Capture(window);
            window.MouseMove(header);
            close.Focus(NavigationMethod.Tab);
            using var focused = Capture(window);
            if (!close.IsFocused || Pixel(hovered, sample, scale) == Pixel(after, sample, scale) ||
                Pixel(focused, sample, scale) != Pixel(hovered, sample, scale))
                throw new InvalidOperationException($"Bloom Menu lost its hover or keyboard focus fill in {theme} at {scale}×.");

            AlderMotion.SetReduced(window, false);
            window.MouseDown(center, MouseButton.Left);
            window.MouseUp(center, MouseButton.Left);
            var trigger = menu.GetVisualDescendants().OfType<Button>().Single(part => part.Name == "PART_Trigger");
            if (menu.IsOpen || !trigger.IsFocused)
                throw new InvalidOperationException("Bloom Menu's close button must dismiss the menu and return focus.");
            VerifyBloomMenuHandoff(window, menu, scale);
            surface.FinishMotion();
        }
        finally { window.Close(); }
    }

    private static void VerifyTagVariantsAndSizes(ThemeVariant theme, double scale)
    {
        var color = Color.Parse("#356C62");
        var sizes = new[] { (AlderSize.Small, 20, 11, 10, 6), (AlderSize.Medium, 24, 12, 12, 8), (AlderSize.Large, 32, 14, 16, 10) };
        var sizesRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        var tags = sizes.Select(s => new AlderTag
        {
            Size = s.Item1, Color = color, Variant = TagVariant.Solid, IsRemovable = true, Content = "Tag",
            Icon = Geometry.Parse("M0 0 H16 V16 H0 Z"),
        }).ToArray();
        foreach (var tag in tags) sizesRow.Children.Add(tag);
        var semantic = new AlderTag { Content = "Approved", Color = TagColorPreset.Success, Variant = TagVariant.Filled };
        var outlined = new AlderTag { Content = "Outlined", Color = color, Variant = TagVariant.Outlined };
        var panel = new StackPanel { Margin = new Thickness(16), Spacing = 8, Children = { sizesRow, semantic, outlined } };
        var window = Show(new Border { Child = panel, Background = theme == ThemeVariant.Light ? Brushes.White :
            new SolidColorBrush(Color.Parse("#18181B")) }, theme, scale);
        window.Width = 300;
        try
        {
            using var frame = Capture(window);
            for (int i = 0; i < tags.Length; i++)
            {
                var tag = tags[i];
                var (_, height, fontSize, iconSize, removeSize) = sizes[i];
                var icon = tag.GetVisualDescendants().OfType<AlderIconPresenter>().Single();
                var remove = tag.GetVisualDescendants().OfType<Button>().Single(x => x.Name == "PART_RemoveButton");
                var removeIcon = remove.GetVisualDescendants().OfType<AlderPathIcon>().Single();
                var label = tag.GetVisualDescendants().OfType<TextBlock>().Single();
                if (tag.Bounds.Height != height || label.FontSize != fontSize || icon.Bounds.Size != new Size(iconSize, iconSize) ||
                    remove.Bounds.Width != Math.Min(height, 28) ||
                    removeIcon.Bounds.Size != new Size(removeSize, removeSize) || Sample(tag, 3) != SKColor.Parse("#356C62") ||
                    Sample(tag, .25) == Sample(tag, 3))
                    throw new InvalidOperationException($"The {tag.Size} tag lost its scale, solid fill or border ({theme.Key}, {scale}×).");
            }

            var surface = SKColor.Parse(theme == ThemeVariant.Light ? "#FFFFFF" : "#18181B");
            var success = SKColor.Parse(theme == ThemeVariant.Light ? "#EDF3EF" : "#222D28");
            if (Sample(semantic, 3) != success || Sample(outlined, 3) != surface || Sample(outlined, .25) == surface)
                throw new InvalidOperationException($"Tag variants lost the semantic tint or transparent outline ({theme.Key}, {scale}×).");

            var first = tags[0];
            var removeButton = first.GetVisualDescendants().OfType<Button>().Single(x => x.Name == "PART_RemoveButton");
            var target = removeButton.TranslatePoint(new Point(4, removeButton.Bounds.Height / 2), window)!.Value;
            var requests = 0;
            first.RemoveRequested += (_, _) => requests++;
            window.MouseMove(target);
            window.MouseDown(target, MouseButton.Left);
            window.MouseUp(target, MouseButton.Left);
            Dispatcher.UIThread.RunJobs();
            if (requests != 1) throw new InvalidOperationException("The small tag's remove glyph must be clickable.");

            SKColor Sample(AlderTag tag, double y) =>
                Pixel(frame, tag.TranslatePoint(new Point(tag.Bounds.Width / 2, y), window)!.Value, scale);
        }
        finally { window.Close(); }
    }

    private static void VerifyChartTooltipShadow(ThemeVariant theme, double scale)
    {
        var tooltip = new AlderChartTooltip
        {
            Label = "Week 1",
            ItemsSource = [new("Revenue", 42)],
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        VerifyExteriorShadow(tooltip, "Chart Tooltip", theme, scale);
    }

    private static void VerifyPromptStarterShadow(ThemeVariant theme, double scale)
    {
        var prompt = new AlderPromptInput
        {
            Width = 200,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Classes = { "starter-composer" }
        };
        VerifyExteriorShadow(prompt, "Prompt Input", theme, scale);
    }

    private static void VerifyExteriorShadow(Control control, string name, ThemeVariant theme, double scale)
    {
        var preview = new Border { Child = control, Padding = new Thickness(24), CornerRadius = new CornerRadius(14), ClipToBounds = true };
        var window = Show(preview, theme, scale);
        window.Width = 280;
        try
        {
            using var frame = Capture(window);
            var bounds = new Rect(control.TranslatePoint(default, window)!.Value, control.Bounds.Size);
            SKColor Read(double offset) => Pixel(frame, new Point(bounds.Center.X, bounds.Bottom + offset), scale);
            var backdrop = Read(24);
            int near = Difference(Read(2), backdrop);
            int tail = Difference(Read(7), backdrop);
            if (near < 5 || near <= tail)
                throw new InvalidOperationException($"{name} needs a visible shadow outside its bounds in {theme} at {scale}× (near {near}, tail {tail}).");
        }
        finally { window.Close(); }
    }

    private static void VerifyGhostToggleHover(ThemeVariant theme, double scale)
    {
        var button = new AlderToggleButton
        {
            Content = "Ghost", Variant = ToggleButtonVariant.Ghost, Width = 116,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
        };
        var window = Show(new Grid { Children = { button } }, theme, scale);
        try
        {
            using var initial = Capture(window);
            var inside = button.TranslatePoint(new Rect(button.Bounds.Size).Center, window)!.Value;
            var sample = button.TranslatePoint(new Point(13, button.Bounds.Height / 2), window)!.Value;
            var outside = new Point(12, 80);
            var rest = Pixel(initial, sample, scale);
            window.MouseMove(inside);
            var hover = ReadPixel();
            if (Difference(rest, hover) < 6)
                throw new InvalidOperationException($"Ghost ToggleButton did not show a hover fill in {theme} at {scale}×.");
            window.MouseMove(outside);
            ReadPixel();

            AlderMotion.SetReduced(window, false);
            VerifyTransition(inside, rest, hover, "enter");
            VerifyTransition(outside, hover, rest, "leave");

            SKColor ReadPixel()
            {
                using var frame = Capture(window);
                return Pixel(frame, sample, scale);
            }

            void VerifyTransition(Point pointer, SKColor from, SKColor to, string direction)
            {
                window.MouseMove(pointer);
                var elapsed = Stopwatch.StartNew();
                SKColor pixel;
                do
                {
                    pixel = ReadPixel();
                    if (!IsColorBetween(pixel, from, to))
                        throw new InvalidOperationException(
                            $"Ghost ToggleButton flashed on pointer {direction} in {theme} at {scale}× ({from} → {pixel} → {to}).");
                    using var nextFrame = new CancellationTokenSource(TimeSpan.FromMilliseconds(10));
                    Dispatcher.UIThread.MainLoop(nextFrame.Token);
                } while (elapsed.ElapsedMilliseconds < 145);

                if (Difference(ReadPixel(), to) > 2)
                    throw new InvalidOperationException($"Ghost ToggleButton did not settle after pointer {direction} in {theme} at {scale}×.");
            }
        }
        finally { window.Close(); }
    }

    private static bool IsColorBetween(SKColor value, SKColor start, SKColor end) =>
        Between(value.Red, start.Red, end.Red) && Between(value.Green, start.Green, end.Green) &&
        Between(value.Blue, start.Blue, end.Blue);

    private static bool Between(byte value, byte start, byte end) =>
        value >= Math.Min(start, end) - 2 && value <= Math.Max(start, end) + 2;

    private static void VerifyBloomMenuHandoff(Window window, AlderBloomMenu menu, double scale)
    {
        var origin = menu.TranslatePoint(default, window)!.Value;
        var anchorBounds = new Rect(origin, menu.Bounds.Size);
        var animationBounds = anchorBounds.Inflate(new Thickness(32, 100));
        var time = Stopwatch.StartNew();
        do
        {
            using var frame = Capture(window);
            bool hasCaption = false, hasItem = false;
            for (int y = (int)(animationBounds.Top * scale); y < (int)(animationBounds.Bottom * scale); y++)
            for (int x = (int)(animationBounds.Left * scale); x < (int)(animationBounds.Right * scale); x++)
            {
                var pixel = frame.GetPixel(x, y);
                if (pixel.Green > pixel.Red + 18 && pixel.Green > pixel.Blue + 15)
                {
                    hasCaption = true;
                    if (y / scale < anchorBounds.Center.Y - 9 || y / scale > anchorBounds.Center.Y + 9)
                        throw new InvalidOperationException($"Bloom Menu caption jumped vertically at {scale}×.");
                }
                hasItem |= pixel.Red > pixel.Green + 16 && pixel.Red > pixel.Blue + 11;
            }

            if (!hasCaption && !hasItem)
                throw new InvalidOperationException($"Bloom Menu showed an empty transition frame at {time.ElapsedMilliseconds} ms ({scale}×).");

            Thread.Sleep(13);
        } while (time.ElapsedMilliseconds < 310);
    }

    private static void VerifyOpenColorPickerEdge(double scale)
    {
        var picker = new AlderColorPicker
        {
            Value = AlderColorValue.Parse("#3B82F6"), ShowAlpha = false, ShowField = false
        };
        var window = Show(new Border { Padding = new Thickness(19, 12, 0, 0), Child = picker }, ThemeVariant.Dark, scale);
        try
        {
            using var initial = Capture(window);
            picker.Open();
            using var frame = Capture(window);
            var area = window.GetVisualDescendants().OfType<AlderColorArea>().Single();
            var hue = window.GetVisualDescendants().OfType<AlderColorSlider>().Single(x => x.Name == "Hue");
            var surface = area.GetVisualAncestors().OfType<Border>().First(x => x.Name == "ColorPickerSurface");
            var surfaceColor = ((ISolidColorBrush)surface.Background!).Color;
            var plane = area.TranslatePoint(default, window)!.Value;
            var rail = hue.TranslatePoint(default, window)!.Value;
            int left = (int)(rail.X * scale);
            int right = (int)((rail.X + hue.Bounds.Width) * scale) - 1;
            int top = (int)(rail.Y * scale);
            int bottom = (int)((rail.Y + hue.Bounds.Height) * scale) - 1;

            for (int y = top; y <= bottom; y++)
            for (int x = 0; x < (int)(6 * scale); x++)
            {
                VerifyCap(frame.GetPixel(left + x, y));
                VerifyCap(frame.GetPixel(right - x, y));
            }

            int planeBottom = (int)((plane.Y + area.Bounds.Height) * scale) - 1;
            for (int dy = 0; dy < (int)(6 * scale); dy++)
            for (int dx = 0; dx < (int)(16 * scale); dx++)
            {
                var pixel = frame.GetPixel((int)(plane.X * scale) + dx, planeBottom - dy);
                if (Math.Max(pixel.Red, Math.Max(pixel.Green, pixel.Blue)) > surfaceColor.B + 4)
                    throw new InvalidOperationException($"Color Picker plane showed a bright lower edge ({scale}×): {pixel} at ({dx},{dy}).");
            }

            var sample = plane + new Vector(area.Bounds.Width * .85, area.Bounds.Height * .2);
            var blue = Pixel(frame, sample, scale);
            hue.Value = 120;
            using var updated = Capture(window);
            var green = Pixel(updated, sample, scale);
            if (blue.Blue <= blue.Green || green.Green <= green.Blue || Difference(blue, green) < 48)
                throw new InvalidOperationException($"Color Picker did not repaint the plane after changing hue ({scale}×): {blue} to {green}.");

            void VerifyCap(SKColor pixel)
            {
                if (pixel.Green > surfaceColor.G + 4 || pixel.Blue > surfaceColor.B + 4)
                    throw new InvalidOperationException($"Color Picker hue cap leaked a light edge ({scale}×): {pixel}.");
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyPaginationCurrentPage(ThemeVariant theme, double scale)
    {
        var pager = new AlderPagination { PageCount = 3, CurrentPage = 2, ShowNavigationLabels = false };
        var window = Show(new Border { Padding = new Thickness(16), Child = pager }, theme, scale);
        try
        {
            using var initial = Capture(window);
            var buttons = pager.GetVisualDescendants().OfType<AlderButton>().Where(button => button.Tag is int).ToArray();
            var first = buttons.Single(button => Equals(button.Tag, 1));
            var current = buttons.Single(button => Equals(button.Tag, 2));
            Point Sample(AlderButton button) => button.TranslatePoint(new Point(7, button.Bounds.Height / 2), window)!.Value;
            window.MouseMove(first.TranslatePoint(new Rect(first.Bounds.Size).Center, window)!.Value);
            using var hovered = Capture(window);
            var active = Pixel(hovered, Sample(current), scale);
            var hover = Pixel(hovered, Sample(first), scale);
            var idle = Pixel(initial, Sample(first), scale);
            if (!first.IsPointerOver || Difference(active, hover) < 8 || Difference(hover, idle) < 2 ||
                Difference(active, Pixel(initial, Sample(current), scale)) > 2)
                throw new InvalidOperationException($"The current page must remain distinct from a hovered page in {theme} at {scale}×. " +
                    $"Current {active}, hovered {hover}, idle {idle}.");
        }
        finally { window.Close(); }
    }

    private static void VerifyAutoColumnText(ThemeVariant theme, double scale)
    {
        foreach (bool useGrid in new[] { false, true })
        {
            AlderTable table = useGrid ? new AlderDataGrid() : new AlderTable();
            table.ItemsSource = new[] { "Quarterly reconciliation completed " };
            table.RowHeight = 48;
            for (int i = 0; i < 5; i++)
                table.Columns.Add(new AlderTableColumn { Header = $"Field {i}", Width = new GridLength(92) });
            var details = new AlderTableColumn
            {
                Header = "Details", Width = GridLength.Auto,
                CellTemplate = new FuncDataTemplate<string>((value, _) => new TextBlock
                {
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    Inlines = new global::Avalonia.Controls.Documents.InlineCollection
                    {
                        new global::Avalonia.Controls.Documents.Run(value),
                        new global::Avalonia.Controls.Documents.Run("W") { Foreground = Brushes.Magenta }
                    }
                })
            };
            table.Columns.Add(details);
            var window = Show(table, theme, scale);
            try
            {
                using var initial = Capture(window);
                var scroll = table.GetVisualDescendants().OfType<AlderScrollViewer>().Single();
                scroll.Offset = new Vector(scroll.ScrollBarMaximum.X, 0);
                int normalHeight = ReadTailInkHeight();
                table.RowHeight = 36;
                if (ReadTailInkHeight() < normalHeight - 1)
                    throw new InvalidOperationException($"{table.GetType().Name} clipped text vertically in a 36 DIP row ({theme.Key}, {scale}×).");

                int ReadTailInkHeight()
                {
                    using var frame = Capture(window);
                    var cell = table.GetVisualDescendants().OfType<TableViewCell>().Single(part => part.Column == details);
                    double right = cell.Bounds.Width;
                    var nearTail = cell.TranslatePoint(new Point(Math.Max(0, right - 30), 4), window)!.Value;
                    var edge = cell.TranslatePoint(new Point(right, cell.Bounds.Height - 4), window)!.Value;
                    int first = frame.Height, last = -1;
                    bool paddingClear = true;
                    for (int x = (int)Math.Ceiling(nearTail.X * scale); x < Math.Min(frame.Width, (int)(edge.X * scale)); x++)
                    for (int y = (int)Math.Ceiling(nearTail.Y * scale); y < Math.Min(frame.Height, (int)(edge.Y * scale)); y++)
                    {
                        var pixel = frame.GetPixel(x, y);
                        if (pixel.Red < 170 || pixel.Blue < 170 || pixel.Green > 110) continue;
                        first = Math.Min(first, y);
                        last = Math.Max(last, y);
                        if (x >= (edge.X - 5) * scale) paddingClear = false;
                    }
                    if (last < first || !paddingClear || scroll.Offset.X <= 0)
                        throw new InvalidOperationException($"{table.GetType().Name} clipped the tail of an Auto cell or its inset ({theme.Key}, {scale}×).");
                    return last - first + 1;
                }
            }
            finally { window.Close(); }
        }
    }

    private static void VerifyDataGridRowBoundary(TableVariant variant, double scale)
    {
        var grid = new AlderDataGrid { ItemsSource = new[] { "First", "Second" }, RowHeight = 36, Variant = variant };
        grid.Columns.Add(new AlderTableColumn
        {
            Header = "Item",
            CellTemplate = new FuncDataTemplate<string>((item, _) => new TextBlock { Text = item })
        });
        var window = Show(new Border { Padding = new Thickness(16), Child = grid }, ThemeVariant.Dark, scale);
        AlderMotion.SetReduced(window, false);
        try
        {
            using var initial = Capture(window);
            var rows = grid.GetVisualDescendants().OfType<Control>().Where(x => x.Classes.Contains("data-grid-row")).ToArray();
            var first = rows[0].TranslatePoint(new Point(210, rows[0].Bounds.Height / 2), window)!.Value;
            var second = rows[1].TranslatePoint(new Point(210, rows[1].Bounds.Height / 2), window)!.Value;
            double boundary = (first.Y + second.Y) / 2;
            var firstRest = Pixel(initial, first, scale);
            var secondRest = Pixel(initial, second, scale);
            window.MouseMove(first);
            PumpFrames(160);
            using var start = Capture(window);
            var active = Pixel(start, first, scale);
            if (Difference(active, firstRest) <= 2) throw new InvalidOperationException("DataGrid row did not show hover feedback.");

            // Step pixel by pixel through the separator and sample both rows at every stop.
            for (int step = -4; step <= 4; step++)
            {
                window.MouseMove(new Point(first.X, boundary + (step + .5) / scale));
                PumpFrames(28);
                using var frame = Capture(window);
                bool firstHover = Difference(Pixel(frame, first, scale), firstRest) > 1;
                bool secondHover = Difference(Pixel(frame, second, scale), secondRest) > 1;
                if (firstHover != (step < 0) || secondHover != (step >= 0))
                    throw new InvalidOperationException($"DataGrid hover was unstable at the separator ({variant}, {scale}×, step {step}, rows {firstHover}/{secondHover}).");
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyDataGridActionMenu(TableColumnPin pin, double scale)
    {
        var grid = new AlderDataGrid { ItemsSource = new[] { "First", "Second" }, RowHeight = 42 };
        grid.Columns.Add(new AlderTableColumn { Header = "Item", Width = new GridLength(430) });
        grid.Columns.Add(new AlderTableColumn
        {
            Pin = pin, Width = new GridLength(64),
            CellTemplate = new FuncDataTemplate<string>((_, _) => new AlderButton
            {
                Theme = (ControlTheme)Application.Current!.FindResource("AlderDataGridRowActionsButtonTheme")!,
                Flyout = new AlderDropdownFlyout { Items = { new AlderMenuItem { Header = "Edit" } } }
            })
        });

        var window = Show(new Border { Padding = new Thickness(16), Child = grid }, ThemeVariant.Dark, scale);
        AlderMotion.SetReduced(window, false);
        try
        {
            using var initial = Capture(window);
            var scroll = grid.GridScroll!;
            scroll.Offset = new Vector(scroll.ScrollBarMaximum.X, 0);
            using var scrolled = Capture(window);
            var row = grid.GetVisualDescendants().OfType<TableViewRow>().First();
            var button = row.GetVisualDescendants().OfType<AlderButton>().Single();
            var menu = (AlderDropdownFlyout)button.Flyout!;
            var point = button.TranslatePoint(new Rect(button.Bounds.Size).Center, window)!.Value;
            var rowSample = row.TranslatePoint(new Point(scroll.Offset.X + 70, 5), window)!.Value;
            var cellSample = point + new Vector(-23, 0);
            var rest = ReadColors(scrolled);

            window.MouseMove(point);
            using var hover = Capture(window);
            var highlighted = ReadColors(hover);
            if (highlighted == rest)
                throw new InvalidOperationException($"The row action did not hover ({pin}, {scale}×).");

            Click(point);
            if (!menu.IsOpen)
                throw new InvalidOperationException($"The row action menu did not open ({pin}, {scale}×).");
            for (int frame = 0; frame < 4; frame++)
            {
                PumpFrames(28);
                window.MouseMove(point + new Vector(frame % 2, 0));
                VerifyHover();
            }

            Click(point);
            VerifyHover();
            PumpFrames(160);
            if (menu.IsOpen)
                throw new InvalidOperationException($"The row action menu did not close from its trigger ({pin}, {scale}×).");
            VerifyHover();

            Click(point);
            Click(new Point(2, 2));
            PumpFrames(160);
            using var dismissed = Capture(window);
            if (menu.IsOpen || ReadColors(dismissed) != rest)
                throw new InvalidOperationException($"Dismissing the row action menu left stale hover ({pin}, {scale}×).");

            (SKColor Row, SKColor Cell) ReadColors(SKBitmap frame) =>
                (Pixel(frame, rowSample, scale), Pixel(frame, cellSample, scale));

            void VerifyHover()
            {
                using var frame = Capture(window);
                if (ReadColors(frame) != highlighted)
                    throw new InvalidOperationException($"The row background flashed while opening or closing its action menu ({pin}, {scale}×).");
            }

            void Click(Point position)
            {
                window.MouseDown(position, MouseButton.Left);
                window.MouseUp(position, MouseButton.Left);
            }
        }
        finally { window.Close(); }
    }

    private static void PumpFrames(int milliseconds)
    {
        using var done = new CancellationTokenSource(TimeSpan.FromMilliseconds(milliseconds));
        Dispatcher.UIThread.MainLoop(done.Token);
    }

    private static void VerifyRoundedWindow(ThemeVariant theme, double scale)
    {
        var background = theme == ThemeVariant.Light ? Brushes.AntiqueWhite : Brushes.DarkSlateGray;
        var cover = new Border { Background = background, IsVisible = false };
        var window = new AlderWindow
        {
            Width = 120, Height = 100, CornerRadius = new CornerRadius(18), Content = cover,
            RequestedThemeVariant = theme, Background = background, ShowTitleBar = false,
            TransparencyLevelHint = [WindowTransparencyLevel.Transparent],
            TransparencyBackgroundFallback = Brushes.Transparent
        };
        window.Show();
        window.SetRenderScaling(scale);
        try
        {
            using var presented = Capture(window);
            var frame = window.GetVisualDescendants().OfType<Control>().Single(x => x.Name == "PART_WindowFrame");
            var layerMask = frame.OpacityMask;
            frame.OpacityMask = null;
            using var singleSurface = CaptureVisual(frame, scale);
            frame.OpacityMask = layerMask;
            using var backgroundOnly = CaptureVisual(frame, scale);
            cover.IsVisible = true;
            window.UpdateLayout();
            using var withContent = CaptureVisual(frame, scale);
            int blended = 0;
            int extent = (int)(18 * scale);
            for (int y = 0; y < extent; y++)
            for (int x = 0; x < extent; x++)
            {
                var a = backgroundOnly.GetPixel(x, y);
                var b = withContent.GetPixel(x, y);
                if (a.Alpha is > 5 and < 250) blended++;
                var single = singleSurface.GetPixel(x, y);
                if (Math.Abs(single.Alpha - a.Alpha) > 1)
                    throw new InvalidOperationException($"Window corner alpha differs from a single rounded surface at ({x},{y}): {a.Alpha} vs {single.Alpha} ({theme.Key}, {scale}×).");
                if (Math.Abs(a.Alpha - b.Alpha) > 1 || Difference(a, b) > 2)
                    throw new InvalidOperationException($"Window content changed corner coverage at ({x},{y}) ({theme.Key}, {scale}×): {a} vs {b}.");
            }

            if (blended == 0 || withContent.GetPixel(0, 0).Alpha != 0)
                throw new InvalidOperationException($"Window lost its antialiased transparent corner ({theme.Key}, {scale}×), {blended} blended pixels, mask {frame.OpacityMask}, corner {withContent.GetPixel(0, 0)}, center {withContent.GetPixel(50, 50)}.");

            window.CornerRadius = new CornerRadius(18, 12, 6, 0);
            using var asymmetric = CaptureVisual(frame, scale);
            var topLeft = asymmetric.GetPixel(0, 0).Alpha;
            var bottomLeft = asymmetric.GetPixel(0, asymmetric.Height - 1).Alpha;
            if (topLeft != 0 || bottomLeft != 255)
                throw new InvalidOperationException($"Window asymmetric corner alpha was {topLeft} and {bottomLeft} ({theme.Key}, {scale}×).");

            window.CornerRadius = default;
            using var square = CaptureVisual(frame, scale);
            if (square.GetPixel(0, 0).Alpha != 255)
                throw new InvalidOperationException($"Window did not clear its rounded clip ({theme.Key}, {scale}×).");
        }
        finally { window.Close(); }
    }

    private static void VerifyWorkflowWireGeometry()
    {
        var corner = new Point(90, 10);
        var crossing = new Point(90, 65);
        var path = new WorkflowWireRouter.Path([new(10, 10), corner, new(90, 95)],
            [new(new(45, crossing.Y), new(125, crossing.Y))]);
        path.RoundCorners([], [], []);
        var drawn = path.BuildGeometry();
        var pen = new Pen(Brushes.Black, 1.5);
        if (drawn.StrokeContains(pen, corner) || drawn.StrokeContains(pen, crossing))
            throw new InvalidOperationException("A workflow wire drew a sharp corner or filled a crossing gap.");

        double distance = 48 + Math.PI * 8;
        var head = path.At(distance);
        var trail = path.BuildGeometry(distance - 4, distance);
        if (!drawn.StrokeContains(pen, head) || !trail.StrokeContains(pen, path.At(distance - 2)))
            throw new InvalidOperationException("The workflow check head and trail must follow the rendered wire around the arc.");

        var direct = new WorkflowWireRouter.Path([new(10, 10), new(65, 10), new(65, 90), new(120, 90)], []);
        direct.TryUseDirectCurve([]);
        distance = direct.Length * .3;
        drawn = direct.BuildGeometry();
        trail = direct.BuildGeometry(distance - 4, distance);
        if (!direct.IsDirectCurve || drawn.StrokeContains(pen, new Point(65, 25)) ||
            !drawn.StrokeContains(pen, direct.At(distance)) || !trail.StrokeContains(pen, direct.At(distance - 2)))
            throw new InvalidOperationException("A clear workflow wire should draw a single S curve that the check animation can follow.");
    }

    private static void VerifyWorkflowMiniMap(ThemeVariant theme, double scale)
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Intake", 92, 150);
        var first = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Copy, "Upper left", -720, -410);
        var finish = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Finish", 1840, 710);
        var editor = new AlderWorkflowEditor
        {
            Workflow = new AlderWorkflowDefinition(Guid.NewGuid(), "Mini map", [start, first, finish],
                [new(start.Id, WorkflowRoute.Next, first.Id), new(first.Id, WorkflowRoute.Next, finish.Id)])
        };
        editor.Resources["WorkflowNodeSurface"] = Brushes.Magenta;
        var window = Show(editor, theme, scale);
        window.Width = 1050;
        window.Height = 640;
        try
        {
            using var initial = Capture(window);
            var zoomField = editor.GetVisualDescendants().OfType<AlderNumberField>()
                .Single(field => field.Name == "WorkflowCanvasZoom");
            var zoom = zoomField.GetVisualDescendants().OfType<RepeatButton>()
                .Single(button => button.Name == "PART_IncreaseButton");
            for (int i = 0; i < 9; i++) Click(zoom);
            var overview = editor.GetVisualDescendants().OfType<Control>().Single(control => control.Name == "WorkflowMiniMap");
            var viewport = editor.GetVisualDescendants().OfType<AlderScrollViewer>().Single(control => control.Name == "GraphViewport");
            var node = editor.GetVisualDescendants().OfType<Decorator>().Single(control =>
                AutomationProperties.GetName(control)?.StartsWith("结束，Finish，", StringComparison.Ordinal) == true);
            if (node.TranslatePoint(default, viewport) is not { } position || position.X <= viewport.Bounds.Width)
                throw new InvalidOperationException("The mini map fixture must have a node outside the enlarged viewport.");
            using var pink = Capture(window);
            editor.Resources["WorkflowNodeSurface"] = Brushes.LimeGreen;
            editor.GetVisualDescendants().OfType<AlderInput>()
                .Single(field => AutomationProperties.GetName(field) == "节点名称").Text = "Updated intake";
            using var green = Capture(window);
            var scene = overview.GetVisualDescendants().OfType<WorkflowCanvas>().Single();
            foreach (var edgeNode in new[] { first, finish })
            {
                var corner = new Point(edgeNode.X, edgeNode.Y);
                var topLeft = scene.TranslatePoint(scene.ToCanvas(corner), window)!.Value;
                var bottomRight = scene.TranslatePoint(scene.ToCanvas(corner + new Vector(WorkflowCanvas.NodeWidth, WorkflowCanvas.NodeHeight)), window)!.Value;
                int pinkCount = 0, greenCount = 0;
                for (int y = (int)Math.Ceiling(topLeft.Y * scale); y < bottomRight.Y * scale; y++)
                for (int x = (int)Math.Ceiling(topLeft.X * scale); x < bottomRight.X * scale; x++)
                {
                    var p = pink.GetPixel(x, y);
                    if (p.Red > 175 && p.Blue > 155 && p.Green < 100) pinkCount++;
                    var g = green.GetPixel(x, y);
                    if (g.Green > 135 && g.Red < 100 && g.Blue < 100) greenCount++;
                }
                if (pinkCount < 8 || greenCount < 8)
                    throw new InvalidOperationException($"Workflow mini map did not mirror {edgeNode.Name} and its live surface ({theme}, {scale}×, {pinkCount}/{greenCount} pixels).");
            }

            void Click(Control control)
            {
                var point = control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;
                window.MouseMove(point);
                window.MouseDown(point, MouseButton.Left);
                window.MouseUp(point, MouseButton.Left);
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyWorkflowWorkspaceCorners(ThemeVariant theme, double scale)
    {
        var editor = new AlderWorkflowEditor();
        var host = new Border { Child = editor, Background = Brushes.Magenta, Padding = new Thickness(16) };
        var window = Show(host, theme, scale);
        window.Width = 400;
        try
        {
            using var ready = Capture(window);
            var card = (AlderCard)editor.Content!;
            var frame = (Border)card.Content!;
            if (card.Padding != default || card.ClipToBounds || !frame.ClipToBounds ||
                card.BorderThickness != new Thickness(1) || frame.CornerRadius != new CornerRadius(card.CornerRadius.TopLeft - 1))
                throw new InvalidOperationException("Workflow workspace must clip its interior at the card radius and leave the shadow outside.");

            var origin = card.TranslatePoint(default, window)!.Value;
            var corners = new[] { new Point(1, 1), new Point(card.Bounds.Width - 2, 1),
                new Point(1, card.Bounds.Height - 2), new Point(card.Bounds.Width - 2, card.Bounds.Height - 2) };
            var check = editor.GetVisualDescendants().OfType<AlderButton>()
                .Single(item => AutomationProperties.GetName(item) == "校验工作流");
            AlderToolTip.SetTip(check, null);
            check.Focus(NavigationMethod.Tab);
            var action = new Rect(check.TranslatePoint(default, window)!.Value, check.Bounds.Size).Inflate(2);
            using var rounded = Capture(window);
            var color = ((ISolidColorBrush)card.BorderBrush!).Color;
            var border = new SKColor(color.R, color.G, color.B);
            var edges = new[] { new Point(.5, card.Bounds.Height / 2), new Point(card.Bounds.Width - .5, card.Bounds.Height / 2),
                new Point(card.Bounds.Width / 2, .5), new Point(card.Bounds.Width / 2, card.Bounds.Height - .5) };
            foreach (var edge in edges)
            {
                var point = origin + (Vector)edge;
                if (Difference(Pixel(rounded, point, scale), border) > 8)
                    throw new InvalidOperationException($"Workflow workspace outline is missing at {point} in {theme} at {scale}× ({Pixel(rounded, point, scale)} / {border}).");
            }
            card.CornerRadius = default;
            using var square = Capture(window);
            foreach (var corner in corners)
            {
                var point = origin + (Vector)corner;
                if (Difference(Pixel(rounded, point, scale), Pixel(square, point, scale)) < 80)
                    throw new InvalidOperationException($"Workflow workspace leaked a square corner at {point} in {theme} at {scale}× ({Pixel(rounded, point, scale)} / {Pixel(square, point, scale)}).");
            }
            // The rounded and square clips can antialias the same pill edge slightly differently.
            for (int y = (int)(action.Top * scale); y < action.Bottom * scale; y++)
            for (int x = (int)(action.Left * scale); x < action.Right * scale; x++)
                if (Difference(rounded.GetPixel(x, y), square.GetPixel(x, y)) > 12)
                    throw new InvalidOperationException($"Workflow workspace clipped its focused toolbar at ({x},{y}) in {theme} at {scale}×.");
        }
        finally { window.Close(); }
    }

    private static void VerifySalashWindowFrame(ThemeVariant theme, double scale)
    {
        var window = new RenderSalashWindow { Width = 416, Height = 444, RequestedThemeVariant = theme, Background = Brushes.Gray };
        window.Show();
        window.SetRenderScaling(scale);
        try
        {
            using var presented = Capture(window);
            var chrome = window.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "PART_WindowFrame");
            using var frame = CaptureVisual(chrome, scale);
            var outline = window.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "PART_WindowOutline");
            var brush = (ISolidColorBrush)outline.BorderBrush!;
            var edge = presented.GetPixel(presented.Width / 2, 0);
            var center = frame.GetPixel(frame.Width / 2, frame.Height / 2);
            if (frame.GetPixel(0, 0).Alpha != 0 || frame.GetPixel(frame.Width - 1, frame.Height - 1).Alpha != 0 ||
                center != SKColors.Gray || Difference(edge, new SKColor(brush.Color.R, brush.Color.G, brush.Color.B)) > 4)
                throw new InvalidOperationException($"Login window corner or themed border was lost ({theme.Key}, {scale}×).");
        }
        finally
        {
            window.Close();
            Dispatcher.UIThread.RunJobs();
        }
    }

    private sealed class RenderSalashWindow : AlderSalashWindow
    {
        protected override Task<Window?> CreateNextWindow() => Task.FromResult<Window?>(null);
    }

    private static void VerifyPopoverBackdrop(ThemeVariant theme, double scale)
    {
        var scroll = CreateBackdropScroll();
        var popover = new AlderPopover
        {
            Content = new Border { Width = 176, Height = 72 },
            SurfaceShadow = default(BoxShadows),
            OverlayDismissEventPassThrough = true,
            OverlayInputPassThroughElement = scroll
        };
        var trigger = new AlderButton { Content = "Open", Flyout = popover, HorizontalAlignment = HorizontalAlignment.Center };
        Grid.SetRow(scroll, 1);
        var window = Show(new Grid { RowDefinitions = new RowDefinitions("Auto,*"), Children = { trigger, scroll } }, theme, scale);
        try
        {
            using var closed = Capture(window);
            popover.ShowAt(trigger);
            using var standard = Capture(window);
            var surface = window.GetVisualDescendants().OfType<Panel>().Single(part => part.Name == "AlderPopoverSurface");
            var frame = surface.Children.OfType<Border>().Single();
            var bounds = new Rect(frame.TranslatePoint(default, window)!.Value, frame.Bounds.Size);
            var corner = bounds.TopLeft + new Vector(2, 2);
            var inside = bounds.TopLeft + new Vector(32, 24);
            if (frame.Background is not ISolidColorBrush { Color.A: 255 } ||
                Difference(Pixel(standard, inside, scale), Pixel(closed, inside, scale)) < 12)
                throw new InvalidOperationException($"The default popover lost its opaque surface in {theme} at {scale}×.");

            popover.SurfaceBackdropBlurRadius = 12;
            using var blurred = Capture(window);
            if (Difference(Pixel(blurred, corner, scale), Pixel(closed, corner, scale)) > 2)
                throw new InvalidOperationException($"Popover backdrop leaked past the rounded corner in {theme} at {scale}×.");

            window.MouseWheel(new Point(24, bounds.Center.Y), new Vector(0, -1));
            using var scrolled = Capture(window);
            if (!popover.IsOpen || scroll.Offset.Y <= 0 || !BackdropDiffers(blurred, scrolled))
                throw new InvalidOperationException($"Popover backdrop did not follow the scrolling content in {theme} at {scale}×.");

            popover.SurfaceBackground = frame.Background;
            popover.SurfaceBackdropBlurRadius = 0;
            using var tinted = Capture(window);
            if (!BackdropDiffers(scrolled, tinted))
                throw new InvalidOperationException($"Popover rendered a tint without blur in {theme} at {scale}×.");

            popover.SurfaceBackground = null;
            popover.SurfaceBackdropBlurRadius = 12;
            popover.SurfaceShadow = null;
            using var shadowed = Capture(window);
            var near = new Point(bounds.Center.X, bounds.Bottom + 5);
            var far = near + new Vector(0, 17);
            var nearDelta = Difference(Pixel(scrolled, near, scale), Pixel(shadowed, near, scale));
            var farDelta = Difference(Pixel(scrolled, far, scale), Pixel(shadowed, far, scale));
            if (nearDelta < 3 || farDelta >= nearDelta)
                throw new InvalidOperationException($"Popover lost its exterior shadow in {theme} at {scale}× (near {nearDelta}, tail {farDelta}).");

            popover.ShowArrow = true;
            using var arrowed = Capture(window);
            if (surface.Children.Any(child => child.BackdropEffect is not null))
                throw new InvalidOperationException("Popover blur should be limited to arrowless surfaces.");

            bool BackdropDiffers(SKBitmap first, SKBitmap second) => Enumerable.Range(0, 40).Any(y =>
            {
                var point = inside + new Vector(0, y);
                return Difference(Pixel(first, point, scale), Pixel(second, point, scale)) > 5;
            });
        }
        finally { window.Close(); }
    }

    private static void VerifyHoverCardBackdrop(ThemeVariant theme, double scale)
    {
        var trigger = new AlderButton { Content = "Preview" };
        var hover = new AlderHoverCard
        {
            Trigger = trigger, Content = new Border { Width = 176, Height = 56 },
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
        };
        var window = Show(new Grid { Children = { CreateBackdropScroll(), hover } }, theme, scale);
        try
        {
            using var closed = Capture(window);
            trigger.Focus(NavigationMethod.Tab);
            using var opened = Capture(window);
            var surface = window.GetVisualDescendants().OfType<Panel>().Single(part => part.Name == "AlderHoverCardSurface");
            var frame = surface.Children.OfType<Border>().Single();
            var bounds = new Rect(frame.TranslatePoint(default, window)!.Value, frame.Bounds.Size);
            var shadow = frame.BoxShadow;

            hover.SurfaceBackdropBlurRadius = 12;
            frame.BoxShadow = default;
            using var blurred = Capture(window);
            var layer = surface.Children.OfType<Border>().Single(part => part.BackdropEffect is BlurEffect);
            layer.BackdropEffect = null;
            using var tinted = Capture(window);
            VerifyBackdropPixels("Hover Card", closed, blurred, tinted, bounds, theme, scale);
            layer.BackdropEffect = new BlurEffect { Radius = 12 };

            frame.BoxShadow = shadow;
            using var shadowed = Capture(window);
            VerifyBackdropShadow("Hover Card", blurred, shadowed, bounds, theme, scale);

            hover.ShowArrow = true;
            window.UpdateLayout();
            if (!hover.IsOpen || surface.Children.Contains(layer))
                throw new InvalidOperationException("Hover Card did not return to its standard surface when the arrow was enabled.");
            window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            if (hover.IsOpen) throw new InvalidOperationException("Escape did not dismiss the Hover Card.");
        }
        finally { window.Close(); }
    }

    private static void VerifyNavbarBackdrop(ThemeVariant theme, double scale)
    {
        var scroll = CreateBackdropScroll();
        var navbar = new AlderNavbar
        {
            Brand = "Alder", Position = AlderNavbarPosition.Floating, VerticalAlignment = VerticalAlignment.Top, ScrollHost = scroll
        };
        var window = Show(new Grid { Children = { scroll, navbar } }, theme, scale);
        try
        {
            using var standard = Capture(window);
            var header = navbar.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "PART_Header");
            var layer = navbar.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "PART_HeaderBackdrop");
            var bounds = new Rect(header.TranslatePoint(default, window)!.Value, header.Bounds.Size);
            if (layer.BackdropEffect is not null || header.Background is not ISolidColorBrush { Color.A: 255 })
                throw new InvalidOperationException("Navbar default should be opaque with no backdrop effect.");

            navbar.IsVisible = false;
            using var closed = Capture(window);
            navbar.IsVisible = true;
            navbar.HeaderBackdropBlurRadius = 12;
            window.UpdateLayout();
            var shadow = header.BoxShadow;
            header.BoxShadow = default;
            using var blurred = Capture(window);
            layer.BackdropEffect = null;
            using var tinted = Capture(window);
            VerifyBackdropPixels("Navbar", closed, blurred, tinted, bounds, theme, scale);
            layer.BackdropEffect = new BlurEffect { Radius = 12 };

            header.BoxShadow = shadow;
            using var shadowed = Capture(window);
            VerifyBackdropShadow("Navbar", blurred, shadowed, bounds, theme, scale);
            window.MouseWheel(new Point(bounds.Center.X, bounds.Bottom + 28), new Vector(0, -1));
            using var scrolled = Capture(window);
            if (scroll.Offset.Y <= 0 || !BackdropInteriorDiffers(shadowed, scrolled, bounds, scale))
                throw new InvalidOperationException($"Navbar did not sample the scrolled content in {theme} at {scale}×.");

            navbar.HeaderBackdropBlurRadius = 0;
            using var reset = Capture(window);
            if (layer.BackdropEffect is not null || BackdropInteriorDiffers(standard, reset, bounds, scale))
                throw new InvalidOperationException($"Navbar did not restore the original opaque header in {theme} at {scale}×.");
        }
        finally { window.Close(); }
    }

    private static AlderScrollViewer CreateBackdropScroll()
    {
        var stripes = new StackPanel();
        var colors = new[] { new SolidColorBrush(Color.Parse("#354A68")), new SolidColorBrush(Color.Parse("#CFD6E0")) };
        for (int i = 0; i < 26; i++)
            stripes.Children.Add(new Border { Height = 18 + i % 2 * 7, Background = colors[i % 2] });
        return new AlderScrollViewer { Content = stripes };
    }

    private static void VerifyImageToolbarBackdrop(ThemeVariant theme, double scale)
    {
        var stripes = new DrawingGroup();
        for (int y = 0; y < 240; y += 12)
            stripes.Children.Add(new GeometryDrawing
            {
                Brush = y % 24 == 0 ? Brushes.MidnightBlue : Brushes.LightSkyBlue,
                Geometry = new RectangleGeometry(new Rect(0, y, 380, 12))
            });
        var image = new AlderImageView
        {
            Source = new DrawingImage { Drawing = stripes }, ViewportHeight = 240, ShowDetails = false, AllowImmersivePreview = false
        };
        var window = Show(image, theme, scale);
        try
        {
            using var standard = Capture(window);
            T Part<T>(string name) where T : Control => image.GetVisualDescendants().OfType<T>().Single(part => part.Name == name);
            var frame = Part<Border>("PART_Tools");
            var viewport = Part<Control>("PART_Viewport");
            var tools = Part<Panel>("ToolsLayout");
            var layer = Part<Border>("ToolsBackdrop");
            Rect BoundsInWindow(Control part) => new(part.TranslatePoint(default, window)!.Value, part.Bounds.Size);
            if (layer.BackdropEffect is not null || BoundsInWindow(frame).Intersects(BoundsInWindow(viewport)))
                throw new InvalidOperationException("Image View should place its standard toolbar under the image.");

            image.ToolbarBackdropBlurRadius = 12;
            tools.Opacity = 0;
            using var closed = Capture(window);
            var bounds = BoundsInWindow(frame);
            if (!BoundsInWindow(viewport).Contains(bounds.Center) || BoundsInWindow(layer) != bounds)
                throw new InvalidOperationException("Image View toolbar did not float over the image or its backdrop had different bounds.");
            tools.Opacity = 1;
            var shadow = frame.BoxShadow;
            frame.BoxShadow = default;
            using var blurred = Capture(window);
            var effect = layer.BackdropEffect;
            layer.BackdropEffect = null;
            using var tinted = Capture(window);
            VerifyBackdropPixels("Image View toolbar", closed, blurred, tinted, bounds, theme, scale);
            layer.BackdropEffect = effect;
            frame.BoxShadow = shadow;
            using var shadowed = Capture(window);
            VerifyBackdropShadow("Image View toolbar", blurred, shadowed, bounds, theme, scale);
        }
        finally { window.Close(); }
    }

    private static void VerifyExpandableToolbarBackdrop(ThemeVariant theme, double scale)
    {
        var scroll = CreateBackdropScroll();
        var bar = new AlderExpandableActionBar
        {
            VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(16, 0, 16, 32),
            Items = { new AlderExpandableActionBarItem { Content = "Open collection", Shortcut = "O" }, new AlderExpandableActionBarItem { Content = "Export image" } }
        };
        var window = Show(new Grid { Children = { scroll, bar } }, theme, scale);
        try
        {
            using var standard = Capture(window);
            var frame = bar.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "PART_Surface");
            var layer = bar.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "SurfaceBackdrop");
            var collapsedWidth = frame.Bounds.Width;
            if (layer.BackdropEffect is not null || frame.Background is not ISolidColorBrush { Color.A: 255 })
                throw new InvalidOperationException("Expandable Action Bar should default to an opaque surface.");
            bar.SurfaceBackdropBlurRadius = 12;
            bar.IsExpanded = true;
            bar.Opacity = 0;
            using var closed = Capture(window);
            var bounds = new Rect(frame.TranslatePoint(default, window)!.Value, frame.Bounds.Size);
            if (bounds.Width <= collapsedWidth || layer.Bounds != frame.Bounds)
                throw new InvalidOperationException("The backdrop did not track the expandable toolbar width.");
            var shortcut = bar.GetVisualDescendants().OfType<TextBlock>().Single(part => part.Name == "ShortcutLabel" && part.Text == "O");
            if (shortcut.Foreground is not ISolidColorBrush ink || ink.Color != Color.Parse(theme == ThemeVariant.Light ? "#18181B" : "#FCFCFC"))
                throw new InvalidOperationException("Expandable Action Bar did not use the contrast brush for its shortcut.");
            bar.Opacity = 1;
            var shadow = frame.BoxShadow;
            frame.BoxShadow = default;
            using var blurred = Capture(window);
            var effect = layer.BackdropEffect;
            layer.BackdropEffect = null;
            using var tinted = Capture(window);
            VerifyBackdropPixels("Expandable Action Bar", closed, blurred, tinted, bounds, theme, scale);
            layer.BackdropEffect = effect;
            frame.BoxShadow = shadow;
            using var shadowed = Capture(window);
            VerifyBackdropShadow("Expandable Action Bar", blurred, shadowed, bounds, theme, scale);
        }
        finally { window.Close(); }
    }

    private static void VerifyActionBarBackdrop(ThemeVariant theme, double scale)
    {
        var bar = new AlderActionBar { Content = new Border { Width = 172, Height = 46 }, Margin = new Thickness(8, 0, 8, 32) };
        var window = Show(new Grid { Children = { CreateBackdropScroll(), bar } }, theme, scale);
        try
        {
            using var closed = Capture(window);
            bar.IsOpen = true;
            using var standard = Capture(window);
            var presentation = bar.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "PART_Surface");
            var frame = bar.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "SurfaceChrome");
            var layer = bar.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "SurfaceBackdrop");
            var bounds = new Rect(frame.TranslatePoint(default, window)!.Value, frame.Bounds.Size);
            if (layer.BackdropEffect is not null || frame.Background is not ISolidColorBrush { Color.A: 255 })
                throw new InvalidOperationException("Action Bar should default to an opaque surface.");
            if (!presentation.IsVisualAncestorOf(layer) || !presentation.IsVisualAncestorOf(frame))
                throw new InvalidOperationException("Action Bar blur and shadow must follow the same open and close animation.");

            bar.SurfaceBackdropBlurRadius = 12;
            var shadow = frame.BoxShadow;
            frame.BoxShadow = default;
            using var blurred = Capture(window);
            var effect = layer.BackdropEffect;
            layer.BackdropEffect = null;
            using var tinted = Capture(window);
            VerifyBackdropPixels("Action Bar", closed, blurred, tinted, bounds, theme, scale);
            layer.BackdropEffect = effect;
            frame.BoxShadow = shadow;
            using var shadowed = Capture(window);
            VerifyBackdropShadow("Action Bar", blurred, shadowed, bounds, theme, scale);

            frame.ClearValue(Border.BoxShadowProperty);
            bar.IsAttached = false;
            using var detached = Capture(window);
            if (layer.BackdropEffect is not null || layer.IsEffectivelyVisible || frame.BoxShadow != default)
                throw new InvalidOperationException("Detached Action Bar should have no blur or surface shadow.");
            bar.IsOpen = false;
            using var dismissed = Capture(window);
            if (presentation.IsVisible || BackdropInteriorDiffers(closed, dismissed, bounds, scale))
                throw new InvalidOperationException("Action Bar left a rendered surface after dismissal.");
        }
        finally { window.Close(); }
    }

    private static void VerifyMapZoomBackdrop(ThemeVariant theme, double scale)
    {
        var map = new AlderMap { Center = new MapCoordinate(0, 0), Zoom = 6, ShowCompass = false, Background = Brushes.MidnightBlue };
        var window = Show(map, theme, scale);
        try
        {
            using var standard = Capture(window);
            var cluster = map.GetVisualDescendants().OfType<Panel>().Single(part => part.Name == "ZoomControls");
            var frame = cluster.Children.OfType<Border>().Single(part => part.Name == "ZoomControlsSurface");
            var layer = cluster.Children.OfType<Border>().Single(part => part.Name == "ZoomControlsBackdrop");
            var bounds = new Rect(frame.TranslatePoint(default, window)!.Value, frame.Bounds.Size);
            var origin = frame.TranslatePoint(default, map)!.Value;
            if (layer.BackdropEffect is not null || frame.Background is not ISolidColorBrush { Color.A: 255 })
                throw new InvalidOperationException("Map zoom buttons should default to an opaque surface.");

            double bandTop = origin.Y + 23;
            map.Paths = [new AlderMapPath([map.PointToLocation(new Point(origin.X - 36, bandTop)),
                map.PointToLocation(new Point(origin.X + 39, bandTop))], Stroke: Brushes.LightGoldenrodYellow, Thickness: 21)];
            map.ZoomControlsBackdropBlurRadius = 12;
            cluster.Opacity = 0;
            using var closed = Capture(window);
            cluster.Opacity = 1;
            using var blurred = Capture(window);
            var effect = layer.BackdropEffect;
            layer.BackdropEffect = null;
            using var tinted = Capture(window);
            VerifyBackdropPixels("Map zoom buttons", closed, blurred, tinted, bounds, theme, scale);
            layer.BackdropEffect = effect;

            map.Center = map.PointToLocation(new Point(map.Bounds.Width / 2, map.Bounds.Height / 2 - 21));
            using var panned = Capture(window);
            if (!BackdropInteriorDiffers(blurred, panned, bounds, scale))
                throw new InvalidOperationException($"Map zoom buttons did not sample the panned map in {theme} at {scale}×.");
            if (map.GetVisualDescendants().Count(visual => visual.BackdropEffect is not null) != 1)
                throw new InvalidOperationException("The map blur should be limited to the zoom button group.");
            window.MouseMove(bounds.TopLeft + new Vector(16, 16));
            window.MouseDown(bounds.TopLeft + new Vector(16, 16), MouseButton.Left);
            window.MouseUp(bounds.TopLeft + new Vector(16, 16), MouseButton.Left);
            using var zoomed = Capture(window);
            if (map.Zoom <= 6) throw new InvalidOperationException("The blur layer intercepted the Map zoom button.");
        }
        finally { window.Close(); }
    }

    private static void VerifyFloatingTocTrigger(ThemeVariant theme, double scale)
    {
        var toc = new AlderFloatingToc
        {
            ItemsSource = [new("overview", "Overview"), new("start", "Quick start"), new("api", "API")],
            ActiveKey = "start", OpenDelay = TimeSpan.Zero, CloseDelay = TimeSpan.Zero,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        var window = Show(toc, theme, scale);
        try
        {
            using var rest = Capture(window);
            var trigger = toc.GetVisualDescendants().OfType<Button>().Single(part => part.Name == "PART_Trigger");
            var origin = trigger.TranslatePoint(default, window)!.Value;
            var pointer = origin + new Vector(trigger.Bounds.Width / 2, 10);
            var fill = origin + new Vector(trigger.Bounds.Width - 4, 10);
            var ring = origin + new Vector(-1, trigger.Bounds.Height / 2);

            window.MouseMove(pointer);
            using var hovered = Capture(window);
            if (!trigger.IsPointerOver || !toc.IsOpen)
                throw new InvalidOperationException("Floating TOC did not open on hover.");
            if (Difference(Pixel(rest, fill, scale), Pixel(hovered, fill, scale)) > 3)
                throw new InvalidOperationException($"Floating TOC painted a background behind its hovered bars ({theme.Key}, {scale}×).");

            window.MouseMove(new Point(16, 16));
            using var dismissed = Capture(window);
            if (toc.IsOpen)
                throw new InvalidOperationException("Floating TOC did not close after the pointer left.");

            trigger.Focus(NavigationMethod.Tab);
            using var focused = Capture(window);
            if (!IsAccent(Pixel(focused, ring, scale)) || IsAccent(Pixel(rest, ring, scale)) ||
                Difference(Pixel(rest, fill, scale), Pixel(focused, fill, scale)) > 3)
                throw new InvalidOperationException($"Floating TOC did not draw its keyboard focus outline ({theme.Key}, {scale}×).");
        }
        finally { window.Close(); }
    }

    private static void VerifyFloatingTocBackdrop(ThemeVariant theme, double scale)
    {
        var scroll = CreateBackdropScroll();
        var toc = new AlderFloatingToc
        {
            Header = "Contents", ItemsSource = [new("lighting", "Lighting"), new("framing", "Framing"), new("color", "Color")],
            ActiveKey = "lighting", TriggerMode = FloatingTocTriggerMode.Press,
            IsLightDismissEnabled = false, Margin = new Thickness(0, 0, 16, 0)
        };
        var window = Show(new Grid { Children = { scroll, toc } }, theme, scale);
        try
        {
            using var closed = Capture(window);
            toc.IsOpen = true;
            using var standard = Capture(window);
            var surface = window.GetVisualDescendants().OfType<Panel>().Single(part => part.Name == "PART_Surface");
            var frame = surface.Children.OfType<Border>().Single(part => part.Name == "SurfaceChrome");
            var layer = surface.Children.OfType<Border>().Single(part => part.Name == "SurfaceBackdrop");
            var trigger = toc.GetVisualDescendants().OfType<Button>().Single(part => part.Name == "PART_Trigger");
            var bounds = new Rect(frame.TranslatePoint(default, window)!.Value, frame.Bounds.Size);
            if (layer.BackdropEffect is not null || frame.Background is not ISolidColorBrush { Color.A: 255 })
                throw new InvalidOperationException("Floating Toc should default to an opaque surface.");

            toc.SurfaceBackdropBlurRadius = 10;
            var shadow = frame.BoxShadow;
            frame.BoxShadow = default;
            using var blurred = Capture(window);
            var effect = layer.BackdropEffect;
            layer.BackdropEffect = null;
            using var tinted = Capture(window);
            VerifyBackdropPixels("Floating Toc", closed, blurred, tinted, bounds, theme, scale);
            layer.BackdropEffect = effect;
            frame.BoxShadow = shadow;
            using var shadowed = Capture(window);
            VerifyBackdropShadow("Floating Toc", blurred, shadowed, bounds, theme, scale);
            if (trigger.GetSelfAndVisualDescendants().Any(part => part.BackdropEffect is not null))
                throw new InvalidOperationException("Floating Toc blur leaked to the collapsed trigger.");

            // The opposite extreme to the tint gives the lowest text contrast on this panel.
            scroll.IsVisible = false;
            window.Background = theme == ThemeVariant.Light ? Brushes.Black : Brushes.White;
            using var contrast = Capture(window);
            var surfacePixel = Pixel(contrast, bounds.TopRight + new Vector(-20, 19), scale);
            var titles = surface.GetVisualDescendants().OfType<TextBlock>();
            foreach (var label in new[] { "Contents", "Lighting", "Framing", "Color" })
            {
                var text = titles.Single(part => part.IsEffectivelyVisible && part.Text == label);
                if (text.Foreground is not ISolidColorBrush { Color.A: 255, Opacity: 1 } ink)
                    throw new InvalidOperationException($"Floating Toc title {label} did not use an opaque ink brush.");
                var color = ink.Color;
                double background = Luminance(surfacePixel.Red, surfacePixel.Green, surfacePixel.Blue) + .05;
                double foreground = Luminance(color.R, color.G, color.B) + .05;
                double ratio = Math.Max(background, foreground) / Math.Min(background, foreground);
                if (ratio < 4.5)
                    throw new InvalidOperationException($"Floating Toc title {label} fell below 4.5:1 in {theme} at {scale}× ({ratio:F2}:1).");
            }
        }
        finally { window.Close(); }

        static double Luminance(byte red, byte green, byte blue) =>
            .2126 * Linear(red) + .7152 * Linear(green) + .0722 * Linear(blue);

        static double Linear(byte channel)
        {
            double value = channel / 255d;
            return value <= .04045 ? value / 12.92 : Math.Pow((value + .055) / 1.055, 2.4);
        }
    }

    private static void VerifyCardBackdrop(ThemeVariant theme, double scale)
    {
        var scroll = CreateBackdropScroll();
        var card = new AlderCard
        {
            Width = 208, Title = "Market notes", Description = "Cherries and oranges are in season.",
            Content = new Border { Height = 20 }, HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center, CornerRadius = new CornerRadius(26, 14, 22, 8),
            BorderThickness = new Thickness(3, 2, 5, 4), BorderBrush = Brushes.SlateGray, IsHitTestVisible = false
        };
        var window = Show(new Grid { Children = { scroll, card } }, theme, scale);
        try
        {
            using var standard = Capture(window);
            var layer = card.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "SurfaceBackdrop");
            var description = card.GetVisualDescendants().OfType<TextBlock>().Single(part => part.Name == "CardDescription");
            var bounds = new Rect(card.TranslatePoint(default, window)!.Value, card.Bounds.Size);
            if (layer.BackdropEffect is not null || card.Background is not ISolidColorBrush { Color.A: 255 })
                throw new InvalidOperationException("Card should default to an opaque surface.");

            card.Opacity = 0;
            using var closed = Capture(window);
            var shadow = card.BoxShadow;
            card.BoxShadow = default;
            card.SurfaceBackdropBlurRadius = 12;
            card.Opacity = 1;
            using var blurred = Capture(window);
            var effect = layer.BackdropEffect;
            layer.BackdropEffect = null;
            using var tinted = Capture(window);
            VerifyBackdropPixels("Card", closed, blurred, tinted, bounds, theme, scale);
            var lowerCorner = bounds.BottomRight - new Vector(1, 1);
            if (Difference(Pixel(closed, lowerCorner, scale), Pixel(blurred, lowerCorner, scale)) > 3 ||
                !Equals(description.Foreground, card.Foreground) || card.Bounds.Size != bounds.Size)
                throw new InvalidOperationException("Card blur changed the outline, title contrast, or layout.");

            layer.BackdropEffect = effect;
            card.BoxShadow = shadow;
            using var shadowed = Capture(window);
            VerifyBackdropShadow("Card", blurred, shadowed, bounds, theme, scale);

            var defaultTint = card.Background;
            card.Variant = SurfaceVariant.Secondary;
            var secondaryTint = card.Background;
            card.Variant = SurfaceVariant.Tertiary;
            if (secondaryTint is not ISolidColorBrush { Color.A: 217 } || card.Background is not ISolidColorBrush { Color.A: 217 } ||
                Equals(defaultTint, secondaryTint) || Equals(secondaryTint, card.Background))
                throw new InvalidOperationException("Card lost its surface variants while blurring.");
            card.Variant = SurfaceVariant.Transparent;
            if (card.Background is not ISolidColorBrush { Color.A: 0 })
                throw new InvalidOperationException("Transparent Card should not paint a tint.");
            var customTint = new SolidColorBrush(Color.FromArgb(200, 21, 57, 82));
            card.Background = customTint;
            if (!ReferenceEquals(card.Background, customTint))
                throw new InvalidOperationException("Card blur overrode its custom background.");
        }
        finally { window.Close(); }
    }

    private static void VerifyOverflowActionsBackdrop(ThemeVariant theme, double scale)
    {
        var contrast = new Border { Background = Brushes.Black, VerticalAlignment = VerticalAlignment.Top };
        var bar = new AlderOverflowActions
        {
            PrimaryActions = { new AlderOverflowAction { Content = "Preview" } },
            OverflowActions = { new AlderOverflowAction { Content = "Archive selected file" } }
        };
        var window = Show(new Grid { Background = Brushes.White, Children = { contrast, bar } }, theme, scale);
        try
        {
            using var standard = Capture(window);
            var frame = bar.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "PART_Surface");
            var layer = bar.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "SurfaceBackdrop");
            if (layer.IsEffectivelyVisible || layer.BackdropEffect is not null || bar.Background is not ISolidColorBrush { Color.A: 255 })
                throw new InvalidOperationException("Overflow Actions should default to an opaque surface.");

            // Put a high-contrast seam in the padding above the action buttons.
            contrast.Height = frame.TranslatePoint(default, window)!.Value.Y + 4;
            bar.Opacity = 0;
            using var bare = Capture(window);
            bar.Opacity = 1;
            bar.SurfaceBackdropBlurRadius = 12;
            double collapsedWidth = VerifySurface("collapsed");
            bar.IsExpanded = true;
            if (VerifySurface("expanded") <= collapsedWidth)
                throw new InvalidOperationException("Overflow Actions did not expand when blurring.");
            bar.IsExpanded = false;
            if (VerifySurface("closed again") != collapsedWidth)
                throw new InvalidOperationException("Overflow Actions did not return to its collapsed width.");

            var center = new Rect(frame.TranslatePoint(default, window)!.Value, frame.Bounds.Size).Center;
            bar.PrimaryActions.Clear();
            bar.OverflowActions.Clear();
            using var empty = Capture(window);
            if (layer.IsEffectivelyVisible || Difference(Pixel(bare, center, scale), Pixel(empty, center, scale)) > 3)
                throw new InvalidOperationException("Empty Overflow Actions still rendered a backdrop.");

            double VerifySurface(string state)
            {
                var shadow = frame.BoxShadow;
                frame.BoxShadow = default;
                using var blurred = Capture(window);
                var bounds = new Rect(frame.TranslatePoint(default, window)!.Value, frame.Bounds.Size);
                var effect = layer.BackdropEffect;
                layer.BackdropEffect = null;
                using var tinted = Capture(window);
                var corners = new[] { bounds.TopLeft + new Vector(1, 1), bounds.BottomRight - new Vector(1, 1) };
                if (corners.Any(corner => Difference(Pixel(bare, corner, scale), Pixel(blurred, corner, scale)) > 3))
                    throw new InvalidOperationException($"Overflow Actions ({state}) leaked past a rounded corner in {theme} at {scale}×.");
                int blurDelta = Enumerable.Range(2, 5).Max(y =>
                {
                    var point = new Point(bounds.Center.X, bounds.Top + y);
                    return Difference(Pixel(blurred, point, scale), Pixel(tinted, point, scale));
                });
                if (blurDelta < 6)
                    throw new InvalidOperationException($"Overflow Actions ({state}) rendered a tint without blur in {theme} at {scale}× (RGB delta {blurDelta}).");
                layer.BackdropEffect = effect;
                frame.BoxShadow = shadow;
                using var shadowed = Capture(window);
                VerifyBackdropShadow($"Overflow Actions ({state})", blurred, shadowed, bounds, theme, scale);
                return bounds.Width;
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyBackdropPixels(string name, SKBitmap closed, SKBitmap blurred, SKBitmap tinted,
        Rect bounds, ThemeVariant theme, double scale)
    {
        var corner = bounds.TopLeft + new Vector(1, 1);
        if (Difference(Pixel(closed, corner, scale), Pixel(blurred, corner, scale)) > 3)
            throw new InvalidOperationException($"{name} backdrop leaked past the rounded corner in {theme} at {scale}×.");
        if (!BackdropInteriorDiffers(blurred, tinted, bounds, scale))
            throw new InvalidOperationException($"{name} rendered a tint without blur in {theme} at {scale}×.");
    }

    private static bool BackdropInteriorDiffers(SKBitmap first, SKBitmap second, Rect bounds, double scale) =>
        Enumerable.Range(8, (int)bounds.Height - 16).Any(y =>
        {
            var point = new Point(bounds.Center.X, bounds.Top + y);
            return Difference(Pixel(first, point, scale), Pixel(second, point, scale)) > 5;
        });

    private static void VerifyBackdropShadow(string name, SKBitmap unshadowed, SKBitmap shadowed, Rect bounds, ThemeVariant theme, double scale)
    {
        int x = (int)(bounds.Center.X * scale);
        int firstOutsidePixel = (int)Math.Ceiling(bounds.Bottom * scale);
        var nearDelta = Enumerable.Range(firstOutsidePixel, 3).Max(y => Difference(unshadowed.GetPixel(x, y), shadowed.GetPixel(x, y)));
        var far = new Point(bounds.Center.X, bounds.Bottom + 23);
        var farDelta = Difference(Pixel(unshadowed, far, scale), Pixel(shadowed, far, scale));
        if (nearDelta < 3 || farDelta >= nearDelta)
            throw new InvalidOperationException($"{name} lost its exterior shadow in {theme} at {scale}× (near {nearDelta}, tail {farDelta}).");
    }

    private static void VerifyPopoverFocusReturn(ThemeVariant theme, double scale)
    {
        var popover = new AlderPopover
        {
            Content = new StackPanel
            {
                Children = { new AlderButton { Content = "First" }, new AlderButton { Content = "Last" } }
            }
        };
        var trigger = new AlderButton { Content = "Open", Flyout = popover, HorizontalAlignment = HorizontalAlignment.Center };
        var window = Show(new StackPanel { Margin = new Thickness(32), Children = { trigger } }, theme, scale);
        try
        {
            trigger.Focus(NavigationMethod.Tab);
            using var initial = Capture(window);
            Press(PhysicalKey.Enter);
            Press(PhysicalKey.Tab, RawInputModifiers.Shift);
            if (!popover.IsOpen || window.FocusManager?.GetFocusedElement() is not AlderButton { Content: "Last" })
                throw new InvalidOperationException("Shift+Tab focused the popover chrome instead of its last action.");
            Press(PhysicalKey.Escape);
            using var returned = Capture(window);
            if (popover.IsOpen || !trigger.IsFocused || !trigger.Classes.Contains(":focus-visible"))
                throw new InvalidOperationException("The popover did not return keyboard focus to its trigger.");

            var origin = trigger.TranslatePoint(default, window)!.Value;
            for (int y = -4; y < trigger.Bounds.Height + 4; y++)
            for (int x = -4; x < trigger.Bounds.Width + 4; x++)
            {
                var point = origin + new Vector(x, y);
                if (Difference(Pixel(initial, point, scale), Pixel(returned, point, scale)) > 2)
                    throw new InvalidOperationException($"The trigger changed appearance after the popover closed ({theme.Key}, {scale}×).");
            }
        }
        finally { window.Close(); }

        void Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None)
        {
            window.KeyPressQwerty(key, modifiers);
            window.KeyReleaseQwerty(key, modifiers);
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
        }
    }

    private static void VerifyButtonFocus(ThemeVariant theme, double scale)
    {
        var enter = new AlderButton { Content = "Sign in", Width = 160, Height = 44 };
        var start = new AlderButton { Content = "Previous", Variant = ButtonVariant.Ghost };
        var clip = new Border { Child = enter, ClipToBounds = true, HorizontalAlignment = HorizontalAlignment.Left };
        var picker = new AlderColorPicker();
        var window = Show(new StackPanel { Margin = new Thickness(24), Spacing = 12, Children = { start, clip, picker } }, theme, scale);
        try
        {
            start.Focus();
            using var rest = Capture(window);
            var face = enter.TranslatePoint(new Point(24, enter.Bounds.Height / 2), window)!.Value;
            var normal = new SKColor(0x04, 0x85, 0xF7);
            var active = new SKColor(0x35, 0x92, 0xF9);
            if (Difference(Pixel(rest, face, scale), normal) > 2)
                throw new InvalidOperationException($"Primary button did not render the Web default fill ({theme.Key}, {scale}×).");

            window.MouseMove(face);
            using var hover = Capture(window);
            window.MouseDown(face, MouseButton.Left);
            using var pressed = Capture(window);
            window.MouseUp(face, MouseButton.Left);
            window.MouseMove(new Point(2, 2));
            if (Difference(Pixel(hover, face, scale), active) > 2 ||
                Difference(Pixel(pressed, face, scale), active) > 2)
                throw new InvalidOperationException($"Primary button did not render the Web hover and pressed fills ({theme.Key}, {scale}×).");

            start.Focus();
            Tab(window);
            using var focused = Capture(window);
            CheckFocusFill(enter, rest, focused, "AlderAccentHover");

            Tab(window);
            using var pickerFocused = Capture(window);
            var trigger = picker.GetVisualDescendants().OfType<Button>().Single(button => button.Name == "PART_Trigger");
            CheckFocusFill(trigger, focused, pickerFocused, "AlderNeutral");
        }
        finally { window.Close(); }

        void CheckFocusFill(Button button, SKBitmap before, SKBitmap after, string key)
        {
            var center = button.Bounds.Width / 2;
            var inside = button.TranslatePoint(new Point(center, 2), window)!.Value;
            var outside = button.TranslatePoint(new Point(center, -1), window)!.Value;
            button.TryFindResource(key, theme, out var value);
            var color = ((ISolidColorBrush)value!).Color;
            var fill = Pixel(after, inside, scale);
            if (!button.IsFocused || fill == Pixel(before, inside, scale) ||
                Difference(fill, new SKColor(color.R, color.G, color.B)) > 4 ||
                Pixel(after, outside, scale) != Pixel(before, outside, scale))
                throw new InvalidOperationException($"{button.Name ?? button.Content} did not show its focus fill inside the button ({theme.Key}, {scale}×).");
        }
    }

    private static void VerifyStandardEdges(ThemeVariant theme, double scale)
    {
        var button = new AlderButton { Content = "Outline", Variant = ButtonVariant.Outline, Width = 160 };
        var input = new AlderInput { PlaceholderText = "Secondary input", Variant = InputVariant.Secondary };
        var select = new AlderSelect { ItemsSource = new[] { "Option" } };
        var textEntry = new AlderInput { PlaceholderText = "Name" };
        var combo = new AlderComboBox { ItemsSource = new[] { "Option" }, MenuTrigger = PickerMenuTrigger.Manual };
        var autocomplete = new AlderAutocomplete { ItemsSource = new[] { "Option" } };
        var link = new AlderLink { Content = "Details" };
        var panel = new StackPanel
        {
            Spacing = 18, Margin = new Thickness(24),
            Children = { button, input, select, link, textEntry, combo, autocomplete }
        };
        var window = Show(panel, theme, scale);
        try
        {
            var accent = new SKColor(0x04, 0x85, 0xF7);
            var danger = theme == ThemeVariant.Dark ? new SKColor(0xDB, 0x3B, 0x3E) : new SKColor(0xFF, 0x38, 0x3C);
            var border = theme == ThemeVariant.Dark ? new SKColor(0x28, 0x28, 0x2C) : new SKColor(0xDD, 0xDE, 0xE0);
            var target = PointAt(button, 16);

            using var rest = Capture(window);
            VerifyOutline(rest, "rest");
            var editor = combo.GetVisualDescendants().OfType<AlderInput>().Single(x => x.Name == "PART_Editor");
            if (theme == ThemeVariant.Dark)
            {
                foreach (var field in new Control[] { textEntry, select, editor, autocomplete })
                {
                    var edge = Pixel(rest, PointAt(field, -.5), scale);
                    var outside = Pixel(rest, PointAt(field, -2.5), scale);
                    if (edge.Red < 30 || edge.Red > 49 || outside.Red >= 20)
                        throw new InvalidOperationException($"{field.GetType().Name} lost its subtle dark edge ({scale}×).");
                }
            }
            window.MouseMove(target);
            using var hover = Capture(window);
            VerifyOutline(hover, "hover");
            window.MouseDown(target, MouseButton.Left);
            using var pressed = Capture(window);
            VerifyOutline(pressed, "pressed");
            window.MouseUp(target, MouseButton.Left);
            window.MouseMove(new Point(2, 2));

            link.Focus();
            button.Focus(NavigationMethod.Tab);
            using var focused = Capture(window);
            VerifyOutline(focused, "keyboard focus");
            VerifyRing(button, focused, accent, 2, 2);
            VerifyPickerField(select);
            var pickerBorder = select.GetVisualDescendants().OfType<Border>().Single(x => x.Name == "FieldBorder");
            if (pickerBorder.BorderThickness != default)
                throw new InvalidOperationException("The default Select unexpectedly reserves a border.");
            select.BorderBrush = Brushes.Magenta;
            select.BorderThickness = new Thickness(1);
            using var selectWithBorder = Capture(window);
            if (Difference(Pixel(selectWithBorder, PointAt(select, .5), scale), new SKColor(255, 0, 255)) > 3)
                throw new InvalidOperationException($"Select obscured its explicit border in keyboard focus ({theme.Key}, {scale}×).");
            VerifyPickerField(autocomplete);
            autocomplete.Variant = InputVariant.Secondary;
            VerifyPickerField(autocomplete);
            link.Focus(NavigationMethod.Tab);
            using var linkFocus = Capture(window);
            VerifyRing(link, linkFocus, accent, 2, 2);

            window.MouseMove(PointAt(textEntry, 16));
            using var textEntryHover = Capture(window);
            // Headless Skia can round the translucent dark fill down by one step per channel.
            var expectedHover = theme == ThemeVariant.Dark ? new SKColor(26, 26, 29) : new SKColor(249, 249, 249);
            var actualHover = Pixel(textEntryHover, PointAt(textEntry, 8), scale);
            if (actualHover != expectedHover &&
                (theme != ThemeVariant.Dark || actualHover != new SKColor(25, 25, 28)))
                throw new InvalidOperationException($"Input rendered {actualHover} on hover instead of {expectedHover} ({theme.Key}, {scale}×).");

            var inputBounds = input.Bounds;
            var surface = input.GetVisualDescendants().OfType<Border>().Single(x => x.Name == "FieldSurface");
            if (surface.BorderThickness != default || ((ISolidColorBrush)surface.Background!).Color.A !=
                (theme == ThemeVariant.Dark ? 0x17 : 0x0B))
                throw new InvalidOperationException($"Secondary input lost its borderless translucent fill ({theme.Key}, {scale}×).");
            window.MouseMove(PointAt(input, 16));
            using var inputHover = Capture(window);
            if (surface.BorderThickness != default || ((ISolidColorBrush)surface.Background!).Color.A !=
                (theme == ThemeVariant.Dark ? 0x1F : 0x12))
                throw new InvalidOperationException($"Secondary input changed its border or lost its hover fill ({theme.Key}, {scale}×).");
            input.Focus(NavigationMethod.Tab);
            using var inputFocus = Capture(window);
            VerifyRing(input, inputFocus, accent, 0, 2);
            input.IsInvalid = true;
            using var invalidFocus = Capture(window);
            VerifyRing(input, invalidFocus, danger, 0, 2);
            combo.IsInvalid = true;
            using var comboInvalid = Capture(window);
            VerifyRing(editor, comboInvalid, danger, 0, 1);
            editor.Focus(NavigationMethod.Tab);
            using var comboInvalidFocus = Capture(window);
            VerifyRing(editor, comboInvalidFocus, accent, 0, 2);
            button.Focus();
            using var invalid = Capture(window);
            VerifyRing(input, invalid, danger, 0, 1);
            if (input.Bounds != inputBounds)
                throw new InvalidOperationException("An input interaction changed its layout bounds.");

            void VerifyPickerField(AlderPicker picker)
            {
                button.Focus();
                window.MouseMove(new Point(2, 2));
                var fieldPoint = PointAt(picker, 8);
                using var resting = Capture(window);
                var restFill = Pixel(resting, fieldPoint, scale);
                window.MouseMove(PointAt(picker, 16));
                using var hovering = Capture(window);
                var name = $"{picker.GetType().Name} {picker.Variant}";
                if (Pixel(hovering, fieldPoint, scale) == restFill)
                    throw new InvalidOperationException($"{name} did not apply its field hover tint ({theme.Key}, {scale}×).");
                picker.GetVisualDescendants().OfType<Button>().Single(x => x.Name == "PART_Trigger").Focus(NavigationMethod.Tab);
                using var inFocus = Capture(window);
                VerifyRing(picker, inFocus, accent, 2, 2);
                if (Pixel(inFocus, fieldPoint, scale) != restFill)
                    throw new InvalidOperationException($"Keyboard focus changed the {name} field fill ({theme.Key}, {scale}×).");
                var backdrop = Pixel(inFocus, PointAt(picker, -8), scale);
                if (Pixel(inFocus, PointAt(picker, -.5), scale) != backdrop ||
                    Pixel(inFocus, PointAt(picker, -1.5), scale) != backdrop)
                    throw new InvalidOperationException($"The {name} field shadow showed through its focus ring gap ({theme.Key}, {scale}×).");
            }

            void VerifyOutline(SKBitmap frame, string state)
            {
                if (button.BorderThickness != new Thickness(1) ||
                    Difference(Pixel(frame, PointAt(button, .5), scale), border) > 3 ||
                    Difference(Pixel(frame, PointAt(button, 1.5), scale), border) <= 3)
                    throw new InvalidOperationException($"Outline was not one DIP during {state} ({theme.Key}, {scale}×).");
            }

            void VerifyRing(Control control, SKBitmap frame, SKColor expected, int gap, int thickness)
            {
                for (int offset = 0; offset <= gap + thickness; offset++)
                {
                    bool colored = Difference(Pixel(frame, PointAt(control, -offset - .5), scale), expected) < 8;
                    if (colored != (offset >= gap && offset < gap + thickness))
                        throw new InvalidOperationException($"{control.GetType().Name} has the wrong {thickness} DIP ring at {offset + .5} DIP outside its face ({theme.Key}, {scale}×).");
                }
            }

            Point PointAt(Control control, double y) =>
                control.TranslatePoint(new Point(control.Bounds.Width / 2, y), window)!.Value;
        }
        finally { window.Close(); }
    }

    private static void VerifyButtonStyles(ThemeVariant theme, double scale)
    {
        var icon = Geometry.Parse("M0 0 H16 V16 H0 Z");
        var horizontal = new AlderButton
        {
            Content = "Review", Icon = icon, Color = ButtonColor.Warning, Variant = ButtonVariant.Solid,
            Shape = ButtonShape.SmallRadius,
        };
        var vertical = new AlderButton
        {
            Content = "Create request", Icon = icon, Layout = ButtonLayout.Vertical,
            Color = ButtonColor.Info, Variant = ButtonVariant.Soft, Size = AlderSize.Small,
        };
        var panel = new StackPanel { Margin = new Thickness(16), Spacing = 12, Children = { horizontal, vertical } };
        var window = Show(new ScrollViewer { Content = panel, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled }, theme, scale);
        window.Width = 190;
        try
        {
            horizontal.Focus();
            using var rest = Capture(window);
            var tile = Part<Border>("IconTile");
            var label = Part<ContentPresenter>("PART_ContentPresenter");
            var tileOrigin = tile.TranslatePoint(default, window)!.Value;
            var labelOrigin = label.TranslatePoint(default, window)!.Value;
            var tilePoint = tileOrigin + new Vector(20, 3);
            var gap = tileOrigin + new Vector(20, 42);
            var dark = theme == ThemeVariant.Dark;
            if (horizontal.Bounds.Height != 36 || horizontal.CornerRadius != new CornerRadius(6) ||
                tile.Bounds.Size != new Size(40, 40) || tile.CornerRadius != new CornerRadius(12) ||
                labelOrigin.Y - tileOrigin.Y - tile.Bounds.Height != 5 ||
                Math.Abs(tileOrigin.X + 20 - (labelOrigin.X + label.Bounds.Width / 2)) > 1 ||
                Pixel(rest, tilePoint, scale) != SKColor.Parse(dark ? "#232B35" : "#EDF1F6") ||
                Pixel(rest, gap, scale) != Pixel(rest, gap + new Vector(100, 0), scale))
                throw new InvalidOperationException($"Button size, radius or separated tile differs at {theme.Key}, {scale}×.");

            var clicks = 0;
            vertical.Click += (_, _) => clicks++;
            Click(tileOrigin + new Vector(20, 20));
            Click(labelOrigin + new Vector(label.Bounds.Width / 2, label.Bounds.Height / 2));
            if (clicks != 2) throw new InvalidOperationException("The tile and label must activate the same button.");

            window.MouseMove(tilePoint);
            using var hover = Capture(window);
            window.MouseDown(tilePoint, MouseButton.Left);
            using var pressed = Capture(window);
            window.MouseUp(tilePoint, MouseButton.Left);
            if (Pixel(hover, tilePoint, scale) != SKColor.Parse(dark ? "#2A3544" : "#E4EBF3") ||
                Pixel(pressed, tilePoint, scale) != SKColor.Parse(dark ? "#324054" : "#D7E2EF"))
                throw new InvalidOperationException($"Button palette does not resolve hover and press at {theme.Key}, {scale}×.");

            window.MouseMove(new Point(2, 2));
            horizontal.Focus();
            Tab(window);
            using var focused = Capture(window);
            var ring = vertical.TranslatePoint(new Point(vertical.Bounds.Width / 2, -1), window)!.Value;
            var expectedRing = SKColor.Parse(dark ? "#FCFCFC" : "#18181B");
            if (!vertical.IsFocused || Pixel(focused, ring, scale) != expectedRing || Pixel(rest, ring, scale) == expectedRing)
                throw new InvalidOperationException($"Vertical button focus is clipped at {theme.Key}, {scale}×.");

            vertical.IsEnabled = false;
            using var disabled = Capture(window);
            if (Pixel(disabled, tilePoint, scale) != SKColor.Parse(dark ? "#28282B" : "#F2F2F3"))
                throw new InvalidOperationException("Disabled semantic buttons must use the neutral fill.");

            vertical.IsEnabled = true;
            vertical.Shape = ButtonShape.Capsule;
            vertical.IsPending = true;
            vertical.Icon = null;
            using var pending = Capture(window);
            if (tile.CornerRadius != new CornerRadius(20) || !tile.IsVisible ||
                !Part<Control>("Spinner").IsVisible || Part<AlderIconPresenter>("LeadingIcon").IsVisible)
                throw new InvalidOperationException("The pending spinner must keep the circular tile visible.");
            vertical.IsPending = false;
            vertical.UpdateLayout();
            if (tile.IsVisible) throw new InvalidOperationException("An empty icon tile must collapse.");
            vertical.Layout = ButtonLayout.Horizontal;
            vertical.Size = AlderSize.Small;
            vertical.CornerRadius = new CornerRadius(9);
            using var switched = Capture(window);
            if (vertical.Bounds.Height != 32 || vertical.CornerRadius != new CornerRadius(9) ||
                vertical.GetVisualDescendants().OfType<Border>().Any(part => part.Name == "IconTile"))
                throw new InvalidOperationException("Switching layout must preserve the custom radius and native Small height.");
        }
        finally { window.Close(); }

        T Part<T>(string name) where T : Control =>
            vertical.GetVisualDescendants().OfType<T>().Single(part => part.Name == name);

        void Click(Point point)
        {
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Dispatcher.UIThread.RunJobs();
        }
    }

    private static void VerifySegmentFocus(ThemeVariant theme, double scale)
    {
        var light = new AlderSegmentItem { Key = "light", Content = "Light" };
        var dark = new AlderSegmentItem
        {
            Key = "dark", Content = "Dark", Icon = Geometry.Parse("M0,0 H12 V12 H0 Z")
        };
        var segment = new AlderSegment { Size = AlderSegmentSize.Small, SelectedKey = "light", Items = { light, dark } };
        var start = new AlderButton { Content = "Previous" };
        var panel = new StackPanel { Margin = new Thickness(24), Spacing = 12, Children = { start, segment } };
        var window = Show(panel, theme, scale);
        try
        {
            start.Focus();
            using var rest = Capture(window);
            Tab(window);
            using var focused = Capture(window);
            var inside = light.TranslatePoint(new Point(light.Bounds.Width / 2, 4), window)!.Value;
            var corner = light.TranslatePoint(new Point(0, 0), window)!.Value;
            var outside = light.TranslatePoint(new Point(light.Bounds.Width / 2, -2), window)!.Value;
            if (!light.IsFocused || !Equals(segment.SelectedKey, "light") ||
                Pixel(focused, inside, scale) == Pixel(rest, inside, scale) ||
                Pixel(focused, corner, scale) != Pixel(rest, corner, scale) ||
                Pixel(focused, outside, scale) != Pixel(rest, outside, scale))
                throw new InvalidOperationException($"The selected segment did not show a borderless focus fill ({theme.Key}, {scale}×).");

            start.Focus();
            window.MouseMove(inside);
            using var hover = Capture(window);
            if (Pixel(hover, inside, scale) != Pixel(rest, inside, scale))
                throw new InvalidOperationException($"Hover changed the selected Segment indicator ({theme.Key}, {scale}×).");

            foreach (var variant in new[] { AlderSegmentVariant.Default, AlderSegmentVariant.Ghost })
            {
                segment.Variant = variant;
                window.MouseMove(new Point(12, 12));
                using var unselectedRest = Capture(window);
                var icon = dark.GetVisualDescendants().OfType<Control>().Single(control => control.Name == "Icon");
                var iconCenter = icon.TranslatePoint(new Rect(icon.Bounds.Size).Center, window)!.Value;
                var background = dark.TranslatePoint(new Point(dark.Bounds.Width / 2, 4), window)!.Value;
                var surface = Pixel(unselectedRest, background, scale);
                var restContrast = Difference(Pixel(unselectedRest, iconCenter, scale), surface);
                window.MouseMove(iconCenter);
                using var unselectedHover = Capture(window);
                var hoverContrast = Difference(Pixel(unselectedHover, iconCenter, scale), surface);
                if (Pixel(unselectedHover, background, scale) != surface || restContrast < 10 ||
                    Math.Abs(hoverContrast - restContrast * .7) > 4 || !Equals(segment.SelectedKey, "light"))
                    throw new InvalidOperationException($"Hover must fade Segment content without painting a background ({variant}, {theme.Key}, {scale}×).");

                window.MouseMove(new Point(12, 12));
                using var afterExit = Capture(window);
                if (Pixel(afterExit, iconCenter, scale) != Pixel(unselectedRest, iconCenter, scale))
                    throw new InvalidOperationException($"Segment content did not recover after the pointer left ({variant}, {theme.Key}, {scale}×).");
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyFieldActionFocus(ThemeVariant theme, double scale)
    {
        var field = new AlderSearchField { Text = "Find a project" };
        var next = new AlderInput();
        var window = Show(new StackPanel { Margin = new Thickness(24), Spacing = 10, Children = { field, next } }, theme, scale);
        try
        {
            field.Focus(NavigationMethod.Tab);
            using var editing = Capture(window);
            Tab(window);
            if (!next.IsFocused)
                throw new InvalidOperationException($"Tab did not skip the search suffix ({theme.Key}, {scale}×).");

            var action = field.GetVisualDescendants().OfType<Button>().Single(button => button.IsEffectivelyVisible);
            var hitPoint = action.TranslatePoint(new Rect(action.Bounds.Size).Center, window)!.Value;
            window.MouseMove(hitPoint);
            using var acting = Capture(window);
            // Sample outside the field so subpixel text rendering cannot be mistaken for the focus ring.
            var ringPoint = field.TranslatePoint(new Point(field.Bounds.Width / 2, -1), window)!.Value;
            var editorRing = Pixel(editing, ringPoint, scale);
            var suffixRing = Pixel(acting, ringPoint, scale);
            if (!IsAccent(editorRing) || IsAccent(suffixRing))
                throw new InvalidOperationException($"Search editor outline did not follow focus ({theme.Key}, {scale}×): {editorRing} → {suffixRing}.");

            var fillPoint = action.TranslatePoint(new Point(action.Bounds.Width / 2, 2), window)!.Value;
            action.TryFindResource("AlderNeutralHover", theme, out var brush);
            var color = ((ISolidColorBrush)brush!).Color;
            var fill = Pixel(acting, fillPoint, scale);
            if (Difference(fill, new SKColor(color.R, color.G, color.B)) > 5)
                throw new InvalidOperationException($"Search suffix did not use its hover fill ({theme.Key}, {scale}×): actual {fill}, expected {color}.");

            window.MouseDown(hitPoint, MouseButton.Left);
            window.MouseUp(hitPoint, MouseButton.Left);
            Dispatcher.UIThread.RunJobs();
            if (!field.IsFocused || !string.IsNullOrEmpty(field.Text))
                throw new InvalidOperationException($"Clicking the search suffix did not clear the field and restore editing focus ({theme.Key}, {scale}×).");
        }
        finally { window.Close(); }
    }

    private static void Tab(Window window)
    {
        window.KeyPressQwerty(PhysicalKey.Tab, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.Tab, RawInputModifiers.None);
    }

    private static void VerifyColorArea(ThemeVariant theme, double scale)
    {
        var area = new AlderColorArea
        {
            Width = 128, Height = 96, Value = AlderColorValue.FromHsb(211, .6, .5),
            CornerRadius = new CornerRadius(16), BorderBrush = null, ShowDots = false
        };
        var preview = new Border { Child = area, Padding = new Thickness(24) };
        var window = Show(preview, theme, scale);
        try
        {
            using var frame = Capture(window);
            var bottomLeft = area.TranslatePoint(new Point(0, area.Bounds.Height), window)!.Value;
            for (int dy = 1; dy <= (int)(5 * scale); dy++)
            for (int dx = 0; dx <= (int)(12 * scale); dx++)
            {
                var pixel = frame.GetPixel((int)(bottomLeft.X * scale) + dx, (int)(bottomLeft.Y * scale) - dy);
                // The dark end is nearly neutral even where the antialiasing blends with the background.
                if (pixel.Blue - pixel.Red > 12)
                    throw new InvalidOperationException($"Color Area leaked its blue base along the dark edge ({theme.Key}, {scale}×): {pixel}.");
            }

            var sample = new Point(area.Bounds.Width * .82, area.Bounds.Height * .18);
            var before = Pixel(frame, area.TranslatePoint(sample, window)!.Value, scale);
            if (before.Blue - before.Red < 80)
                throw new InvalidOperationException($"Color Area is missing its blue gradient ({theme.Key}, {scale}×): {before}.");

            preview.Child = null;
            using (Capture(window)) { }
            preview.Child = area;
            using var reattached = Capture(window);
            var after = Pixel(reattached, area.TranslatePoint(sample, window)!.Value, scale);
            if (Difference(before, after) > 4)
                throw new InvalidOperationException($"Color Area changed after reattaching ({theme.Key}, {scale}×): {before} -> {after}.");
        }
        finally { window.Close(); }
    }

    private static void VerifyColorSlider(ThemeVariant theme, double scale)
    {
        var slider = new AlderColorSlider
        {
            ColorValue = AlderColorValue.FromHsb(211, .6, .5), Channel = ColorChannel.Hue,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
        };
        var window = Show(slider, theme, scale);
        try
        {
            using var hue = Capture(window);
            var opaqueRail = slider.GetVisualDescendants().OfType<Border>().Single(x => x.Name == "OpaqueRail");
            var translucentRail = slider.GetVisualDescendants().OfType<Decorator>().Single(x => x.Name == "TranslucentRail");
            if (!opaqueRail.IsVisible || translucentRail.IsVisible)
                throw new InvalidOperationException("Opaque Hue still uses a checkerboard layer.");

            slider.Channel = ColorChannel.Alpha;
            using var alpha = Capture(window);
            if (opaqueRail.IsVisible || !translucentRail.IsVisible)
                throw new InvalidOperationException("Alpha lost its checkerboard layer.");

            var origin = translucentRail.TranslatePoint(default, window)!.Value;
            ((Panel)translucentRail.Child!).Background = null;
            using var alphaWithoutChecker = Capture(window);
            if (!Enumerable.Range(14, 20).Any(x =>
                Difference(Pixel(alpha, origin + new Vector(x, translucentRail.Bounds.Height / 2), scale),
                    Pixel(alphaWithoutChecker, origin + new Vector(x, translucentRail.Bounds.Height / 2), scale)) >= 4))
                throw new InvalidOperationException($"Alpha lost its checkerboard ({theme.Key}, {scale}×).");

        }
        finally { window.Close(); }
    }

    private static void VerifyEmojiGlyph(ThemeVariant theme, double scale)
    {
        var picker = new AlderEmojiPicker
        {
            IsInline = true, ShowRecent = false,
            Categories = [new("faces", "Faces", "😀", [new("😀", "Grinning face")])]
        };
        var window = Show(picker, theme, scale);
        try
        {
            using var ready = Capture(window);
            var grid = picker.GetVisualDescendants().OfType<ListBox>().Single(x => x.Name == "PART_Grid");
            var glyph = grid.GetVisualDescendants().OfType<AlderTextBlock>().Single(x => x.Text == "😀");
            if (glyph.ClipToBounds)
                throw new InvalidOperationException("The Emoji Picker clips the glyph to its text line box.");

            // Deliberately shorten the text line to exercise painted glyph overflow with any system emoji font.
            glyph.LineHeight = 15;
            using var fullGlyph = Capture(window);
            glyph.ClipToBounds = true;
            using var clippedGlyph = Capture(window);
            var origin = glyph.TranslatePoint(default, window)!.Value;
            int left = Math.Max(0, (int)(origin.X * scale));
            int right = Math.Min(fullGlyph.Width, (int)((origin.X + glyph.Bounds.Width) * scale));
            int top = Math.Max(0, (int)((origin.Y - 10) * scale));
            int bottom = Math.Min(fullGlyph.Height, (int)((origin.Y + glyph.Bounds.Height + 10) * scale));
            int changedPixels = 0;
            for (int y = top; y < bottom; y++)
            for (int x = left; x < right; x++)
                if (Difference(fullGlyph.GetPixel(x, y), clippedGlyph.GetPixel(x, y)) > 8) changedPixels++;

            if (changedPixels == 0)
                throw new InvalidOperationException($"Emoji line-box overflow was clipped by an ancestor ({theme.Key}, {scale}×).");
        }
        finally { window.Close(); }
    }

    private static void VerifyRowHover()
    {
        var tree = new AlderFileTree
        {
            ItemsSource = new[] { new AlderFileTreeNode("item", "Item") },
            Width = 280
        };
        var primary = CreateGrid(TableVariant.Primary);
        var secondary = CreateGrid(TableVariant.Secondary);
        var contents = new StackPanel { Margin = new Thickness(16), Spacing = 16, Children = { primary, secondary, tree } };
        var window = Show(contents, ThemeVariant.Dark, 1);
        AlderMotion.SetReduced(window, false);
        try
        {
            using var ready = Capture(window);
            var rows = new[] { GridRow(primary), GridRow(secondary),
                tree.GetVisualDescendants().OfType<Border>().Single(x => x.Name == "PART_Row") };
            foreach (var row in rows)
            {
                var point = row.TranslatePoint(new Point(row.Bounds.Width - 24, row.Bounds.Height / 2), window)!.Value;
                using var initial = Capture(window);
                var idle = Pixel(initial, point, 1);
                window.MouseMove(point);
                var entering = Sample(point);
                using var hover = Capture(window);
                var target = Pixel(hover, point, 1);
                window.MouseMove(new Point(2, 2));
                var leaving = Sample(point);
                if (entering.Concat(leaving).Any(pixel => pixel.Red > Math.Max(idle.Red, target.Red) + 3))
                    throw new InvalidOperationException($"Hover animation overexposed a dark row ({row.GetType().Name}, idle {idle}, target {target}).");
            }
        }
        finally { window.Close(); }

        static AlderDataGrid CreateGrid(TableVariant variant)
        {
            var grid = new AlderDataGrid { ItemsSource = new[] { "Item" }, Variant = variant, RowHeight = 36 };
            grid.Columns.Add(new AlderTableColumn { Header = "Name", CellTemplate = new FuncDataTemplate<string>((item, _) => new TextBlock { Text = item }) });
            return grid;
        }

        static Control GridRow(AlderDataGrid grid) => grid.GetVisualDescendants().OfType<Control>().Single(x => x.Classes.Contains("data-grid-row"));

        List<SKColor> Sample(Point point)
        {
            var samples = new List<SKColor>();
            using var done = new CancellationTokenSource(TimeSpan.FromMilliseconds(600));
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            timer.Tick += (_, _) =>
            {
                using var frame = Capture(window);
                samples.Add(Pixel(frame, point, 1));
                if (samples.Count >= 10) done.Cancel();
            };
            timer.Start();
            try { Dispatcher.UIThread.MainLoop(done.Token); }
            finally { timer.Stop(); }
            if (samples.Count < 3) throw new InvalidOperationException("No intermediate hover frames were captured.");
            return samples;
        }
    }

    private static void VerifyIndicators(ThemeVariant theme, double scale)
    {
        var item = new AlderAccordionItem { Header = "Account settings", Content = "Account details" };
        var disclosure = new AlderDisclosure { Header = "Show details", Content = "Details" };
        var accordion = new AlderAccordion { Items = { item } };
        var window = Show(new StackPanel { Spacing = 16, Margin = new Thickness(16), Children = { accordion, disclosure } }, theme, scale);
        try
        {
            using var collapsed = Capture(window);
            foreach (var control in new AlderDisclosure[] { item, disclosure })
            {
                var icon = control.GetVisualDescendants().OfType<PathIcon>().Single(x => x.Name == "PART_Indicator");
                var center = icon.TranslatePoint(new Rect(icon.Bounds.Size).Center, window)!.Value;
                VerifyChevronInk(collapsed, center, scale, expanded: false, theme);
                control.IsExpanded = true;
            }

            using var expanded = Capture(window);
            foreach (var icon in window.GetVisualDescendants().OfType<PathIcon>().Where(x => x.Name == "PART_Indicator"))
            {
                var center = icon.TranslatePoint(new Rect(icon.Bounds.Size).Center, window)!.Value;
                VerifyChevronInk(expanded, center, scale, expanded: true, theme);
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyChevronInk(SKBitmap frame, Point center, double scale, bool expanded, ThemeVariant theme)
    {
        var backdrop = Pixel(frame, center + new Vector(0, -6), scale);
        double armY = expanded ? 2 : -2;
        var left = Pixel(frame, center + new Vector(-4, armY), scale);
        var right = Pixel(frame, center + new Vector(4, armY), scale);
        if (Difference(left, backdrop) < 24 || Difference(right, backdrop) < 24)
            throw new InvalidOperationException($"Chevron arms were clipped or offset ({theme.Key}, {scale}×, expanded={expanded}).");
    }

    private static void VerifyChatSourcesChevron(ThemeVariant theme, double scale)
    {
        var group = new AlderDisclosure
        {
            Theme = (ControlTheme)Application.Current!.FindResource("AlderChatSourcesTheme")!,
            Header = new StackPanel
            {
                Orientation = Orientation.Horizontal, Spacing = 8,
                Children =
                {
                    new Panel { Width = 44, Height = 20 },
                    new AlderTextBlock { Text = "3 sources", FontSize = 12, LineHeight = 16, VerticalAlignment = VerticalAlignment.Center }
                }
            },
            Content = new AlderChatSource { Content = "Avalonia Docs" }
        };
        var preview = new Border { Padding = new Thickness(22, 24), MaxWidth = 248, Child = group };
        preview.Styles.Add(new Style(x => x.OfType<AlderToggleButton>().Descendant().OfType<PathIcon>())
        {
            Setters = { new Setter(StyledElement.ThemeProperty, Application.Current!.FindResource("AlderIcon16Theme")) }
        });
        var window = Show(preview, theme, scale);
        try
        {
            using var collapsed = Capture(window);
            var icon = group.GetVisualDescendants().OfType<PathIcon>().Single(x => x.Name == "PART_Indicator");
            var center = icon.TranslatePoint(new Rect(icon.Bounds.Size).Center, window)!.Value;
            VerifyChevronInk(collapsed, center, scale, expanded: false, theme);

            window.MouseMove(center);
            window.MouseDown(center, MouseButton.Left);
            window.MouseUp(center, MouseButton.Left);
            using var expanded = Capture(window);
            if (!group.IsExpanded)
                throw new InvalidOperationException("The Chat Source group did not expand when its chevron was clicked.");
            VerifyChevronInk(expanded, center, scale, expanded: true, theme);
        }
        finally { window.Close(); }
    }

    private static void VerifyInputLoadingIndicator(ThemeVariant theme, double scale)
    {
        var app = Application.Current!;
        var spinner = new AlderSpinner { Size = SpinnerSize.Small };
        var input = new AlderInputGroup { Width = 160, Text = "Sending...", IsReadOnly = true, Suffix = spinner };
        var preview = new WrapPanel { Children = { input } };
        preview.Styles.Add(new Style(x => x.OfType<PathIcon>())
        {
            Setters = { new Setter(StyledElement.ThemeProperty, app.FindResource("AlderIcon16Theme")) }
        });
        var window = Show(preview, theme, scale);
        try
        {
            using var frame = Capture(window);
            var center = spinner.TranslatePoint(new Rect(spinner.Bounds.Size).Center, window)!.Value;
            var background = Pixel(frame, center, scale);
            foreach (var offset in new[] { new Vector(-3, -5), new Vector(-5.5, 0), new Vector(0, 5), new Vector(5, 2) })
            {
                var ink = Pixel(frame, center + offset, scale);
                if (ink.Blue - ink.Red - (background.Blue - background.Red) < 25)
                    throw new InvalidOperationException($"The Input loading arc is clipped at {offset} ({theme.Key}, {scale}×).");
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyFileTreeArrow(ThemeVariant theme, double scale)
    {
        var folder = new AlderFileTreeNode("src", "src") { IsFolder = true };
        folder.Children.Add(new AlderFileTreeNode("app", "App.axaml"));
        var tree = new AlderFileTree
        {
            ItemsSource = new[] { folder }, Width = 230, HorizontalAlignment = HorizontalAlignment.Center
        };
        var window = Show(tree, theme, scale);
        try
        {
            using var collapsed = Capture(window);
            var indicator = tree.GetVisualDescendants().OfType<PathIcon>()
                .Single(x => x.Name == "Indicator" && x.IsEffectivelyVisible);
            var center = indicator.TranslatePoint(new Rect(indicator.Bounds.Size).Center, window)!.Value;
            var background = Pixel(collapsed, center + new Vector(-5, 0), scale);
            var upper = Pixel(collapsed, center + new Vector(-2, -4), scale);
            var lower = Pixel(collapsed, center + new Vector(-2, 4), scale);
            if (Difference(upper, background) < 24 || Difference(lower, background) < 24)
                throw new InvalidOperationException($"File Tree cropped a collapsed chevron arm ({theme.Key}, {scale}×).");

            window.MouseMove(center);
            window.MouseDown(center, MouseButton.Left);
            window.MouseUp(center, MouseButton.Left);
            window.MouseMove(new Point(2, 2));
            using var expanded = Capture(window);
            if (!folder.IsExpanded) throw new InvalidOperationException("File Tree did not expand from the chevron.");
            VerifyChevronInk(expanded, center, scale, expanded: false, theme);
        }
        finally { window.Close(); }
    }

    private static void VerifyChipGeometry(ThemeVariant theme, double scale)
    {
        var geometry = Geometry.Parse("M10 10H26V20H10Z");
        var chip = new AlderChip { Content = "Ready", Icon = geometry, TrailingIcon = geometry, Foreground = Brushes.Magenta };
        var window = Show(chip, theme, scale);
        try
        {
            foreach (var size in new[] { AlderSize.Small, AlderSize.Large })
            {
                chip.Size = size;
                using var bitmap = Capture(window);
                var slots = chip.GetVisualDescendants().OfType<AlderChipIcon>().Where(slot => slot.IsVisible).ToArray();
                if (slots.Length != 2) throw new InvalidOperationException("Chip did not retain both icon slots.");
                foreach (var slot in slots)
                {
                    var point = slot.TranslatePoint(new Rect(slot.Bounds.Size).Center, window)!.Value;
                    var color = Pixel(bitmap, point, scale);
                    if (slot.Bounds.Width != chip.IconSize || color.Red < 220 || color.Blue < 220 || color.Green > 35)
                        throw new InvalidOperationException($"Chip did not center the vector at {size} ({theme.Key}, {scale}×).");
                }
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyDenseLineChart(ThemeVariant theme, double scale)
    {
        const int count = 10001;
        var values = Enumerable.Repeat<double?>(25, count).ToArray();
        values[count / 2] = 80;
        Array.Clear(values, 7000, 1000);
        var chart = new AlderLineChart
        {
            Width = 220, Height = 100, Padding = default, IsAnimationEnabled = false,
            ShowXAxis = false, ShowYAxis = false, ShowGrid = false, ShowTooltip = false,
            ValueAxisTicks = [0, 100],
            Categories = Enumerable.Range(0, count).Select(i => i.ToString()).ToArray(),
            Series = [new("Sample", values, Brushes.Magenta)]
        };
        var window = Show(chart, theme, scale);
        try
        {
            var origin = chart.TranslatePoint(default, window)!.Value;
            using var rest = Capture(window);
            if (!HasInk(rest, 110, 20) || !HasInk(rest, 77, 75) || HasInk(rest, 165, 75))
                throw new InvalidOperationException($"Dense line lost its peak, baseline, or gap ({theme.Key}, {scale}×).");

            window.MouseMove(origin + new Vector(77, 50));
            using var hover = Capture(window);
            if (!HasInk(hover, 77, 72) || !HasInk(hover, 110, 20))
                throw new InvalidOperationException($"Hover did not paint the active point over the retained line ({theme.Key}, {scale}×).");

            var replacement = (double?[])values.Clone();
            replacement[count / 2] = 50;
            chart.Series = [new("Sample", replacement, Brushes.Magenta)];
            using var updated = Capture(window);
            if (HasInk(updated, 110, 20) || !HasInk(updated, 110, 50) || HasInk(updated, 77, 72))
                throw new InvalidOperationException($"Replacing the series left stale line or hover pixels ({theme.Key}, {scale}×).");

            bool HasInk(SKBitmap frame, double x, double y)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    var pixel = Pixel(frame, origin + new Vector(x + dx / scale, y), scale);
                    if (pixel.Red > pixel.Green + 55 && pixel.Blue > pixel.Green + 55)
                        return true;
                }
                return false;
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyCells(ThemeVariant theme, double scale)
    {
        var select = new AlderCellSelect { Label = "Theme", Items = { "Default", "Dark" }, Width = 252 };
        var color = new AlderCellColorPicker { Label = "Accent", Value = AlderColorValue.Parse("#3B82F6"), Width = 252 };
        var preview = new StackPanel { Spacing = 20, Margin = new Thickness(20), Children = { select, color } };
        var window = Show(preview, theme, scale);
        try
        {
            var button = select.GetVisualDescendants().OfType<Button>().Single(x => x.Name == "PART_Trigger");
            var swatchButton = color.GetVisualDescendants().OfType<Button>().Single(x => x.Name == "PART_Trigger");
            using var rest = Capture(window);
            foreach (var trigger in new[] { button, swatchButton })
            {
                trigger.Focus(NavigationMethod.Tab);
                using var focused = Capture(window);
                CheckFocusInside(trigger, window, rest, focused, theme, scale);
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyCellSliderDrag(ThemeVariant theme, double scale)
    {
        var primary = new AlderCellSlider { Width = 252, Value = .5 };
        var secondary = new AlderCellSlider { Width = 252, Value = .5, Variant = InputVariant.Secondary };
        var window = Show(new StackPanel { Margin = new Thickness(24), Spacing = 32, Children = { primary, secondary } }, theme, scale);
        try
        {
            using var initial = Capture(window);
            foreach (var slider in new[] { primary, secondary })
            {
                var origin = slider.TranslatePoint(default, window)!.Value;
                var start = origin + new Vector(126, 18);
                var filled = origin + new Vector(40, 6);
                var unfilled = origin + new Vector(225, 6);
                window.MouseMove(start);
                using var hover = Capture(window);
                window.MouseDown(start, MouseButton.Left);
                foreach (var offset in new[] { new Vector(20, -36), new Vector(40, 0), new Vector(54, 26) })
                {
                    window.MouseMove(start + offset);
                    using var dragging = Capture(window);
                    if (Pixel(dragging, filled, scale) != Pixel(hover, filled, scale) ||
                        Pixel(dragging, unfilled, scale) != Pixel(hover, unfilled, scale))
                        throw new InvalidOperationException($"Cell Slider {slider.Variant} changed its background during capture ({theme.Key}, {scale}×).");
                }
                window.MouseUp(start + new Vector(54, 26), MouseButton.Left);
                if (slider.Value <= .5) throw new InvalidOperationException("Cell Slider lost its drag value.");
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyAutocompleteSelectionScrollbar(ThemeVariant theme, double scale)
    {
        var picker = new AlderAutocomplete
        {
            Width = 190, SelectionMode = SelectionMode.Multiple, ShowSelectionTags = true,
            ItemsSource = new[] { "New Hampshire", "North Carolina", "Washington", "Massachusetts" }
        };
        var window = Show(new Border { Padding = new Thickness(12), Child = picker }, theme, scale);
        try
        {
            foreach (var item in picker.Items) picker.SelectedItems!.Add(item);
            using var frame = Capture(window);
            var field = picker.GetVisualDescendants().OfType<Button>().Single(button => button.Name == "PART_Trigger");
            var scroll = picker.GetVisualDescendants().OfType<AlderScrollViewer>().Single();
            var viewport = scroll.GetVisualDescendants().OfType<ScrollContentPresenter>().Single();
            var bar = scroll.GetVisualDescendants().OfType<AlderScrollBar>().Single(part => part.Orientation == Orientation.Horizontal);
            var thumb = bar.GetVisualDescendants().OfType<Thumb>().Single();
            var thumbFill = thumb.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "ThumbFill");
            var tags = scroll.FindDescendantOfType<StackPanel>()!;
            var fieldCenter = field.TranslatePoint(new Rect(field.Bounds.Size).Center, window)!.Value.Y;
            var tagCenter = tags.TranslatePoint(new Rect(tags.Bounds.Size).Center, window)!.Value.Y;
            var inkPoint = thumbFill.TranslatePoint(new Rect(thumbFill.Bounds.Size).Center, window)!.Value;
            var paddingPoint = new Point(inkPoint.X, bar.TranslatePoint(default, window)!.Value.Y - .5);
            var background = Pixel(frame, paddingPoint, scale);
            if (field.Bounds.Height != 36 || !bar.IsEffectivelyVisible || !viewport.ClipToBounds ||
                Math.Abs(tagCenter - fieldCenter) > .5 ||
                Math.Abs(bar.TranslatePoint(new Point(0, bar.Bounds.Height), field)!.Value.Y - field.Bounds.Height) > .5 ||
                Math.Abs(thumbFill.TranslatePoint(new Point(0, thumbFill.Bounds.Height), field)!.Value.Y - (field.Bounds.Height - 2)) > .5 ||
                scroll.Extent.Width <= scroll.Viewport.Width ||
                Difference(background, Pixel(frame, inkPoint, scale)) < 20)
                throw new InvalidOperationException($"Autocomplete did not paint its scrollbar below a single clipped row ({theme.Key}, {scale}×).");

            window.MouseDown(inkPoint, MouseButton.Left);
            window.MouseMove(inkPoint + new Vector(bar.Bounds.Width, 0), RawInputModifiers.LeftMouseButton);
            window.MouseUp(inkPoint + new Vector(bar.Bounds.Width, 0), MouseButton.Left);
            using var scrolled = Capture(window);
            if (scroll.Offset.X <= 0 || picker.IsDropDownOpen ||
                Difference(background, Pixel(scrolled, paddingPoint, scale)) > 3 ||
                Difference(background, Pixel(scrolled, inkPoint, scale)) > 3)
                throw new InvalidOperationException($"Dragging the scrollbar did not leave the gutter clear ({theme.Key}, {scale}×).");
        }
        finally { window.Close(); }
    }

    private static void VerifyDateTimePickerFocus(ThemeVariant theme, double scale)
    {
        var picker = new AlderDateTimePicker
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            Value = new DateTime(2026, 11, 28, 9, 30, 0)
        };
        var previous = new AlderButton { Content = "Previous" };
        var content = new StackPanel { Margin = new Thickness(16), Spacing = 8, Children = { previous, picker } };
        var window = Show(new AlderScrollViewer { Content = content }, theme, scale);
        window.Width = 480;
        try
        {
            foreach (int width in new[] { 420, 245 })
            {
                picker.Width = width;
                previous.Focus();
                using var rest = Capture(window);
                var date = picker.GetVisualDescendants().OfType<AlderDatePicker>().Single();
                var time = picker.GetVisualDescendants().OfType<AlderTimePicker>().Single();
                bool wrapped = time.TranslatePoint(default, picker)!.Value.Y > date.TranslatePoint(default, picker)!.Value.Y;
                if (wrapped != (width == 245))
                    throw new InvalidOperationException($"DateTimePicker layout did not match its {width} DIP width.");

                foreach (AlderTemporalInput field in new AlderTemporalInput[] { date, time })
                {
                    field.Focus(NavigationMethod.Tab);
                    using var focused = Capture(window);
                    var bounds = new Rect(field.TranslatePoint(default, window)!.Value, field.Bounds.Size);
                    Point[] outside =
                    [
                        new(bounds.Left - 1, bounds.Center.Y), new(bounds.Center.X, bounds.Top - 1),
                        new(bounds.Right + 1, bounds.Center.Y), new(bounds.Center.X, bounds.Bottom + 1)
                    ];
                    var colors = outside.Select(point => Pixel(focused, point, scale)).ToArray();
                    if (!field.IsKeyboardFocusWithin || colors.Any(color => !IsAccent(color)) ||
                        outside.Any(point => IsAccent(Pixel(rest, point, scale))))
                        throw new InvalidOperationException(
                            $"{field.GetType().Name} did not draw its complete focus ring ({theme.Key}, {scale}×, {width} DIP): {string.Join(", ", colors)}.");
                }
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyDatePickerPopupBackdrop(ThemeVariant theme, double scale)
    {
        var date = new AlderDatePicker { Value = new DateOnly(2026, 11, 29) };
        var range = new AlderDateRangePicker();
        Verify(date, date.OpenCalendar, date.CloseCalendar);
        Verify(range, range.OpenCalendar, range.CloseCalendar);

        void Verify(Control picker, Action open, Action close)
        {
            picker.HorizontalAlignment = HorizontalAlignment.Left;
            picker.VerticalAlignment = VerticalAlignment.Top;
            var window = Show(new Border
            {
                Background = new SolidColorBrush(Color.Parse("#506987")),
                Padding = new Thickness(52, 32, 16, 16),
                Child = picker
            }, theme, scale);
            window.Width = 420;
            window.Height = 460;
            try
            {
                using var closed = Capture(window);
                open();
                using var opened = Capture(window);
                var calendar = window.GetVisualDescendants().OfType<AlderCalendarBase>().Single();
                if (calendar.FindAncestorOfType<OverlayPopupHost>()?.Parent is not Popup { ShouldUseOverlayLayer: true })
                    throw new InvalidOperationException($"{picker.GetType().Name} allows a separate native popup to paint its shadow margin.");

                var frame = calendar.GetVisualAncestors().OfType<Border>().First(border => border.CornerRadius == new CornerRadius(22));
                var bounds = new Rect(frame.TranslatePoint(default, window)!.Value, frame.Bounds.Size);
                var marginCorner = bounds.TopLeft - new Vector(22, 18);
                if (Difference(Pixel(closed, marginCorner, scale), Pixel(opened, marginCorner, scale)) > 3)
                    throw new InvalidOperationException($"{picker.GetType().Name} painted its shadow margin ({theme.Key}, {scale}×).");
                frame.BoxShadow = default;
                using var unshadowed = Capture(window);
                VerifyBackdropShadow(picker.GetType().Name, unshadowed, opened, bounds, theme, scale);

                close();
                using var dismissed = Capture(window);
                if (calendar.IsAttachedToVisualTree() ||
                    Difference(Pixel(closed, bounds.Center, scale), Pixel(dismissed, bounds.Center, scale)) > 3)
                    throw new InvalidOperationException($"{picker.GetType().Name} left its calendar surface visible after closing.");
            }
            finally { window.Close(); }
        }
    }

    private static void VerifyTimePickerPopup(ThemeVariant theme, double scale)
    {
        var picker = new AlderTimePicker { Value = new TimeOnly(13, 20, 30), DisplayFormat = "h:mm:ss tt" };
        var window = Show(new StackPanel { Margin = new Thickness(24), Children = { picker } }, theme, scale);
        try
        {
            using var closed = Capture(window);
            picker.OpenPicker();
            using var open = Capture(window);
            var minutes = window.GetVisualDescendants().OfType<AlderListBox>().Single(list => list.Name == "MinuteOptions");
            var columns = window.GetVisualDescendants().OfType<AlderListBox>().ToArray();
            foreach (var name in new[] { "HourOptions", "MinuteOptions", "SecondOptions" })
            {
                var column = columns.Single(list => list.Name == name);
                var viewport = column.GetVisualDescendants().OfType<ScrollContentPresenter>().Single();
                var bar = column.GetVisualDescendants().OfType<ScrollBar>().Single(x => x.IsVisible);
                var fill = bar.GetVisualDescendants().OfType<Border>().Single(x => x.Name == "ThumbFill");
                var viewportRight = viewport.TranslatePoint(new Point(viewport.Bounds.Width, 0), window)!.Value.X;
                var barLeft = bar.TranslatePoint(default, window)!.Value.X;
                var fillCenter = fill.TranslatePoint(new Rect(fill.Bounds.Size).Center, window)!.Value;
                double gap = barLeft - viewportRight;
                int contrast = Difference(Pixel(open, fillCenter, scale), Pixel(open, new Point(barLeft - 1, fillCenter.Y), scale));
                // The two thumb insets round independently at fractional DPI.
                double widthTolerance = scale == 1.25 ? 1.05 : .1;
                if (gap < 1 || Math.Abs(fill.Bounds.Width - 3) > widthTolerance || contrast < 8)
                    throw new InvalidOperationException(
                        $"The {name} thumb overlaps or is not thin and visible ({theme.Key}, {scale}×, gap {gap}, width {fill.Bounds.Width}, contrast {contrast}).");
            }
            var option = (ListBoxItem?)minutes.ContainerFromIndex(minutes.SelectedIndex);
            if (option is null || !option.IsSelected || !option.IsEffectivelyVisible ||
                option.Background is not ISolidColorBrush { Color.A: > 0 })
                throw new InvalidOperationException($"The selected minute has no visible fill ({theme.Key}, {scale}×).");

            minutes.SelectedIndex = 25;
            using var pending = Capture(window);
            var apply = window.GetVisualDescendants().OfType<AlderButton>().Single(button => button.Name == "ApplyTime");
            var center = apply.TranslatePoint(new Rect(apply.Bounds.Size).Center, window)!.Value;
            window.MouseDown(center, MouseButton.Left);
            window.MouseUp(center, MouseButton.Left);
            if (picker.IsPickerOpen || picker.Value != new TimeOnly(13, 25, 30))
                throw new InvalidOperationException("The time picker did not commit and close after confirmation.");
        }
        finally { window.Close(); }
    }

    private static void VerifyContextMenuScrollBar(ThemeVariant theme, double scale)
    {
        var branch = new AlderMenuItem { Header = "More actions" };
        var menu = new AlderContextMenu { Items = { branch } };
        for (int i = 0; i < 24; i++)
        {
            menu.Items.Add(CreateItem(i));
            branch.Items.Add(CreateItem(i));
        }

        var trigger = new AlderButton { Content = "Open menu", ContextMenu = menu };
        var window = Show(new StackPanel { Margin = new Thickness(28, 32), Children = { trigger } }, theme, scale);
        window.Width = 560;
        window.Height = 540;
        try
        {
            using var ready = Capture(window);
            menu.Open(trigger);
            using var rootOpen = Capture(window);
            var root = menu.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "Surface");
            VerifyEnds(root);
            ((AlderScrollViewer)root.Child!).ScrollToHome();
            using var rootStart = Capture(window);
            var popup = branch.GetVisualDescendants().OfType<Popup>().Single(part => part.Name == "PART_Popup");
            branch.IsSubMenuOpen = true;
            using var submenuOpen = Capture(window);
            VerifyEnds((Border)popup.Child!);
        }
        finally { window.Close(); }

        static AlderMenuItem CreateItem(int index) => new()
        {
            Header = $"Action {index}",
            InputGesture = new KeyGesture(Key.Enter, KeyModifiers.Control),
            ToggleType = MenuItemToggleType.CheckBox,
            IsChecked = true
        };

        void VerifyEnds(Border surface)
        {
            var scroll = surface.GetVisualChildren().OfType<AlderScrollViewer>().Single();
            var viewport = scroll.GetVisualDescendants().OfType<ScrollContentPresenter>()
                .Single(presenter => ReferenceEquals(presenter.TemplatedParent, scroll));
            var bar = scroll.GetVisualDescendants().OfType<ScrollBar>()
                .Single(part => part.Name == "PART_VerticalScrollBar" && ReferenceEquals(part.TemplatedParent, scroll));
            var thumb = bar.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "ThumbFill");
            foreach (bool atEnd in new[] { false, true })
            {
                if (atEnd) scroll.ScrollToEnd();
                else scroll.ScrollToHome();
                using var frame = Capture(window);
                if (!bar.IsVisible || scroll.ScrollBarMaximum.Y <= 0 ||
                    Math.Abs(scroll.Offset.Y - (atEnd ? scroll.ScrollBarMaximum.Y : 0)) > 1)
                    throw new InvalidOperationException("The Context Menu could not reach an end of its scroll range.");

                var bounds = BoundsInWindow(surface);
                var fill = BoundsInWindow(thumb);
                var viewportBounds = BoundsInWindow(viewport);
                int x = (int)(fill.Center.X * scale);
                int y = (int)(fill.Center.Y * scale);
                thumb.Opacity = 0;
                using var withoutThumb = Capture(window);
                thumb.Opacity = 1;

                var width = Enumerable.Range((int)Math.Floor(viewportBounds.Right * scale), (int)Math.Ceiling(22 * scale))
                    .Where(column => Changed(column, y)).ToArray();
                int firstRow = y;
                while (firstRow > 0 && Changed(x, firstRow - 1)) firstRow--;
                int lastRow = y;
                while (lastRow < frame.Height - 1 && Changed(x, lastRow + 1)) lastRow++;
                if (width.Length / scale is < 2 or > 4 || firstRow == lastRow ||
                    fill.Left - viewportBounds.Right < 4 || width[0] / scale < viewportBounds.Right + 3.5 ||
                    firstRow / scale < bounds.Top + 13 || lastRow / scale >= bounds.Bottom - 13)
                    throw new InvalidOperationException(
                        $"Context Menu thumb overlaps content, is too wide, or crosses an end inset ({theme.Key}, {scale}×, end={atEnd}). " +
                        $"Surface {bounds}, viewport {viewportBounds}, thumb {fill}, painted width {width.Length / scale:F1}, " +
                        $"first painted column {width.FirstOrDefault(-1)}, painted thumb rows {firstRow}–{lastRow}.");

                bool Changed(int column, int row) => Difference(frame.GetPixel(column, row), withoutThumb.GetPixel(column, row)) > 4;
            }
        }

        Rect BoundsInWindow(Control element) => new(element.TranslatePoint(default, window)!.Value, element.Bounds.Size);
    }

    private static void VerifyMenuHoverHandoff(ThemeVariant theme, double scale)
    {
        foreach (bool isContextMenu in new[] { false, true })
        {
            var first = new AlderMenuItem { Header = "Archive" };
            var second = new AlderMenuItem { Header = "Rename" };
            var anchor = new AlderButton { Content = "Actions", HorizontalAlignment = HorizontalAlignment.Left };
            var flyout = new AlderDropdownFlyout();
            var context = new AlderContextMenu();
            if (isContextMenu)
            {
                context.Items.Add(first);
                context.Items.Add(second);
                anchor.ContextMenu = context;
            }
            else
            {
                flyout.Items.Add(first);
                flyout.Items.Add(second);
                anchor.Flyout = flyout;
            }
            var window = Show(new StackPanel { Margin = new Thickness(36), Children = { anchor } }, theme, scale);
            try
            {
                using var initial = Capture(window);
                if (isContextMenu) context.Open(anchor);
                else flyout.ShowAt(anchor);
                using var open = Capture(window);
                double inset = first.Bounds.Width * .75;
                var sample1 = first.TranslatePoint(new Point(inset, first.Bounds.Height / 2), window)!.Value;
                var sample2 = second.TranslatePoint(new Point(inset, second.Bounds.Height / 2), window)!.Value;
                var edge = first.TranslatePoint(new Point(inset, first.Bounds.Height), window)!.Value;
                window.MouseMove(sample1);
                using var overFirst = Capture(window);
                var firstInk = Pixel(overFirst, sample1, scale);
                var secondRest = Pixel(overFirst, sample2, scale);
                if (Difference(firstInk, secondRest) < 5)
                    throw new InvalidOperationException("The menu must distinguish the hovered row.");
                for (int step = 0; step < 10; step++)
                {
                    window.MouseMove(edge + new Vector(0, step % 2 == 0 ? -.4 : .4));
                    using var boundary = Capture(window);
                    if (Difference(firstInk, Pixel(boundary, sample1, scale)) > 2 ||
                        Difference(secondRest, Pixel(boundary, sample2, scale)) > 2)
                        throw new InvalidOperationException($"The menu lost its hover at a row edge ({theme.Key}, {scale}×).");
                }
                window.MouseMove(sample2);
                using var overSecond = Capture(window);
                if (Difference(secondRest, Pixel(overSecond, sample1, scale)) > 2 ||
                    Difference(firstInk, Pixel(overSecond, sample2, scale)) > 2)
                    throw new InvalidOperationException("Menu hover must transfer once the pointer enters the next row.");
            }
            finally { window.Close(); }
        }
    }

    private static void VerifyMenuEntrance(ThemeVariant theme, double scale)
    {
        var header = new AlderMenuItem { Header = "File", Items = { new AlderMenuItem { Header = "Open" } } };
        var menu = new AlderMenu { Items = { header } };
        var window = Show(new StackPanel { Margin = new Thickness(24), Children = { menu } }, theme, scale);
        try
        {
            using var before = Capture(window);
            var popup = header.GetVisualDescendants().OfType<Popup>().Single(x => x.Name == "PART_Popup");
            var surface = (Border)popup.Child!;
            surface.Background = new SolidColorBrush(Color.Parse("#166B48"));

            AlderMotion.SetReduced(window, false);
            header.IsSubMenuOpen = true;
            using var entrance = Capture(window);
            var sample = surface.TranslatePoint(new Point(surface.Bounds.Width - 16, surface.Bounds.Height / 2), window)!.Value;
            var initial = Pixel(entrance, sample, scale);
            Thread.Sleep(140);
            using var settled = Capture(window);
            var final = Pixel(settled, sample, scale);
            if (final.Green <= final.Red + 40 || Difference(initial, final) < 16)
                throw new InvalidOperationException(
                    $"The menu did not visibly animate onto its final surface ({theme.Key}, {scale}×, sample {sample}, start {initial}, end {final}).");

            header.IsSubMenuOpen = false;
            using var after = Capture(window);
            if (popup.IsOpen || Difference(Pixel(before, sample, scale), Pixel(after, sample, scale)) > 4)
                throw new InvalidOperationException($"The closed menu left a visible surface ({theme.Key}, {scale}×).");

            AlderMotion.SetReduced(window, true);
            header.IsSubMenuOpen = true;
            using var reduced = Capture(window);
            if (Difference(final, Pixel(reduced, sample, scale)) > 4)
                throw new InvalidOperationException($"Reduced motion did not show the final menu immediately ({theme.Key}, {scale}×).");
        }
        finally { window.Close(); }
    }

    private static void VerifyPickerChartAndMarkdownFocus(ThemeVariant theme, double scale)
    {
        var select = new AlderNativeSelect { Items = { "Default", "Dark" }, SelectedIndex = 0 };
        var chart = new AlderAreaChart { Width = 220, Height = 120 };
        var markdown = new AlderMarkdown { Markdown = "Selectable text", Width = 220, MinHeight = 40 };
        var code = new AlderCodeBlock { Code = "42", Width = 220 };
        var preview = new StackPanel { Spacing = 20, Margin = new Thickness(20), Children = { select, chart, markdown, code } };
        var window = Show(preview, theme, scale);
        try
        {
            using var rest = Capture(window);
            var trigger = select.GetVisualDescendants().OfType<Button>().Single(x => x.Name == "PART_Trigger");
            foreach (var target in new Control[] { trigger, chart, markdown, code })
            {
                if (!target.Focus(NavigationMethod.Tab))
                    throw new InvalidOperationException($"{target.GetType().Name} could not receive keyboard focus.");

                using var focused = Capture(window);
                CheckFocusInside(target, window, rest, focused, theme, scale);
            }
        }
        finally { window.Close(); }
    }

    private static void CheckFocusInside(Control target, Window window, SKBitmap rest, SKBitmap focused, ThemeVariant theme, double scale)
    {
        var middleX = target.Bounds.Width / 2;
        var samplesOutside = new[] { new Point(middleX, -3), new Point(1, -1), new Point(-1, target.Bounds.Height / 2) };
        var inside = target.TranslatePoint(new Point(middleX, 5), window)!.Value;
        var edge = target.TranslatePoint(new Point(middleX, 0.5), window)!.Value;
        if (Difference(Pixel(rest, edge, scale), Pixel(focused, edge, scale)) > 64)
            throw new InvalidOperationException($"{target.GetType().Name} painted a high-contrast focus edge ({theme.Key}, {scale}×).");
        foreach (var sample in samplesOutside)
        {
            var point = target.TranslatePoint(sample, window)!.Value;
            if (Difference(Pixel(rest, point, scale), Pixel(focused, point, scale)) > 2)
                throw new InvalidOperationException($"{target.GetType().Name} painted a focus outline outside the surface ({theme.Key}, {scale}×).");
        }

        if (Difference(Pixel(rest, inside, scale), Pixel(focused, inside, scale)) < 5)
            throw new InvalidOperationException($"{target.GetType().Name} lost its visible keyboard focus feedback ({theme.Key}, {scale}×).");
    }

    private static void VerifyFloatingTocScrollBar(ThemeVariant theme, double scale)
    {
        var entries = Enumerable.Range(1, 40).Select(i => new AlderTocEntry($"section-{i}", $"Section {i}")).ToArray();
        var toc = new AlderFloatingToc
        {
            Header = "Contents", ItemsSource = entries, TriggerMode = FloatingTocTriggerMode.Press,
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 8, 55)
        };
        var window = Show(new Grid { Children = { toc } }, theme, scale);
        window.Width = 350;
        window.Height = 286;
        try
        {
            using var ready = Capture(window);
            toc.IsOpen = true;
            using var opened = Capture(window);
            var frame = window.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "SurfaceChrome");
            var list = frame.GetVisualDescendants().OfType<AlderListBox>().Single();
            var scroll = list.GetVisualDescendants().OfType<ScrollViewer>().Single();
            var bar = scroll.GetVisualDescendants().OfType<ScrollBar>().Single(part => part.Orientation == Orientation.Vertical);
            VerifyPopupThumbPaint(window, frame, bar, theme, scale);

            var listBottom = scroll.TranslatePoint(new Point(0, scroll.Bounds.Height), frame)!.Value.Y;
            if (listBottom > frame.Bounds.Height - frame.Padding.Bottom + .5 ||
                list.ContainerFromIndex(entries.Length - 1) is not Control last ||
                last.TranslatePoint(new Point(0, last.Bounds.Height), scroll) is not { } lastBottom ||
                lastBottom.Y > scroll.Viewport.Height + .5)
                throw new InvalidOperationException($"Floating TOC did not fit its list and last entry inside the short popup ({theme.Key}, {scale}×).");
        }
        finally { window.Close(); }
    }

    private static void VerifyPickerPopupScrollBars(ThemeVariant theme, double scale)
    {
        var labels = Enumerable.Range(1, 40).Select(i => $"Option {i} with a long description").ToArray();
        foreach (var picker in new AlderPicker[] { new AlderComboBox(), new AlderComboBox { FlowDirection = FlowDirection.RightToLeft },
                     new AlderSelect { IsSearchEnabled = true }, new AlderCellSelect() })
        {
            picker.ItemsSource = labels;
            picker.Width = 208;
            picker.MaxDropDownHeight = 162;
            picker.HorizontalAlignment = HorizontalAlignment.Right;
            picker.VerticalAlignment = VerticalAlignment.Bottom;
            picker.Margin = new Thickness(0, 0, 8, 55);
            Verify(picker);
        }

        var grid = new AlderDataGrid { ShowFilterRow = true, ItemsSource = labels, Width = 270, Height = 145 };
        grid.Columns.Add(new AlderTableColumn
        {
            Header = "Choice", Key = "choice", FilterKind = DataGridFilterKind.Choice, FilterValueSelector = row => row,
            FilterOptions = labels.Select(label => new AlderDataGridFilterOption(label, label)).ToArray()
        });
        Verify(grid);

        void Verify(Control content)
        {
            var window = Show(new Grid { Children = { content } }, theme, scale);
            window.Width = 350;
            window.Height = 286;
            try
            {
                using var ready = Capture(window);
                var picker = content as AlderPicker ?? content.GetVisualDescendants().OfType<AlderSelect>().Single();
                picker.IsDropDownOpen = true;
                using var opened = Capture(window);
                var surface = window.GetVisualDescendants().OfType<Panel>().Single(part => part.Name == "AlderPopoverSurface");
                var frame = surface.Children.OfType<Border>().Single();
                var scroll = frame.GetVisualDescendants().OfType<ScrollViewer>().Single(part => part.Name == "PART_PickerScroll");
                var bar = scroll.GetVisualDescendants().OfType<ScrollBar>().Single(part => part.Orientation == Orientation.Vertical);
                var trackBounds = PopupPartBoundsInWindow(bar, window);
                var frameBounds = PopupPartBoundsInWindow(frame, window);
                if (trackBounds.Top < frameBounds.Top + 8 || trackBounds.Bottom > frameBounds.Bottom - 8)
                    throw new InvalidOperationException($"{content.GetType().Name} did not inset its popup scrollbar ({theme.Key}, {scale}×).");
                VerifySlimPopupThumb(bar, theme, scale);
                VerifyPopupThumbPaint(window, frame, bar, theme, scale);
                if (picker is AlderComboBox)
                {
                    scroll.ScrollToHome();
                    using var reset = Capture(window);
                    var thumb = bar.GetVisualDescendants().OfType<Thumb>().Single();
                    var start = thumb.TranslatePoint(new Point(1, thumb.Bounds.Height / 2), window)!.Value;
                    var end = start + new Vector(0, 24);
                    window.MouseMove(start);
                    window.MouseDown(start, MouseButton.Left);
                    window.MouseMove(end);
                    using var dragged = Capture(window);
                    window.MouseUp(end, MouseButton.Left);
                    if (scroll.Offset.Y <= 0 || picker.SelectedIndex != -1 || !picker.IsDropDownOpen)
                        throw new InvalidOperationException("Dragging outside the painted thumb must still scroll the ComboBox without selecting a row.");
                }
            }
            finally { window.Close(); }
        }
    }

    private static void VerifyFullBleedPopoverScrollBars(ThemeVariant theme, double scale)
    {
        var scroll = new AlderScrollViewer
        {
            Width = 208, Height = 162, Content = new Border { Width = 420, Height = 850 },
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto
        };
        var popover = new AlderPopover { Content = scroll, ContentPadding = default };
        var trigger = new AlderButton { Content = "Open", Flyout = popover };
        var window = Show(new StackPanel { Margin = new Thickness(36, 42), Children = { trigger } }, theme, scale);
        try
        {
            using var ready = Capture(window);
            popover.ShowAt(trigger);
            using var opened = Capture(window);
            var surface = window.GetVisualDescendants().OfType<Panel>().Single(part => part.Name == "AlderPopoverSurface");
            var frame = surface.Children.OfType<Border>().Single();
            foreach (var bar in scroll.GetVisualDescendants().OfType<ScrollBar>())
            {
                VerifySlimPopupThumb(bar, theme, scale);
                VerifyPopupThumbPaint(window, frame, bar, theme, scale);
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyPickerHighlightModes(ThemeVariant theme, double scale)
    {
        var items = Enumerable.Range(1, 36).Select(i => $"Choice {i}").ToArray();
        foreach (var picker in new AlderPicker[] { new AlderComboBox(), new AlderSelect { IsSearchEnabled = true },
                     new AlderAutocomplete(), new AlderInlineSelect() })
        {
            picker.Width = 214;
            picker.ItemsSource = items;
            picker.MaxDropDownHeight = 152;
            picker.HorizontalAlignment = HorizontalAlignment.Center;
            picker.VerticalAlignment = VerticalAlignment.Bottom;
            picker.Margin = new Thickness(0, 0, 0, 42);
            var window = Show(new Grid { Children = { picker } }, theme, scale);
            try
            {
                using var ready = Capture(window);
                picker.IsDropDownOpen = true;
                using var opened = Capture(window);
                var popup = window.GetVisualDescendants().OfType<Panel>().Single(part => part.Name == "AlderPopoverSurface");
                var list = popup.GetVisualDescendants().OfType<PickerList>().Single();
                var scroll = list.ScrollHost!;
                var viewport = scroll.GetVisualDescendants().OfType<ScrollContentPresenter>()
                    .Single(part => ReferenceEquals(part.TemplatedParent, scroll));
                var surface = ((ISolidColorBrush)popup.Children.OfType<Border>().Single().Background!).Color;
                var restColor = new SKColor(surface.R, surface.G, surface.B);
                var firstRow = (ListBoxItem)list.ContainerFromIndex(0)!;
                var row = (ListBoxItem)list.ContainerFromIndex(1)!;
                VerifyRowBoundary(firstRow, row);
                var pointer = PopupPartBoundsInWindow(row, window).Center;

                window.MouseMove(pointer);
                VerifyHighlighted(row, "pointer hover");
                picker.ItemsSource = items.Reverse().ToArray();
                using var replaced = Capture(window);
                row = (ListBoxItem)list.ContainerFromIndex(1)!;
                VerifyHighlighted(row, "updated options under a stationary pointer");
                MoveDown();
                VerifyHighlighted(KeyboardRow(), "keyboard takeover");
                pointer += new Vector(2, 0);
                window.MouseMove(pointer);
                VerifyHighlighted(row, "pointer takeover");

                var before = scroll.Offset.Y;
                for (int step = 0; step < 6; step++)
                {
                    window.MouseWheel(pointer, new Vector(0, -.14));
                    VerifyHighlighted(null, "wheel scrolling");
                }
                if (scroll.Offset.Y <= before)
                    throw new InvalidOperationException("The picker highlight test did not scroll the list.");

                var viewportBounds = PopupPartBoundsInWindow(viewport, window);
                var hoverAfterScroll = list.GetVisualDescendants().OfType<ListBoxItem>()
                    .First(item => PopupPartBoundsInWindow(item, window).Intersect(viewportBounds).Height >= 25);
                pointer = PopupPartBoundsInWindow(hoverAfterScroll, window).Intersect(viewportBounds).Center;
                window.MouseMove(pointer);
                VerifyHighlighted(null, "pointer movement during scroll");
                PumpFrames(220);
                VerifyHighlighted(hoverAfterScroll, "stationary pointer after scrolling");

                window.MouseWheel(pointer, new Vector(0, -.5));
                MoveDown();
                PumpFrames(220);
                VerifyHighlighted(KeyboardRow(), "keyboard during scrolling");
                if (picker.SelectedIndex != -1 || !picker.IsDropDownOpen)
                    throw new InvalidOperationException("Changing the popup highlight committed or dismissed the picker.");

                void MoveDown()
                {
                    window.KeyPressQwerty(PhysicalKey.ArrowDown, RawInputModifiers.None);
                    window.KeyReleaseQwerty(PhysicalKey.ArrowDown, RawInputModifiers.None);
                    using var key = Capture(window);
                }

                Control KeyboardRow() => list.ContainerFromIndex(list.SelectedIndex) ??
                    throw new InvalidOperationException("The picker did not bring its keyboard item into view.");

                void VerifyRowBoundary(ListBoxItem first, ListBoxItem next)
                {
                    var firstBounds = PopupPartBoundsInWindow(first, window);
                    var nextBounds = PopupPartBoundsInWindow(next, window);
                    double x = firstBounds.Left + 4;
                    double edge = firstBounds.Bottom;
                    window.MouseMove(new Point(x, edge - 4));
                    VerifyHighlighted(first, "entering a rounded row near its edge");
                    foreach (double offset in new[] { -.6, .3, -.2, .5 })
                    {
                        window.MouseMove(new Point(x, edge + offset));
                        VerifyHighlighted(first, "pointer jitter at the outgoing row edge");
                    }
                    bool keepsHover = picker is AlderSelect or AlderAutocomplete;
                    window.MouseMove(new Point(x, edge + 1.4));
                    VerifyHighlighted(keepsHover ? first : null, "crossing the gap after the outgoing row");
                    window.MouseMove(new Point(x, edge - .2));
                    VerifyHighlighted(keepsHover ? first : null, "small movement back to the outgoing edge");
                    window.MouseMove(new Point(x, nextBounds.Top + 4));
                    VerifyHighlighted(next, "entering the adjacent row");
                    window.MouseMove(new Point(x, edge - 3));
                    VerifyHighlighted(first, "deliberately returning to the previous row");
                }

                void VerifyHighlighted(Control? expected, string phase)
                {
                    using var frame = Capture(window);
                    var visible = PopupPartBoundsInWindow(viewport, window);
                    var highlighted = list.GetVisualDescendants().OfType<Border>().Where(part => part.Name == "OptionSurface")
                        .Where(part =>
                        {
                            var bounds = PopupPartBoundsInWindow(part, window).Intersect(visible);
                            if (bounds.Height < 6) return false;
                            var point = new Point(bounds.Left + .68 * bounds.Width, bounds.Center.Y);
                            return Difference(Pixel(frame, point, scale), restColor) > 6;
                        }).Select(part => part.FindAncestorOfType<ListBoxItem>()).ToArray();
                    if (expected is null ? highlighted.Length != 0 : highlighted.Length != 1 || highlighted[0] != expected)
                        throw new InvalidOperationException($"{picker.GetType().Name} painted an incorrect highlight during {phase} ({theme.Key}, {scale}×).");
                }
            }
            finally { window.Close(); }
        }
    }

    private static void VerifyPopupThumbPaint(Window window, Border frame, ScrollBar bar, ThemeVariant theme, double scale)
    {
        if (!bar.IsVisible || bar.Maximum <= bar.Minimum)
            throw new InvalidOperationException($"Expected a scrollable {bar.Orientation} bar ({theme.Key}, {scale}×).");

        VerifyPopupScrollBarGutter(window, bar);
        var thumb = bar.GetVisualDescendants().OfType<Thumb>().Single();
        foreach (double offset in new[] { bar.Minimum, bar.Maximum })
        {
            bar.SetCurrentValue(RangeBase.ValueProperty, offset);
            using var visible = Capture(window);
            var surface = PopupPartBoundsInWindow(frame, window);
            var outline = new RoundedRect(surface, frame.CornerRadius).Inflate(.7, .7);
            var bounds = PopupPartBoundsInWindow(thumb, window);
            thumb.Opacity = 0;
            using var hidden = Capture(window);
            thumb.Opacity = 1;

            int left = Math.Max(0, (int)Math.Floor(bounds.Left * scale));
            int top = Math.Max(0, (int)Math.Floor(bounds.Top * scale));
            int right = Math.Min(visible.Width, (int)Math.Ceiling(bounds.Right * scale));
            int bottom = Math.Min(visible.Height, (int)Math.Ceiling(bounds.Bottom * scale));
            bool painted = false;
            for (int y = top; y < bottom; y++)
            for (int x = left; x < right; x++)
            {
                if (Difference(visible.GetPixel(x, y), hidden.GetPixel(x, y)) <= 7) continue;
                painted = true;
                if (!outline.ContainsExclusive(new Point((x + .5) / scale, (y + .5) / scale)))
                    throw new InvalidOperationException($"A {bar.Orientation} scrollbar painted outside its popup ({theme.Key}, {scale}×, offset {offset}). Surface {surface}, thumb {bounds}, pixel {x}, {y}.");
            }
            if (!painted)
                throw new InvalidOperationException($"A {bar.Orientation} scrollbar thumb was hidden ({theme.Key}, {scale}×, offset {offset}).");
        }
    }

    private static void VerifySlimPopupThumb(ScrollBar bar, ThemeVariant theme, double scale)
    {
        var fill = bar.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "ThumbFill");
        bool vertical = bar.Orientation == Orientation.Vertical;
        double hitSize = vertical ? bar.Bounds.Width : bar.Bounds.Height;
        double fillSize = vertical ? fill.Bounds.Width : fill.Bounds.Height;
        if (Math.Abs(hitSize - 10) > 1 || Math.Abs(fillSize - 4) > 1)
            throw new InvalidOperationException($"The popup scrollbar should paint a slim thumb in a 10 DIP track ({theme.Key}, {scale}×).");
    }

    private static void VerifyPopupScrollBarGutter(Window window, ScrollBar bar)
    {
        var scroll = (ScrollViewer)bar.TemplatedParent!;
        var viewport = scroll.GetVisualDescendants().OfType<ScrollContentPresenter>()
            .Single(part => ReferenceEquals(part.TemplatedParent, scroll));
        var overlap = PopupPartBoundsInWindow(viewport, window).Intersect(PopupPartBoundsInWindow(bar, window));
        if (overlap.Width > .5 && overlap.Height > .5)
            throw new InvalidOperationException($"A {bar.Orientation} popup scrollbar covered its content viewport.");
    }

    private static Rect PopupPartBoundsInWindow(Control control, Window window)
    {
        var top = control.TranslatePoint(default, window)!.Value;
        var bottom = control.TranslatePoint(new Point(control.Bounds.Width, control.Bounds.Height), window)!.Value;
        return new Rect(top, bottom).Normalize();
    }

    private static void VerifyInlineSelectScrollBar(ThemeVariant theme, double scale)
    {
        var select = new AlderInlineSelect
        {
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
            DropDownWidth = 140, MaxDropDownHeight = 132, SelectedIndex = 0,
            ItemsSource = Enumerable.Range(1, 16).Select(i => $"Option {i}").ToArray()
        };
        var window = Show(select, theme, scale);
        try
        {
            select.IsDropDownOpen = true;
            using var frame = Capture(window);
            var surface = window.GetVisualDescendants().OfType<Panel>().Single(x => x.Name == "AlderPopoverSurface");
            var scroll = surface.GetVisualDescendants().OfType<ScrollViewer>().Single(x => x.Name == "PART_PickerScroll");
            var content = scroll.GetVisualDescendants().OfType<ScrollContentPresenter>().Single(x => x.Name == "PART_ContentPresenter");
            var bar = scroll.GetVisualDescendants().OfType<ScrollBar>().Single(x => x.Orientation == Orientation.Vertical);
            if (!bar.IsVisible || bar.Bounds.Width > 8)
                throw new InvalidOperationException($"Inline Select scrollbar layout is incorrect ({theme.Key}, {scale}×): " +
                    $"content width {content.Bounds.Width} of {scroll.Bounds.Width}, scrollbar width {bar.Bounds.Width}, visible {bar.IsVisible}.");
            VerifyPopupScrollBarGutter(window, bar);

            var viewportTop = content.TranslatePoint(default, surface)!.Value.Y;
            if (viewportTop < 8 || surface.Bounds.Height - viewportTop - content.Bounds.Height < 8)
                throw new InvalidOperationException($"Inline Select did not inset the scrolling content from its corners ({theme.Key}, {scale}×).");

            var origin = surface.TranslatePoint(default, window)!.Value;
            var leftCorner = Pixel(frame, origin + new Vector(5, 4), scale);
            var rightCorner = Pixel(frame, origin + new Vector(surface.Bounds.Width - 5, 4), scale);
            if (scroll.Extent.Height <= scroll.Viewport.Height || Difference(leftCorner, rightCorner) > 9)
                throw new InvalidOperationException($"Inline Select painted its scrollbar through the rounded corner ({theme.Key}, {scale}×).");

            var thumb = bar.GetVisualDescendants().OfType<Thumb>().Single();
            var start = thumb.TranslatePoint(new Rect(thumb.Bounds.Size).Center, window)!.Value;
            var endOfDrag = start + new Vector(0, 36);
            window.MouseMove(start);
            window.MouseDown(start, MouseButton.Left);
            window.MouseMove(endOfDrag);
            using var dragged = Capture(window);
            window.MouseUp(endOfDrag, MouseButton.Left);
            if (scroll.Offset.Y <= 0 || !select.IsDropDownOpen || select.SelectedIndex != 0)
                throw new InvalidOperationException($"Dragging the Inline Select scrollbar did not scroll independently of selection ({theme.Key}, {scale}×).");

            scroll.Offset = new Vector(0, scroll.Extent.Height);
            using var end = Capture(window);
            var bottomY = surface.Bounds.Height - 5;
            var bottomLeft = Pixel(end, origin + new Vector(5, bottomY), scale);
            var bottomRight = Pixel(end, origin + new Vector(surface.Bounds.Width - 5, bottomY), scale);
            if (scroll.Offset.Y <= 0 || Difference(bottomLeft, bottomRight) > 9)
                throw new InvalidOperationException($"Inline Select overflowed the lower corner or could not be scrolled ({theme.Key}, {scale}×).");

            var list = surface.GetVisualDescendants().OfType<ListBox>().Single();
            if (list.ContainerFromIndex(list.ItemCount - 1) is not Control last ||
                last.TranslatePoint(new Point(0, last.Bounds.Height), content) is not { } bottom ||
                bottom.Y > content.Bounds.Height + 0.5)
                throw new InvalidOperationException($"The last Inline Select option did not scroll fully into view ({theme.Key}, {scale}×).");
        }
        finally { window.Close(); }
    }

    private static void VerifyAgendaCorners(ThemeVariant theme, double scale)
    {
        var agenda = new AlderAgenda
        {
            Height = 380,
            Margin = new Thickness(16),
            DisplayDate = new DateOnly(2026, 1, 14),
            BorderBrush = Brushes.Magenta,
            BorderThickness = new Thickness(3)
        };
        var window = Show(new AlderScrollViewer { Content = agenda }, theme, scale);
        try
        {
            foreach (var view in new[] { AlderCalendarView.Day, AlderCalendarView.Week, AlderCalendarView.Month })
            {
                agenda.View = view;
                using var frame = Capture(window);
                var origin = agenda.TranslatePoint(default, window)!.Value;
                var backdrop = Pixel(frame, origin - new Vector(2, 2), scale);
                foreach (bool bottom in new[] { false, true })
                foreach (bool right in new[] { false, true })
                {
                    // The 14 DIP corner with a 3 DIP stroke crosses the diagonal at 5.25 DIP.
                    Point AtCorner(double inset) => origin + new Vector(
                        right ? agenda.Bounds.Width - inset : inset,
                        bottom ? agenda.Bounds.Height - inset : inset);
                    if (Difference(Pixel(frame, AtCorner(5.25), scale), SKColors.Magenta) > 24 ||
                        Difference(Pixel(frame, AtCorner(2), scale), backdrop) > 4)
                        throw new InvalidOperationException(
                            $"The Agenda corner outline is obscured or content overflows ({view}, {theme.Key}, {scale}×, bottom={bottom}, right={right}).");
                }
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyApprovalDismissIcon(ThemeVariant theme, double scale)
    {
        var model = new SmokeModel();
        var card = new AlderApprovalCard
        {
            Width = 240, Header = "How should users sign in?", DismissCommand = model.Activate
        };
        var window = Show(new Border { Padding = new Thickness(16), Child = card }, theme, scale);
        try
        {
            using var rest = Capture(window);
            var dismiss = card.GetVisualDescendants().OfType<AlderButton>().Single(button => button.Name == "Dismiss");
            var center = dismiss.TranslatePoint(new Rect(dismiss.Bounds.Size).Center, window)!.Value;
            var restingInk = VerifyInk(rest);
            dismiss.FontSize = 24;
            using var largerFont = Capture(window);
            if (VerifyInk(largerFont) != restingInk)
                throw new InvalidOperationException($"The Approval Card dismiss icon moved when the font size changed ({theme.Key}, {scale}×).");

            window.MouseMove(center);
            using var hover = Capture(window);
            VerifyInk(hover);

            window.MouseDown(center, MouseButton.Left);
            window.MouseUp(center, MouseButton.Left);
            if (model.Activations != 1) throw new InvalidOperationException("The Approval Card dismiss button did not execute on click.");

            PixelRect VerifyInk(SKBitmap frame)
            {
                var background = Pixel(frame, center + new Vector(-8, 0), scale);
                int left = frame.Width, top = frame.Height, right = -1, bottom = -1;
                for (int y = (int)((center.Y - 7) * scale); y < (center.Y + 7) * scale; y++)
                for (int x = (int)((center.X - 7) * scale); x < (center.X + 7) * scale; x++)
                {
                    var pixelCenter = new Point((x + .5) / scale, (y + .5) / scale);
                    if (((Vector)(pixelCenter - center)).SquaredLength > 81 || Difference(frame.GetPixel(x, y), background) < 30) continue;
                    left = Math.Min(left, x);
                    right = Math.Max(right, x);
                    top = Math.Min(top, y);
                    bottom = Math.Max(bottom, y);
                }

                if ((right - left + 1) / scale < 7 || (bottom - top + 1) / scale < 7 ||
                    Math.Abs((left + right + 1) / (2 * scale) - center.X) > .75 ||
                    Math.Abs((top + bottom + 1) / (2 * scale) - center.Y) > .75)
                    throw new InvalidOperationException($"The Approval Card dismiss icon is clipped or off-center ({theme.Key}, {scale}×).");
                return new PixelRect(left, top, right - left + 1, bottom - top + 1);
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyRequiredFieldFeedback(ThemeVariant theme, double scale)
    {
        var select = new AlderSelect { IsRequired = true, Label = "Selection", ErrorText = "Choose a value" };
        var number = new AlderNumberField { IsRequired = true, Value = null };
        var anchor = new AlderButton { Content = "Save" };
        var fields = new StackPanel { Spacing = 12, Margin = new Thickness(16), Children = { select, number, anchor } };
        var form = new AlderForm { Content = fields, SubmitCommand = new SmokeModel().Activate };
        var window = Show(form, theme, scale);
        try
        {
            anchor.Focus();
            using var initial = Capture(window);
            if (form.TrySubmit()) throw new InvalidOperationException("Empty required fields accepted submission.");
            anchor.Focus();
            using var required = Capture(window);
            form.ResetValidation();
            using var reset = Capture(window);
            select.IsInvalid = true;
            number.IsInvalid = true;
            using var explicitErrors = Capture(window);
            if (!required.GetPixelSpan().SequenceEqual(explicitErrors.GetPixelSpan()) ||
                !initial.GetPixelSpan().SequenceEqual(reset.GetPixelSpan()) ||
                initial.GetPixelSpan().SequenceEqual(required.GetPixelSpan()))
                throw new InvalidOperationException($"Required feedback differs from explicit errors or failed to reset ({theme.Key}, {scale}×).");
        }
        finally { window.Close(); }
    }

    private static Window Show(Control content, ThemeVariant theme, double scale)
    {
        var window = new AlderTestWindow
        {
            Width = 390, Height = 410, Content = content, RequestedThemeVariant = theme,
            Background = theme == ThemeVariant.Light ? Brushes.WhiteSmoke : new SolidColorBrush(Color.Parse("#060607"))
        };
        AlderMotion.SetReduced(window, true);
        window.Show();
        window.SetRenderScaling(scale);
        return window;
    }

    private static SKBitmap CaptureVisual(Control control, double scale)
    {
        var size = PixelSize.FromSize(control.Bounds.Size, scale);
        using var bitmap = new RenderTargetBitmap(size, new Vector(96 * scale, 96 * scale));
        bitmap.Render(control);
        using var png = new MemoryStream();
        bitmap.Save(png, PngBitmapEncoderOptions.Default);
        return SKBitmap.Decode(png.ToArray());
    }

    private static SKBitmap Capture(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
        using var image = window.CaptureRenderedFrame()!;
        using var png = new MemoryStream();
        image.Save(png, PngBitmapEncoderOptions.Default);
        return SKBitmap.Decode(png.ToArray());
    }

    private static SKColor Pixel(SKBitmap frame, Point p, double scale) =>
        frame.GetPixel((int)(p.X * scale), (int)(p.Y * scale));

    private static int Difference(SKColor a, SKColor b) =>
        Math.Max(Math.Abs(a.Red - b.Red), Math.Max(Math.Abs(a.Green - b.Green), Math.Abs(a.Blue - b.Blue)));

    private static bool IsAccent(SKColor pixel) => pixel.Blue > 160 && pixel.Blue - pixel.Red > 90 && pixel.Green - pixel.Red > 35;
}
