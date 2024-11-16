using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace RvB.AoC2018;

class Day23 : AoCDay {
    private readonly struct BoundingBox<T> : IComparer<BoundingBox<T>>, IComparable<BoundingBox<T>> where T : struct, INumber<T> {
        private static readonly T s_two = T.One + T.One;

        public Point3D<T> Min { get; }

        public T Length { get; }

        public Point3D<T> Max { get; }

        public BoundingBox(Point3D<T> min, T length) {
            Min = min;
            Length = length;
            Max = min + (length - T.One);
        }

        public bool Contains(Point3D<T> p) {
            return p.X >= Min.X && p.X <= Max.X &&
                   p.Y >= Min.Y && p.Y <= Max.Y &&
                   p.Z >= Min.Z && p.Z <= Max.Z;
        }

        public bool Intersects(BoundingBox<T> b) {
            if (Max.X < b.Min.X || b.Max.X < Min.X ||
                Max.Y < b.Min.Y || b.Max.Y < Min.Y ||
                Max.Z < b.Min.Z || b.Max.Z < Min.Z) {
                return false;
            }
            return true;
        }

        public IEnumerable<BoundingBox<T>> Split() {
            var length = Length / s_two;
            yield return new(new(Min.X, Min.Y, Min.Z), length);
            yield return new(new(Min.X, Min.Y + length, Min.Z), length);
            yield return new(new(Min.X, Min.Y, Min.Z + length), length);
            yield return new(new(Min.X, Min.Y + length, Min.Z + length), length);
            yield return new(new(Min.X + length, Min.Y, Min.Z), length);
            yield return new(new(Min.X + length, Min.Y + length, Min.Z), length);
            yield return new(new(Min.X + length, Min.Y, Min.Z + length), length);
            yield return new(new(Min.X + length, Min.Y + length, Min.Z + length), length);
        }

        public int Compare(BoundingBox<T> x, BoundingBox<T> y) {
            return x.CompareTo(y);
        }

        public int CompareTo(BoundingBox<T> other) {
            var dist = Min.ManhattanDistance(Point3D<T>.Zero) - other.Min.ManhattanDistance(Point3D<T>.Zero);
            if (dist == T.Zero) {
                if (Length < other.Length)
                    return -1;
                else if (Length > other.Length)
                    return 1;
                return 0;
            }
            if (dist < T.Zero)
                return -1;
            return 1;
        }

        public override bool Equals([NotNullWhen(true)] object? obj) {
            if (obj is BoundingBox<T> boundingBox) {
                return Min.Equals(boundingBox.Min) && Length.Equals(boundingBox.Length);
            }
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(Min, Length);

        public override string ToString() => $"{Min}, {Length}";
    }

    private readonly struct BoundingBoxComparer<T> : IComparable<BoundingBoxComparer<T>> where T : struct, INumber<T> {
        private readonly BoundingBox<T> _boundingBox;
        public readonly int BotsInRange;

        public BoundingBoxComparer(BoundingBox<T> boundingBox, int botsInRange) {
            _boundingBox = boundingBox;
            BotsInRange = botsInRange;
        }

        public int CompareTo(BoundingBoxComparer<T> other) {
            if (BotsInRange == other.BotsInRange)
                return _boundingBox.CompareTo(other._boundingBox);
            return other.BotsInRange - BotsInRange;
        }

        public override bool Equals([NotNullWhen(true)] object? obj) {
            if (obj is BoundingBoxComparer<T> boudingBoxComparer) {
                return _boundingBox.Equals(boudingBoxComparer._boundingBox) && BotsInRange.Equals(boudingBoxComparer.BotsInRange);
            }
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(_boundingBox.GetHashCode(), BotsInRange);
    }

    private class NanoBot {
        public BoundingBox<int> BoundingBox { get; set; }

        public Point3D<int> Location { get; set; }

        public int Radius { get; set; }

        public NanoBot(Point3D<int> location, int radius) {
            Location = location;
            Radius = radius;
            BoundingBox = new(location - radius, 2 * radius + 1);
        }

        public bool InRange(BoundingBox<int> box) {
            int dist =
                RangeDist(Location.X, box.Min.X, box.Max.X) +
                RangeDist(Location.Y, box.Min.Y, box.Max.Y) +
                RangeDist(Location.Z, box.Min.Z, box.Max.Z);
            return dist <= Radius;

            static int RangeDist(int x, int lo, int hi) {
                if (x < lo)
                    return lo - x;
                if (x > hi)
                    return x - hi;
                return 0;
            }
        }
    }


    public override object? Part1(PuzzleInput input) {
        NanoBot? maxRadiusBot = null;
        List<NanoBot> bots = [];
        foreach (var botLine in input.GetLinesAsSpans()) {
            var (posText, radiusText) = botLine.SplitSpan(">, r=");
            posText = posText[5..];
            var coord = posText.SplitSpan(",").ToNumberArray<int>();
            var radius = int.Parse(radiusText);
            var bot = new NanoBot(new(coord[0], coord[1], coord[2]), radius);
            if (maxRadiusBot is null || radius > maxRadiusBot.Radius) {
                maxRadiusBot = bot;
            }
            bots.Add(bot);
        }
        if (maxRadiusBot is null) {
            throw new Exception();
        }
        return bots.Count(b => maxRadiusBot.Location.ManhattanDistance(b.Location) <= maxRadiusBot.Radius);
    }

    public override object? Part2(PuzzleInput input) {
        List<NanoBot> bots = [];
        Point3D<int> minBBox = new(int.MaxValue);
        Point3D<int> maxBBox = new(int.MinValue);
        foreach (var botLine in input.GetLinesAsSpans()) {
            var (posText, radiusText) = botLine.SplitSpan(">, r=");
            posText = posText[5..];
            var coord = posText.SplitSpan(",").ToNumberArray<int>();
            var radius = int.Parse(radiusText);
            var box = new NanoBot(new((coord[0], coord[1], coord[2])), radius);
            bots.Add(box);

            minBBox = Point3D<int>.Min(minBBox, box.BoundingBox.Min);
            maxBBox = Point3D<int>.Max(maxBBox, box.BoundingBox.Max);
        }

        int size = Math.Max(Math.Max(Math.Abs(minBBox.X - maxBBox.X), Math.Abs(minBBox.Y - maxBBox.Y)), Math.Abs(minBBox.Z - maxBBox.Z));
        size = (int)Math.Pow(2, (int)Math.Log2(size) + 1);

        var bbox = new BoundingBox<int>(minBBox, size);

        PriorityQueue<BoundingBox<int>, BoundingBoxComparer<int>> pq = new();
        pq.Enqueue(bbox, new(bbox, bots.Count));

        HashSet<BoundingBox<int>> visited = [];

        var result = 0;
        while (pq.TryDequeue(out bbox, out var priority)) {
            if (bbox.Length == 1) {
                result = bbox.Min.ManhattanDistance((0, 0, 0));
                break;
            }
            if (!visited.Add(bbox)) {
                continue;
            }
            foreach (var subBox in bbox.Split()) {
                int count = 0;
                foreach (var bot in bots) {
                    if (bot.InRange(subBox)) {
                        count += 1;
                    }
                }
                if (count > 0) {
                    pq.Enqueue(subBox, new(subBox, count));
                }
            }
        }
        return result;
    }
}
