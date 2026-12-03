using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Headless.XUnit;
using Xunit;
using WirePath = Alder.Avalonia.Controls.WorkflowWireRouter.Path;
using static Alder.Avalonia.Controls.WorkflowWireRouter;

namespace Alder.Avalonia.Tests;

public sealed class WorkflowWireRoutingTests
{
    [AvaloniaFact]
    public void TimeoutEndWireAvoidsCopyCardAndOtherWiresAsCardsMove()
    {
        var start = Node(WorkflowNodeKind.Start, 18, 306);
        var split = Node(WorkflowNodeKind.Condition, 226, 306);
        var finance = Node(WorkflowNodeKind.Countersign, 466, 185) with
        {
            Deadline = new(true, 24, WorkflowTimeoutAction.Return)
        };
        var manager = Node(WorkflowNodeKind.SingleApproval, 466, 427);
        var copy = Node(WorkflowNodeKind.Copy, 704, 306);
        var end = Node(WorkflowNodeKind.End, 916, 306);
        var definition = new AlderWorkflowDefinition(Guid.NewGuid(), "Expense approval", [start, split, finance, manager, copy, end],
        [
            new(start.Id, WorkflowRoute.Next, split.Id),
            new(split.Id, WorkflowRoute.Match, finance.Id) { Code = "high-amount" },
            new(split.Id, WorkflowRoute.Otherwise, manager.Id),
            new(finance.Id, WorkflowRoute.Approve, copy.Id),
            new(finance.Id, WorkflowRoute.Reject, end.Id),
            new(manager.Id, WorkflowRoute.Approve, copy.Id),
            new(copy.Id, WorkflowRoute.Next, end.Id)
        ]);
        var graph = WorkflowPersistence.Restore(definition);
        var canvas = new WorkflowCanvas();
        var overview = new WorkflowCanvas(interactive: false, routeSource: canvas);
        var sources = new WorkflowAssigneeSources([], []);
        canvas.Update(graph, null, sources, showRejectRoutes: false, showApprovalDeadlines: true, inspectedOutput: null);
        overview.Update(graph, null, sources, showRejectRoutes: false, showApprovalDeadlines: true, inspectedOutput: null);
        var original = VerifyRoutes();

        var moved = graph.Nodes.Single(node => node.Id == copy.Id);
        moved.Position = new Point(704, 198);
        canvas.SyncPosition(moved);
        overview.SyncPosition(moved);

        Assert.NotEqual(original.Segments, VerifyRoutes().Segments);

        WirePath VerifyRoutes()
        {
            var cards = graph.Nodes.Select(node => new Rect(node.Position, new Size(WorkflowCanvas.NodeWidth, WorkflowCanvas.NodeHeight))).ToArray();
            var paths = canvas.GetCheckPaths();
            Assert.Equal(7, paths.Length);
            Assert.Equal(paths.Select(path => path.Route), overview.GetCheckPaths().Select(path => path.Route));
            var routes = paths.Select(path => Assert.IsType<WirePath>(path.Route)).ToArray();
            AssertRoutes(routes, cards, allowGaps: false);
            Assert.All(paths.Where(path => path.Source.Id == split.Id), path => Assert.True(Assert.IsType<WirePath>(path.Route).IsDirectCurve));
            var timeout = Assert.IsType<WirePath>(Assert.Single(paths, path => path.Output.Route == WorkflowRoute.Reject).Route);
            Assert.False(timeout.IsDirectCurve);
            return timeout;
        }

        static AlderWorkflowNode Node(WorkflowNodeKind kind, double x, double y) => new(Guid.NewGuid(), kind, kind.ToString(), x, y);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void DirectCurveNeedsClearSpaceFromCardsAndWires(bool blockingCard, bool blockingWire)
    {
        var cards = new List<Rect> { new(30, 100, 100, 64), new(650, 400, 100, 64) };
        if (blockingCard) cards.Add(new(360, 235, 80, 80));
        if (blockingWire) cards.AddRange([new(340, 130, 100, 64), new(340, 345, 100, 64)]);
        var router = new WorkflowWireRouter(new Size(840, 560), cards.ToArray());
        var barrier = blockingWire ? router.Route(new(2, Side.Bottom, .5), new(3, Side.Top, .5)) : null;
        var path = Assert.IsType<WirePath>(router.Route(new(0, Side.Right, .5), new(1, Side.Left, .5)));
        router.FinishRoutes();

        Assert.Equal(!blockingCard && !blockingWire, path.IsDirectCurve);
        AssertRoutes(barrier is null ? [path] : [barrier, path], cards.ToArray(), allowGaps: false);
    }

    [Fact]
    public void ParallelConnectionsUseDistinctPortsAndDetourAroundAnUnrelatedCard()
    {
        Rect[] cards = [new(40, 200, 166, 88), new(690, 200, 166, 88), new(340, 170, 166, 148)];
        var router = new WorkflowWireRouter(new Size(900, 560), cards);
        var first = Assert.IsType<WirePath>(router.Route(new(0, Side.Right, 1d / 3), new(1, Side.Left, 1d / 3)));
        var second = Assert.IsType<WirePath>(router.Route(new(0, Side.Right, 2d / 3), new(1, Side.Left, 2d / 3)));
        router.FinishRoutes();

        Assert.NotEqual(first.Segments[0].Start, second.Segments[0].Start);
        Assert.NotEqual(first.Segments[^1].End, second.Segments[^1].End);
        AssertRoutes([first, second], cards, allowGaps: false);
    }

    [Fact]
    public void NonPlanarGraphLeavesGapsAtOtherwiseUnavoidableCrossings()
    {
        Rect[] cards = [new(70, 60, 100, 64), new(70, 240, 100, 64), new(70, 420, 100, 64),
            new(650, 60, 100, 64), new(650, 240, 100, 64), new(650, 420, 100, 64)];
        var router = new WorkflowWireRouter(new Size(840, 600), cards);
        var routes = new List<WirePath>();
        for (int from = 0; from < 3; from++)
        for (int to = 0; to < 3; to++)
            routes.Add(Assert.IsType<WirePath>(router.Route(new(from, Side.Right, (to + 1) / 4d), new(to + 3, Side.Left, (from + 1) / 4d))));
        router.FinishRoutes();

        Assert.Contains(routes, route => route.GapCount > 0);
        AssertRoutes(routes, cards, allowGaps: true);
    }

    [Fact]
    public void ADirectCurveThatClearsAnOldCrossingDropsItsGap()
    {
        var crossing = new Segment(new(44, 90), new(64, 90));
        var path = new WirePath([new(10, 10), new(60, 10), new(60, 110), new(110, 110)], [crossing]);
        Assert.Equal(1, path.GapCount);
        path.TryUseDirectCurve([crossing.Bounds.Inflate(4)]);

        Assert.True(path.IsDirectCurve);
        Assert.Equal(0, path.GapCount);
        Assert.True(path.IsVisible(0, path.Length));
    }

    [Fact]
    public void NearbyObstacleReducesTheTurnRadiusWhileLeavingTheEndpointsInPlace()
    {
        Point[] points = [new(10, 10), new(90, 10), new(90, 90)];
        var open = new WirePath(points, []);
        var constrained = new WirePath(points, []);
        var obstacle = new Rect(72, 14, 7, 7);
        open.RoundCorners([], [], []);
        constrained.RoundCorners([obstacle.Inflate(2)], [], []);

        Assert.InRange(constrained.Length, open.Length + 5, 159);
        Assert.Equal(points[0], constrained.At(0));
        Assert.Equal(points[^1], constrained.At(constrained.Length));
        var elbow = open.At(open.Length / 2);
        Assert.InRange(elbow.X, 80, 81);
        Assert.InRange(elbow.Y, 19, 20);
        Assert.Contains(Samples(open), sample => obstacle.Contains(sample.Point));
        Assert.DoesNotContain(Samples(constrained), sample => obstacle.Contains(sample.Point));
    }

    private static void AssertRoutes(IReadOnlyList<WirePath> routes, Rect[] cards, bool allowGaps)
    {
        for (int i = 0; i < routes.Count; i++)
        {
            var route = routes[i];
            if (!allowGaps) Assert.Equal(0, route.GapCount);
            var samples = Samples(route).ToArray();
            Assert.DoesNotContain(samples, sample => cards.Any(card => card.Deflate(.01).Contains(sample.Point)));
            if (route.IsDirectCurve) continue;
            var earlier = routes.Take(i).Where(path => !path.IsDirectCurve).SelectMany(path => path.Segments).ToArray();
            foreach (var segment in route.Segments)
            {
                Assert.All(cards, card => Assert.False(segment.Enters(card)));
                Assert.All(earlier, previous =>
                {
                    Assert.False(segment.Overlaps(previous));
                    if (!segment.Crosses(previous, out var point)) return;
                    Assert.True(allowGaps);
                    var sample = samples.MinBy(sample => ((Vector)(sample.Point - point)).SquaredLength);
                    Assert.InRange(((Vector)(sample.Point - point)).Length, 0, .5);
                    Assert.False(route.IsVisible(sample.Distance, sample.Distance));
                });
            }
        }
    }

    private static IEnumerable<(double Distance, Point Point)> Samples(WirePath path)
    {
        for (double distance = 0; distance < path.Length; distance += .5)
            yield return (distance, path.At(distance));
    }
}
