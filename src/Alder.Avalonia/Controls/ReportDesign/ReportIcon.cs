using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

internal sealed class ReportIcon : Control
{
    private static readonly Dictionary<string, Geometry> Icons = [];
    private readonly Geometry geometry;
    private readonly IBrush? ink;

    internal ReportIcon(string name, double size = 17, IBrush? color = null)
    {
        if (!Icons.TryGetValue(name, out var cached))
            Icons[name] = cached = Geometry.Parse(PathFor(name));
        geometry = cached;
        Width = Height = size;
        ink = color;
        IsHitTestVisible = false;
        VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center;
    }

    public override void Render(DrawingContext context)
    {
        using var scale = context.PushTransform(Matrix.CreateScale(Bounds.Width / 24, Bounds.Height / 24));
        context.DrawGeometry(null, new Pen(ink ?? TextElement.GetForeground(this), 1.65, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), geometry);
    }

    private static string PathFor(string name) => name switch
    {
        "file" => "M6 3h8l5 5v12a1 1 0 0 1-1 1H6a1 1 0 0 1-1-1V4a1 1 0 0 1 1-1z M14 3v6h5",
        "new" => "M5 3h9l5 5v4 M14 3v6h5 M10 21H6a1 1 0 0 1-1-1V3 M17 14v7m-3.5-3.5h7",
        "folder" => "M3 7V5h6l2 2h9v3 M3 9h19l-3 10H4z",
        "undo" => "M9 4 4 9l5 5 M4.5 9h9a6.5 6.5 0 0 1 0 13",
        "redo" => "m15 4 5 5-5 5 M19.5 9h-9a6.5 6.5 0 0 0 0 13",
        "select" => "m4 3 6 17 3-7 7-3z",
        "hand" => "M7 12V7a1.4 1.4 0 0 1 2.8 0v4-6.8a1.4 1.4 0 0 1 2.8 0v6.8-5.4a1.4 1.4 0 0 1 2.8 0v6-3.5a1.4 1.4 0 0 1 2.8 0V15c0 4-2.6 6-6 6-2.3 0-3.5-1-5.2-3.1l-3.1-4.3c-1.1-1.7.5-3 2-1.9l2.5 2",
        "align" => "M4 3v18 M7 6h13v4H7z M7 14h8v4H7z",
        "layers" => "m12 3 9 5-9 5-9-5z M3 12l9 5 9-5 M3 16l9 5 9-5",
        "eye" => "M2 12s3.7-6.5 10-6.5S22 12 22 12s-3.7 6.5-10 6.5S2 12 2 12z M15 12a3 3 0 1 1-6 0 3 3 0 0 1 6 0z",
        "save" => "M4 3h13l4 4v13H3V4z M7 3v6h9V3 M7 20v-7h10v7",
        "chev" => "m6.5 9 5.5 5.5L17.5 9",
        "right" => "m9 6 6 6-6 6",
        "search" => "M16 10a6 6 0 1 1-12 0 6 6 0 0 1 12 0z M14.6 14.6l5.2 5.2",
        "text" => "M3 5h18 M12 5v15m-5 0h10",
        "image" => "M3 4h18v16H3z M3 17l6-6 4 4 3-3 5 5 M16.5 8a1.5 1.5 0 1 1-3 0 1.5 1.5 0 0 1 3 0z",
        "table" => "M3 4h18v16H3z M3 9h18 M9 9v11 M3 14h18",
        "rule" => "M5 18 19 4 M3 17h4v4H3z M17 2h4v4h-4z",
        "barcode" => "M3 4v16 M6 4v16 M10 4v16 M12 4v16 M16 4v16 M20 4v16",
        "qr" => "M3 3h7v7H3z M14 3h7v7h-7z M3 14h7v7H3z M14 14h3v4h4v3 M14 21v-1 M21 14v1",
        "page" => "M6 3h9l4 4v14H5V3z M14 3v5h5 M8 15h8 M10 12l-1 6m5-6-1 6",
        "field" => "M8 4H6c-2 0-2 2-2 3v3l-2 2 2 2v3c0 2 0 3 2 3h2 M16 4h2c2 0 2 2 2 3v3l2 2-2 2v3c0 2 0 3-2 3h-2",
        "section" => "M3 4h18v16H3z M3 9h18",
        "structure" => "M4 3h6v5H4z M14 10h6v4h-6z M14 17h6v4h-6z M7 8v11h7 M7 12h7",
        "panel" => "M3 4h18v16H3z M9 4v16",
        "settings" => "M3 7h6m5 0h7 M3 17h11m5 0h2 M13.5 7a2.5 2.5 0 1 1-5 0 2.5 2.5 0 0 1 5 0z M19 17a2.5 2.5 0 1 1-5 0 2.5 2.5 0 0 1 5 0z",
        "check" => "m5 12 4.5 4.5L19 7",
        "plus" => "M12 5v14 M5 12h14",
        "minus" => "M5 12h14",
        "fit" => "M3 9V3h6m6 0h6v6m0 6v6h-6m-6 0H3v-6",
        "landscape" => "M2 5h20v14H2z",
        "margins" => "M5 2h14q1 0 1 1v18q0 1-1 1H5q-1 0-1-1V3q0-1 1-1Z",
        "marginsMark" => "M7.5 8V6h2 M11 6h2m2 0h2v2m0 2v2m0 2v2m0 1v1h-2m-2 0h-2m-2 0h-2v-2m0-2v-2m0-2V9",
        "pageOrientation" => "M5 11V3h11v2 M3 8h18q1 0 1 1v11q0 1-1 1H3q-1 0-1-1V9q0-1 1-1Z",
        "pageOrientationMark" => "M7 14h10 M9.5 11.5 7 14l2.5 2.5m5-5L17 14l-2.5 2.5",
        "paperSize" => "M3.5 2.5h10l3.5 3.5v9.5H3.5z M13.5 2.5V6H17",
        "paperSizeMark" => "M4 20h13m-11-2-2 2 2 2m9-4 2 2-2 2M21 2.5v13m-1.6-11L21 2.5l1.6 2m-3.2 9 1.6 2 1.6-2",
        "portrait" => "M6 2h12v20H6z",
        "database" => "M20 6c0 2-3.5 3.5-8 3.5S4 8 4 6s3.5-3.5 8-3.5S20 4 20 6z M4 6v6c0 2 3.5 3.5 8 3.5s8-1.5 8-3.5V6 M4 12v6c0 2 3.5 3.5 8 3.5s8-1.5 8-3.5v-6",
        "grid" => "M3 3h7v7H3z M14 3h7v7h-7z M3 14h7v7H3z M14 14h7v7h-7z",
        "sign" => "m3 16 1.3-4 9.5-9.5 3 3-9.5 9.5z M2 21h20",
        "close" => "m6 6 12 12m0-12L6 18",
        "maximize" => "M5 5h14v14H5z",
        "box" => "m12 2 9 5v10l-9 5-9-5V7z M3 7l9 5 9-5 M12 12v10 M7.5 4.5l9 5",
        "grip" => "M9 7h.1M15 7h.1M9 12h.1M15 12h.1M9 17h.1M15 17h.1",
        "edit" => "m4 15 11-11 4 4L8 19l-5 1z M13 6l4 4",
        _ => throw new ArgumentOutOfRangeException(nameof(name))
    };
}
