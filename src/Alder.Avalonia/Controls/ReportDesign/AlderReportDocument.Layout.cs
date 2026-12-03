using System.Text.Json.Serialization;
using Avalonia;

namespace Alder.Avalonia.Controls;

/// <summary>The four distances, in millimetres, between the paper edges and printable area.</summary>
public readonly record struct ReportPageMargins(double Left, double Top, double Right, double Bottom);

/// <summary>Header and footer boundaries measured from the top of the printable area, as fractions of its height.
/// The header and footer may each have zero height. The body occupies at least 0.001 (0.1%) of the printable height.</summary>
public sealed record ReportBandEdges(double HeaderTop, double HeaderBottom, double FooterTop, double FooterBottom)
{
    /// <summary>Default bands, corresponding to 15 / 80 / 170 / 195 mm on landscape A4 with 15 mm margins.</summary>
    public static ReportBandEdges Default { get; } = new(0, 65.0 / 180, 155.0 / 180, 1);

    internal double Get(ReportBandEdge edge) => edge switch
    {
        ReportBandEdge.HeaderTop => HeaderTop, ReportBandEdge.HeaderBottom => HeaderBottom,
        ReportBandEdge.FooterTop => FooterTop, _ => FooterBottom
    };

    internal ReportBandEdges Set(ReportBandEdge edge, double value) => edge switch
    {
        ReportBandEdge.HeaderTop => this with { HeaderTop = value },
        ReportBandEdge.HeaderBottom => this with { HeaderBottom = value },
        ReportBandEdge.FooterTop => this with { FooterTop = value },
        _ => this with { FooterBottom = value }
    };
}

// Only written for a clipped header/footer. Its nodes keep their uncompressed printable coordinates.
internal readonly record struct ReportBandContentFrame(double Top, double Bottom)
{
    internal bool IsValid => Top >= 0 && Bottom <= 1 && Bottom > Top;
}

internal enum ReportBandEdge { HeaderTop, HeaderBottom, FooterTop, FooterBottom }

public sealed partial record AlderReportDocument
{
    // Reserve space for the body on every supported paper size.
    private const double MinimumPrintMm = 15;
    private const double MinimumBandFraction = .001;
    private const double TableHeadingMm = 42 * 25.4 / 96;

