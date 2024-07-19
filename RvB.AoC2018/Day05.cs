namespace RvB.AoC2018;

class Day05 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var text = input.Text;
        int l = 0;
        do {
            l = text.Length;
            for (int c = 97; c < 123; ++c) {
                string s1 = $"{(char)c}{(char)(c - 32)}";
                string s2 = $"{(char)(c - 32)}{(char)c}";
                text = text.Replace(s1, "", StringComparison.Ordinal);
                text = text.Replace(s2, "", StringComparison.Ordinal);
            }
        } while (text.Length != l);
        return text.Length;
    }

    public override object Part2(PuzzleInput input) {
        var text = input.Text;
        int min = int.MaxValue;
        for (int e = 97; e < 123; ++e) {
            string input2 = text.Replace($"{(char)e}", "", StringComparison.OrdinalIgnoreCase);
            int l = 0;
            do {
                l = input2.Length;
                for (int c = 97; c < 123; ++c) {
                    string s1 = $"{(char)c}{(char)(c - 32)}";
                    string s2 = $"{(char)(c - 32)}{(char)c}";
                    input2 = input2.Replace(s1, "", StringComparison.Ordinal);
                    input2 = input2.Replace(s2, "", StringComparison.Ordinal);
                }
            } while (input2.Length != l);
            min = Math.Min(min, input2.Length);
        }
        return min;
    }
}
