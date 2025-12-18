namespace RvB.AoC2025;

public class Day10 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var totalClicks = 0;
        foreach (var line in input.GetLines()) {
            var iterator = line.Split(' ');
            var targetPattern = iterator.First()[1..^1];
            var targetValue = targetPattern.Aggregate(0, (a, c) => (a << 1) + (c == '#' ? 1 : 0));
            var buttonValues = iterator.Skip(1).SkipLast(1)
                .Select(b => b[1..^1].Split(',').Aggregate(0, (a, c) => a + (1 << (targetPattern.Length - 1 - int.Parse(c)))))
                .ToArray();

            var buttonCount = Dijkstra.CalcMinimalDistance(0, targetValue, Next, 0);
            totalClicks += buttonCount;

            IEnumerable<int> Next(int value) {
                foreach (var buttonValue in buttonValues) {
                    yield return value ^ buttonValue;
                }
            }
        }
        return totalClicks;
    }


    // From: https://old.reddit.com/r/adventofcode/comments/1pk87hl/2025_day_10_part_2_bifurcate_your_way_to_victory/
    private static Dictionary<ValueArray<int>, int> Patterns(int[][] buttons, int num_variables) {
        var result = new Dictionary<ValueArray<int>, int> {
            { new ValueArray<int>(num_variables), 0 }
        };
        var num_buttons = buttons.Length;

        foreach (var pattern_len in Enumerable.Range(1, num_buttons)) {
            foreach (var buttonSubset in SetsV2.SubsetsOrderInsensitive(Enumerable.Range(0, num_buttons), pattern_len)) {
                var pattern = new ValueArray<int>(num_variables);
                foreach (var button in buttonSubset) {
                    for (int i = 0; i < buttons[button].Length; i++) {
                        pattern[buttons[button][i]] += 1;
                    }
                }
                if (!result.ContainsKey(pattern)) {
                    result[pattern] = pattern_len;
                }
            }
        }
        return result;
    }

    private static int SolveSingle(int[][] buttons, int[] goal) {
        var patternCosts = Patterns(buttons, goal.Length);
        var cache = new Dictionary<ValueArray<int>, int?>();

        int? SolveSingleCached(ValueArray<int> goal) {
            if (goal.All(i => i == 0))
                return 0;
            if (cache.TryGetValue(goal, out var clickCount))
                return clickCount;
            clickCount = null;
            foreach (var (pattern, cost) in patternCosts) {
                if (TryHalving(pattern, goal, out var subGoal)) {
                    var subClickCount = SolveSingleCached(subGoal);
                    if (subClickCount is not null) {
                        clickCount = int.Min(clickCount ?? int.MaxValue, cost + 2 * subClickCount.Value);
                    }
                }
            }
            cache[goal] = clickCount;
            return clickCount;
        }
        return SolveSingleCached(new(goal))!.Value;

        bool TryHalving(ValueArray<int> pattern, ValueArray<int> goal, out ValueArray<int> result) {
            result = new(pattern.Length);
            for (int i = 0; i < pattern.Length; i += 1) {
                var p = pattern[i];
                var g = goal[i];
                if (p > g || p % 2 != g % 2) {
                    return false;
                }
                result[i] = (g - p) / 2;
            }
            return true;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var totalClicks = 0;
        foreach (var line in input.GetLines()) {
            var iterator = line.Split(' ');
            var targetPattern = iterator.First()[1..^1];
            var buttons = iterator.Skip(1).SkipLast(1)
                .Select(b => b[1..^1].Split(',').Select(n => int.Parse(n)).ToArray())
                .ToArray();
            var targetValues = iterator.Last()[1..^1].Split(',').Select(n => int.Parse(n)).ToArray();
            var clicks = SolveSingle(buttons, targetValues);
            totalClicks += clicks;
        }
        return totalClicks;
    }
}
