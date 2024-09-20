namespace RvB.AoC2015;

public class Day08 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var rawCount = 0;
        var count = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            rawCount += line.Length;
            var i = 1;
            while (i < line.Length - 1) {
                if (line[i] == '\\') {
                    i += line[i + 1] switch {
                        '\\' or '"' => 2,
                        'x' => 4,
                        _ => throw new NotImplementedException()
                    };
                } else {
                    i += 1;
                }
                count += 1;
            }
        }
        return rawCount - count;
    }

    public override object? Part2(PuzzleInput input) {
        var rawCount = 0;
        var newCount = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            rawCount += line.Length;
            var i = 1;
            newCount += 6; // opening and closing "
            while (i < line.Length - 1) {
                if (line[i] == '\\' || line[i] == '"') {
                    newCount += 2;
                } else {
                    newCount += 1;
                }
                i += 1;
            }
        }
        return newCount - rawCount;
    }
}
