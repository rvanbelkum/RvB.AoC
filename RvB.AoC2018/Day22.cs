using System.Diagnostics.CodeAnalysis;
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

    class Path : IComparer<Path> {
        public Point Coord;
        public int Payload;
        public int Dist;
        public Path? Prev;
        public string Key { get { return $"({Coord.X},{Coord.Y}):{Payload}"; } }
        public Path(Point coord, int payload, int dist) {
            Coord = coord;
            Payload = payload;
            Dist = dist;
        }
        public Path(Path prev, Point coord, int payload, int dist) {
            Prev = prev;
            Coord = coord;
            Payload = payload;
            Dist = dist;
        }

        public int Compare(Path? x, Path? y) {
            if (x == null) {
                if (y == null) {
                    return 0;
                }
                return -1;
            } else {
                if (y == null) {
                    return -1;
                }
                return x.Dist.CompareTo(y.Dist);
            }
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

    class PathCompare : IComparer<Path> {
        public int Compare([AllowNull] Path x, [AllowNull] Path y) {
            if (x == null) {
                if (y == null) {
                    return 0;
                }
                return -1;
            } else {
                if (y == null) {
                    return -1;
                }
                return x.Dist.CompareTo(y.Dist);
            }
        }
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
        paths.Enqueue(new Path(start, torch, 0), 0);

        var visited = new HashSet<string>();
        int minDist = int.MaxValue;
        while (paths.Count > 0) {
            Path path = paths.Dequeue();
            if (visited.Contains(path.Key))
                continue;
            visited.Add(path.Key);

            int dist = path.Dist;
            if (dist >= minDist)
                continue;
            if (path.Coord == target) {
                var p = path;
                string s = "";
                while (p != null) {
                    s = $"({p.Coord.X},{p.Coord.Y}):{p.Dist}[{p.Payload}]\r\n" + s;
                    p = p.Prev;
                }
                Console.WriteLine(s);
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
                            var newDist = path.Dist + 1 + (path.Payload == torch ? 0 : 7);
                            paths.Enqueue(new Path(path, q, torch, newDist), newDist);
                        }
                        if (sourceType != narrow) {
                            var newDist = path.Dist + 1 + (path.Payload == climbinggear ? 0 : 7);
                            paths.Enqueue(new Path(path, q, climbinggear, newDist), newDist);
                        }
                        break;
                    }
                    case wet: {
                        if (sourceType != rocky) {
                            var newDist = path.Dist + 1 + (path.Payload == neither ? 0 : 7);
                            paths.Enqueue(new Path(path, q, neither, newDist), newDist);
                        }
                        if (sourceType != narrow) {
                            var newDist = path.Dist + 1 + (path.Payload == climbinggear ? 0 : 7);
                            paths.Enqueue(new Path(path, q, climbinggear, newDist), newDist);
                        }
                        break;
                    }
                    case narrow: {
                        if (sourceType != rocky) {
                            var newDist = path.Dist + 1 + (path.Payload == neither ? 0 : 7);
                            paths.Enqueue(new Path(path, q, neither, newDist), newDist);
                        }
                        if (sourceType != wet) {
                            var newDist = path.Dist + 1 + (path.Payload == torch ? 0 : 7);
                            paths.Enqueue(new Path(path, q, torch, newDist), newDist);
                        }
                        break;
                    }
                }
            }
        }
        return minDist;
    }
}
