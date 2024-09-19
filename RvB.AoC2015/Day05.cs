namespace RvB.AoC2015;

public class Day05 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        // at least 3 vowels aeiou
        // at least 1 letter repeated twice
        // does not contain ab, cd, pq, or xy
        var result = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            var vowelCount = 0;
            bool repeat = false;
            bool hasIllegal = false;
            for (int i = 0; i < line.Length; i++) {
                var c = line[i];
                if ("aeiou".Contains(c)) {
                    vowelCount += 1;
                }
                if (i > 0 && c == line[i - 1]) {
                    repeat = true;
                }
                if (i > 0 && "bdqy".Contains(c) && line[i - 1] == (char)(c - 1)) {
                    hasIllegal = true;
                    break;
                }
            }
            if (vowelCount >= 3 && repeat && !hasIllegal) {
                result += 1;
            }
        }
        return result;
    }

    public override object? Part2(PuzzleInput input) {
        // contains a pair of any two letters that appears at least twice in the string without overlapping
        // contains at least one letter which repeats with exactly one letter between them

        var buf = (new char[2]).AsSpan();
        var result = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            bool hasPair = false;
            bool hasRepeat = false;
            for (int i = 1; i < line.Length; i++) {
                if (!hasPair) {
                    buf[0] = line[i - 1];
                    buf[1] = line[i];
                    if (line.Slice(i + 1).IndexOf(buf) >= 0) {
                        hasPair = true;
                    }
                }
                if (i < line.Length - 1 && line[i - 1] == line[i + 1]) {
                    hasRepeat = true;
                }
                if (hasPair && hasRepeat)
                    break;
            }
            if (hasPair && hasRepeat) {
                result += 1;
            }
        }
        return result;
    }
}
