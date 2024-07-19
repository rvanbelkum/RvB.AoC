using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace RvB.AoC2022;

public class Day15 : AoCDay {
    //Sensor at x=2, y=18: closest beacon is at x=-2, y=15
    static Regex s_regex = new(@"Sensor at x=(\d+), y=(\d+): closest beacon is at x=(-?\d+), y=(\d+)");

    struct Position {
        public long X;
        public long Y;
        public long Distance(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);
        public long Distance(long y, long x) => Math.Abs(x - X) + Math.Abs(y - Y);
        public override int GetHashCode() => HashCode.Combine(X, Y);
        public override bool Equals(object obj) => obj is Position position && position.X == X && position.Y == Y;
        public override string ToString() {
            return $"({Y},{X})";
        }
    }
    class Sensor {
        long _beaconDistance;
        public Position Position { get; }
        public Position Beacon { get; }
        public Sensor(Position position, Position beacon) {
            Position = position;
            Beacon = beacon;
            _beaconDistance=Beacon.Distance(Position);
        }

        public long BeaconDistance => _beaconDistance;
        public bool InRange(Position p) {
            return (Position.Distance(p) <= _beaconDistance);
        }
        public bool InRange(long y, long x) {
            return Math.Abs(Position.X - x) + Math.Abs(Position.Y - y) <= _beaconDistance;
        }
    }
    public override object Part1(PuzzleInput input) {
        long result = 0;

        long theRow = 2000000;

        List<Sensor> sensors = new();
        HashSet<Position> beacons = new();
        long minBx = int.MaxValue;
        long maxBx = int.MinValue;
        foreach (var line in input.AsLineArray) {
            var match = s_regex.Match(line);
            var sensorPos = new Position() { X = long.Parse(match.Groups[1].Value), Y = long.Parse(match.Groups[2].Value) };
            var beaconPos = new Position() { X = long.Parse(match.Groups[3].Value), Y = long.Parse(match.Groups[4].Value) };

            if (sensorPos.Y - sensorPos.Distance(beaconPos) <= theRow && sensorPos.Y + sensorPos.Distance(beaconPos) >= theRow) {
                var xdiff = Math.Abs(Math.Abs(sensorPos.Y - theRow) - sensorPos.Distance(beaconPos));
                minBx = Math.Min(minBx, sensorPos.X - xdiff);
                maxBx = Math.Max(maxBx, sensorPos.X + xdiff);
            }
            beacons.Add(beaconPos);
            sensors.Add(new(sensorPos, beaconPos));
        }
        Position pos = new() { X = minBx, Y = theRow };
        long noBeacons = 0;
        while (pos.X <= maxBx) {
            var minS = sensors.Min(s => Math.Abs(s.Position.Distance(pos) - s.BeaconDistance));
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
        result = noBeacons;
        return result;
    }

    static long OutOfRange(IEnumerable<Sensor> sensors, long y, long x) {
        s_pointsChecked += 1;
        long maxDist = int.MinValue;
        foreach (var other in sensors) {
            var d = Math.Abs(other.Position.X - x) + Math.Abs(other.Position.Y - y) - other.BeaconDistance;
            if (d > 0)
                maxDist = Math.Max(maxDist, d);
        }
        return maxDist;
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
                var d = other.BeaconDistance - other.Position.Distance(y1, x1);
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

    private static long s_pointsChecked = 0;

    public override object Part2(PuzzleInput input) {
        long result = 0;

        List<Sensor> sensors = new();
        foreach (var line in input.AsLineArray) {
            var match = s_regex.Match(line);
            var sensorPos = new Position() { X = long.Parse(match.Groups[1].Value), Y = long.Parse(match.Groups[2].Value) };
            var beaconPos = new Position() { X = long.Parse(match.Groups[3].Value), Y = long.Parse(match.Groups[4].Value) };
            sensors.Add(new(sensorPos, beaconPos));
        }

        Position? free = null;
        long pointsConsidered = 0;
        foreach (var sensor in sensors) {
            var dist = sensor.BeaconDistance + 1;
            free = CheckEdge(sensors, sensor, -1, -1);
            if (free is null)
                free = CheckEdge(sensors, sensor, 1, -1);
            if (free is null)
                free = CheckEdge(sensors, sensor, -1, 1);
            if (free is null)
                free = CheckEdge(sensors, sensor, 1, 1);
            if (free is not null)
                break;
        }
        result = 4000000 * free.Value.X + free.Value.Y;

        Debug.WriteLine($"Considered={pointsConsidered}");
        Debug.WriteLine($"Checked={pointsConsidered}");
        return result;
    }
}
