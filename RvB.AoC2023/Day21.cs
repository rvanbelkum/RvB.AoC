namespace RvB.AoC2023;

public class Day21 : AoCDay {
    private static int Process(Grid<char> grid, GridPos start, int stepCount) {
        HashSet<GridPos> lastCells = [start];
        for (int step = 0; step < stepCount; step++) {
            HashSet<GridPos> nextLastCells = [];
            foreach (var lastCell in lastCells) {
                foreach (var neighbor in grid.GetCardinalNeighbors(lastCell)) {
                    if (grid[neighbor] == '.') {
                        nextLastCells.Add(neighbor);
                    }
                }
            }
            lastCells = nextLastCells;
        }
        return lastCells.Count;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        int steps = 64;

        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var start = grid.First(c => c.Value == 'S');
        grid[start.Pos] = '.';

        result = Process(grid, start.Pos, steps);

        return result;
    }

    private static IEnumerable<int> GetReachableCounts(Grid<char> grid, GridPos start, int maxSteps) {
        var data = grid.GetData2D();
        HashSet<GridPos> reachable = new(131072) { start };
        HashSet<GridPos> nextReachable = new(131072);
        yield return reachable.Count;
        var w = grid.Width;
        var h = grid.Height;
        while (--maxSteps > 0) {
            foreach (var pos in reachable) {
                foreach (var delta in Neighbors.CardinalNeighbors) {
                    var nPos = pos.Shift(delta);
                    if (data[nPos.Col.Modulo(w), nPos.Row.Modulo(h)] == '.') {
                        nextReachable.Add(nPos);
                    }
                }
            }
            (reachable, nextReachable) = (nextReachable, reachable);
            nextReachable.Clear();
            yield return reachable.Count;
        }
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        int n = 26_501_365;

        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var startPos = grid.First(c => c.Value == 'S').Pos;
        grid[startPos] = '.';

        // The input has a number of properties which together allow for an analytic solution without the need for purely naive simulation: 
        // - The grid is square
        // - The start is in the center of the grid
        // - The row and column running through the center of the grid are entirely empty
        // - After reaching the boundary of the first grid, which due to the above constraint happens in exactly <grid size / 2> steps,
        //   the remaining number of steps to simulate has no residue modulo the grid size

        var x0 = grid.Width / 2;
        var dx = grid.Width;

        var values = GetReachableCounts(grid, startPos, x0 + 2 * dx + 1).ToArray();

        long ys0 = values[x0];
        long ys1 = values[x0 + dx];
        long ys2 = values[x0 + dx + dx];

        //  Solve a system of equations to obtain the quadratic coefficients a, b, and c:
        //  (1) y0 = c, (2) y1 = a + b + c, (3) y2 = 4a + b + c

        var c = ys0;
        var b = (4 * ys1 - ys2 - 3 * ys0) / 2;
        var a = ys1 - ys0 - b;

        var x = (n - x0) / dx;
        result = a * x * x + b * x + c;

        return result;
    }
}
