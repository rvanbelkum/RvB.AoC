namespace RvB.AoC2020;

class Day06 : AoCDay {
    public override object Part1(PuzzleInput input) {
        Dictionary<char, int> answers = new Dictionary<char, int>();
        int sum = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            if (line.Length == 0) {
                sum += answers.Count;
                answers.Clear();
            } else {
                foreach (var ch in line) {
                    if (answers.ContainsKey(ch)) {
                        answers[ch]++;
                    } else {
                        answers[ch] = 1;
                    }
                }
            }
        }
        sum += answers.Count;
        return sum;
    }

    public override object Part2(PuzzleInput input) {
        Dictionary<char, int> answers = new Dictionary<char, int>();
        int sum = 0;
        int groupSize = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            if (line.Length == 0) {
                sum += answers.Count(v => v.Value == groupSize);
                answers.Clear();
                groupSize = 0;
            } else {
                groupSize++;
                foreach (var ch in line) {
                    if (answers.ContainsKey(ch)) {
                        answers[ch]++;
                    } else {
                        answers[ch] = 1;
                    }
                }
            }
        }
        sum += answers.Count(v => v.Value == groupSize);
        return sum;
    }
}
