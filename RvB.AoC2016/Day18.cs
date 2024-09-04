namespace RvB.AoC2016;

public class Day18 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var row1 = input.Text.Select(c => c == '.').ToArray();
        var row2 = new bool[row1.Length];

        var count = row1.Count(t => t);
        for (int i = 1; i < 40; ++i) {
            for (var t = 0; t < row1.Length; t++) {
                if (t == 0)
                    row2[t] = row1[t + 1];
                else if (t == row1.Length - 1)
                    row2[t] = row1[t - 1];
                else {
                    row2[t] = row1[t - 1] == row1[t + 1];
                }
                if (row2[t]) {
                    count += 1;
                }
            }
            (row1, row2) = (row2, row1);
        }
        return count;
    }

    public override object? Part2(PuzzleInput input) {
        var row1 = input.Text.Select(c => c == '.').ToArray();
        var row2 = new bool[row1.Length];

        var count = row1.Count(t => t);
        for (int i = 1; i < 400_000; ++i) {
            for (var t = 0; t < row1.Length; t++) {
                if (t == 0)
                    row2[t] = row1[t + 1];
                else if (t == row1.Length - 1)
                    row2[t] = row1[t - 1];
                else {
                    row2[t] = row1[t - 1] == row1[t + 1];
                }
                if (row2[t]) {
                    count += 1;
                }
            }
            (row1, row2) = (row2, row1);
        }
        return count;
    }
}
