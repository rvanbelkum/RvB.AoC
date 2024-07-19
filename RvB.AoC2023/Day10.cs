namespace RvB.AoC2023;

using RvB.Graphs;
using GridCell = (char Value, GridPos Pos);

public class Day10 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        var start = grid.Where(c => c.Value == 'S').First();

        IEnumerable<(GridPos, int)> Neighbors(GridPos pos) {
            var value = grid[pos];
            if (pos.Col > 0 && "S-J7".Contains(value) && "-LF".Contains(grid[pos.Col - 1, pos.Row])) {
                yield return ((pos.Col - 1, pos.Row), 1);
            }
            if (pos.Col < grid.Width - 1 && "S-LF".Contains(value) && "-J7".Contains(grid[pos.Col + 1, pos.Row])) {
                yield return ((pos.Col + 1, pos.Row), 1);
            }
            if (pos.Row > 0 && "S|LJ".Contains(value) && "|7F".Contains(grid[pos.Col, pos.Row - 1])) {
                yield return ((pos.Col, pos.Row - 1), 1);
            }
            if (pos.Row < grid.Height - 1 && "S|7F".Contains(value) && "|LJ".Contains(grid[pos.Col, pos.Row + 1])) {
                yield return ((pos.Col, pos.Row + 1), 1);
            }
        }

        result = Dijkstra.CalcMinimalDistances(start.Pos, Neighbors).Max(d => d.Distance);

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        var start = grid.Where(c => c.Value == 'S').First();

        IEnumerable<(GridPos, int)> Neighbors(GridPos pos) {
            var value = grid[pos];
            if (pos.Col > 0 && "S-J7".Contains(value) && "-LF".Contains(grid[pos.Col - 1, pos.Row])) {
                yield return ((pos.Col - 1, pos.Row), 1);
            }
            if (pos.Col < grid.Width - 1 && "S-LF".Contains(value) && "-J7".Contains(grid[pos.Col + 1, pos.Row])) {
                yield return ((pos.Col + 1, pos.Row), 1);
            }
            if (pos.Row > 0 && "S|LJ".Contains(value) && "|7F".Contains(grid[pos.Col, pos.Row - 1])) {
                yield return ((pos.Col, pos.Row - 1), 1);
            }
            if (pos.Row < grid.Height - 1 && "S|7F".Contains(value) && "|LJ".Contains(grid[pos.Col, pos.Row + 1])) {
                yield return ((pos.Col, pos.Row + 1), 1);
            }
        }

        var nodes = Dijkstra.CalcMinimalDistances(start.Pos, Neighbors).Select(c => c.Node).Append(start.Pos).ToHashSet();

        grid[start.Pos] = 'J';

        // L F J 7
        // L -* 7 => 1
        // F -* J => 1
        // | => 1
        for (var row = 0; row < grid.Height; row++) {
            bool inside = false;

            for (int col = 0; col < grid.Width; ++col) {
                if (nodes.Contains((col, row))) {
                    var p = grid[col, row];
                    if (p == '|') {
                        inside = !inside;
                    } else if (p == 'L' || p == 'F') {
                        col += 1;
                        while (col < grid.Width && nodes.Contains((col, row)) && grid[col, row] == '-') {
                            col += 1;
                        }
                        if (!nodes.Contains((col, row))) {
                            col -= 1;
                        } else if (col < grid.Width) {
                            var q = grid[col, row];
                            if (p == 'L' && q == '7' || p == 'F' && q == 'J') {
                                inside = !inside;
                            }
                        }
                    }
                } else {
                    if (start.Pos != (col, row) && inside) {
                        result += 1;
                    }
                }
            }
        }
        return result;
    }
}
