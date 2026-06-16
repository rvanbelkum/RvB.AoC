using System.Text;

namespace RvB.AoC2019;

public class Day11 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var code = input.AsStringRange().Split(",").ToNumberArray<long>();

        var (x, y) = (0, 0);
        var (dx, dy) = (0, -1);
        Dictionary<(int, int), long> painted = [];
        var phase = 0;
        var color = 0L;

        var comp = new IntcodeInterpreter(code);
        comp.Execute(Reader, Writer);
        return painted.Count;

        long Reader(CancellationToken cancellationToken) {
            if (!painted.TryGetValue((x, y), out var color)) {
                color = 0;
            }
            return color;
        }
        void Writer(long value, CancellationToken cancellationToken) {
            if (phase == 0) {
                color = value;
            } else {
                painted[(x, y)] = color;
                if (value == 0) {
                    (dx, dy) = (dy, -dx);
                } else {
                    (dx, dy) = (-dy, dx);
                }
                (x, y) = (x + dx, y + dy);
            }
            phase = (phase + 1) % 2;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var code = input.AsStringRange().Split(",").ToNumberArray<long>();

        (int X, int Y) position = (0, 0);
        var (dx, dy) = (0, -1);
        Dictionary<(int X, int Y), int> painted = [];
        var phase = 0;
        var color = 1;
        painted[position] = color;

        var comp = new IntcodeInterpreter(code);
        comp.Execute(Reader, Writer);

        int minX = int.MaxValue;
        int minY = int.MaxValue;
        int maxX = int.MinValue;
        int maxY = int.MinValue;
        foreach (var p in painted.Keys) {
            minX = Math.Min(minX, p.X);
            maxX = Math.Max(maxX, p.X);
            minY = Math.Min(minY, p.Y);
            maxY = Math.Max(maxY, p.Y);
        }
        StringBuilder result = new(Environment.NewLine);
        for (var y = minY; y <= maxY; y += 1) {
            for (var x = minX; x <= maxX; x += 1) {
                if (!painted.TryGetValue((x, y), out color))
                    color = 0;
                result.Append(color == 0 ? ' ' : '#');
            }
            result.AppendLine();
        }
        return result.ToString();

        long Reader(CancellationToken cancellationToken) {
            if (!painted.TryGetValue(position, out var color)) {
                color = 0;
            }
            return color;
        }
        void Writer(long value, CancellationToken cancellationToken) {
            if (phase == 0) {
                color = (int)value;
            } else {
                painted[position] = (int)color;
                if (value == 0) {
                    (dx, dy) = (dy, -dx);
                } else {
                    (dx, dy) = (-dy, dx);
                }
                position = (position.X + dx, position.Y + dy);
            }
            phase = (phase + 1) % 2;
        }
    }
}
