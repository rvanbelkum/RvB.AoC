namespace RvB.AoC2021;

public class Day05 : AoCDay {
    class LineSegment {
        public int x1, y1;
        public int x2, y2;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;
        var lineSegments = new List<LineSegment>();
        int minx = int.MaxValue;
        int maxx = int.MinValue;
        int miny = int.MaxValue;
        int maxy = int.MinValue;
        foreach (var c in input.AsSpan().SplitSpan("\n")) {
            var (part0, part1) = c.SplitSpan(" -> ");
            _ = part0.SplitSpan(',').TryTake(out int x1, out int y1);
            _ = part1.SplitSpan(',').TryTake(out int x2, out int y2);
            if (x1 == x2 || y1 == y2) {
                minx = Math.Min(minx, x1);
                minx = Math.Min(minx, x2);
                maxx = Math.Max(maxx, x1);
                maxx = Math.Max(maxx, x2);
                miny = Math.Min(miny, y1);
                miny = Math.Min(miny, y2);
                maxy = Math.Max(maxy, y1);
                maxy = Math.Max(maxy, y2);
                lineSegments.Add(new LineSegment() { x1 = x1, y1 = y1, x2 = x2, y2 = y2 });
            }
        }
        var grid = new int[maxx - minx + 1, maxy - miny + 1];
        for (int i = 0; i < lineSegments.Count; ++i) {
            var ls = lineSegments[i];
            var x1 = ls.x1;
            var x2 = ls.x2;
            var dx = Math.Sign(x2 - x1);

            var y1 = ls.y1;
            var y2 = ls.y2;
            var dy = Math.Sign(y2 - y1);
            while (true) {
                grid[x1 - minx, y1 - miny] += 1;
                if (grid[x1 - minx, y1 - miny] == 2) {
                    result++;
                }
                if (x1 == x2 && y1 == y2)
                    break;
                x1 += dx;
                y1 += dy;
            }
        }
        return result;
    }
    public override object Part2(PuzzleInput input) {
        long result = 0;

        var lineSegments = new List<LineSegment>();
        int minx = int.MaxValue;
        int maxx = int.MinValue;
        int miny = int.MaxValue;
        int maxy = int.MinValue;
        foreach (var c in input.AsSpan().SplitSpan("\n")) {
            var (part0, part1) = c.SplitSpan(" -> ");
            _ = part0.SplitSpan(',').TryTake(out int x1, out int y1);
            _ = part1.SplitSpan(',').TryTake(out int x2, out int y2);
            minx = Math.Min(minx, x1);
            minx = Math.Min(minx, x2);
            maxx = Math.Max(maxx, x1);
            maxx = Math.Max(maxx, x2);
            miny = Math.Min(miny, y1);
            miny = Math.Min(miny, y2);
            maxy = Math.Max(maxy, y1);
            maxy = Math.Max(maxy, y2);
            lineSegments.Add(new LineSegment() { x1 = x1, y1 = y1, x2 = x2, y2 = y2 });
        }
        var grid = new int[maxx - minx + 1, maxy - miny + 1];
        for (int i = 0; i < lineSegments.Count; ++i) {
            var ls = lineSegments[i];
            var x1 = ls.x1;
            var x2 = ls.x2;
            var dx = Math.Sign(x2 - x1);

            var y1 = ls.y1;
            var y2 = ls.y2;
            var dy = Math.Sign(y2 - y1);
            while (true) {
                grid[x1 - minx, y1 - miny] += 1;
                if (grid[x1 - minx, y1 - miny] == 2) {
                    result++;
                }
                if (x1 == x2 && y1 == y2)
                    break;
                x1 += dx;
                y1 += dy;
            }
        }
        return result;
    }
}
