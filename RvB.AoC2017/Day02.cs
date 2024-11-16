namespace RvB.AoC2017;

public class Day02 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var checksum = 0;
        foreach (var row in input.GetLinesAsSpans()) {
            var min = int.MaxValue;
            var max = int.MinValue;
            foreach (var cell in row.SplitSpan("\t")) {
                var value = int.Parse(cell);
                min = Math.Min(min, value);
                max = Math.Max(max, value);
            }
            checksum += max - min;
        }
        return checksum;
    }

    public override object? Part2(PuzzleInput input) {
        var checksum = 0;
        foreach (var row in input.GetLinesAsSpans()) {
            var cells = row.SplitSpan("\t").ToNumberArray<int>();
            for (var c1 = 0; c1 < cells.Length; c1++) {
                var d = GetDivisor(c1);
                if (d > 0) {
                    checksum += d;
                    break;
                }
            }

            int GetDivisor(int c1) {
                for (var c2 = c1 + 1; c2 < cells.Length; c2++) {
                    if (cells[c1] > cells[c2] && cells[c1] % cells[c2] == 0) {
                        return cells[c1] / cells[c2];
                    } else if (cells[c2] > cells[c1] && cells[c2] % cells[c1] == 0) {
                        return cells[c2] / cells[c1];
                    }
                }
                return 0;
            }
        }
        return checksum;
    }
}
