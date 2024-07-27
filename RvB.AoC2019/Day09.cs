namespace RvB.AoC2019;

public class Day09 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<long>();

        long result = 0;
        var comp = new IntcodeInterpreter<long>(code);
        comp.Execute(() => 1, (v) => result = v);
        return result;
    }

    public override object? Part2(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<long>();

        long result = 0;
        var comp = new IntcodeInterpreter<long>(code);
        comp.Execute(() => 2, (v) => result = v);
        return result;
    }
}
