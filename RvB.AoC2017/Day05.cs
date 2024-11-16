namespace RvB.AoC2017;

public class Day05 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var jumps = input.Text.AsSpan().SplitAnySpan(["\n", "\r\n"]).ToNumberArray<int>();
        var index = 0;
        var step = 0;
        while ((uint)index < (uint)jumps.Length) {
            var jump = jumps[index];
            jumps[index] += 1;
            index += jump;
            step += 1;
        }
        return step;
    }

    public override object? Part2(PuzzleInput input) {
        var jumps = input.Text.AsSpan().SplitAnySpan(["\n", "\r\n"]).ToNumberArray<int>();
        var index = 0;
        var step = 0;
        while ((uint)index < (uint)jumps.Length) {
            var jump = jumps[index];
            jumps[index] += (jump >= 3) ? -1 : 1;
            index += jump;
            step += 1;
        }
        return step;
    }
}
