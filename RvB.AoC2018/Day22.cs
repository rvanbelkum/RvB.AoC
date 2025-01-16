using Point = (int X, int Y);
using Node = ((int X, int Y) Pos, int Payload);

namespace RvB.AoC2018;
class Day22 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var (line1, line2) = input.GetLines();
        line1.SplitSpan(' ').Skip(1).TryTake(out int depth);
        Point start = (0, 0);
        line2.SplitSpan(' ').Last().SplitSpan(',').TryTake(out int xTarget, out int yTarget);
        Point target = (xTarget, yTarget);

        int[,] grid = new int[target.X + 1, target.Y + 1];
        int[] types = new int[3];
        int geoIndex = 0;
        for (int y = 0; y <= target.Y; ++y) {
            for (int x = 0; x <= target.X; ++x) {
                Point p = (x, y);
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

    const int Rocky = 0;
    const int Wet = 1;
    const int Narrow = 2;
    const int Neither = 0;
    const int Torch = 1;
    const int ClimbingGear = 2;

    private static readonly Dictionary<(int, int), int[]> s_transitions = new() {
        { (Rocky, Rocky), [Torch, ClimbingGear] },
        { (Narrow, Rocky), [Torch] },
        { (Wet, Rocky), [ClimbingGear] },

        { (Rocky, Wet), [ClimbingGear] },
        { (Narrow, Wet), [Neither] },
        { (Wet, Wet), [Neither, ClimbingGear] },

        { (Rocky, Narrow), [Torch] },
        { (Narrow, Narrow), [Rocky, Torch] },
        { (Wet, Narrow), [Neither] },
    };

    public override object Part2(PuzzleInput input) {
        var (line1, line2) = input.GetLines();
        line1.SplitSpan(' ').Skip(1).TryTake(out int depth);
        GridPos start = (0, 0);
        line2.SplitSpan(' ').Last().SplitSpan(',').TryTake(out int xTarget, out int yTarget);
        GridPos target = (xTarget, yTarget);

        int width = target.Col + 1000;
        int height = target.Row + 500;
        int geoIndex = 0;

        var grid = new Grid<int>(width, height);
        foreach (var (value, pos) in grid) {
            if (pos == start || pos == target) {
                geoIndex = 0;
            } else if (pos.Row == 0) {
                geoIndex = pos.Col * 16807;
            } else if (pos.Col == 0) {
                geoIndex = pos.Row * 48271;
            } else {
                geoIndex = grid[pos.Col - 1, pos.Row] * grid[pos.Col, pos.Row - 1];
            }
            int erosionLevel = (geoIndex + depth) % 20183;
            grid[pos] = erosionLevel;
        }

        Node startNode = (start, Torch);
        return Dijkstra.CalcMinimalDistance(startNode, n => n.Pos == target, n => GetNext(grid, target, n), 0);


        static IEnumerable<(Node, int)> GetNext(Grid<int> grid, GridPos target, Node current) {
            var sourceType = grid[current.Pos] % 3;
            foreach (var neighbor in grid.GetOrthogonalNeighbors(current.Pos)) {
                foreach (var newPayload in s_transitions[(sourceType, grid[neighbor] % 3)]) {
                    var dist = 1;
                    if (current.Payload != newPayload) {
                        dist += 7;
                    }
                    if (neighbor == target && newPayload != Torch) {
                        dist += 7;
                    }
                    yield return ((neighbor, newPayload), dist);
                }
            }
        }
    }
}
