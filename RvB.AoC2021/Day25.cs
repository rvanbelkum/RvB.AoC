namespace RvB.AoC2021;

public class Day25 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateCharGrid(input.AsStringRange());

        bool moved = true;
        int steps = 0;
        while (moved) {
            moved = false;
            List<GridPos> toBeMoved = [];
            foreach (var cell in grid.Where(c => c.Value == '>')) {
                var x1 = (cell.Pos.Col + 1) % grid.Width;
                if (grid[x1, cell.Pos.Row] == '.') {
                    toBeMoved.Add(cell.Pos);
                }
            }
            foreach (var pos in toBeMoved) {
                grid[pos] = '.';
                var x1 = (pos.Col + 1) % grid.Width;
                grid[x1, pos.Row] = '>';
            }
            moved |= toBeMoved.Count > 0;
            toBeMoved = [];
            foreach (var cell in grid.Where(c => c.Value == 'v')) {
                var y1 = (cell.Pos.Row + 1) % grid.Height;
                if (grid[cell.Pos.Col, y1] == '.') {
                    toBeMoved.Add(cell.Pos);
                }
            }
            foreach (var pos in toBeMoved) {
                grid[pos] = '.';
                var y1 = (pos.Row + 1) % grid.Height;
                grid[pos.Col, y1] = 'v';
            }
            moved |= toBeMoved.Count > 0;
            steps += 1;
        }
        result = steps;
        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        return result;
    }
}
