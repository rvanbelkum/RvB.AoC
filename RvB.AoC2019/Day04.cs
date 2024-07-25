namespace RvB.AoC2019;

public class Day04 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var range = input.Text.Split("-").Select(int.Parse).ToArray();
        var (lo, hi) = (range[0], range[1]);

        var count = 0;
        for (var n = lo; n <= hi; ++n) {
            if (Validate(n)) {
                count++;
            }
        }

        static bool Validate(int n) {
            var r0 = 10;
            bool requiredRepeat = false;
            while (n > 0) {
                var (q, r) = Math.DivRem(n, 10);
                if (r > r0)
                    return false;
                if (r == r0)
                    requiredRepeat = true;
                r0 = r;
                n = q;
            }
            return requiredRepeat;
        }

        return count;
    }

    public override object? Part2(PuzzleInput input) {
        var range = input.Text.Split("-").Select(int.Parse).ToArray();
        var (lo, hi) = (range[0], range[1]);

        var count = 0;
        for (var n = lo; n <= hi; ++n) {
            if (Validate(n)) {
                count++;
            }
        }

        static bool Validate(int n) {
            var r0 = 10;
            int repeatCount = 0;
            bool requiredRepeat = false;
            while (n > 0) {
                var (q, r) = Math.DivRem(n, 10);
                if (r > r0)
                    return false;
                if (r == r0)
                    repeatCount += 1;
                else {
                    if (repeatCount == 1) {
                        requiredRepeat = true;
                    }
                    repeatCount = 0;
                }
                r0 = r;
                n = q;
            }
            return requiredRepeat || repeatCount == 1;
        }

        return count;
    }
}
