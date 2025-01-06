namespace RvB.AoC2017;

public class Day14 : AoCDay {
    private string Day10_Part2(string text) {
        const int Rounds = 64;
        const int Size = 256;

        var lengths = text.Select(c => (int)c).Concat([17, 31, 73, 47, 23]).ToArray();
        var marks = Enumerable.Range(0, Size).Select(n => (byte)n).ToArray();
        var skipSize = 0;
        var current = 0;

        foreach (var _ in Enumerable.Range(0, Rounds)) {
            foreach (var length in lengths) {
                var l = length;
                var s = current;
                var e = (current + length - 1) % Size;
                while (l > 1) {
                    (marks[s], marks[e]) = (marks[e], marks[s]);
                    s = (s + 1) % Size;
                    e = (e + Size - 1) % Size;
                    l -= 2;
                }
                current = (current + length + skipSize) % Size;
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

    public override object? Part1(PuzzleInput input) {
        var bits = 0;
        foreach (var n in Enumerable.Range(0, 128)) {
            var hash = Day10_Part2(input.AsSpan().ToString() + $"-{n}").AsSpan();
            for (var k = 0; k < hash.Length; k += 2) {
                var bin = int.Parse(hash.Slice(k, 2), System.Globalization.NumberStyles.HexNumber);
                while (bin > 0) {
                    bits += bin & 1;
                    bin >>= 1;
                }
            }
        }
        return bits;
    }

    public override object? Part2(PuzzleInput input) {
        var grid = new Grid<bool>(128, 128);
        foreach (var row in Enumerable.Range(0, 128)) {
            var hash = Day10_Part2(input.AsSpan().ToString() + $"-{row}").AsSpan();
            var col = 0;
            for (var k = 0; k < hash.Length; k += 2) {
                var bin = int.Parse(hash.Slice(k, 2), System.Globalization.NumberStyles.HexNumber);
                var offset = 7;
                while (bin > 0) {
                    grid[col + offset, row] = (bin & 1) == 1;
                    bin >>= 1;
                    offset -= 1;
                }
                col += 8;
            }
        }
        (int Col, int Row) pos;
        if (grid[0, 0]) {
            pos = (0, 0);
        } else {
            pos = grid.Where(c => c.Value).FirstOrDefault().Pos;
        }
        var regions = 0;
        Queue<(int, int)> toVisit = [];
        do {
            toVisit.Enqueue(pos);
            while (toVisit.TryDequeue(out pos)) {
                grid[pos] = false;
                foreach (var cell in grid.GetOrthogonalNeighbors(pos)) {
                    if (grid[cell]) {
                        toVisit.Enqueue(cell);
                    }
                }
            }
            regions += 1;
            pos = grid.Where(c => c.Value).FirstOrDefault().Pos;
        } while (pos != default);
        return regions;
    }
}
