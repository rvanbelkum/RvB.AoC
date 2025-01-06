namespace RvB.AoC2021;

public class Day01 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var numbers = input.GetLinesAsSpans().ToNumberArray<int>();
        var prev = numbers[0];
        for (var i = 1; i < numbers.Length; i++) {
            if (numbers[i] > prev) {
                result++;
            }
            prev = numbers[i];
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var numbers = input.GetLinesAsSpans().ToNumberArray<int>();
        if (numbers.Length > 3) {
            var sum = numbers[0] + numbers[1] + numbers[2];
            for (var i = 3; i < numbers.Length; i++) {
                var newSum = sum + numbers[i] - numbers[i - 3];
                if (newSum > sum)
                    ++result;
                sum = newSum;
            }
        }
        return result;
    }
}
