namespace RvB.AoC2025;

public class Day02 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var invalidIdSum = 0L;
        foreach (var range in input.AsStringRange().Split(',')) {
            var (sStart, sEnd) = range.Split('-');
            var start = long.Parse(sStart);
            var end = long.Parse(sEnd);
            for (var l = sStart.Length; l <= sEnd.Length; l++) {
                if (l % 2 != 0)
                    continue;
                var offset = MathEx.Pow(10, l / 2);
                var n = (sStart.Length < l) ? offset / 10 : long.Parse(sStart[0..(l / 2)]);
                while (n < offset) {
                    var candidate = n * offset + n;
                    if (candidate > end)
                        break;
                    if (candidate >= start) {
                        invalidIdSum += candidate;
                    }
                    n += 1;
                }
            }
        }
        return invalidIdSum;
    }

    public override object? Part2(PuzzleInput input) {
        var invalidIds = new HashSet<long>();
        foreach (var range in input.AsStringRange().Split(',')) {
            var (sStart, sEnd) = range.Split('-');
            var start = long.Parse(sStart);
            var end = long.Parse(sEnd);
            for (var repeatLen = 1; repeatLen <= sEnd.Length / 2; repeatLen += 1) {
                for (var l = sStart.Length; l <= sEnd.Length; l++) {
                    if (l % repeatLen != 0)
                        continue;
                    var repeatCount = l / repeatLen;
                    if (repeatCount < 2) {
                        continue;
                    }
                    var offset = MathEx.Pow(10, repeatLen);
                    var n = (sStart.Length < l) ? offset / 10 : long.Parse(sStart[0..repeatLen]);
                    while (n < offset) {
                        var candidate = 0l;
                        for (var i = 0; i < repeatCount; i++) {
                            candidate = offset * candidate + n;
                        }
                        if (candidate > end)
                            break;
                        if (candidate >= start) {
                            invalidIds.Add(candidate);
                        }
                        n += 1;
                    }
                }
            }
        }
        return invalidIds.Sum();
    }
}
