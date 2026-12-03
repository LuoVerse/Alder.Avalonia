using Avalonia;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

/// <summary>Routes around obstacles and uses direct curves where the canvas is clear.</summary>
internal sealed class WorkflowWireRouter(Rect workspace, Rect[] cards)
{
    private const double WireClearance = 4;
    private const double BendCost = 18;
    private readonly Rect bounds = workspace.Deflate(3);
    private readonly List<Segment> routed = [];
    private readonly List<(Path Path, int Source, int Target)> paths = [];

    internal WorkflowWireRouter(Size sheet, Rect[] cards) : this(new Rect(sheet), cards) { }

    internal enum Side { Left, Top, Right, Bottom }
    internal readonly record struct Endpoint(int Card, Side Preferred, double Fraction);

    internal Path? Route(Endpoint source, Endpoint target)
    {
        // Try clear aisles first. The tighter pass can use the narrow gaps in a dense layout.
        var points = Find(source, target, 8, allowCrossings: false)
            ?? Find(source, target, 2, allowCrossings: false)
            ?? Find(source, target, 2, allowCrossings: true);
        if (points is null) return null;
        var path = new Path(points, []);
        routed.AddRange(path.Segments);
        paths.Add((path, source.Card, target.Card));
        return path;
    }

    internal void FinishRoutes()
    {
        var cardClearance = cards.Select(card => card.Inflate(2)).ToArray();
        foreach (var (path, source, target) in paths)
        {
            if (path.Segments.Length < 2) continue;
            var obstacles = cardClearance.Where((_, index) => index != source && index != target)
                .Concat(paths.Where(other => other.Path != path).SelectMany(other => other.Path.ClearanceBounds()));
            path.TryUseDirectCurve(obstacles);
        }

        // A curve can clear a crossing in the provisional route. Keep gaps only where the
        // remaining segmented wires still cross, before rounding their corners.
        var segmented = new List<Segment>();
        var roundedCorners = new List<Rect>();
        var directCurves = paths.Where(route => route.Path.IsDirectCurve)
            .SelectMany(route => route.Path.ClearanceBounds()).ToArray();
        foreach (var (path, _, _) in paths)
        {
            if (path.IsDirectCurve) continue;
            path.SetCrossingGaps(segmented);
            segmented.AddRange(path.Segments);
            if (path.Segments.Length < 2) continue;
            var otherSegments = paths.Where(other => other.Path != path && !other.Path.IsDirectCurve)
                .SelectMany(other => other.Path.Segments).ToArray();
            var accepted = path.RoundCorners(cardClearance, otherSegments, directCurves.Concat(roundedCorners));
            roundedCorners.AddRange(accepted);
        }
    }

