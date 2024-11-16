namespace RvB.AoC2016;

public class Day03 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var valid = 0;
        foreach (var spec in input.GetLinesAsSpans()) {
            spec.SplitSpan(' ', SpanSplitOptions.RemoveEmptyEntries).TryTake<int>(out var l1, out var l2, out var l3);
            if (l1 + l2 > l3 && l1 + l3 > l2 && l2 + l3 > l1) {
                valid += 1;
            }
        }
        return valid;
    }

    public override object? Part2(PuzzleInput input) {
        var valid = 0;
        var buffer = new int[3, 3];
        int i = 0;
        foreach (var spec in input.GetLinesAsSpans()) {
            spec.SplitSpan(' ', SpanSplitOptions.RemoveEmptyEntries).TryTake<int>(out var l1, out var l2, out var l3);
            buffer[i, 0] = l1;
            buffer[i, 1] = l2;
            buffer[i, 2] = l3;
            if (i == 2) {
                for (var j = 0; j < 3; j += 1) {
                    if (buffer[2, j] + buffer[0, j] > buffer[1, j] && buffer[2, j] + buffer[1, j] > buffer[0, j] && buffer[0, j] + buffer[1, j] > buffer[2, j]) {
                        valid += 1;
                    }
                }
                i = 0;
            } else {
                i += 1;
            }
        }
        return valid;
    }
}
