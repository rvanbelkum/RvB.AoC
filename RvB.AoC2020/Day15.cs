namespace RvB.AoC2020;

class Day15 : AoCDay {
    private static int PlayRounds(PuzzleInput input, int rounds) {
        var indices = new int[rounds];
        int index = 1;

        var numbers = input.AsStringRange().Split(",").ToNumberArray<int>();
        foreach (var number in numbers.SkipLast(1)) {
            indices[number] = index++;
        }
        var nextNumber = numbers[^1];
        while (index < rounds) {
            int last = nextNumber;
            if (indices[last] != 0) {
                nextNumber = index - indices[last];
            } else {
                nextNumber = 0;
            }
            indices[last] = index++;
        }
        return nextNumber;
    }

    public override object Part1(PuzzleInput input) {
        return PlayRounds(input, 2020);
    }

    public override object Part2(PuzzleInput input) {
        return PlayRounds(input, 30_000_000);
    }
}
