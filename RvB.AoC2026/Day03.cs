namespace RvB.AoC2026;

public class Day03 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input);
        var squares = 0;
        foreach (var (value, (col, row)) in grid) {
            if (value != '#') {
                continue;
            }
            // Look for a possible opposing corner and if so check whether the two other corners are there.
            for (var d = 1; d + col < grid.Width && d + row < grid.Height; d++) {
                if (grid[d + col, d + row] == '#' && grid[col, d + row] == '#' && grid[d + col, row] == '#') {
                    squares += 1;
                }
            }
        }
        return squares;
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input);
        var treeList = grid.Where(x => x.Value == '#').Select(x => x.Pos).ToList();

        var count = 0;
        for (var i = 0; i < treeList.Count; i++) {
            var (pCol, pRow) = treeList[i];
            for (var j = 0; j < treeList.Count; j++) {
                if (i == j) {
                    continue;
                }
                var (qCol, qRow) = treeList[j];
                var dr = qRow - pRow;
                var dc = qCol - pCol;

                GridPos p3 = (pCol + dr, pRow - dc);
                if (p3.Col < 0 || p3.Col >= grid.Width || p3.Row < 0 || p3.Row >= grid.Height || grid[p3] != '#') {
                    continue;
                }
                GridPos p4 = (qCol + dr, qRow - dc);
                if (p4.Col < 0 || p4.Col >= grid.Width || p4.Row < 0 || p4.Row >= grid.Height || grid[p4] != '#') {
                    continue;
                }
                count += 1;
            }
        }
        return count / 4;
    }
}
