namespace RvB.AoC2021;

public class Day14 : AoCDay {
    /*
     * NNCB
     * NN -> C -> NC & CN
     * NC -> B
     * CB -> H
     * 
     * NcNbChB
     * NC CN NB BC CH HB
     * 
     */
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var lines = input.AsLineArray;
        var start = lines[0];
        var insertion = new Dictionary<string, char>();
        for (int i = 2; i < lines.Length; ++i) {
            var parts = lines[i].Split(" -> ");
            insertion[parts[0]] = parts[1][0];
        }

        var counts = start.GroupBy(c => c)
            .Select(g => new { Char = g.Key, Count = g.Count() })
            .ToDictionary(d => d.Char, d => d.Count);
        var pairs = new List<string>();
        for (int i = 0; i < start.Length - 1; ++i) {
            pairs.Add(start.Substring(i, 2));
        }
        for (int step = 0; step < 10; ++step) {
            var newPairs = new List<string>();
            foreach (var pair in pairs) {
                var insert = insertion[pair];
                newPairs.Add($"{pair[0]}{insert}");
                newPairs.Add($"{insert}{pair[1]}");
                if (!counts.ContainsKey(insert)) {
                    counts[insert] = 1;
                } else {
                    counts[insert] += 1;
                }
            }
            pairs = newPairs;
        }

        var min = counts.Min(d => d.Value);
        var max = counts.Max(d => d.Value);
        result = max - min;

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var lines = input.AsLineArray;
        var start = lines[0];
        var insertion = new Dictionary<string, char>();
        for (int i = 2; i < lines.Length; ++i) {
            var parts = lines[i].Split(" -> ");
            insertion[parts[0]] = parts[1][0];
        }

        var counts = start.GroupBy(c => c)
            .Select(g => new { Char = g.Key, Count = g.Count() })
            .ToDictionary(d => d.Char, d => (long)d.Count);
        var pairs = new Dictionary<string, long>();
        for (int i = 0; i < start.Length - 1; ++i) {
            var key = start.Substring(i, 2);
            pairs.AddOrUpdate(key, 1L);
        }
        for (int step = 0; step < 40; ++step) {
            var newPairs = new Dictionary<string, long>();
            foreach (var pair in pairs) {
                var insert = insertion[pair.Key];
                var key = $"{pair.Key[0]}{insert}";
                newPairs.AddOrUpdate(key, pair.Value);
                key = $"{insert}{pair.Key[1]}";
                newPairs.AddOrUpdate(key, pair.Value);
                counts.AddOrUpdate(insert, pair.Value);
            }
            pairs = newPairs;
        }

        var min = counts.Min(d => d.Value);
        var max = counts.Max(d => d.Value);
        result = max - min;

        return result;
    }
}
