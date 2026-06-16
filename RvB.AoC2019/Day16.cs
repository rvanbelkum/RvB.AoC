namespace RvB.AoC2019;

static class Ext {
    public static int Sum(this Span<int> span, int count) {
        int sum = 0;
        for (int i = 0; i < count && i < span.Length; i++) {
            sum += span[i];
        }
        return sum;
    }

    public static int Sum(this Span<int> span) {
        int sum = 0;
        foreach (var n in span) {
            sum += n;
        }
        return sum;
    }
}

public class Day16 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var inputArray = input.AsStringRange().Select(c => c - '0').ToArray();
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
                    d += list[..Math.Min(list.Length, n)].Sum();
                    if (list.Length < 2 * n) {
                        break;
                    }
                    list = list.Slice(2 * n);
                    d -= list[..Math.Min(list.Length, n)].Sum();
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
        var span = input.AsStringRange();
        var offset = int.Parse(input.AsStringRange()[..7]);

        var arraySize = 10_000 * span.Length - offset;
        var inputArray = new int[arraySize];
        var size = 0;
        var spanIndex = offset % span.Length;
        while (size < arraySize) {
            inputArray[size++] = (span[spanIndex] - '0');
            if (++spanIndex == span.Length)
                spanIndex = 0;
        }

        var maxValue = int.MaxValue / 2; // To save on the number of modulo calculations

        for (var iteration = 0; iteration < 100; iteration++) {
            int count = inputArray[^1];
            for (var location = inputArray.Length - 2; location >= 0; location--) {
                if ((count += inputArray[location]) >= maxValue)
                    count %= 10;
                inputArray[location] = count;
            }
        }
        return string.Join("", inputArray[..8].AsEnumerable().Select(n => n % 10));
    }
}
