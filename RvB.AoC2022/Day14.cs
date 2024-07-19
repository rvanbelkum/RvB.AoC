using System.Net.Http.Headers;

namespace RvB.AoC2022;

public class Day14 : AoCDay {
    struct HSegment {
        public int Y { get; }
        public int X1 { get; }
        public int X2 { get; }
        public HSegment(int y, int x1, int x2) {
            Y = y;
            if (x1 > x2)
                (x1, x2) = (x2, x1);
            X1 = x1;
            X2 = x2;
        }
    }
    struct VSegment {
        public int X { get; }
        public int Y1 { get; }
        public int Y2 { get; }
        public VSegment(int x, int y1, int y2) {
            X = x;
            if (y1 > y2)
                (y1, y2) = (y2, y1);
            Y1 = y1;
            Y2 = y2;
        }
    }
    class RockMap {
        public Dictionary<int, List<VSegment>> VSegments { get; } = new();
        public Dictionary<int, List<HSegment>> HSegments { get; } = new();
        public int MaxY { get; private set; }
        public void AddVSegment(VSegment vSegment) {
            if (!VSegments.TryGetValue(vSegment.X, out var segmentList)) {
                segmentList = new();
                VSegments[vSegment.X] = segmentList;
            }
            segmentList.Add(vSegment);
        }
        public void AddHSegment(HSegment hSegment) {
            if (!HSegments.TryGetValue(hSegment.Y, out var segmentList)) {
                segmentList = new();
                HSegments[hSegment.Y] = segmentList;
            }
            segmentList.Add(hSegment);
            MaxY = Math.Max(MaxY, hSegment.Y);
        }
        public HashSet<(int,int)> Sand = new();
        public bool PosIsFree(int x, int y) {
            if (Sand.Contains((x,y)))
                return false;
            if (VSegments.TryGetValue(x, out var vsegments) ) {
                foreach (var segment in vsegments) {
                    if (segment.Y1 <= y && y <= segment.Y2)
                        return false;
                }
            }
            if (HSegments.TryGetValue(y, out var hsegments)) {
                foreach (var segment in hsegments) {
                    if (segment.X1 <= x && x <= segment.X2)
                        return false;
                }
            }
            return true;
        }
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        List<VSegment> vsegments = new();
        List<HSegment> hsegments = new();

        var map = new RockMap();

        foreach (var rock in input.AsLineArray) {
            var coords = rock.Split(" -> ").Select(c => new { x = int.Parse(c.Split(',')[0]), y = int.Parse(c.Split(',')[1]) }).ToArray();
            var c = coords[0];
            for (int i = 1; i < coords.Length; i++) {
                if (coords[i].x == coords[i - 1].x) {
                    var segment = new VSegment(coords[i].x, coords[i].y, coords[i - 1].y);
                    map.AddVSegment(segment);
                } else {
                    var segment = new HSegment(coords[i].y, coords[i].x, coords[i - 1].x);
                    map.AddHSegment(segment);
                }
            }
        }

        int x = 500, y = 0;
        while (true) {
            if (!map.PosIsFree(x, y + 1)) {
                if (map.PosIsFree(x - 1, y + 1)) {
                    x -= 1;
                    y += 1;
                } else if (map.PosIsFree(x + 1, y + 1)) {
                    x += 1;
                    y += 1;
                } else {
                    map.Sand.Add((x, y));
                    x = 500;
                    y = 0;
                }
            } else {
                y += 1;
            }
            if (y >= map.MaxY) {
                break;
            }
        }
        result = map.Sand.Count;

        return result;
    }
    public override object Part2(PuzzleInput input) {
        long result = 0;

        List<VSegment> vsegments = new();
        List<HSegment> hsegments = new();

        var map = new RockMap();
        foreach (var rock in input.AsLineArray) {
            var coords = rock.Split(" -> ").Select(c => new { x = int.Parse(c.Split(',')[0]), y = int.Parse(c.Split(',')[1]) }).ToArray();
            var c = coords[0];
            for (int i = 1; i < coords.Length; i++) {
                if (coords[i].x == coords[i - 1].x) {
                    var segment = new VSegment(coords[i].x, coords[i].y, coords[i - 1].y);
                    map.AddVSegment(segment);
                } else {
                    var segment = new HSegment(coords[i].y, coords[i].x, coords[i - 1].x);
                    map.AddHSegment(segment);
                }
            }
        }
        map.AddHSegment(new HSegment(map.MaxY + 2, int.MinValue, int.MaxValue));

        int x = 500, y = 0;
        while (true) {
            if (!map.PosIsFree(x, y + 1)) {
                if (map.PosIsFree(x - 1, y + 1)) {
                    x -= 1;
                    y += 1;
                } else if (map.PosIsFree(x + 1, y + 1)) {
                    x += 1;
                    y += 1;
                } else {
                    map.Sand.Add((x, y));
                    if (x == 500 && y == 0)
                        break;
                    x = 500;
                    y = 0;
                }
            } else {
                y += 1;
            }
        }
        result = map.Sand.Count;

        return result;
    }
}
