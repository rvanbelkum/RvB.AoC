namespace RvB.AoC2019;

using Position = (int X, int Y);

public class Day13 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<long>();

        var seq = 0;
        var (x, y) = (0L, 0L);
        int blockCount = 0;
        var comp = new IntcodeInterpreter<long>(code, Reader, Writer);
        comp.Execute();
        return blockCount;

        long Reader() => 0;
        void Writer(long value) {
            if (seq == 0) {
                x = value;
            } else if (seq == 1) {
                y = value;
            } else {
                if (value == 2) {
                    blockCount += 1;
                }
            }
            seq = (seq + 1) % 3;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<long>();

        var seq = 0;
        Position lastPosition = (0, 0);
        Position ball = default;
        Position paddle = default;
        int score = 0;
        int blockCount = 0;
        code[0] = 2;
        var comp = new IntcodeInterpreter<long>(code, Reader, Writer);
        comp.Execute();
        return score;

        long Reader() {
            if (paddle.X > ball.X)
                return -1;
            if (paddle.X < ball.X)
                return 1;
            return 0;
        }
        void Writer(long value) {
            if (seq == 0) {
                lastPosition.X = (int)value;
            } else if (seq == 1) {
                lastPosition.Y = (int)value;
            } else if (lastPosition == (-1, 0)) {
                score = (int)value;
            } else {
                if (value == 2) {
                    blockCount += 1;
                } else if (value == 3) {
                    // paddle
                    paddle = lastPosition;
                } else if (value == 4) {
                    // ball
                    ball = lastPosition;
                }
            }
            seq = (seq + 1) % 3;
        }
    }
}
