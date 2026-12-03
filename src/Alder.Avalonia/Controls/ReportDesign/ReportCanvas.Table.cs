using System.Globalization;
using Avalonia;
using Avalonia.Input;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

internal sealed partial class ReportCanvas
{
    private readonly record struct TableEdge(Guid Table, bool Column, int Slot);
    private readonly record struct TableDivider(TableEdge Edge, double Position, double Extent);

    private static readonly Cursor ColumnCursor = new(StandardCursorType.SizeWestEast);
    private static readonly Cursor RowCursor = new(StandardCursorType.SizeNorthSouth);
    private static readonly IBrush DividerInk = Brush.Parse("#5485AD");
    private static readonly IBrush ActiveDividerFill = Brush.Parse("#CFE8FF");
    private TableEdge? hoveredEdge, focusedEdge;
    private IPointer? tablePointer;
    private ReportElement? originalTable;
    private Point tableStart;

    private static double RowWeight(ReportElement table, int slot) =>
        slot < table.RowWeights.Length ? table.RowWeights[slot] : 1;

    // Preserve the legacy 43.6 DIP row size and always fit a heading and at least one record.
    private static double RowUnit(ReportElement table, Rect box) =>
        Math.Min(RowHeight, box.Height / (RowWeight(table, 0) + RowWeight(table, 1)));

    private bool TableIntersectsBand(ReportElement table)
    {
        if (Document.IsBandCollapsed(table.Band)) return false;
        if (!Document.NeedsBandClip(table.Band)) return true;
        var clip = BandClip(table.Band);
        var box = ElementBounds(table);
        return clip.Top < box.Bottom && box.Top < clip.Bottom;
    }

    private int Capacity(ReportElement table, bool first)
    {
        var box = ElementBounds(table);
        double remaining = box.Height / RowUnit(table, box) + .000001;
        if (first || table.RepeatHeader) remaining -= RowWeight(table, 0);
        int count = 0;
        for (int slot = 1; slot < table.RowWeights.Length; slot++)
        {
            var weight = table.RowWeights[slot];
            if (weight > remaining) return Math.Max(1, count);
            remaining -= weight;
            count++;
        }
        return Math.Max(1, count + (int)Math.Floor(remaining));
    }

    internal (int First, int Count, bool HasHeader) TablePage(ReportElement table)
    {
        if (!TableIntersectsBand(table)) return (0, 0, false);
        int capacity = Capacity(table, Page == 0);
        int first = Page == 0 ? 0 : Capacity(table, true) + (Page - 1) * capacity;
        int count = Math.Clamp((Rows(table)?.Count ?? 0) - first, 0, capacity);
        return (first, count, Page == 0 || count > 0 && table.RepeatHeader);
    }

    private IEnumerable<TableDivider> Dividers(ReportElement table, Rect box)
    {
        Rect? clip = Document.NeedsBandClip(table.Band) ? BandClip(table.Band) : null;
        bool showColumns = clip is null || box.Top <= clip.Value.Bottom &&
            box.Top + RowUnit(table, box) * RowWeight(table, 0) >= clip.Value.Top;
        double x = box.X;
        double widthUnit = box.Width / table.Columns.Sum(col => col.Weight);
        for (int i = 0; i + 1 < table.Columns.Length; i++)
        {
            var width = widthUnit * table.Columns[i].Weight;
            x += width;
            if (showColumns) yield return new(new(table.Id, true, i), x, width);
        }

        var page = TablePage(table);
        int count = page.Count;
        if (!Preview)
        {
            int capacity = Capacity(table, Page == 0);
            // Offer a bottom divider when a partially filled page has room for another row.
            if (count > 0) count = Math.Min(count + 1, capacity);
            else if (Page == 0) count = capacity;
        }
        var unit = RowUnit(table, box);
        double y = box.Y;
        for (int slot = page.HasHeader ? 0 : 1; slot < count; slot++)
        {
            double height = RowWeight(table, slot) * unit;
            y += height;
            if (clip is null || y >= clip.Value.Top && y <= clip.Value.Bottom)
                yield return new(new(table.Id, false, slot), y, height);
        }
    }

