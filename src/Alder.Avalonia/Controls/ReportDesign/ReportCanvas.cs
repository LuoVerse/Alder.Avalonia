using System.Globalization;
using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using ZXing;
using ZXing.Common;

namespace Alder.Avalonia.Controls;

internal sealed class ReportCanvas : Control
{
    private const double Mm = 96 / 25.4;
    private const double Ruler = 24;
    private const double RowHeight = 43.6;
    private static readonly IBrush Ink = Brush.Parse("#142C37"), Muted = Brush.Parse("#596772"),
        Hair = Brush.Parse("#D8E0E3"), TableHead = Brush.Parse("#EAF0F2"), Selection = Brush.Parse("#0485F7");
    private static readonly BoxShadows SheetShadow = BoxShadows.Parse("0 5 15 0 #25253140");
    private readonly Dictionary<(ReportElementKind Kind, string Value), BitMatrix?> codes = [];
    private readonly Dictionary<Guid, (string Data, Bitmap? Image)> images = [];
    private readonly Dictionary<(string Text, double Size, IBrush Color, bool Bold), FormattedText> textCache = [];
    private ReportElement? dragging;
    private Point start;
    private Vector pan, initialPan;
    private Point? insertion;
    private int corner = -1;
    private bool panning;
    private double? manualZoom;
    internal AlderReportDocument Document { get; private set; } = new();
    internal JsonObject? Data { get; private set; }
    internal Guid? Selected { get; set; }
    internal int Page { get; set; }
    internal bool Preview { get; set; }
    internal bool Hand { get; set; }
    internal event Action<Guid?>? SelectedChanged;
    internal event Action<ReportElement>? Moved;
    internal event Action? ZoomChanged;
    internal Func<string, string> Translate { get; set; } = key => key;

    internal ReportCanvas()
    {
        ClipToBounds = true;
        Focusable = true;
        SizeChanged += (_, _) => ZoomChanged?.Invoke();
        ActualThemeVariantChanged += (_, _) => InvalidateVisual();
    }

    internal void SetDocument(AlderReportDocument document, JsonObject? data)
    {
        Document = document;
        Data = data;
        foreach (var id in images.Keys.Where(id => !document.Elements.Any(n => n.Id == id && n.ImageData == images[id].Data)).ToArray())
        {
            images[id].Image?.Dispose();
            images.Remove(id);
        }
        codes.Clear();
        Page = Math.Clamp(Page, 0, PageCount - 1);
        InvalidateVisual();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        foreach (var image in images.Values) image.Image?.Dispose();
        images.Clear();
        textCache.Clear();
        codes.Clear();
        base.OnDetachedFromVisualTree(e);
    }

    private Size Paper => Document.PageMm * Mm;
    private Rect Printable => new Rect(Paper).Deflate(new Thickness(Document.MarginMm * Mm));
    private Rect ElementBounds(ReportElement node)
    {
        var p = Printable;
        return new(p.X + node.X * p.Width, p.Y + node.Y * p.Height, node.Width * p.Width, node.Height * p.Height);
    }

    private static double HeightPerRow(Rect box) => Math.Min(RowHeight, box.Height / 2);

    private int Capacity(ReportElement table, bool first)
    {
        var box = ElementBounds(table);
        return Math.Max(1, (int)Math.Floor(box.Height / HeightPerRow(box) + .000001) - (first || table.RepeatHeader ? 1 : 0));
    }

    private JsonArray? Rows(ReportElement table) => AlderReportDocument.Resolve(Data, table.Value) as JsonArray;
    private int TablePages(ReportElement table)
    {
        int more = Math.Max(0, (Rows(table)?.Count ?? 0) - Capacity(table, true));
        return 1 + (int)Math.Ceiling(more / (double)Capacity(table, false));
    }

