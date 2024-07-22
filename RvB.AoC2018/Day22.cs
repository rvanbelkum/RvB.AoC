using System.Drawing;

namespace RvB.AoC2018;

class Day22 : AoCDay {
    public override object Part1(PuzzleInput input) {
        int depth = 8103;// 510;
        var start = new Point(0, 0);
        var target = new Point(9, 758);//10, 10);

        int[,] grid = new int[target.X + 1, target.Y + 1];
        int[] types = new int[3];
        int geoIndex = 0;
        for (int y = 0; y <= target.Y; ++y) {
            for (int x = 0; x <= target.X; ++x) {
                var p = new Point(x, y);
                if (p == start || p == target) {
                    geoIndex = 0;
                } else if (p.Y == 0) {
                    geoIndex = p.X * 16807;
                } else if (p.X == 0) {
                    geoIndex = p.Y * 48271;
                } else {
                    geoIndex = grid[p.X - 1, p.Y] * grid[p.X, p.Y - 1];
                }
                int erosionLevel = (geoIndex + depth) % 20183;
                grid[x, y] = erosionLevel;
                types[erosionLevel % 3]++;
            }
        }
        return types[1] + 2 * types[2];
    }

    class Path {
        public Point Coord { get; }
        public int Payload { get; }
        public Path? Prev { get; }
        public (int, int, int) Key => (Coord.X, Coord.Y, Payload);
        public Path(Point coord, int payload) {
            Coord = coord;
            Payload = payload;
        }
        public Path(Path prev, Point coord, int payload) {
            Prev = prev;
            Coord = coord;
            Payload = payload;
        }
    }

    public IEnumerable<Point> GetNeighbors(Point p) {
        yield return new Point(p.X, p.Y + 1);
        yield return new Point(p.X + 1, p.Y);
        if (p.X > 0)
            yield return new Point(p.X - 1, p.Y);
        if (p.Y > 0)
            yield return new Point(p.X, p.Y - 1);
    }

    public override object Part2(PuzzleInput input) {
        int depth = 8103; // 510;
        var start = new Point(0, 0);
        var target = new Point(9, 758); //Point(10, 10);

        int width = target.X + 1000;
        int height = target.Y + 500;

        int[,] grid = new int[width, height];
        int[] types = new int[3];
        int geoIndex = 0;
        for (int y = 0; y < height; ++y) {
            for (int x = 0; x < width; ++x) {
                var p = new Point(x, y);
                if (p == start || p == target) {
                    geoIndex = 0;
                } else if (p.Y == 0) {
                    geoIndex = p.X * 16807;
                } else if (p.X == 0) {
                    geoIndex = p.Y * 48271;
                } else {
                    geoIndex = grid[p.X - 1, p.Y] * grid[p.X, p.Y - 1];
                }
                int erosionLevel = (geoIndex + depth) % 20183;
                grid[x, y] = erosionLevel;
                types[erosionLevel % 3]++;
            }
        }
        const int rocky = 0;
        const int wet = 1;
        const int narrow = 2;
        const int neither = 0;
        const int torch = 1;
        const int climbinggear = 2;

        var paths = new PriorityQueue<Path, int>();
        paths.Enqueue(new Path(start, torch), 0);

        var visited = new HashSet<(int, int, int)>();
        int minDist = int.MaxValue;
        while (paths.TryDequeue(out var path, out var dist)) {
            if (!visited.Add(path.Key))
                continue;

            if (dist >= minDist)
                continue;
            if (path.Coord == target) {
                if (path.Payload != torch)
                    dist += 7;
                minDist = Math.Min(minDist, dist);
                continue;
            }

            foreach (var q in GetNeighbors(path.Coord)) {
                int sourceType = grid[path.Coord.X, path.Coord.Y] % 3;
                switch (grid[q.X, q.Y] % 3) {
                    case rocky: {
                        if (sourceType != wet) {
                            var newDist = dist + 1 + (path.Payload == torch ? 0 : 7);
                            paths.Enqueue(new Path(path, q, torch), newDist);
                        }
                        if (sourceType != narrow) {
                            var newDist = dist + 1 + (path.Payload == climbinggear ? 0 : 7);
                            paths.Enqueue(new Path(path, q, climbinggear), newDist);
                        }
                        break;
                    }
                    case wet: {
                        if (sourceType != rocky) {
                            var newDist = dist + 1 + (path.Payload == neither ? 0 : 7);
                            paths.Enqueue(new Path(path, q, neither), newDist);
                        }
                        if (sourceType != narrow) {
                            var newDist = dist + 1 + (path.Payload == climbinggear ? 0 : 7);
                            paths.Enqueue(new Path(path, q, climbinggear), newDist);
                        }
                        break;
                    }
                    case narrow: {
                        if (sourceType != rocky) {
                            var newDist = dist + 1 + (path.Payload == neither ? 0 : 7);
                            paths.Enqueue(new Path(path, q, neither), newDist);
                        }
                        if (sourceType != wet) {
                            var newDist = dist + 1 + (path.Payload == torch ? 0 : 7);
                            paths.Enqueue(new Path(path, q, torch), newDist);
                        }
                        break;
                    }
                }
            }
        }
        return minDist;
    }
}
