namespace RvB.AoC2017;

public class Day01 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var digits = input.AsStringRange();
        int sum = 0;
        for (var i = 0; i < digits.Length - 1; i += 1) {
            if (digits[i] == digits[i + 1])
                sum += digits[i] - '0';
        }
        if (digits[0] == digits[^1])
            sum += digits[0] - '0';
        return sum;
    }

    public override object? Part2(PuzzleInput input) {
        var digits = input.AsStringRange();
        int sum = 0;
        for (var i = 0; i < digits.Length; i += 1) {
            if (digits[i] == digits[(i + digits.Length / 2) % digits.Length])
                sum += digits[i] - '0';
        }
        return sum;
    }
}