    internal int PageCount => Document.Elements.Where(n => n.Kind == ReportElementKind.Table).Select(TablePages).DefaultIfEmpty(1).Max();
    internal double Zoom => manualZoom ?? Math.Clamp(Math.Min((Bounds.Width - Ruler) * .875 / Paper.Width,
        (Bounds.Height - Ruler) * .88 / Paper.Height), .05, 3);
    private Point Origin => new((Bounds.Width + Ruler - Paper.Width * Zoom) / 2 + pan.X,
        (Bounds.Height + Ruler - Paper.Height * Zoom) / 2 - Math.Min(14, Math.Max(0, (Bounds.Height - Ruler - Paper.Height * Zoom) / 4)) + pan.Y);
    internal Rect OnScreen(ReportElement node)
    {
        var r = ElementBounds(node);
        return new(Origin.X + r.X * Zoom, Origin.Y + r.Y * Zoom, r.Width * Zoom, r.Height * Zoom);
    }

    internal Point? RelativePoint(Point point)
    {
        var paperPoint = new Point((point.X - Origin.X) / Zoom, (point.Y - Origin.Y) / Zoom);
        var frame = Printable;
        if (Preview || !new Rect(Bounds.Size).Contains(point) || !frame.Contains(paperPoint)) return null;
        return new((paperPoint.X - frame.X) / frame.Width, (paperPoint.Y - frame.Y) / frame.Height);
    }

    internal void SetInsertionPoint(Point? value)
    {
        if (insertion == value) return;
        insertion = value;
        InvalidateVisual();
    }

    internal void SetZoom(double? value)
    {
        manualZoom = value is { } z ? Math.Clamp(z, .1, 3) : null;
        if (manualZoom is null) pan = default;
        ZoomChanged?.Invoke();
        InvalidateVisual();
    }

    private IBrush ThemeBrush(string name, IBrush fallback) => this.TryFindResource(name, ActualThemeVariant, out var value) && value is IBrush brush ? brush : fallback;

    public override void Render(DrawingContext c)
    {
        var size = Bounds.Size;
        if (size.Width <= Ruler || size.Height <= Ruler) return;
        var area = new Rect(size);
        var stage = ThemeBrush("AlderSurfaceSecondary", Brushes.Gainsboro);
        c.FillRectangle(stage, area);
        var origin = Origin;
        var zoom = Zoom;
        using (c.PushClip(new Rect(Ruler, Ruler, size.Width - Ruler, size.Height - Ruler)))
        using (c.PushTransform(Matrix.CreateScale(zoom, zoom) * Matrix.CreateTranslation(origin.X, origin.Y)))
        {
            var paper = new Rect(Paper);
            c.DrawRectangle(Brushes.White, null, new RoundedRect(paper), SheetShadow);
            using (c.PushClip(paper))
            {
                foreach (var node in Document.Elements) DrawElement(c, dragging?.Id == node.Id ? dragging : node);
                if (insertion is { } position)
                {
                    var frame = Printable;
                    var center = new Point(frame.X + frame.Width * position.X, frame.Y + frame.Height * position.Y);
                    var marker = new Pen(Selection, 2 / zoom);
                    c.DrawLine(marker, center - new Point(8 / zoom, 0), center + new Point(8 / zoom, 0));
                    c.DrawLine(marker, center - new Point(0, 8 / zoom), center + new Point(0, 8 / zoom));
                }
                if (!Preview && Document.Elements.FirstOrDefault(n => n.Id == Selected) is { } selected)
                {
                    var r = ElementBounds(dragging ?? selected);
                    var pen = new Pen(Selection, 1.5 / zoom);
                    c.DrawRectangle(null, pen, r);
                    foreach (var point in new[] { r.TopLeft, r.TopRight, r.BottomLeft, r.BottomRight })
                    {
                        var half = 3 / zoom;
                        c.DrawRectangle(Brushes.White, pen, new Rect(point.X - half, point.Y - half, 2 * half, 2 * half));
                    }
                }
            }
        }
        DrawRulers(c, area, origin, zoom);
    }

