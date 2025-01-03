namespace RvB.AoC2017;

public class Day04 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var total = 0;
        var invalid = 0;
        foreach (var passphrase in input.GetLinesAsSpans()) {
            var parts = passphrase.SplitSpan(' ').ToArray();
            Array.Sort(parts);
            for (int i = 0; i < parts.Length - 1; i++) {
                if (parts[i] == parts[i + 1]) {
                    invalid += 1;
                    break;
                }
            }
            total += 1;
        }
        return total - invalid;
    }

    public override object? Part2(PuzzleInput input) {
        var total = 0;
        var invalid = 0;
        foreach (var passphrase in input.GetLinesAsSpans()) {
            var parts = passphrase.SplitSpan(' ').ToArray();
            List<string> sortedParts2 = [];
            foreach (var part in parts) {
                var x = string.Join("", part.Order());
                sortedParts2.Add(x);
            }
            sortedParts2.Sort();
            for (int i = 0; i < sortedParts2.Count - 1; i++) {
                if (sortedParts2[i] == sortedParts2[i + 1]) {
                    invalid += 1;
                    break;
                }
            }
            total += 1;
        }
        return total - invalid;
    }
}
