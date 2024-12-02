namespace RvB.AoC2024;

public class Day02 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var safeCount = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            var e = line.SplitSpan(' ');
            _ = e.TryTake(out int v1, out int v2);
            int incr = Math.Sign(v2 - v1);
            bool safe = true;
            do {
                var diff = v2 - v1;
                if (Math.Abs(diff) > 3 || diff == 0 || Math.Sign(diff) != incr) {
                    safe = false;
                    break;
                }
                v1 = v2;
            } while (e.TryTake(out v2));
            if (safe) {
                safeCount += 1;
            }
        }
        return safeCount;
    }

    public override object? Part2(PuzzleInput input) {
        var safeCount = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            var levels = line.SplitSpan(' ').ToNumberArray<int>();
            for (var skipLevel = -1; skipLevel < levels.Length; skipLevel++) {
                if (IsSafe(levels, skipLevel)) {
                    safeCount += 1;
                    break;
                }
            }
        }
        return safeCount;

        static bool IsSafe(int[] levels, int skip) {
            int i = 0;
            if (skip == i) {
                i += 1;
            }
            var v1 = levels[i++];
            if (skip == i) {
                i += 1;
            }
            int incr = Math.Sign(levels[i] - v1);
            bool safe = true;
            while (i < levels.Length) {
                var v2 = levels[i];
                var diff = v2 - v1;
                if (Math.Abs(diff) > 3 || diff == 0 || Math.Sign(diff) != incr) {
                    safe = false;
                    break;
                }
                v1 = v2;
                if (skip == i)
                    i += 1;
                i += 1;
            }
            return safe;
        }
    }
}
