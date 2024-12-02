namespace RvB.AoC2024;

public class Day01 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        List<int> list1 = [];
        List<int> list2 = [];
        foreach (var line in input.GetLinesAsSpans()) {
            _ = line.SplitSpan("   ").TryTake(out int n, out int m);
            list1.Add(n);
            list2.Add(m);
        }
        list1.Sort();
        list2.Sort();
        int dist = 0;
        for (int i = 0; i < list1.Count; i += 1) {
            dist += Math.Abs(list1[i] - list2[i]);
        }
        return dist;
    }

    public override object? Part2(PuzzleInput input) {
        List<int> list1 = [];
        Dictionary<int, int> dict2 = [];
        foreach (var line in input.GetLinesAsSpans()) {
            _ = line.SplitSpan("   ").TryTake(out int n, out int m);
            list1.Add(n);
            dict2.AddOrUpdate(m, 1);
        }
        int sim = 0;
        foreach (var v in list1) {
            if (dict2.TryGetValue(v, out var c)) {
                sim += v * c;
            }
        }
        return sim;
    }
}
