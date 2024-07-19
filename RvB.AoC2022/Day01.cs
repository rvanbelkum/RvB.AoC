namespace RvB.AoC2022;

public class Day01 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var elvesPayload = input.AsSplitEmptyLines;
        result = elvesPayload.Max(ep => ep.AsLineArray.Select(p => int.Parse(p)).Sum());

        return result;
    }
    public override object Part2(PuzzleInput input) {
        long result = 0;

        var elvesPayload = input.AsSplitEmptyLines;
        result = elvesPayload.Select(ep => ep.AsLineArray.Select(p => int.Parse(p)).Sum()).OrderByDescending(p => p).Take(3).Sum();

        return result;
    }
}
