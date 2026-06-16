namespace RvB.AoC2024;

public class Day20 : AoCDay {
    private static IEnumerable<(GridPos Pos, int Distance)> GetNext(Grid<char> grid, GridPos pos) {
        foreach (var n in grid.GetCardinalNeighbors(pos)) {
            if (grid[n] != '#') {
                yield return (n, 1);
            }
        }
    }

    private static int CountCheats(Grid<char> grid, GridPos source, Dictionary<GridPos, int> distances, int maxCheatLength, int maxDistance) {
        var count = 0;
        // Visit all open cells at most a manhattan distance of maxDistance away from source and determine if it's a potential cheat path end.
        for (var dRow = -maxCheatLength; dRow <= maxCheatLength; dRow += 1) {
            var cStart = Math.Max(-source.Col, -maxCheatLength + Math.Abs(dRow));
            var cEnd = Math.Min(maxCheatLength - Math.Abs(dRow), grid.Width - 1 - source.Col);
            for (var dCol = cStart; dCol <= cEnd; dCol += 1) {
                var pos = source.Move(dCol, dRow);
                if (grid.TryGetValue(pos, out var value) && value == '.') {
                    var dist = Math.Abs(dRow) + Math.Abs(dCol);
                    if (dist + distances[pos] <= maxDistance)
                        count += 1;
                }
            }
        }
        return count;
    }

    private static int GetCheatPathCount(Grid<char> grid, (GridPos Node, int Distance)[] minPath, Dictionary<GridPos, int> distances, int maxCheatLength, int maxDistance) {
        var cheatCount = 0;
        Parallel.ForEach(minPath, p => {
            var count = CountCheats(grid, p.Node, distances, maxCheatLength, maxDistance - p.Distance);
            Interlocked.Add(ref cheatCount, count);
        });
        return cheatCount;
    }

    private static int CalcCheatPathCount(PuzzleInput input, int maxCheatLength, int minSave) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var start = grid.Where(c => c.Value == 'S').Select(c => c.Pos).First();
        var end = grid.Where(c => c.Value == 'E').Select(c => c.Pos).First();
        grid[start] = grid[end] = '.';

        var minPath = Dijkstra.GetMinimalPath(start, end, n => GetNext(grid, n), 0).ToArray();
        var minPathLength = minPath[^1].Distance;
        var distances = minPath.ToDictionary(p => p.Node, p => minPathLength - p.Distance);
        return GetCheatPathCount(grid, minPath, distances, maxCheatLength, minPathLength - minSave);
    }

    public override object? Part1(PuzzleInput input) {
        return CalcCheatPathCount(input, 2, 100);
    }

    public override object? Part2(PuzzleInput input) {
        return CalcCheatPathCount(input, 20, 100);
    }
}
