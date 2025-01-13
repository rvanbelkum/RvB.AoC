namespace RvB.AoC2017;

public class Day24 : AoCDay {
    private static int Seek(int pins, Dictionary<int, HashSet<(int L, int R)>> map, HashSet<(int, int)> exclude) {
        int strength = 0;
        if (map.TryGetValue(pins, out var matches)) {
            foreach (var match in matches) {
                if (!exclude.Add(match)) {
                    continue;
                }
                strength = Math.Max(strength, pins + Seek(match.L == pins ? match.R : match.L, map, exclude));
                exclude.Remove(match);
            }
        }
        return pins + strength;
    }

    public override object? Part1(PuzzleInput input) {
        Dictionary<int, HashSet<(int L, int R)>> map = [];
        foreach (var part in input.GetLines()) {
            _ = part.SplitSpan('/').TryTake(out int l, out int r);
            map.AddOrUpdate(l, (l, r));
            map.AddOrUpdate(r, (l, r));
        }
        var size = 0;
        foreach (var start in map[0]) {
            var pins = start.L == 0 ? start.R : start.L;
            size = Math.Max(size, Seek(pins, map, [start]));
        }
        return size;
    }

    private static (int Strength, int Length) Seek2(int pins, Dictionary<int, HashSet<(int L, int R)>> map, HashSet<(int, int)> exclude) {
        int strength = 0;
        int length = 0;
        if (map.TryGetValue(pins, out var matches)) {
            foreach (var match in matches) {
                if (!exclude.Add(match)) {
                    continue;
                }
                var newPins = match.L == pins ? match.R : match.L;
                var (subStrength, subLength) = Seek2(newPins, map, exclude);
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
        Dictionary<int, HashSet<(int L, int R)>> map = [];
        foreach (var part in input.GetLines()) {
            _ = part.SplitSpan('/').TryTake(out int l, out int r);
            map.AddOrUpdate(l, (l, r));
            map.AddOrUpdate(r, (l, r));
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
