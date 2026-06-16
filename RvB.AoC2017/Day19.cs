namespace RvB.AoC2017;

using Pos = (int Col, int Row);

public class Day19 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        Pos pos = grid.GetRow(0).Where(p => p.Value != ' ').Select(c => (c.Col, 0)).First();
        Pos dir = (0, 1);
        var result = string.Empty;
        while (true) {
            Pos nextPos = (pos.Col + dir.Col, pos.Row + dir.Row);
            if (InBounds(nextPos) && grid[nextPos] != ' ') {
                pos = nextPos;
                if (char.IsLetter(grid[pos])) {
                    result += grid[pos];
                }
            } else {
                if (dir.Col != 0) {
                    dir = (0, 1);
                    nextPos = (pos.Col + dir.Col, pos.Row + dir.Row);
                    if (InBounds(nextPos) && grid[nextPos] != ' ') {
                        pos = nextPos;
                    } else {
                        dir = (0, -1);
                        pos = (pos.Col + dir.Col, pos.Row + dir.Row);
                    }
                } else {
                    dir = (1, 0);
                    nextPos = (pos.Col + dir.Col, pos.Row + dir.Row);
                    if (InBounds(nextPos) && grid[nextPos] != ' ') {
                        pos = nextPos;
                    } else {
                        dir = (-1, 0);
                        pos = (pos.Col + dir.Col, pos.Row + dir.Row);
                    }
                }
            }
            if (grid[pos] == ' ')
                break;
        }
        return result;

        bool InBounds(Pos pos) {
            return (uint)pos.Col < (uint)grid.Width && (uint)pos.Row < (uint)grid.Height;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        Pos pos = grid.GetRow(0).Where(p => p.Value != ' ').Select(c => (c.Col, 0)).First();
        Pos dir = (0, 1);
        var result = 0;
        while (true) {
            Pos nextPos = (pos.Col + dir.Col, pos.Row + dir.Row);
            if (InBounds(nextPos) && grid[nextPos] != ' ') {
                pos = nextPos;
            } else {
                if (dir.Col != 0) {
                    dir = (0, 1);
                    nextPos = (pos.Col + dir.Col, pos.Row + dir.Row);
                    if (InBounds(nextPos) && grid[nextPos] != ' ') {
                        pos = nextPos;
                    } else {
                        dir = (0, -1);
                        pos = (pos.Col + dir.Col, pos.Row + dir.Row);
                    }
                } else {
                    dir = (1, 0);
                    nextPos = (pos.Col + dir.Col, pos.Row + dir.Row);
                    if (InBounds(nextPos) && grid[nextPos] != ' ') {
                        pos = nextPos;
                    } else {
                        dir = (-1, 0);
                        pos = (pos.Col + dir.Col, pos.Row + dir.Row);
                    }
                }
            }
            result += 1;
            if (grid[pos] == ' ')
                break;
        }
        return result;

        bool InBounds(Pos pos) {
            return (uint)pos.Col < (uint)grid.Width && (uint)pos.Row < (uint)grid.Height;
        }
    }
}
