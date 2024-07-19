namespace RvB.AoC2023;

public class Day11 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateCharGrid(input);

        var galaxies = grid.Where(c => c.Value == '#').Select(c => c.Pos).ToList();

        var emptyRows = grid.GroupBy(c => c.Pos.Row).Where(g => g.Where(c => c.Value == '#').Count() == 0).Select(g => g.Key).ToList();
        var emptyCols = grid.GroupBy(c => c.Pos.Col).Where(g => g.Where(c => c.Value == '#').Count() == 0).Select(g => g.Key).ToList();

        for (int i = 0; i < galaxies.Count - 1; ++i) {
            for (int j = i + 1; j < galaxies.Count; ++j) {
                var minCol = Math.Min(galaxies[i].Col, galaxies[j].Col);
                var maxCol = Math.Max(galaxies[i].Col, galaxies[j].Col);
                var minRow = Math.Min(galaxies[i].Row, galaxies[j].Row);
                var maxRow = Math.Max(galaxies[i].Row, galaxies[j].Row);

                var dist = maxCol - minCol + maxRow - minRow;
                dist += emptyCols.Where(c => c >= minCol && c <= maxCol).Count();
                dist += emptyRows.Where(c => c >= minRow && c <= maxRow).Count();
                result += dist;
            }
        }

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateCharGrid(input);

        var galaxies = grid.Where(c => c.Value == '#').Select(c => c.Pos).ToList();

        var emptyRows = grid.GroupBy(c => c.Pos.Row).Where(g => g.Where(c => c.Value == '#').Count() == 0).Select(g => g.Key).ToList();
        var emptyCols = grid.GroupBy(c => c.Pos.Col).Where(g => g.Where(c => c.Value == '#').Count() == 0).Select(g => g.Key).ToList();

        for (int i = 0; i < galaxies.Count - 1; ++i) {
            for (int j = i + 1; j < galaxies.Count; ++j) {
                var minCol = Math.Min(galaxies[i].Col, galaxies[j].Col);
                var maxCol = Math.Max(galaxies[i].Col, galaxies[j].Col);
                var minRow = Math.Min(galaxies[i].Row, galaxies[j].Row);
                var maxRow = Math.Max(galaxies[i].Row, galaxies[j].Row);

                long dist = maxCol - minCol + maxRow - minRow;
                dist += 999_999 * emptyCols.Where(c => c >= minCol && c <= maxCol).Count();
                dist += 999_999 * emptyRows.Where(c => c >= minRow && c <= maxRow).Count();
                result += dist;
            }
        }

        return result;
    }
}