    private Point[]? Find(Endpoint source, Endpoint target, double clearance, bool allowCrossings)
    {
        var obstacles = cards.Select(card => card.Inflate(clearance)).ToArray();
        var lanes = routed.Select(segment => segment.Bounds.Inflate(WireClearance)).ToArray();
        var startPorts = Ports(source, obstacles, lanes, clearance).ToArray();
        var endPorts = Ports(target, obstacles, lanes, clearance).ToArray();
        if (startPorts.Length == 0 || endPorts.Length == 0) return null;

        // Most adjacent cards only need a short dogleg. Avoid building a grid when it is clear.
        if (!allowCrossings && startPorts[0].Cost == 0 && endPorts[0].Cost == 0)
        {
            var start = startPorts[0];
            var end = endPorts[0];
            double middleX = (start.Stub.X + end.Stub.X) / 2;
            double middleY = (start.Stub.Y + end.Stub.Y) / 2;
            Point[][] candidates = [
                [start.Stub, new(middleX, start.Stub.Y), new(middleX, end.Stub.Y), end.Stub],
                [start.Stub, new(start.Stub.X, middleY), new(end.Stub.X, middleY), end.Stub]];
            if (start.Axis != 0) Array.Reverse(candidates);
            foreach (var candidate in candidates)
            {
                if (Vector.Dot((Vector)(candidate[1] - start.Stub), (Vector)(start.Stub - start.Position)) < 0 ||
                    Vector.Dot((Vector)(candidate[^2] - end.Stub), (Vector)(end.Stub - end.Position)) < 0) continue;
                if (Segments(candidate).All(segment => IsClear(segment, obstacles) && IsClear(segment, lanes)))
                    return Simplify([start.Position, .. candidate, end.Position]);
            }
        }

        var points = startPorts.Concat(endPorts).Select(port => port.Stub).ToArray();
        var barriers = obstacles.Concat(lanes).ToArray();
        double[] xs = [.. points.Select(point => point.X).Concat(barriers.SelectMany(rect => new[] { rect.Left, rect.Right }))
            .Append(bounds.Left).Append(bounds.Right).Where(x => x >= bounds.Left && x <= bounds.Right).Distinct().Order()];
        double[] ys = [.. points.Select(point => point.Y).Concat(barriers.SelectMany(rect => new[] { rect.Top, rect.Bottom }))
            .Append(bounds.Top).Append(bounds.Bottom).Where(y => y >= bounds.Top && y <= bounds.Bottom).Distinct().Order()];
        var targets = endPorts.GroupBy(port => GridPoint(port.Stub)).ToDictionary(group => group.Key, group => group.ToArray());
        var visited = new Dictionary<State, Step>();
        var queue = new PriorityQueue<State, (double Cost, int Order)>();
        int order = 0;
        double best = double.PositiveInfinity;
        State last = default;
        Port landing = default;
        double crossingCost = 2 * (bounds.Width + bounds.Height);

        foreach (var port in startPorts)
        {
            var (x, y) = GridPoint(port.Stub);
            Add(new(x, y, port.Direction), new(port.Cost, null, port));
        }

        while (queue.TryDequeue(out var state, out var priority) && priority.Cost < best)
        {
            var current = visited[state];
            var point = new Point(xs[state.X], ys[state.Y]);
            if (priority.Cost > current.Cost + Estimate(point)) continue;
            if (targets.TryGetValue((state.X, state.Y), out var arrivals))
            {
                foreach (var arrival in arrivals)
                {
                    if (state.Direction == arrival.Direction || current.Origin.Position == arrival.Position) continue;
                    var cost = current.Cost + arrival.Cost + (arrival.Axis == state.Direction / 2 ? 0 : BendCost);
                    if (cost >= best) continue;
                    best = cost;
                    last = state;
                    landing = arrival;
                }
            }

            Visit(state.X - 1, state.Y, 0);
            Visit(state.X + 1, state.Y, 1);
            Visit(state.X, state.Y - 1, 2);
            Visit(state.X, state.Y + 1, 3);

            void Visit(int x, int y, int direction)
            {
                if (direction == (state.Direction ^ 1) || (uint)x >= (uint)xs.Length || (uint)y >= (uint)ys.Length) return;
                var next = new Point(xs[x], ys[y]);
                var segment = new Segment(point, next);
                if (!IsClear(segment, obstacles)) return;
                int crossings = 0;
                if (allowCrossings)
                {
                    foreach (var wire in routed)
                    {
                        if (segment.Overlaps(wire)) return;
                        if (segment.Crosses(wire, out _)) crossings++;
                    }
                }
                else if (!IsClear(segment, lanes)) return;
                var cost = current.Cost + segment.Length + (state.Direction == direction ? 0 : BendCost) + crossings * crossingCost;
                Add(new(x, y, direction), new(cost, state, current.Origin));
            }
        }

        if (!double.IsFinite(best)) return null;
        var route = new List<Point> { landing.Position };
        for (State? state = last; state is { } cell; state = visited[cell].Previous)
            route.Add(new(xs[cell.X], ys[cell.Y]));
        route.Add(visited[last].Origin.Position);
        route.Reverse();
        return Simplify(route);

        (int X, int Y) GridPoint(Point p) => (Array.BinarySearch(xs, p.X), Array.BinarySearch(ys, p.Y));

        double Estimate(Point p)
        {
            double cost = double.PositiveInfinity;
            foreach (var port in endPorts)
                cost = Math.Min(cost, port.Cost + Math.Abs(p.X - port.Stub.X) + Math.Abs(p.Y - port.Stub.Y));
            return cost;
        }

        void Add(State state, Step step)
        {
            if (visited.TryGetValue(state, out var prior) && prior.Cost <= step.Cost) return;
            visited[state] = step;
            queue.Enqueue(state, (step.Cost + Estimate(new(xs[state.X], ys[state.Y])), order++));
        }
    }

