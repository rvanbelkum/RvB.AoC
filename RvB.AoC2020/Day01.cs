namespace RvB.AoC2020;

class Day01 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        List<int> items = input.AsLineArray.Select(int.Parse).ToList();
        items.Sort();
        for (int i = 0; i < items.Count; ++i) {
            for (int j = i + 1; j < items.Count; ++j) {
                if (items[i] + items[j] == 2020) {
                    result = items[i] * items[j];
                    return result;
                }
            }
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        List<int> items = input.AsLineArray.Select(e => int.Parse(e)).ToList();
        items.Sort();
        for (int i = 0; i < items.Count; ++i) {
            for (int j = i + 1; j < items.Count; ++j) {
                for (int k = j + 1; k < items.Count; ++k) {
                    if (items[i] + items[j] + items[k] == 2020) {
                        result = items[i] * items[j] * items[k];
                        return result;
                    }
                }
            }
        }
        return result;
    }
}
