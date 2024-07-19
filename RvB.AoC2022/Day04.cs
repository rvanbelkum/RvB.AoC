namespace RvB.AoC2022;

public class Day04 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        foreach (var assignments in input.AsLineArray) {
            var parts = assignments.Split(',');
            var a1 = parts[0].Split('-').Select(a => int.Parse(a)).ToArray();
            var a2 = parts[1].Split('-').Select(a => int.Parse(a)).ToArray();
            if ((a1[0] >= a2[0] && a1[1] <= a2[1]) || (a2[0] >= a1[0] && a2[1] <= a1[1])) {
                result += 1;
            }
        }

        return result;
    }
    public override object Part2(PuzzleInput input) {
        long result = 0;

        foreach (var assignments in input.AsLineArray) {
            var parts = assignments.Split(',');
            var a1 = parts[0].Split('-').Select(a => int.Parse(a)).ToArray();
            var a2 = parts[1].Split('-').Select(a => int.Parse(a)).ToArray();
            if ((a1[0] <= a2[1] && a1[1] >= a2[0]) || (a2[0] <= a1[1] && a2[1] >= a1[0])) {
                result += 1;
            }
        }

        return result;
    }
}
