namespace RvB.AoC2015;

public class Day02 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        int total = 0;
        foreach (var box in input.GetLinesAsSpans()) {
            _ = box.SplitSpan('x').TryTake(out int l, out int w, out int h);
            var lw = l * w;
            var lh = l * h;
            var wh = w * h;
            total += 2 * (lw + lh + wh) + MathEx.Min(lw, lh, wh);
        }
        return total;
    }

    public override object? Part2(PuzzleInput input) {
        int total = 0;
        foreach (var box in input.GetLinesAsSpans()) {
            _ = box.SplitSpan('x').TryTake(out int l, out int w, out int h);
            total += 2 * (l + w + h - MathEx.Max(l, w, h)) + l * w * h;
        }
        return total;
    }
}
