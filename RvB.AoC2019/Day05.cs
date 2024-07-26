namespace RvB.AoC2019;

public class Day05 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        int result = 0;
        var code = input.AsSpan().Split(",").ToNumberArray<int>();
        IntcodeInterpreter comp = new(code, Reader, Writer);
        comp.Execute();
        return result;

        int Reader() => 1;
        void Writer(int value) => result = value;
    }

    public override object? Part2(PuzzleInput input) {
        int result = 0;
        var code = input.AsSpan().Split(",").ToNumberArray<int>();
        IntcodeInterpreter comp = new(code, Reader, Writer);
        comp.Execute();

        return result;

        int Reader() => 5;
        void Writer(int value) => result = value;
    }
}
