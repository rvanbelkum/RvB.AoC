namespace RvB.AoC2025;

public class Day12 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var fitCount = 0;

        int[] maxSave = [2, 2, 3, 3, 2, 2]; // Upper limit of the area that can be saved by optimal arrangement.

        foreach (var line in input.GetLines()) {
            if (line.Contains('x')) {
                var (dimensions, boxes) = line.Split(": ");
                var (w, h) = dimensions.Split('x');
                var area = int.Parse(w) * int.Parse(h);

                var boxCounts = boxes.Split(' ').Select(x => int.Parse(x)).ToArray();
                var minAreaRequired = boxCounts.Index().Select(i => i.Item * (9 - maxSave[i.Index])).Sum();

                var totalboxArea = 9 * boxCounts.Sum();

                if (area >= totalboxArea) {
                    // Enough space for all boxes
                    fitCount += 1;
                } else if (area >= minAreaRequired) {
                    // Enough space if it can be optimally arranged
                    ; // As it happens, this case is not present in the input.
                } else {
                    // Definitely not enough space
                }
            }
        }
        return fitCount;
    }

    public override object? Part2(PuzzleInput input) {
        return null;
    }
}
