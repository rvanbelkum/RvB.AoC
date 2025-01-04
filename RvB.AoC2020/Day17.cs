using System.Diagnostics.CodeAnalysis;

namespace RvB.AoC2020;

using Point3D = (int x, int y, int z);
using Point4D = (int x, int y, int z, int w);

class Day17 : AoCDay {
    public override object Part1(PuzzleInput input) {
        HashSet<Point3D> activePoints = [];
        var y = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            var x = 0;
            foreach (var ch in line) {
                if (ch == '#') {
                    activePoints.Add((x, y, 0));
                }
                x += 1;
            }
            y += 1;
        }
        var directions = Cartesian.Product([-1, 0, 1], [-1, 0, 1], [-1, 0, 1]).Where(p => p.item1 != 0 || p.item2 != 0 || p.item3 != 0).ToArray();
        for (var iteration = 0; iteration < 6; ++iteration) {
            HashSet<Point3D> newActivePoints = [];
            Point3D max = (int.MinValue, int.MinValue, int.MinValue);
            Point3D min = (int.MaxValue, int.MaxValue, int.MaxValue);
            foreach (var p in activePoints) {
                min.x = Math.Min(min.x, p.x);
                min.y = Math.Min(min.y, p.y);
                min.z = Math.Min(min.z, p.z);
                max.x = Math.Max(max.x, p.x);
                max.y = Math.Max(max.y, p.y);
                max.z = Math.Max(max.z, p.z);
            }

            foreach (Point3D p in Cartesian.Product(Enumerable.Range(min.x - 1, max.x - min.x + 3), Enumerable.Range(min.y - 1, max.y - min.y + 3), Enumerable.Range(min.z - 1, max.z - min.z + 3))) {
                int activeNeighbors = 0;
                foreach (var (dx, dy, dz) in directions) {
                    Point3D neighbor = (p.x + dx, p.y + dy, p.z + dz);
                    if (activePoints.Contains(neighbor))
                        ++activeNeighbors;
                }
                if (activePoints.Contains(p)) {
                    if (activeNeighbors == 2 || activeNeighbors == 3)
                        newActivePoints.Add(p);
                } else {
                    if (activeNeighbors == 3)
                        newActivePoints.Add(p);
                }
            }
            activePoints = newActivePoints;
        }
        return activePoints.Count;
    }

    public override object Part2(PuzzleInput input) {
        HashSet<Point4D> activePoints = [];
        var y = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            var x = 0;
            foreach (var ch in line) {
                if (ch == '#') {
                    activePoints.Add((x, y, 0, 0));
                }
                x += 1;
            }
            y += 1;
        }
        var directions = Cartesian.Product([-1, 0, 1], [-1, 0, 1], [-1, 0, 1], [-1, 0, 1]).ToArray();
        HashSet<Point4D> newActivePoints = [];
        HashSet<Point4D> point2Consider = [];
        for (var iteration = 0; iteration < 6; ++iteration) {
            point2Consider.Clear();
            foreach (var p in activePoints) {
                foreach (var (dx, dy, dz, dw) in directions) {
                    point2Consider.Add((p.x + dx, p.y + dy, p.z + dz, p.w + dw));
                }
            }
            newActivePoints.Clear();
            foreach (var p in point2Consider) {
                int activeNeighbors = 0;
                foreach (var (dx, dy, dz, dw) in directions) {
                    if (dw == 0 && dz == 0 && dy == 0 && dx == 0)
                        continue;
                    if (activePoints.Contains((p.x + dx, p.y + dy, p.z + dz, p.w + dw)))
                        ++activeNeighbors;
                }
                if (activePoints.Contains(p)) {
                    if (activeNeighbors == 2 || activeNeighbors == 3) {
                        newActivePoints.Add(p);
                    }
                } else if (activeNeighbors == 3) {
                    newActivePoints.Add(p);
                }
            }
            (activePoints, newActivePoints) = (newActivePoints, activePoints);
        }
        return activePoints.Count;
    }
}