    private void DrawTableHandles(DrawingContext context, ReportElement table, Rect box)
    {
        var zoom = Zoom;
        foreach (var divider in Dividers(table, box))
        {
            bool highlighted = divider.Edge == (hoveredEdge ?? focusedEdge);
            var ink = highlighted ? Selection : DividerInk;
            var pen = new Pen(ink, 1 / zoom);
            var column = divider.Edge.Column;
            var p = divider.Position;
            var handle = column ? new Rect(p - 2.5 / zoom, box.Y - 5 / zoom, 5 / zoom, 10 / zoom)
                                : new Rect(box.X - 5 / zoom, p - 2.5 / zoom, 10 / zoom, 5 / zoom);
            if (column || highlighted)
            {
                var guide = new Pen(highlighted ? Selection : Hair, 1 / zoom, DashStyle.Dash);
                context.DrawLine(guide, column ? new(p, box.Y) : new(box.X, p), column ? new(p, box.Bottom) : new(box.Right, p));
            }
            context.DrawRectangle(highlighted ? ActiveDividerFill : Brushes.White, pen, handle, 2 / zoom, 2 / zoom);
            if (highlighted)
            {
                var label = (divider.Extent / Mm).ToString("0.#", CultureInfo.CurrentCulture) + " mm";
                var origin = new Point(Math.Clamp(column ? p + 5 / zoom : box.X + 9 / zoom, box.X, Math.Max(box.X, box.Right - 57 / zoom)),
                    column ? box.Y + 5 / zoom : Math.Max(box.Y, p - 20 / zoom));
                context.DrawRectangle(Brushes.White, pen, new Rect(origin, new Size(55 / zoom, 17 / zoom)), 4 / zoom, 4 / zoom);
                Label(context, label, origin.X + 4 / zoom, origin.Y + 1 / zoom, 10 / zoom, Ink);
            }
        }
    }

    private ReportElement? SelectedTable() => !Preview && !Hand
        ? Document.Elements.FirstOrDefault(node => node.Id == Selected && node.Kind == ReportElementKind.Table && TableIntersectsBand(node)) : null;

    private TableEdge? HitTableEdge(ReportElement table, Point screen)
    {
        if (screen.X < LeftRail || screen.Y < Ruler || !new Rect(Bounds.Size).Contains(screen) || !BandContainsPoint(table.Band, screen)) return null;
        var box = ElementBounds(table);
        var point = new Point((screen.X - Origin.X) / Zoom, (screen.Y - Origin.Y) / Zoom);
        var hit = 5 / Zoom;
        if (!box.Inflate(hit).Contains(point) ||
            (Math.Abs(point.X - box.X) <= hit || Math.Abs(point.X - box.Right) <= hit) &&
            (Math.Abs(point.Y - box.Y) <= hit || Math.Abs(point.Y - box.Bottom) <= hit))
            return null;
        foreach (var divider in Dividers(table, box))
        {
            if (divider.Edge.Column && Math.Abs(point.X - divider.Position) <= hit &&
                point.Y <= box.Y + Math.Max(hit, RowWeight(table, 0) * RowUnit(table, box))) return divider.Edge;
            if (!divider.Edge.Column && Math.Abs(point.Y - divider.Position) <= hit) return divider.Edge;
        }
        return null;
    }

    private bool TryStartTableResize(PointerPressedEventArgs e)
    {
        if (tablePointer is not null) return true;
        focusedEdge = null;
        if (SelectedTable() is not { } table || HitTableEdge(table, e.GetPosition(this)) is not { } edge) return false;
        tablePointer = e.Pointer;
        tableStart = e.GetPosition(this);
        originalTable = dragging = table;
        focusedEdge = edge;
        ShowTableHover(edge);
        e.Pointer.Capture(this);
        e.Handled = true;
        InvalidateVisual();
        return true;
    }

    private bool UpdateTablePointer(PointerEventArgs e)
    {
        if (tablePointer is null)
        {
            var table = dragging is null && !panning ? SelectedTable() : null;
            ShowTableHover(table is null ? null : HitTableEdge(table, e.GetPosition(this)));
            return false;
        }
        if (e.Pointer == tablePointer && originalTable is { } original && focusedEdge is { } edge)
        {
            var delta = e.GetPosition(this) - tableStart;
            dragging = AdjustTable(original, edge, (edge.Column ? delta.X : delta.Y) / Zoom);
            InvalidateVisual();
        }
        e.Handled = true;
        return true;
    }

