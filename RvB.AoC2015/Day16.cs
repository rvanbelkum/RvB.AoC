namespace RvB.AoC2015;

public class Day16 : AoCDay {
    private static readonly Dictionary<string, int> s_match = new() {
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

    private static Dictionary<string, int>.AlternateLookup<ReadOnlySpan<char>> s_matchLookup;

    static Day16() {
        s_matchLookup = s_match.GetAlternateLookup<ReadOnlySpan<char>>();
    }

    private int Solve(PuzzleInput input, Func<ReadOnlySpan<char>, bool> matchFunc) {
        var result = 0;
        foreach (var sue in input.GetLines()) {
            var (p01, attrib2, attrib3) = sue.SplitSpan(", ");
            var i = p01.IndexOf(':');
            var sueName = p01[..i];
            var attrib1 = p01[(i + 2)..];
            if (matchFunc(attrib1) && matchFunc(attrib2) && matchFunc(attrib3)) {
                sueName.SplitSpan(' ').Skip(1).TryTake(out result);
                break;
            }
        }
        return result;
    }

    public override object? Part1(PuzzleInput input) {
        return Solve(input, Matches);

        static bool Matches(ReadOnlySpan<char> attrib) {
            var (key, value) = attrib.SplitSpan(": ");
            var v = int.Parse(value);
            if (s_matchLookup.TryGetValue(key, out var amount)) {
                return amount == v;
            }
            return true;
        }
    }

    public override object? Part2(PuzzleInput input) {
        return Solve(input, Matches);

        static bool Matches(ReadOnlySpan<char> attrib) {
            var (key, v) = attrib.SplitSpan(": ");
            var value = int.Parse(v);
            if (s_matchLookup.TryGetValue(key, out var amount)) {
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
