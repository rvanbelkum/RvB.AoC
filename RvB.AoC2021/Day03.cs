namespace RvB.AoC2021;

public class Day03 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var lines = input.AsLineArray;
        int n = 0;
        int[] ones = new int[lines[0].Length];
        foreach (var line in lines) {
            if (line.Length == 0)
                continue;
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
        result = e * g;

        return result;
    }
    public override object Part2(PuzzleInput input) {
        long result = 0;

        var oLines = input.AsLineArray.Where(l => l.Length > 0).ToList();
        int bit = 0;
        int len = oLines[0].Length;
        while (bit < len && oLines.Count > 1) {
            var ones = oLines.Count(l => l[bit] == '1');
            var zeros = oLines.Count - ones;
            var keep = ones >= zeros ? '1' : '0';
            oLines = oLines.Where(l => l[bit] == keep).ToList();
            ++bit;
        }
        var cLines = input.AsLineArray.Where(l => l.Length > 0).ToList();
        bit = 0;
        while (bit < len && cLines.Count > 1) {
            var ones = cLines.Count(l => l[bit] == '1');
            var zeros = cLines.Count - ones;
            var keep = ones >= zeros ? '0' : '1';
            cLines = cLines.Where(l => l[bit] == keep).ToList();
            ++bit;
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
        result = c * o;

        return result;
    }
}
