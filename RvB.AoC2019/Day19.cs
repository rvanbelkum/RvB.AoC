namespace RvB.AoC2019;

using Location = (int X, int Y);

public class Day19 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var code = input.AsStringRange().Split(",").ToNumberArray<long>();

        int inBeamScope = 0;
        for (var y = 0; y < 50; y += 1) {
            for (var x = 0; x < 50; x += 1) {
                var c = 0;
                long result = 0;
                var comp = new IntcodeInterpreter(code);
                comp.Execute((ct) => { c = 1 - c; return (c == 1) ? x : y; }, (v, ct) => result = v);
                if (result == 1) {
                    inBeamScope += 1;
                }
            }
        }
        return inBeamScope;
    }

    bool InBeamScope(long[] code, Location location) {
        var c = 0;
        long result = 0;
        var comp = new IntcodeInterpreter(code);
        comp.Execute((ct) => { c = 1 - c; return (c == 1) ? location.X : location.Y; }, (v, ct) => result = v);
        return result == 1;
    }

    public override object? Part2(PuzzleInput input) {
        var code = input.AsStringRange().Split(",").ToNumberArray<long>();
        var grid = new Grid<char>(50, 50);

        var cl = Console.CursorLeft;
        var ct = Console.CursorTop;

        /*
         * Based on the beam width at y=100, estimate possible y with beam width of 100 and go from there
         */
        var y0 = 100;
        var x0 = int.MaxValue;
        var x1 = int.MinValue;
        for (var x = 0; x < y0; x += 1) {
            if (InBeamScope(code, (x, y0))) {
                x0 = Math.Min(x, x0);
                x1 = Math.Max(x, x1);
            } else if (x0 != int.MaxValue && x1 != int.MinValue) {
                break;
            }
        }
        var beamWidth = x1 - x0 + 1;
        // First (conservative) estimate
        y0 = 100 * beamWidth;
        x1 = x1 * y0 / 100;
        while (InBeamScope(code, (x1, y0))) {
            x1 += 1;
        }
        x1 -= 1;
        while (!InBeamScope(code, (x1 - 99, y0)) || !InBeamScope(code, (x1, y0 + 99)) || !InBeamScope(code, (x1 - 99, y0 + 99))) {
            y0 += 1;
            while (InBeamScope(code, (x1, y0))) {
                x1 += 1;
            }
            x1 -= 1;
        }
        x0 = x1 - 99;
        return x0 * 10_000 + y0;
    }
}
