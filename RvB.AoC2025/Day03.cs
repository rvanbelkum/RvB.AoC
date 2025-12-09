namespace RvB.AoC2025;

public class Day03 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var sum = 0;
        foreach (var bank in input.GetLines()) {
            if (bank.Length < 2)
                continue;
            var f = bank[0] - '0';
            var s = bank[1] - '0';
            for (var i = 1; i < bank.Length; i += 1) {
                var j = bank[i] - '0';
                if (j > f && i < bank.Length - 1) {
                    f = j;
                    s = bank[i + 1] - '0';
                } else if (j > s) {
                    s = j;
                }
            }
            sum += f * 10 + s;
        }
        return sum;
    }

    public override object? Part2(PuzzleInput input) {
        const int digits = 12;
        var sum = 0L;
        foreach (var bank in input.GetLines()) {
            if (bank.Length < digits)
                continue;
            var largest = new int[digits];
            var skip = -1;
            for (var n = 0; n < digits; n += 1) {
                var result = bank.Skip(skip + 1).SkipLast(digits - n - 1).Index().MaxBy(i => i.Item);
                largest[n] = result.Item - '0';
                skip += 1 + result.Index;
            }
            var joltage = largest.Aggregate(0L, (a, b) => 10 * a + b);
            sum += joltage;
        }
        return sum;
    }
}
