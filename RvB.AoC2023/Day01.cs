using System.Buffers;

namespace RvB.AoC2023;

public class Day01 : AoCDay {
    private static readonly SearchValues<char> s_digits = SearchValues.Create("123456789");

    public override object Part1(PuzzleInput input) {
        long result = 0;

        foreach (var line in input.GetLinesAsSpans()) {
            var f = line.First(char.IsDigit);
            var l = line.Last(char.IsDigit);
            var n = 10 * (f - '0') + l - '0';
            result += n;
        }

        return result;
    }

    public override object Part2(PuzzleInput input) {
        string[] digitNames = ["one", "two", "three", "four", "five", "six", "seven", "eight", "nine"];

        long result = 0;

        foreach (var line in input.GetLinesAsSpans()) {
            int fmin = int.MaxValue;
            int fmax = int.MinValue;
            int fminval = 0;
            int fmaxval = 0;
            for (int d = 1; d <= 9; ++d) {
                var i = line.IndexOf(digitNames[d - 1]);
                if (i >= 0 && i < fmin) {
                    fmin = i;
                    fminval = d;
                }
                i = line.LastIndexOf(digitNames[d - 1]);
                if (i >= 0 && i > fmax) {
                    fmax = i;
                    fmaxval = d;
                }
            }
            var f = line.IndexOfAny(s_digits);
            if (f >= 0 && f < fmin) {
                fminval = line[f] - '0';
            }
            f = line.LastIndexOfAny(s_digits);
            if (f >= 0 && f > fmax) {
                fmaxval = line[f] - '0';
            }
            var n = 10 * fminval + fmaxval;
            result += n;
        }
        return result;
    }
}
