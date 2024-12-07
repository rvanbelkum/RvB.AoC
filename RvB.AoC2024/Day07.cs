namespace RvB.AoC2024;

public class Day07 : AoCDay {
    private static bool Calc2(long target, long first, ReadOnlySpan<long> rest) {
        var res1 = first + rest[0];
        var res2 = first * rest[0];
        if (rest.Length == 1) {
            return res1 == target || res2 == target;
        }
        rest = rest[1..];
        if (res1 <= target && Calc2(target, res1, rest)) {
            return true;
        }
        if (res2 <= target && Calc2(target, res2, rest)) {
            return true;
        }
        return false;
    }

    public override object? Part1(PuzzleInput input) {
        var sum = 0L;
        foreach (var line in input.GetLinesAsSpans()) {
            var (result, parts) = line.SplitSpan(": ");
            var target = long.Parse(result);
            var numbers = parts.SplitSpan(" ").ToNumberArray<long>();
            if (Calc2(target, numbers[0], numbers.AsSpan()[1..])) {
                sum += target;
            }
        }
        return sum;
    }

    private static bool Calc3(long target, long first, ReadOnlySpan<long> rest) {
        var res1 = first + rest[0];
        var res2 = first * rest[0];
        var nrOfDigits = (int)Math.Floor(Math.Log10(rest[0])) + 1;
        var res3 = first * (long)Math.Pow(10, nrOfDigits) + rest[0];

        if (rest.Length == 1) {
            return res1 == target || res2 == target || res3 == target;
        }
        rest = rest[1..];
        if (res1 <= target && Calc3(target, res1, rest)) {
            return true;
        }
        if (res2 <= target && Calc3(target, res2, rest)) {
            return true;
        }
        if (res3 <= target && Calc3(target, res3, rest)) {
            return true;
        }
        return false;
    }

    public override object? Part2(PuzzleInput input) {
        var sum = 0L;
        foreach (var line in input.GetLinesAsSpans()) {
            var (result, parts) = line.SplitSpan(": ");
            var target = long.Parse(result);
            var numbers = parts.SplitSpan(" ").ToNumberArray<long>();
            if (Calc3(target, numbers[0], numbers.AsSpan()[1..])) {
                sum += target;
            }
        }
        return sum;
    }
}
