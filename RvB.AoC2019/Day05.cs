namespace RvB.AoC2019;

public class Day05 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        long result = 0;
        var code = input.AsStringRange().Split(",").ToNumberArray<long>();
        IntcodeInterpreter comp = new(code);
        comp.AddInput(1);
        var intcodeResult = comp.Execute();
        while (intcodeResult != IntcodeResult.Finished) {
            intcodeResult = comp.Execute();
            result = comp.GetOutput();
        }
        return result;
    }

    public override object? Part2(PuzzleInput input) {
        long result = 0;
        var code = input.AsStringRange().Split(",").ToNumberArray<long>();
        IntcodeInterpreter comp = new(code);
        comp.AddInput(5);
        var intcodeResult = comp.Execute();
        while (intcodeResult != IntcodeResult.Finished) {
            intcodeResult = comp.Execute();
            result = comp.GetOutput();
        }
        return result;
    }
}
