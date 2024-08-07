namespace RvB.AoC2017;

public class Day04 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var passphrases = input.AsLineArray;
        var valid = passphrases.Length;
        foreach (var passphrase in passphrases) {
            var parts = passphrase.Split(' ');
            Array.Sort(parts);
            for (int i = 0; i < parts.Length - 1; i++) {
                if (parts[i] == parts[i + 1]) {
                    valid -= 1;
                    break;
                }
            }
        }
        return valid;
    }

    public override object? Part2(PuzzleInput input) {
        var passphrases = input.AsLineArray;
        var valid = passphrases.Length;
        foreach (var passphrase in passphrases) {
            var parts = passphrase.Split(' ');
            List<string> sortedParts2 = [];
            foreach (var part in parts) {
                var x = string.Join("", part.Order());
                sortedParts2.Add(x);
            }
            sortedParts2.Sort();
            for (int i = 0; i < sortedParts2.Count - 1; i++) {
                if (sortedParts2[i] == sortedParts2[i + 1]) {
                    valid -= 1;
                    break;
                }
            }
        }
        return valid;
    }
}
