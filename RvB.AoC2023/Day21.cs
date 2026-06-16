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
        var start = grid.Where(c => c.Value == 'S').First();
        grid[start.Pos] = '.';

        result = Process(grid, start.Pos, steps);

        return result;
    }

    private static long[] ProcessInfinite(Grid<char> grid, GridPos start, int[] stepCounts) {
        long[] result = new long[stepCounts.Length];
        int idx = 0;
        HashSet<GridPos> lastCells = new(131072) { start };
        HashSet<GridPos> nextLastCells = new(131072);
        var max = stepCounts.Max();
        for (int step = 1; step <= max; step++) {
            foreach (var lastPos in lastCells) {
                foreach (var delta in Neighbors.GetCardinalNeighbors(lastPos)) {
                    var (col, row) = delta;
                    if ((uint)col >= (uint)grid.Width) {
                        col = col.Modulo(grid.Width);
                    }
                    if ((uint)row >= (uint)grid.Height) {
                        row = row.Modulo(grid.Height);
                    }
                    if (grid[col, row] == '.') {
                        nextLastCells.Add(delta);
                    }
                }
            }
            (lastCells, nextLastCells) = (nextLastCells, lastCells);
            nextLastCells.Clear();
            if (step == stepCounts[idx]) {
                result[idx++] = lastCells.Count;
            }
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        int n = 26_501_365;

        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var start = grid.First(c => c.Value == 'S');
        grid[start.Pos] = '.';

        //  The input has a number of properties which together allow for an analytic
        //  solution without the need for purely naive simulation: 
        //    - The grid is square
        //    - The start is in the center of the grid
        //    - The row and column running through the center of the grid are entirely empty
        //    - After reaching the boundary of the first grid, which due to the above constraint
        //      happens in exactly <grid size / 2> steps, the remaining number of steps to
        //      simulate has no residue modulo the grid size
        //
        var x0 = grid.Width / 2;
        var dx = grid.Width;
        long[] ys = ProcessInfinite(grid, start.Pos, [x0, x0 + dx, x0 + 2 * dx]);

        //  Solve a system of equations to obtain the quadratic coefficients a, b, and c:
        //  (1) y0 = c, (2) y1 = a + b + c, (3) y2 = 4a + b + c
        //  
        var c = ys[0];
        var b = (4 * ys[1] - ys[2] - 3 * ys[0]) / 2;
        var a = ys[1] - ys[0] - b;

        var x = (n - x0) / dx;
        result = a * x * x + b * x + c;

        return result;
    }
}
