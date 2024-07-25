namespace RvB.AoC2019;

public class Day09 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<long>();

        var comp = new IntcodeInterpreter<long>(code);
        comp.Input.TryWrite(1);
        comp.Execute();
        comp.Output.TryRead(out var result);
        return result;
    }

    public override object? Part2(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<long>();

        var comp = new IntcodeInterpreter<long>(code);
        comp.Input.TryWrite(2);
        comp.Execute();
        comp.Output.TryRead(out var result);
        return result;
    }
}
