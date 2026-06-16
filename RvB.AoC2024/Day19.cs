namespace RvB.AoC2024;

public class Day19 : AoCDay {
    private static bool CanBeCreated(ReadOnlySpan<char> pattern, string[] towels, Dictionary<string, bool> cache) {
        if (pattern.Length == 0) {
            return true;
        }
        var lookup = cache.GetAlternateLookup<ReadOnlySpan<char>>();
        if (lookup.TryGetValue(pattern, out var result))
            return result;
        foreach (var towel in towels) {
            if (pattern.StartsWith(towel)) {
                if (CanBeCreated(pattern.Slice(towel.Length), towels, cache)) {
                    lookup[pattern] = true;
                    return true;
                }
            }
        }
        lookup[pattern] = false;
        return false;
    }

    public override object? Part1(PuzzleInput input) {
        var (section1, section2) = input.AsSections();
        var towels = section1.AsStringRange().Split(", ").Select(l => l.ToString()).ToArray();

        var cache = new Dictionary<string, bool>();
        var valid = 0;
        foreach (var pattern in section2.GetLines()) {
            if (CanBeCreated(pattern, towels, cache)) {
                valid += 1;
            }
        }
        return valid;
    }

    private static long CountCombinations(ReadOnlySpan<char> pattern, string[] towels, Dictionary<string, long> cache) {
        if (pattern.Length == 0) {
            return 1;
        }
        var lookup = cache.GetAlternateLookup<ReadOnlySpan<char>>();
        if (lookup.TryGetValue(pattern, out var result))
            return result;
        var count = 0L;
        foreach (var towel in towels) {
            if (pattern.StartsWith(towel)) {
                count += CountCombinations(pattern.Slice(towel.Length), towels, cache);
            }
        }
        lookup[pattern] = count;
        return count;
    }


    public override object? Part2(PuzzleInput input) {
        var (section1, section2) = input.AsSections();
        var towels = section1.AsStringRange().Split(", ").Select(l => l.ToString()).ToArray();

        var cache = new Dictionary<string, long>();
        var combinations = 0L;
        foreach (var pattern in section2.GetLines()) {
            combinations += CountCombinations(pattern, towels, cache);
        }
        return combinations;
    }
}
