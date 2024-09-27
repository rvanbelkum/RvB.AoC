namespace RvB.AoC2015;

public class Day18 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.Create(input.AsSpan(), c => c == '#');

        var tmpGrid = new Grid<bool>(grid.Width, grid.Height);
        for (var step = 0; step < 100; step += 1) {
            for (var y = 0; y < grid.Height; y += 1) {
                for (var x = 0; x < grid.Width; x += 1) {
                    var neighborsOn = grid.GetAllNeighbors((x, y), NeighborBehavior.Bounded).Count(p => grid[p]);
                    if (grid[x, y]) {
                        tmpGrid[x, y] = neighborsOn == 2 || neighborsOn == 3;
                    } else {
                        tmpGrid[x, y] = neighborsOn == 3;
                    }
                }
            }
            (grid, tmpGrid) = (tmpGrid, grid);
        }
        return grid.Count(c => c.Value);
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.Create(input.AsSpan(), c => c == '#');
        // Turn on all corner lights.
        grid[0, 0] = grid[0, grid.Height - 1] = grid[grid.Width - 1, 0] = grid[grid.Width - 1, grid.Height - 1] = true;

        var tmpGrid = new Grid<bool>(grid.Width, grid.Height);
        for (var step = 0; step < 100; step += 1) {
            for (var y = 0; y < grid.Height; y += 1) {
                for (var x = 0; x < grid.Width; x += 1) {
                    if ((x == 0 || x == grid.Width - 1) && (y == 0 || y == grid.Height - 1)) {
                        tmpGrid[x, y] = true;
                        continue;
                    }
                    var neighborsOn = grid.GetAllNeighbors((x, y), NeighborBehavior.Bounded).Count(p => grid[p]);
                    if (grid[x, y]) {
                        tmpGrid[x, y] = neighborsOn == 2 || neighborsOn == 3;
                    } else {
                        tmpGrid[x, y] = neighborsOn == 3;
                    }
                }
            }
            (grid, tmpGrid) = (tmpGrid, grid);
        }
        return grid.Count(c => c.Value);
    }
}
