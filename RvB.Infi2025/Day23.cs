namespace RvB.Infi2025;

internal class Day23 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var sum = 0d;
        foreach (var line in input.GetLines()) {
            var maxDist = 0d;
            foreach (var c in line[1..^1].Split("), (")) {
                var (x, y) = c.Split(", ").ToNumberArray<int>();
                var dist = Math.Sqrt(x * x + y * y);
                maxDist = Math.Max(maxDist, dist);
            }
            sum += maxDist;
        }
        return (int)sum;
    }

    public override object? Part2(PuzzleInput input) {
        var sum = 0d;
        foreach (var line in input.GetLines()) {
            var points = new List<Point>();
            foreach (var c in line[1..^1].Split("), (")) {
                var (x, y) = c.Split(", ").ToNumberArray<int>();
                points.Add(new(x, y));
            }
            var circle = WelzlSolver.FindMinimumEnclosingCircle(points);
            sum += circle.Radius;
        }
        return (int)sum;
    }
}


public static class WelzlSolver {
    public static Circle FindMinimumEnclosingCircle(IEnumerable<Point> inputPoints) {
        ReadOnlySpan<Point> points = [.. inputPoints.Shuffle()];
        return WelzlRecursive(points, []);

        static Circle WelzlRecursive(ReadOnlySpan<Point> points, List<Point> boundaryPoints) {
            // Base case: No points left to check or boundary set is maxed out at 3
            if (points.Length == 0 || boundaryPoints.Count == 3) {
                return GeometryHelpers.MinimumCircleFromBaseCases(boundaryPoints);
            }

            Point p = points[^1];
            Circle mec = WelzlRecursive(points[..^1], boundaryPoints);
            if (!mec.Contains(p)) {
                boundaryPoints.Add(p);
                mec = WelzlRecursive(points[..^1], boundaryPoints);
                boundaryPoints.RemoveAt(boundaryPoints.Count - 1);
            }
            return mec;
        }
    }
}

public readonly struct Point {
    public double X { get; }
    
    public double Y { get; }

    public Point(double x, double y) {
        X = x;
        Y = y;
    }

    public double DistanceTo(Point other) {
        return Math.Sqrt((X - other.X) * (X - other.X) + (Y - other.Y) * (Y - other.Y));
    }
}

public readonly struct Circle {
    public Point Center { get; }

    public double Radius { get; }

    public Circle(Point center, double radius) {
        Center = center;
        Radius = radius;
    }

    public bool Contains(Point p) {
        // Use a tiny epsilon offset to safeguard against floating-point precision issues
        return p.DistanceTo(Center) <= Radius + 1e-9;
    }
}

public static class GeometryHelpers {
    public static Circle CircleFrom2Points(Point p1, Point p2) {
        Point center = new Point((p1.X + p2.X) / 2.0, (p1.Y + p2.Y) / 2.0);
        double radius = p1.DistanceTo(p2) / 2.0;
        return new Circle(center, radius);
    }

    public static Circle CircleFrom3Points(Point a, Point b, Point c) {
        double d = 2 * (a.X * (b.Y - c.Y) + b.X * (c.Y - a.Y) + c.X * (a.Y - b.Y));

        // If d is exceptionally close to zero, the points are collinear; fallback to 2-point matching
        if (Math.Abs(d) < 1e-9) {
            Circle circle = CircleFrom2Points(a, b);
            if (circle.Contains(c))
                return circle;
            circle = CircleFrom2Points(a, c);
            if (circle.Contains(b))
                return circle;
            circle = CircleFrom2Points(b, c);
            if (circle.Contains(a))
                return circle;
            throw new ArithmeticException();
        }
        double cx = ((a.X * a.X + a.Y * a.Y) * (b.Y - c.Y) +
                     (b.X * b.X + b.Y * b.Y) * (c.Y - a.Y) +
                     (c.X * c.X + c.Y * c.Y) * (a.Y - b.Y)) / d;

        double cy = ((a.X * a.X + a.Y * a.Y) * (c.X - b.X) +
                     (b.X * b.X + b.Y * b.Y) * (a.X - c.X) +
                     (c.X * c.X + c.Y * c.Y) * (b.X - a.X)) / d;

        Point center = new Point(cx, cy);
        return new Circle(center, center.DistanceTo(a));
    }

    public static Circle MinimumCircleFromBaseCases(List<Point> boundaryPoints) {
        return boundaryPoints.Count switch {
            0 => new Circle(new Point(0, 0), 0),
            1 => new Circle(boundaryPoints[0], 0),
            2 => CircleFrom2Points(boundaryPoints[0], boundaryPoints[1]),
            3 => CircleFrom3Points(boundaryPoints[0], boundaryPoints[1], boundaryPoints[2]),
            _ => throw new NotImplementedException()
        };
    }
}
