namespace RvB.AoC2023;

public class Day09 : AoCDay {
    static int Extrapolate(int[] vals) {
        var l = vals.Length;
        bool stop = false;
        while (!stop) {
            stop = true;
            for (int i = 0; i < l - 1; i++) {
                vals[i] = vals[i + 1] - vals[i];
                stop &= vals[i] == 0;
            }
            l -= 1;
        }
        int r = 0;
        while (l < vals.Length) {
            r += vals[l];
            l += 1;
        }
        return r;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        foreach (var line in input.GetLinesAsSpans()) {
            var vals = line.SplitSpan(" ").ToNumberArray<int>();
            result += Extrapolate(vals);
        }

        return result;
    }

    static int ExtrapolateLeft(int[] vals) {
        Array.Reverse(vals);
        var l = vals.Length;
        bool stop = false;
        while (!stop) {
            stop = true;
            for (int i = 0; i < l - 1; i++) {
                vals[i] = vals[i] - vals[i + 1];
                stop &= vals[i] == 0;
            }
            l -= 1;
        }
        int r = 0;
        while (l < vals.Length) {
            r = vals[l] - r;
            l += 1;
        }
        return r;
    }


    public override object Part2(PuzzleInput input) {
        long result = 0;

        foreach (var line in input.GetLinesAsSpans()) {
            var vals = line.SplitSpan(" ").ToNumberArray<int>();
            result += ExtrapolateLeft(vals);
        }

        return result;
    }
}
