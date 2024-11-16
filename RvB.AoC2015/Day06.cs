namespace RvB.AoC2015;

public class Day06 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var lights = new bool[1000 * 1000];
        foreach (var line in input.GetLinesAsSpans()) {
            var e = line.SplitSpan(' ');
            e.TryTake(out var action);
            if (action.SequenceEqual("toggle")) {
                var (c1, _, c2) = e;
                c1.SplitSpan(',').TryTake(out int x1, out int y1);
                c2.SplitSpan(',').TryTake(out int x2, out int y2);
                for (var y = y1; y <= y2; y += 1) {
                    for (var x = x1; x <= x2; x += 1) {
                        lights[1000 * y + x] = !lights[1000 * y + x];
                    }
                }
            } else {
                e.TryTake(out var onOff);
                var value = onOff.SequenceEqual("on");
                var (c1, _, c2) = e;
                c1.SplitSpan(',').TryTake(out int x1, out int y1);
                c2.SplitSpan(',').TryTake(out int x2, out int y2);
                for (var y = y1; y <= y2; y += 1) {
                    for (var x = x1; x <= x2; x += 1) {
                        lights[1000 * y + x] = value;
                    }
                }
            }
        }
        return lights.Count(l => l);
    }

    public override object? Part2(PuzzleInput input) {
        var lights = new int[1000 * 1000];
        foreach (var line in input.GetLinesAsSpans()) {
            var e = line.SplitSpan(' ');
            e.TryTake(out var action);
            if (action.SequenceEqual("toggle")) {
                var (c1, _, c2) = e;
                c1.SplitSpan(',').TryTake(out int x1, out int y1);
                c2.SplitSpan(',').TryTake(out int x2, out int y2);
                for (var y = y1; y <= y2; y += 1) {
                    for (var x = x1; x <= x2; x += 1) {
                        lights[1000 * y + x] += 2;
                    }
                }
            } else {
                e.TryTake(out var onOff);
                var value = onOff.SequenceEqual("on") ? 1 : -1;
                var (c1, _, c2) = e;
                c1.SplitSpan(',').TryTake(out int x1, out int y1);
                c2.SplitSpan(',').TryTake(out int x2, out int y2);
                for (var y = y1; y <= y2; y += 1) {
                    for (var x = x1; x <= x2; x += 1) {
                        var i = 1000 * y + x;
                        lights[i] = Math.Max(0, lights[i] + value);
                    }
                }
            }
        }
        return lights.Sum();
    }
}
