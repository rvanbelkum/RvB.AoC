namespace RvB.AoC2016;

using Pos = (int X, int Y);

public class Day02 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        Dictionary<Pos, int> map = new() {
            [(0, 0)] = 1,
            [(1, 0)] = 2,
            [(2, 0)] = 3,
            [(0, 1)] = 4,
            [(1, 1)] = 5,
            [(2, 1)] = 6,
            [(0, 2)] = 7,
            [(1, 2)] = 8,
            [(2, 2)] = 9,
        };
        Pos position = (1, 1);
        var result = string.Empty;
        foreach (var code in input.GetLinesAsSpans()) {
            foreach (var dir in code) {
                Pos newPosition = dir switch {
                    'D' => (position.X, position.Y + 1),
                    'U' => (position.X, position.Y - 1),
                    'L' => (position.X - 1, position.Y),
                    'R' => (position.X + 1, position.Y),
                    _ => throw new NotImplementedException(),
                };
                if ((uint)newPosition.X < (uint)3 && (uint)newPosition.Y < (uint)3) {
                    position = newPosition;
                }
            }
            result += map[position];
        }
        return result;
    }

    public override object? Part2(PuzzleInput input) {
        Dictionary<Pos, char> map = new() {
            [(0, -2)] = '1',
            [(-1, -1)] = '2',
            [(0, -1)] = '3',
            [(1, -1)] = '4',
            [(-2, 0)] = '5',
            [(-1, 0)] = '6',
            [(0, 0)] = '7',
            [(1, 0)] = '8',
            [(2, 0)] = '9',
            [(-1, 1)] = 'A',
            [(0, 1)] = 'B',
            [(1, 1)] = 'C',
            [(0, 2)] = 'D',
        };
        Pos position = (-2, 0);
        var result = string.Empty;
        foreach (var code in input.GetLinesAsSpans()) {
            foreach (var dir in code) {
                Pos newPosition = dir switch {
                    'D' => (position.X, position.Y + 1),
                    'U' => (position.X, position.Y - 1),
                    'L' => (position.X - 1, position.Y),
                    'R' => (position.X + 1, position.Y),
                    _ => throw new NotImplementedException(),
                };
                if (map.ContainsKey(newPosition)) {
                    position = newPosition;
                }
            }
            result += map[position];
        }
        return result;
    }
}