    private IEnumerable<Port> Ports(Endpoint endpoint, Rect[] obstacles, Rect[] lanes, double clearance)
    {
        var card = cards[endpoint.Card];
        foreach (var side in new[] { endpoint.Preferred, Side.Left, Side.Top, Side.Right, Side.Bottom }.Distinct())
        {
            var normal = side switch
            {
                Side.Left => new Vector(-1, 0), Side.Top => new Vector(0, -1),
                Side.Right => new Vector(1, 0), _ => new Vector(0, 1)
            };
            int direction = side switch { Side.Left => 0, Side.Right => 1, Side.Top => 2, _ => 3 };
            double preference = side == endpoint.Preferred ? 0 : 32;
            double fraction = side == endpoint.Preferred ? endpoint.Fraction : .5;
            foreach (double offset in new[] { fraction, .28, .72, .14, .86 }.Distinct())
            {
                var position = direction < 2
                    ? new Point(normal.X < 0 ? card.Left : card.Right, card.Top + offset * card.Height)
                    : new Point(card.Left + offset * card.Width, normal.Y < 0 ? card.Top : card.Bottom);
                var stub = position + normal * (clearance + 2);
                var segment = new Segment(position, stub);
                if (!bounds.Contains(stub) || obstacles.Where((_, index) => index != endpoint.Card).Any(segment.Enters)
                    || !IsClear(segment, lanes)) continue;
                yield return new(position, stub, direction, preference + Math.Abs(offset - fraction) * 32);
            }
        }
    }

    private static bool IsClear(Segment segment, Rect[] obstacles)
    {
        foreach (var obstacle in obstacles)
            if (segment.Enters(obstacle)) return false;
        return true;
    }

    private static Point[] Simplify(IEnumerable<Point> points)
    {
        var result = new List<Point>();
        foreach (var point in points)
        {
            if (result.Count > 0 && result[^1] == point) continue;
            if (result.Count > 1)
            {
                var before = result[^1] - result[^2];
                var after = point - result[^1];
                if (before.X * after.Y == before.Y * after.X && Vector.Dot((Vector)before, (Vector)after) > 0)
                {
                    result[^1] = point;
                    continue;
                }
            }
            result.Add(point);
        }
        return result.ToArray();
    }

    private static IEnumerable<Segment> Segments(Point[] points)
    {
        for (int i = 1; i < points.Length; i++)
            if (points[i - 1] != points[i]) yield return new(points[i - 1], points[i]);
    }

    private readonly record struct Port(Point Position, Point Stub, int Direction, double Cost)
    {
        internal int Axis => Direction / 2;
    }
    private readonly record struct State(int X, int Y, int Direction);
    private readonly record struct Step(double Cost, State? Previous, Port Origin);

    internal readonly record struct Segment(Point Start, Point End)
    {
        internal bool Horizontal => Start.Y == End.Y;
        internal Rect Bounds => new(Math.Min(Start.X, End.X), Math.Min(Start.Y, End.Y), Math.Abs(Start.X - End.X), Math.Abs(Start.Y - End.Y));
        internal double Length => ((Vector)(End - Start)).Length;
        internal Point At(double distance) => Start + (Vector)(End - Start) * (distance / Length);

        internal bool Enters(Rect rect)
        {
            var span = Bounds;
            return Horizontal
                ? Start.Y > rect.Top && Start.Y < rect.Bottom && span.Right > rect.Left && span.Left < rect.Right
                : Start.X > rect.Left && Start.X < rect.Right && span.Bottom > rect.Top && span.Top < rect.Bottom;
        }

        internal bool Overlaps(Segment other) => Horizontal == other.Horizontal && (Horizontal
            ? Start.Y == other.Start.Y && Bounds.Right >= other.Bounds.Left && Bounds.Left <= other.Bounds.Right
            : Start.X == other.Start.X && Bounds.Bottom >= other.Bounds.Top && Bounds.Top <= other.Bounds.Bottom);

        internal bool Crosses(Segment other, out Point point)
        {
            point = Horizontal ? new(other.Start.X, Start.Y) : new(Start.X, other.Start.Y);
            return Horizontal != other.Horizontal && Includes(Bounds, point) && Includes(other.Bounds, point);

            static bool Includes(Rect span, Point p) =>
                p.X >= span.Left && p.X <= span.Right && p.Y >= span.Top && p.Y <= span.Bottom;
        }
    }