    [JsonInclude, JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    internal ReportBandContentFrame? HeaderContentFrame { get; init; }

    [JsonInclude, JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    internal ReportBandContentFrame? FooterContentFrame { get; init; }

    internal bool IsBandCollapsed(ReportBand band) => band switch
    {
        ReportBand.Header => BandEdges.HeaderTop == BandEdges.HeaderBottom,
        ReportBand.Footer => BandEdges.FooterTop == BandEdges.FooterBottom,
        _ => false
    };

    internal bool NeedsBandClip(ReportBand band)
    {
        // Legacy templates have default edges and may place a node across its assigned band.
        // Explicitly narrowing a section should clip even in hand-authored JSON without a content frame.
        var defaults = ReportBandEdges.Default;
        return band switch
        {
            ReportBand.Header => HeaderContentFrame.HasValue ||
                BandEdges.HeaderBottom - BandEdges.HeaderTop < defaults.HeaderBottom - defaults.HeaderTop - 1e-12,
            ReportBand.Footer => FooterContentFrame.HasValue ||
                BandEdges.FooterBottom - BandEdges.FooterTop < defaults.FooterBottom - defaults.FooterTop - 1e-12,
            _ => false
        };
    }

    /// <summary>The resolved per-edge insets, including those supplied by legacy uniform-margin templates.</summary>
    [JsonIgnore]
    public ReportPageMargins EffectiveMargins => Margins ?? new(MarginMm, MarginMm, MarginMm, MarginMm);

    internal Rect PrintableMm
    {
        get
        {
            var m = EffectiveMargins;
            return new Rect(PageMm).Deflate(new Thickness(m.Left, m.Top, m.Right, m.Bottom));
        }
    }

    internal Rect GetBandBoundsMm(ReportBand band)
    {
        var p = PrintableMm;
        var edges = BandEdges;
        var (start, end) = band switch
        {
            ReportBand.Header => (edges.HeaderTop, edges.HeaderBottom),
            ReportBand.Footer => (edges.FooterTop, edges.FooterBottom),
            _ => (edges.HeaderBottom, edges.FooterTop)
        };
        return new(p.X, p.Y + start * p.Height, p.Width, (end - start) * p.Height);
    }

    // Legacy templates could assign an element to a band anywhere on the sheet. Leave that starting
    // position reachable, but prevent further movement away from its assigned band.
    internal (double Top, double Bottom) ElementBandLimits(ReportElement node)
    {
        var p = PrintableMm;
        var b = GetBandBoundsMm(node.Band);
        var heading = node.Kind == ReportElementKind.Table ? HeadingClearance(b.Height, p.Height) : 0;
        return (Math.Min(node.Y, (b.Y + heading - p.Y) / p.Height),
            Math.Max(node.Y + node.Height, (b.Bottom - p.Y) / p.Height));
    }

    private static double HeadingClearance(double bandHeight, double printableHeight) =>
        Math.Min(TableHeadingMm, Math.Min(bandHeight * .5, Math.Max(0, bandHeight - printableHeight * MinimumBandFraction)));

    internal double EdgeMm(ReportBandEdge edge) => PrintableMm.Y + BandEdges.Get(edge) * PrintableMm.Height;

    private static bool ValidEdges(ReportBandEdges? edges) =>
        edges is { } e && Within(e.HeaderTop, 0, 1) && Within(e.FooterBottom, 0, 1) &&
        e.HeaderBottom >= e.HeaderTop &&
        e.FooterTop - e.HeaderBottom >= MinimumBandFraction - 1e-12 &&
        e.FooterBottom >= e.FooterTop;

    private bool ValidMargins(ReportPageMargins m) =>
        Within(m.Left, 0, PageMm.Width) && Within(m.Right, 0, PageMm.Width) &&
        Within(m.Top, 0, PageMm.Height) && Within(m.Bottom, 0, PageMm.Height) &&
        m.Left + m.Right <= PageMm.Width - MinimumPrintMm + 1e-7 &&
        m.Top + m.Bottom <= PageMm.Height - MinimumPrintMm + 1e-7;

    private bool HasValidLayout() => ValidEdges(BandEdges) && ValidMargins(EffectiveMargins)
        && HeaderContentFrame is not { IsValid: false } && FooterContentFrame is not { IsValid: false };

    private AlderReportDocument ValidatedLayout()
    {
        var result = this;
        if (!Within(MarginMm, 0, 50)) result = result with { MarginMm = 15 };
        if (!ValidEdges(BandEdges)) result = result with { BandEdges = ReportBandEdges.Default };
        if (HeaderContentFrame is { IsValid: false }) result = result with { HeaderContentFrame = null };
        if (FooterContentFrame is { IsValid: false }) result = result with { FooterContentFrame = null };
        if (!result.ValidMargins(result.EffectiveMargins))
            result = result with { Margins = result.FitMargins(result.EffectiveMargins, result.PageMm, MinimumPrintMm) };
        return result;
    }

    private static (double Near, double Far) FitInsets(double near, double far, double capacity, double oldNear, double oldFar)
    {
        near = Math.Clamp(double.IsFinite(near) ? near : double.IsFinite(oldNear) ? oldNear : 0, 0, capacity);
        far = Math.Clamp(double.IsFinite(far) ? far : double.IsFinite(oldFar) ? oldFar : 0, 0, capacity);
        if (near + far <= capacity) return (near, far);
        if (near == oldNear) return (near, capacity - near);
        if (far == oldFar) return (capacity - far, far);
        near = capacity * near / (near + far);
        return (near, capacity - near);
    }

    private ReportPageMargins FitMargins(ReportPageMargins value, Size paper, double minimumHeight, double minimumWidth = MinimumPrintMm)
    {
        var old = EffectiveMargins;
        var (left, right) = FitInsets(value.Left, value.Right, paper.Width - minimumWidth, old.Left, old.Right);
        var (top, bottom) = FitInsets(value.Top, value.Bottom, paper.Height - minimumHeight, old.Top, old.Bottom);
        return new(left, top, right, bottom);
    }

    /// <summary>Changes paper size and orientation, fitting existing margins to the available paper.</summary>
    public AlderReportDocument WithPaper(string paper, bool landscape)
    {
        if (paper is not ("A4" or "A5" or "Letter")) throw new ArgumentOutOfRangeException(nameof(paper));
        var valid = ValidatedLayout();
        if (!ReferenceEquals(valid, this)) return valid.WithPaper(paper, landscape);
        if (Paper == paper && Landscape == landscape) return this;
        var result = this with { Paper = paper, Landscape = landscape };
        var margins = FitMargins(EffectiveMargins, result.PageMm, MinimumPrintMm);
        return margins == EffectiveMargins ? result : result with { Margins = margins };
    }

    /// <summary>Changes the printable area, keeping detached band edges in place where space permits.</summary>
    public AlderReportDocument WithMargins(ReportPageMargins margins)
    {
        var valid = ValidatedLayout();
        if (!ReferenceEquals(valid, this)) return valid.WithMargins(margins);
        var b = ContentHeightMm(ReportBand.Body, GetBandBoundsMm(ReportBand.Body).Height);
        var old = EffectiveMargins;
        var columns = margins.Left != old.Left || margins.Right != old.Right ? HorizontalSlots() : null;
        margins = FitMargins(margins, PageMm, Math.Max(MinimumPrintMm, b), columns is null ? MinimumPrintMm : MinimumWidthMm(columns));
        if (margins == EffectiveMargins) return this;
        var result = this with { Margins = margins };
        var p = result.PrintableMm;
        if (p.Y == PrintableMm.Y && p.Height == PrintableMm.Height) return ReflowWidth(result, columns);
        b = Math.Max(b, p.Height * MinimumBandFraction);
        double ht = Math.Clamp(BandEdges.HeaderTop == 0 ? p.Y : EdgeMm(ReportBandEdge.HeaderTop), p.Y, Math.Max(p.Y, p.Bottom - b));
        double fb = Math.Clamp(BandEdges.FooterBottom == 1 ? p.Bottom : EdgeMm(ReportBandEdge.FooterBottom), Math.Min(p.Bottom, ht + b), p.Bottom);
        double hb = IsBandCollapsed(ReportBand.Header) ? ht : Math.Clamp(EdgeMm(ReportBandEdge.HeaderBottom), ht, Math.Max(ht, fb - b));
        double ft = IsBandCollapsed(ReportBand.Footer) ? fb : Math.Clamp(EdgeMm(ReportBandEdge.FooterTop), Math.Min(fb, hb + b), fb);
        double Fraction(double mm) => Math.Clamp((mm - p.Y) / p.Height, 0, 1);
        return ReflowWidth(Reflow(result with { BandEdges = new(Fraction(ht), Fraction(hb), Fraction(ft), Fraction(fb)) }), columns);
    }

    // Midpoints of the original gaps partition each row into non-overlapping slots. A field can
    // use its share of the gap at narrower widths while retaining its size and alignment when it fits.
    private (double Left, double Right)[] HorizontalSlots()
    {
        var slots = new (double Left, double Right)[Elements.Length];
        for (int i = 0; i < Elements.Length; i++)
        {
            var item = Elements[i];
            double left = 0, right = 1;
            if (item.Kind is not (ReportElementKind.Table or ReportElementKind.Line))
            {
                foreach (var other in Elements)
                {
                    if (other.Band != item.Band || other.Kind == ReportElementKind.Line ||
                        other.Y >= item.Y + item.Height || other.Y + other.Height <= item.Y) continue;
                    double end = other.X + other.Width;
                    if (end <= item.X + 1e-9) left = Math.Max(left, (end + item.X) / 2);
                    if (other.X >= item.X + item.Width - 1e-9) right = Math.Min(right, (item.X + item.Width + other.X) / 2);
                }
            }
            slots[i] = (left, right);
        }
        return slots;
    }

    private double MinimumWidthMm((double Left, double Right)[] slots)
    {
        var oldWidth = PrintableMm.Width;
        double minimum = MinimumPrintMm;
        for (int i = 0; i < Elements.Length; i++)
        {
            var n = Elements[i];
            if (n.Kind == ReportElementKind.Line || IsBandCollapsed(n.Band)) continue;
            double preferredMinimum = n.Kind switch
            {
                // Reserve 14 mm for the narrowest column, including the cell's padding.
                ReportElementKind.Table when !n.Columns.IsDefaultOrEmpty => 14 * n.Columns.Sum(c => c.Weight) / n.Columns.Min(c => c.Weight),
                ReportElementKind.Barcode => 35,
                ReportElementKind.Field => 25,
                ReportElementKind.Text => 24,
                _ => 16
            };
            double span = n.Kind == ReportElementKind.Table ? n.Width : slots[i].Right - slots[i].Left;
            minimum = Math.Max(minimum, Math.Min(n.Width * oldWidth, preferredMinimum) / span);
        }
        return Math.Min(oldWidth, minimum);
    }

    private AlderReportDocument ReflowWidth(AlderReportDocument result, (double Left, double Right)[]? slots)
    {
        if (slots is null || result.PrintableMm.Width == PrintableMm.Width) return result;
        var elements = result.Elements.ToBuilder();
        double ratio = PrintableMm.Width / result.PrintableMm.Width;
        for (int i = 0; i < elements.Count; i++)
        {
            var n = elements[i];
            if (n.Kind is ReportElementKind.Table or ReportElementKind.Line) continue;
            var (left, right) = slots[i];
            double span = right - left;
            double room = Math.Max(0, span - n.Width);
            double anchor = room <= 1e-9 ? (n.AlignRight ? 1 : 0) : Math.Clamp((n.X - left) / room, 0, 1);
            double width = Math.Clamp(n.Width * ratio, .001, Math.Max(.001, span));
            double x = Math.Clamp(left + anchor * (span - width), 0, Math.Max(0, 1 - width));
            elements[i] = n with { X = x, Width = width };
        }
        return result with { Elements = elements.ToImmutable() };
    }

    // Keep each element large enough for the text or rows that already fit in its box.
    private double ContentHeightMm(ReportBand band, double height)
    {
        var minimum = Math.Min(3, height);
        var printableHeight = PrintableMm.Height;
        foreach (var node in Elements)
        {
            if (node.Band != band) continue;
            double reserve = node.Kind == ReportElementKind.Table ? Math.Min(TableHeadingMm, height * .5) : 0;
            double contentMm = node.Kind switch
            {
                ReportElementKind.Table => 24,
                ReportElementKind.Field => (25 + node.FontSize * 1.25) * 25.4 / 96,
                ReportElementKind.Barcode => Math.Min(12, node.Height * printableHeight),
                ReportElementKind.QrCode or ReportElementKind.Image => Math.Min(8, node.Height * printableHeight),
                ReportElementKind.Line => node.Value.Length == 0 ? .6 : 4,
                _ => (node.FontSize * 1.25 + (node.Caption.Length == 0 ? 0 : 20)) * 25.4 / 96
            };
            var needed = reserve + (height - reserve) * contentMm / (node.Height * printableHeight);
            minimum = Math.Max(minimum, Math.Min(height, needed));
        }
        return minimum;
    }

    internal (double Min, double Max) EdgeLimitsMm(ReportBandEdge edge)
    {
        var p = PrintableMm;
        double ht = EdgeMm(ReportBandEdge.HeaderTop), hb = EdgeMm(ReportBandEdge.HeaderBottom);
        double ft = EdgeMm(ReportBandEdge.FooterTop), fb = EdgeMm(ReportBandEdge.FooterBottom);
        return edge switch
        {
            ReportBandEdge.HeaderTop => (p.Y, hb),
            ReportBandEdge.HeaderBottom => (ht, ft - ContentHeightMm(ReportBand.Body, ft - hb)),
            ReportBandEdge.FooterTop => (hb + ContentHeightMm(ReportBand.Body, ft - hb), fb),
            _ => (ft, p.Bottom)
        };
    }

    internal AlderReportDocument WithEdge(ReportBandEdge edge, double mm)
    {
        if (!double.IsFinite(mm)) return this;
        var (min, max) = EdgeLimitsMm(edge);
        var p = PrintableMm;
        double position = Math.Clamp(mm, min, Math.Max(min, max));
        var opposite = edge switch
        {
            ReportBandEdge.HeaderTop => ReportBandEdge.HeaderBottom,
            ReportBandEdge.HeaderBottom => ReportBandEdge.HeaderTop,
            ReportBandEdge.FooterTop => ReportBandEdge.FooterBottom,
            _ => ReportBandEdge.FooterTop
        };
        double fraction = Math.Abs(position - EdgeMm(opposite)) <= 1e-9
            ? BandEdges.Get(opposite) : Math.Clamp((position - p.Y) / p.Height, 0, 1);
        if (fraction == BandEdges.Get(edge)) return this;
        return Reflow(this with { BandEdges = BandEdges.Set(edge, fraction) });
    }

    private ReportBandContentFrame SourceFrame(ReportBand band)
    {
        if (band == ReportBand.Header && HeaderContentFrame is { } header) return header;
        if (band == ReportBand.Footer && FooterContentFrame is { } footer) return footer;
        static ReportBandContentFrame Frame(ReportBand band, ReportBandEdges e) => band switch
        {
            ReportBand.Header => new(e.HeaderTop, e.HeaderBottom),
            ReportBand.Footer => new(e.FooterTop, e.FooterBottom),
            _ => new(e.HeaderBottom, e.FooterTop)
        };
        var current = Frame(band, BandEdges);
        // Hand-authored templates can narrow just the edges and keep full-size nodes. Interpret
        // those printable coordinates in the default frame if they could not have fit this section.
        if (IsBandCollapsed(band) || NeedsBandClip(band) && Elements.Any(n =>
            n.Band == band && n.Height > current.Bottom - current.Top + 1e-10))
            return Frame(band, ReportBandEdges.Default);
        return current;
    }

    private ReportBandContentFrame? FrameToKeep(ReportBand band, ReportBandContentFrame source, AlderReportDocument result)
    {
        if (!Elements.Any(n => n.Band == band)) return null;
        var current = result.GetBandBoundsMm(band);
        double sourceHeight = (source.Bottom - source.Top) * PrintableMm.Height;
        // A band can shrink past the point where its contents fit. Keep the original nodes for
        // clipping and reopening; this content threshold places no limit on the movable guide.
        if (current.Height < result.PrintableMm.Height * MinimumBandFraction ||
            current.Height + 1e-8 < ContentHeightMm(band, sourceHeight)) return source;
        return null;
    }

    private AlderReportDocument Reflow(AlderReportDocument result)
    {
        var previous = PrintableMm;
        var printable = result.PrintableMm;
        var header = SourceFrame(ReportBand.Header);
        var footer = SourceFrame(ReportBand.Footer);
        var body = SourceFrame(ReportBand.Body);
        var keepHeader = FrameToKeep(ReportBand.Header, header, result);
        var keepFooter = FrameToKeep(ReportBand.Footer, footer, result);
        var nodes = Elements.ToBuilder();
        for (var i = 0; i < nodes.Count; i++)
        {
            var node = nodes[i];
            if (node.Band == ReportBand.Header && keepHeader is not null || node.Band == ReportBand.Footer && keepFooter is not null) continue;
            var source = node.Band switch { ReportBand.Header => header, ReportBand.Footer => footer, _ => body };
            double sourceY = previous.Y + source.Top * previous.Height;
            double sourceHeight = (source.Bottom - source.Top) * previous.Height;
            var current = result.GetBandBoundsMm(node.Band);
            if (Math.Abs(sourceY - current.Y) < 1e-8 && Math.Abs(sourceHeight - current.Height) < 1e-8 &&
                previous.Y == printable.Y && previous.Height == printable.Height) continue;
            var heading = node.Kind == ReportElementKind.Table ? HeadingClearance(current.Height, printable.Height) : 0;
            var oldHeading = node.Kind == ReportElementKind.Table ? HeadingClearance(sourceHeight, previous.Height) : 0;
            var oldSpan = sourceHeight - oldHeading;
            var newSpan = current.Height - heading;
            double top = Math.Clamp((previous.Y + node.Y * previous.Height - sourceY - oldHeading) / oldSpan, 0, 1);
            double height = Math.Clamp(node.Height * previous.Height / oldSpan * newSpan / printable.Height, .001, Math.Max(.001, newSpan / printable.Height));
            double y = (current.Y + heading - printable.Y) / printable.Height + Math.Min(top * newSpan / printable.Height, newSpan / printable.Height - height);
            nodes[i] = node with { Y = Math.Clamp(y, 0, 1 - height), Height = height };
        }
        return result with { Elements = nodes.ToImmutable(), HeaderContentFrame = keepHeader, FooterContentFrame = keepFooter };
    }
}
