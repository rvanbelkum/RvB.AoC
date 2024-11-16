namespace RvB.AoC2017;

using Vec = (int X, int Y, int Z);

public class Day20 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var minDa = int.MaxValue;
        var i = 0;
        var result = 0;
        foreach (var particle in input.GetLinesAsSpans()) {
            var (_, _, a) = particle.SplitSpan(", ");
            (int ax, int ay, int az) = a[3..^1].SplitSpan(',').ToNumberArray<int>();
            var da = Math.Abs(ax) + Math.Abs(ay) + Math.Abs(az);
            if (da < minDa) {
                minDa = da;
                result = i;
            }
            i += 1;
        }
        return result;
    }

    public override object? Part2(PuzzleInput input) {
        List<(Vec P, Vec V, Vec A)> particles = [];
        foreach (var particle in input.GetLinesAsSpans()) {
            var (p, v, a) = particle.SplitSpan(", ");
            (int px, int py, int pz) = p[3..^1].SplitSpan(',').ToNumberArray<int>();
            (int vx, int vy, int vz) = v[3..^1].SplitSpan(',').ToNumberArray<int>();
            (int ax, int ay, int az) = a[3..^1].SplitSpan(',').ToNumberArray<int>();
            particles.Add(((px, py, pz), (vx, vy, vz), (ax, ay, az)));
        }
        /*
         * p0(t) = p0 + t*v0 + t(t+1)a0/2
         *       = p0 + (v0+a0/2)t + a0t^2/2
         * p0(t) = p1(t)
         * =>
         * p0 + (v0+a0/2)t + a0t^2/2 = p1 + (v1+a1/2)t + a1t^2/2
         * =>
         * (p0-p1) + (v0+a0/2 - v1-a1/2)t + (a0/2-a1/2)*t^2 = 0
         * =>
         * 2(p0-p1) + (2(v0-v1)+a0-a1)t + (a0-a1)*t^2 == 0
         * 
         * x = (-b +/- sqrt(b^2 - 4ac)) / 2a
         */
        HashSet<int> clashes = [];
        for (var i = 0; i < particles.Count; i++) {
            for (var j = i + 1; j < particles.Count; j++) {
                var ax = particles[j].A.X - particles[i].A.X;
                var bx = 2 * (particles[j].V.X - particles[i].V.X) + particles[j].A.X - particles[i].A.X;
                var cx = 2 * (particles[j].P.X - particles[i].P.X);
                var tx = CollisionTime(ax, bx, cx);
                if (tx is null)
                    continue;
                var ay = particles[j].A.Y - particles[i].A.Y;
                var by = 2 * (particles[j].V.Y - particles[i].V.Y) + particles[j].A.Y - particles[i].A.Y;
                var cy = 2 * (particles[j].P.Y - particles[i].P.Y);
                var ty = CollisionTime(ay, by, cy);
                if (ty is null)
                    continue;
                if (tx != 0 && ty != 0 && ty != tx)
                    continue;
                var az = particles[j].A.Z - particles[i].A.Z;
                var bz = 2 * (particles[j].V.Z - particles[i].V.Z) + particles[j].A.Z - particles[i].A.Z;
                var cz = 2 * (particles[j].P.Z - particles[i].P.Z);
                var tz = CollisionTime(az, bz, cz);
                if (tz is null)
                    continue;
                if (tz == 0 || ((tx == 0 || tz == tx) && (ty == 0 || tz == ty))) {
                    clashes.Add(i);
                    clashes.Add(j);
                }
            }
        }
        return particles.Count - clashes.Count;

        int? CollisionTime(int a, int b, int c) {
            /*
             * Solves at^2 + bt + c = 0 for discreet, smallest positive t.
             * return null if there is no positive integer t. 0 if any t is good (a and b are zero)
             */
            if (a == 0) {
                if (b == 0)
                    return 0;
                if (c % b == 0) {
                    var t = -c / b;
                    return (t > 0) ? t : null;
                }
                return null;
            } else {
                var n = b * b - 4 * a * c;
                if (n < 0)
                    return null;
                var sqrt = (int)Math.Sqrt(n);
                if (sqrt * sqrt != n)
                    return null;
                List<int> results = [];
                var t1 = (-b + sqrt) / (2 * a);
                var t2 = (-b - sqrt) / (2 * a);
                if (t1 > 0 && t1 * 2 * a == -b + sqrt)
                    results.Add(t1);
                if (t2 > 0 && t2 * 2 * a == -b - sqrt)
                    results.Add(t2);
                if (results.Count > 0) {
                    return results.Min();
                }
                return null;
            }
        }
    }
}
