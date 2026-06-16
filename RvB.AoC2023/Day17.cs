using GridPosEx = ((int Col, int Row) Pos, (int Dx, int Dy) Direction, int Streak);

namespace RvB.AoC2023;

public class Day17 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateCharGrid(input.AsStringRange());

        IEnumerable<(GridPosEx, int)> GetNext(GridPosEx item) {
            (int Dx, int Dy)[] dirs;
            if (item.Streak < 3) {
                dirs = [(1, 0), (-1, 0), (0, 1), (0, -1)];
            } else if (item.Direction.Dx != 0) {
                dirs = [(0, 1), (0, -1)];
            } else {
                dirs = [(1, 0), (-1, 0)];
            }
            foreach (var d in dirs) {
                if (item.Direction == (-d.Dx, -d.Dy)) {
                    continue;
                }
                var pos = item.Pos.Shift(d);
                if (pos.Row >= 0 && pos.Row < grid.Height && pos.Col >= 0 && pos.Col < grid.Width) {
                    var w = grid[pos] - '0';
                    int streak;
                    if (item.Direction == d)
                        streak = item.Streak + 1;
                    else
                        streak = 1;
                    yield return (new() { Pos = pos, Direction = d, Streak = streak }, w);
                }
            }
        }

        result = Dijkstra.CalcMinimalDistance(
            new GridPosEx() { Pos = new(0, 0), Direction = (1, 0), Streak = 0 },
            (item) => item.Pos == new GridPos(grid.Width - 1, grid.Height - 1),
            GetNext,
            0);

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var startPos = new GridPos(0, 0);
        var endPos = new GridPos(grid.Width - 1, grid.Height - 1);

        IEnumerable<(GridPosEx, int)> GetNext(GridPosEx item) {
            (int Dx, int Dy)[] directions;
            if (item.Streak < 4) {
                directions = [item.Direction];
            } else if (item.Streak < 10) {
                directions = [(1, 0), (-1, 0), (0, 1), (0, -1)];
            } else if (item.Direction.Dx != 0) {
                directions = [(0, 1), (0, -1)];
            } else {
                directions = [(1, 0), (-1, 0)];
            }
            foreach (var direction in directions) {
                if (item.Direction == (-direction.Dx, -direction.Dy)) {
                    continue;
                }
                var pos = item.Pos.Shift(direction);
                if (pos.Row >= 0 && pos.Row < grid.Height && pos.Col >= 0 && pos.Col < grid.Width) {
                    var w = grid[pos] - '0';
                    int streak;
                    if (item.Direction == direction)
                        streak = item.Streak + 1;
                    else
                        streak = 1;
                    if (pos != endPos || streak >= 4) {
                        yield return (new() { Pos = pos, Direction = direction, Streak = streak }, w);
                    }
                }
            }
        }

        result = Dijkstra.CalcMinimalDistance(
            new GridPosEx() { Pos = startPos, Direction = (1, 0), Streak = 0 },
            (item) => item.Pos == endPos,
            GetNext,
            0);

        return result;
    }
}
