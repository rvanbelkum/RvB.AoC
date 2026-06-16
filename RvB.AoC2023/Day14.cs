namespace RvB.AoC2023;

public enum CellTypeDay14 : byte {
    Empty,
    RoundRock,
    SquareRock,
}

public class Day14 : AoCDay {
    private static Dictionary<char, CellTypeDay14> s_mapping = new() {
        { '.', CellTypeDay14.Empty },
        { 'O', CellTypeDay14.RoundRock },
        { '#', CellTypeDay14.SquareRock }
    };

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateEnumGrid(input.AsStringRange(), s_mapping);
        for (var col = 0; col < grid.Width; ++col) {
            int size = 0;
            var cellType = grid[col, 0];
            if (cellType == CellTypeDay14.RoundRock || cellType == CellTypeDay14.Empty) {
                for (var row = 0; row < grid.Height; ++row) {
                    cellType = grid[col, row];
                    if (cellType == CellTypeDay14.SquareRock)
                        break;
                    if (cellType == CellTypeDay14.RoundRock) {
                        result += grid.Height - size;
                        size += 1;
                    }
                }
            }
        }
        foreach (var cell in grid.Where(c => c.Value == CellTypeDay14.SquareRock)) {
            int size = 0;
            for (var row = cell.Pos.Row + 1; row < grid.Height; ++row) {
                var cellType = grid[cell.Pos.Col, row];
                if (cellType == CellTypeDay14.SquareRock)
                    break;
                if (cellType == CellTypeDay14.RoundRock) {
                    result += grid.Height - 1 - cell.Pos.Row - size;
                    size += 1;
                }
            }
        }

        return result;
    }

    static void MoveNorth(Grid<CellTypeDay14> grid, IEnumerable<GridPos> positions) {
        foreach (var pos in positions) {
            int size = 0;
            for (var row = pos.Row + 1; row < grid.Height; ++row) {
                if (grid[pos.Col, row] == CellTypeDay14.SquareRock)
                    break;
                if (grid[pos.Col, row] == CellTypeDay14.RoundRock) {
                    grid[pos.Col, row] = CellTypeDay14.Empty;
                    grid[pos.Col, pos.Row + 1 + size] = CellTypeDay14.RoundRock;
                    size += 1;
                }
            }
        }
    }
    static void MoveWest(Grid<CellTypeDay14> grid, IEnumerable<GridPos> positions) {
        foreach (var pos in positions) {
            int size = 0;
            for (var col = pos.Col + 1; col < grid.Width; ++col) {
                if (grid[col, pos.Row] == CellTypeDay14.SquareRock)
                    break;
                if (grid[col, pos.Row] == CellTypeDay14.RoundRock) {
                    grid[col, pos.Row] = CellTypeDay14.Empty;
                    grid[pos.Col + 1 + size, pos.Row] = CellTypeDay14.RoundRock;
                    size += 1;
                }
            }
        }
    }
    static void MoveSouth(Grid<CellTypeDay14> grid, IEnumerable<GridPos> positions) {
        foreach (var pos in positions) {
            int size = 0;
            for (var row = pos.Row - 1; row >= 0; --row) {
                if (grid[pos.Col, row] == CellTypeDay14.SquareRock)
                    break;
                if (grid[pos.Col, row] == CellTypeDay14.RoundRock) {
                    grid[pos.Col, row] = CellTypeDay14.Empty;
                    grid[pos.Col, pos.Row - 1 - size] = CellTypeDay14.RoundRock;
                    size += 1;
                }
            }
        }
    }
    static void MoveEast(Grid<CellTypeDay14> grid, IEnumerable<GridPos> positions) {
        foreach (var pos in positions) {
            int size = 0;
            for (var col = pos.Col - 1; col >= 0; --col) {
                if (grid[col, pos.Row] == CellTypeDay14.SquareRock)
                    break;
                if (grid[col, pos.Row] == CellTypeDay14.RoundRock) {
                    grid[col, pos.Row] = CellTypeDay14.Empty;
                    grid[pos.Col - 1 - size, pos.Row] = CellTypeDay14.RoundRock;
                    size += 1;
                }
            }
        }
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateEnumGrid(input.AsStringRange(), s_mapping);

        var cubes = grid.Where(c => c.Value == CellTypeDay14.SquareRock).Select(c => c.Pos).ToArray();
        var rocks = grid.Where(c => c.Value == CellTypeDay14.RoundRock).Select(c => c.Pos).ToArray();

        var northPositions = grid.Where(c => c.Pos.Row == 0).Select(c => (c.Pos.Col, -1)).Concat(cubes).ToArray();
        var westPositions = grid.Where(c => c.Pos.Col == 0).Select(c => (-1, c.Pos.Row)).Concat(cubes).ToArray();
        var southPositions = grid.Where(c => c.Pos.Row == grid.Height - 1).Select(c => (c.Pos.Col, grid.Height)).Concat(cubes).ToArray();
        var eastPositions = grid.Where(c => c.Pos.Col == grid.Width - 1).Select(c => (grid.Width, c.Pos.Row)).Concat(cubes).ToArray();

        Dictionary<string, long> seen = [];
        long max = 1_000_000_000;
        for (long cycle = 0; cycle < max; ++cycle) {
            MoveNorth(grid, northPositions);
            MoveWest(grid, westPositions);
            MoveSouth(grid, southPositions);
            MoveEast(grid, eastPositions);

            var hash = grid.SerializeToString();
            if (seen.TryGetValue(hash, out var idx)) {
                var repeatLength = cycle - idx;
                var key = (1_000_000_000 - idx - 1) % repeatLength + idx;
                var b = seen.Where(s => s.Value == key).Select(s => s.Key).First();
                grid = (Grid<CellTypeDay14>)Grid<CellTypeDay14>.DeserializeFromString(b);
                break;
            }
            seen[hash] = cycle;
        }
        result = grid.NorthBeamWeight();
        return result;
    }
}


public static class CharGridExtention {
    public static int NorthBeamWeight(this Grid<CellTypeDay14> grid) {
        int weight = 0;
        for (var row = 0; row < grid.Height; ++row) {
            for (var col = 0; col < grid.Width; ++col) {
                if (grid[col, row] == CellTypeDay14.RoundRock) {
                    weight += grid.Height - row;
                }
            }
        }
        return weight;
    }
}
