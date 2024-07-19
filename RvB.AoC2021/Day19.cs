using RvB.Collections;

namespace RvB.AoC2021;

public class Day19 : AoCDay {
    const int MIN_MATCHES = 12;
    const int PAIR_MATCHES = MIN_MATCHES * (MIN_MATCHES - 1) / 2;

    static List<Matrix<int>> s_rotations = [
        new((1, 0, 0), (0, 1, 0), (0, 0, 1)),
        new((1, 0, 0), (0, 0, 1), (0, -1, 0)),
        new((1, 0, 0), (0, -1, 0), (0, 0, -1)),
        new((1, 0, 0), (0, 0, -1), (0, 1, 0)),
        new((0, 1, 0), (-1, 0, 0), (0, 0, 1)),
        new((0, 1, 0), (0, 0, 1), (1, 0, 0)),
        new((0, 1, 0), (1, 0, 0), (0, 0, -1)),
        new((0, 1, 0), (0, 0, -1), (-1, 0, 0)),
        new((-1, 0, 0), (0, -1, 0), (0, 0, 1)),
        new((-1, 0, 0), (0, 0, -1), (0, -1, 0)),
        new((-1, 0, 0), (0, 1, 0), (0, 0, -1)),
        new((-1, 0, 0), (0, 0, 1), (0, 1, 0)),
        new((0, -1, 0), (1, 0, 0), (0, 0, 1)),
        new((0, -1, 0), (0, 0, -1), (1, 0, 0)),
        new((0, -1, 0), (-1, 0, 0), (0, 0, -1)),
        new((0, -1, 0), (0, 0, 1), (-1, 0, 0)),
        new((0, 0, 1), (0, 1, 0), (-1, 0, 0)),
        new((0, 0, 1), (1, 0, 0), (0, 1, 0)),
        new((0, 0, 1), (0, -1, 0), (1, 0, 0)),
        new((0, 0, 1), (-1, 0, 0), (0, -1, 0)),
        new((0, 0, -1), (0, -1, 0), (-1, 0, 0)),
        new((0, 0, -1), (-1, 0, 0), (0, 1, 0)),
        new((0, 0, -1), (0, 1, 0), (1, 0, 0)),
        new((0, 0, -1), (1, 0, 0), (0, -1, 0))
    ];

    /*
    readonly struct Point3D {
        public readonly int X { get => Coords[0]; }
        public readonly int Y { get => Coords[1]; }
        public readonly int Z { get => Coords[2]; }

        public readonly int[] Coords { get; }

        public Point3D(int x, int y, int z) {
            Coords = [x, y, z];
        }

        static List<List<(int X, int Y, int Z)>> s_rotations = [
            [ (1, 0, 0), (0, 1, 0), (0, 0, 1) ],
            [ (1, 0, 0), (0, 0, -1), (0, 1, 0) ],
            [ (1, 0, 0), (0, -1, 0), (0, 0, -1) ],
            [ (1, 0, 0), (0, 0, 1), (0, -1, 0) ],
            [ (0, -1, 0), (1, 0, 0), (0, 0, 1) ],
            [ (0, 0, 1), (1, 0, 0), (0, 1, 0) ],
            [ (0, 1, 0), (1, 0, 0), (0, 0, -1) ],
            [ (0, 0, -1), (1, 0, 0), (0, -1, 0) ],
            [ (-1, 0, 0), (0, -1, 0), (0, 0, 1) ],
            [ (-1, 0, 0), (0, 0, -1), (0, -1, 0) ],
            [ (-1, 0, 0), (0, 1, 0), (0, 0, -1) ],
            [ (-1, 0, 0), (0, 0, 1), (0, 1, 0) ],
            [ (0, 1, 0), (-1, 0, 0), (0, 0, 1) ],
            [ (0, 0, 1), (-1, 0, 0), (0, -1, 0) ],
            [ (0, -1, 0), (-1, 0, 0), (0, 0, -1) ],
            [ (0, 0, -1), (-1, 0, 0), (0, 1, 0) ],
            [ (0, 0, -1), (0, 1, 0), (1, 0, 0) ],
            [ (0, 1, 0), (0, 0, 1), (1, 0, 0) ],
            [ (0, 0, 1), (0, -1, 0), (1, 0, 0) ],
            [ (0, -1, 0), (0, 0, -1), (1, 0, 0) ],
            [ (0, 0, -1), (0, -1, 0), (-1, 0, 0) ],
            [ (0, -1, 0), (0, 0, 1), (-1, 0, 0) ],
            [ (0, 0, 1), (0, 1, 0), (-1, 0, 0) ],
            [ (0, 1, 0), (0, 0, -1), (-1, 0, 0) ]
        ];

        public Point3D Rotate(int n) {
            var r = s_rotations[n];
            var x = r[0].X * X + r[0].Y * Y + r[0].Z * Z;
            var y = r[1].X * X + r[1].Y * Y + r[1].Z * Z;
            var z = r[2].X * X + r[2].Y * Y + r[2].Z * Z;
            return new(x, y, z);
        }

        public static bool operator ==(Point3D p, Point3D t)
            => p.X == t.X && p.Y == t.Y && p.Z == t.Z;

        public static bool operator !=(Point3D p, Point3D t)
            => !(p == t);

        public static bool operator ==(Point3D p, (int X, int Y, int Z) t)
            => p.X == t.X && p.Y == t.Y && p.Z == t.Z;

        public static bool operator !=(Point3D p, (int X, int Y, int Z) t)
            => !(p == t);

        public static Point3D operator +(Point3D left, Point3D right) {
            return new(left.X + right.X, left.Y + right.Y, left.Z + right.Z);
        }

        public static Point3D operator -(Point3D left, Point3D right) {
            return new(left.X - right.X, left.Y - right.Y, left.Z - right.Z);
        }

        public override string ToString() => $"({X},{Y},{Z})";

        public override bool Equals([NotNullWhen(true)] object obj) {
            if (obj is Point3D point3d) {
                return X == point3d.X && Y == point3d.Y && Z == point3d.Z;
            }
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(X, Y, Z);
    }
    */

