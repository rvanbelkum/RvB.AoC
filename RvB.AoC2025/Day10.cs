using System.Runtime.InteropServices;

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
    private static int GetMinButtonPresses(int[][] buttons, int[] target) {
        const int Infinite = 1_000_000;

        var effect = new Dictionary<BitSet32, ValueArray<int>>();
        var patterns = new Dictionary<BitSet32, List<BitSet32>>();
        var max = MathEx.Pow(2, buttons.Length);
        for (var pressedValue = 0L; pressedValue < max; pressedValue += 1) {
            var pressedButtons = new BitSet32((uint)pressedValue);
            var jolt = new ValueArray<int>(target.Length);
            foreach (var button in pressedButtons) {
                foreach (var targetIndex in buttons[button]) {
                    jolt[targetIndex] += 1;
                }
            }
            effect[pressedButtons] = jolt;
            var lights = new BitSet32(jolt.Select(j => j % 2 == 1));
            ref var item = ref CollectionsMarshal.GetValueRefOrAddDefault(patterns, lights, out var exists);
            if (exists) {
                item!.Add(pressedButtons);
            } else {
                item = [pressedButtons];
            }
        }
        var cache = new Dictionary<ValueArray<int>, int>(128);
        return GetMinButtonPressesRecusive(new(target));

        int GetMinButtonPressesRecusive(ValueArray<int> target) {
            if (cache.TryGetValue(target, out var total)) {
                return total;
            }
            if (target.All(t => t == 0)) {
                total = 0;
            } else if (target.Any(t => t < 0)) {
                total = Infinite;
            } else {
                total = Infinite;
                var lights = new BitSet32(target.Select(t => t % 2 == 1));
                if (patterns.TryGetValue(lights, out var presses)) {
                    foreach (var pressed in presses) {
                        var change = effect[pressed];
                        var newTarget = new ValueArray<int>(change.Zip(target).Select(z => (z.Second - z.First) / 2));
                        total = Math.Min(total, pressed.Count + 2 * GetMinButtonPressesRecusive(newTarget));
                    }
                }
            }
            cache[target] = total;
            return total;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var totalClicks = 0;
        foreach (var line in input.GetLines()) {
            var iterator = line.Split(' ');
            var targetValues = iterator.Last()[1..^1].Split(',').Select(n => int.Parse(n)).ToArray();
            var targetPattern = iterator.First()[1..^1];
            var buttons = iterator.Skip(1).SkipLast(1)
                .Select(b => b[1..^1].Split(',').Select(n => int.Parse(n)).ToArray())
                .ToArray();

            var clicks = GetMinButtonPresses(buttons, targetValues);
            totalClicks += clicks;
        }
        return totalClicks;
    }
}
