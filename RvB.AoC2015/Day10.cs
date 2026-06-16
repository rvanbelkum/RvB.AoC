using System.Text;

namespace RvB.AoC2015;

public class Day10 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var seq = input.AsStringRange();
        for (int s = 0; s < 40; s += 1) {
            var buf = new StringBuilder();
            var c = seq[0];
            var n = 1;
            for (int i = 1; i < seq.Length; i += 1) {
                if (seq[i] == c) {
                    n += 1;
                } else {
                    buf.Append(n);
                    buf.Append(c);
                    c = seq[i];
                    n = 1;
                }
            }
            buf.Append(n);
            buf.Append(c);
            seq = new(buf.ToString());
        }
        return seq.Length;
    }

    public override object? Part2(PuzzleInput input) {
        var seq = input.AsStringRange();
        var buf = new StringBuilder();
        for (int s = 0; s < 50; s += 1) {
            var c = seq[0];
            var n = 1;
            for (int i = 1; i < seq.Length; i += 1) {
                if (seq[i] == c) {
                    n += 1;
                } else {
                    buf.Append(n);
                    buf.Append(c);
                    c = seq[i];
                    n = 1;
                }
            }
            buf.Append(n);
            buf.Append(c);
            seq = new(buf.ToString());
            buf.Clear();
        }
        return seq.Length;
    }
}
