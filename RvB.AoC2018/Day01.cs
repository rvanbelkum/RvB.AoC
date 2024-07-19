namespace RvB.AoC2018;

class Day01 : AoCDay  {
    public override object Part1(PuzzleInput input) {
        int freq = 0;
        foreach (string freqChange in input.AsLineArray) {
            freq += int.Parse(freqChange);
        }
        return freq;
    }

    public override object Part2(PuzzleInput input) {
        int freq = 0;
        bool foundDup = false;
        Dictionary<int, int> seen = new Dictionary<int, int> {
            { freq, 1 }
        };
        while (true) {
            foreach (string freqChange in input.AsLineArray) {
                freq += int.Parse(freqChange);
                if (seen.ContainsKey(freq)) {
                    //Console.WriteLine($"Freq: {freq}");
                    foundDup = true;
                    break;
                }
                seen.Add(freq, 1);
            }
            if (foundDup) break;
        }
        return freq;
    }
}
