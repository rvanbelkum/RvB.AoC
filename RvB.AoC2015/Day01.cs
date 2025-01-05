namespace RvB.AoC2015;

public class Day01 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        int level = 0;
        foreach (var item in input.AsSpan()) {
            if (item == '(')
                level += 1;
            else
                level -= 1;
        }
        return level;
    }

    public override object? Part2(PuzzleInput input) {
        int level = 0;
        int position = 1;
        foreach (var item in input.AsSpan()) {
            if (item == '(')
                level += 1;
            else {
                level -= 1;
                if (level == -1) {
                    break;
                }
            }
            position += 1;
        }
        return position;
    }
}
