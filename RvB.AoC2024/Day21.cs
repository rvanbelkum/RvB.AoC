namespace RvB.AoC2024;

public class Day21 : AoCDay {
    private static readonly Dictionary<char, (int, int)> s_numKeyPad = new() {
        ['7'] = (0, 0),
        ['8'] = (1, 0),
        ['9'] = (2, 0),
        ['4'] = (0, 1),
        ['5'] = (1, 1),
        ['6'] = (2, 1),
        ['1'] = (0, 2),
        ['2'] = (1, 2),
        ['3'] = (2, 2),
        [' '] = (0, 3),
        ['0'] = (1, 3),
        ['A'] = (2, 3)
    };

    private static readonly Dictionary<(char, char), string> s_dirKeyPad = new() {
        [('A', '^')] = "<",
        [('A', '>')] = "v",
        [('A', 'v')] = "<v",
        [('A', '<')] = "v<<",
        [('^', 'A')] = ">",
        [('^', '>')] = "v>",
        [('^', '<')] = "v<",
        [('^', 'v')] = "v",
        [('v', 'A')] = "^>",
        [('v', '>')] = ">",
        [('v', '<')] = "<",
        [('v', '^')] = "^",
        [('>', 'A')] = "^",
        [('>', '^')] = "<^",
        [('>', 'v')] = "<",
        [('>', '<')] = "<<",
        [('<', 'A')] = ">>^",
        [('<', '^')] = ">^",
        [('<', 'v')] = ">",
        [('<', '>')] = ">>"
    };

    private static string GetNumKeyPadDirections(char from, char to) {
        var (x1, y1) = s_numKeyPad[from];
        var (x2, y2) = s_numKeyPad[to];
        var (xs, ys) = s_numKeyPad[' '];
        var directions = string.Empty;
        while ((x1, y1) != (x2, y2)) {
            if (x2 < x1) {
                if ((x2, y1) == (xs, ys)) {
                    directions += new string('^', y1 - y2);
                    y1 = y2;
                } else {
                    directions += '<';
                    x1 -= 1;
                }
            } else if (y2 < y1) {
                directions += '^';
                y1 -= 1;
            } else if (y2 > y1) {
                if ((x1, y2) == (xs, ys)) {
                    directions += new string('>', x2 - x1);
                    x1 = x2;
                } else {
                    directions += 'v';
                    y1 += 1;
                }
            } else if (x2 > x1) {
                directions += '>';
                x1 += 1;
            }
        }
        return directions;
    }

    private static Dictionary<string, long> EnterNumCode(ReadOnlySpan<char> code) {
        Dictionary<string, long> buttonPressed = [];
        var from = 'A';
        foreach (var to in code) {
            var directions = GetNumKeyPadDirections(from, to);
            directions += 'A';
            buttonPressed.AddOrUpdate(directions, 1);
            from = to;
        }
        return buttonPressed;
    }

    private static void MoveDirKeyPad(string code, long count, Dictionary<string, long> buttons) {
        var from = 'A';
        foreach (var to in code) {
            string directions = (from == to) ? "A" : s_dirKeyPad[(from, to)] + "A";
            buttons.AddOrUpdate(directions, count);
            from = to;
        }
    }

    private static Dictionary<string, long> CountDirKeyPresses(Dictionary<string, long> buttons) {
        Dictionary<string, long> newButtons = [];
        foreach (var (buttonPressed, count) in buttons) {
            MoveDirKeyPad(buttonPressed, count, newButtons);
        }
        return newButtons;
    }

    private static long Solve(PuzzleInput input, int dirKeypads) {
        var totalComplexity = 0L;
        foreach (var code in input.GetLinesAsSpans()) {
            var buttons = EnterNumCode(code);
            Enumerable.Range(0, dirKeypads).ForEach(_ => buttons = CountDirKeyPresses(buttons));

            var complexity = 0L;
            foreach (var (buttonPressed, count) in buttons) {
                complexity += buttonPressed.Length * count;
            }
            totalComplexity += complexity * int.Parse(code[..^1]);
        }
        return totalComplexity;

    }

    public override object? Part1(PuzzleInput input) {
        return Solve(input, 2);
    }

    public override object? Part2(PuzzleInput input) {
        return Solve(input, 25);
    }
}
