namespace RvB.AoC2022;

public class Day04 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        foreach (var assignments in input.GetLinesAsSpans()) {
            var (part1, part2) = assignments.SplitSpan(',');
            _ = part1.SplitSpan('-').TryTake(out var a10, out int a11);
            _ = part2.SplitSpan('-').TryTake(out int a20, out int a21);
            if ((a10 >= a20 && a11 <= a21) || (a20 >= a10 && a21 <= a11)) {
                result += 1;
            }
        }

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        foreach (var assignments in input.GetLinesAsSpans()) {
            var (part1, part2) = assignments.SplitSpan(',');
            _ = part1.SplitSpan('-').TryTake(out var a10, out int a11);
            _ = part2.SplitSpan('-').TryTake(out int a20, out int a21);
            if ((a10 <= a21 && a11 >= a20) || (a20 <= a11 && a21 >= a10)) {
                result += 1;
            }
        }

        return result;
    }
}
