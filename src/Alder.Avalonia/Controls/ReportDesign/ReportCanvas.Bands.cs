using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

internal sealed partial class ReportCanvas
{
    private const double BandRail = 44;
    private double LeftRail => Preview ? Ruler : Ruler + BandRail;
    private static readonly Pen BandLine = new(Brush.Parse("#93A6B5"), 1, new DashStyle([4, 4], 0));
    private static readonly Pen ActiveBandLine = new(Selection, 1, new DashStyle([5, 3], 0));
    private static readonly Pen MarginLine = new(Brush.Parse("#8294A4"), 1, new DashStyle([2, 3], 0));
    private static readonly Cursor BandCursor = new(StandardCursorType.SizeNorthSouth);
    private static readonly ReportBandEdge[] BandEdges = Enum.GetValues<ReportBandEdge>();
    private static readonly ReportBand[] Bands = [ReportBand.Header, ReportBand.Body, ReportBand.Footer];
    private ReportBandEdge? focusedBand, hoveredBand;
    private bool sharedPaperGuide;
    private IPointer? bandPointer;
    private double grabOffsetMm;
    private AlderReportDocument? bandDraft;
    private bool showMarginGuides;
    internal bool ShowMarginGuides
    {
        get => showMarginGuides;
        set { if (showMarginGuides != value) { showMarginGuides = value; InvalidateVisual(); } }
    }
    internal event Action<AlderReportDocument>? PageLayoutChanged;

    private double BandY(ReportBandEdge edge) => Origin.Y + Document.EdgeMm(edge) * Mm * Zoom;

    // Keep close or coincident edges individually reachable across the ruler, including at low zoom.
    private Rect BandGrip(ReportBandEdge edge)
    {
        int first = (int)edge, last = first;
        while (first > 0 && BandY(BandEdges[first]) - BandY(BandEdges[first - 1]) < 14) first--;
        while (last + 1 < BandEdges.Length && BandY(BandEdges[last + 1]) - BandY(BandEdges[last]) < 14) last++;
        double lane = BandRail / (last - first + 1);
        double center = Ruler + lane * ((int)edge - first + .5);
        double width = Math.Min(20, lane - 3);
        return new(center - width / 2, BandY(edge) - 4, width, 8);
    }

    internal Point BandHandle(ReportBandEdge edge) => BandGrip(edge).Center;

    private Rect BandClip(ReportBand band)
    {
        var b = Document.GetBandBoundsMm(band);
        return new(0, b.Y * Mm, Paper.Width, b.Height * Mm);
    }

    private DrawingContext.PushedState? PushBandClip(DrawingContext context, ReportBand band) =>
        Document.NeedsBandClip(band) ? context.PushClip(BandClip(band)) : null;

    private bool BandContainsPoint(ReportBand band, Point screen)
    {
        if (Document.IsBandCollapsed(band)) return false;
        if (!Document.NeedsBandClip(band)) return true;
        var clip = BandClip(band);
        double y = (screen.Y - Origin.Y) / Zoom;
        return y >= clip.Top && y <= clip.Bottom;
    }

