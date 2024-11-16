namespace RvB.AoC2021;

public class Day22 : AoCDay {
    struct Cube {
        public bool On;
        public int x1, x2;
        public int y1, y2;
        public int z1, z2;

        public long Volume
            => (x2 - x1 + 1L) * (y2 - y1 + 1L) * (z2 - z1 + 1L);
    }

    private static List<Cube> ReadCubes(PuzzleInput input) {
        List<Cube> cubes = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var (onOff, rest) = line.SplitSpan(" ");
            var (xPart, yPart, zPart) = rest.SplitSpan(",");
            var (x1, x2) = xPart.Slice(2).SplitSpan("..");
            var (y1, y2) = yPart.Slice(2).SplitSpan("..");
            var (z1, z2) = zPart.Slice(2).SplitSpan("..");
            cubes.Add(new() {
                On = onOff.Equals("on".AsSpan(), StringComparison.Ordinal),
                x1 = int.Parse(x1), x2 = int.Parse(x2),
                y1 = int.Parse(y1), y2 = int.Parse(y2),
                z1 = int.Parse(z1), z2 = int.Parse(z2)
            });
        }
        return cubes;
    }

    Cube? GetIntersection(Cube cube1, Cube cube2) {
        if (!(cube1.x1 <= cube2.x2 && cube1.x2 >= cube2.x1))
            return null;
        if (!(cube1.y1 <= cube2.y2 && cube1.y2 >= cube2.y1))
            return null;
        if (!(cube1.z1 <= cube2.z2 && cube1.z2 >= cube2.z1))
            return null;

        var x1 = Math.Max(cube1.x1, cube2.x1);
        var x2 = Math.Min(cube1.x2, cube2.x2);
        var y1 = Math.Max(cube1.y1, cube2.y1);
        var y2 = Math.Min(cube1.y2, cube2.y2);
        var z1 = Math.Max(cube1.z1, cube2.z1);
        var z2 = Math.Min(cube1.z2, cube2.z2);

        bool on;
        if (cube1.On == cube2.On) {
            on = !cube1.On;
        } else if (cube1.On && !cube2.On) {
            on = true;
        } else {
            on = false;
        }
        return new Cube() {
            On = on,
            x1 = x1, x2 = x2,
            y1 = y1, y2 = y2,
            z1 = z1, z2 = z2
        };
    }

    long Solve(IEnumerable<Cube> cubes) {
        List<Cube> resultCubes = [];
        foreach (var cube in cubes) {
            List<Cube> intersections = [];
            foreach (var resultCube in resultCubes) {
                var intersection = GetIntersection(cube, resultCube);
                if (intersection is not null) {
                    intersections.Add(intersection.Value);
                }
            }

            foreach (var intersection in intersections) {
                resultCubes.Add(intersection);
            }

            if (cube.On) {
                resultCubes.Add(cube);
            }
        }
        return resultCubes.Sum(r => r.On ? r.Volume : -r.Volume);
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var cubes = ReadCubes(input);
        result = Solve(cubes.Where(cube => Math.Abs(cube.x1) <= 50 && Math.Abs(cube.y1) <= 50 && Math.Abs(cube.z1) <= 50));

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var cubes = ReadCubes(input);
        result = Solve(cubes);

        return result;
    }
}
