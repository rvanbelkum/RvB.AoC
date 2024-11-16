using RvB.Numerics;
using Vec = (long X, long Y, long Z);

namespace RvB.AoC2023;

public class Day24 : AoCDay {
    static bool GetIntersectionXY(Vec pos0, Vec vel0, Vec pos1, Vec vel1, out (double, double) intersection) {
        var den = vel1.Y * vel0.X - vel0.Y * vel1.X;
        var num = vel0.Y * (pos1.X - pos0.X) + vel0.X * (pos0.Y - pos1.Y);
        if (den == 0) {
            intersection = (double.PositiveInfinity, double.PositiveInfinity);
            return false;
        }
        var u = num / (float)den;
        var t = (pos1.Y + u * vel1.Y - pos0.Y) / vel0.Y;
        if (u < 0 || t < 0) {
            intersection = (double.NegativeInfinity, double.NegativeInfinity);
            return false;
        }
        var y = pos1.Y + u * vel1.Y;
        var x = pos1.X + u * vel1.X;
        intersection = (x, y);
        return true;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        List<(Vec Pos, Vec Vel)> stones = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var (part0, part1) = line.SplitSpan(" @ ");
            var l = part0.SplitSpan(", ").ToNumberArray<long>();
            Vec pos = (l[0], l[1], l[2]);
            l = part1.SplitSpan(", ").ToNumberArray<long>();
            Vec vel = (l[0], l[1], l[2]);
            stones.Add((pos, vel));
        }

        var min = 200000000000000; //7;
        var max = 400000000000000; //27;

        for (int i = 0; i < stones.Count; i++) {
            var s1 = stones[i];
            for (int j = i + 1; j < stones.Count; j++) {
                var s2 = stones[j];
                if (GetIntersectionXY(s1.Pos, s1.Vel, s2.Pos, s2.Vel, out var intersection)) {
                    var (x, y) = intersection;
                    if (x >= min && x <= max && y >= min && y <= max)
                        result += 1;
                }
            }
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        List<(Vec Pos, Vec Vel)> stones = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var (part0, part1) = line.SplitSpan(" @ ");
            var l = part0.SplitSpan(", ").ToNumberArray<long>();
            Vec pos = (l[0], l[1], l[2]);
            l = part1.SplitSpan(", ").ToNumberArray<long>();
            Vec vel = (l[0], l[1], l[2]);
            stones.Add((pos, vel));
        }


        /*
         * From https://www.reddit.com/r/adventofcode/comments/18pnycy/2023_day_24_solutions/
         * "Wait, if the X velocities of two hailstones are the same, then the distance between them is constant.
         * So there's only a few speeds the rock can go to hit them both."
         * This is because in order to hit two hailstones that satisfy this condition, the velocity of the rock along that axis
         * must satisfy the equation (DistanceDifference % (RockVelocity-HailVelocity) = 0.
         * I set up a quick loop to check every velocity from -1000 to 1000 that satisfies this equation and kept them in a set,
         * and by intersecting that set with a set of previously found velocities I got all three velocities along all three axes.
         * This worked flawlessly. 
         * 
         * Once I had the velocity of the rock, you can subtract it from the velocities of a hailstone to get a new "line"
         * representing all of the potential start points for your rock. Doing an algebraic intersection from two lines created
         * from two different hailstones this way trivially gets the final answer. Well, I saw it was trivial but it still took me
         * another half an hour to code it in from that point, but it works, and I didn't have to do any linear algebra or Z3 to get the answer.
         */

        HashSet<long> pX = [];
        HashSet<long> pY = [];
        HashSet<long> pZ = [];

        Dictionary<(int, int), (double, double)> intersections = [];
        for (int i = 0; i < stones.Count; i++) {
            var s1 = stones[i];
            for (int j = i + 1; j < stones.Count; j++) {
                var s2 = stones[j];

                if (s1.Vel.X == s2.Vel.X && Math.Abs(s1.Vel.X) > 100) {
                    HashSet<long> t = [];
                    var diff = s2.Pos.X - s1.Pos.X;
                    for (long v = -1000; v <= 1000; v++) {
                        if (v == s1.Vel.X)
                            continue;
                        if (diff % (v - s1.Vel.X) == 0)
                            t.Add(v);
                    }
                    if (pX.Count == 0) {
                        pX = t;
                    } else {
                        pX.IntersectWith(t);
                    }
                }
                if (s1.Vel.Y == s2.Vel.Y && Math.Abs(s1.Vel.Y) > 100) {
                    HashSet<long> t = [];
                    var diff = s2.Pos.Y - s1.Pos.Y;
                    for (long v = -1000; v <= 1000; v++) {
                        if (v == s1.Vel.Y)
                            continue;
                        if (diff % (v - s1.Vel.Y) == 0)
                            t.Add(v);
                    }
                    if (pY.Count == 0) {
                        pY = t;
                    } else {
                        pY.IntersectWith(t);
                    }
                }
                if (s1.Vel.Z == s2.Vel.Z && Math.Abs(s1.Vel.Z) > 100) {
                    HashSet<long> t = [];
                    var diff = s2.Pos.Z - s1.Pos.Z;
                    for (long v = -1000; v <= 1000; v++) {
                        if (v == s1.Vel.Z)
                            continue;
                        if (diff % (v - s1.Vel.Z) == 0)
                            t.Add(v);
                    }
                    if (pZ.Count == 0) {
                        pZ = t;
                    } else {
                        pZ.IntersectWith(t);
                    }
                }
            }
        }

        var rx = pX.First();
        var ry = pY.First();
        var rz = pZ.First();

        var a = stones[0];
        var b = stones[1];

        var ma = new BigRational(a.Vel.Y - ry, a.Vel.X - rx);
        var mb = new BigRational(b.Vel.Y - ry, b.Vel.X - rx);
        var ca = a.Pos.Y - ma * a.Pos.X;
        var cb = b.Pos.Y - mb * b.Pos.X;

        var xPos = (long)((cb - ca) / (ma - mb));
        var yPos = (long)(ma * xPos + ca);
        var time = new BigRational(xPos - a.Pos.X, a.Vel.X - rx);
        var zPos = (long)(a.Pos.Z + (a.Vel.Z - rz) * time);

        result = xPos + yPos + zPos;

        return result;
    }
}
