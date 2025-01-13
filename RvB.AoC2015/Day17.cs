namespace RvB.AoC2015;

public class Day17 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var containerSizes = input.GetLines().ToNumberArray<int>();

        var count = 0;
        for (var n = 1; n <= containerSizes.Length; n += 1) {
            foreach (var subset in SetsV2.SubsetsOrderInsensitive(containerSizes, n)) {
                var size = 0;
                foreach (var s in subset) {
                    size += s;
                }
                if (size == 150) {
                    count += 1;
                }
            }
        }
        return count;
    }

    public override object? Part2(PuzzleInput input) {
        var containerSizes = input.GetLines().ToNumberArray<int>();

        var count = 0;
        for (var n = 1; n <= containerSizes.Length; n += 1) {
            foreach (var subset in SetsV2.SubsetsOrderInsensitive(containerSizes, n)) {
                var size = 0;
                foreach (var s in subset) {
                    size += s;
                }
                if (size == 150) {
                    count += 1;
                }
            }
            if (count > 0) {
                break;
            }
        }
        return count;
    }
}
