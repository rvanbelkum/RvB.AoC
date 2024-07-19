using RvB.AoC.Shared;
using System.Numerics;

namespace RvB.AoC2022;

static class Point3DExtensions {
    public static string Id<T>(this Point3D<T> point) where T : struct, INumber<T> {
        return $"{point.Z},{point.Y},{point.X}";
    }
    public static Point3D<T> Maximize<T>(this Point3D<T> p, Point3D<T> q) where T : struct, INumber<T> {
        return new(T.Max(p.X, q.X), T.Max(p.Y, q.Y), T.Max(p.Z, q.Z));
    }
    public static Point3D<T> Minimize<T>(this Point3D<T> p, Point3D<T> q) where T : struct, INumber<T> {
        return new(T.Min(p.X, q.X), T.Min(p.Y, q.Y), T.Min(p.Z, q.Z));
    }
}

public class Day18 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var points = input.AsLineArray
            .Select(l => l.Split(',').ToArray())
            .Select(p => new Point3D<int>(int.Parse(p[0]), int.Parse(p[1]), int.Parse(p[2])))
            .ToArray();

        int neighbors = 0;
        foreach (var p1 in points) {
            foreach (var p2 in points) {
                if (p1 != p2) {
                    if (p1.ManhattanDistance(p2) == 1)
                        neighbors += 1;
                }
            }
        }
        result = 6 * points.Length - neighbors;

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var points = input.AsLineArray
            .Select(l => l.Split(',').ToArray())
            .Select(p => new Point3D<int>(int.Parse(p[0]), int.Parse(p[1]), int.Parse(p[2])))
            .ToArray();

        HashSet<string> ids = [];
        Point3D<int> min = new(int.MaxValue), max = new(int.MinValue);

        foreach (var p1 in points) {
            min = min.Minimize(p1);
            max = max.Maximize(p1);
            ids.Add(p1.Id());
        }

        HashSet<string> outsides = [];
        Stack<Point3D<int>> toDo = new();
        Point3D<int>[] dirs = [ new(0, 0, 1), new(0, 0, -1), new(0, 1, 0), new(0, -1, 0), new(1, 0, 0), new(-1, 0, 0) ];

        min -= 1;
        max += 1;

        toDo.Push(min);
        while (toDo.TryPop(out var p0)) {
            outsides.Add(p0.Id());
            foreach (var dir in dirs) {
                var p1 = p0 + dir;
                if (outsides.Contains(p1.Id()) || ids.Contains(p1.Id()))
                    continue;
                if (p1 < min || p1 > max) 
                    continue;
                toDo.Push(p1);
            }
        }
        int covered = 0;
        foreach (var p0 in points) {
            foreach (var dir in dirs) {
                var p1 = p0 + dir;
                if (outsides.Contains(p1.Id()))
                    covered += 1;
            }
        }
        result = covered;

        return result;
    }
}
