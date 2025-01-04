namespace RvB.AoC2022;

using Position = (long X, long Y);

public class Day15 : AoCDay {
    public static long Distance(Position p1, Position p2) => Math.Abs(p2.X - p1.X) + Math.Abs(p2.Y - p1.Y);

    class Sensor {
        long _beaconDistance;
        public Position Position { get; }
        public Position Beacon { get; }
        public Sensor(Position position, Position beacon) {
            Position = position;
            Beacon = beacon;
            _beaconDistance = Distance(Beacon, Position);
        }

        public long BeaconDistance => _beaconDistance;
        public bool InRange(Position p) {
            return (Distance(Position, p) <= _beaconDistance);
        }
        public bool InRange(long y, long x) {
            return Math.Abs(Position.X - x) + Math.Abs(Position.Y - y) <= _beaconDistance;
        }
    }

    public override object Part1(PuzzleInput input) {
        long theRow = 2000000;

        List<Sensor> sensors = new();
        HashSet<Position> beacons = new();
        long minBx = int.MaxValue;
        long maxBx = int.MinValue;

        foreach (var line in input.GetLinesAsSpans()) {
            var (pair1, pair2) = line.Slice("Sensor at ".Length).SplitSpan(": closest beacon is at ");
            var (x, y) = pair1.SplitSpan(", ");
            var sensorPos = new Position() { X = long.Parse(x.Slice(2)), Y = long.Parse(y.Slice(2)) };
            (x, y) = pair2.SplitSpan(", ");
            var beaconPos = new Position() { X = long.Parse(x.Slice(2)), Y = long.Parse(y.Slice(2)) };

            if (sensorPos.Y - Distance(sensorPos, beaconPos) <= theRow && sensorPos.Y + Distance(sensorPos, beaconPos) >= theRow) {
                var xdiff = Math.Abs(Math.Abs(sensorPos.Y - theRow) - Distance(sensorPos, beaconPos));
                minBx = Math.Min(minBx, sensorPos.X - xdiff);
                maxBx = Math.Max(maxBx, sensorPos.X + xdiff);
            }
            beacons.Add(beaconPos);
            sensors.Add(new(sensorPos, beaconPos));
        }
        Position pos = new() { X = minBx, Y = theRow };
        long noBeacons = 0;
        while (pos.X <= maxBx) {
            var minS = sensors.Min(s => Math.Abs(Distance(s.Position, pos) - s.BeaconDistance));
            if (minS <= 0) {
                if (!beacons.Contains(pos))
                    noBeacons += 1;
                pos.X += 1;
            } else {
                if (pos.X + minS > maxBx)
                    minS = maxBx - pos.X + 1;
                var beaconCount = beacons.Count(b => b.Y == pos.Y && b.X >= pos.X && b.X < pos.X + minS);
                pos.X += minS;
                noBeacons += (minS - beaconCount);
            }
        }
        return noBeacons;
    }

    static Position? CheckEdge(List<Sensor> sensors, Sensor sensor, int sy, int sx) {
        const long MAXSIZE = 4_000_000;// 20;

        long dist = sensor.BeaconDistance + 1;

        long dy = 0;
        long dyMax = dist * sy;
        if (sensor.Position.Y + sy * dist > MAXSIZE) {
            dyMax -= (sensor.Position.Y + sy * dist - MAXSIZE);
        }
        if (sensor.Position.Y + sy * dist < 0) {
            dyMax += (sensor.Position.Y + sy * dist);
        }
        if (sensor.Position.X + sx * dist > MAXSIZE) {
            dy += (sensor.Position.X + sx * dist - MAXSIZE);
        }
        if (sensor.Position.X + sx * dist < 0) {
            dy -= (sensor.Position.X + sx * dist);
        }

        while (dy <= dyMax) {
            var y1 = sensor.Position.Y + sy * dy;
            var x1 = sensor.Position.X + sx * (dist - Math.Abs(y1 - sensor.Position.Y));
            long maxDist = int.MinValue;
            foreach (var other in sensors.Where(s => s != sensor)) {
                var d = other.BeaconDistance - Distance(other.Position, (x1, y1));
                if (d >= 0)
                    maxDist = Math.Max(maxDist, d);
            }
            if (maxDist == int.MinValue) {
                return new() { X = x1, Y = y1 };
            }
            dy += 1 + maxDist / 2;
        }
        return null;
    }

    public override object Part2(PuzzleInput input) {
        List<Sensor> sensors = [];

        foreach (var line in input.GetLinesAsSpans()) {
            var (pair1, pair2) = line.Slice("Sensor at ".Length).SplitSpan(": closest beacon is at ");
            var (x, y) = pair1.SplitSpan(", ");
            var sensorPos = new Position() { X = long.Parse(x.Slice(2)), Y = long.Parse(y.Slice(2)) };
            (x, y) = pair2.SplitSpan(", ");
            var beaconPos = new Position() { X = long.Parse(x.Slice(2)), Y = long.Parse(y.Slice(2)) };

            sensors.Add(new(sensorPos, beaconPos));
        }

        Position? free = null;
        foreach (var sensor in sensors) {
            var dist = sensor.BeaconDistance + 1;
            free = CheckEdge(sensors, sensor, -1, -1);
            free ??= CheckEdge(sensors, sensor, 1, -1);
            free ??= CheckEdge(sensors, sensor, -1, 1);
            free ??= CheckEdge(sensors, sensor, 1, 1);
            if (free is not null) {
                break;
            }
        }
        return 4000000 * free!.Value.X + free!.Value.Y;
    }
}
