namespace RvB.AoC2024;

public class Day15 : AoCDay {
    private static GridPos NextPos(GridPos pos, char move) {
        return move switch {
            '>' => pos.Shift(1, 0),
            '<' => pos.Shift(-1, 0),
            '^' => pos.Shift(0, -1),
            'v' => pos.Shift(0, 1),
            _ => throw new NotImplementedException(),
        };
    }

    private static GridPos PrevPos(GridPos pos, char move) {
        return move switch {
            '<' => pos.Shift(1, 0),
            '>' => pos.Shift(-1, 0),
            'v' => pos.Shift(0, -1),
            '^' => pos.Shift(0, 1),
            _ => throw new NotImplementedException(),
        };
    }

    private static GridPos MoveBoxes(Grid<char> grid, GridPos pos, char move) {
        var nextPos = NextPos(pos, move);
        switch (grid[nextPos]) {
            case '#':
                break;
            case 'O': {
                var gap = nextPos;
                while (grid[gap] == 'O') {
                    gap = NextPos(gap, move);
                }
                if (grid[gap] == '#')
                    break;
                while (gap != nextPos) {
                    grid[gap] = 'O';
                    gap = PrevPos(gap, move);
                }
                grid[nextPos] = '.';
                pos = nextPos;
                break;
            }
            case '.':
                pos = nextPos;
                break;
            default:
                throw new NotImplementedException();
        }
        return pos;
    }

    public override object? Part1(PuzzleInput input) {
        var (section1, section2) = input.AsSections();
        var grid = GridFactory.CreateCharGrid(section1.AsStringRange());

        GridPos pos = grid.Where(c => c.Value == '@').Select(c => c.Pos).First();
        foreach (var move in section2.AsStringRange()) {
            if (move == '\r' || move == '\n') {
                continue;
            }
            var nextPos = MoveBoxes(grid, pos, move);
            if (pos != nextPos) {
                grid[pos] = '.';
                pos = nextPos;
                grid[pos] = '@';
            }
        }
        return grid.Where(c => c.Value == 'O').Sum(c => c.Pos.Row * 100 + c.Pos.Col);
    }

    private static GridPos MoveBoxesHorz(Grid<char> grid, GridPos pos, char move) {
        var nextPos = NextPos(pos, move);
        var gap = nextPos;
        var c = grid[gap];
        while (c == '[' || c == ']') {
            gap = NextPos(gap, move);
            c = grid[gap];
        }
        if (grid[gap] == '#')
            return pos;
        while (gap != nextPos) {
            var prev = PrevPos(gap, move);
            grid[gap] = grid[prev];
            gap = prev;
        }
        grid[nextPos] = '.';
        return nextPos;
    }

    private static GridPos MoveBoxesVert(Grid<char> grid, GridPos pos, char move) {
        var nextPos = NextPos(pos, move);
        GridPos boxPos = (grid[nextPos] == '[') ? nextPos : nextPos.Shift(-1, 0);
        var boxes = new Stack<HashSet<GridPos>>();
        boxes.Push([boxPos]);
        bool nextEmpty;
        while (true) {
            var newBoxes = new HashSet<GridPos>();
            nextEmpty = true;
            foreach (var box in boxes.Peek()) {
                var gap1 = NextPos(box, move);
                var gap2 = gap1.Shift(1, 0);
                if ("[]".Contains(grid[gap1]) || "[]".Contains(grid[gap2])) {
                    if (grid[gap1] == '[') {
                        newBoxes.Add(gap1);
                    } else if (grid[gap1] == ']') {
                        newBoxes.Add(gap1.Shift(-1, 0));
                    }
                    if (grid[gap2] == '[') {
                        newBoxes.Add(gap2);
                    }
                }
                if (grid[gap1] == '#' || grid[gap2] == '#') {
                    nextEmpty = false;
                }
            }
            if (newBoxes.Count == 0 || !nextEmpty)
                break;
            boxes.Push(newBoxes);
        }
        if (!nextEmpty)
            return pos;
        while (boxes.TryPop(out var boxPositions)) {
            foreach (var box in boxPositions) {
                var next = NextPos(box, move);
                grid[next] = grid[box];
                grid[next.Shift(1, 0)] = grid[box.Shift(1, 0)];
                grid[box] = '.';
                grid[box.Shift(1, 0)] = '.';
            }
        }
        return nextPos;
    }

    public override object? Part2(PuzzleInput input) {
        var (section1, section2) = input.AsSections();
        var grid = GridFactory.CreateCharGrid(section1.AsStringRange());
        grid = grid.Stretch(2, 1, (v, dc, dr) => {
            return v switch {
                'O' => dc == 0 ? '[' : ']',
                '@' => dc == 0 ? '@' : '.',
                _ => v
            };
        });

        GridPos pos = grid.Where(c => c.Value == '@').Select(c => c.Pos).First();
        foreach (var move in section2.AsStringRange()) {
            if (move == '\r' || move == '\n') {
                continue;
            }
            var nextPos = NextPos(pos, move);
            if (grid[nextPos] == '#') {
                nextPos = pos;
            } else if (grid[nextPos] != '.') {
                if (move == '<' || move == '>') {
                    nextPos = MoveBoxesHorz(grid, pos, move);
                } else {
                    nextPos = MoveBoxesVert(grid, pos, move);
                }
            }
            if (pos != nextPos) {
                grid[pos] = '.';
                pos = nextPos;
                grid[pos] = '@';
            }
        }
        return grid.Where(c => c.Value == '[').Sum(c => c.Pos.Row * 100 + c.Pos.Col);
    }
}
