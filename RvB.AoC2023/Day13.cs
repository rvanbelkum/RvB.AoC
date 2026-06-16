namespace RvB.AoC2023;

public class Day13 : AoCDay {

    private static int RowsDiff(Grid<char> grid, int row1, int row2) => Enumerable.Range(0, grid.Width).Count(col => grid[col, row1] != grid[col, row2]);
    private static int ColsDiff(Grid<char> grid, int col1, int col2) => Enumerable.Range(0, grid.Height).Count(row => grid[col1, row] != grid[col2, row]);

    public override object Part1(PuzzleInput input) {
        long result = 0;

        foreach (var block in input.AsSections()) {
            var grid = GridFactory.CreateCharGrid(block.AsStringRange());
            for (var row = 1; row < grid.Height; ++row) {
                if (RowsDiff(grid, row, row - 1) == 0) {
                    var row0 = row - 2;
                    var row1 = row + 1;
                    var found = true;
                    while (row0 >= 0 && row1 < grid.Height) {
                        if (RowsDiff(grid, row1, row0) != 0) {
                            found = false;
                            break;
                        }
                        row1 += 1;
                        row0 -= 1;
                    }
                    if (found) {
                        result += 100 * row;
                    }
                }
            }
            for (var col = 1; col < grid.Width; ++col) {
                if (ColsDiff(grid, col, col - 1) == 0) {
                    var col0 = col - 2;
                    var col1 = col + 1;
                    var found = true;
                    while (col0 >= 0 && col1 < grid.Width) {
                        if (ColsDiff(grid, col1, col0) != 0) {
                            found = false;
                            break;
                        }
                        col1 += 1;
                        col0 -= 1;
                    }
                    if (found) {
                        result += col;
                    }
                }
            }
        }

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        foreach (var block in input.AsSections()) {
            var grid = GridFactory.CreateCharGrid(block.AsStringRange());
            for (var row = 1; row < grid.Height; ++row) {
                var diffs = RowsDiff(grid, row, row - 1);
                if (diffs <= 1) {
                    var row0 = row - 2;
                    var row1 = row + 1;
                    while (row0 >= 0 && row1 < grid.Height) {
                        diffs += RowsDiff(grid, row1, row0);
                        if (diffs > 1) {
                            break;
                        }
                        row1 += 1;
                        row0 -= 1;
                    }
                    if (diffs == 1) {
                        result += 100 * row;
                    }
                }
            }
            for (var col = 1; col < grid.Width; ++col) {
                var diffs = ColsDiff(grid, col, col - 1);
                if (diffs <= 1) {
                    var col0 = col - 2;
                    var col1 = col + 1;
                    while (col0 >= 0 && col1 < grid.Width) {
                        diffs += ColsDiff(grid, col1, col0);
                        if (diffs > 1) {
                            break;
                        }
                        col1 += 1;
                        col0 -= 1;
                    }
                    if (diffs == 1) {
                        result += col;
                    }
                }
            }
        }

        return result;
    }
}
