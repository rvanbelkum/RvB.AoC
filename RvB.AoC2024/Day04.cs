namespace RvB.AoC2024;

public partial class Day04 : AoCDay {
    private static readonly char[] s_xmas = ['X', 'M', 'A', 'S'];
    private static readonly char[] s_mas = ['M', 'A', 'S'];

    private static bool IsXmas(Grid<char> grid, GridPos pos, GridPos dir) {
        var next = pos;
        for (var i = 0; i < s_xmas.Length; i += 1) {
            if (!grid.TryGetValue(next, out var c) || c != s_xmas[i]) {
                return false;
            }
            next = next.Move(dir);
        }
        return true;
    }

    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var words = 0;
        foreach (var (_, pos) in grid.Where(c => c.Value == 'X')) {
            foreach (var dir in Neighbors.AllNeighbors) {
                if (IsXmas(grid, pos, dir)) {
                    words += 1;
                }
            }
        }
        return words;
    }

    private static bool IsXMas(Grid<char> grid, GridPos pos, GridPos dir, out GridPos location) {
        var next = pos;
        for (var i = 0; i < s_mas.Length; i += 1) {
            if (!grid.TryGetValue(next, out var c) || c != s_mas[i]) {
                location = default;
                return false;
            }
            next = next.Move(dir);
        }
        GridPos aPos = pos.Move(dir);
        GridPos crossPos1 = (aPos.Col + dir.Col, aPos.Row - dir.Row);
        GridPos crossPos2 = (aPos.Col - dir.Col, aPos.Row + dir.Row);
        if ((grid[crossPos1] == 'M' && grid[crossPos2] == 'S') || (grid[crossPos2] == 'M' && grid[crossPos1] == 'S')) {
            location = aPos;
            return true;
        }
        location = default;
        return false;
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var words = new HashSet<GridPos>();
        foreach (var (_, pos) in grid.Where(c => c.Value == 'M')) {
            foreach (var dir in Neighbors.OrdinalNeighbors) {
                if (IsXMas(grid, pos, dir, out var location)) {
                    words.Add(location);
                }
            }
        }
        return words.Count;
    }
}
