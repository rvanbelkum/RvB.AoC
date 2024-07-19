namespace RvB.AoC2021;

public class Day17 : AoCDay {
    static int XPos(int vx, int t) {
        if (t > vx)
            t = vx;
        return t * vx - t * (t - 1) / 2;
    }

    static int YPos(int vy, int t) {
        return t * vy - t * (t - 1) / 2;
    }

    public override object Part1(PuzzleInput input) {
        //target area: x=207..263, y=-115..-63
        int tminx = 207;
        int tmaxx = 263;
        int tminy = -115;
        int tmaxy = -63;

        /*
         * initial speed = (vx, vy)
         * xpos(t) = t*vx - t(t-1)/2 (vx > 0)
         * ypos(t) = t*vy - t(t-1)/2
         * ypos(t) = t*vy - t(t-1)/2 = ((2vy+1)t - t^2)/2 
         * >= -miny => (2vy+1)t - t^2 = 2miny => t^2 - (2vy+1)t + 2miny = 0
         * t = ((2vy+1) +/ SQRT((2vy+1)^2 - 8miny)) / 2
         * 
         * t*vx - t(t-1)/2 = xmin => vx = (xmin + t(t-1)/2)/t = xmin/t + (t-1)/2
         * 
         * maxy => 2vy+1-2t = 0 => t = vy+.5;
         */

        int vy = 1;
        int maxy = 0;
        while (vy <= -tminy) {
            var b = 2 * vy + 1;
            var d0 = b * b - 8 * tminy;
            var d1 = b * b - 8 * tmaxy;
            if (d0 > 0 && d1 > 0) {
                var t0 = (b + Math.Sqrt(d0)) / 2;
                var t1 = (b + Math.Sqrt(d1)) / 2;

                for (int t = (int)Math.Min(t0, t1); t <= Math.Max(t0, t1); ++t) {
                    for (int vx = 1; vx <= tmaxx; ++vx) {
                        int x = XPos(vx, t);
                        int y = YPos(vy, t);
                        if (x >= tminx && x <= tmaxx && y >= tminy && y <= tmaxy) {
                            maxy = Math.Max(maxy, YPos(vy, vy));
                        }
                    }
                }
            }
            vy += 1;
        }

        return maxy;
    }

    public override object Part2(PuzzleInput input) {
        //target area: x=207..263, y=-115..-63
        int tminx = 207;
        int tmaxx = 263;
        int tminy = -115;
        int tmaxy = -63;

        int vy = tminy;

        var starts = new Dictionary<(int, int), bool>();
        while (vy <= -tminy) {
            var b = 2 * vy + 1;
            var d0 = b * b - 8 * tminy;
            var d1 = b * b - 8 * tmaxy;
            if (d0 > 0 && d1 > 0) {
                var t0 = (b + Math.Sqrt(d0)) / 2;
                var t1 = (b + Math.Sqrt(d1)) / 2;

                for (int t = (int)Math.Min(t0, t1); t <= Math.Max(t0, t1); ++t) {
                    int y = YPos(vy, t);
                    if (y < tminy)
                        break;
                    for (int vx = 1; vx <= tmaxx; ++vx) {
                        int x = XPos(vx, t);
                        if (x > tmaxx)
                            break;
                        if (x >= tminx && y <= tmaxy) {
                            if (!starts.ContainsKey((vx, vy))) {
                                starts[(vx, vy)] = true;
                            }
                        }
                    }
                }
            }
            vy += 1;
        }
        return starts.Count;
    }
}
