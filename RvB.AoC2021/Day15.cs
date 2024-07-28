using RvB.Graphs;

namespace RvB.AoC2021;

public class Day15 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var charGrid = GridFactory.CreateCharGrid(input.AsSpan());

        IEnumerable<((int, int), int)> GetNeighbors((int X, int Y) n) {
            foreach (var (dx, dy) in Neighbors.OrthogonalNeighbors) {
                var x = n.X + dx;
                var y = n.Y + dy;
                if (y >= 0 && y < charGrid.Height && x >= 0 && x < charGrid.Width) {
                    yield return ((x, y), charGrid[x, y] - '0');
                }
            }
        }
        var dist = Dijkstra.CalcMinimalDistance((0, 0), (charGrid.Width - 1, charGrid.Height - 1), GetNeighbors);
        return dist;
    }

    public override object Part2(PuzzleInput input) {
        var tmpGrid = input.Text.Split(["\r\n", "\n"], StringSplitOptions.None).Select(l => l.ToCharArray().Select(c => c - '0').ToArray()).ToArray();
        var grid = new int[5 * tmpGrid.Length, 5 * tmpGrid[0].Length];
        for (var dy = 0; dy < 5; ++dy) {
            for (var dx = 0; dx < 5; ++dx) {
                for (int y = 0; y < tmpGrid.Length; ++y) {
                    for (int x = 0; x < tmpGrid[y].Length; ++x) {
                        var v = tmpGrid[y][x] + dx + dy;
                        if (v > 9)
                            v = (v - 1) % 9 + 1;
                        grid[dy * tmpGrid.Length + y, dx * tmpGrid[y].Length + x] = v;
                    }
                }
            }
        }

        IEnumerable<((int, int), long)> GetNeighbors((int X, int Y) n) {
            foreach (var (dx, dy) in Neighbors.OrthogonalNeighbors) {
                var x = n.X + dx;
                var y = n.Y + dy;
                if (y >= 0 && y < grid.GetLength(0) && x >= 0 && x < grid.GetLength(1)) {
                    yield return ((x, y), grid[y, x]);
                }
            }
        }
        var dist = Dijkstra.CalcMinimalDistance((0, 0), (grid.GetLength(1) - 1, grid.GetLength(0) - 1), GetNeighbors);
        return dist;
    }
}
