namespace RvB.AoC2020;

class Day10 : AoCDay {
    public override object Part1(PuzzleInput input) {
        List<int> jolts = new List<int>();
        foreach (var line in input.GetLinesAsSpans()) {
            jolts.Add(int.Parse(line));
        }
        jolts.Sort();
        int currJolt = 0;
        Dictionary<int, int> jumps = new Dictionary<int, int>();
        while (jolts.Count > 0) {
            int diff = jolts[0] - currJolt;
            if (!jumps.ContainsKey(diff))
                jumps[diff] = 1;
            else
                jumps[diff]++;
            currJolt = jolts[0];
            jolts.RemoveAt(0);
        }
        jumps[3]++;
        return jumps[1]* jumps[3];
    }

    long FindCombinations(int currentEnd, List<int> availableAdapters, Dictionary<int, long> cache) {
        if (availableAdapters.Count == 0 || currentEnd == availableAdapters[^1]) {
            return 1;
        }
        long combinationCount = 0;
        for (var i = 1; i <= 3; i++) {
            int nextEnd = currentEnd + i;
            if (availableAdapters.Contains(nextEnd)) {
                if (!cache.ContainsKey(nextEnd)) {
                    List<int> remaining = availableAdapters.Where(v => v > nextEnd).ToList();
                    cache[nextEnd] = FindCombinations(nextEnd, remaining, cache);
                }
                combinationCount += cache[nextEnd];
            }
        }
        return combinationCount;
    }

    public override object Part2(PuzzleInput input) {
        List<int> jolts = new List<int>();
        jolts.Add(0);
        foreach (var line in input.GetLinesAsSpans()) {
            jolts.Add(int.Parse(line));
        }
        jolts.Sort();
        jolts.Add(jolts[jolts.Count - 1] + 3);
        long combos = FindCombinations(0, jolts, []);
        return combos;
    }
}