    private void DrawRulers(DrawingContext c, Rect bounds, Point origin, double zoom)
    {
        var surface = ThemeBrush("AlderSurface", Brushes.White);
        var muted = ThemeBrush("AlderMuted", Muted);
        var pen = new Pen(ThemeBrush("AlderBorder", Hair));
        c.FillRectangle(surface, new Rect(0, 0, bounds.Width, Ruler));
        c.FillRectangle(surface, new Rect(0, 0, Ruler, bounds.Height));
        c.DrawLine(pen, new(0, Ruler), new(bounds.Width, Ruler));
        c.DrawLine(pen, new(Ruler, 0), new(Ruler, bounds.Height));
        for (int axis = 0; axis < 2; axis++)
        {
            double anchor = axis == 0 ? origin.X : origin.Y;
            double edge = axis == 0 ? bounds.Width : bounds.Height;
            int step = zoom < .25 ? 20 : 5;
            int first = (int)Math.Ceiling((Ruler - anchor) / (zoom * Mm * step));
            for (int n = first; anchor + n * step * zoom * Mm < edge; n++)
            {
                double p = anchor + n * step * zoom * Mm;
                bool major = n % 5 == 0;
                int tick = major ? 7 : 3;
                if (axis == 0)
                {
                    c.DrawLine(pen, new(p, Ruler - tick), new(p, Ruler));
                    if (major) Label(c, numeric(n * step), p + 2, 1, 9, muted);
                }
                else
                {
                    c.DrawLine(pen, new(Ruler - tick, p), new(Ruler, p));
                    if (major)
                    {
                        using var rotate = c.PushTransform(Matrix.CreateRotation(-Math.PI / 2) * Matrix.CreateTranslation(1, p - 2));
                        Label(c, numeric(n * step), 0, 0, 9, muted);
                    }
                }
            }
        }
        c.FillRectangle(surface, new Rect(0, 0, Ruler - 1, Ruler - 1));
        Label(c, "mm", 3, 5, 10, muted);
        static string numeric(int value) => value.ToString(CultureInfo.InvariantCulture);
    }

    private void Label(DrawingContext c, string value, double x, double y, double font, IBrush color,
        bool bold = false, double width = double.PositiveInfinity, bool right = false)
    {
        if (value.Length == 0 || width <= 0) return;
        var key = (value, font, color, bold);
        if (!textCache.TryGetValue(key, out var text))
        {
            if (textCache.Count >= 384) textCache.Clear();
            text = new FormattedText(value, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                new Typeface(TextElement.GetFontFamily(this), weight: bold ? FontWeight.SemiBold : FontWeight.Normal), font, color);
            textCache[key] = text;
        }
        if (right && double.IsFinite(width)) x += Math.Max(0, width - text.Width);
        c.DrawText(text, new(x, y));
    }

    private void DrawElement(DrawingContext c, ReportElement n)
    {
        var r = ElementBounds(n);
        if (n.Kind == ReportElementKind.Table)
        {
            DrawTable(c, n, r);
            return;
        }
        using var clip = c.PushClip(r);
        var value = n.Kind is ReportElementKind.Field or ReportElementKind.QrCode or ReportElementKind.Barcode ? ValueAt(Data, n.Value) : "";
        switch (n.Kind)
        {
            case ReportElementKind.Text:
                Label(c, n.Value, r.X, r.Y, n.FontSize, Ink, n.Bold, r.Width, n.AlignRight);
                if (n.Caption.Length > 0) Label(c, n.Caption, r.X, r.Y + n.FontSize * 1.35, 15, Muted, true);
                break;
            case ReportElementKind.Field:
                Label(c, n.Name, r.X, r.Y, 15, Muted);
                Label(c, value, r.X, r.Y + 25, n.FontSize, Ink, n.Bold, r.Width, n.AlignRight);
                break;
            case ReportElementKind.Line:
                if (n.Value.Length > 0) Label(c, n.Value, r.X, r.Y, 16, Muted);
                double inset = n.Value.Length > 0 ? Math.Min(r.Width * .45, 65) : 0;
                c.DrawLine(new Pen(n.Bold ? Ink : Hair, n.Bold ? 2 : 1.5), new(r.X + inset, r.Center.Y), new(r.Right, r.Center.Y));
                break;
            case ReportElementKind.PageNumber:
                Label(c, string.Format(CultureInfo.CurrentCulture, Translate("PageFormat"), Page + 1, PageCount),
                    r.X, r.Y, n.FontSize, Ink, n.Bold, r.Width, n.AlignRight);
                break;
            case ReportElementKind.Barcode:
            case ReportElementKind.QrCode:
                DrawCode(c, n.Kind, value, r);
                break;
            case ReportElementKind.Image:
                if (n.ImageData is { Length: > 0 } bytes)
                {
                    if (!images.TryGetValue(n.Id, out var entry))
                    {
                        Bitmap? bitmap = null;
                        try
                        {
                            using var stream = new MemoryStream(Convert.FromBase64String(bytes));
                            bitmap = Bitmap.DecodeToWidth(stream, 1024);
                        }
                        catch (Exception ex) when (ex is System.FormatException or ArgumentException or InvalidOperationException or IOException) { }
                        images[n.Id] = entry = (bytes, bitmap);
                    }
                    if (entry.Image is { } image)
                    {
                        double scale = Math.Min(r.Width / image.Size.Width, r.Height / image.Size.Height);
                        c.DrawImage(image, new Rect(image.Size), r.CenterRect(new Rect(image.Size * scale)));
                        break;
                    }
                }
                if (!Preview) { c.DrawRectangle(null, new Pen(Hair), r); Label(c, n.Name, r.X + 6, r.Y + 4, 16, Muted); }
                break;
        }
    }

