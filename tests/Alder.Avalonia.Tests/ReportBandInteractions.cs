using System.Text.Json;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public class ReportBandInteractions
{
    [Fact]
    public void LegacyMarginsAndElementGeometrySurviveLoadingAndDetachedEdgesRoundTrip()
    {
        const string legacy = """
            {"version":1,"paper":"A4","landscape":true,"marginMm":15,"elements":[
            {"id":"178fcaa5-97b7-4234-b712-15d6844c9281","kind":"Field","band":"Header","name":"Customer",
             "x":0.1,"y":0.12,"width":0.4,"height":0.1}]}
            """;
        var doc = AlderReportDocument.FromJson(legacy);
        Assert.Equal(new(15, 15, 15, 15), doc.EffectiveMargins);
        Assert.Equal(new Rect(15, 15, 267, 180), doc.PrintableMm);
        Assert.Equal(.12, doc.Elements[0].Y);
        Assert.Equal(new[] { 15d, 80, 170, 195 }, Enum.GetValues<ReportBandEdge>().Select(doc.EdgeMm));
        var shifted = doc.WithEdge(ReportBandEdge.HeaderTop, 20).WithEdge(ReportBandEdge.FooterBottom, 190)
            .WithMargins(new(9, 11, 22, 8));
        var restored = AlderReportDocument.FromJson(shifted.ToJson());
        Assert.Equal(new(9, 11, 22, 8), restored.EffectiveMargins);
        Assert.Equal(20, restored.EdgeMm(ReportBandEdge.HeaderTop), 6);
        Assert.Equal(190, restored.EdgeMm(ReportBandEdge.FooterBottom), 6);
        Assert.Equal(shifted.Elements[0], restored.Elements[0]);
        Assert.Equal(shifted.BandEdges, restored.BandEdges);
        Assert.Throws<JsonException>(() => AlderReportDocument.FromJson((doc with { Margins = new(150, 0, 150, 0) }).ToJson()));
        Assert.Throws<JsonException>(() => AlderReportDocument.FromJson((doc with { BandEdges = new(0, .8, .5, 1) }).ToJson()));
        var small = doc.WithMargins(new(120, 40, 60, 70)).WithPaper("A5", false);
        Assert.True(small.PrintableMm.Width >= 15 && small.PrintableMm.Height >= 15);
        Assert.Equal(small.ToJson(), AlderReportDocument.FromJson(small.ToJson()).ToJson());
    }

    [Fact]
    public void SideMarginsAnchorTheBarcodeAndPageNumberAndResizeTheFullTable()
    {
        var barcode = new ReportElement(Guid.NewGuid(), ReportElementKind.Barcode, ReportBand.Header, "Dispatch code", .8, .01, .2, .16);
        var page = new ReportElement(Guid.NewGuid(), ReportElementKind.PageNumber, ReportBand.Footer, "Page", .8, .94, .2, .06);
        var field = new ReportElement(Guid.NewGuid(), ReportElementKind.Field, ReportBand.Header, "Receiver", 0, .03, .44, .15);
        var table = new ReportElement(Guid.NewGuid(), ReportElementKind.Table, ReportBand.Body, "Detail", 0, .45, 1, .35)
        {
            Columns = [new("No", "Id", 1), new("Description", "Name", 2.5), new("Quantity", "Qty", .8)]
        };
        var line = new ReportElement(Guid.NewGuid(), ReportElementKind.Line, ReportBand.Footer, "Rule", 0, .9, 1, .005);
        var doc = new AlderReportDocument { Elements = [barcode, page, field, table, line] };
        var width = doc.PrintableMm.Width;
        var inset = doc.WithMargins(new(27, 15, 24, 15));
        var area = inset.PrintableMm;
        foreach (var index in new[] { 0, 1, 2 })
            Assert.Equal(doc.Elements[index].Width * width, inset.Elements[index].Width * area.Width, 7);
        Assert.Equal(1, inset.Elements[0].X + inset.Elements[0].Width, 7);
        Assert.Equal(1, inset.Elements[1].X + inset.Elements[1].Width, 7);
        Assert.Equal(0, inset.Elements[2].X);
        Assert.Equal(area.Width, inset.Elements[3].Width * area.Width, 7);
        Assert.Equal(area.Width, inset.Elements[4].Width * area.Width, 7);
        var narrow = doc.WithMargins(new(500, 15, 200, 15));
        var narrowest = table.Columns.Min(c => c.Weight) / table.Columns.Sum(c => c.Weight);
        Assert.True(narrow.PrintableMm.Width * narrowest >= 14 - 1e-7);
        Assert.True(narrow.Elements[2].X + narrow.Elements[2].Width <= narrow.Elements[0].X + 1e-7);
        Assert.Equal(narrow.ToJson(), AlderReportDocument.FromJson(narrow.ToJson()).ToJson());
    }

    [Fact]
    public void NarrowBandsAndExtremeInsetsRemainSerializableAcrossPaperChanges()
    {
        var small = new AlderReportDocument
        {
            Margins = new(130, 95, 140, 100),
            BandEdges = new(0, .001, .002, .003),
            Elements = [new(Guid.NewGuid(), ReportElementKind.Text, ReportBand.Body, "Small", .5, .001, .1, .001)]
        };
        Assert.Throws<JsonException>(() => AlderReportDocument.FromJson((small with { BandEdges = new(0, .4, .4001, 1) }).ToJson()));
        foreach (var m in new ReportPageMargins[] { new(0, 0, 0, 0), new(300, 200, 90, 250), new(5, 75, 37, 65) })
        {
            foreach (var paper in new[] { "A4", "A5", "Letter" })
            {
                var next = small.WithMargins(m).WithPaper(paper, false);
                foreach (var edge in Enum.GetValues<ReportBandEdge>())
                {
                    var (min, max) = next.EdgeLimitsMm(edge);
                    next = next.WithEdge(edge, min).WithEdge(edge, max);
                    Assert.Equal(next.ToJson(), AlderReportDocument.FromJson(next.ToJson()).ToJson());
                    Assert.All(next.Elements, item => Assert.True(item.Height >= .001 && item.Y + item.Height <= 1.000001));
                }
            }
        }
        var invalid = new AlderReportDocument { MarginMm = double.NaN, Margins = new(double.NaN, -8, 999, 230), BandEdges = new(0, .9, .1, 7) };
        var repaired = invalid.WithMargins(invalid.EffectiveMargins).WithPaper("A5", true);
        Assert.Equal(repaired.ToJson(), AlderReportDocument.FromJson(repaired.ToJson()).ToJson());
    }

    [AvaloniaFact]
    public void EachBandHandlePreviewsCommitsUndoesAndCancelsAtThePointer()
    {
        var doc = new AlderReportDocument
        {
            Elements = [
                new(Guid.NewGuid(), ReportElementKind.Text, ReportBand.Header, "Header", .05, .03, .4, .12),
                new(Guid.NewGuid(), ReportElementKind.Text, ReportBand.Body, "Body", .1, .5, .5, .12),
                new(Guid.NewGuid(), ReportElementKind.Text, ReportBand.Footer, "Footer", 0, .9, .5, .04)
            ]
        };
        var editor = new AlderReportDesign { Document = doc, EditorLanguage = "en-US" };
        var window = new AlderTestWindow { Width = 1460, Height = 940, Content = editor };
        try
        {
            window.Show(); Pump(window);
            var canvas = editor.GetVisualDescendants().OfType<ReportCanvas>().Single();
            canvas.SetZoom(.7);
            foreach (var edge in Enum.GetValues<ReportBandEdge>())
            {
                double direction = edge is ReportBandEdge.FooterBottom or ReportBandEdge.FooterTop ? -1 : 1;
                var p = canvas.TranslatePoint(canvas.BandHandle(edge), window)!.Value;
                var dest = p + new Point(0, direction * canvas.Zoom * 96 / 25.4 * 4);
                window.MouseMove(p); window.MouseDown(p, MouseButton.Left);
                window.MouseMove(dest, RawInputModifiers.LeftMouseButton);
                Assert.Same(doc, editor.Document);
                Assert.Equal(doc.EdgeMm(edge) + direction * 4, canvas.Document.EdgeMm(edge), 1);
                window.MouseUp(dest, MouseButton.Left); Pump(window);
                Assert.Equal(doc.EdgeMm(edge) + direction * 4, editor.Document.EdgeMm(edge), 1);
                foreach (var n in editor.Document.Elements)
                {
                    var band = editor.Document.GetBandBoundsMm(n.Band);
                    var printable = editor.Document.PrintableMm;
                    Assert.InRange(printable.Y + n.Y * printable.Height, band.Y - .0001, band.Bottom);
                    Assert.True(printable.Y + (n.Y + n.Height) * printable.Height <= band.Bottom + .0001);
                }
                Click("Undo"); Assert.Same(doc, editor.Document);
            }
            // The guide remains draggable inside the right paper margin, outside the printable area.
            var anchor = canvas.OnScreen(doc.Elements[0]);
            var printRight = anchor.X + (1 - doc.Elements[0].X) * doc.PrintableMm.Width * canvas.Zoom * 96 / 25.4;
            var marginPoint = new Point(printRight + 6 * canvas.Zoom * 96 / 25.4, canvas.BandHandle(ReportBandEdge.HeaderBottom).Y);
            var paperHandle = canvas.TranslatePoint(marginPoint, window)!.Value;
            window.MouseMove(paperHandle); window.MouseDown(paperHandle, MouseButton.Left);
            window.MouseMove(paperHandle + new Point(0, 10), RawInputModifiers.LeftMouseButton);
            window.MouseUp(paperHandle + new Point(0, 10), MouseButton.Left); Pump(window);
            Assert.True(editor.Document.EdgeMm(ReportBandEdge.HeaderBottom) > 80);
            Click("Undo"); Assert.Same(doc, editor.Document);
            var header = canvas.TranslatePoint(canvas.BandHandle(ReportBandEdge.HeaderBottom), window)!.Value;
            window.MouseMove(header); window.MouseDown(header, MouseButton.Left);
            window.MouseMove(header + new Point(0, 12), RawInputModifiers.LeftMouseButton);
            Key(PhysicalKey.Escape); window.MouseUp(header + new Point(0, 12), MouseButton.Left);
            Assert.Same(doc, editor.Document); Assert.Same(doc, canvas.Document);
            window.MouseMove(header); window.MouseDown(header, MouseButton.Left); window.MouseUp(header, MouseButton.Left);
            Key(PhysicalKey.ArrowDown, RawInputModifiers.Shift);
            Assert.Equal(85, editor.Document.EdgeMm(ReportBandEdge.HeaderBottom), 6);
            Click("Undo"); Assert.Same(doc, editor.Document);
            Click("Preview");
            var previewPoint = canvas.TranslatePoint(canvas.BandHandle(ReportBandEdge.HeaderBottom), window)!.Value;
            window.MouseDown(previewPoint, MouseButton.Left);
            window.MouseMove(previewPoint + new Point(0, 30), RawInputModifiers.LeftMouseButton);
            window.MouseUp(previewPoint + new Point(0, 30), MouseButton.Left);
            Assert.Same(doc, editor.Document);

            void Key(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None)
            {
                window.KeyPressQwerty(key, modifiers); window.KeyReleaseQwerty(key, modifiers); Pump(window);
            }
            void Click(string name)
            {
                var button = editor.GetVisualDescendants().OfType<AlderButton>()
                    .Single(b => AutomationProperties.GetName(b) == name && b.IsEffectivelyVisible);
                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); Pump(window);
            }
        }
        finally { window.Close(); }
    }

    private static void Pump(Window window)
    {
        Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick(1); Dispatcher.UIThread.RunJobs();
    }
}
