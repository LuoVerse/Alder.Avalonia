using System.Text.Json;
using Alder.Avalonia.Controls;
using Xunit;

namespace Alder.Avalonia.Tests;

public class ReportCollapsedBandModelTests
{
    private static AlderReportDocument Sample() => new()
    {
        Elements =
        [
            new(Guid.NewGuid(), ReportElementKind.Field, ReportBand.Header, "Receiver", .05, .06, .5, .15),
            new(Guid.NewGuid(), ReportElementKind.Text, ReportBand.Header, "Label", .65, .22, .2, .07),
            new(Guid.NewGuid(), ReportElementKind.Table, ReportBand.Body, "Rows", 0, .45, 1, .35) { Columns = [new("Name", "Name")] },
            new(Guid.NewGuid(), ReportElementKind.Text, ReportBand.Footer, "Signature", .06, .89, .3, .04),
            new(Guid.NewGuid(), ReportElementKind.PageNumber, ReportBand.Footer, "Page", .75, .95, .25, .045)
        ]
    };

    [Fact]
    public void EachOutsideBandCanCloseFromEitherEdgeAndRestoreItsNodesAfterReload()
    {
        foreach (var (band, edge, opposite) in new[]
        {
            (ReportBand.Header, ReportBandEdge.HeaderTop, ReportBandEdge.HeaderBottom),
            (ReportBand.Header, ReportBandEdge.HeaderBottom, ReportBandEdge.HeaderTop),
            (ReportBand.Footer, ReportBandEdge.FooterTop, ReportBandEdge.FooterBottom),
            (ReportBand.Footer, ReportBandEdge.FooterBottom, ReportBandEdge.FooterTop)
        })
        {
            var original = Sample();
            double initial = original.EdgeMm(edge), end = original.EdgeMm(opposite);
            var thin = original.WithEdge(edge, end + Math.CopySign(.05, initial - end));
            Assert.False(thin.IsBandCollapsed(band));
            Assert.True(thin.NeedsBandClip(band));
            Assert.Equal(.05, thin.GetBandBoundsMm(band).Height, 8);
            var closed = thin.WithEdge(edge, end);
            Assert.True(closed.IsBandCollapsed(band));
            Assert.Equal(0, closed.GetBandBoundsMm(band).Height);
            Assert.Equal(original.Elements.Where(n => n.Band == band), closed.Elements.Where(n => n.Band == band));
            string saved = closed.ToJson();
            var loaded = AlderReportDocument.FromJson(saved);
            Assert.Equal(saved, loaded.ToJson());
            var open = loaded.WithEdge(edge, initial);
            Assert.False(open.NeedsBandClip(band));
            foreach (var node in original.Elements.Where(n => n.Band == band))
                Assert.Equal(node, open.Elements.Single(n => n.Id == node.Id));
            Assert.DoesNotContain("ContentFrame", open.ToJson());
        }
    }

    [Fact]
    public void ClosingBothBandsSurvivesMarginsPaperChangesAndReopening()
    {
        var original = Sample();
        var hidden = original.WithEdge(ReportBandEdge.HeaderBottom, -100)
            .WithEdge(ReportBandEdge.FooterTop, 500)
            .WithMargins(new(10, 28, 24, 22))
            .WithPaper("Letter", false)
            .WithMargins(new(17, 20, 19, 15));
        var loaded = AlderReportDocument.FromJson(hidden.ToJson());
        Assert.True(loaded.IsBandCollapsed(ReportBand.Header));
        Assert.True(loaded.IsBandCollapsed(ReportBand.Footer));
        Assert.Equal(20, loaded.EdgeMm(ReportBandEdge.HeaderBottom), 8);
        Assert.Equal(loaded.PageMm.Height - 15, loaded.EdgeMm(ReportBandEdge.FooterTop), 8);
        Assert.True(loaded.GetBandBoundsMm(ReportBand.Body).Height > 0);
        var area = loaded.PrintableMm;
        var edges = original.BandEdges;
        var reopened = loaded.WithEdge(ReportBandEdge.HeaderBottom, area.Y + area.Height * edges.HeaderBottom)
            .WithEdge(ReportBandEdge.FooterTop, area.Y + area.Height * edges.FooterTop);
        foreach (var node in original.Elements.Where(n => n.Band != ReportBand.Body))
        {
            var after = reopened.Elements.Single(n => n.Id == node.Id);
            Assert.Equal(node.Y, after.Y, 10);
            Assert.Equal(node.Height, after.Height, 10);
        }
    }

    [Fact]
    public void OnlyTheBodyRequiresPositiveSpaceAndAuthoredCollapsedTemplatesCanOpen()
    {
        var doc = Sample() with { BandEdges = new(.2, .2, .8, .8) };
        Assert.DoesNotContain("ContentFrame", doc.ToJson());
        var loaded = AlderReportDocument.FromJson(doc.ToJson());
        var result = loaded.WithEdge(ReportBandEdge.HeaderTop, -1).WithEdge(ReportBandEdge.FooterBottom, 10000);
        Assert.False(result.IsBandCollapsed(ReportBand.Header));
        Assert.False(result.IsBandCollapsed(ReportBand.Footer));
        Assert.Equal(result.ToJson(), AlderReportDocument.FromJson(result.ToJson()).ToJson());
        var empty = AlderReportDocument.FromJson("""{"version":1,"marginMm":10,"elements":[]}""");
        Assert.False(empty.IsBandCollapsed(ReportBand.Header));
        var emptyClosed = empty.WithEdge(ReportBandEdge.HeaderBottom, 0);
        Assert.True(emptyClosed.IsBandCollapsed(ReportBand.Header));
        Assert.DoesNotContain("ContentFrame", emptyClosed.ToJson());
        var tiny = doc with { BandEdges = new(.2, .200001, .8, .800001) };
        var authored = AlderReportDocument.FromJson(tiny.ToJson());
        Assert.Equal(tiny.ToJson(), authored.ToJson());
        Assert.True(authored.NeedsBandClip(ReportBand.Header));
        Assert.True(authored.NeedsBandClip(ReportBand.Footer));
        Assert.False(authored.IsBandCollapsed(ReportBand.Header));
        var sample = Sample();
        var handNarrowed = sample with { BandEdges = sample.BandEdges with { HeaderBottom = 1 / sample.PrintableMm.Height } };
        var restored = AlderReportDocument.FromJson(handNarrowed.ToJson())
            .WithEdge(ReportBandEdge.HeaderBottom, sample.EdgeMm(ReportBandEdge.HeaderBottom));
        Assert.Equal(sample.Elements.Where(n => n.Band == ReportBand.Header), restored.Elements.Where(n => n.Band == ReportBand.Header));
        var crossingNode = new ReportElement(Guid.NewGuid(), ReportElementKind.Text, ReportBand.Header, "Legacy", 0, .35, .5, .4);
        var legacy = Sample() with { Elements = [crossingNode] };
        Assert.False(legacy.NeedsBandClip(ReportBand.Header));
        Assert.Equal(crossingNode, AlderReportDocument.FromJson(legacy.ToJson()).Elements[0]);
        foreach (var edges in new ReportBandEdges[] { new(.21, .2, .8, .8), new(0, .5, .5, 1), new(0, .5, .50001, 1), new(.2, .2, .81, .8) })
            Assert.Throws<JsonException>(() => AlderReportDocument.FromJson((doc with { BandEdges = edges }).ToJson()));
    }
}