    private static string ValueAt(JsonNode? root, string path) =>
        AlderReportDocument.Resolve(root, path) is JsonValue value ? value.ToString() : "";

    private void DrawTable(DrawingContext c, ReportElement node, Rect box)
    {
        var rows = Rows(node);
        var first = Page == 0 ? 0 : Capacity(node, true) + (Page - 1) * Capacity(node, false);
        var count = Math.Clamp((rows?.Count ?? 0) - first, 0, Capacity(node, Page == 0));
        bool showCount = box.Width >= 250;
        using (c.PushClip(new Rect(box.X, box.Y - 42, showCount ? box.Width * .57 : box.Width, 42)))
            Label(c, node.Name, box.X, box.Y - 40, 24, Ink, true);
        if (showCount)
        {
            var countArea = new Rect(box.X + box.Width * .57, box.Y - 42, box.Width * .43, 42);
            using var clipCount = c.PushClip(countArea);
            Label(c, string.Format(CultureInfo.CurrentCulture, Translate("ItemsFormat"), count, rows?.Count ?? 0),
                countArea.X, box.Y - 34, 15, Muted, width: countArea.Width, right: true);
        }
        using var clip = c.PushClip(box);
        double y = box.Y;
        double rowHeight = HeightPerRow(box);
        var totalWeight = node.Columns.Sum(col => col.Weight);
        void Row(JsonNode? row, bool header)
        {
            if (header) c.FillRectangle(TableHead, new Rect(box.X, y, box.Width, rowHeight));
            var x = box.X;
            foreach (var col in node.Columns)
            {
                var width = box.Width * col.Weight / totalWeight;
                using (c.PushClip(new Rect(x, y, width, rowHeight)))
                    Label(c, header ? col.Label : ValueAt(row, col.Path),
                        x + 12, y + rowHeight * .2, Math.Min(node.FontSize, rowHeight * .58), Ink, header, Math.Max(1, width - 24), col == node.Columns[^1]);
                x += width;
            }
            y += rowHeight;
            c.DrawLine(new Pen(Hair), new(box.X, y), new(box.Right, y));
        }
        if (Page == 0 || node.RepeatHeader) Row(null, true);
        for (var i = 0; i < count; i++) Row(rows![first + i], false);
    }

