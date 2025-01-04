namespace RvB.AoC2022;

public class Day08 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var grid = input.GetLinesAsSpans().ToArray().Select(l => l.Select(c => c - '0').ToArray()).ToArray();

        HashSet<(int, int)> visibles = new();
        for (int col = 0; col < grid[0].Length; col++) {
            int maxTopDown = grid[0][col];
            int maxBottomUp = grid[^1][col];
            visibles.Add((0, col));
            visibles.Add((grid.Length - 1, col));
            for (int row = 1; row < grid.Length - 1; row++) {
                if (grid[row][col] > maxTopDown) {
                    visibles.Add((row, col));
                    maxTopDown = grid[row][col];
                }
                if (grid[grid.Length - row - 1][col] > maxBottomUp) {
                    visibles.Add((grid.Length - row - 1, col));
                    maxBottomUp = grid[grid.Length - row - 1][col];
                }
            }
        }
        for (int row = 0; row < grid.Length; row++) {
            int maxLeftRight = grid[row][0];
            int maxRightLeft = grid[row][^1];
            visibles.Add((row, 0));
            visibles.Add((row, grid[0].Length - 1));
            for (int col = 1; col < grid[0].Length - 1; col++) {
                if (grid[row][col] > maxLeftRight) {
                    visibles.Add((row, col));
                    maxLeftRight = grid[row][col];
                }
                if (grid[row][grid[0].Length - col - 1] > maxRightLeft) {
                    visibles.Add((row, grid[0].Length - col - 1));
                    maxRightLeft = grid[row][grid[0].Length - col - 1];
                }
            }
        }
        result = visibles.Count;

        return result;
    }
    public override object Part2(PuzzleInput input) {
        long result = 0;

        var grid = input.GetLinesAsSpans().ToArray().Select(l => l.Select(c => (int)(c - '0')).ToArray()).ToArray();

        var directions = new (int, int)[] { (-1, 0), (1, 0), (0, -1), (0, 1) };
        for (int row = 1; row < grid.Length - 1; row++) {
            for (int col = 1; col < grid[0].Length - 1; col++) {
                var prod = 1;
                foreach (var dir in directions) {
                    var (row1, col1) = (row, col);
                    while (row1 > 0 && row1 < grid.Length - 1 && col1 > 0 && col1 < grid[row1].Length - 1) {
                        row1 += dir.Item1;
                        col1 += dir.Item2;
                        if (grid[row1][col1] >= grid[row][col]) {
                            break;
                        }
                    }
                    prod *= Math.Abs(row1 - row + col1 - col);
                }
                if (prod > result) {
                    result = prod;
                }
            }
        }

        return result;
    }
}
