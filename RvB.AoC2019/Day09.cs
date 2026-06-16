namespace RvB.AoC2019;

public class Day09 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var code = input.AsStringRange().Split(",").ToNumberArray<long>();

        long result = 0;
        var comp = new IntcodeInterpreter(code);
        comp.Execute((cancellationToken) => 1, (v, cancellationToken) => result = v);
        return result;
    }

    public override object? Part2(PuzzleInput input) {
        var code = input.AsStringRange().Split(",").ToNumberArray<long>();

        long result = 0;
        var comp = new IntcodeInterpreter(code);
        comp.Execute((cancellationToken) => 2, (v, cancellationToken) => result = v);
        return result;
    }
}
