namespace RvB.AoC2017;

public class Day13 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        Dictionary<int, int> scanners = [];
        var maxDepth = 0;
        foreach (var item in input.GetLinesAsSpans()) {
            var (depth, range) = item.SplitSpan(": ");
            maxDepth = int.Parse(depth);
            scanners.Add(maxDepth, int.Parse(range));
        }
        var severity = 0;
        var currDepth = 0;
        while (currDepth <= maxDepth) {
            if (scanners.TryGetValue(currDepth, out var range)) {
                // cycle length = 2r-2 => pos = d % (2r-2)
                if (currDepth % (2 * (range - 1)) == 0) {
                    severity += currDepth * range;
                }
            }
            currDepth += 1;
        }
        return severity;
    }

    public override object? Part2(PuzzleInput input) {
        Dictionary<int, int> scanners = [];
        foreach (var item in input.GetLinesAsSpans()) {
            var (depth, range) = item.SplitSpan(": ");
            scanners.Add(int.Parse(depth), 2 * (int.Parse(range) - 1));
        }

        var delay = 1;
        while (true) {
            var allPassed = true;
            foreach (var (depth, cycle) in scanners) {
                if ((delay + depth) % cycle == 0) {
                    allPassed = false;
                    break;
                }
            }
            if (allPassed) {
                break;
            }
            delay += 1;
        }
        return delay;
    }
}
