using System;

namespace RvB.AoC2019;

static class Ext {
    public static int Sum(this Span<int> span, int count) {
        int sum = 0;
        for (int i = 0; i < count && i < span.Length; i++) {
            sum += span[i];
        }
        return sum;
    }
}

public class Day16 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var inputArray = input.Text.Select(c => c - '0').ToArray();
        var inputSpan = inputArray.AsSpan();
        var outputArray = new int[inputArray.Length];
        var outputSpan = outputArray.AsSpan();

        /*
         * Pattern = [0, 1, 0, -1];
         * Translate in skips, adds, skips and subtracts
         */

        foreach (var _ in Enumerable.Range(0, 100)) {
            for (var n = 1; n <= inputSpan.Length; n += 1) {
                var d = 0;
                var list = inputSpan.Slice(n - 1);
                while (list.Length > 0) {
                    d += list.Sum(n);
                    if (list.Length < 2 * n) {
                        break;
                    }
                    list = list.Slice(2 * n);
                    d -= list.Sum(n);
                    if (list.Length < 2 * n) {
                        break;
                    }
                    list = list.Slice(2 * n);
                }
                outputSpan[n - 1] = Math.Abs(d % 10);
            }
            var tmp = inputSpan;
            inputSpan = outputSpan;
            outputSpan = tmp;
        }
        return string.Join("", inputSpan[..8].ToArray());
    }

    public override object? Part2(PuzzleInput input) {
        var offset = int.Parse(input.Text.AsSpan()[..7]);
        var inputArray = Enumerable.Range(0, 10_000).SelectMany(_ => input.Text.Select(c => c - '0')).Skip(offset).ToArray();
        var outputArray = new int[inputArray.Length];

        for (var iteration = 0; iteration < 100; iteration++) {
            var count = 0;
            for (var location = inputArray.Length - 1; location >= 0; location--) {
                count = (count + inputArray[location]) % 10;
                outputArray[location] = count;
            }
            inputArray = outputArray;
        }
        return string.Join("", inputArray[..8]);
    }
}
