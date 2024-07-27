using RvB.Collections;

namespace RvB.AoC2019;

using Position = Point3D<int>;
using Velocity = Point3D<int>;

public class Day12 : AoCDay {
    private void SimulateStep(List<(Position P, Velocity V)> moons) {
        foreach (var pair in SetsV2.SubsetsOrderInsensitive(Enumerable.Range(0, moons.Count), 2)) {
            var (p1, v1) = moons[pair[0]];
            var (p2, v2) = moons[pair[1]];
            var delta = new Position(
                Math.Sign(p1.X - p2.X),
                Math.Sign(p1.Y - p2.Y),
                Math.Sign(p1.Z - p2.Z));
            moons[pair[0]] = (p1, v1 - delta);
            moons[pair[1]] = (p2, v2 + delta);
        }
        for (int m = 0; m < moons.Count; m += 1) {
            var (p, v) = moons[m];
            moons[m] = (p + v, v);
        }
    }

    public override object? Part1(PuzzleInput input) {
        List<(Position P, Velocity V)> moons = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var (x, y, z) = line[1..^1].Split(", ");
            moons.Add(((int.Parse(x.Slice(2)), int.Parse(y.Slice(2)), int.Parse(z.Slice(2))), (0, 0, 0)));
        }
        for (var step = 0; step < 1000; step += 1) {
            SimulateStep(moons);
        }
        var energy = moons.Sum(m => m.P.Magnitude * m.V.Magnitude);
        return energy;
    }

    public override object? Part2(PuzzleInput input) {
        List<(Position P, Velocity V)> moons = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var (x, y, z) = line[1..^1].Split(", ");
            moons.Add(((int.Parse(x.Slice(2)), int.Parse(y.Slice(2)), int.Parse(z.Slice(2))), (0, 0, 0)));
        }

        List<(Position P, Velocity V)> originalMoons = new(moons);
        var repeat = new Position();
        int repeatCount = 0;
        var step = 0;
        while (repeatCount < 3) {
            SimulateStep(moons);
            step += 1;

            if (repeat.X == 0 && moons.Select((m, i) => new { m, i }).All(mi => mi.m.P.X == originalMoons[mi.i].P.X && mi.m.V.X == originalMoons[mi.i].V.X)) {
                repeat += (step, 0, 0);
                repeatCount += 1;
            }
            if (repeat.Y == 0 && moons.Select((m, i) => new { m, i }).All(mi => mi.m.P.Y == originalMoons[mi.i].P.Y && mi.m.V.Y == originalMoons[mi.i].V.Y)) {
                repeat += (0, step, 0);
                repeatCount += 1;
            }
            if (repeat.Z == 0 && moons.Select((m, i) => new { m, i }).All(mi => mi.m.P.Z == originalMoons[mi.i].P.Z && mi.m.V.Z == originalMoons[mi.i].V.Z)) {
                repeat += (0, 0, step);
                repeatCount += 1;
            }
        }

        long lcm = 1;
        lcm = MathEx.LCM(lcm, repeat.X);
        lcm = MathEx.LCM(lcm, repeat.Y);
        lcm = MathEx.LCM(lcm, repeat.Z);

        return lcm;
    }
}
