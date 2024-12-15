namespace RvB.AoC2024;

public class Day15 : AoCDay {
    private static GridPos NextPos(GridPos pos, char move) {
        return move switch {
            '>' => (pos.Col + 1, pos.Row),
            '<' => (pos.Col - 1, pos.Row),
            '^' => (pos.Col, pos.Row - 1),
            'v' => (pos.Col, pos.Row + 1),
            _ => throw new NotImplementedException(),
        };
    }

    private static GridPos PrevPos(GridPos pos, char move) {
        return move switch {
            '<' => (pos.Col + 1, pos.Row),
            '>' => (pos.Col - 1, pos.Row),
            'v' => (pos.Col, pos.Row - 1),
            '^' => (pos.Col, pos.Row + 1),
            _ => throw new NotImplementedException(),
        };
    }

    private static GridPos Move(Grid<char> grid, GridPos pos, char move) {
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
        var (section1, section2) = input.GetSectionsAsSpans();
        var grid = GridFactory.CreateCharGrid(section1);

        GridPos pos = grid.Where(c => c.Value == '@').Select(c => c.Pos).First();
        grid[pos] = '.';
        foreach (var move in section2) {
            if (move == '\r' || move == '\n') {
                continue;
            }
            pos = Move(grid, pos, move);
        }
        var sum = 0;
        grid.Where(c => c.Value == 'O').ForEach(c => sum += c.Pos.Row * 100 + c.Pos.Col);
        return sum;
    }

    private static Grid<char> CreateStretchedCharGrid(ReadOnlySpan<char> text, Func<char, (char, char)> mapping) {
        var rows = text.SplitAnySpan(["\r\n", "\n"]);
        var (height, _, width) = rows.Count();
        var grid = new Grid<char>(2 * width, height);

        var rowNr = 0;
        foreach (var row in rows) {
            var colNr = 0;
            foreach (var cell in row) {
                var (c1, c2) = mapping(cell);
                grid[colNr++, rowNr] = c1;
                grid[colNr++, rowNr] = c2;
            }
            rowNr += 1;
        }
        return grid;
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
        GridPos boxPos = (grid[nextPos] == '[') ? nextPos : (nextPos.Col - 1, nextPos.Row);
        var boxes = new Stack<HashSet<GridPos>>();
        boxes.Push([boxPos]);
        bool nextEmpty;
        while (true) {
            var newBoxes = new HashSet<GridPos>();
            nextEmpty = true;
            foreach (var box in boxes.Peek()) {
                var gap1 = NextPos(box, move);
                var gap2 = (gap1.Col + 1, gap1.Row);
                if ("[]".Contains(grid[gap1]) || "[]".Contains(grid[gap2])) {
                    if (grid[gap1] == '[') {
                        newBoxes.Add(gap1);
                    } else if (grid[gap1] == ']') {
                        newBoxes.Add((gap1.Col - 1, gap1.Row));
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
                grid[(next.Col + 1, next.Row)] = grid[(box.Col + 1, box.Row)];
                grid[box] = '.';
                grid[(box.Col + 1, box.Row)] = '.';
            }
        }
        return nextPos;
    }

    public override object? Part2(PuzzleInput input) {
        var (section1, section2) = input.GetSectionsAsSpans();
        var grid = CreateStretchedCharGrid(section1, c => c switch {
            '#' => ('#', '#'),
            'O' => ('[', ']'),
            '.' => ('.', '.'),
            '@' => ('@', '.'),
            _ => throw new NotImplementedException()
        });

        GridPos pos = grid.Where(c => c.Value == '@').Select(c => c.Pos).First();
        grid[pos] = '.';
        foreach (var move in section2) {
            if (move == '\r' || move == '\n') {
                continue;
            }
            var nextPos = NextPos(pos, move);
            if (grid[nextPos] == '.') {
                pos = nextPos;
            } else if (grid[nextPos] != '#') {
                if (move == '<' || move == '>') {
                    pos = MoveBoxesHorz(grid, pos, move);
                } else {
                    pos = MoveBoxesVert(grid, pos, move);
                }
            }
        }
        var sum = 0;
        grid.Where(c => c.Value == '[').ForEach(c => sum += c.Pos.Row * 100 + c.Pos.Col);
        return sum;
    }
}