    private void DrawCode(DrawingContext c, ReportElementKind kind, string value, Rect box)
    {
        if (value.Length == 0) return;
        bool qr = kind == ReportElementKind.QrCode;
        if (!codes.TryGetValue((kind, value), out var bits))
        {
            try
            {
                Writer writer = qr ? new ZXing.QrCode.QRCodeWriter() : new ZXing.OneD.Code128Writer();
                bits = writer.encode(value, qr ? BarcodeFormat.QR_CODE : BarcodeFormat.CODE_128, 0, 0,
                    new Dictionary<EncodeHintType, object> { { EncodeHintType.MARGIN, qr ? 4 : 12 } });
            }
            catch (Exception ex) when (ex is ArgumentException or WriterException) { bits = null; }
            codes[(kind, value)] = bits;
        }
        if (bits is null) return;
        var target = qr ? box.CenterRect(new Rect(0, 0, Math.Min(box.Width, box.Height), Math.Min(box.Width, box.Height))) :
            new Rect(box.X, box.Y, box.Width, Math.Max(1, box.Height - 25));
        double sx = target.Width / bits.Width, sy = target.Height / bits.Height;
        for (int y = 0; y < bits.Height; y++)
            for (int x = 0; x < bits.Width; x++)
            {
                if (!bits[x, y]) continue;
                int start = x;
                while (x + 1 < bits.Width && bits[x + 1, y]) x++;
                c.FillRectangle(Ink, new Rect(target.X + start * sx, target.Y + y * sy, (x - start + 1) * sx, sy));
            }
        if (!qr) Label(c, value, box.X, Math.Max(box.Y, box.Bottom - 22), 15, Ink, true, box.Width, true);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        Focus();
        start = e.GetPosition(this);
        if (Hand || Preview) { panning = true; initialPan = pan; }
        else
        {
            var hit = Document.Elements.Reverse().FirstOrDefault(n => OnScreen(n).Inflate(4).Contains(start));
            Selected = hit?.Id;
            SelectedChanged?.Invoke(Selected);
            if (hit is null) { InvalidateVisual(); return; }
            var r = OnScreen(hit);
            corner = Array.FindIndex(new[] { r.TopLeft, r.TopRight, r.BottomLeft, r.BottomRight }, p => ((Vector)(p - start)).Length <= 7);
            dragging = hit;
        }
        e.Pointer.Capture(this);
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        var delta = e.GetPosition(this) - start;
        if (panning) pan = initialPan + delta;
        else if (dragging is { } current && Document.Elements.FirstOrDefault(n => n.Id == current.Id) is { } initial)
        {
            var dx = delta.X / (Zoom * Printable.Width);
            var dy = delta.Y / (Zoom * Printable.Height);
            if (corner < 0)
                dragging = initial with { X = Math.Clamp(initial.X + dx, 0, Math.Max(0, 1 - initial.Width)), Y = Math.Clamp(initial.Y + dy, 0, Math.Max(0, 1 - initial.Height)) };
            else
            {
                bool left = corner % 2 == 0, top = corner < 2;
                double right = initial.X + initial.Width, bottom = initial.Y + initial.Height;
                double minW = Math.Min(.025, initial.Width), minH = Math.Min(.015, initial.Height);
                double x = left ? Math.Clamp(initial.X + dx, 0, right - minW) : initial.X;
                double y = top ? Math.Clamp(initial.Y + dy, 0, bottom - minH) : initial.Y;
                if (!left) right = Math.Clamp(right + dx, x + minW, 1);
                if (!top) bottom = Math.Clamp(bottom + dy, y + minH, 1);
                dragging = initial with { X = x, Y = y, Width = right - x, Height = bottom - y };
            }
        }
        else return;
        InvalidateVisual();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        var result = dragging;
        dragging = null;
        panning = false;
        e.Pointer.Capture(null);
        if (result is not null && Document.Elements.FirstOrDefault(n => n.Id == result.Id) != result) Moved?.Invoke(result);
        InvalidateVisual();
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        panning = false;
        dragging = null;
        InvalidateVisual();
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control) || e.KeyModifiers.HasFlag(KeyModifiers.Meta))
            SetZoom(Zoom * Math.Pow(1.12, e.Delta.Y));
        else { pan += new Vector(e.Delta.X * 32, e.Delta.Y * 32); InvalidateVisual(); }
        e.Handled = true;
    }
}