    private void DrawBandGuides(DrawingContext c)
    {
        var surface = ThemeBrush("AlderSurface", Brushes.White);
        var secondary = ThemeBrush("AlderSurfaceSecondary", Brushes.WhiteSmoke);
        var muted = ThemeBrush("AlderMuted", Muted);
        var border = new Pen(ThemeBrush("AlderBorder", Hair));
        c.FillRectangle(surface, new Rect(Ruler, 0, BandRail, Bounds.Height));
        c.DrawLine(border, new(LeftRail, 0), new(LeftRail, Bounds.Height));
        Label(c, Translate("Bands"), Ruler + 4, 4, 10, muted);
        using var clip = c.PushClip(new Rect(Ruler, Ruler, Bounds.Width - Ruler, Bounds.Height - Ruler));
        foreach (var band in Bands)
        {
            var rect = Document.GetBandBoundsMm(band);
            var top = Origin.Y + rect.Y * Mm * Zoom;
            var height = rect.Height * Mm * Zoom;
            c.FillRectangle(band == ReportBand.Body ? surface : secondary, new Rect(Ruler + 1, top, BandRail - 1, height));
            if (height >= 20)
            {
                using var labelClip = c.PushClip(new Rect(Ruler + 1, top, BandRail - 2, height));
                Label(c, Translate(band.ToString()), Ruler + 4, top + height / 2 - 7, 11, muted, true);
            }
        }
        var p = Printable;
        double left = Origin.X + p.X * Zoom, paperRight = Origin.X + Paper.Width * Zoom;
        if (ShowMarginGuides)
        {
            using var paperClip = c.PushClip(new Rect(LeftRail, Ruler, Bounds.Width - LeftRail, Bounds.Height - Ruler));
            var top = Origin.Y + p.Y * Zoom;
            c.DrawRectangle(null, MarginLine, new Rect(left, top, p.Width * Zoom, p.Height * Zoom));
        }
        var activeEdge = hoveredBand ?? (IsFocused ? focusedBand : null);
        foreach (var edge in BandEdges)
        {
            var rect = BandGrip(edge);
            var point = rect.Center;
            if (point.Y < Ruler - 6 || point.Y > Bounds.Height + 6) continue;
            var active = activeEdge == edge;
            if (active || activeEdge is not { } other || Math.Abs(BandY(other) - point.Y) > 1)
                c.DrawLine(active ? ActiveBandLine : BandLine, new(LeftRail, point.Y), new(Math.Max(LeftRail, paperRight), point.Y));
            c.DrawRectangle(surface, new Pen(active ? Selection : muted), rect, 3, 3);
            var grip = new Pen(active ? Selection : muted);
            var inset = Math.Min(5, rect.Width / 4);
            c.DrawLine(grip, new(point.X - inset, point.Y - 1), new(point.X + inset, point.Y - 1));
            c.DrawLine(grip, new(point.X - inset, point.Y + 1), new(point.X + inset, point.Y + 1));
            if (active)
            {
                var label = Document.EdgeMm(edge).ToString("0.#", CultureInfo.CurrentCulture) + " mm";
                c.DrawRectangle(surface, border, new Rect(LeftRail + 5, point.Y - 20, 64, 18), 4, 4);
                Label(c, label, LeftRail + 10, point.Y - 19, 11, muted);
            }
        }
    }

    private ReportBandEdge? HitBand(Point point)
    {
        if (Preview || Hand || point.X < Ruler || point.Y < Ruler || point.X > Bounds.Width || point.Y > Bounds.Height) return null;
        if (point.X > LeftRail && point.X > Origin.X + Paper.Width * Zoom) return null;
        // Leave a node's explicit corner handle accessible when its bounds touch a guide.
        if (point.X > LeftRail && Selected is { } id && Document.Elements.FirstOrDefault(n => n.Id == id) is { } node
            && BandContainsPoint(node.Band, point))
        {
            var b = OnScreen(node);
            if ((Math.Abs(point.X - b.X) < 7 || Math.Abs(point.X - b.Right) < 7) &&
                (Math.Abs(point.Y - b.Y) < 7 || Math.Abs(point.Y - b.Bottom) < 7)) return null;
        }
        bool onRail = point.X <= LeftRail;
        double best = double.PositiveInfinity;
        ReportBandEdge? hit = null;
        foreach (var edge in BandEdges)
        {
            var handle = BandHandle(edge);
            var dy = point.Y - handle.Y;
            if (Math.Abs(dy) > (onRail ? 8 : 4)) continue;
            var dx = onRail ? point.X - handle.X : 0;
            var distance = dy * dy + dx * dx;
            if (distance < best) { best = distance; hit = edge; }
        }
        return hit;
    }

    private bool UpdateBandHover(Point point)
    {
        var hit = HitBand(point);
        if (hoveredBand != hit)
        {
            hoveredBand = hit;
            if (hit.HasValue) Cursor = BandCursor;
            else if (Cursor == BandCursor) Cursor = null;
            InvalidateVisual();
        }
        return hit.HasValue;
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (bandPointer is null && hoveredBand.HasValue) UpdateBandHover(new(-1, -1));
        if (tablePointer is null) ShowTableHover(null);
    }

