namespace RvB.AoC2016;

using Range = (uint Start, uint End);

public class Day20 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        List<Range> ranges = [];
        foreach (var line in input.GetLinesAsSpans()) {
            line.SplitSpan('-').TryTake(out uint s, out uint e);
            ranges.Add((s, e));
        }
        ranges = ranges.OrderBy(r => r.Start).ToList();

        var (start, end) = ranges[0];
        uint result = 0;
        if (start == 0) {
            var i = 1;
            while (i < ranges.Count && ranges[i].Start <= end + 1) {
                end = Math.Max(end, ranges[i].End);
                i += 1;
            }
            result = end + 1;
        }
        return result;
    }

    public override object? Part2(PuzzleInput input) {
        List<Range> ranges = [];
        foreach (var line in input.GetLinesAsSpans()) {
            line.SplitSpan('-').TryTake(out uint s, out uint e);
            ranges.Add((s, e));
        }
        ranges = ranges.OrderBy(r => r.Start).ToList();

        var (start, end) = ranges[0];
        var result = start;
        var i = 1;
        while (true) {
            while (i < ranges.Count && ranges[i].Start <= end + 1) {
                end = Math.Max(end, ranges[i].End);
                i += 1;
            }
            if (end == uint.MaxValue) {
                break;
            }
            if (i == ranges.Count) {
                result += uint.MaxValue - end;
                break;
            }
            result += ranges[i].Start - end - 1;
            end = ranges[i].End;
            i += 1;
        }
        return result;
    }
}
