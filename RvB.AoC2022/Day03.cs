using System.Diagnostics;

namespace RvB.AoC2022;

public class Day03 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        foreach (var rucksack in input.AsLineArray) {
            var p1 = rucksack[..(rucksack.Length / 2)];
            var p2 = rucksack[(rucksack.Length / 2)..];
            result += p1.Intersect(p2).Select(c => (c <= 'Z') ? c - 'A' + 27 : c - 'a' + 1).Sum();
        }

        return result;
    }
    public override object Part2(PuzzleInput input) {
        long result = 0;

        var rucksacks = input.AsLineArray;
        for (int rucksackNr = 0; rucksackNr < rucksacks.Length; rucksackNr += 3) {
            var badges = rucksacks[rucksackNr].Intersect(rucksacks[rucksackNr + 1]).Intersect(rucksacks[rucksackNr + 2]).ToArray();
            Debug.Assert(badges.Length == 1);
            result += (badges[0] <= 'Z') ? badges[0] - 'A' + 27 : badges[0] - 'a' + 1;
        }

        return result;
    }
}
