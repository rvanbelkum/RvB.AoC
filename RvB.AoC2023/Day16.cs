namespace RvB.AoC2023;

public class Day16 : AoCDay {
    static void Track(Grid<char> grid, int[,] output, int x, int y, int dx, int dy) {
        if (x < 0 || x >= grid.Width || y < 0 || y >= grid.Height)
            return;

        var key = 1 << dx + 1 + (dy + 1 << 2);
        if ((output[y, x] & key) == key) {
            return;
        }
        output[y, x] |= key;

        var x1 = x + dx;
        var y1 = y + dy;
        var c = grid[x, y];
        if (c == '.' || dx != 0 && c == '-' || dy != 0 && c == '|') {
            Track(grid, output, x1, y1, dx, dy);
            return;
        }
        if (c == '-') {
            Track(grid, output, x1, y, 1, 0);
            Track(grid, output, x1, y, -1, 0);
            return;
        }
        if (c == '|') {
            Track(grid, output, x, y1, 0, 1);
            Track(grid, output, x, y1, 0, -1);
            return;
        }
        if (c == '/') {
            /*
             * dx=1  dy=0  => dx=0 dy=-1
             * dx=-1 dy=0  => dx=0 dy=1
             * dx=0  dy=1  => dx=-1 dy=0
             * dx=0  dy=-1 => dx=1 dy=0
             */
            if (dx != 0)
                Track(grid, output, x, y - dx, 0, -dx);
            else
                Track(grid, output, x - dy, y, -dy, 0);
            return;
        }
        if (c == '\\') {
            /*
             * dx=1  dy=0  => dx=0 dy=1
             * dx=-1 dy=0  => dx=0 dy=-1
             * dx=0  dy=1  => dx=1 dy=0
             * dx=0  dy=-1 => dx=-1 dy=0
             */
            if (dx != 0)
                Track(grid, output, x, y + dx, 0, dx);
            else
                Track(grid, output, x + dy, y, dy, 0);
            return;
        }
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateCharGrid(input.AsStringRange());

        var output = new int[grid.Height, grid.Width];

        Track(grid, output, 0, 0, 1, 0);

        for (var row = 0; row < output.GetLength(0); ++row) {
            for (var col = 0; col < output.GetLength(1); ++col) {
                if (output[row, col] != 0) {
                    grid[col, row] = '#';
                    result += 1;
                }
            }
        }
        return result;
    }

    static int Count(int[,] array) {
        int count = 0;
        for (var row = 0; row < array.GetLength(0); ++row) {
            for (var col = 0; col < array.GetLength(1); ++col) {
                if (array[row, col] != 0) {
                    count += 1;
                }
            }
        }
        return count;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateCharGrid(input.AsStringRange());

        for (var row = 0; row < grid.Height; ++row) {
            var output = new int[grid.Height, grid.Width];
            Track(grid, output, 0, row, 1, 0);
            result = Math.Max(result, Count(output));

            output = new int[grid.Height, grid.Width];
            Track(grid, output, grid.Width - 1, row, -1, 0);
            result = Math.Max(result, Count(output));
        }

        for (var col = 0; col < grid.Width; ++col) {
            var output = new int[grid.Height, grid.Width];
            Track(grid, output, col, 0, 0, 1);
            result = Math.Max(result, Count(output));

            output = new int[grid.Height, grid.Width];
            Track(grid, output, col, grid.Height - 1, 0, -1);
            result = Math.Max(result, Count(output));
        }

        return result;
    }
}