    internal sealed class Path
    {
        private const double GapRadius = 6;
        private const double CornerRadius = 32;
        private readonly List<(double Start, double End)> gaps = [];
        private DirectCurve? direct;
        private Part[] parts;

        internal Path(Point[] points, List<Segment> existing)
        {
            Segments = WorkflowWireRouter.Segments(points).ToArray();
            parts = Segments.Select(segment => new Part(segment)).ToArray();
            Length = Segments.Sum(segment => segment.Length);
            SetCrossingGaps(existing);
        }

        internal void SetCrossingGaps(IReadOnlyList<Segment> existing)
        {
            gaps.Clear();
            var intersections = new List<double>();
            double offset = 0;
            foreach (var segment in Segments)
            {
                foreach (var previous in existing)
                    if (segment.Crosses(previous, out var point)) intersections.Add(offset + ((Vector)(point - segment.Start)).Length);
                offset += segment.Length;
            }
            foreach (double intersection in intersections.Order())
            {
                var gap = (Start: Math.Max(0, intersection - GapRadius), End: Math.Min(Length, intersection + GapRadius));
                if (gaps.Count > 0 && gap.Start <= gaps[^1].End)
                    gaps[^1] = (gaps[^1].Start, Math.Max(gaps[^1].End, gap.End));
                else gaps.Add(gap);
            }
        }

        internal Segment[] Segments { get; }
        internal int GapCount => gaps.Count;
        internal double Length { get; private set; }
        internal bool IsDirectCurve => direct is not null;
        internal Segment Terminal => direct is { } curve ? new(curve.At(Math.Max(0, Length - 10)), Segments[^1].End) : parts[^1].Span;
        internal Point CaptionAnchor => direct is { } curve ? curve.At(Length / 2) : MidpointOfLongestSegment();
        internal bool IsVisible(double from, double to) => !gaps.Any(gap => from < gap.End && to > gap.Start);
        internal bool Enters(Rect rect) => direct?.Enters(rect) ?? parts.Any(part => part.Center.HasValue
            ? part.Span.Bounds.Intersects(rect) : part.Span.Enters(rect));

        internal IEnumerable<Rect> ClearanceBounds() =>
            (direct?.Bands ?? Segments.Select(segment => segment.Bounds)).Select(rect => rect.Inflate(WireClearance));

        internal void TryUseDirectCurve(IEnumerable<Rect> obstacles)
        {
            if (Segments.Length < 2) return;
            var first = Segments[0];
            var last = Segments[^1];
            var direction = (Vector)(first.End - first.Start) / first.Length;
            var arrival = (Vector)(last.End - last.Start) / last.Length;
            var delta = (Vector)(last.End - first.Start);
            double advance = Vector.Dot(delta, direction);
            if (Vector.Dot(direction, arrival) < .99 || advance <= 0 || Math.Abs(Vector.Cross(delta, direction)) < .01) return;

            // Matching port tangents and monotonically ordered control points give a single S bend.
            var handle = direction * (advance / 2);
            var curve = new DirectCurve(first.Start, first.Start + handle, last.End - handle, last.End);
            if (obstacles.Any(curve.Enters)) return;
            direct = curve;
            gaps.Clear();
            Length = curve.Length;
        }

        private Point MidpointOfLongestSegment()
        {
            var segment = Segments.MaxBy(segment => segment.Length);
            return segment.At(segment.Length / 2);
        }

