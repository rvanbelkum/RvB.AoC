namespace RvB.AoC2017;

public class Day09 : AoCDay {
    static int GetScore(ReadOnlySpan<char> text, out int garbageCount) {
        garbageCount = 0;
        var score = 0;
        var level = 0;
        Debug.Assert(text[0] == '{');
        int i = 0;
        bool inGarbage = false;
        while (i < text.Length) {
            if (inGarbage) {
                if (text[i] == '!') {
                    i += 1;
                } else if (text[i] == '>') {
                    inGarbage = false;
                } else {
                    garbageCount += 1;
                }
            } else if (text[i] == '<') {
                inGarbage = true;
            } else if (text[i] == '{') {
                level += 1;
            } else if (text[i] == '}') {
                score += level;
                level -= 1;
            }
            i += 1;
        }
        return score;
    }

    public override object? Part1(PuzzleInput input) {
        return GetScore(input.AsStringRange(), out _);
    }

    public override object? Part2(PuzzleInput input) {
        _ = GetScore(input.AsStringRange(), out var garbageCount);
        return garbageCount;
    }
}
