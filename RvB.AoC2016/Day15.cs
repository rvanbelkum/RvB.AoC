using System.Runtime.InteropServices;

namespace RvB.AoC2016;

public class Day15 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        List<(int, int)> pairs = [];
        int d = 1;
        foreach (var discDef in input.GetLinesAsSpans()) {
            var parts = discDef.SplitSpan(' ');
            var count = int.Parse(parts.Skip(3).First());
            var start = int.Parse(parts.Last()[..^1]);

            var res = count - start - d;
            if (res < 0) {
                res += count;
            }
            pairs.Add((count, res % count));
            d += 1;
        }
        return MathEx.ChineseRemainderTheorem<int>(CollectionsMarshal.AsSpan(pairs));
    }

    public override object? Part2(PuzzleInput input) {
        List<(int, int)> pairs = [];
        int d = 1;
        foreach (var discDef in input.GetLinesAsSpans()) {
            var parts = discDef.SplitSpan(' ');
            var count = int.Parse(parts.Skip(3).First());
            var start = int.Parse(parts.Last()[..^1]);

            var res = count - start - d;
            if (res < 0) {
                res += count;
            }
            pairs.Add((count, res % count));
            d += 1;
        }
        pairs.Add((11, (11 - d) % 11));
        return MathEx.ChineseRemainderTheorem<int>(CollectionsMarshal.AsSpan(pairs));
    }
}
