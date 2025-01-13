namespace RvB.AoC2017;

public class Day10 : AoCDay {
    const int MaxSize = 256;

    public static byte[] CreateHash(int rounds, List<int> numbers, IEnumerable<byte> marks) {
        var skipSize = 0;
        var current = 0;
        var result = marks.ToArray();
        foreach (var _ in Enumerable.Range(0, rounds)) {
            foreach (var length in numbers) {
                var l = length;
                var s = current;
                var e = (current + length - 1) % MaxSize;
                while (l > 1) {
                    (result[s], result[e]) = (result[e], result[s]);
                    s = (s + 1) % MaxSize;
                    e = (e + MaxSize - 1) % MaxSize;
                    l -= 2;
                }
                current = (current + length + skipSize) % MaxSize;
                skipSize += 1;
            }
        }
        return result;
    }

    public static byte[] CreateDenseHash(byte[] marks) {
        var denseHash = new byte[16];
        for (var i = 0; i < 16; ++i) {
            for (var j = 0; j < 16; ++j) {
                denseHash[j] ^= marks[i + 16 * j];
            }
        }
        return denseHash;
    }

    public static string CreateHashWithSuffix(int rounds, ReadOnlySpan<char> numbers) {
        var lengths = numbers.Select(c => (int)c).ToList();
        lengths.AddRange([17, 31, 73, 47, 23]);
        var marks = Enumerable.Range(0, MaxSize).Select(n => (byte)n);
        return Convert.ToHexString(CreateDenseHash(CreateHash(rounds, lengths, marks))).ToLower();
    }

    public override object? Part1(PuzzleInput input) {
        var lengths = input.AsSpan().SplitSpan(",").ToNumberList<int>();
        var marks = Enumerable.Range(0, MaxSize).Select(n => (byte)n);

        var hash = CreateHash(1, lengths, marks);
        return hash[0] * hash[1];
    }

    public override object? Part2(PuzzleInput input) {
        const int Rounds = 64;
        return CreateHashWithSuffix(Rounds, input);
    }
}
