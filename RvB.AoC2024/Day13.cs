namespace RvB.AoC2024;

public class Day13 : AoCDay {
    private static (long A, long B) CalcSolution((long X, long Y) target, (int X, int Y) dA, (int X, int Y) dB) {
        var bCount = (target.Y * dA.X - dA.Y * target.X) / (dA.X * dB.Y - dA.Y * dB.X);
        var aCount = (target.X - bCount * dB.X) / dA.X;

        if (aCount * dA.X + bCount * dB.X != target.X || aCount * dA.Y + bCount * dB.Y != target.Y)
            return default;
        return (aCount, bCount);
    }

    public override object? Part1(PuzzleInput input) {
        var tokens = 0L;
        foreach (var section in input.GetSectionsAsSpans()) {
            var (buttonA, buttonB, prize) = section.SplitAnySpan(["\r\n", "\n"]);
            var (dx, dy) = buttonA.SplitSpan(' ').Skip(2);
            var dxA = int.Parse(dx[1..^1]);
            var dyA = int.Parse(dy[1..]);
            (dx, dy) = buttonB.SplitSpan(' ').Skip(2);
            var dxB = int.Parse(dx[1..^1]);
            var dyB = int.Parse(dy[1..]);
            (dx, dy) = prize.SplitSpan(' ').Skip(1);
            var xTarget = int.Parse(dx[2..^1]);
            var yTarget = int.Parse(dy[2..]);

            var solution = CalcSolution((xTarget, yTarget), (dxA, dyA), (dxB, dyB));
            if (solution != default) {
                tokens += 3 * solution.A + solution.B;
            }
        }
        return tokens;
    }

    public override object? Part2(PuzzleInput input) {
        const long offset = 10_000_000_000_000;
        var tokens = 0L;
        foreach (var section in input.GetSectionsAsSpans()) {
            var (buttonA, buttonB, prize) = section.SplitAnySpan(["\r\n", "\n"]);
            var (dx, dy) = buttonA.SplitSpan(' ').Skip(2);
            var dxA = int.Parse(dx[1..^1]);
            var dyA = int.Parse(dy[1..]);
            (dx, dy) = buttonB.SplitSpan(' ').Skip(2);
            var dxB = int.Parse(dx[1..^1]);
            var dyB = int.Parse(dy[1..]);
            (dx, dy) = prize.SplitSpan(' ').Skip(1);
            var xTarget = int.Parse(dx[2..^1]) + offset;
            var yTarget = int.Parse(dy[2..]) + offset;

            var solution = CalcSolution((xTarget, yTarget), (dxA, dyA), (dxB, dyB));
            if (solution != default) {
                tokens += 3 * solution.A + solution.B;
            }
        }
        return tokens;
    }
}
