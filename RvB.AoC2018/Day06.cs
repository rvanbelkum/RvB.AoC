using System.Drawing;

namespace RvB.AoC2018;

class Day06 : AoCDay {
    private int? GetAreaSize(Point p, Point min, Point max, List<Point> points) {
        int size = 0;

        var visited = new Dictionary<string, int>();
        var queue = new Queue<Point>();
        queue.Enqueue(p);
        while (queue.Count > 0) {
            var q = queue.Dequeue();
            string key = $"{q.Y}#{q.X}";
            if (visited.ContainsKey(key))
                continue;
            visited[key] = 1;
            int dist = Math.Abs(p.X - q.X) + Math.Abs(p.Y - q.Y);

            bool inArea = true;
            foreach (var r in points) {
                if (r.X != p.X || r.Y != p.Y) {
                    int dist2 = Math.Abs(r.X - q.X) + Math.Abs(r.Y - q.Y);
                    if (dist2 <= dist) { inArea = false; break; }
                }
            }
            if (inArea) {
                size++;
                for (int dy = -1; dy <= 1; dy++) {
                    for (int dx = -1; dx <= 1; dx++) {
                        if (dx != 0 || dy != 0) {
                            int y = q.Y + dy;
                            int x = q.X + dx;
                            if (x < min.X || x > max.X || y < min.Y || y > max.Y) {
                                return null;
                            }
                            queue.Enqueue(new Point(x, y));
                        }
                    }
                }
            }
        }
        return size;
    }

    public override object Part1(PuzzleInput input) {
        var points = new List<Point>();
        int minx = int.MaxValue, maxx = int.MinValue;
        int miny = int.MaxValue, maxy = int.MinValue;
        foreach (var coord in input.GetLinesAsSpans()) {
            var (xPart, yPart) = coord.SplitSpan(", ");
            int x = int.Parse(xPart);
            int y = int.Parse(yPart);
            minx = Math.Min(minx, x);
            maxx = Math.Max(maxx, x);
            miny = Math.Min(miny, y);
            maxy = Math.Max(maxy, y);
            points.Add(new Point(x, y));
        }
        int maxSize = int.MinValue;
        foreach (var p in points) {
            if (p.X != minx && p.X != maxx && p.Y != miny && p.Y != maxy) {
                int? size = GetAreaSize(p, new Point(minx, miny), new Point(maxx, maxy), points);
                if (size != null) {
                    maxSize = Math.Max(maxSize, size.Value);
                }
            }
        }
        return maxSize;
    }

    private static int GetSafePoints(List<Point> points, int maxDist) {
        int size = 0;

        var visited = new Dictionary<string, int>();
        var queue = new Queue<Point>();
        foreach (var p in points)
            queue.Enqueue(p);
        while (queue.Count > 0) {
            var q = queue.Dequeue();
            string key = $"{q.Y}#{q.X}";
            if (visited.ContainsKey(key))
                continue;
            visited[key] = 1;

            int sumDist = 0;
            foreach (var r in points) {
                sumDist += Math.Abs(r.X - q.X) + Math.Abs(r.Y - q.Y);
            }
            if (sumDist < maxDist) {
                size++;
                for (int dy = -1; dy <= 1; dy++) {
                    for (int dx = -1; dx <= 1; dx++) {
                        if (dx != 0 || dy != 0) {
                            int y = q.Y + dy;
                            int x = q.X + dx;
                            queue.Enqueue(new Point(x, y));
                        }
                    }
                }
            }
        }
        return size;
    }

    public override object Part2(PuzzleInput input) {
        var points = new List<Point>();
        int minx = int.MaxValue, maxx = int.MinValue;
        int miny = int.MaxValue, maxy = int.MinValue;
        foreach (var coord in input.GetLinesAsSpans()) {
            var (xPart, yPart) = coord.SplitSpan(", ");
            int x = int.Parse(xPart);
            int y = int.Parse(yPart);
            minx = Math.Min(minx, x);
            maxx = Math.Max(maxx, x);
            miny = Math.Min(miny, y);
            maxy = Math.Max(maxy, y);
            points.Add(new Point(x, y));
        }
        int maxSize = GetSafePoints(points, 10000);
        return maxSize;
    }
}
