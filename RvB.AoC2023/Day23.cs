namespace RvB.AoC2023;

public class Day23 : AoCDay {
    private enum CellTypeDay23 : byte {
        Path,
        Forest,
        SlopeUp,
        SlopeRight,
        SlopeDown,
        SlopeLeft
    }

    private static readonly Dictionary<char, CellTypeDay23> s_mapping = new() {
        { '.', CellTypeDay23.Path },
        { '#', CellTypeDay23.Forest },
        { '^', CellTypeDay23.SlopeUp },
        { '>', CellTypeDay23.SlopeRight },
        { 'v', CellTypeDay23.SlopeDown },
        { '<', CellTypeDay23.SlopeLeft }
    };

    static int LongestPath(Grid<CellTypeDay23> grid, GridPos pos, GridPos end) {
        Queue<(GridPos, HashSet<GridPos>)> todo = [];
        todo.Enqueue((pos, []));

        var neighbors = new GridPos[4];

        HashSet<GridPos> visited;
        HashSet<GridPos> longest = [];
        while (todo.TryDequeue(out var item)) {
            (pos, visited) = item;
            if (pos == end) {
                if (visited.Count > longest.Count)
                    longest = visited;
                continue;
            }
            visited.Add(pos);
            if (grid[pos] != CellTypeDay23.Path) {
                (int X, int Y) = grid[pos] switch {
                    CellTypeDay23.SlopeRight => (1, 0),
                    CellTypeDay23.SlopeLeft => (-1, 0),
                    CellTypeDay23.SlopeUp => (0, -1),
                    _ => (0, 1)
                };
                pos = (pos.Col + X, pos.Row + Y);
                if (!visited.Contains(pos))
                    todo.Enqueue((pos, visited));
            } else {
                var n = grid.GetCardinalNeighborsPos(pos, Filter, neighbors);
                if (n == 1) {
                    todo.Enqueue((neighbors[0], visited));
                } else {
                    for (int i = 0; i < n; ++i) {
                        todo.Enqueue((neighbors[i], new(visited)));
                    }
                }
            }
        }
        return longest.Count;

        bool Filter(CellTypeDay23 c, GridPos p) => c != CellTypeDay23.Forest && !visited.Contains(p);
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateEnumGrid(input.AsStringRange(), s_mapping);
        var start = grid.GetRow(0).Where(c => c.Value == CellTypeDay23.Path).Select(c => (c.Col, 0)).First();
        var end = grid.GetRow(grid.Height - 1).Where(c => c.Value == CellTypeDay23.Path).Select(c => (c.Col, grid.Height - 1)).First();

        result = LongestPath(grid, start, end);

        return result;
    }

    public override object Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var startPos = grid.GetRow(0).Where(c => c.Value == '.').Select(c => (c.Col, 0)).First();
        var endPos = grid.GetRow(grid.Height - 1).Where(c => c.Value == '.').Select(c => (c.Col, grid.Height - 1)).First();

        var junctions = grid
            .Where(c => c.Value != '#' && grid.GetCardinalNeighbors(c.Pos).Count(n => grid[n] != '#') > 2)
            .Select(c => c.Pos)
            .ToHashSet();
        junctions.Add(startPos);
        junctions.Add(endPos);

        var junctionIds = junctions.Index().ToDictionary(j => j.Item, j => 1L << j.Index);

        var segmentsByStart = new Dictionary<long, List<(long End, int Length)>>(64);

        long endJunctionId = 0;
        int endSegmentLen = 0;

        Queue<(GridPos Pos, HashSet<GridPos> Path)> toDo = [];
        foreach (var junction in junctions.Where(j => j != endPos)) {
            var segments = new List<(long End, int Length)>();
            toDo.Clear();
            toDo.Enqueue((junction, [junction]));
            while (toDo.TryDequeue(out var item)) {
                var (pos, path) = item;
                foreach (var neighbor in grid.GetCardinalNeighbors(pos)) {
                    if (grid[neighbor] == '#' || path.Contains(neighbor))
                        continue;
                    if (neighbor != startPos && junctions.Contains(neighbor)) {
                        segments.Add((junctionIds[neighbor], path.Count));
                        if (neighbor == endPos) {
                            endJunctionId = junctionIds[junction];
                            endSegmentLen = path.Count;
                        }
                        continue;
                    }
                    toDo.Enqueue((neighbor, [neighbor, .. path]));
                }
            }
            segmentsByStart[junctionIds[junction]] = segments;
        }

        // Prune segements, see: https://www.reddit.com/r/adventofcode/comments/18oy4pc/2023_day_23_solutions/kfyvp2g
        var startId = junctionIds[startPos];
        var visited = new HashSet<long>();
        Queue<long> toDo2 = [];
        toDo2.Enqueue(startId);
        while (toDo2.TryDequeue(out var item)) {
            if (!visited.Add(item))
                continue;
            Debug.Assert(segmentsByStart[item].Count <= 3);
            foreach (var (end, length) in segmentsByStart[item]) {
                if (segmentsByStart.TryGetValue(end, out var segments)) {
                    if (segments.Count <= 3) {
                        segments.Remove((item, length));
                        toDo2.Enqueue(end);
                    }
                }
            }
        }

        long result = 0;
        Queue<(long JunctionId, long PathJunctionIds, int Distance)> queue = new(1 << 10);
        queue.Enqueue((junctionIds[startPos], 0, 0));
        while (queue.TryDequeue(out var item)) {
            var (junctionId, path, dist) = item;
            if (junctionId == endJunctionId) {
                result = Math.Max(result, dist + endSegmentLen);
            } else {
                foreach (var (endId, length) in segmentsByStart[junctionId]) {
                    if ((path & endId) == 0) {
                        queue.Enqueue((endId, path | endId, dist + length));
                    }
                }
            }
        }
        return result;
    }
}
