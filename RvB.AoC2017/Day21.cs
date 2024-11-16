namespace RvB.AoC2017;

public class Day21 : AoCDay {
    private Grid<char> Iterate(int n, PuzzleInput input) {
        Dictionary<Grid<char>, Grid<char>> map = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var (left, right) = line.SplitSpan(" => ");
            var replacement = GridFactory.CreateCharGrid(right, ["/"]);
            var source = GridFactory.CreateCharGrid(left, ["/"]);
            for (var i = 0; i < 4; i += 1) {
                map[source] = replacement;
                map[MirrorH(source)] = replacement;
                map[MirrorV(source)] = replacement;
                source = Rotate90(source);
            }
        }
        var grid = GridFactory.CreateCharGrid(".#./..#/###", ["/"]);

        for (var i = 0; i < n; i++) {
            int d;
            if (grid.Width % 2 == 0) {
                d = 2;
            } else {
                d = 3;
            }
            var newGrid = new Grid<char>((d + 1) * (grid.Width / d), (d + 1) * (grid.Height / d));
            for (var y = 0; y < grid.Height; y += d) {
                for (var x = 0; x < grid.Width; x += d) {
                    var comp = new Grid<char>(d, d);
                    for (var dy = 0; dy < d; dy++) {
                        for (var dx = 0; dx < d; dx++) {
                            comp[dx, dy] = grid[x + dx, y + dy];
                        }
                    }
                    var match = map[comp];
                    var xOffset = (x / d) * (d + 1);
                    var yOffset = (y / d) * (d + 1);
                    for (var dy = 0; dy <= d; dy++) {
                        for (var dx = 0; dx <= d; dx++) {
                            newGrid[xOffset + dx, yOffset + dy] = match[dx, dy];
                        }
                    }
                }
            }
            grid = newGrid;
        }
        return grid;

        Grid<char> Rotate90(Grid<char> grid) {
            var rotate = new Grid<char>(grid.Width, grid.Height);
            foreach (var c in grid) {
                rotate[grid.Width - 1 - c.Pos.Row, c.Pos.Col] = c.Value;
            }
            return rotate;
        }
        Grid<char> MirrorH(Grid<char> grid) {
            var rotate = new Grid<char>(grid.Width, grid.Height);
            foreach (var c in grid) {
                rotate[c.Pos.Col, grid.Height - 1 - c.Pos.Row] = c.Value;
            }
            return rotate;
        }
        Grid<char> MirrorV(Grid<char> grid) {
            var rotate = new Grid<char>(grid.Width, grid.Height);
            foreach (var c in grid) {
                rotate[grid.Width - 1 - c.Pos.Col, c.Pos.Row] = c.Value;
            }
            return rotate;
        }

    }

    public override object? Part1(PuzzleInput input) {
        var grid = Iterate(5, input);
        return grid.Count(c => c.Value == '#');
    }

    public override object? Part2(PuzzleInput input) {
        var grid = Iterate(18, input);
        return grid.Count(c => c.Value == '#');
    }
}
