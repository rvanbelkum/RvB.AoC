namespace RvB.AoC2024;

public class Day20 : AoCDay {
    private static IEnumerable<(GridPos Pos, int Distance)> GetNext(Grid<char> grid, GridPos pos) {
        foreach (var n in grid.GetOrthogonalNeighbors(pos)) {
            if (grid[n] != '#') {
                yield return (n, 1);
            }
        }
    }

    private static int GetCheats(Grid<char> grid, GridPos source, Dictionary<GridPos, int> distances, int maxCheatLength, int maxDistance) {
        var count = 0;
        for (var dRow = -maxCheatLength; dRow <= maxCheatLength; dRow += 1) {
            for (var dCol = -maxCheatLength + Math.Abs(dRow); dCol <= maxCheatLength - Math.Abs(dRow); dCol += 1) {
                var pos = source.Shift(dCol, dRow);
                if (grid.InBounds(pos) && grid[pos] == '.') {
                    var dist = Math.Abs(dRow) + Math.Abs(dCol);
                    if (dist + distances[pos] <= maxDistance)
                        count += 1;
                }
            }
        }
        return count;
    }

    private static int GetCheatPathCount(Grid<char> grid, IEnumerable<(GridPos Node, int Distance)> minPath, Dictionary<GridPos, int> distances, int maxCheatLength, int maxDistance) {
        var cheatCount = 0;
        foreach (var (pos, dist) in minPath) {
            cheatCount += GetCheats(grid, pos, distances, maxCheatLength, maxDistance - dist);
        }
        return cheatCount;
    }

    private static int CalcCheatPathCount(PuzzleInput input, int maxCheatLength, int minSave) {
        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        var start = grid.Where(c => c.Value == 'S').Select(c => c.Pos).First();
        var end = grid.Where(c => c.Value == 'E').Select(c => c.Pos).First();
        grid[start] = grid[end] = '.';

        var minPath = Dijkstra.GetMinimalPath(start, end, n => GetNext(grid, n), 0);
        var minPathLength = minPath.Last().Distance;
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
