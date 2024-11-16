namespace RvB.AoC2023;

public class Day18 : AoCDay {
    /*
     * Inspiration: https://en.wikipedia.org/wiki/Polygon#Area
     */
    public override object Part1(PuzzleInput input) {
        long result = 0;

        (int X, int Y) pos = (0, 0);
        List<(int X, int Y)> points = [];
        points.Add(pos);

        foreach (var instruction in input.GetLinesAsSpans()) {
            var (part0, part1, part2) = instruction.SplitSpan(" ");
            (int Dx, int Dy) direction = part0[0] switch {
                'U' => (0, -1),
                'D' => (0, 1),
                'R' => (1, 0),
                _ => (-1, 0)
            };
            var length = int.Parse(part1);
            var color = int.Parse(part2.Slice(2, 6), System.Globalization.NumberStyles.HexNumber);

            pos.X += length * direction.Dx;
            pos.Y += length * direction.Dy;
            points.Add(pos);
        }
        points.Add((0, 0));

        result = Math.Abs(points.Take(points.Count - 1)
           .Select((p, i) => (points[i + 1].X - p.X) * (long)(points[i + 1].Y + p.Y))
           .Sum() / 2);

        long edges = 0;
        for (var p = 1; p < points.Count; ++p) {
            edges += Math.Abs(points[p - 1].X - points[p].X) + Math.Abs(points[p - 1].Y - points[p].Y);
        }
        result += edges / 2 + 1;

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        (int X, int Y) pos = (0, 0);
        List<(int X, int Y)> points = [];
        points.Add(pos);

        foreach (var instruction in input.GetLinesAsSpans()) {
            var (part0, part1, part2) = instruction.SplitSpan(" ");
            (int Dx, int Dy) direction = part2[^2] switch {
                '3' => (0, -1),
                '1' => (0, 1),
                '0' => (1, 0),
                _ => (-1, 0)
            };
            var length = int.Parse(part2.Slice(2, 5), System.Globalization.NumberStyles.HexNumber);

            pos.X += length * direction.Dx;
            pos.Y += length * direction.Dy;

            points.Add(pos);
        }
        points.Add((0, 0));

        result = Math.Abs(points.Take(points.Count - 1)
           .Select((p, i) => (points[i + 1].X - p.X) * (long)(points[i + 1].Y + p.Y))
           .Sum() / 2);

        long edges = 0;
        for (var p = 1; p < points.Count; ++p) {
            edges += Math.Abs(points[p - 1].X - points[p].X) + Math.Abs(points[p - 1].Y - points[p].Y);
        }
        result += edges / 2 + 1;

        return result;
    }
}
