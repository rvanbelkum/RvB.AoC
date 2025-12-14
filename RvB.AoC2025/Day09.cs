namespace RvB.AoC2025;

using Point = (int X, int Y);

public class Day09 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var points = new List<Point>();
        foreach (var line in input.GetLines()) {
            var (x, y) = line.Split(',').Select(p => int.Parse(p));
            points.Add((x, y));
        }
        var maxAreaSize = long.MinValue;
        for (var i = 0; i < points.Count; i += 1) {
            var p1 = points[i];
            for (var j = i + 1; j < points.Count; j += 1) {
                var p2 = points[j];
                var areaSize = AreaSize(p1, p2);
                if (areaSize > maxAreaSize)
                    maxAreaSize = areaSize;
            }
        }
        return maxAreaSize;
    }

    public override object? Part2(PuzzleInput input) {
        var polygon = new List<Point>();
        foreach (var line in input.GetLines()) {
            var (x, y) = line.Split(',').Select(p => int.Parse(p));
            polygon.Add((x, y));
        }
        var edges = new List<(Point p1, Point p2)>();
        var areas = new PriorityQueue<(Point p1, Point p2), long>();
        for (int i = 0, i1 = polygon.Count - 1; i < polygon.Count; i1 = i++) {
            var p1 = polygon[i];
            var p11 = polygon[i1];
            edges.Add(SortPoints(p1, p11));
            for (var j = i + 1; j < polygon.Count; j += 1) {
                var p2 = polygon[j];
                areas.Enqueue((p1, p2), -AreaSize(p1, p2));
            }
        }
        edges = [.. edges.OrderByDescending(e => AreaSize(e.p1, e.p2))];
        while (areas.TryDequeue(out var oppositeCorners, out var areaSize)) {
            var (c1, c2) = oppositeCorners;
            var xMin = int.Min(c1.X, c2.X);
            var xMax = int.Max(c1.X, c2.X);
            var yMin = int.Min(c1.Y, c2.Y);
            var yMax = int.Max(c1.Y, c2.Y);
            if (!edges.Any(edge => edge.p2.X > xMin && edge.p1.X < xMax && edge.p2.Y > yMin && edge.p1.Y < yMax)) {
                return -areaSize;
            }
        }
        return 0;

        static (Point, Point) SortPoints(Point p1, Point p2)
            => p1.X < p2.X || (p1.X == p2.X && p1.Y < p2.Y) ? (p1, p2) : (p2, p1);
    }

    private static long AreaSize(Point p1, Point p2)
        => (long.Abs(p2.Y - p1.Y) + 1) * (long.Abs(p2.X - p1.X) + 1);
}
