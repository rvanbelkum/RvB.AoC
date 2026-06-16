namespace RvB.AoC2021;

public class Day15 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var dist = Dijkstra.CalcMinimalDistance((0, 0), (grid.Width - 1, grid.Height - 1), GetNeighbors);
        return dist;

        IEnumerable<(GridPos, int)> GetNeighbors(GridPos pos) {
            foreach (var neighbor in grid.GetCardinalNeighbors(pos)) {
                yield return (neighbor, grid[neighbor] - '0');
            }
        }
    }

    public override object Part2(PuzzleInput input) {
        var originalGrid = GridFactory.CreateNumericGrid<int>(input.AsStringRange());
        var newGrid = new Grid<int>(originalGrid.Width * 5, originalGrid.Height * 5);

        for (var dy = 0; dy < 5; ++dy) {
            for (var dx = 0; dx < 5; ++dx) {
                for (int y = 0; y < originalGrid.Height; ++y) {
                    for (int x = 0; x < originalGrid.Width; ++x) {
                        var v = originalGrid[x, y] + dx + dy;
                        if (v > 9)
                            v = (v - 1) % 9 + 1;
                        newGrid[dx * originalGrid.Width + x, dy * originalGrid.Height + y] = v;
                    }
                }
            }
        }
        var dist = Dijkstra.CalcMinimalDistance((0, 0), (newGrid.Width - 1, newGrid.Height - 1), GetNeighbors);
        return dist;

        IEnumerable<(GridPos, int)> GetNeighbors(GridPos pos) {
            foreach (var neighbor in newGrid.GetCardinalNeighbors(pos)) {
                yield return (neighbor, newGrid[neighbor]);
            }
        }
    }
}