    class Scanner {
        public Point3D<int>? Position { get; set; }

        public Matrix<int> Rotation { get; set; }

        public List<Point3D<int>> Beacons { get; } = [];

        public Dictionary<int, (Point3D<int>, Point3D<int>)> Distances { get; } = [];

        public Scanner(List<Point3D<int>> beacons) {
            Beacons = beacons;
            CalcDistances();
        }

        private void CalcDistances() {
            for (var b1 = 0; b1 < Beacons.Count; ++b1) {
                var beacon1 = Beacons[b1];
                for (var b2 = b1 + 1; b2 < Beacons.Count; ++b2) {
                    var beacon2 = Beacons[b2];
                    if (beacon1 == beacon2)
                        continue;
                    var d = (beacon1.X - beacon2.X) * (beacon1.X - beacon2.X) +
                        (beacon1.Y - beacon2.Y) * (beacon1.Y - beacon2.Y) +
                        (beacon1.Z - beacon2.Z) * (beacon1.Z - beacon2.Z);
                    if (Distances.ContainsKey(d)) {
                        ;
                    }
                    Distances[d] = (beacon1, beacon2);
                }
            }
        }
    }

    private Point3D<int>? ScannerLocation(Point3D<int> s1beacon1, Point3D<int> s1beacon2, Point3D<int> s2beacon1, Point3D<int> s2beacon2) {
        var loc1 = s1beacon1 - s2beacon1;
        var loc2 = s1beacon2 - s2beacon2;
        if (loc1 == loc2)
            return loc1;

        loc1 = s1beacon1 - s2beacon2;
        loc2 = s1beacon2 - s2beacon1;
        if (loc1 == loc2)
            return loc1;
        return null;
    }

    private List<Scanner> ReadAndInitScanners(PuzzleInput input) {
        List<Scanner> scanners = [];

        foreach (var scannerSection in input.GetSectionsAsSpans()) {
            List<Point3D<int>> beacons = [];
            foreach (var position in scannerSection.SplitAny(["\r\n", "\n"]).Skip(1)) {
                var coord = position.Split(",").ToNumberArray<int>();
                beacons.Add(new(coord[0], coord[1], coord[2]));
            }
            var scanner = new Scanner(beacons);
            scanners.Add(scanner);
        }
        var pairMatches = new Dictionary<(Scanner Scanner1, Scanner Scanner2), List<int>>();
        for (int s0 = 0; s0 < scanners.Count; s0++) {
            for (int s1 = s0 + 1; s1 < scanners.Count; s1++) {
                var intersections = scanners[s0].Distances.Keys.Intersect(scanners[s1].Distances.Keys).ToList();
                if (intersections.Count >= PAIR_MATCHES) {
                    pairMatches.Add((scanners[s0], scanners[s1]), intersections);
                }
            }
        }

        scanners[0].Position = new(0, 0, 0);
        scanners[0].Rotation = s_rotations[0];

        while (pairMatches.Count > 0) {
            var ((s1, s2), intersections) = pairMatches.First(pm => pm.Key.Scanner1.Position != null || pm.Key.Scanner2.Position != null);
            pairMatches.Remove((s1, s2));
            if (s1.Position != null && s2.Position != null) {
                continue;
            }
            if (s1.Position == null) {
                (s1, s2) = (s2, s1);
            }
            var (s1beacon1, s1beacon2) = s1.Distances[intersections[0]];
            var (s2beacon1, s2beacon2) = s2.Distances[intersections[0]];

            var s1Rotated1 = s1beacon1.Transform(s1.Rotation);
            var s1Rotated2 = s1beacon2.Transform(s1.Rotation);

            foreach (var rotation in s_rotations) {
                var s2Rotated1 = s2beacon1.Transform(rotation);
                var s2Rotated2 = s2beacon2.Transform(rotation);

                var location = ScannerLocation(s1Rotated1, s1Rotated2, s2Rotated1, s2Rotated2);
                if (location is not null) {
                    var s2location = location.Value + s1.Position.Value;

                    s2.Position = s2location;
                    s2.Rotation = rotation;
                    break;
                }
            }
        }
        return scanners;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var scanners = ReadAndInitScanners(input);
        var union = scanners[0].Beacons;
        for (int i = 1; i < scanners.Count; i++) {
            union = union.Union(scanners[i].Beacons.Select(s => s.Transform(scanners[i].Rotation) + scanners[i].Position.Value)).ToList();

        }
        result = union.Count;

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var scanners = ReadAndInitScanners(input);

        int maxDiff = 0;
        foreach (var (s1, s2) in SetsV2.SubsetsOrderInsensitive(scanners, 2)) {
            var diff =
                Math.Abs(s1.Position!.Value.X - s2.Position!.Value.X) +
                Math.Abs(s1.Position.Value.Y - s2.Position.Value.Y) +
                Math.Abs(s1.Position.Value.Z - s2.Position.Value.Z);
            maxDiff = Math.Max(maxDiff, diff);
        }
        result = maxDiff;
        return result;
    }
}
