namespace RvB.AoC2017;

public class Day03 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        /*
         * Corners
         * Ring n => (2n-1)^2 + 1 .. (2n+1)^2
         */
        var target = int.Parse(input.AsStringRange());
        var n = 1;
        while ((2 * n - 1) * (2 * n - 1) < target) {
            n += 1;
        }
        n -= 1;
        var x = target - ((2 * n - 1) * (2 * n - 1) + 1);
        x = x % (2 * n);
        return 2 * n - x - 1;
    }

    public override object? Part2(PuzzleInput input) {
        var target = int.Parse(input.AsStringRange());

        var grid = new SparseGrid<int>(1) { AutoGrow = SparseGridBehavior.AutogrowKeepSquare };
        var n = 0;
        var last = 1;
        grid[0, 0] = last;
        int x = 1;
        var y = 0;
        while (last < target) {
            n += 1;
            for (var dy = 0; dy < 2 * n; dy += 1) {
                var value = grid[x - 1, y + 1 - dy] + grid[x - 1, y - dy] + grid[x - 1, y - 1 - dy] + grid[x, y + 1 - dy];
                if (value > target)
                    return value;
                grid[x, y - dy] = value;
            }
            y -= 2 * n - 1;
            x -= 1;
            for (var dx = 0; dx < 2 * n; dx += 1) {
                var value = grid[x + 1 - dx, y + 1] + grid[x - dx, y + 1] + grid[x - 1 - dx, y + 1] + grid[x + 1 - dx, y];
                if (value > target)
                    return value;
                grid[x - dx, y] = value;
            }
            x -= 2 * n - 1;
            y += 1;
            for (var dy = 0; dy < 2 * n; dy += 1) {
                var value = grid[x + 1, y + 1 + dy] + grid[x + 1, y + dy] + grid[x + 1, y - 1 + dy] + grid[x, y - 1 + dy];
                if (value > target)
                    return value;
                grid[x, y + dy] = value;
            }
            y += 2 * n - 1;
            x += 1;
            for (var dx = 0; dx < 2 * n; dx += 1) {
                var value = grid[x + 1 + dx, y - 1] + grid[x + dx, y - 1] + grid[x - 1 + dx, y - 1] + grid[x - 1 + dx, y];
                if (value > target)
                    return value;
                grid[x + dx, y] = value;
            }
            x += 2 * n;
        }
        return null;
    }
}
