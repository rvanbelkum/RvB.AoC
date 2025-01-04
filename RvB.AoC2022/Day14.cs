namespace RvB.AoC2022;

using HSegment = (int Y, int X1, int X2);
using VSegment = (int X, int Y1, int Y2);

public class Day14 : AoCDay {
    class RockMap {
        public Dictionary<int, List<VSegment>> VSegments { get; } = [];

        public Dictionary<int, List<HSegment>> HSegments { get; } = [];

        public HashSet<(int, int)> Sand = [];

        public int MaxY { get; private set; }

        public void AddVSegment(VSegment vSegment) {
            if (!VSegments.TryGetValue(vSegment.X, out var segmentList)) {
                segmentList = [];
                VSegments[vSegment.X] = segmentList;
            }
            segmentList.Add(vSegment);
        }

        public void AddHSegment(HSegment hSegment) {
            if (!HSegments.TryGetValue(hSegment.Y, out var segmentList)) {
                segmentList = [];
                HSegments[hSegment.Y] = segmentList;
            }
            segmentList.Add(hSegment);
            MaxY = Math.Max(MaxY, hSegment.Y);
        }

        public bool PosIsFree(int x, int y) {
            if (Sand.Contains((x, y)))
                return false;
            if (VSegments.TryGetValue(x, out var vsegments)) {
                foreach (var (_, y1, y2) in vsegments) {
                    if (y1 <= y && y <= y2)
                        return false;
                }
            }
            if (HSegments.TryGetValue(y, out var hsegments)) {
                foreach (var (_, x1, x2) in hsegments) {
                    if (x1 <= x && x <= x2)
                        return false;
                }
            }
            return true;
        }
    }

    private RockMap BuildRockMap(PuzzleInput input) {
        var map = new RockMap();
        foreach (var rock in input.GetLinesAsSpans()) {
            var rocks = rock.SplitSpan(" -> ");
            rocks.First().SplitSpan(',').TryTake(out int x1, out int y1);
            foreach (var coord in rocks) {
                _ = coord.SplitSpan(',').TryTake(out int x2, out int y2);
                if (x2 == x1) {
                    if (y1 < y2)
                        map.AddVSegment((x2, y1, y2));
                    else
                        map.AddVSegment((x2, y2, y1));
                } else {
                    if (x1 < x2)
                        map.AddHSegment((y2, x1, x2));
                    else
                        map.AddHSegment((y2, x2, x1));
                }
                (x1, y1) = (x2, y2);
            }
        }
        return map;
    }

    public override object Part1(PuzzleInput input) {
        var map = BuildRockMap(input);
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
        return map.Sand.Count;
    }

    public override object Part2(PuzzleInput input) {
        var map = BuildRockMap(input);
        map.AddHSegment((map.MaxY + 2, int.MinValue, int.MaxValue));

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
        return map.Sand.Count;
    }
}
