using Point = (int X, int Y);
using Line = ((int X, int Y) P1, (int X, int Y) P2);

namespace RvB.AoC2019;

public class Day03 : AoCDay {
    private List<(int X, int Y)> GetLineSegments(ReadOnlySpan<char> line) {
        var (x, y) = (0, 0);
        List<(int X, int Y)> lineSegments = [(x, y)];
        foreach (var step in line.SplitSpan(",")) {
            var delta = int.Parse(step.Slice(1));
            (x, y) = step[0] switch {
                'U' => (x, y - delta),
                'D' => (x, y + delta),
                'L' => (x - delta, y),
                'R' => (x + delta, y),
                _ => throw new ArgumentException(),
            };
            lineSegments.Add((x, y));
        }
        return lineSegments;
    }

    bool TryGetIntersection(Line l1, Line l2, out Point point) {
        point = default;
        if (l1.P1.X == l1.P2.X) {
            if (l2.P1.X == l2.P2.X)
                return false;
            if (Math.Min(l1.P1.Y, l1.P2.Y) > l2.P1.Y || Math.Max(l1.P1.Y, l1.P2.Y) < l2.P1.Y ||
                Math.Min(l2.P1.X, l2.P2.X) > l1.P1.X || Math.Max(l2.P1.X, l2.P2.X) < l1.P1.X)
                return false;
            point = (l1.P1.X, l2.P1.Y);
            return true;
        } else {
            if (l2.P1.Y == l2.P2.Y)
                return false;
            if (Math.Min(l1.P1.X, l1.P2.X) > l2.P1.X || Math.Max(l1.P1.X, l1.P2.X) < l2.P1.X ||
                Math.Min(l2.P1.Y, l2.P2.Y) > l1.P1.Y || Math.Max(l2.P1.Y, l2.P2.Y) < l1.P1.Y)
                return false;
            point = (l2.P1.X, l1.P1.Y);
            return true;
        }
    }

    public override object? Part1(PuzzleInput input) {
        var (line1, line2) = input.GetLinesAsSpans();
        var points1 = GetLineSegments(line1);
        var points2 = GetLineSegments(line2);

        var minIntersection = int.MaxValue;
        for (var p1 = 1; p1 < points1.Count; p1++) {
            var l1 = (points1[p1 - 1], points1[p1]);
            for (var p2 = 1; p2 < points2.Count; p2++) {
                var l2 = (points2[p2 - 1], points2[p2]);
                if (TryGetIntersection(l1, l2, out var point)) {
                    minIntersection = Math.Min(minIntersection, Math.Abs(point.X) + Math.Abs(point.Y));
                }
            }
        }
        return minIntersection;
    }

    public override object? Part2(PuzzleInput input) {
        var (line1, line2) = input.GetLinesAsSpans();
        var points1 = GetLineSegments(line1);
        var points2 = GetLineSegments(line2);

        var minDistance = int.MaxValue;
        var p1Distance = 0;
        for (var p1 = 1; p1 < points1.Count; p1++) {
            Line l1 = (points1[p1 - 1], points1[p1]);
            var p2Distance = 0;
            for (var p2 = 1; p2 < points2.Count; p2++) {
                Line l2 = (points2[p2 - 1], points2[p2]);
                if (TryGetIntersection(l1, l2, out var point)) {
                    var distance = p1Distance + Math.Abs(l1.P1.X - point.X) + Math.Abs(l1.P1.Y - point.Y);
                    distance += p2Distance + Math.Abs(l2.P1.X - point.X) + Math.Abs(l2.P1.Y - point.Y);
                    minDistance = Math.Min(minDistance, distance);
                }
                p2Distance += Math.Max(Math.Abs(l2.P1.X - l2.P2.X), Math.Abs(l2.P1.Y - l2.P2.Y));
            }
            p1Distance += Math.Max(Math.Abs(l1.P1.X - l1.P2.X), Math.Abs(l1.P1.Y - l1.P2.Y));
        }
        return minDistance;
    }
}
