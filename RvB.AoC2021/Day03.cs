namespace RvB.AoC2021;

public class Day03 : AoCDay {
    public override object Part1(PuzzleInput input) {
        int n = 0;
        var lines = input.GetLinesAsSpans();
        var ones = new int[lines.First().Length];
        foreach (var line in lines) {
            for (int i = 0; i < line.Length; ++i) {
                if (line[i] == '1')
                    ones[i]++;
            }
            ++n;
        }
        var g = 0;
        var e = 0;
        for (int i = 0; i < ones.Length; ++i) {
            g *= 2;
            e *= 2;
            if (ones[i] > n / 2)
                g++;
            else
                e++;
        }
        return e * g;
    }

    public override object Part2(PuzzleInput input) {
        var oLines = input.GetLinesAsSpans().ToArray();
        int bit = 0;
        int len = oLines[0].Length;
        while (bit < len && oLines.Length > 1) {
            var ones = oLines.Count(l => l[bit] == '1');
            var zeros = oLines.Length - ones;
            var keep = ones >= zeros ? '1' : '0';
            oLines = oLines.Where(l => l[bit] == keep).ToArray();
            bit += 1;
        }
        var cLines = input.GetLinesAsSpans().ToArray();
        bit = 0;
        while (bit < len && cLines.Length > 1) {
            var ones = cLines.Count(l => l[bit] == '1');
            var zeros = cLines.Length - ones;
            var keep = ones >= zeros ? '0' : '1';
            cLines = cLines.Where(l => l[bit] == keep).ToArray();
            bit += 1;
        }
        var o = 0;
        var c = 0;
        for (int i = 0; i < len; ++i) {
            o *= 2;
            c *= 2;
            if (oLines[0][i] == '1')
                o++;
            if (cLines[0][i] == '1')
                c++;
        }
        return c * o;
    }
}