        internal List<Rect> RoundCorners(Rect[] cards, Segment[] otherSegments, IEnumerable<Rect> otherCorners)
        {
            var rounded = new List<Rect>();
            if (Segments.Length < 2) return rounded;
            var curve = new List<Part>();
            var trims = new List<(double End, double Saved)>();
            var nextStart = Segments[0].Start;
            double offset = 0;
            for (int i = 0; i < Segments.Length - 1; i++)
            {
                var incoming = Segments[i];
                var outgoing = Segments[i + 1];
                double before = incoming.Length;
                double after = outgoing.Length;
                offset += before;
                double radius = Math.Min(CornerRadius, Math.Min(before, after) / 2);
                foreach (var gap in gaps)
                    radius = Math.Min(radius, Math.Max(gap.Start - offset, offset - gap.End));

                if (FitCorner(i, incoming, outgoing, radius) is { } arc)
                {
                    AddLine(nextStart, arc.Span.Start);
                    curve.Add(arc);
                    rounded.Add(arc.Span.Bounds.Inflate(WireClearance));
                    trims.Add((offset + arc.Radius, 2 * arc.Radius - arc.Length));
                    nextStart = arc.Span.End;
                }
                else
                {
                    AddLine(nextStart, incoming.End);
                    nextStart = incoming.End;
                }
            }
            AddLine(nextStart, Segments[^1].End);
            parts = curve.ToArray();
            Length = parts.Sum(part => part.Length);
            for (int i = 0; i < gaps.Count; i++)
                gaps[i] = (AdjustDistance(gaps[i].Start), AdjustDistance(gaps[i].End));
            return rounded;

            Part? FitCorner(int index, Segment incoming, Segment outgoing, double radius)
            {
                if (incoming.Horizontal == outgoing.Horizontal) return null;
                var corner = incoming.End;
                double before = incoming.Length;
                while (radius >= 1)
                {
                    var enter = incoming.At(before - radius);
                    var exit = outgoing.At(radius);
                    var span = new Segment(enter, exit);
                    var area = span.Bounds;
                    var clearance = area.Inflate(WireClearance);
                    if (!cards.Any(card => card.Intersects(area)) && !otherSegments.Any(wire => wire.Enters(clearance))
                        && !otherCorners.Any(occupied => occupied.Intersects(area))
                        && !Segments.Where((_, i) => i != index && i != index + 1).Any(wire => wire.Enters(clearance)))
                        return new Part(span, enter + (Vector)(exit - corner));
                    radius /= 2;
                }
                return null;
            }

            void AddLine(Point from, Point to)
            {
                if (from != to) curve.Add(new(new(from, to)));
            }

            double AdjustDistance(double distance) => distance - trims.Where(trim => trim.End <= distance).Sum(trim => trim.Saved);
        }

        internal Point At(double distance)
        {
            if (direct is { } curve) return curve.At(distance);
            foreach (var part in parts)
            {
                if (distance <= part.Length) return part.At(distance);
                distance -= part.Length;
            }
            return Segments[^1].End;
        }

        internal StreamGeometry BuildGeometry() => BuildGeometry(0, Length);

        internal void DrawSection(DrawingContext context, IPen pen, double from, double to)
        {
            if (direct is null)
            {
                double offset = 0;
                foreach (var part in parts)
                {
                    double end = offset + part.Length;
                    if (from < end)
                    {
                        if (!part.Center.HasValue && to <= end)
                        {
                            context.DrawLine(pen, part.At(from - offset), part.At(to - offset));
                            return;
                        }
                        break;
                    }
                    offset = end;
                }
            }
            context.DrawGeometry(null, pen, BuildGeometry(from, to));
        }

        internal StreamGeometry BuildGeometry(double from, double to)
        {
            var path = new StreamGeometry();
            using var context = path.Open();
            if (direct is { } curve)
            {
                curve.AppendFigure(context, from, to);
                return path;
            }
            double start = from;
            foreach (var gap in gaps)
            {
                if (gap.End <= start) continue;
                if (gap.Start >= to) break;
                AddFigure(start, Math.Min(to, gap.Start));
                start = Math.Max(start, gap.End);
            }
            AddFigure(start, to);
            return path;

            void AddFigure(double from, double to)
            {
                if (from >= to) return;
                context.BeginFigure(At(from), false);
                double offset = 0;
                foreach (var part in parts)
                {
                    double end = offset + part.Length;
                    if (end > from)
                        part.Append(context, Math.Min(to - offset, part.Length));
                    if (end >= to) break;
                    offset = end;
                }
                context.EndFigure(false);
            }
        }

