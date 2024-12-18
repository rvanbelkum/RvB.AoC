using System.Diagnostics.CodeAnalysis;

namespace RvB.AoC2020;

class Day17 : AoCDay {
    struct Point3D {
        public int x, y, z;

        public override bool Equals([NotNullWhen(true)] object? obj) {
            if (obj is Point3D point3d) {
                return point3d.x == x && point3d.y == y && point3d.z == z;
            }
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(x, y, z);
    }

    public override object Part1(PuzzleInput input) {
        var lines = input.AsLineArray;
        HashSet<Point3D> activePoints = [];
        for (var y = 0; y < lines.Length; ++y) {
            int x = 0;
            foreach (var ch in lines[y]) {
                if (ch == '#') {
                    activePoints.Add(new Point3D() { x = x, y = y, z = 0 });
                }
                x += 1;
            }
        }

        for (var iteration = 0; iteration < 6; ++iteration) {
            HashSet<Point3D> newActivePoints = [];
            Point3D max = new Point3D() { x = int.MinValue, y = int.MinValue, z = int.MinValue };
            Point3D min = new Point3D() { x = int.MaxValue, y = int.MaxValue, z = int.MaxValue };
            foreach (var p in activePoints) {
                min.x = Math.Min(min.x, p.x);
                min.y = Math.Min(min.y, p.y);
                min.z = Math.Min(min.z, p.z);
                max.x = Math.Max(max.x, p.x);
                max.y = Math.Max(max.y, p.y);
                max.z = Math.Max(max.z, p.z);
            }
            for (var z = min.z - 1; z <= max.z + 1; z++) {
                for (var y = min.y - 1; y <= max.y + 1; y++) {
                    for (var x = min.x - 1; x <= max.x + 1; x++) {
                        int activeNeighbors = 0;
                        // All neighbors: dz,dy,dx in [-1..1] - (0,0,0) = 27-1 = 26
                        for (var dz = -1; dz <= 1; ++dz) {
                            for (var dy = -1; dy <= 1; ++dy) {
                                for (var dx = -1; dx <= 1; ++dx) {
                                    if (dz == 0 && dy == 0 && dx == 0)
                                        continue;
                                    Point3D neigbbor = new Point3D() { x = x + dx, y = y + dy, z = z + dz };
                                    if (activePoints.Contains(neigbbor))
                                        ++activeNeighbors;
                                }
                            }
                        }
                        Point3D thisPoint = new Point3D() { x = x, y = y, z = z };
                        if (activePoints.Contains(thisPoint)) {
                            if (activeNeighbors == 2 || activeNeighbors == 3)
                                newActivePoints.Add(thisPoint);
                        } else {
                            if (activeNeighbors == 3)
                                newActivePoints.Add(thisPoint);
                        }
                    }
                }
            }
            activePoints = newActivePoints;
        }
        return activePoints.Count;
    }

    struct Point4D {
        public int x, y, z, w;
        public string Key => $"{x},{y},{z},{w}";

        public override bool Equals([NotNullWhen(true)] object? obj) {
            if (obj is Point4D point4d) {
                return point4d.x == x && point4d.y == y && point4d.z == z && point4d.w == w;
            }
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(x, y, z, w);
    }

    public override object Part2(PuzzleInput input) {
        var lines = input.AsLineArray;
        HashSet<Point4D> activePoints = [];
        for (var y = 0; y < lines.Length; ++y) {
            int x = 0;
            foreach (var ch in lines[y].ToCharArray()) {
                if (ch == '#') {
                    var p = new Point4D() { x = x, y = y, z = 0, w = 0 };
                    activePoints.Add(p);
                }
                x += 1;
            }
        }
        for (var iteration = 0; iteration < 6; ++iteration) {
            HashSet<Point4D> newActivePoints = [];
            HashSet<Point4D> point2Consider = [];

            //Console.WriteLine($"Calculating points to consider");
            foreach (var p in activePoints) {
                for (var dw = -1; dw <= 1; ++dw) {
                    for (var dz = -1; dz <= 1; ++dz) {
                        for (var dy = -1; dy <= 1; ++dy) {
                            for (var dx = -1; dx <= 1; ++dx) {
                                var neigbbor = new Point4D() { x = p.x + dx, y = p.y + dy, z = p.z + dz, w = p.w + dw };
                                point2Consider.Add(neigbbor);
                            }
                        }
                    }
                }
            }
            //Console.WriteLine($"Points to consider = {point2Consider.Count}");
            foreach (var p in point2Consider) {
                int activeNeighbors = 0;
                for (var dw = -1; dw <= 1; ++dw) {
                    for (var dz = -1; dz <= 1; ++dz) {
                        for (var dy = -1; dy <= 1; ++dy) {
                            for (var dx = -1; dx <= 1; ++dx) {
                                if (dw == 0 && dz == 0 && dy == 0 && dx == 0)
                                    continue;
                                var neigbbor = new Point4D() { x = p.x + dx, y = p.y + dy, z = p.z + dz, w = p.w + dw };
                                if (activePoints.Contains(neigbbor))
                                    ++activeNeighbors;
                            }
                        }
                    }
                }
                if (activePoints.Contains(p)) {
                    if (activeNeighbors == 2 || activeNeighbors == 3) {
                        newActivePoints.Add(p);
                    }
                } else if (activeNeighbors == 3) {
                    newActivePoints.Add(p);
                }
            }
            activePoints = newActivePoints;
        }
        return activePoints.Count;
    }
}
