namespace RvB.AoC2022;

public class Day25 : AoCDay {
    static int FromSnafu(char c) {
        return c switch {
            '2' => 2,
            '1' => 1,
            '0' => 0,
            '-' => -1,
            '=' => -2,
            _ => throw new NotImplementedException(),
        };
    }
    static char ToSnafu(int d) {
        return d switch {
            -2 => '=',
            -1 => '-',
            0 => '0',
            1 => '1',
            2 => '2',
            _ => throw new NotImplementedException(),
        };
    }
    static long FromSnafu(ReadOnlySpan<char> snafu) {
        long n = 0;
        foreach (var d in snafu) {
            n = 5 * n + FromSnafu(d);
        }
        return n;
    }

    static string ToSnafu(long num) {
        var snafu = string.Empty;
        while (num != 0) {
            var d = (num - 3) % 5;
            if (d < 0)
                d += 5;
            d -= 2;
            snafu = ToSnafu((int)d) + snafu;
            num = (num - d) / 5;
        }
        return snafu;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        foreach (var line in input.GetLinesAsSpans()) {
            result += FromSnafu(line);
        }
        return ToSnafu(result);
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        return result;
    }
}