        private sealed class DirectCurve
        {
            private readonly Point start;
            private readonly Vector control1;
            private readonly Vector control2;
            private readonly Vector end;
            private readonly double[] distances;
            private readonly Rect bounds;

            internal DirectCurve(Point start, Point control1, Point control2, Point end)
            {
                this.start = start;
                this.control1 = (Vector)(control1 - start);
                this.control2 = (Vector)(control2 - start);
                this.end = (Vector)(end - start);
                bounds = new Segment(start, end).Bounds;
                int count = (int)Math.Clamp(Math.Ceiling((Math.Abs(this.end.X) + Math.Abs(this.end.Y)) / 6), 16, 128);
                distances = new double[count + 1];
                Bands = new Rect[count];
                var previous = start;
                for (int i = 1; i <= count; i++)
                {
                    var point = Evaluate(i / (double)count);
                    var interval = new Segment(previous, point);
                    distances[i] = distances[i - 1] + interval.Length;
                    // Both coordinates vary monotonically, so the rectangle encloses the entire interval.
                    Bands[i - 1] = interval.Bounds;
                    previous = point;
                }
            }

            internal Rect[] Bands { get; }
            internal double Length => distances[^1];
            internal bool Enters(Rect rect) => bounds.Intersects(rect) && Bands.Any(band => band.Intersects(rect));
            internal Point At(double distance) => Evaluate(ParameterAt(distance));

            internal void AppendFigure(StreamGeometryContext context, double from, double to)
            {
                if (from >= to) return;
                double a = ParameterAt(from);
                double b = ParameterAt(to);
                var begin = Evaluate(a);
                var finish = Evaluate(b);
                double scale = (b - a) / 3;
                context.BeginFigure(begin, false);
                context.CubicBezierTo(begin + Tangent(a) * scale, finish - Tangent(b) * scale, finish);
                context.EndFigure(false);
            }

            private double ParameterAt(double distance)
            {
                int index = Array.BinarySearch(distances, Math.Clamp(distance, 0, Length));
                if (index >= 0) return index / (double)Bands.Length;
                int after = ~index;
                double previous = distances[after - 1];
                double fraction = (distance - previous) / (distances[after] - previous);
                return (after - 1 + fraction) / Bands.Length;
            }

            private Point Evaluate(double t)
            {
                double u = 1 - t;
                return start + control1 * (3 * u * u * t) + control2 * (3 * u * t * t) + end * (t * t * t);
            }

            private Vector Tangent(double t)
            {
                double u = 1 - t;
                return control1 * (3 * u * u) + (control2 - control1) * (6 * u * t) + (end - control2) * (3 * t * t);
            }
        }

        // Both the drawn stroke and the moving head use the same straight pieces and circular arcs.
        private readonly record struct Part(Segment Span, Point? Center = null)
        {
            internal double Radius => Center is { } center ? ((Vector)(Span.Start - center)).Length : 0;
            internal double Length => Center.HasValue ? Radius * Math.PI / 2 : Span.Length;
            private bool Clockwise => Center is { } center && Vector.Cross((Vector)(Span.Start - center), (Vector)(Span.End - center)) > 0;

            internal Point At(double distance)
            {
                if (distance <= 0) return Span.Start;
                if (distance >= Length) return Span.End;
                if (Center is not { } center) return Span.At(distance);
                double angle = distance / Radius * (Clockwise ? 1 : -1);
                var radial = Span.Start - center;
                var (sin, cos) = Math.SinCos(angle);
                return center + new Vector(radial.X * cos - radial.Y * sin, radial.X * sin + radial.Y * cos);
            }

            internal void Append(StreamGeometryContext context, double distance)
            {
                var end = At(distance);
                if (Center.HasValue)
                    context.ArcTo(end, new Size(Radius, Radius), 0, false, Clockwise ? SweepDirection.Clockwise : SweepDirection.CounterClockwise);
                else
                    context.LineTo(end);
            }
        }
    }
}
