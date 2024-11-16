namespace RvB.AoC2017;

public class Day24 : AoCDay {
    int Seek(int pins, Dictionary<int, List<(int L, int R)>> map, HashSet<(int L, int R)> exclude) {
        int strength = 0;
        if (map.TryGetValue(pins, out var matches)) {
            foreach (var match in matches.Where(m => !exclude.Contains(m))) {
                exclude.Add(match);
                strength = Math.Max(strength, pins + Seek(match.L == pins ? match.R : match.L, map, exclude));
                exclude.Remove(match);
            }
        }
        return pins + strength;
    }

    public override object? Part1(PuzzleInput input) {
        Dictionary<int, List<(int L, int R)>> map = [];
        foreach (var part in input.GetLinesAsSpans()) {
            var (l, r) = part.SplitSpan('/').ToNumberArray<int>();

            if (map.TryGetValue(l, out var w)) {
                w.Add((l, r));
            } else {
                map.Add(l, [(l, r)]);
            }
            if (map.TryGetValue(r, out w)) {
                w.Add((l, r));
            } else {
                map.Add(r, [(l, r)]);
            }
        }
        var size = 0;
        foreach (var start in map[0]) {
            var pins = start.L == 0 ? start.R : start.L;
            size = Math.Max(size, Seek(pins, map, [start]));
        }
        return size;
    }

    (int Strength, int Length) Seek2(int pins, Dictionary<int, List<(int L, int R)>> map, HashSet<(int L, int R)> exclude) {
        int strength = 0;
        int length = 0;
        if (map.TryGetValue(pins, out var matches)) {
            foreach (var match in matches.Where(m => !exclude.Contains(m))) {
                exclude.Add(match);
                var (subStrength, subLength) = Seek2(match.L == pins ? match.R : match.L, map, exclude);
                if (subLength > length || (subLength == length && subStrength + pins > strength)) {
                    length = subLength;
                    strength = subStrength + pins;
                }
                exclude.Remove(match);
            }
        }
        return (pins + strength, length + 1);
    }

    public override object? Part2(PuzzleInput input) {
        Dictionary<int, List<(int L, int R)>> map = [];
        foreach (var part in input.GetLinesAsSpans()) {
            var (l, r) = part.SplitSpan('/').ToNumberArray<int>();

            if (map.TryGetValue(l, out var w)) {
                w.Add((l, r));
            } else {
                map.Add(l, [(l, r)]);
            }
            if (map.TryGetValue(r, out w)) {
                w.Add((l, r));
            } else {
                map.Add(r, [(l, r)]);
            }
        }
        var strength = 0;
        var length = 0;
        foreach (var start in map[0]) {
            var pins = start.L == 0 ? start.R : start.L;
            var (subStrength, subLength) = Seek2(pins, map, [start]);
            if (subLength > length || (subLength == length && subStrength > strength)) {
                length = subLength;
                strength = subStrength;
            }
        }
        return strength;
    }
}
