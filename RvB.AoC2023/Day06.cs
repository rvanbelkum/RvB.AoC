namespace RvB.AoC2023;

public class Day06 : AoCDay {
    private static int GetWinCount(double raceTime, double distance) {
        double d = Math.Sqrt(raceTime * raceTime - 4 * distance);
        var result = (int)((raceTime + d) / 2) - (int)Math.Ceiling((raceTime - d) / 2) + 1;
        if (d % 1 == 0) {
            result -= 2;
        }
        return result;
    }

    public override object Part1(PuzzleInput input) {
        var (time, dist) = input.GetLinesAsSpans();
        time.SplitSpan(' ', SpanSplitOptions.RemoveEmptyEntries).Skip(1).TryTake(out int t1, out int t2, out int t3, out int t4);
        dist.SplitSpan(' ', SpanSplitOptions.RemoveEmptyEntries).Skip(1).TryTake(out int d1, out int d2, out int d3, out int d4);

        List<(int Time, int Dist)> set = [(t1, d1), (t2, d2), (t3, d3), (t4, d4)];

        long result = 1;
        foreach (var s in set) {
            var count = GetWinCount(s.Time, s.Dist);
            result *= count;
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {
        var (time, dist) = input.GetLinesAsSpans();
        var (t1, t2, t3, t4) = time.SplitSpan(' ', SpanSplitOptions.RemoveEmptyEntries).Skip(1);
        var (d1, d2, d3, d4) = dist.SplitSpan(' ', SpanSplitOptions.RemoveEmptyEntries).Skip(1);
        return GetWinCount(long.Parse($"{t1}{t2}{t3}{t4}"), long.Parse($"{d1}{d2}{d3}{d4}"));
    }
}
