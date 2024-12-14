namespace RvB.AoC2024;

public class Day14 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        int width = 101;
        int height = 103;

        var positions = new List<(int X, int Y)>();
        var speeds = new List<(int X, int Y)>();

        foreach (var line in input.GetLinesAsSpans()) {
            var (pos, speed) = line.SplitSpan(' ');
            _ = pos[2..].SplitSpan(',').TryTake(out int px, out int py);
            _ = speed[2..].SplitSpan(',').TryTake(out int vx, out int vy);
            positions.Add((px, py));
            speeds.Add((vx, vy));
        }

        for (var step = 0; step < 100; step += 1) {
            for (var r = 0; r < positions.Count; r += 1) {
                var (x, y) = (positions[r].X + speeds[r].X, positions[r].Y + speeds[r].Y);
                x = x.Modulo(width);
                y = y.Modulo(height);
                positions[r] = (x, y);
            }
        }
        var quadrants = new int[4];
        foreach (var pos in positions) {
            if (pos.X < width / 2 && pos.Y < height / 2) {
                quadrants[0] += 1;
            } else if (pos.X < width / 2 && pos.Y > height / 2) {
                quadrants[1] += 1;
            } else if (pos.X > width / 2 && pos.Y < height / 2) {
                quadrants[2] += 1;
            } else if (pos.X > width / 2 && pos.Y > height / 2) {
                quadrants[3] += 1;
            }
        }
        var factor = 1;
        quadrants.ForEach(q => factor *= q);
        return factor;
    }

    public override object? Part2(PuzzleInput input) {
        const int ExpectedHorizontalSequenceLength = 15;
        int width = 101;
        int height = 103;

        var positions = new List<(int X, int Y)>();
        var speeds = new List<(int X, int Y)>();

        foreach (var line in input.GetLinesAsSpans()) {
            var (pos, speed) = line.SplitSpan(' ');
            _ = pos[2..].SplitSpan(',').TryTake(out int px, out int py);
            _ = speed[2..].SplitSpan(',').TryTake(out int vx, out int vy);
            positions.Add((px, py));
            speeds.Add((vx, vy));
        }

        var step = 0;
        while (true) {
            var lines = new int[height];
            for (var r = 0; r < positions.Count; r += 1) {
                var (x, y) = (positions[r].X + speeds[r].X, positions[r].Y + speeds[r].Y);
                x = x.Modulo(width);
                y = y.Modulo(height);
                lines[y] += 1;
                positions[r] = (x, y);
            }
            step += 1;
            bool found = false;
            for (var row = 0; row < height && !found; row++) {
                if (lines[row] < ExpectedHorizontalSequenceLength) {
                    continue;
                }
                for (var col = 0; col < width - ExpectedHorizontalSequenceLength && !found; col += ExpectedHorizontalSequenceLength) {
                    found = true;
                    for (var dc = 0; dc < ExpectedHorizontalSequenceLength; dc += 1) {
                        if (!positions.Contains((col + dc, row))) {
                            found = false;
                            break;
                        }
                    }
                }
            }
            if (found) {
                break;
            }
        }
        return step;
    }
}
