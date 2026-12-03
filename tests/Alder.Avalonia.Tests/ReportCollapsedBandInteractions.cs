using System.Text.Json.Nodes;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Xunit;

namespace Alder.Avalonia.Tests;

public class ReportCollapsedBandInteractions
{
    [AvaloniaFact]
    public void ATableOutsideAThinBandCannotGenerateInvisiblePagesOrBeSelected()
    {
        var table = new ReportElement(Guid.NewGuid(), ReportElementKind.Table, ReportBand.Header,
            "Detail", .12, .19, .6, .12) { Value = "Lines", Columns = [new("Name", "Name")] };
        var template = new AlderReportDocument { Elements = [table] };
        var thin = template.WithEdge(ReportBandEdge.HeaderBottom, template.EdgeMm(ReportBandEdge.HeaderTop) + 1);
        Assert.False(thin.IsBandCollapsed(ReportBand.Header));
        Assert.True(thin.NeedsBandClip(ReportBand.Header));
        var canvas = new ReportCanvas { Selected = table.Id };
        var data = new JsonObject { ["Lines"] = new JsonArray(1, 2, 3, 4, 5, 6) };
        canvas.SetDocument(thin, data);
        var window = new AlderTestWindow { Width = 1180, Height = 850, Content = canvas };
        try
        {
            window.Show(); window.UpdateLayout();
            var p = canvas.TranslatePoint(canvas.OnScreen(table).Center, window)!.Value;
            window.MouseMove(p); window.MouseDown(p, MouseButton.Left); window.MouseUp(p, MouseButton.Left);
            Assert.Null(canvas.Selected);
            canvas.Preview = true;
            Assert.Equal(1, canvas.PageCount);
            Assert.Equal((0, 0, false), canvas.TablePage(table));
            canvas.SetDocument(template, data);
            Assert.True(canvas.PageCount > 1);
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(0, false)]
    [InlineData(1, false)]
    [InlineData(2, false)]
    [InlineData(3, false)]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(3, true)]
    public void EitherEdgeCanCloseAndReopenAPopulatedBand(int edgeIndex, bool reopenOnPaper)
    {
        var edge = (ReportBandEdge)edgeIndex;
        var mate = (ReportBandEdge)(edgeIndex ^ 1);
        var band = edgeIndex < 2 ? ReportBand.Header : ReportBand.Footer;
        var table = new ReportElement(Guid.NewGuid(), ReportElementKind.Table, band, "Lines",
            .1, band == ReportBand.Header ? .13 : .75, .65, .11)
        { Value = "Lines", Columns = [new("Name", "Name")] };
        var document = new AlderReportDocument { BandEdges = new(.07, .32, .67, .93), Elements = [table] };
        var rows = new JsonArray(Enumerable.Range(0, 27).Select(i => (JsonNode?)JsonValue.Create(i)).ToArray());
        var data = new JsonObject { ["Lines"] = rows };
        var canvas = new ReportCanvas { Selected = table.Id };
        canvas.SetDocument(document, data);
        canvas.PageLayoutChanged += updated => canvas.SetDocument(updated, data);
        var window = new AlderTestWindow { Width = 1180, Height = 850, Content = canvas };
        try
        {
            window.Show(); window.UpdateLayout(); canvas.SetZoom(.8);
            var oldCenter = canvas.OnScreen(table).Center;
            int originalPages = canvas.PageCount;
            Assert.True(originalPages > 1);
            canvas.Page = originalPages - 1;
            var from = canvas.BandHandle(edge);
            var target = canvas.BandHandle(mate);
            double closeDirection = Math.Sign(target.Y - from.Y);
            Drag(from, new(from.X, target.Y + closeDirection * 4));
            Assert.True(canvas.Document.IsBandCollapsed(band));
            Assert.Equal(1, canvas.PageCount);
            Assert.Equal(0, canvas.Page);
            Assert.Equal((0, 0, false), canvas.TablePage(table));
            Assert.Equal(table.Id, Assert.Single(canvas.Document.Elements).Id);

            var former = InWindow(oldCenter);
            window.MouseMove(former); window.MouseDown(former, MouseButton.Left); window.MouseUp(former, MouseButton.Left);
            Assert.Null(canvas.Selected);
            canvas.Preview = true;
            Assert.Equal(1, canvas.PageCount);
            Drag(canvas.BandHandle(edge), from);
            Assert.True(canvas.Document.IsBandCollapsed(band));
            canvas.Preview = false;
            canvas.SetZoom(null); // Drop the hand-tool pan performed in preview.
            canvas.SetZoom(.8);

            var closed = canvas.BandHandle(edge);
            var other = canvas.BandHandle(mate);
            Assert.Equal(closed.Y, other.Y, 7);
            Assert.True(Math.Abs(closed.X - other.X) >= 18);
            double startX = reopenOnPaper ? Math.Max(closed.X, other.X) + 190 : closed.X;
            Drag(new(startX, closed.Y), new(startX, from.Y));
            Assert.False(canvas.Document.IsBandCollapsed(band));
            Assert.Equal(document.EdgeMm(edge), canvas.Document.EdgeMm(edge), 1);
            Assert.Equal(document.EdgeMm(mate), canvas.Document.EdgeMm(mate), 7);
            Assert.Equal(originalPages, canvas.PageCount);

            Point InWindow(Point p) => canvas.TranslatePoint(p, window)!.Value;
            void Drag(Point a, Point b)
            {
                a = InWindow(a); b = InWindow(b);
                window.MouseMove(a); window.MouseDown(a, MouseButton.Left);
                window.MouseMove(b, RawInputModifiers.LeftMouseButton); window.MouseUp(b, MouseButton.Left);
                Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
            }
        }
        finally { window.Close(); }
    }
}
