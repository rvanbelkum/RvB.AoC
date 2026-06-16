namespace RvB.AoC2023;

public class Day03 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        HashSet<GridPos> neighbors = [];

        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        foreach (var cell in grid) {
            if (!char.IsDigit(cell.Value) && cell.Value != '.') {
                foreach (var neighbor in grid.GetAllNeighbors(cell.Pos)) {
                    neighbors.Add(neighbor);
                }
            }
        }
        foreach (var row in grid.Rows) {
            int num = 0;
            bool valid = false;
            foreach (var cell in row) {
                if (char.IsDigit(cell.Value)) {
                    num = 10 * num + cell.Value - '0';
                    if (!valid && neighbors.Contains((cell.Pos.Col, cell.Pos.Row))) {
                        valid = true;
                    }
                } else if (num != 0) {
                    if (valid) {
                        result += num;
                    }
                    valid = false;
                    num = 0;
                }
            }
            if (num != 0 && valid)
                result += num;
        }

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        Dictionary<GridPos, List<int>> stars = [];
        Dictionary<GridPos, GridPos> neighbors = [];

        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        foreach (var cell in grid) {
            if (cell.Value == '*') {
                stars[cell.Pos] = [];
                foreach (var neighbor in grid.GetAllNeighbors(cell.Pos)) {
                    neighbors[neighbor] = cell.Pos;
                }
            }
        }

        for (var row = 0; row < grid.Height; ++row) {
            int num = 0;
            bool valid = false;
            GridPos star = default;
            for (var col = 0; col < grid.Width; ++col) {
                if (char.IsDigit(grid[col, row])) {
                    num = 10 * num + grid[col, row] - '0';
                    if (!valid && neighbors.ContainsKey(new(col, row))) {
                        star = neighbors[new(col, row)];
                        valid = true;
                    }
                } else if (num != 0) {
                    if (valid) {
                        stars[star].Add(num);
                    }
                    valid = false;
                    num = 0;
                }
            }
            if (num != 0 && valid)
                stars[star].Add(num);
        }
        result = stars.Where(kv => kv.Value.Count == 2).Select(kv => kv.Value[0] * kv.Value[1]).Sum();
        return result;
    }
}
