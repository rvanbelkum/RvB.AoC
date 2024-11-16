namespace RvB.AoC2015;

public class Day16 : AoCDay {
    private Dictionary<string, int> _match = new() {
            { "children", 3 },
            { "cats", 7 },
            { "samoyeds", 2 },
            { "pomeranians", 3 },
            { "akitas", 0 },
            { "vizslas", 0 },
            { "goldfish", 5 },
            { "trees", 3 },
            { "cars", 2 },
            { "perfumes", 1 }
        };

    public override object? Part1(PuzzleInput input) {
        var result = 0;
        foreach (var sue in input.GetLinesAsSpans()) {
            var (p01, p2, p3) = sue.SplitSpan(", ");
            var i = p01.IndexOf(':');
            var p0 = p01.Slice(0, i);
            var p1 = p01.Slice(i + 2);
            if (Matches(p1) &&Matches(p2) && Matches(p3)) {
                p0.SplitSpan(' ').Skip(1).TryTake(out result);
                break;
            }
        }
        return result;

        bool Matches(ReadOnlySpan<char> attrib) {
            var (key, value) = attrib.SplitSpan(": ");
            var v = int.Parse(value);
            if (_match.TryGetValue(key.ToString(), out var amount)) {
                return amount == v;
            }
            return true;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var result = 0;
        foreach (var sue in input.GetLinesAsSpans()) {
            var (p01, p2, p3) = sue.SplitSpan(", ");
            var i = p01.IndexOf(':');
            var p0 = p01.Slice(0, i);
            var p1 = p01.Slice(i + 2);
            if (Matches(p1) && Matches(p2) && Matches(p3)) {
                p0.SplitSpan(' ').Skip(1).TryTake(out result);
                break;
            }
        }
        return result;

        bool Matches(ReadOnlySpan<char> attrib) {
            var (k, v) = attrib.SplitSpan(": ");
            var key = k.ToString();
            var value = int.Parse(v);
            if (_match.TryGetValue(key, out var amount)) {
                return key switch {
                    "cats" or "trees" => value > amount,
                    "pomeranians" or "goldfish" => value < amount,
                    _ => value == amount,
                };
            }
            return true;
        }
    }
}
