namespace RvB.AoC2015;

public class Day25 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var (c, _, r) = input.AsStringRange().Split(' ').Reverse();
        var col = int.Parse(c[..^1]);
        var row = int.Parse(r[..^1]);

        var rr = 1;
        var n = 1;
        while (rr < row) {
            n += rr;
            rr += 1;
        }
        var cc = 1;
        var diff = rr + 1;
        while (cc < col) {
            n += diff++;
            cc += 1;
        }
        long v = 20151125;
        while (n > 1) {
            v = (v * 252533) % 33554393;
            n -= 1;
        }
        return v;
    }

    public override object? Part2(PuzzleInput input) {
        return null;
    }
}
