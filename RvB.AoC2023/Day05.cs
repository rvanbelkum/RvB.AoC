namespace RvB.AoC2023;

public class Day05 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        bool first = true;
        ReadOnlySpan<char> section0 = default;
        var maps = new List<List<(long Dst, long Src, long Length)>>();
        foreach (var section in input.GetSectionsAsSpans(SpanSplitOptions.RemoveEmptyEntries)) {
            if (first) {
                section0 = section;
                first = false;
            } else {
                var map = new List<(long Dst, long Src, long Length)>();
                foreach (var line in section.SplitSpan("\r\n").Skip(1)) {
                    var (map0, map1, map2) = line.SplitSpan(" ", SpanSplitOptions.RemoveEmptyEntries);
                    map.Add((long.Parse(map0), long.Parse(map1), long.Parse(map2)));
                }
                maps.Add(map);
            }
        }

        result = int.MaxValue;
        foreach (var seed in section0.SplitSpan(" ", SpanSplitOptions.RemoveEmptyEntries).Skip(1)) {
            var v = long.Parse(seed);
            foreach (var map in maps) {
                foreach (var mapping in map) {
                    if (v >= mapping.Src && v < mapping.Src + mapping.Length) {
                        v = mapping.Dst + v - mapping.Src;
                        break;
                    }
                }
            }
            if (v < result) {
                result = v;
            }
        }

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        bool first = true;
        ReadOnlySpan<char> section0 = default;
        var maps = new List<List<(long Dst, long Src, long Length)>>();
        foreach (var section in input.GetSectionsAsSpans(SpanSplitOptions.RemoveEmptyEntries)) {
            if (first) {
                section0 = section;
                first = false;
            } else {
                var map = new List<(long Dst, long Src, long Length)>();
                foreach (var line in section.SplitSpan("\r\n").Skip(1)) {
                    var (map0, map1, map2) = line.SplitSpan(" ", SpanSplitOptions.RemoveEmptyEntries);
                    map.Add((long.Parse(map0), long.Parse(map1), long.Parse(map2)));
                }
                map.Sort((e1, e2) => e1.Src.CompareTo(e2.Src));
                maps.Add(map);
            }
        }
        /*
	 XXXXXXXXX
000                     1
				000     2
   000                  3
		000             4
			000         5
0000000000000000000     6
        */
        result = int.MaxValue;

        var splitter = section0.SplitSpan(" ", SpanSplitOptions.RemoveEmptyEntries).Skip(1);
        while (splitter.TryTake(out var start, out var end)) {
            var seedStart = long.Parse(start);
            var seedEnd = seedStart + long.Parse(end) - 1;
            var ranges = new List<(long Start, long End)>() { (seedStart, seedEnd) };
            foreach (var map in maps) {
                var newRanges = new List<(long Start, long End)>();
                foreach (var range in ranges) {
                    var r = range;
                    foreach (var mapping in map) {
                        if (r.End < mapping.Src) {
                            // 1
                            newRanges.Add(r);
                            r = (0, 0);
                            break;
                        } else if (r.Start >= mapping.Src + mapping.Length) {
                            // 2
                            ;
                        } else if (r.Start < mapping.Src && r.End < mapping.Src + mapping.Length) {
                            // 3
                            newRanges.Add((r.Start, mapping.Src - 1));
                            newRanges.Add((mapping.Dst, mapping.Dst + r.End - mapping.Src));
                            r = (0, 0);
                            break;
                        } else if (r.Start >= mapping.Src && r.End < mapping.Src + mapping.Length) {
                            // 4
                            newRanges.Add((mapping.Dst + r.Start - mapping.Src, mapping.Dst + r.End - mapping.Src));
                            r = (0, 0);
                            break;
                        } else if (r.Start < mapping.Src + mapping.Length && r.End >= mapping.Src + mapping.Length) {
                            // 5
                            newRanges.Add((mapping.Dst + r.Start - mapping.Src, mapping.Dst + mapping.Length - 1));
                            r = (mapping.Src + mapping.Length, r.End);
                        } else if (r.Start < mapping.Src && r.End >= mapping.Src + mapping.Length) {
                            // 6
                            newRanges.Add((r.Start, mapping.Src - 1));
                            newRanges.Add((mapping.Dst, mapping.Dst + mapping.Length - 1));
                            r = (mapping.Src + mapping.Length, r.End);
                        } else {
                            ;
                        }
                    }
                    if (r != (0, 0)) {
                        newRanges.Add(r);
                    }
                }
                ranges = newRanges;
            }
            result = Math.Min(result, ranges.Min(r => r.Start));
        }

        return result;
    }
}
