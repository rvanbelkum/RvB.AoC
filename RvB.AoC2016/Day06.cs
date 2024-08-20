namespace RvB.AoC2016;

public class Day06 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var counts = new int[8][];
        for (var i = 0; i < counts.Length; i++) {
            counts[i] = new int[26];
        }
        foreach (var line in input.GetLinesAsSpans()) {
            for (var i = 0; i < counts.Length; i++) {
                counts[i][line[i] - 'a'] += 1;
            }
        }
        return string.Join("", counts.Select(c => (char)(c.Select((n, i) => new { n, i }).OrderByDescending(ni => ni.n).First().i + 'a')));
    }

    public override object? Part2(PuzzleInput input) {
        var counts = new int[8][];
        for (var i = 0; i < counts.Length; i++) {
            counts[i] = new int[26];
        }
        foreach (var line in input.GetLinesAsSpans()) {
            for (var i = 0; i < counts.Length; i++) {
                counts[i][line[i] - 'a'] += 1;
            }
        }
        return string.Join("", counts.Select(c => (char)(c.Select((n, i) => new { n, i }).OrderBy(ni => ni.n).First().i + 'a')));
    }
}
