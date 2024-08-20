namespace RvB.AoC2023;

using Segment = (GridPos Begin, GridPos End);

public class Day23 : AoCDay {
    enum CellTypeDay23 : byte {
        Path,
        Forest,
        SlopeUp,
        SlopeRight,
        SlopeDown,
        SlopeLeft
    }
    static Dictionary<char, CellTypeDay23> s_mapping = new() {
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
                var n = grid.GetOrthogonalNeighborsPos(pos, Filter, neighbors);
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

        var grid = GridFactory.CreateEnumGrid(input, s_mapping);
        var start = grid.GetRow(0).Where(c => c.Value == CellTypeDay23.Path).Select(c => (c.Col, 0)).First();
        var end = grid.GetRow(grid.Height - 1).Where(c => c.Value == CellTypeDay23.Path).Select(c => (c.Col, grid.Height - 1)).First();

        result = LongestPath(grid, start, end);

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        var startPos = grid.GetRow(0).Where(c => c.Value == '.').Select(c => (c.Col, 0)).First();
        var endPos = grid.GetRow(grid.Height - 1).Where(c => c.Value == '.').Select(c => (c.Col, grid.Height - 1)).First();

        var junctions = grid
            .Where(c => c.Value != '#' && grid.GetOrthogonalNeighbors(c.Pos).Where(n => grid[n] != '#').Count() > 2)
            .Select(c => c.Pos)
            .ToHashSet();
        junctions.Add(startPos);
        junctions.Add(endPos);

        Dictionary<Segment, int> segments = [];
        foreach (var junction in junctions.Where(j => j != endPos)) {
            Queue<(GridPos Pos, HashSet<GridPos> Path)> toDo = [];
            toDo.Enqueue((junction, [junction]));
            while (toDo.TryDequeue(out var item)) {
                var (pos, path) = item;
                foreach (var neighbor in grid.GetOrthogonalNeighbors(pos).Where(n => grid[n] != '#')) {
                    if (path.Contains(neighbor))
                        continue;
                    if (pos != neighbor && neighbor != startPos && junctions.Contains(neighbor)) {
                        var segment = (junction, neighbor);
                        if (!segments.TryGetValue(segment, out var distance) || path.Count > distance) {
                            segments[segment] = path.Count;
                        }
                        continue;
                    }
                    toDo.Enqueue((neighbor, [neighbor, .. path]));
                }
            }
        }

        var segmentsByBegin = new Dictionary<GridPos, (long Bit, HashSet<(GridPos End, int Length)> Segments)>();
        long nextBit = 1;
        foreach (var segment in segments.Keys) {
            if (!segmentsByBegin.TryGetValue(segment.Begin, out var s)) {
                s = (nextBit, []);
                nextBit <<= 1;
                segmentsByBegin[segment.Begin] = s;
            }
            s.Segments.Add((segment.End, segments[segment]));
        }

        var endSegment = segments.Keys.First(s => s.End == endPos);

        Queue<(GridPos, long PathBits, int Distance)> queue = [];
        queue.Enqueue((startPos, 0, 0));

        while (queue.TryDequeue(out var item)) {
            var (pos, path, dist) = item;
            if (pos == endSegment.Begin) {
                result = Math.Max(result, dist + segments[endSegment]);
            } else {
                var bit = segmentsByBegin[pos].Bit;
                if ((path & bit) != 0) {
                    continue;
                }
                foreach (var (s, l) in segmentsByBegin[pos].Segments) {
                    queue.Enqueue((s, path | bit, dist + l));
                }
            }
        }
        return result;
    }
}
