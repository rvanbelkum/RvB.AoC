namespace RvB.AoC2015;

public class Day18 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.Create(input.AsStringRange(), c => c == '#');

        var tmpGrid = new Grid<bool>(grid.Width, grid.Height);
        for (var step = 0; step < 100; step += 1) {
            foreach (var (value, pos) in grid) {
                var neighborsOn = grid.CountAllNeighbors(pos, v => v);
                if (value) {
                    tmpGrid[pos] = neighborsOn == 2 || neighborsOn == 3;
                } else {
                    tmpGrid[pos] = neighborsOn == 3;
                }
            }
            (grid, tmpGrid) = (tmpGrid, grid);
        }
        return grid.Count(c => c.Value);
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.Create(input.AsStringRange(), c => c == '#');
        // Turn on all corner lights.
        grid[0, 0] = grid[0, grid.Height - 1] = grid[grid.Width - 1, 0] = grid[grid.Width - 1, grid.Height - 1] = true;

        var tmpGrid = new Grid<bool>(grid.Width, grid.Height);
        for (var step = 0; step < 100; step += 1) {
            foreach (var (value, pos) in grid) {
                if ((pos.Col == 0 || pos.Col == grid.Width - 1) && (pos.Row == 0 || pos.Row == grid.Height - 1)) {
                    tmpGrid[pos] = true;
                    continue;
                }
                var neighborsOn = grid.CountAllNeighbors(pos, v => v);
                if (value) {
                    tmpGrid[pos] = neighborsOn == 2 || neighborsOn == 3;
                } else {
                    tmpGrid[pos] = neighborsOn == 3;
                }
            }
            (grid, tmpGrid) = (tmpGrid, grid);
        }
        return grid.Count(c => c.Value);
    }
}
