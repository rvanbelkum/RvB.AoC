namespace RvB.AoC2023;

using Segment = (GridPos Start, GridPos End);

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
            .Where(c => c.Value != '#' && grid.GetCardinalNeighbors(c.Pos).Where(n => grid[n] != '#').Count() > 2)
            .Select(c => c.Pos)
            .ToHashSet();
        junctions.Add(startPos);
        junctions.Add(endPos);

        Dictionary<Segment, int> segmentLengths = [];
        Queue<(GridPos Pos, HashSet<GridPos> Path)> toDo = [];
        foreach (var junction in junctions.Where(j => j != endPos)) {
            toDo.Clear();
            toDo.Enqueue((junction, [junction]));
            while (toDo.TryDequeue(out var item)) {
                var (pos, path) = item;
                foreach (var neighbor in grid.GetCardinalNeighbors(pos)) {
                    if (grid[neighbor] == '#' || path.Contains(neighbor))
                        continue;
                    if (pos != neighbor && neighbor != startPos && junctions.Contains(neighbor)) {
                        var segment = (junction, neighbor);
                        if (!segmentLengths.TryGetValue(segment, out var distance) || path.Count > distance) {
                            segmentLengths[segment] = path.Count;
                        }
                        continue;
                    }
                    toDo.Enqueue((neighbor, [neighbor, .. path]));
                }
            }
        }

        var segmentsByStart = new Dictionary<int, (long Bit, HashSet<(int End, int Length)> Segments)>(64);
        long nextBit = 1;
        foreach (var segment in segmentLengths.Keys) {
            var start = GridPosToInt(segment.Start);
            if (!segmentsByStart.TryGetValue(start, out var s)) {
                s = (nextBit, []);
                nextBit <<= 1;
                segmentsByStart[start] = s;
            }
            s.Segments.Add((GridPosToInt(segment.End), segmentLengths[segment]));
        }

        var endSegment = segmentLengths.Keys.First(s => s.End == endPos);
        var endSegmentStart = GridPosToInt(endSegment.Start);
        var endSegmentLen = segmentLengths[endSegment];

        List<(int Pos, long PathBits, int Distance)> queue = new(1 << 26) {
            (GridPosToInt(startPos), 0, 0)
        };

        long result = 0;
        int idx = 0;
        int maxL = 0;
        while (idx < queue.Count) {
            maxL = Math.Max(maxL, queue.Count);
            var (pos, path, dist) = queue[idx++];
            if (pos == endSegmentStart) {
                result = Math.Max(result, dist + endSegmentLen);
            } else {
                var (bit, segments) = segmentsByStart[pos];
                if ((path & bit) != 0) {
                    continue;
                }
                foreach (var (end, length) in segments) {
                    queue.Add((end, path | bit, dist + length));
                }
            }
        }
        return result;

        static int GridPosToInt(GridPos pos) => pos.Col << 16 | pos.Row;
    }
}
