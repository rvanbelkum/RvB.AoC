namespace RvB.AoC2017;

public class Day10 : AoCDay {
    const int SIZE = 256;

    public override object? Part1(PuzzleInput input) {
        var lengths = input.AsSpan().SplitSpan(",").ToNumberArray<int>();

        var marks = Enumerable.Range(0, SIZE).ToArray();
        var skipSize = 0;
        var current = 0;
        foreach (var length in lengths) {
            var l = length;
            var s = current;
            var e = (current + length - 1) % SIZE;
            while (l > 1) {
                (marks[s], marks[e]) = (marks[e], marks[s]);
                s = (s + 1) % SIZE;
                e = (e + SIZE - 1) % SIZE;
                l -= 2;
            }
            current = (current + length + skipSize) % SIZE;
            skipSize += 1;
        }
        return marks[0] * marks[1];
    }

    public override object? Part2(PuzzleInput input) {
        const int Rounds = 64;

        var lengths = input.AsSpan().Select(c => (int)c).ToList();
        lengths.AddRange([17, 31, 73, 47, 23]);
        var marks = Enumerable.Range(0, SIZE).Select(n => (byte)n).ToArray();
        var skipSize = 0;
        var current = 0;

        foreach (var _ in Enumerable.Range(0, Rounds)) {
            foreach (var length in lengths) {
                var l = length;
                var s = current;
                var e = (current + length - 1) % SIZE;
                while (l > 1) {
                    (marks[s], marks[e]) = (marks[e], marks[s]);
                    s = (s + 1) % SIZE;
                    e = (e + SIZE - 1) % SIZE;
                    l -= 2;
                }
                current = (current + length + skipSize) % SIZE;
                skipSize += 1;
            }
        }
        var denseHash = new byte[16];
        for (var i = 0; i < 16; ++i) {
            for (var j = 0; j < 16; ++j) {
                denseHash[j] ^= marks[i + 16 * j];
            }
        }
        return Convert.ToHexString(denseHash).ToLower();
    }
}
