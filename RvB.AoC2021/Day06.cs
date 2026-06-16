namespace RvB.AoC2021;

public class Day06 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var ageCount = new int[9];
        foreach (var age in input.AsStringRange().Split(',').Select(i => int.Parse(i))) {
            ageCount[age]++;
        }
        for (int day = 1; day <= 80; ++day) {
            var ageCount0 = ageCount[0];
            for (var age = 1; age < ageCount.Length; ++age) {
                ageCount[age - 1] = ageCount[age];
            }
            ageCount[8] = ageCount0;
            ageCount[6] += ageCount0;
        }
        return ageCount.Sum();
    }

    public override object Part2(PuzzleInput input) {
        var ageCount = new long[9];
        foreach (var age in input.AsStringRange().Split(',').Select(i => long.Parse(i))) {
            ageCount[age]++;
        }
        for (int day = 1; day <= 256; ++day) {
            var ageCount0 = ageCount[0];
            for (var age = 1; age < ageCount.Length; ++age) {
                ageCount[age - 1] = ageCount[age];
            }
            ageCount[8] = ageCount0;
            ageCount[6] += ageCount0;
        }
        return ageCount.Sum();
    }
}
