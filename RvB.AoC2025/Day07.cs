namespace RvB.AoC2025;

public class Day07 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var beamCols = grid.GetRow(0).Where(c => c.Value == 'S').Select(c => c.Col).ToHashSet();
        var splits = 0;
        for (var row = 1; row < grid.Height; row += 1) {
            for (var col = 0; col < grid.Width; col += 1) {
                if (grid[col, row] == '^' && beamCols.Contains(col)) {
                    var splitted = false;
                    if (col > 0 && grid[col - 1, row] == '.') {
                        beamCols.Add(col - 1);
                        splitted = true;
                    }
                    if (col < grid.Width - 1 && grid[col + 1, row] == '.') {
                        beamCols.Add(col + 1);
                        splitted = true;
                    }
                    beamCols.Remove(col);
                    if (splitted)
                        splits += 1;
                }
            }
        }
        return splits;
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var beamCols = grid.GetRow(0).Where(c => c.Value == 'S').Select(c => c.Col).ToDictionary(c => c, c => 1L);
        for (var row = 1; row < grid.Height; row += 1) {
            for (var col = 0; col < grid.Width; col += 1) {
                if (grid[col, row] == '^' && beamCols.TryGetValue(col, out var count)) {
                    if (col > 0 && grid[col - 1, row] == '.') {
                        beamCols.AddOrUpdate(col - 1, count);
                    }
                    if (col < grid.Width - 1 && grid[col + 1, row] == '.') {
                        beamCols.AddOrUpdate(col + 1, count);
                    }
                    beamCols.Remove(col);
                }
            }
        }
        return beamCols.Values.Sum();
    }
}
