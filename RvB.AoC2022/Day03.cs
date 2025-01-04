namespace RvB.AoC2022;

public class Day03 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        foreach (var rucksack in input.GetLinesAsSpans()) {
            var p1 = rucksack[..(rucksack.Length / 2)];
            var p2 = rucksack[(rucksack.Length / 2)..];
            var intersection = p1.Intersect(p2);
            foreach (var c in intersection) {
                result += (c <= 'Z') ? c - 'A' + 27 : c - 'a' + 1;
            }
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var lines = input.GetLinesAsSpans();
        while (lines.TryTake(out var item1, out var item2, out var item3)) {
            var badges = item1.Intersect(item2).Intersect(item3);
            Debug.Assert(badges.Length == 1);
            result += (badges[0] <= 'Z') ? badges[0] - 'A' + 27 : badges[0] - 'a' + 1;
        }
        return result;
    }
}
