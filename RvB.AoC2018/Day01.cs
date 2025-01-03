namespace RvB.AoC2018;

class Day01 : AoCDay  {
    public override object Part1(PuzzleInput input) {
        int freq = 0;
        foreach (var freqChange in input.GetLinesAsSpans()) {
            freq += int.Parse(freqChange);
        }
        return freq;
    }

    public override object Part2(PuzzleInput input) {
        int freq = 0;
        Dictionary<int, int> seen = new Dictionary<int, int> {
            { freq, 1 }
        };
        var changes = input.GetLinesAsSpans().ToNumberArray<int>();
        bool foundDup = false;
        do {
            foreach (var freqChange in changes) {
                freq += freqChange;
                if (seen.ContainsKey(freq)) {
                    foundDup = true;
                    break;
                }
                seen.Add(freq, 1);
            }
        } while (!foundDup);
        return freq;
    }
}