    private bool TryPressBand(PointerPressedEventArgs e)
    {
        var point = e.GetPosition(this);
        if (HitBand(point) is not { } edge) return false;
        focusedEdge = null;
        focusedBand = hoveredBand = edge;
        var band = edge is ReportBandEdge.HeaderTop or ReportBandEdge.HeaderBottom ? ReportBand.Header : ReportBand.Footer;
        sharedPaperGuide = point.X > LeftRail && Document.IsBandCollapsed(band);
        grabOffsetMm = (point.Y - Origin.Y) / (Mm * Zoom) - Document.EdgeMm(edge);
        bandPointer = e.Pointer;
        e.Pointer.Capture(this);
        e.Handled = true;
        InvalidateVisual();
        return true;
    }

    private void UpdateBandDrag(Point point)
    {
        if (focusedBand is not { } edge) return;
        if (sharedPaperGuide)
        {
            var dy = point.Y - start.Y;
            if (Math.Abs(dy) < .5) return;
            var header = edge is ReportBandEdge.HeaderTop or ReportBandEdge.HeaderBottom;
            edge = header ? dy < 0 ? ReportBandEdge.HeaderTop : ReportBandEdge.HeaderBottom
                          : dy < 0 ? ReportBandEdge.FooterTop : ReportBandEdge.FooterBottom;
            focusedBand = hoveredBand = edge;
            sharedPaperGuide = false;
        }
        var position = Math.Round((point.Y - Origin.Y) / (Mm * Zoom) - grabOffsetMm, 1);
        // Every frame uses the original geometry. Cancel and a return to the starting edge are lossless.
        if (Math.Abs(position - storedDocument.EdgeMm(edge)) <= .05) bandDraft = storedDocument;
        else bandDraft = storedDocument.WithEdge(edge, position);
        InvalidateVisual();
    }

    private void CancelBandDrag()
    {
        var pointer = bandPointer;
        if (pointer is null) return;
        bandPointer = null;
        bandDraft = null;
        if (pointer.Captured == this) pointer.Capture(null);
        InvalidateVisual();
    }

    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        if (!Preview && !Hand && e.NavigationMethod == NavigationMethod.Tab)
            focusedBand = e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? ReportBandEdge.FooterBottom : ReportBandEdge.HeaderTop;
        InvalidateVisual();
    }

    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        CancelElementDrag();
        CancelBandDrag();
        CancelTableResize();
        focusedEdge = null;
        focusedBand = null;
        InvalidateVisual();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || Preview || Hand) return;
        if (e.Key == Key.Escape && CancelElementDrag()) { e.Handled = true; return; }
        if (TryHandleTableKey(e)) { focusedBand = null; e.Handled = true; return; }
        if (e.Key == Key.Escape && focusedBand.HasValue)
        {
            CancelBandDrag(); focusedBand = null; InvalidateVisual(); e.Handled = true;
            return;
        }
        if (focusedBand is not { } edge || e.KeyModifiers.HasFlag(KeyModifiers.Control) || e.KeyModifiers.HasFlag(KeyModifiers.Meta)) return;
        if (e.Key == Key.Tab)
        {
            var index = (int)edge + (e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? -1 : 1);
            if (index >= 0 && index < BandEdges.Length)
            {
                focusedBand = BandEdges[index]; InvalidateVisual(); e.Handled = true;
            }
            return;
        }
        if (e.Key is not (Key.Up or Key.Down or Key.Home or Key.End) || bandPointer is not null) return;
        var (min, max) = Document.EdgeLimitsMm(edge);
        double step = e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? 5 : 1;
        double mm = e.Key switch { Key.Home => min, Key.End => max, _ => Document.EdgeMm(edge) + (e.Key == Key.Up ? -step : step) };
        var result = Document.WithEdge(edge, mm);
        if (result != Document) PageLayoutChanged?.Invoke(result);
        e.Handled = true;
    }
}
