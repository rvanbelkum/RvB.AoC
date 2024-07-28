namespace RvB.AoC2019;

public class Day05 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        int result = 0;
        var code = input.AsSpan().Split(",").ToNumberArray<int>();
        IntcodeInterpreter comp = new(code);
        comp.Execute(Reader, Writer);
        return result;

        int Reader(CancellationToken cancellationToken) => 1;
        void Writer(int value, CancellationToken cancellationToken) => result = value;
    }

    public override object? Part2(PuzzleInput input) {
        int result = 0;
        var code = input.AsSpan().Split(",").ToNumberArray<int>();
        IntcodeInterpreter comp = new(code);
        comp.Execute(Reader, Writer);

        return result;

        int Reader(CancellationToken cancellationToken) => 5;
        void Writer(int value, CancellationToken cancellationToken) => result = value;
    }
}