    private void ShowTableHover(TableEdge? edge)
    {
        if (edge == hoveredEdge) return;
        hoveredEdge = edge;
        if (edge is { } handle) Cursor = handle.Column ? ColumnCursor : RowCursor;
        else if (Cursor == ColumnCursor || Cursor == RowCursor) Cursor = null;
        InvalidateVisual();
    }

    private ReportElement AdjustTable(ReportElement table, TableEdge edge, double delta)
    {
        if (Math.Abs(delta) < .000001) return table;
        var box = ElementBounds(table);
        int i = edge.Slot;
        var cols = table.Columns;
        double unit = edge.Column ? box.Width / cols.Sum(c => c.Weight) : RowUnit(table, box);
        double a = edge.Column ? cols[i].Weight : RowWeight(table, i);
        double b = edge.Column ? cols[i + 1].Weight : RowWeight(table, i + 1);
        double minimum = Math.Max(.01, Math.Min(24 / unit, (a + b) / 3));
        double amount = Math.Clamp(delta / unit, Math.Max(Math.Min(a, minimum) - a, b - 100),
            Math.Min(b - Math.Min(b, minimum), 100 - a));
        if (Math.Abs(amount) < .000001) return table;
        // A subtraction at the JSON boundary can otherwise produce 0.009999999999999998.
        double first = Math.Clamp(a + amount, .01, 100), second = Math.Clamp(b - amount, .01, 100);
        if (edge.Column)
            return table with { Columns = cols.SetItem(i, cols[i] with { Weight = first })
                .SetItem(i + 1, cols[i + 1] with { Weight = second }) };
        var weights = table.RowWeights.ToBuilder();
        while (weights.Count <= i + 1) weights.Add(1);
        weights[i] = first;
        weights[i + 1] = second;
        return table with { RowWeights = weights.ToImmutable() };
    }

    private bool FinishTableResize(PointerReleasedEventArgs e)
    {
        if (tablePointer is null) return false;
        if (tablePointer != e.Pointer) return true;
        UpdateTablePointer(e);
        var result = dragging;
        var original = originalTable;
        ClearTableResize(e.Pointer);
        e.Pointer.Capture(null);
        if (result is not null && result != original) Moved?.Invoke(result);
        e.Handled = true;
        return true;
    }

    private void ClearTableResize(IPointer pointer)
    {
        if (pointer != tablePointer) return;
        tablePointer = null;
        originalTable = dragging = null;
        ShowTableHover(null);
        InvalidateVisual();
    }

    private void CancelTableResize()
    {
        if (tablePointer is not { } pointer) return;
        focusedEdge = null;
        ClearTableResize(pointer);
        pointer.Capture(null);
    }

    private bool TryHandleTableKey(KeyEventArgs e)
    {
        if (e.Key == Key.Escape && (tablePointer is not null || focusedEdge is not null))
        {
            CancelTableResize();
            focusedEdge = null;
            ShowTableHover(null);
            InvalidateVisual();
            return true;
        }
        if (tablePointer is not null || SelectedTable() is not { } table ||
            (e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Meta | KeyModifiers.Alt)) != 0) return false;
        if (e.Key == Key.F6)
        {
            var edges = Dividers(table, ElementBounds(table)).Select(divider => divider.Edge).ToArray();
            if (edges.Length == 0) return false;
            int index = Array.FindIndex(edges, edge => edge == focusedEdge);
            if (index < 0)
                focusedEdge = e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? edges[^1] : edges[0];
            else
            {
                var step = e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? -1 : 1;
                focusedEdge = edges[(index + step + edges.Length) % edges.Length];
            }
            ShowTableHover(null);
            InvalidateVisual();
            return true;
        }
        if (focusedEdge is not { } active || active.Table != table.Id || !Dividers(table, ElementBounds(table)).Any(d => d.Edge == active))
            return false;
        int direction = (active.Column, e.Key) switch
        {
            (true, Key.Left) or (false, Key.Up) => -1,
            (true, Key.Right) or (false, Key.Down) => 1,
            _ => 0
        };
        if (direction == 0) return false;
        var updated = AdjustTable(table, active, direction * Mm * (e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? 5 : 1));
        if (updated != table) Moved?.Invoke(updated);
        return true;
    }
}
