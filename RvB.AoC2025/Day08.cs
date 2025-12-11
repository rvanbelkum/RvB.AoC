namespace RvB.AoC2025;

using Point = (long x, long y, long z);

public class Day08 : AoCDay {
    private const int ConnectionCount = 1000;

    public override object? Part1(PuzzleInput input) {
        var distances = new PriorityQueue<(Point, Point), long>();
        var boxes = new HashSet<Point>();
        foreach (var coord in input.GetLines()) {
            var (x, y, z) = coord.Split(',').Select(i => long.Parse(i));
            foreach (var p in boxes) {
                var d = Sqr(p.x - x) + Sqr(p.y - y) + Sqr(p.z - z);
                distances.Enqueue(((x, y, z), p), d);
            }
            boxes.Add((x, y, z));
        }
        var circuits = new List<HashSet<Point>>();
        var connections = 0;
        while (connections < ConnectionCount && distances.TryDequeue(out var points, out _)) {
            var (p1, p2) = points;
            var cs = circuits.Where(c => c.Contains(p1) || c.Contains(p2)).ToArray();
            if (cs.Length == 2) {
                var circuit = cs[0];
                circuit.UnionWith(cs[1]);
                circuits.Remove(cs[1]);
                connections += 1;
            } else if (cs.Length == 1) {
                var circuit = cs[0];
                if (!circuit.Contains(p1) || !circuit.Contains(p2)) {
                    circuit.Add(p1);
                    circuit.Add(p2);
                }
                connections += 1;
            } else {
                var circuit = new HashSet<Point>() { p1, p2 };
                circuits.Add(circuit);
                connections += 1;
            }
        }
        return circuits.OrderByDescending(c => c.Count).Take(3).Aggregate(1L, (a, b) => a * b.Count);

    }

    public override object? Part2(PuzzleInput input) {
        var distances = new PriorityQueue<(Point, Point), long>();
        var boxes = new HashSet<Point>();
        foreach (var coord in input.GetLines()) {
            var (x, y, z) = coord.Split(',').Select(i => long.Parse(i));
            foreach (var p in boxes) {
                var d = Sqr(p.x - x) + Sqr(p.y - y) + Sqr(p.z - z);
                distances.Enqueue(((x, y, z), p), d);
            }
            boxes.Add((x, y, z));
        }
        var circuits = new List<HashSet<Point>>();
        long result = 0;
        while (distances.TryDequeue(out var points, out _)) {
            var (p1, p2) = points;
            var cs = circuits.Where(c => c.Contains(p1) || c.Contains(p2)).ToArray();
            if (cs.Length == 2) {
                var circuit = cs[0];
                circuit.UnionWith(cs[1]);
                circuits.Remove(cs[1]);
            } else if (cs.Length == 1) {
                var circuit = cs[0];
                if (!circuit.Contains(p1) || !circuit.Contains(p2)) {
                    circuit.Add(p1);
                    circuit.Add(p2);
                    boxes.Remove(p1);
                    boxes.Remove(p2);
                }
            } else {
                var circuit = new HashSet<Point>() { p1, p2 };
                circuits.Add(circuit);
                boxes.Remove(p1);
                boxes.Remove(p2);
            }
            if (boxes.Count == 0) {
                result = p1.x * p2.x;
                break;
            }
        }
        return result;
    }

    private static long Sqr(long x) => x * x;
}
