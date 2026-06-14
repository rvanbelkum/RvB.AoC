namespace RvB.Infi2025;

internal class Day22 : AoCDay {
    private static (int dx, int dy)[] s_directions = [(0, -1), (1, -1), (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1)];

    public override object? Part1(PuzzleInput input) {
        (int x, int y) pos = (0, 0);
        var dirIdx = 0;
        var dir = s_directions[dirIdx];
        foreach (var line in input.GetLines()) {
            var (instr, val) = line.Split(' ');
            switch (instr.ToString()) {
                case "draai": {
                    var degree = int.Parse(val);
                    if (degree < 0)
                        degree += 360;
                    dirIdx = (dirIdx + degree / 45) % s_directions.Length;
                    dir = s_directions[dirIdx];
                    break;
                }
                case "loop": {
                    var dist = int.Parse(val);
                    pos = (pos.x + dist * dir.dx, pos.y + dist * dir.dy);
                    break;
                }
                case "spring": {
                    var dist = int.Parse(val);
                    pos = (pos.x + dist * dir.dx, pos.y + dist * dir.dy);
                    break;
                }
            }
        }
        return Math.Abs(pos.x) + Math.Abs(pos.y);
    }

    public override object? Part2(PuzzleInput input) {
        var grid = new SparseGrid<bool>(1) { AutoGrow = SparseGridBehavior.Autogrow };
        (int x, int y) pos = (0, 0);
        var dirIdx = 0;
        var dir = s_directions[dirIdx];
        foreach (var line in input.GetLines()) {
            var (instr, val) = line.Split(' ');
            switch (instr.ToString()) {
                case "draai": {
                    var degree = int.Parse(val);
                    if (degree < 0)
                        degree += 360;
                    dirIdx = (dirIdx + degree / 45) % s_directions.Length;
                    dir = s_directions[dirIdx];
                    break;
                }
                case "loop": {
                    var dist = int.Parse(val);
                    for (var d = 0; d < dist; d += 1) {
                        pos = (pos.x + dir.dx, pos.y + dir.dy);
                        grid[pos.x, pos.y] = true;
                    }
                    break;
                }
                case "spring": {
                    var dist = int.Parse(val);
                    pos = (pos.x + dist * dir.dx, pos.y + dist * dir.dy);
                    grid[pos.x, pos.y] = true;
                    break;
                }
            }
        }
        var (left, top) = Console.GetCursorPosition();
        var (colOffset, rowOffset) = grid.TopLeft;
        var maxRow = top;
        foreach (var ((col, row), _) in grid) {
            Console.SetCursorPosition(left + col - colOffset, top + row - rowOffset);
            Console.Write('#');
            maxRow = Math.Max(maxRow, top + row - rowOffset);
        }
        Console.SetCursorPosition(0, maxRow + 1);
        return 0;
    }
}
