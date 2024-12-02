namespace RvB.AoC2024;

public class Day01 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        List<int> l1 = [];
        List<int> l2 = [];
        foreach (var line in input.GetLinesAsSpans()) {
            _ = line.SplitSpan("   ").TryTake(out int n, out int m);
            l1.Add(n);
            l2.Add(m);
        }
        l1.Sort();
        l2.Sort();
        int dist = 0;
        for (int i = 0; i < l1.Count; i += 1) {
            dist = dist + Math.Abs(l1[i] - l2[i]);
        }
        return dist;
    }

    public override object? Part2(PuzzleInput input) {
        List<int> l1 = [];
        Dictionary<int, int> l2 = [];
        foreach (var line in input.GetLinesAsSpans()) {
            _ = line.SplitSpan("   ").TryTake(out int n, out int m);
            l1.Add(n);
            l2.AddOrUpdate(m, 1);
        }
        int sim = 0;
        foreach (var v in l1) {
            if (l2.TryGetValue(v, out var c)) {
                sim += v * c;
            }
        }
        return sim;
    }
}
