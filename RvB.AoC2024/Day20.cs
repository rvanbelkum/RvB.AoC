namespace RvB.AoC2024;

public class Day20 : AoCDay {
    private static IEnumerable<(GridPos Pos, int Distance)> GetNext(Grid<char> grid, GridPos pos) {
        foreach (var n in grid.GetOrthogonalNeighbors(pos)) {
            if (grid[n] != '#') {
                yield return (n, 1);
            }
        }
    }

    private static int GetCheatPathCount(Grid<char> grid, IEnumerable<(GridPos Node, int Distance)> minPath, Dictionary<GridPos, int> distances, Dictionary<GridPos, Dictionary<GridPos, int>> knownCheats, int maxDistance) {
        HashSet<(GridPos, GridPos)> cheats = [];
        foreach (var (pos, dist) in minPath) {
            Dictionary<GridPos, int> saved = [];
            foreach (var cheat in knownCheats[pos]) {
                var totalDist = dist + cheat.Value + distances[cheat.Key];
                if (totalDist <= maxDistance) {
                    cheats.Add((pos, cheat.Key));
                }
            }
        }
        return cheats.Count;
    }

    private static Dictionary<GridPos, int> GetCheats(Grid<char> grid, GridPos source, int maxCheatLength) {
        Dictionary<GridPos, int> cheats = [];
        for (var dRow = -maxCheatLength; dRow <= maxCheatLength; dRow += 1) {
            for (var dCol = -maxCheatLength + Math.Abs(dRow); dCol <= maxCheatLength - Math.Abs(dRow); dCol += 1) {
                var pos = source.Shift(dCol, dRow);
                if (grid.InBounds(pos) && grid[pos] == '.') {
                    cheats[pos] = Math.Abs(dRow) + Math.Abs(dCol);
                }
            }
        }
        return cheats;
    }
    
    private int CalcCheatPathCount(PuzzleInput input, int MaximumCheat, int MinimumSave) {
        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        var start = grid.Where(c => c.Value == 'S').Select(c => c.Pos).First();
        var end = grid.Where(c => c.Value == 'E').Select(c => c.Pos).First();
        grid[start] = grid[end] = '.';

        var cheats = new Dictionary<GridPos, Dictionary<GridPos, int>>();
        foreach (var pos in grid.Where(c => c.Value == '.').Select(c => c.Pos)) {
            cheats[pos] = GetCheats(grid, pos, MaximumCheat);
        }

        var minPath = Dijkstra.GetMinimalPath(start, end, n => GetNext(grid, n), 0);
        var minPathLength = minPath.Last().Distance;
        var distances = minPath.ToDictionary(p => p.Node, p => minPathLength - p.Distance);
        return GetCheatPathCount(grid, minPath, distances, cheats, minPathLength - MinimumSave);
    }

    public override object? Part1(PuzzleInput input) {
        return CalcCheatPathCount(input, 2, 100);
    }

    public override object? Part2(PuzzleInput input) {
        return CalcCheatPathCount(input, 20, 100);
    }
}
