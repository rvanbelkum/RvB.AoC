namespace RvB.AoC2022;

public class Day01 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var result = 0;
        foreach (var section in input.AsSections()) {
            result = Math.Max(result, section.GetLines().ToNumberArray<int>().Sum());
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {
        var top3 = new SortedSet<int>();
        foreach (var section in input.AsSections()) {
            var sum = section.GetLines().ToNumberArray<int>().Sum();
            if (sum > top3.Min) {
                top3.Add(sum);
                if (top3.Count > 3) {
                    top3.Remove(top3.Min);
                }
            }
        }
        return top3.Sum();
    }
}
