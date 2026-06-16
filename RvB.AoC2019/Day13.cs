#define ANIMATION1

namespace RvB.AoC2019;

using Position = (int X, int Y);

public class Day13 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var code = input.AsStringRange().Split(",").ToNumberArray<long>();

        var seq = 0;
        var (x, y) = (0L, 0L);
        int blockCount = 0;
        var comp = new IntcodeInterpreter(code);
        comp.Execute(Reader, Writer);
        return blockCount;

        long Reader(CancellationToken cancellationToken) => 0;
        void Writer(long value, CancellationToken cancellationToken) {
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
        var code = input.AsStringRange().Split(",").ToNumberArray<long>();

        var seq = 0;
        var (cursorLeft, cursorTop) = (Console.CursorLeft, Console.CursorTop);
        var nextCursorTop = cursorTop;
        Position lastPosition = (0, 0);
        Position ball = default;
        Position paddle = default;
        int score = 0;
        code[0] = 2;
        var comp = new IntcodeInterpreter(code);
        comp.Execute(Reader, Writer);

        (Console.CursorLeft, Console.CursorTop) = (0, nextCursorTop);
        return score;

        long Reader(CancellationToken cancellationToken) {
            if (paddle.X > ball.X)
                return -1;
            if (paddle.X < ball.X)
                return 1;
            return 0;
        }
        void Writer(long value, CancellationToken cancellationToken) {
            if (seq == 0) {
                lastPosition.X = (int)value;
            } else if (seq == 1) {
                lastPosition.Y = (int)value;
#if ANIMATION
                nextCursorTop = Math.Max(nextCursorTop, lastPosition.Y + cursorTop + 1);
#endif
            } else if (lastPosition == (-1, 0)) {
                score = (int)value;
            } else {
                switch (value) {
                    case 0:
                        Display(lastPosition, ' ');
                        break;
                    case 1:
                        Display(lastPosition, '#');
                        break;
                    case 2:
                        Display(lastPosition, '$');
                        break;
                    case 3:
                        paddle = lastPosition;
                        Display(lastPosition, '-');
                        break;
                    case 4:
                        ball = lastPosition;
                        Display(lastPosition, 'O');
                        break;
                }
            }
            seq = (seq + 1) % 3;
        }
        void Display(Position p, char c) {
#if ANIMATION
            (Console.CursorLeft, Console.CursorTop) = (p.X + cursorLeft, p.Y + cursorTop);
            Console.Write(c);
            Console.CursorVisible = false;
            var sw = Stopwatch.StartNew();
            while (sw.Elapsed.TotalMilliseconds < 0.5) {
                ;
            }
            sw.Stop();
            //Task.Delay(1).Wait();
#endif
        }
    }
}
