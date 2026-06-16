namespace RvB.AoC2024;

public class Day10 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateNumericGrid<int>(input.AsStringRange());
        var trailheads = grid.Where(c => c.Value == 0);
        var score = 0;
        foreach (var trailhead in trailheads) {
            foreach (var target in Dijkstra.CalcMinimalDistances(trailhead.Pos, NextNodes, 0)) {
                if (grid[target.Node] == 9) {
                    score += 1;
                }
            }
        }
        return score;

        IEnumerable<(GridPos, int)> NextNodes(GridPos node) {
            foreach (var n in grid.GetCardinalNeighbors(node)) {
                if (grid[n] == grid[node] + 1) {
                    yield return (n, 1);
                }
            }
        }
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateNumericGrid<int>(input.AsStringRange());
        var trailheads = grid.Where(c => c.Value == 0);
        var rating = 0;
        foreach (var trailhead in trailheads) {
            rating += CountUnqiuePaths(trailhead.Pos);
        }
        return rating;

        int CountUnqiuePaths(GridPos start) {
            int count = 0;
            foreach (var n in grid.GetCardinalNeighbors(start)) {
                if (grid[n] == grid[start] + 1) {
                    if (grid[n] == 9) {
                        count += 1;
                    } else {
                        count += CountUnqiuePaths(n);
                    }
                }
            }
            return count;
        }
    }
}
