namespace RvB.AoC2019;

public class Day05 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        int result = 0;
        var code = input.AsSpan().Split(",").ToNumberArray<int>();
        IntcodeInterpreter comp = new(code);
        comp.Input.TryWrite(1);
        var task = comp.ExecuteAsync();

        while (comp.Output.TryRead(out var item)) {
            result = item;
        }

        task.Wait();
        return result;
    }

    public override object? Part2(PuzzleInput input) {
        int result = 0;
        var code = input.AsSpan().Split(",").ToNumberArray<int>();
        IntcodeInterpreter comp = new(code);
        comp.Input.TryWrite(5);
        var task = comp.ExecuteAsync();

        while (comp.Output.TryRead(out var item)) {
            result = item;
        }

        task.Wait();

        return result;
    }
}
