namespace RvB.AoC2019;

using Location = (int X, int Y);

public class Day18 : AoCDay {
    enum Direction { U, D, L, R }

    private static long PolygonArea(List<Location> vertices) {
        // Calculate the area size using the Shoelace method: https://en.wikipedia.org/wiki/Shoelace_formula
        long area = 0;
        for (int i = 0; i < vertices.Count - 1; i++) {
            area += (vertices[i].Y + vertices[i + 1].Y) * (long)(vertices[i].X - vertices[i + 1].X);
        }
        return Math.Abs(area / 2);
    }

    public override object? Part1(PuzzleInput input) {
        Location vertex = (0, 0);
        List<Location> vertices = [];
        int edgeLength = 0;
        foreach (var item in input.GetLinesAsSpans()) {
            var (d, l) = item.SplitSpan(" ");
            var direction = Enum.Parse<Direction>(d);
            var length = int.Parse(l);
            vertex = direction switch {
                Direction.U => (vertex.X, vertex.Y - length),
                Direction.D => (vertex.X, vertex.Y + length),
                Direction.L => (vertex.X - length, vertex.Y),
                Direction.R => (vertex.X + length, vertex.Y),
                _ => throw new Exception()
            };
            edgeLength += length;
            vertices.Add(vertex);
        }
        return PolygonArea(vertices) + edgeLength / 2 + 1;
    }

    public override object? Part2(PuzzleInput input) {
        Location vertex = (0, 0);
        List<Location> vertices = [];
        int edgeLength = 0;
        foreach (var item in input.GetLinesAsSpans()) {
            var (_, code) = item.SplitSpan(" (#");

            var direction = int.Parse(code[^2..^1]);
            var length = int.Parse(code[..5], System.Globalization.NumberStyles.HexNumber);
            vertex = direction switch {
                3 => (vertex.X, vertex.Y - length),
                1 => (vertex.X, vertex.Y + length),
                2 => (vertex.X - length, vertex.Y),
                0 => (vertex.X + length, vertex.Y),
                _ => throw new Exception()
            };
            edgeLength += length;
            vertices.Add(vertex);
        }
        return PolygonArea(vertices) + edgeLength / 2 + 1;
    }
}
